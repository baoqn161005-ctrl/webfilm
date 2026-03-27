using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webfilm.Models;
using Microsoft.EntityFrameworkCore;

namespace WebFilm.Controllers
{
    // CÁI KHÓA TỔNG: Chỉ ai có nhãn "Admin" mới được gọi bất kỳ hàm nào trong này
    [Authorize(Roles = "Admin")] 
    public class AdminController : Controller
    {
        private readonly WebFilmDbContext _context;
        public AdminController(WebFilmDbContext context) 
        {
            _context = context;
        }
        public IActionResult Index()
        {
            // Trang Dashboard tổng quan (thống kê phim, người dùng...)
            return View();
        }

        public async Task<IActionResult> ManageMovies(int page = 1)
        {
            // int pageSize = 20;
            // var query = _context.Movies.OrderByDescending(m => m.Id);
        
            // var totalItems = await query.CountAsync();
            // var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            // ViewBag.CurrentPage = page;
            // ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            // // Trang danh sách phim để Thêm/Sửa/Xóa
            return PartialView();
        }

        public IActionResult ManageUsers()
        {
            // Trang quản lý thành viên
            return View();
        }

        // Xóa phim bằng AJAX
        [HttpPost]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            try 
            {
                // 1. Tìm xem phim có tồn tại không
                var movie = await _context.Movies.FindAsync(id);
                if (movie == null) {
                    return Json(new { success = false, message = "Không tìm thấy phim này!" });
                }

                // 2. Xóa phim khỏi Database
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();

                // 3. Trả về kết quả thành công cho AJAX
                return Json(new { success = true, message = "Đã xóa phim thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMovieListTable(string search, int page = 1)
        {
            // 1. Cấu hình phân trang
            int pageSize = 10; // Mỗi trang hiện 10 phim cho dễ nhìn
            
            // 2. Bắt đầu câu truy vấn (dùng AsQueryable để lọc dần dần)
            var query = _context.Movies
                .Include(m => m.MovieGenres) // Nếu ông giáo muốn hiện thể loại
                    .ThenInclude(mg => mg.Genre)
                .AsQueryable();

            // 3. LỌC THEO TÌM KIẾM (Nếu Admin có gõ vào ô Search)
            if (!string.IsNullOrEmpty(search))
            {
                // Tìm theo tên phim hoặc đạo diễn
                query = query.Where(m => m.Title.Contains(search) || m.Director.Contains(search));
            }

            // 4. TÍNH TOÁN PHÂN TRANG
            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            
            // Đảm bảo số trang không bị "ngáo" (nhỏ hơn 1 hoặc lớn hơn tổng trang)
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;

            var items = await query
                .OrderByDescending(m => m.Id) // Phim mới thêm hiện lên đầu
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 5. Gửi dữ liệu bổ trợ sang View
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchQuery = search; // Để khi bấm chuyển trang vẫn giữ được từ khóa đang tìm

            // TRẢ VỀ CÁI RUỘT (Partial View)
            return PartialView("~/Views/Movies/_MovieListPartial.cshtml", items);
        }
    }
}