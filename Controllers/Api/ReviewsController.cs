using Microsoft.AspNetCore.Mvc;           // Để dùng Controller, IActionResult, HttpPost...
using Microsoft.AspNetCore.Authorization; // Để dùng thẻ [Authorize] bắt đăng nhập
using Microsoft.EntityFrameworkCore;      // Để dùng các lệnh Async (FirstOrDefaultAsync...)
using System.Security.Claims;             // Để lấy Email/ID từ Google (ClaimTypes.Email)
using webfilm.Models;                     // Để gọi các "nhân vật": Movie, User, Review

    namespace webfilm.Controllers.Api 
{
    public class ReviewsController : Controller
    {
        private readonly WebFilmDbContext _context;

        public ReviewsController(WebFilmDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> PostReview(int movieId, int rating, string content)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrEmpty(email)) return Json(new { success = false, message = "Bạn cần đăng nhập để đánh giá" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) 
                return Json(new { success = false, message = "Tài khoản của bạn chưa được đồng bộ hệ thống!" });
            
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
                    // Tính trung bình cộng: .Average() trả về double nên mình ép kiểu về decimal
                    // Dùng MidpointRounding.AwayFromZero để làm tròn chuẩn (VD: 4.45 -> 4.5)
                    double avg = allRatings.Average();
                    movie.AverageRating = Math.Round((decimal)avg, 1, MidpointRounding.AwayFromZero);
                }
                else
                {
                    movie.AverageRating = 0;
                }

                // 3. Chỉ cần 1 lệnh Update và 1 lệnh Save duy nhất cho tất cả
                _context.Update(movie);
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true, message = "Đã gửi đánh giá thành công!" });
        }

    }
}
