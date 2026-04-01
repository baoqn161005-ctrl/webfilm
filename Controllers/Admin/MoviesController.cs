using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webfilm.Controllers;
using webfilm.Models;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Movies;

namespace webfilm.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class MoviesController : AppController
{
    private readonly WebFilmDbContext _context;
    private readonly IMovieAdminService _movieAdminService;
    private readonly IMovieFilterService _movieFilterService;
    private readonly ILogger<MoviesController> _logger;

    public MoviesController(
        WebFilmDbContext context,
        IMovieAdminService movieAdminService,
        IMovieFilterService movieFilterService,
        ILogger<MoviesController> logger)
    {
        _context = context;
        _movieAdminService = movieAdminService;
        _movieFilterService = movieFilterService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string[] genres, int[] years, string[] types, string searchString, string[] countries, int page = 1)
    {
        int pageSize = 20;
        ViewBag.AllGenres = await _context.Genres.ToListAsync();

        var moviesQuery = _movieFilterService.Apply(
            _context.Movies.Include(m => m.Genres).AsQueryable(),
            new MovieFilterOptions
            {
                Genres = genres,
                Countries = countries,
                Types = types,
                Years = years,
                SearchString = searchString,
                NormalizeGenreSlug = true
            });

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
        var model = await _movieAdminService.CreateFormAsync();

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return ErrorJson("Du lieu chua chuan!", errors);
        }

        try
        {
            await _movieAdminService.CreateMovieAsync(model);
            return SuccessJson("Them phim moi thanh cong!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create movie");
            return ErrorJson("Loi he thong: " + ex.Message);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("Admin/DeleteMovieDirect/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return ErrorJson("Khong tim thay phim!");
        }

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted movie {MovieId} via direct delete action", id);
        return SuccessJson("Da xoa phim thanh cong!");
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var movie = await _movieAdminService.GetMovieFormAsync(id.Value);
        if (movie == null) return NotFound();

        return PartialView(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MovieFormViewModel model)
    {
        if (id != model.Id) return ErrorJson("ID khong khop!");

        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            return ErrorJson("Du lieu khong hop le!", errors);
        }

        try
        {
            var updated = await _movieAdminService.UpdateMovieAsync(id, model);
            if (!updated) return ErrorJson("Khong tim thay phim!");
            return SuccessJson("Cap nhat thanh cong!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update movie {MovieId}", id);
            return ErrorJson("Loi he thong: " + ex.Message);
        }
    }
}
