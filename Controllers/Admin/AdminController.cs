using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webfilm.Controllers;
using webfilm.Models;

namespace webfilm.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class AdminController : AppController
{
    private readonly WebFilmDbContext _context;
    private readonly ILogger<AdminController> _logger;

    public AdminController(WebFilmDbContext context, ILogger<AdminController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> ManageMovies(int page = 1)
    {
        return PartialView();
    }

    public IActionResult ManageUsers()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        try
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                _logger.LogWarning("Movie {MovieId} not found for admin deletion", id);
                return ErrorJson("Không tìm thấy phim này!");
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Admin deleted movie {MovieId}", id);
            return SuccessJson("Đã xóa phim thành công!");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete movie {MovieId}", id);
            return ErrorJson(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetMovieListTable(string search, int page = 1)
    {
        int pageSize = 10;

        var query = _context.Movies
            .Include(m => m.MovieGenres)
            .ThenInclude(mg => mg.Genre)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(m => m.Title.Contains(search) || (m.Director != null && m.Director.Contains(search)));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        if (page < 1) page = 1;
        if (page > totalPages && totalPages > 0) page = totalPages;

        var items = await query
            .OrderByDescending(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.SearchQuery = search;

        return PartialView("~/Views/Movies/_MovieListPartial.cshtml", items);
    }
}
