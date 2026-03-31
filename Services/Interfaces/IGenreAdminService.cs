using webfilm.Models;
using webfilm.ViewModels.Admin;

namespace webfilm.Services.Interfaces;

public interface IGenreAdminService
{
    Task<List<Genre>> GetAllAsync();
    Task<GenreFormViewModel> CreateFormAsync();
    Task<GenreFormViewModel?> GetFormAsync(int id);
    Task<AdminOperationResult> CreateAsync(GenreFormViewModel model);
    Task<AdminOperationResult> UpdateAsync(int id, GenreFormViewModel model);
    Task<AdminOperationResult> DeleteAsync(int id);
}
