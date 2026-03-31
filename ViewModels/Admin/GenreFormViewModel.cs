using System.ComponentModel.DataAnnotations;

namespace webfilm.ViewModels.Admin;

public class GenreFormViewModel
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Slug { get; set; } = string.Empty;
}
