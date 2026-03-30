using webfilm.Models;
public class Review
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public int UserId { get; set; }
    
    public string Content { get; set; } = null!; // Nội dung bình luận
    public int Rating { get; set; } // Số sao (1 đến 5)
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation properties
    public virtual Movie Movie { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}