using System.ComponentModel.DataAnnotations;

namespace webfilm.ViewModels.Admin;

public class EpisodeFormViewModel
{
    public int MovieId { get; set; }

    [Required]
    public string? Title { get; set; }

    [Required]
    public string VideoUrl { get; set; } = string.Empty;

    public string? ServerName { get; set; }

    public int? OrderNum { get; set; } = 1;
}
