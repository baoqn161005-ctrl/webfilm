namespace webfilm.ViewModels.Users;

public class ProfileViewModel
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string? Provider { get; set; }
    public string Role { get; set; } = "Customer";
    public DateTime CreatedAt { get; set; }
    public int BookmarkCount { get; set; }
}
