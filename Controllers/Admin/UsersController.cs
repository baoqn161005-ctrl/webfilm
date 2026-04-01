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
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserAdminService userAdminService, ILogger<UsersController> logger)
    {
        _userAdminService = userAdminService;
        _logger = logger;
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
        if (!ModelState.IsValid) return ErrorJson("Dữ liệu không hợp lệ, kiểm tra lại nhé!");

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
        if (id != model.Id) return ErrorJson("ID không khớp!");
        if (!ModelState.IsValid) return ErrorJson("Dữ liệu không hợp lệ, kiểm tra lại nhé!");

        var result = await _userAdminService.UpdateAsync(id, model);
        return result.Success ? SuccessJson(result.Message) : ErrorJson(result.Message);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("Admin/DeleteUser/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _userAdminService.DeleteAsync(id);
        if (result.Success)
        {
            _logger.LogInformation("Admin deleted user {UserId}", id);
        }
        else
        {
            _logger.LogWarning("Admin failed to delete user {UserId}: {Message}", id, result.Message);
        }

        return result.Success ? SuccessJson(result.Message) : ErrorJson(result.Message);
    }
}

