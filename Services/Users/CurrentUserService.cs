using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;

namespace webfilm.Services.Users;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly WebFilmDbContext _context;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor, WebFilmDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }

    public string? GetEmail()
    {
        return _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email);
    }

    public async Task<User?> GetUserAsync()
    {
        var email = GetEmail();
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<int?> GetUserIdAsync()
    {
        var user = await GetUserAsync();
        return user?.Id;
    }
}
