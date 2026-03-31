using System.ComponentModel.DataAnnotations;

namespace webfilm.ViewModels.Admin;

public class UserFormViewModel
{
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string? Avatar { get; set; }

    [Required]
    public string Role { get; set; } = "Customer";
}
