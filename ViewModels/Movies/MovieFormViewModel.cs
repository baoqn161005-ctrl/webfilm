using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace webfilm.ViewModels.Movies;

public class MovieFormViewModel
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? PosterUrl { get; set; }
    public IFormFile? PosterFile { get; set; }
    public string? TrailerUrl { get; set; }
    public int? Year { get; set; }
    public int? Duration { get; set; }
    public string? Country { get; set; }
    public bool IsSeries { get; set; }
    public bool IsCinema { get; set; }
    public bool IsAnimation { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Director { get; set; }
    public string? Actors { get; set; }
    public string? CurrentStatus { get; set; }
    public int? TotalEpisodes { get; set; }
    public int[] SelectedGenreIds { get; set; } = Array.Empty<int>();
    public List<SelectListItem> GenreOptions { get; set; } = new();
}
