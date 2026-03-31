using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;


namespace webfilm.ViewComponents // Thay webfilm bằng tên dự án của ông
{
    public class GenreMenuViewComponent : ViewComponent
    {
        private readonly WebFilmDbContext _context;

        public GenreMenuViewComponent(WebFilmDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Tự nó đi lấy dữ liệu, không phiền đến Controller nữa
            var genres = await _context.Genres.ToListAsync();
            return View(genres);
        }
    }
}
