using webfilm.Models;

namespace webfilm.Services.Interfaces;

public interface IMagicLinkService
{
    Task<MagicLinkRequestResult> CreateOrRefreshAsync(string email);
    Task<User?> FindValidUserAsync(string token, string email);
    Task<User?> FindByTokenAsync(string token, string email);
    Task ClearTokenAsync(User user);
}

public record MagicLinkRequestResult(User User, string Token);
