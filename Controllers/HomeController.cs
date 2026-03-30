using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using webfilm.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace webfilm.Controllers;

public class HomeController : Controller
{
    private readonly WebFilmDbContext _context;

    public HomeController(WebFilmDbContext context)
    {
        _context = context;
    }

    // Trang chủ
    public async Task<IActionResult> Index(string searchString, int? year, bool? isSeries, bool? isCinema, string genre, string country, string sortOrder)
    {
        var moviesQuery = _context.Movies
        .Include(m => m.Genres)
        .Where(m => m.IsActive)
        .AsQueryable();

        bool isFiltering = false;

        if (!string.IsNullOrEmpty(searchString))
        {
            moviesQuery = moviesQuery.Where(m => m.Title.Contains(searchString));
            ViewBag.CategoryName = "Kết quả tìm kiếm: " + searchString;
            isFiltering = true;
            var results = await moviesQuery.ToListAsync();
            return View("Category", results);
        }

        if (isSeries.HasValue)
        {
            moviesQuery = moviesQuery.Where(m => m.IsSeries == isSeries.Value);
            isFiltering = true;
            ViewData["CategoryName"] = isSeries.Value ? "Phim Bộ Mới" : "Phim Lẻ Mới";
        }

        if (year.HasValue)
        {
            moviesQuery = moviesQuery.Where(x => x.Year == year.Value);
            isFiltering = true;
        }

        if (!string.IsNullOrEmpty(genre))
        {
            moviesQuery = moviesQuery.Where(m => m.Genres.Any(g => g.Slug == genre));
            var genreName = await _context.Genres.Where(g => g.Slug == genre).Select(g => g.Name).FirstOrDefaultAsync();
            isFiltering = true;
            ViewData["CategoryName"] = "Thể loại: " + (genreName ?? "Không xác định");
        }

        if (isCinema.HasValue && isCinema.Value)
        {
            moviesQuery = moviesQuery.Where(m => m.IsCinema == true);
            isFiltering = true;
            ViewData["CategoryName"] = "Phim chiếu rạp mới";
        }

        if (sortOrder == "oldest")
            moviesQuery = moviesQuery.OrderBy(m => m.CreatedAt);
        else
            moviesQuery = moviesQuery.OrderByDescending(m => m.CreatedAt);

        if (ViewData["CategoryName"] == null) ViewData["CategoryName"] = "Tất Cả Phim";

        // Lấy 10 phim hot nhất (dữ liệu thật từ DB)
        var hotMovies = await _context.Movies
            .Where(m => m.IsActive)
            .OrderByDescending(m => m.ViewCount)
            .Take(10)
            .ToListAsync();
        ViewBag.HotMovies = hotMovies;

        // Lấy 10 phim đánh giá cao nhất (dữ liệu thật từ DB)
        var topRatedMovies = await _context.Movies
            .Where(m => m.IsActive && m.AverageRating > 0)
            .OrderByDescending(m => m.AverageRating)
            .Take(10)
            .ToListAsync();
        ViewBag.TopRatedMovies = topRatedMovies;

        var movieList = await moviesQuery.OrderByDescending(m => m.CreatedAt).ToListAsync();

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

    // Trang xem phim — tăng ViewCount + load đúng Episode
    public async Task<IActionResult> Watch(int id, int? ep)
    {
        var movie = await _context.Movies.Include(m => m.Reviews).ThenInclude(r => r.User).FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        // Tăng ViewCount
        movie.ViewCount = (movie.ViewCount ?? 0) + 1;
        await _context.SaveChangesAsync();

        var episodes = await _context.Episodes
            .Where(e => e.MovieId == id)
            .OrderBy(e => e.OrderNum)
            .ToListAsync();
        ViewBag.Episodes = episodes;

        // Xác định tập đang xem
        int epNum = ep ?? 1; // Nếu không có ep trên URL thì mặc định là 1
        if (epNum < 1) epNum = 1;
        
        // 5. Tìm tập phim tương ứng
        // Nếu phim có tập, tìm tập theo số thứ tự, không thấy thì lấy tập đầu tiên        
        var currentEp = episodes.Any() 
        ? (episodes.FirstOrDefault(e => e.OrderNum == epNum) ?? episodes.First()) 
        : null;

        ViewBag.CurrentEpisode = currentEp;
        ViewBag.CurrentEpNum = epNum;

        return View(movie);
    }

    // Trang chi tiết phim
    public async Task<IActionResult> Details(int id)
    {
        var movie = await _context.Movies
        .Include(m => m.Genres)
        .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        var episodes = await _context.Episodes.Where(e => e.MovieId == id).ToListAsync();
        ViewBag.Episodes = episodes;

        return View(movie);
    }

    // Trang Category với phân trang
    public async Task<IActionResult> Category(List<string> genres, List<string> countries, List<string> types, List<int> years, int page = 1)
    {
        int pageSize = 20;

        var query = _context.Movies
            .Include(m => m.Genres)
            .Where(m => m.IsActive)
            .AsQueryable();

        if (genres != null && genres.Any())
            query = query.Where(m => m.Genres.Any(g => genres.Contains(g.Slug)));

        if (countries != null && countries.Any())
            query = query.Where(m => countries.Contains(m.Country.Trim()));

        if (years != null && years.Any())
            query = query.Where(m => m.Year.HasValue && years.Contains(m.Year.Value));

        if (types != null && types.Any(t => !string.IsNullOrEmpty(t)))
        {
            query = query.Where(m => 
                (types.Contains("phim-bo") && m.IsSeries) ||
                (types.Contains("phim-le") && !m.IsSeries) ||
                (types.Contains("phim-chieu-rap") && m.IsCinema) ||
                (types.Contains("phim-hoat-hinh") && m.IsAnimation)
            );
        }

        // Đếm sau khi lọc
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
        
        ViewBag.SelectedTypes = types ?? new List<string>();
        ViewBag.AllGenres = await _context.Genres.ToListAsync();
        ViewBag.SelectedGenres = genres ?? new List<string>();
        ViewBag.SelectedCountries = countries ?? new List<string>();
        ViewBag.SelectedYears = years ?? new List<int>();
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalItems = totalItems;

        return View("Category", result ?? new List<Movie>());
    }

    private async Task LoadFilterSideBar(List<string> genres, List<string> countries, List<string> types, List<int> years) 
    {
        ViewBag.AllGenres = await _context.Genres.ToListAsync();
        ViewBag.SelectedGenres = genres ?? new List<string>();
        ViewBag.SelectedCountries = countries ?? new List<string>();
        ViewBag.SelectedTypes = types ?? new List<string>();
        ViewBag.SelectedYears = years ?? new List<int>();
    }

    // Trang cho thể loại phim
    public async Task<IActionResult> Genre(string slug)
    {
        var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Slug == slug);
        if (genre == null) return NotFound();

        var movies = await _context.Movies.Include(m => m.Genres)
        .Where(m => m.Genres.Any(g => g.Slug == slug)).ToListAsync();

        ViewBag.CategoryName = genre.Name;
        return View("Category", movies);
    }

    // Trang cho quốc gia
    [Route("quoc-gia/{name}")]
    public async Task<IActionResult> Country(string name)
    {
        if (string.IsNullOrEmpty(name)) return RedirectToAction("Index");

        string decodedName = System.Net.WebUtility.UrlDecode(name);
        var movies = await _context.Movies
            .Where(m => m.IsActive && m.Country.ToLower() == decodedName.ToLower())
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        ViewBag.CategoryName = "Phim " + decodedName;
        return View("Category", movies);
    }

    // Trang cho phim bộ/ lẻ
    [Route("{type:regex(^(phim-bo|phim-le|phim-chieu-rap)$)}")]
    public async Task<IActionResult> MovieType(string type)
    {
        var moviesQuery = _context.Movies.Where(m => m.IsActive).AsQueryable();

        switch (type)
        {
            case "phim-bo":
                moviesQuery = moviesQuery.Where(m => m.IsSeries == true);
                ViewBag.CategoryName = "Phim Bộ Mới";
                break;
            case "phim-le":
                moviesQuery = moviesQuery.Where(m => m.IsSeries == false);
                ViewBag.CategoryName = "Phim Lẻ Mới";
                break;
            case "phim-chieu-rap":
                moviesQuery = moviesQuery.Where(m => m.IsCinema == true);
                ViewBag.CategoryName = "Phim Chiếu Rạp";
                break;
            case "phim-hoat-hinh":
                moviesQuery = moviesQuery.Where(m => m.IsAnimation == true);
                ViewBag.CategoryName = "Phim Hoạt Hình";
                break;
        }

        var movies = await moviesQuery.OrderByDescending(m => m.CreatedAt).ToListAsync();
        return View("Category", movies);
    }

    // Thanh tìm kiếm gợi ý
    [HttpGet]
    public async Task<IActionResult> Suggest(string term)
    {
        if (string.IsNullOrEmpty(term)) return Ok(new List<object>());

        var movies = await _context.Movies
        .Where(m => m.Title.Contains(term) && m.IsActive)
        .Take(5)
        .Select(m => new {
            title = m.Title,
            slug = m.Slug,
            poster = m.PosterUrl,
            year = m.Year
        })
        .ToListAsync();
        return Ok(movies);
    }

    // ============ BOOKMARK / WATCHLIST ============

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ToggleBookmark(int movieId)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);

        if (string.IsNullOrEmpty(email))
        return Json(new { success = false, message = "Không tìm thấy thông tin Email" });

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
        {
            // Nếu không thấy, nghĩa là ông giáo chưa lưu User này vào DB lúc họ Login
            return Json(new { success = false, message = "Tài khoản chưa được đồng bộ với hệ thống" });
        }

        int userId = user.Id;

        var existing = await _context.Bookmarks
        .FirstOrDefaultAsync(b => b.UserId == userId && b.MovieId == movieId);

        if (existing != null)
        {
            _context.Bookmarks.Remove(existing);
            await _context.SaveChangesAsync();
            return Json(new { success = true, bookmarked = false, message = "Đã xóa khỏi danh sách" });
        }
        else
        {
            _context.Bookmarks.Add(new Bookmark { UserId = userId, MovieId = movieId });
            await _context.SaveChangesAsync();
            return Json(new { success = true, bookmarked = true, message = "Đã thêm vào danh sách" });
        }
    }

    [HttpGet]
    public async Task<IActionResult> IsBookmarked(int movieId)
    {
        // 1. Lấy Email từ "thẻ bài" Google của người dùng
        var email = User.FindFirstValue(ClaimTypes.Email);

        // Nếu chưa đăng nhập (Email rỗng) thì chắc chắn là chưa Bookmark
        if (string.IsNullOrEmpty(email))
            return Json(new { bookmarked = false });

        // 2. Tìm xem ông giáo này là ai trong bảng Users của mình
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        // Nếu không thấy User trong DB, coi như chưa bookmark
        if (user == null)
            return Json(new { bookmarked = false });

        // 3. Giờ đã có Id chuẩn (kiểu int), kiểm tra trong bảng Bookmarks
        var exists = await _context.Bookmarks.AnyAsync(b => b.UserId == user.Id && b.MovieId == movieId);

        return Json(new { bookmarked = exists });
    }

    [Authorize]
    public async Task<IActionResult> MyBookmarks()
    {
        // 1. Lấy Email của người dùng đang đăng nhập qua Google
        var email = User.FindFirstValue(ClaimTypes.Email);
        
        if (string.IsNullOrEmpty(email)) 
            return RedirectToAction("Login", "Auth");

        // 2. Tìm User trong Database của mình để lấy ID chuẩn (kiểu int)
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null) 
        {
            // Nếu không thấy User, có thể họ chưa được đồng bộ. 
            // Trả về danh sách trống hoặc thông báo lỗi.
            ViewBag.CategoryName = "Phim Đã Lưu Của Tôi";
            return View("Category", new List<Movie>());
        }

        // 3. Truy vấn danh sách phim dựa trên UserId (int) lấy từ DB
        var movies = await _context.Bookmarks
            .Where(b => b.UserId == user.Id) // Dùng Id từ object user vừa tìm được
            .Include(b => b.Movie)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => b.Movie)
            .ToListAsync();

        ViewBag.CategoryName = "Phim Đã Lưu Của Tôi";
        
        // Đảm bảo view "Category" của ông giáo nhận vào là IEnumerable<Movie>
        return View("Category", movies);
    }

    // ============ USER PROFILE ============

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var userIdStr = User.FindFirstValue("UserId");
        var email = User.FindFirstValue(ClaimTypes.Email);
        
        User user = null;
        if (!string.IsNullOrEmpty(userIdStr))
            user = await _context.Users.FindAsync(int.Parse(userIdStr));
        else if (!string.IsNullOrEmpty(email))
            user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null) return RedirectToAction("Login", "Auth");

        var bookmarkCount = await _context.Bookmarks.CountAsync(b => b.UserId == user.Id);
        ViewBag.BookmarkCount = bookmarkCount;

        return View(user);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> UpdateProfile(string fullName)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) return RedirectToAction("Login", "Auth");

        if (!string.IsNullOrEmpty(fullName))
        {
            user.FullName = fullName;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Profile");
    }

    // Hàm tạo slug từ tiếng Việt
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
