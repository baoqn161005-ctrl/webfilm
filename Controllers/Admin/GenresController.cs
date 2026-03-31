using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webfilm.Controllers;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Admin;

namespace webfilm.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class GenresController : AppController
{
    private readonly IGenreAdminService _genreAdminService;

    public GenresController(IGenreAdminService genreAdminService)
    {
        _genreAdminService = genreAdminService;
    }

    [Route("Admin/ManageGenres")]
    public async Task<IActionResult> ManageGenres()
    {
        var genres = await _genreAdminService.GetAllAsync();
        return PartialView("~/Views/Admin/ManageGenres.cshtml", genres);
    }

    [Route("Admin/CreateGenre")]
    public async Task<IActionResult> Create()
    {
        var model = await _genreAdminService.CreateFormAsync();
        return PartialView("~/Views/Genres/Create.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("Admin/CreateGenre")]
    public async Task<IActionResult> Create(GenreFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return ErrorJson("D? li?u không h?p l?, ki?m tra l?i nhé!");
        }

        var result = await _genreAdminService.CreateAsync(model);
        return result.Success ? SuccessJson(result.Message) : ErrorJson(result.Message);
    }

    [HttpGet]
    [Route("Admin/EditGenre/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _genreAdminService.GetFormAsync(id);
        if (model == null) return NotFound();

        return PartialView("~/Views/Genres/Edit.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("Admin/EditGenre/{id:int}")]
    public async Task<IActionResult> Edit(int id, GenreFormViewModel model)
    {
        if (id != model.Id) return ErrorJson("ID không kh?p!");
        if (!ModelState.IsValid) return ErrorJson("D? li?u không h?p l?, ki?m tra l?i nhé!");

        var result = await _genreAdminService.UpdateAsync(id, model);
        return result.Success ? SuccessJson(result.Message) : ErrorJson(result.Message);
    }

    [HttpPost]
    [Route("Admin/DeleteGenre/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _genreAdminService.DeleteAsync(id);
        return result.Success ? SuccessJson(result.Message) : ErrorJson(result.Message);
    }
}
