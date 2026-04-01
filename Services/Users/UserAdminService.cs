using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Admin;

namespace webfilm.Services.Users;

public class UserAdminService : IUserAdminService
{
    private readonly WebFilmDbContext _context;
    private readonly ILogger<UserAdminService> _logger;

    public UserAdminService(WebFilmDbContext context, ILogger<UserAdminService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<List<User>> GetAllAsync()
    {
        return _context.Users.OrderByDescending(u => u.Id).ToListAsync();
    }

    public Task<UserFormViewModel> CreateFormAsync()
    {
        return Task.FromResult(new UserFormViewModel());
    }

    public async Task<UserFormViewModel?> GetFormAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        return new UserFormViewModel
        {
            Id = user.Id,
            FullName = user.FullName ?? string.Empty,
            Email = user.Email,
            Avatar = user.Avatar,
            Role = user.Role
        };
    }

    public async Task<AdminOperationResult> CreateAsync(UserFormViewModel model)
    {
        if (await _context.Users.AnyAsync(u => u.Email == model.Email))
        {
            return new AdminOperationResult(false, "Email này đã tồn tại trong hệ thống!");
        }

        _context.Users.Add(new User
        {
            FullName = model.FullName,
            Email = model.Email,
            Avatar = model.Avatar,
            Role = model.Role,
            Provider = "Admin"
        });

        await _context.SaveChangesAsync();
        _logger.LogInformation("Created user {Email}", model.Email);
        return new AdminOperationResult(true, "Thêm thành viên thành công!");
    }

    public async Task<AdminOperationResult> UpdateAsync(int id, UserFormViewModel model)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return new AdminOperationResult(false, "Không tìm thấy người dùng!");
        }

        if (await _context.Users.AnyAsync(u => u.Id != id && u.Email == model.Email))
        {
            return new AdminOperationResult(false, "Email này đã tồn tại trong hệ thống!");
        }

        user.FullName = model.FullName;
        user.Email = model.Email;
        user.Avatar = model.Avatar;
        user.Role = model.Role;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated user {UserId}", id);

        return new AdminOperationResult(true, "Cập nhật người dùng thành công!");
    }

    public async Task<AdminOperationResult> DeleteAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return new AdminOperationResult(false, "Không tìm thấy người dùng!");
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted user {UserId}", id);
        return new AdminOperationResult(true, "Đã xóa người dùng thành công!");
    }
}

