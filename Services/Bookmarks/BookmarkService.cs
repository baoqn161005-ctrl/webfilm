using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;

namespace webfilm.Services.Bookmarks;

public class BookmarkService : IBookmarkService
{
    private readonly WebFilmDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public BookmarkService(WebFilmDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<BookmarkToggleResult> ToggleAsync(int movieId)
    {
        var user = await _currentUserService.GetUserAsync();
        if (user == null)
        {
            if (string.IsNullOrEmpty(_currentUserService.GetEmail()))
            {
                return new BookmarkToggleResult(false, false, "Không tìm thấy thông tin Email");
            }

            return new BookmarkToggleResult(false, false, "Tài khoản chưa được đồng bộ với hệ thống");
        }

        var existing = await _context.Bookmarks
            .FirstOrDefaultAsync(b => b.UserId == user.Id && b.MovieId == movieId);

        if (existing != null)
        {
            _context.Bookmarks.Remove(existing);
            await _context.SaveChangesAsync();
            return new BookmarkToggleResult(true, false, "Đã xóa khỏi danh sách");
        }

        _context.Bookmarks.Add(new Bookmark { UserId = user.Id, MovieId = movieId });
        await _context.SaveChangesAsync();
        return new BookmarkToggleResult(true, true, "Đã thêm vào danh sách");
    }

    public async Task<bool> IsBookmarkedAsync(int movieId)
    {
        var userId = await _currentUserService.GetUserIdAsync();
        if (!userId.HasValue)
        {
            return false;
        }

        return await _context.Bookmarks.AnyAsync(b => b.UserId == userId.Value && b.MovieId == movieId);
    }

    public async Task<BookmarkListResult> GetMyBookmarksAsync()
    {
        var user = await _currentUserService.GetUserAsync();
        if (user == null)
        {
            return new BookmarkListResult(
                string.IsNullOrEmpty(_currentUserService.GetEmail()),
                Array.Empty<Movie>());
        }

        var movies = await _context.Bookmarks
            .Where(b => b.UserId == user.Id)
            .Include(b => b.Movie)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => b.Movie)
            .ToListAsync();

        return new BookmarkListResult(false, movies);
    }
}
