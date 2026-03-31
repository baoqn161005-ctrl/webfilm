using webfilm.ViewModels.Users;

namespace webfilm.Services.Interfaces;

public interface IUserProfileService
{
    Task<ProfileViewModel?> GetProfileAsync(string? userId, string? email);
    Task<bool> UpdateProfileAsync(string? email, string? fullName);
}
