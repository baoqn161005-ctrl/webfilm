namespace webfilm.Services.Interfaces;

public interface IFileStorageService
{
    Task<string> SavePosterAsync(IFormFile posterFile);
}
