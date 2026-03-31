using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;

namespace webfilm.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class EpisodesController : Controller
{
    private readonly WebFilmDbContext _context;

    public EpisodesController(WebFilmDbContext context)
    {
        _context = context;
    }

    public IActionResult Create(int movieId)
    {
        ViewBag.MovieId = movieId;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Episode episode)
    {
        if (ModelState.IsValid)
        {
            if (episode.VideoUrl.Contains("youtube.com/watch?v="))
            {
                episode.VideoUrl = episode.VideoUrl.Replace("watch?v=", "embed/");
            }

            _context.Add(episode);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Movies", new { id = episode.MovieId });
        }
        return View(episode);
    }
}
