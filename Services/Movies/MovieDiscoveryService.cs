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
}
