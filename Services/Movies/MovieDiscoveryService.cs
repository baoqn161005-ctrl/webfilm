using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;

namespace webfilm.Services.Movies;

public class MovieDiscoveryService : IMovieDiscoveryService
{
    private readonly WebFilmDbContext _context;

    public MovieDiscoveryService(WebFilmDbContext context)
    {
        _context = context;
    }

    public Task<List<Movie>> GetHotMoviesAsync(int count = 10)
    {
        return _context.Movies
            .Where(m => m.IsActive)
            .OrderByDescending(m => m.ViewCount)
            .Take(count)
            .ToListAsync();
    }

    public Task<List<Movie>> GetTopRatedMoviesAsync(int count = 10)
    {
        return _context.Movies
            .Where(m => m.IsActive && m.AverageRating > 0)
            .OrderByDescending(m => m.AverageRating)
            .Take(count)
            .ToListAsync();
    }

    public Task<List<Movie>> GetRelatedMoviesAsync(Movie movie, int count = 6)
    {
        var genreIds = movie.Genres.Select(g => g.Id).ToList();

        return _context.Movies
            .Include(m => m.Genres)
            .Where(m => m.IsActive && m.Id != movie.Id)
            .Where(m =>
                m.Genres.Any(g => genreIds.Contains(g.Id)) ||
                (movie.IsSeries && m.IsSeries) ||
                (!string.IsNullOrWhiteSpace(movie.Country) && m.Country == movie.Country))
            .OrderByDescending(m => m.AverageRating)
            .ThenByDescending(m => m.ViewCount)
            .Take(count)
            .ToListAsync();
    }

    public Task<List<Movie>> GetRecommendedMoviesAsync(Movie movie, int count = 6)
    {
        return _context.Movies
            .Include(m => m.Genres)
            .Where(m => m.IsActive && m.Id != movie.Id)
            .Where(m => m.IsSeries == movie.IsSeries || m.IsAnimation == movie.IsAnimation || m.IsCinema == movie.IsCinema)
            .OrderByDescending(m => m.ViewCount)
            .ThenByDescending(m => m.AverageRating)
            .Take(count)
            .ToListAsync();
    }
}
