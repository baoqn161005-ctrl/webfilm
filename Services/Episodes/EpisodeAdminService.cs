using webfilm.Models;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Admin;

namespace webfilm.Services.Episodes;

public class EpisodeAdminService : IEpisodeAdminService
{
    private readonly WebFilmDbContext _context;
    private readonly ILogger<EpisodeAdminService> _logger;

    public EpisodeAdminService(WebFilmDbContext context, ILogger<EpisodeAdminService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<EpisodeFormViewModel> CreateFormAsync(int movieId)
    {
        return Task.FromResult(new EpisodeFormViewModel
        {
            MovieId = movieId,
            OrderNum = 1
        });
    }

    public async Task<AdminOperationResult> CreateAsync(EpisodeFormViewModel model)
    {
        var videoUrl = NormalizeVideoUrl(model.VideoUrl);

        _context.Episodes.Add(new Episode
        {
            MovieId = model.MovieId,
            Title = model.Title,
            VideoUrl = videoUrl,
            ServerName = model.ServerName,
            OrderNum = model.OrderNum
        });

        await _context.SaveChangesAsync();
        _logger.LogInformation("Created episode {EpisodeTitle} for movie {MovieId}", model.Title, model.MovieId);
        return new AdminOperationResult(true, "Đã thêm tập phim thành công!");
    }

    private static string NormalizeVideoUrl(string videoUrl)
    {
        if (videoUrl.Contains("youtube.com/watch?v="))
        {
            return videoUrl.Replace("watch?v=", "embed/");
        }

        return videoUrl;
    }
}

