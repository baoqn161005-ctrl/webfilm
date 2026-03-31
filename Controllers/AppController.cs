using Microsoft.AspNetCore.Mvc;
using webfilm.Infrastructure.Helpers;

namespace webfilm.Controllers;

public abstract class AppController : Controller
{
    protected JsonResult SuccessJson(string message, object? data = null)
    {
        return Json(AjaxResponse.Ok(message, data));
    }

    protected JsonResult ErrorJson(string message, object? errors = null, object? data = null)
    {
        return Json(AjaxResponse.Fail(message, errors, data));
    }
}
