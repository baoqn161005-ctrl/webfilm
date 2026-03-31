using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Admin;

namespace webfilm.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class EpisodesController : Controller
{
    private readonly IEpisodeAdminService _episodeAdminService;

    public EpisodesController(IEpisodeAdminService episodeAdminService)
    {
        _episodeAdminService = episodeAdminService;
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
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        return RedirectToAction("Details", "Movies", new { id = model.MovieId });
    }
}
