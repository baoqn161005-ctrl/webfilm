using webfilm.ViewModels.Admin;

namespace webfilm.Services.Interfaces;

public interface IEpisodeAdminService
{
    Task<EpisodeFormViewModel> CreateFormAsync(int movieId);
    Task<AdminOperationResult> CreateAsync(EpisodeFormViewModel model);
}
