using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Services.Interfaces;

namespace webfilm.Controllers.Api
{
    public class ReviewsController : Controller
    {
        private readonly WebFilmDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public ReviewsController(WebFilmDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> PostReview(int movieId, int rating, string content)
        {
            var user = await _currentUserService.GetUserAsync();

            if (user == null)
            {
                if (string.IsNullOrEmpty(_currentUserService.GetEmail()))
                    return Json(new { success = false, message = "Bạn cần đăng nhập để đánh giá" });

                return Json(new { success = false, message = "Tài khoản của bạn chưa được đồng bộ hệ thống!" });
            }

            if (rating < 1 || rating > 5) return Json(new { success = false, message = "Vui lòng chọn số sao" });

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
                if (allRatings.Any())
                {
                    double avg = allRatings.Average();
                    movie.AverageRating = Math.Round((decimal)avg, 1, MidpointRounding.AwayFromZero);
                }
                else
                {
                    movie.AverageRating = 0;
                }

                _context.Update(movie);
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Đã gửi đánh giá thành công!" });
        }
    }
}
