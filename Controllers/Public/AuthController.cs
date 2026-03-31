using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using webfilm.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Facebook;
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using webfilm.Hubs;
using webfilm.Services.Interfaces;

namespace webfilm.Controllers.Public;

public class AuthController : Controller
{
    private readonly WebFilmDbContext _context;
    private readonly IEmailSender _emailSender;
    private readonly IHubContext<LoginHub> _hubContext;

    public AuthController(WebFilmDbContext context, IEmailSender emailSender, IHubContext<LoginHub> hubContext)
    {
        _context = context;
        _emailSender = emailSender;
        _hubContext = hubContext;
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

        var claims = result.Principal.Identities.FirstOrDefault().Claims;
        var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
        var avatar = claims.FirstOrDefault(c => c.Type == "picture")?.Value ?? "";
        var providerKey = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        var provider = result.Properties.Items[".AuthScheme"];

        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
        {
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
        }

        var claimsForApp = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.FullName ?? ""),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("Avatar", user.Avatar ?? "")
        };

        var claimsIdentity = new ClaimsIdentity(claimsForApp, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            new AuthenticationProperties { IsPersistent = true });

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity.IsAuthenticated)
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

        var user = _context.Users.FirstOrDefault(u => u.Email == email);

        if (user == null)
        {
            user = new User
            {
                Email = email,
                FullName = email.Split('@')[0],
                CreatedAt = DateTime.Now,
                Provider = "MagicLink",
                Avatar = "/images/default-avatar.png"
            };
            _context.Users.Add(user);
        }

        string token = Guid.NewGuid().ToString();
        user.MagicLinkToken = token;
        user.MagicLinkExpiry = DateTime.Now.AddMinutes(15);

        await _context.SaveChangesAsync();

        var callbackUrl = Url.Action("VerifyMagicLink", "Auth",
            new { token, email },
            protocol: Request.Scheme);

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
        var user = _context.Users.FirstOrDefault(u =>
            u.Email == email &&
            u.MagicLinkToken == token &&
            u.MagicLinkExpiry > DateTime.Now);

        if (user == null)
        {
            return Content("Link khong hop le hoac da het han.");
        }

        user.MagicLinkToken = null;
        user.MagicLinkExpiry = null;
        await _context.SaveChangesAsync();

        var claims = new List<Claim> {
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("UserId", user.Id.ToString())
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

        await _hubContext.Clients.Group(email).SendAsync("LoginSuccess");
        return Content("Dang nhap thanh cong!");
    }

    [HttpGet]
    public async Task<IActionResult> FinalLogin(string token, string email)
    {
        var user = _context.Users.FirstOrDefault(u =>
            u.Email == email && u.MagicLinkToken == token);

        if (user != null)
        {
            user.MagicLinkToken = null;
            user.MagicLinkExpiry = null;
            await _context.SaveChangesAsync();

            var claims = new List<Claim> {
                new Claim(ClaimTypes.Name, user.FullName ?? ""),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("UserId", user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }
        return RedirectToAction("Login");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
