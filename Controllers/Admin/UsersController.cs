using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webfilm.Controllers;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Admin;

namespace webfilm.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class UsersController : AppController
{
    private readonly IUserAdminService _userAdminService;

    public UsersController(IUserAdminService userAdminService)
    {
        _userAdminService = userAdminService;
    }

    [Route("Admin/ManageUsers")]
    public async Task<IActionResult> ManageUsers()
    {
        var users = await _userAdminService.GetAllAsync();
        return PartialView("~/Views/Users/ManageUsers.cshtml", users);
    }

    [HttpGet]
    [Route("Admin/CreateUser")]
    public async Task<IActionResult> Create()
    {
        var model = await _userAdminService.CreateFormAsync();
        return PartialView("~/Views/Users/Create.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("Admin/CreateUser")]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (!ModelState.IsValid) return ErrorJson("D? li?u không h?p l?, ki?m tra l?i nhé!");

        var result = await _userAdminService.CreateAsync(model);
        return result.Success ? SuccessJson(result.Message) : ErrorJson(result.Message);
    }

    [HttpGet]
    [Route("Admin/EditUser/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _userAdminService.GetFormAsync(id);
        if (model == null) return NotFound();

        return PartialView("~/Views/Users/Edit.cshtml", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("Admin/EditUser/{id:int}")]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model)
    {
        if (id != model.Id) return ErrorJson("ID không kh?p!");
        if (!ModelState.IsValid) return ErrorJson("D? li?u không h?p l?, ki?m tra l?i nhé!");

        var result = await _userAdminService.UpdateAsync(id, model);
        return result.Success ? SuccessJson(result.Message) : ErrorJson(result.Message);
    }

    [HttpPost]
    [Route("Admin/DeleteUser/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _userAdminService.DeleteAsync(id);
        return result.Success ? SuccessJson(result.Message) : ErrorJson(result.Message);
    }
}
