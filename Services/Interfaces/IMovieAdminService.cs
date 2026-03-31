using Microsoft.AspNetCore.Mvc.Rendering;
using webfilm.Models;
using webfilm.ViewModels.Movies;

namespace webfilm.Services.Interfaces;

public interface IMovieAdminService
{
    Task<MovieFormViewModel> CreateFormAsync();
    Task<MovieFormViewModel?> GetMovieFormAsync(int id);
    Task<Movie> CreateMovieAsync(MovieFormViewModel model);
    Task<bool> UpdateMovieAsync(int id, MovieFormViewModel model);
}
