using webfilm.Models;

namespace webfilm.Services.Interfaces;

public interface IMovieFilterService
{
    IQueryable<Movie> Apply(IQueryable<Movie> query, MovieFilterOptions options);
}

public class MovieFilterOptions
{
    public IEnumerable<string>? Genres { get; set; }
    public IEnumerable<string>? Countries { get; set; }
    public IEnumerable<string>? Types { get; set; }
    public IEnumerable<int>? Years { get; set; }
    public string? SearchString { get; set; }
    public bool NormalizeGenreSlug { get; set; }
}
