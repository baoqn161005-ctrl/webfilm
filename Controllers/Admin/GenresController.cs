using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using Microsoft.AspNetCore.Authorization;

namespace webfilm.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    public class GenresController : Controller
    {
        private readonly WebFilmDbContext _context;

        public GenresController(WebFilmDbContext context)
        {
            _context = context;
        }

        [Route("Admin/ManageGenres")]
        public async Task<IActionResult> ManageGenres()
        {
            // Lấy danh sách thể loại mới nhất lên đầu
            var genres = await _context.Genres.OrderByDescending(g => g.Id).ToListAsync();
            return PartialView("~/Views/Admin/ManageGenres.cshtml", genres); // Trả về PartialView để load vào vùng chứa AJAX
        }

        [Route("Admin/CreateGenre")]
        public IActionResult Create()
        {
            return PartialView("~/Views/Genres/Create.cshtml"); // Trả về PartialView để load AJAX
        }

        // 2. Xử lý lưu vào Database (POST)
        [HttpPost]
        [Route("Admin/CreateGenre")]
        public async Task<IActionResult> Create(Genre genre)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra trùng Slug cho chắc ăn
                if (await _context.Genres.AnyAsync(g => g.Slug == genre.Slug))
                {
                    return Json(new { success = false, message = "Slug này đã tồn tại rồi ông giáo ơi!" });
                }

                _context.Add(genre);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Thêm thể loại mới thành công!" });
            }

            return Json(new { success = false, message = "Dữ liệu không hợp lệ, kiểm tra lại nhé!" });
        }
    }
}
