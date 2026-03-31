using webfilm.Models;

namespace webfilm.Services.Interfaces;

public interface ICurrentUserService
{
    string? GetEmail();
    Task<User?> GetUserAsync();
    Task<int?> GetUserIdAsync();
}
