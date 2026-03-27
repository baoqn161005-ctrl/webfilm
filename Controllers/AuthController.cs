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


public class AuthController : Controller
{
    private readonly WebFilmDbContext _context; // Thay bằng DbContext của ông
    private readonly EmailSender _emailSender;
    private readonly IHubContext<LoginHub> _hubContext;
    public AuthController(WebFilmDbContext context, EmailSender emailSender, IHubContext<LoginHub> hubContext) 
    {
        _context = context;
        _emailSender = emailSender;
        _hubContext = hubContext;
    }
    // 1. Gọi đăng nhập (Provider là Google hoặc Facebook)
    public IActionResult ExternalLogin(string provider)
    {
        var properties = new AuthenticationProperties { RedirectUri = Url.Action("Callback") };
        return Challenge(properties, provider);
    }

    // 2. Nơi nhận dữ liệu trả về
    public async Task<IActionResult> Callback()
    {
        var result = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        if (!result.Succeeded) return RedirectToAction("Login", "Auth");

        // Lấy thông tin từ "ông lớn" trả về
        var claims = result.Principal.Identities.FirstOrDefault().Claims;
        var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
        var avatar = claims.FirstOrDefault(c => c.Type == "picture")?.Value ?? ""; // Google dùng "picture"
        var providerKey = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        var provider = result.Properties.Items[".AuthScheme"];

        // KIỂM TRA & TỰ ĐỘNG ĐĂNG KÝ
        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
        {
            user = new User { 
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
            new Claim(ClaimTypes.Role, user.Role), // <--- CÁI NHÃN ADMIN NẰM Ở ĐÂY!
            new Claim("Avatar", user.Avatar ?? "")
        };

        var claimsIdentity = new ClaimsIdentity(claimsForApp, CookieAuthenticationDefaults.AuthenticationScheme);
    
        // Đăng nhập lại để "ghi đè" Cookie của Google bằng Cookie của App mình
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            new AuthenticationProperties { IsPersistent = true }); // Lưu đăng nhập

        return RedirectToAction("Index", "Home");
    }

    // Đây là hàm để hiện cái Form nhập Email
    [HttpGet]
    public IActionResult Login()
    {
        // Nếu người dùng đã đăng nhập rồi thì cho về Home luôn, khỏi đăng nhập lại
        if (User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    //Gửi Magic Link qua email
    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> SendMagicLink(string email)
    {
        if (string.IsNullOrEmpty(email)) return RedirectToAction("Index", "Home");

        // 1. Kiểm tra xem User đã có trong DB chưa
        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        
        if (user == null)
        {
            // 2. Nếu chưa có thì tự động tạo mới (Auto-Register)
            user = new User 
            { 
                Email = email, 
                FullName = email.Split('@')[0], // Tạm lấy tên là phần trước @
                CreatedAt = DateTime.Now,
                Provider = "MagicLink",
                Avatar = "/images/default-avatar.png"
            };
            _context.Users.Add(user);
            
        }

        // --- LOGIC GỬI MAIL SẼ Ở ĐÂY ---
        // Tạm thời, để ông test được ngay, tôi sẽ cho "Đăng nhập luôn" 
        // (Lưu ý: Sau này phải sửa lại thành gửi Mail để bảo mật nhé)
        string token = Guid.NewGuid().ToString(); // Tạo token ngẫu nhiên
        user.MagicLinkToken = token;
        user.MagicLinkExpiry = DateTime.Now.AddMinutes(15); // Token có hiệu lực 15 phút

        await _context.SaveChangesAsync();

        //Tạo đường dẫn
        string myIp = "10.21.6.41"; // Thay bằng IP của ông giáo
        string port = "5265"; // Cổng web đang chạy
        var callbackUrl = $"http://{myIp}:{port}/Auth/VerifyMagicLink?token={token}&email={email}";

        // GỬI MAIL THẬT ĐÂY RỒI!
        string mailBody = $@"
            <div style='font-family: Arial; padding: 20px; border: 1px solid #ddd;'>
                <h2>Chào ông giáo!</h2>
                <p>Bấm vào nút dưới đây để đăng nhập vào Web Film nhé. Link này chỉ có tác dụng trong 15 phút.</p>
                <a href='{callbackUrl}' style='padding: 10px 20px; background: #e50914; color: white; text-decoration: none; border-radius: 5px;'>ĐĂNG NHẬP NGAY</a>
                <p style='margin-top: 20px; color: #888;'>Nếu không phải ông yêu cầu, hãy bỏ qua email này.</p>
            </div>";

        await _emailSender.SendEmailAsync(email, "Link đăng nhập thần kỳ từ WebFilm", mailBody);
        var claims = new List<Claim> {
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("UserId", user.Id.ToString())
        };

        // Tạm thời return về một trang thông báo để ông biết link là gì
        ViewBag.Link = callbackUrl; 
        ViewBag.Email = email;
        return View("ConfirmEmailSent");
    }

    [HttpGet]
    public async Task<IActionResult> VerifyMagicLink(string token, string email)
    {
        // Tìm User khớp cả Email và Token, và link phải còn hạn
        var user = _context.Users.FirstOrDefault(u => 
            u.Email == email && 
            u.MagicLinkToken == token && 
            u.MagicLinkExpiry > DateTime.Now);

        if (user == null)
        {
            return Content("Link không hợp lệ hoặc đã hết hạn rồi ông giáo ạ!");
        }

        // Xóa Token sau khi dùng xong (Chỉ cho dùng 1 lần)
        user.MagicLinkToken = null;
        user.MagicLinkExpiry = null;
        await _context.SaveChangesAsync();

        // ĐĂNG NHẬP CHÍNH THỨC (Đoạn này copy từ code cũ của ông qua)
        var claims = new List<Claim> {
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("UserId", user.Id.ToString())
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

        await _hubContext.Clients.Group(email).SendAsync("LoginSuccess");
        return Content("Đăng nhập thành công! Ông giáo nhìn lại Laptop xem nó tự vào trang chủ chưa kìa?");

    }

    // Hàm này là để "finalize" việc đăng nhập sau khi người dùng bấm vào link trong email
    [HttpGet]
    public async Task<IActionResult> FinalLogin(string token, string email)
    {
        var user = _context.Users.FirstOrDefault(u => 
            u.Email == email && u.MagicLinkToken == token);

        if (user != null)
        {
            // Xóa token để không dùng lại được nữa
            user.MagicLinkToken = null;
            user.MagicLinkExpiry = null;
            await _context.SaveChangesAsync();

            // CẤP COOKIE CHO LAPTOP Ở ĐÂY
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