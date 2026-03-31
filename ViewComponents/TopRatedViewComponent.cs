using webfilm.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace webfilm.ViewComponents // Đảm bảo đúng thư mục
{
    public class TopRatedViewComponent : ViewComponent
    {
        private readonly WebFilmDbContext _context;
        public TopRatedViewComponent(WebFilmDbContext context) => _context = context;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var movies = await _context.Movies
                .OrderByDescending(m => m.AverageRating)
                .Take(5)
                .ToListAsync();
            return View(movies);
        }
    }
}
