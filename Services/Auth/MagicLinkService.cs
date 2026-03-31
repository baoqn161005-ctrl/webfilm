using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;

namespace webfilm.Services.Auth;

public class MagicLinkService : IMagicLinkService
{
    private readonly WebFilmDbContext _context;

    public MagicLinkService(WebFilmDbContext context)
    {
        _context = context;
    }

    public async Task<MagicLinkRequestResult> CreateOrRefreshAsync(string email)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null)
        {
            user = new User
            {
                Email = email,
                FullName = email.Split('@')[0],
                CreatedAt = DateTime.Now,
                Provider = "MagicLink",
                Avatar = "/images/default-avatar.png",
                Role = "Customer"
            };
            _context.Users.Add(user);
        }

        var token = Guid.NewGuid().ToString();
        user.MagicLinkToken = token;
        user.MagicLinkExpiry = DateTime.Now.AddMinutes(15);
        await _context.SaveChangesAsync();

        return new MagicLinkRequestResult(user, token);
    }

    public Task<User?> FindValidUserAsync(string token, string email)
    {
        return _context.Users.FirstOrDefaultAsync(u =>
            u.Email == email &&
            u.MagicLinkToken == token &&
            u.MagicLinkExpiry > DateTime.Now);
    }

    public Task<User?> FindByTokenAsync(string token, string email)
    {
        return _context.Users.FirstOrDefaultAsync(u =>
            u.Email == email &&
            u.MagicLinkToken == token);
    }

    public async Task ClearTokenAsync(User user)
    {
        user.MagicLinkToken = null;
        user.MagicLinkExpiry = null;
        await _context.SaveChangesAsync();
    }
}
