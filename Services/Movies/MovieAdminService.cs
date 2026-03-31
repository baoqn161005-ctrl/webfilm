using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using webfilm.Controllers.Public;
using webfilm.Models;
using webfilm.Services.Interfaces;
using webfilm.ViewModels.Movies;

namespace webfilm.Services.Movies;

public class MovieAdminService : IMovieAdminService
{
    private readonly WebFilmDbContext _context;

    public MovieAdminService(WebFilmDbContext context)
    {
        _context = context;
    }

    public async Task<MovieFormViewModel> CreateFormAsync()
    {
        var model = new MovieFormViewModel();
        model.GenreOptions = await BuildGenreOptionsAsync();
        return model;
    }

    public async Task<MovieFormViewModel?> GetMovieFormAsync(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Genres)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return null;

        var selectedGenreIds = movie.Genres?.Select(g => g.Id).ToArray() ?? Array.Empty<int>();

        return new MovieFormViewModel
        {
            Id = movie.Id,
            Title = movie.Title,
            Slug = movie.Slug,
            Description = movie.Description,
            PosterUrl = movie.PosterUrl,
            TrailerUrl = movie.TrailerUrl,
            Year = movie.Year,
            Duration = movie.Duration,
            Country = movie.Country,
            IsSeries = movie.IsSeries,
            IsCinema = movie.IsCinema,
            IsAnimation = movie.IsAnimation,
            IsActive = movie.IsActive,
            Director = movie.Director,
            Actors = movie.Actors,
            CurrentStatus = movie.CurrentStatus,
            TotalEpisodes = movie.TotalEpisodes,
            SelectedGenreIds = selectedGenreIds,
            GenreOptions = await BuildGenreOptionsAsync(selectedGenreIds)
        };
    }

    public async Task<Movie> CreateMovieAsync(MovieFormViewModel model)
    {
        var movie = new Movie();
        MapMovieFields(movie, model);

        if (model.PosterFile != null && model.PosterFile.Length > 0)
        {
            movie.PosterUrl = await SavePosterAsync(model.PosterFile);
        }

        movie.Genres = new List<Genre>();
        await SyncGenresAsync(movie, model.SelectedGenreIds);

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();
        return movie;
    }

    public async Task<bool> UpdateMovieAsync(int id, MovieFormViewModel model)
    {
        var movie = await _context.Movies
            .Include(m => m.Genres)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return false;

        MapMovieFields(movie, model);

        if (model.PosterFile != null && model.PosterFile.Length > 0)
        {
            movie.PosterUrl = await SavePosterAsync(model.PosterFile);
        }
        else if (!string.IsNullOrWhiteSpace(model.PosterUrl))
        {
            movie.PosterUrl = model.PosterUrl;
        }

        movie.Genres?.Clear();
        await SyncGenresAsync(movie, model.SelectedGenreIds);

        await _context.SaveChangesAsync();
        return true;
    }

    private void MapMovieFields(Movie movie, MovieFormViewModel model)
    {
        movie.Title = model.Title;
        movie.Slug = string.IsNullOrWhiteSpace(model.Slug) ? HomeController.GenerateSlug(model.Title) : model.Slug;
        movie.Description = model.Description;
        movie.PosterUrl = model.PosterUrl;
        movie.TrailerUrl = model.TrailerUrl;
        movie.Year = model.Year;
        movie.Duration = model.Duration;
        movie.Country = model.Country;
        movie.IsSeries = model.IsSeries;
        movie.IsCinema = model.IsCinema;
        movie.IsAnimation = model.IsAnimation;
        movie.IsActive = model.IsActive;
        movie.Director = model.Director;
        movie.Actors = model.Actors;
        movie.CurrentStatus = model.CurrentStatus;
        movie.TotalEpisodes = model.TotalEpisodes;
    }

    private async Task SyncGenresAsync(Movie movie, int[]? genreIds)
    {
        foreach (var genreId in genreIds ?? Array.Empty<int>())
        {
            var genre = await _context.Genres.FindAsync(genreId);
            if (genre != null)
            {
                movie.Genres?.Add(genre);
            }
        }
    }

    private async Task<List<SelectListItem>> BuildGenreOptionsAsync(int[]? selectedGenreIds = null)
    {
        var genres = await _context.Genres.OrderBy(g => g.Name).ToListAsync();
        var selected = selectedGenreIds ?? Array.Empty<int>();

        return genres.Select(g => new SelectListItem
        {
            Value = g.Id.ToString(),
            Text = g.Name,
            Selected = selected.Contains(g.Id)
        }).ToList();
    }

    private static async Task<string> SavePosterAsync(IFormFile posterFile)
    {
        string fileName = Guid.NewGuid() + Path.GetExtension(posterFile.FileName);
        string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "posters");

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        string filePath = Path.Combine(folderPath, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await posterFile.CopyToAsync(stream);

        return "/uploads/posters/" + fileName;
    }
}
