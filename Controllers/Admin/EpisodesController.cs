using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Admin;

namespace webfilm.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class EpisodesController : Controller
{
    private readonly IEpisodeAdminService _episodeAdminService;
    private readonly ILogger<EpisodesController> _logger;

    public EpisodesController(IEpisodeAdminService episodeAdminService, ILogger<EpisodesController> logger)
    {
        _episodeAdminService = episodeAdminService;
        _logger = logger;
    }

    public async Task<IActionResult> Create(int movieId)
    {
        var model = await _episodeAdminService.CreateFormAsync(movieId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EpisodeFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _episodeAdminService.CreateAsync(model);
        if (!result.Success)
        {
            _logger.LogWarning("Failed to create episode for movie {MovieId}: {Message}", model.MovieId, result.Message);
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        _logger.LogInformation("Created episode for movie {MovieId} with title {EpisodeTitle}", model.MovieId, model.Title);
        return RedirectToAction("Details", "Movies", new { id = model.MovieId });
    }
}

