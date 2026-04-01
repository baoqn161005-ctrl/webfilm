using webfilm.Models;

namespace webfilm.Services.Interfaces;

public interface IMovieDiscoveryService
{
    Task<List<Movie>> GetHotMoviesAsync(int count = 10);
    Task<List<Movie>> GetTopRatedMoviesAsync(int count = 10);
    Task<List<Movie>> GetRelatedMoviesAsync(Movie movie, int count = 6);
    Task<List<Movie>> GetRecommendedMoviesAsync(Movie movie, int count = 6);
}
