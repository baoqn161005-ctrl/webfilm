using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Admin;

namespace webfilm.Services.Genres;

public class GenreAdminService : IGenreAdminService
{
    private readonly WebFilmDbContext _context;
    private readonly ILogger<GenreAdminService> _logger;

    public GenreAdminService(WebFilmDbContext context, ILogger<GenreAdminService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<List<Genre>> GetAllAsync()
    {
        return _context.Genres.OrderByDescending(g => g.Id).ToListAsync();
    }

    public Task<GenreFormViewModel> CreateFormAsync()
    {
        return Task.FromResult(new GenreFormViewModel());
    }

    public async Task<GenreFormViewModel?> GetFormAsync(int id)
    {
        var genre = await _context.Genres.FindAsync(id);
        if (genre == null) return null;

        return new GenreFormViewModel
        {
            Id = genre.Id,
            Name = genre.Name,
            Slug = genre.Slug
        };
    }

    public async Task<AdminOperationResult> CreateAsync(GenreFormViewModel model)
    {
        if (await _context.Genres.AnyAsync(g => g.Slug == model.Slug))
        {
            return new AdminOperationResult(false, "Slug này đã tồn tại rồi ông giáo ơi!");
        }

        _context.Genres.Add(new Genre
        {
            Name = model.Name,
            Slug = model.Slug
        });

        await _context.SaveChangesAsync();
        _logger.LogInformation("Created genre {GenreSlug}", model.Slug);
        return new AdminOperationResult(true, "Thêm thể loại mới thành công!");
    }

    public async Task<AdminOperationResult> UpdateAsync(int id, GenreFormViewModel model)
    {
        var genre = await _context.Genres.FindAsync(id);
        if (genre == null)
        {
            return new AdminOperationResult(false, "Không tìm thấy thể loại!");
        }

        if (await _context.Genres.AnyAsync(g => g.Id != id && g.Slug == model.Slug))
        {
            return new AdminOperationResult(false, "Slug này đã tồn tại rồi ông giáo ơi!");
        }

        genre.Name = model.Name;
        genre.Slug = model.Slug;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated genre {GenreId}", id);

        return new AdminOperationResult(true, "Cập nhật thể loại thành công!");
    }

    public async Task<AdminOperationResult> DeleteAsync(int id)
    {
        var genre = await _context.Genres
            .Include(g => g.MovieGenres)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (genre == null)
        {
            return new AdminOperationResult(false, "Không tìm thấy thể loại!");
        }

        if (genre.MovieGenres.Any())
        {
            _logger.LogWarning("Cannot delete genre {GenreId} because it is linked to movies", id);
            return new AdminOperationResult(false, "Thể loại này đang được gắn với phim, chưa thể xóa.");
        }

        _context.Genres.Remove(genre);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted genre {GenreId}", id);
        return new AdminOperationResult(true, "Đã xóa thể loại thành công!");
    }
}

