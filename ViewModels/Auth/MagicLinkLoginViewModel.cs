using System.ComponentModel.DataAnnotations;

namespace webfilm.ViewModels.Auth;

public class MagicLinkLoginViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
