using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using webfilm.Controllers;
using webfilm.Hubs;
using webfilm.Models;
using webfilm.Services.Interfaces;

namespace webfilm.Controllers.Public;

public class AuthController : AppController
{
    private readonly WebFilmDbContext _context;
    private readonly IEmailSender _emailSender;
    private readonly IHubContext<LoginHub> _hubContext;
    private readonly IAuthSessionService _authSessionService;
    private readonly IMagicLinkService _magicLinkService;

    public AuthController(
        WebFilmDbContext context,
        IEmailSender emailSender,
        IHubContext<LoginHub> hubContext,
        IAuthSessionService authSessionService,
        IMagicLinkService magicLinkService)
    {
        _context = context;
        _emailSender = emailSender;
        _hubContext = hubContext;
        _authSessionService = authSessionService;
        _magicLinkService = magicLinkService;
    }

    public IActionResult ExternalLogin(string provider)
    {
        var properties = new AuthenticationProperties { RedirectUri = Url.Action("Callback") };
        return Challenge(properties, provider);
    }

    public async Task<IActionResult> Callback()
    {
        var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        if (!result.Succeeded) return RedirectToAction("Login", "Auth");

        var claims = result.Principal?.Identities.FirstOrDefault()?.Claims.ToList() ?? new List<Claim>();
        var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        if (string.IsNullOrWhiteSpace(email))
        {
            return RedirectToAction("Login", "Auth");
        }

        var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
        var avatar = claims.FirstOrDefault(c => c.Type == "picture")?.Value ?? string.Empty;
        var providerKey = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        var provider = result.Properties?.Items[".AuthScheme"];

        var user = await EnsureExternalUserAsync(email, name, avatar, provider, providerKey);
        await _authSessionService.SignInAsync(HttpContext, user);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> SendMagicLink(string email)
    {
        if (string.IsNullOrEmpty(email)) return RedirectToAction("Index", "Home");

        var result = await _magicLinkService.CreateOrRefreshAsync(email);
        var callbackUrl = Url.Action("VerifyMagicLink", "Auth", new { token = result.Token, email }, protocol: Request.Scheme);

        string mailBody = $@"
            <div style='font-family: Arial; padding: 20px; border: 1px solid #ddd;'>
                <h2>Chao ong giao!</h2>
                <p>Bam vao nut duoi day de dang nhap vao Web Film nhe. Link nay chi co tac dung trong 15 phut.</p>
                <a href='{callbackUrl}' style='padding: 10px 20px; background: #e50914; color: white; text-decoration: none; border-radius: 5px;'>DANG NHAP NGAY</a>
                <p style='margin-top: 20px; color: #888;'>Neu khong phai ong yeu cau, hay bo qua email nay.</p>
            </div>";

        await _emailSender.SendEmailAsync(email, "Link dang nhap than ky tu WebFilm", mailBody);

        ViewBag.Link = callbackUrl;
        ViewBag.Email = email;
        return View("ConfirmEmailSent");
    }

    [HttpGet]
    public async Task<IActionResult> VerifyMagicLink(string token, string email)
    {
        var user = await _magicLinkService.FindValidUserAsync(token, email);
        if (user == null)
        {
            return Content("Link khong hop le hoac da het han.");
        }

        await _authSessionService.SignInAsync(HttpContext, user);
        await _hubContext.Clients.Group(email).SendAsync("LoginSuccess", token);
        return Content("Dang nhap thanh cong!");
    }

    [HttpGet]
    public async Task<IActionResult> FinalLogin(string token, string email)
    {
        var user = await _magicLinkService.FindByTokenAsync(token, email);
        if (user == null)
        {
            return RedirectToAction("Login");
        }

        await _magicLinkService.ClearTokenAsync(user);
        await _authSessionService.SignInAsync(HttpContext, user);
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    private async Task<User> EnsureExternalUserAsync(string email, string? name, string avatar, string? provider, string? providerKey)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user != null)
        {
            return user;
        }

        user = new User
        {
            Email = email,
            FullName = name,
            Avatar = avatar,
            Provider = provider,
            ProviderKey = providerKey,
            Role = "Customer"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }
}
