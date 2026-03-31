namespace webfilm.Models;

public class User
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public string Email { get; set; }
    public string? Avatar { get; set; }
    public string? Provider { get; set; } // "Google" hoặc "Facebook"
    public string? ProviderKey { get; set; } // ID duy nhất từ Google/FB
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string Role { get; set; } = "Customer"; 
    public string? MagicLinkToken { get; set; }
    public DateTime? MagicLinkExpiry { get; set; }
}