using System;
using System.Collections.Generic;

namespace webfilm.Models;

public partial class Movie
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Slug { get; set; }

    public string? Description { get; set; }

    public string? PosterUrl { get; set; }

    public string? TrailerUrl { get; set; }

    public string? VideoUrl { get; set; }

    public int? Year { get; set; }

    public int? Duration { get; set; }

    public string? Country { get; set; }

    public bool IsSeries { get; set; } = false;

    public int? ViewCount { get; set; }

    public decimal? AverageRating { get; set; } = 0;

    public DateTime? CreatedAt { get; set; }

    public bool IsActive { get; set; } = true;

    public string? Director { get; set; }

    public string? Actors { get; set; }

    public string? CurrentStatus { get; set; }

    public int? TotalEpisodes { get; set; }

    public bool IsCinema { get; set;} = false;
    public bool IsAnimation { get; set; } // Phim hoạt hình

    public virtual ICollection<Episode>? Episodes { get; set; } = new List<Episode>();

    public virtual ICollection<Genre>? Genres { get; set; } = new List<Genre>();
    public ICollection<MovieGenre>? MovieGenres { get; set; } = new List<MovieGenre>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
