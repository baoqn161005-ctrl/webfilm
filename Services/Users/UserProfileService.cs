using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Users;

namespace webfilm.Services.Users;

public class UserProfileService : IUserProfileService
{
    private readonly WebFilmDbContext _context;

    public UserProfileService(WebFilmDbContext context)
    {
        _context = context;
    }

    public async Task<ProfileViewModel?> GetProfileAsync(string? userId, string? email)
    {
        User? user = null;

        if (!string.IsNullOrWhiteSpace(userId) && int.TryParse(userId, out var parsedId))
        {
            user = await _context.Users.FindAsync(parsedId);
        }
        else if (!string.IsNullOrWhiteSpace(email))
        {
            user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        if (user == null) return null;

        var bookmarkCount = await _context.Bookmarks.CountAsync(b => b.UserId == user.Id);

        return new ProfileViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Avatar = user.Avatar,
            Provider = user.Provider,
            Role = user.Role,
            CreatedAt = user.CreatedAt,
            BookmarkCount = bookmarkCount
        };
    }

    public async Task<bool> UpdateProfileAsync(string? email, string? fullName)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) return false;

        if (!string.IsNullOrWhiteSpace(fullName))
        {
            user.FullName = fullName;
            await _context.SaveChangesAsync();
        }

        return true;
    }
}
