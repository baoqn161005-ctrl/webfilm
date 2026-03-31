using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Controllers.Public;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Movies;

namespace webfilm.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class MoviesController : Controller
{
    private readonly WebFilmDbContext _context;
    private readonly IMovieAdminService _movieAdminService;

    public MoviesController(WebFilmDbContext context, IMovieAdminService movieAdminService)
    {
        _context = context;
        _movieAdminService = movieAdminService;
    }

    public async Task<IActionResult> Index(string[] genres, int[] years, string[] types, string searchString, string[] countries, int page = 1)
    {
        int pageSize = 20;
        ViewBag.AllGenres = await _context.Genres.ToListAsync();

        var moviesQuery = _context.Movies
        .Include(m => m.Genres)
        .AsQueryable();

        if (genres != null && genres.Length > 0)
        {
            moviesQuery = moviesQuery.Where(m => m.Genres.Any(g =>
                genres.Select(sel => sel.ToLower()).Contains(g.Slug.ToLower())
            ));
        }
        if (countries != null && countries.Length > 0)
        {
            moviesQuery = moviesQuery.Where(m => countries.Contains(m.Country));
        }

        if (!string.IsNullOrEmpty(searchString))
        {
            moviesQuery = moviesQuery.Where(m => m.Title.Contains(searchString));
        }

        if (years != null && years.Length > 0)
        {
            moviesQuery = moviesQuery.Where(m => m.Year.HasValue && years.Contains(m.Year.Value));
        }

        if (types != null && types.Length > 0)
        {
            if (types.Contains("phim-bo")) moviesQuery = moviesQuery.Where(m => m.IsSeries == true);
            if (types.Contains("phim-le")) moviesQuery = moviesQuery.Where(m => m.IsSeries == false);
            if (types.Contains("phim-chieu-rap")) moviesQuery = moviesQuery.Where(m => m.IsCinema == true);
            if (types.Contains("phim-hoat-hinh")) moviesQuery = moviesQuery.Where(m => m.IsAnimation == true);
        }

        int totalMovies = await moviesQuery.CountAsync();
        ViewBag.SelectedGenres = genres?.ToList();
        ViewBag.SelectedYears = years?.ToList();
        ViewBag.SelectedTypes = types?.ToList();
        ViewBag.CurrentSearch = searchString;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalMovies / (double)pageSize);

        var movies = await moviesQuery
        .OrderByDescending(m => m.Id)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("_MovieListPartial", movies);
        }

        return View(movies);
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _context.Movies
        .Include(m => m.Episodes)
        .Include(m => m.Genres)
        .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        return View(movie);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.GenreList = await _movieAdminService.GetGenreMultiSelectListAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView(new MovieFormViewModel());

        return View(new MovieFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _movieAdminService.CreateMovieAsync(model);
                return Json(new { success = true, message = "Them phim moi thanh cong!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Loi he thong: " + ex.Message });
            }
        }

        var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
        return Json(new { success = false, message = "Du lieu chua chuan!", errors = errors });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _movieAdminService.GetMovieFormAsync(id.Value);
        if (movie == null) return NotFound();

        ViewBag.GenreList = await _movieAdminService.GetGenreMultiSelectListAsync(movie.SelectedGenreIds);
        return PartialView(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MovieFormViewModel model)
    {
        if (id != model.Id) return Json(new { success = false, message = "ID khong khop!" });

        if (ModelState.IsValid)
        {
            try
            {
                var updated = await _movieAdminService.UpdateMovieAsync(id, model);
                if (!updated) return Json(new { success = false, message = "Khong tim thay phim!" });
                return Json(new { success = true, message = "Cap nhat thanh cong!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Loi he thong: " + ex.Message });
            }
        }
        var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);

        return Json(new { success = false, message = "Du lieu khong hop le!", errors = errors });
    }
}
