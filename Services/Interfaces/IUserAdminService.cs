using webfilm.Models;
using webfilm.ViewModels.Admin;

namespace webfilm.Services.Interfaces;

public interface IUserAdminService
{
    Task<List<User>> GetAllAsync();
    Task<UserFormViewModel> CreateFormAsync();
    Task<UserFormViewModel?> GetFormAsync(int id);
    Task<AdminOperationResult> CreateAsync(UserFormViewModel model);
    Task<AdminOperationResult> UpdateAsync(int id, UserFormViewModel model);
    Task<AdminOperationResult> DeleteAsync(int id);
}
