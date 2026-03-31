using System.Security.Claims;
using webfilm.Models;

namespace webfilm.Services.Interfaces;

public interface IAuthSessionService
{
    ClaimsPrincipal CreatePrincipal(User user);
    Task SignInAsync(HttpContext httpContext, User user, bool isPersistent = true);
}
