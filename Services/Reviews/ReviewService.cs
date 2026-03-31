using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;

namespace webfilm.Services.Reviews;

public class ReviewService : IReviewService
{
    private readonly WebFilmDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public ReviewService(WebFilmDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ReviewSubmissionResult> SubmitReviewAsync(int movieId, int rating, string content)
    {
        var user = await _currentUserService.GetUserAsync();
        if (user == null)
        {
            if (string.IsNullOrEmpty(_currentUserService.GetEmail()))
            {
                return new ReviewSubmissionResult(false, "Báº¡n cáº§n Ä‘Äƒng nháº­p Ä‘á»ƒ Ä‘Ã¡nh giÃ¡");
            }

            return new ReviewSubmissionResult(false, "TÃ i khoáº£n cá»§a báº¡n chÆ°a Ä‘Æ°á»£c Ä‘á»“ng bá»™ há»‡ thá»‘ng!");
        }

        if (rating < 1 || rating > 5)
        {
            return new ReviewSubmissionResult(false, "Vui lÃ²ng chá»n sá»‘ sao");
        }

        var review = new Review
        {
            MovieId = movieId,
            UserId = user.Id,
            Rating = rating,
            Content = content,
            CreatedAt = DateTime.Now
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        var allRatings = await _context.Reviews
            .Where(r => r.MovieId == movieId)
            .Select(r => r.Rating)
            .ToListAsync();

        var movie = await _context.Movies.FindAsync(movieId);
        if (movie != null)
        {
            movie.AverageRating = allRatings.Any()
                ? Math.Round((decimal)allRatings.Average(), 1, MidpointRounding.AwayFromZero)
                : 0;

            _context.Update(movie);
            await _context.SaveChangesAsync();
        }

        return new ReviewSubmissionResult(true, "ÄÃ£ gá»­i Ä‘Ã¡nh giÃ¡ thÃ nh cÃ´ng!");
    }
}
