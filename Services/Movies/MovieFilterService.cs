using webfilm.Models;
using webfilm.Services.Interfaces;

namespace webfilm.Services.Movies;

public class MovieFilterService : IMovieFilterService
{
    public IQueryable<Movie> Apply(IQueryable<Movie> query, MovieFilterOptions options)
    {
        var genres = options.Genres?.Where(g => !string.IsNullOrWhiteSpace(g)).ToList();
        var countries = options.Countries?.Where(c => !string.IsNullOrWhiteSpace(c)).ToList();
        var years = options.Years?.ToList();
        var types = options.Types?.Where(t => !string.IsNullOrWhiteSpace(t)).ToList();

        if (genres?.Any() == true)
        {
            if (options.NormalizeGenreSlug)
            {
                var normalizedGenres = genres.Select(g => g.ToLower()).ToList();
                query = query.Where(m => m.Genres.Any(g => g.Slug != null && normalizedGenres.Contains(g.Slug.ToLower())));
            }
            else
            {
                query = query.Where(m => m.Genres.Any(g => g.Slug != null && genres.Contains(g.Slug)));
            }
        }

        if (countries?.Any() == true)
        {
            query = query.Where(m => m.Country != null && countries.Contains(m.Country));
        }

        if (!string.IsNullOrWhiteSpace(options.SearchString))
        {
            query = query.Where(m => m.Title.Contains(options.SearchString));
        }

        if (years?.Any() == true)
        {
            query = query.Where(m => m.Year.HasValue && years.Contains(m.Year.Value));
        }

        if (types?.Any() == true)
        {
            if (types.Contains("phim-bo"))
                query = query.Where(m => m.IsSeries);
            if (types.Contains("phim-le"))
                query = query.Where(m => !m.IsSeries);
            if (types.Contains("phim-chieu-rap"))
                query = query.Where(m => m.IsCinema);
            if (types.Contains("phim-hoat-hinh"))
                query = query.Where(m => m.IsAnimation);
        }

        return query;
    }
}
