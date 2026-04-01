using webfilm.Services.Interfaces;

namespace webfilm.Services.Storage;

public class LocalFileStorageService : IFileStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "image/webp"
    };

    private const long MaxPosterSizeBytes = 5 * 1024 * 1024;

    public async Task<string> SavePosterAsync(IFormFile posterFile)
    {
        ValidatePosterFile(posterFile);

        var safeExtension = Path.GetExtension(posterFile.FileName);
        var fileName = $"{Guid.NewGuid()}{safeExtension}";
        var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "posters");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        var filePath = Path.Combine(folderPath, fileName);
        await using var stream = new FileStream(filePath, FileMode.Create);
        await posterFile.CopyToAsync(stream);

        return $"/uploads/posters/{fileName}";
    }

    private static void ValidatePosterFile(IFormFile posterFile)
    {
        if (posterFile.Length <= 0)
        {
            throw new InvalidOperationException("File poster không hợp lệ.");
        }

        if (posterFile.Length > MaxPosterSizeBytes)
        {
            throw new InvalidOperationException("Poster vượt quá kích thước cho phép 5MB.");
        }

        var extension = Path.GetExtension(posterFile.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Chỉ hỗ trợ poster dạng JPG, PNG hoặc WEBP.");
        }

        if (string.IsNullOrWhiteSpace(posterFile.ContentType) || !AllowedContentTypes.Contains(posterFile.ContentType))
        {
            throw new InvalidOperationException("Định dạng nội dung poster không hợp lệ.");
        }
    }
}
