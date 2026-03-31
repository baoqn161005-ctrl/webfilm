using webfilm.Models;

namespace webfilm.Services.Interfaces;

public interface IBookmarkService
{
    Task<BookmarkToggleResult> ToggleAsync(int movieId);
    Task<bool> IsBookmarkedAsync(int movieId);
    Task<BookmarkListResult> GetMyBookmarksAsync();
}

public record BookmarkToggleResult(bool Success, bool Bookmarked, string Message);

public record BookmarkListResult(bool RequiresLogin, IReadOnlyList<Movie> Movies);
