using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Users;

namespace webfilm.Controllers.Public;

public class HomeController : Controller
{
    private readonly WebFilmDbContext _context;
    private readonly IBookmarkService _bookmarkService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMovieDiscoveryService _movieDiscoveryService;
    private readonly IMovieFilterService _movieFilterService;
    private readonly IUserProfileService _userProfileService;

    public HomeController(
        WebFilmDbContext context,
        IBookmarkService bookmarkService,
        ICurrentUserService currentUserService,
        IMovieDiscoveryService movieDiscoveryService,
        IMovieFilterService movieFilterService,
        IUserProfileService userProfileService)
    {
        _context = context;
        _bookmarkService = bookmarkService;
        _currentUserService = currentUserService;
        _movieDiscoveryService = movieDiscoveryService;
        _movieFilterService = movieFilterService;
        _userProfileService = userProfileService;
    }

    public async Task<IActionResult> Index(string searchString, int? year, bool? isSeries, bool? isCinema, string genre, string country, string sortOrder)
    {
        var movieTypes = new List<string>();
        if (isSeries == true) movieTypes.Add("phim-bo");
        if (isSeries == false) movieTypes.Add("phim-le");
        if (isCinema == true) movieTypes.Add("phim-chieu-rap");

        var moviesQuery = _movieFilterService.Apply(
            _context.Movies.Include(m => m.Genres).Where(m => m.IsActive),
            new MovieFilterOptions
            {
                SearchString = searchString,
                Genres = string.IsNullOrWhiteSpace(genre) ? null : new[] { genre },
                Years = year.HasValue ? new[] { year.Value } : null,
                Types = movieTypes
            });

        if (!string.IsNullOrEmpty(searchString))
        {
            ViewBag.CategoryName = "Kết quả tìm kiếm: " + searchString;
            var results = await moviesQuery.ToListAsync();
            return View("Category", results);
        }

        if (isSeries.HasValue)
        {
            ViewData["CategoryName"] = isSeries.Value ? "Phim bộ mới" : "Phim lẻ mới";
        }

        if (!string.IsNullOrEmpty(genre))
        {
            var genreName = await _context.Genres.Where(g => g.Slug == genre).Select(g => g.Name).FirstOrDefaultAsync();
            ViewData["CategoryName"] = "Thể loại: " + (genreName ?? "Không xác định");
        }

        if (isCinema == true)
        {
            ViewData["CategoryName"] = "Phim chiếu rạp mới";
        }

        if (sortOrder == "oldest")
            moviesQuery = moviesQuery.OrderBy(m => m.CreatedAt);
        else
            moviesQuery = moviesQuery.OrderByDescending(m => m.CreatedAt);

        if (ViewData["CategoryName"] == null) ViewData["CategoryName"] = "Tất cả phim";

        ViewBag.HotMovies = await _movieDiscoveryService.GetHotMoviesAsync();
        ViewBag.TopRatedMovies = await _movieDiscoveryService.GetTopRatedMoviesAsync();

        var movieList = await moviesQuery.ToListAsync();

        ViewData["CurrentSearch"] = searchString;
        ViewData["CurrentYear"] = year;
        ViewData["CurrentSeries"] = isSeries;
        ViewData["CurrentSort"] = sortOrder;

        return View(movieList);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public async Task<IActionResult> Watch(int id, int? ep)
    {
        var movie = await _context.Movies
            .Include(m => m.Genres)
            .Include(m => m.Reviews)
            .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        movie.ViewCount = (movie.ViewCount ?? 0) + 1;
        await _context.SaveChangesAsync();

        var episodes = await _context.Episodes
            .Where(e => e.MovieId == id)
            .OrderBy(e => e.OrderNum)
            .ToListAsync();
        ViewBag.Episodes = episodes;

        int epNum = ep ?? 1;
        if (epNum < 1) epNum = 1;

        var currentEp = episodes.Any()
            ? (episodes.FirstOrDefault(e => e.OrderNum == epNum) ?? episodes.First())
            : null;

        ViewBag.CurrentEpisode = currentEp;
        ViewBag.CurrentEpNum = epNum;
        ViewBag.RelatedMovies = await _movieDiscoveryService.GetRelatedMoviesAsync(movie);
        ViewBag.RecommendedMovies = await _movieDiscoveryService.GetRecommendedMoviesAsync(movie);

        return View(movie);
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Genres)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        var episodes = await _context.Episodes.Where(e => e.MovieId == id).ToListAsync();
        ViewBag.Episodes = episodes;
        ViewBag.RelatedMovies = await _movieDiscoveryService.GetRelatedMoviesAsync(movie);
        ViewBag.RecommendedMovies = await _movieDiscoveryService.GetRecommendedMoviesAsync(movie);

        return View(movie);
    }

    public async Task<IActionResult> Category(List<string>? genres, List<string>? countries, List<string>? types, List<int>? years, int page = 1)
    {
        int pageSize = 20;

        var query = _movieFilterService.Apply(
            _context.Movies.Include(m => m.Genres).Where(m => m.IsActive),
            new MovieFilterOptions
            {
                Genres = genres,
                Countries = countries,
                Types = types,
                Years = years
            });

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        if (page < 1) page = 1;
        if (page > totalPages && totalPages > 0) page = totalPages;

        var result = await query
            .OrderByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        await LoadFilterSideBar(genres, countries, types, years);

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;

        return View("Category", result ?? new List<Movie>());
    }

    private async Task LoadFilterSideBar(List<string>? genres, List<string>? countries, List<string>? types, List<int>? years)
    {
        ViewBag.AllGenres = await _context.Genres.ToListAsync();
        ViewBag.SelectedGenres = genres ?? new List<string>();
        ViewBag.SelectedCountries = countries ?? new List<string>();
        ViewBag.SelectedTypes = types ?? new List<string>();
        ViewBag.SelectedYears = years ?? new List<int>();
    }

    public async Task<IActionResult> Genre(string slug)
    {
        var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Slug == slug);
        if (genre == null) return NotFound();

        var movies = await _context.Movies.Include(m => m.Genres)
            .Where(m => m.Genres.Any(g => g.Slug == slug))
            .ToListAsync();

        ViewBag.CategoryName = genre.Name;
        return View("Category", movies);
    }

    [Route("quoc-gia/{name}")]
    public async Task<IActionResult> Country(string name)
    {
        if (string.IsNullOrEmpty(name)) return RedirectToAction("Index");

        string decodedName = System.Net.WebUtility.UrlDecode(name);
        var loweredName = decodedName.ToLower();
        var movies = await _context.Movies
            .Where(m => m.IsActive && m.Country != null && m.Country.ToLower() == loweredName)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        ViewBag.CategoryName = "Phim " + decodedName;
        return View("Category", movies);
    }

    [Route("{type:regex(^(phim-bo|phim-le|phim-chieu-rap)$)}")]
    public async Task<IActionResult> MovieType(string type)
    {
        var movies = await _movieFilterService.Apply(
                _context.Movies.Where(m => m.IsActive),
                new MovieFilterOptions { Types = new[] { type } })
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        switch (type)
        {
            case "phim-bo":
                ViewBag.CategoryName = "Phim bộ mới";
                break;
            case "phim-le":
                ViewBag.CategoryName = "Phim lẻ mới";
                break;
            case "phim-chieu-rap":
                ViewBag.CategoryName = "Phim chiếu rạp";
                break;
            case "phim-hoat-hinh":
                ViewBag.CategoryName = "Phim hoạt hình";
                break;
        }

        return View("Category", movies);
    }

    [HttpGet]
    public async Task<IActionResult> Suggest(string term)
    {
        if (string.IsNullOrEmpty(term)) return Ok(new List<object>());

        var movies = await _context.Movies
            .Where(m => m.Title.Contains(term) && m.IsActive)
            .Take(5)
            .Select(m => new
            {
                id = m.Id,
                title = m.Title,
                slug = m.Slug,
                poster = m.PosterUrl,
                year = m.Year
            })
            .ToListAsync();
        return Ok(movies);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ToggleBookmark(int movieId)
    {
        var result = await _bookmarkService.ToggleAsync(movieId);
        return Json(new { success = result.Success, bookmarked = result.Bookmarked, message = result.Message });
    }

    [HttpGet]
    public async Task<IActionResult> IsBookmarked(int movieId)
    {
        var exists = await _bookmarkService.IsBookmarkedAsync(movieId);
        return Json(new { bookmarked = exists });
    }

    [Authorize]
    public async Task<IActionResult> MyBookmarks()
    {
        var result = await _bookmarkService.GetMyBookmarksAsync();
        if (result.RequiresLogin)
            return RedirectToAction("Login", "Auth");

        ViewBag.CategoryName = "Phim đã lưu của tôi";
        return View("Category", result.Movies);
    }

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var userId = await _currentUserService.GetUserIdAsync();
        var email = _currentUserService.GetEmail();

        var profile = await _userProfileService.GetProfileAsync(userId?.ToString(), email);
        if (profile == null) return RedirectToAction("Login", "Auth");

        return View(profile);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
    {
        var email = _currentUserService.GetEmail();
        var updated = await _userProfileService.UpdateProfileAsync(email, model.FullName);
        if (!updated) return RedirectToAction("Login", "Auth");

        return RedirectToAction("Profile");
    }

    public static string GenerateSlug(string title)
    {
        if (string.IsNullOrEmpty(title)) return "";
        string normalized = title.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        string result = sb.ToString().Normalize(NormalizationForm.FormC).ToLower();
        result = result.Replace("đ", "d").Replace("Đ", "d");
        result = Regex.Replace(result, @"[^a-z0-9\s-]", "");
        result = Regex.Replace(result, @"\s+", "-");
        result = Regex.Replace(result, @"-+", "-");
        return result.Trim('-');
    }
}
