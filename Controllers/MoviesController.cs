using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using webfilm.Controllers;
using System.IO;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Admin")] // Chỉ Admin mới được truy cập vào Controller này
public class MoviesController : Controller
{
    private readonly WebFilmDbContext _context;

    public MoviesController(WebFilmDbContext context)
    {
        _context = context;
    }

    //1. Trang danh sách phim
    public async Task<IActionResult> Index(string[] genres, int[] years, string[] types, string searchString, string[] countries, int page = 1)
    {
        int pageSize = 20; // Số phim hiển thị trên mỗi trang

        // 1. Nạp danh sách Thể loại cho thanh lọc (Bắt buộc phải có để hiện dropdown)
        ViewBag.AllGenres = await _context.Genres.ToListAsync();
        

        // 2. Tạo một truy vấn "đợi sẵn" (Queryable) - chưa tải phim về ngay
        var moviesQuery = _context.Movies
        .Include(m => m.Genres) // Lấy luôn thông tin thể loại để lọc
        .AsQueryable();

        // Lọc theo thể loại
        if (genres != null && genres.Length > 0)
        {
            moviesQuery = moviesQuery.Where(m => m.Genres.Any(g => 
                genres.Select(sel => sel.ToLower()).Contains(g.Slug.ToLower())
            ));
        }
        // Lọc theo Quốc gia (Dễ làm trước)
        if (countries != null && countries.Length > 0)
        {
            moviesQuery = moviesQuery.Where(m => countries.Contains(m.Country));
        }

        // 3. Lọc theo Tên phim (Search Bar)
        if (!string.IsNullOrEmpty(searchString))
        {
            moviesQuery = moviesQuery.Where(m => m.Title.Contains(searchString));
        }

        // 4. Lọc theo Năm (Years)
        if (years != null && years.Length > 0)
        {
            moviesQuery = moviesQuery.Where(m => m.Year.HasValue && years.Contains(m.Year.Value));
        }

        // 5. Lọc theo Loại phim (Types)
        if (types != null && types.Length > 0)
        {
            if (types.Contains("phim-bo")) moviesQuery = moviesQuery.Where(m => m.IsSeries == true);
            if (types.Contains("phim-le")) moviesQuery = moviesQuery.Where(m => m.IsSeries == false);
            if (types.Contains("phim-chieu-rap")) moviesQuery = moviesQuery.Where(m => m.IsCinema == true);
            if (types.Contains("phim-hoat-hinh")) moviesQuery = moviesQuery.Where(m => m.IsAnimation == true);
        }

        // 6. Đếm sau khi lọc
        int totalMovies = await moviesQuery.CountAsync();
        ViewBag.SelectedGenres = genres?.ToList();
        ViewBag.SelectedYears = years?.ToList();
        ViewBag.SelectedTypes = types?.ToList();
        ViewBag.CurrentSearch = searchString;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = (int)Math.Ceiling(totalMovies / (double)pageSize);
        

        // 7. Cuối cùng mới thực thi xuống SQL để lấy danh sách phim đã lọc
        var movies = await moviesQuery
        .OrderByDescending(m => m.Id)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

        // QUAN TRỌNG: Nếu là yêu cầu AJAX, chỉ trả về cái "ruột" (Partial View)
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            return PartialView("_MovieListPartial", movies);
        }

        return View(movies); 
    }

    //2. Trang chi tiết phim
    public async Task<IActionResult> Details(int id)
    {
        // Tìm phim theo ID, đồng thời lấy luôn các Tập phim (Episodes) của nó
        var movie = await _context.Movies
        .Include(m => m.Episodes)
        .Include(m => m.Genres) // Lấy luôn thông tin thể loại để hiển thị trên trang chi tiết
        .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        return View(movie);
    }
    //3. [Get] Trang thêm phim mới
    [HttpGet]
    public IActionResult Create()
    {
        // Lấy toàn bộ danh sách thể loại từ DB lên
        var genres = _context.Genres.ToList();

        ViewBag.GenreList = new MultiSelectList(genres, "Id", "Name");
        
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView(); // Trả về Partial View để hiện trong Dashboard

        // Nạp vào ViewBag. Id là giá trị lưu vào DB, Name là chữ hiển thị cho Admin xem
        
        return View();
    }
    //4. [Post] Nhận dữ liệu từ Form và lưu vào Database
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie, IFormFile? PosterFile, int[]? SelectedGenreIds)
    {
        if (ModelState.IsValid)
        {

            try
            {
                // 1. XỬ LÝ FILE ẢNH
                if (PosterFile != null && PosterFile.Length > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(PosterFile.FileName);
                    
                    // ĐỊA CHỈ THƯ MỤC (Chỉ đến folder thôi)
                    string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "posters");

                    // Tạo thư mục nếu chưa có
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    // ĐƯỜNG DẪN FILE CỤ THỂ
                    string filePath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await PosterFile.CopyToAsync(stream);
                    }

                    movie.PosterUrl = "/uploads/posters/" + fileName;
                }

                // 2. XỬ LÝ THỂ LOẠI (Many-to-Many)
                if (SelectedGenreIds != null && SelectedGenreIds.Length > 0)
                {
                    movie.Genres = new List<Genre>();
                    foreach (var id in SelectedGenreIds)
                    {
                        var genre = await _context.Genres.FindAsync(id);
                        if (genre != null) movie.Genres.Add(genre);
                    }
                }

                // Auto-generate slug từ title
                if (string.IsNullOrEmpty(movie.Slug))
                {
                    movie.Slug = HomeController.GenerateSlug(movie.Title);
                }

                // 3. LƯU VÀO DATABASE
                _context.Add(movie);
                await _context.SaveChangesAsync();

                // ✅ TRẢ VỀ JSON THÀNH CÔNG (Thay vì Redirect)
                return Json(new { success = true, message = "Thêm phim mới thành công rồi ông giáo ơi!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }       
        }
        // Nếu dữ liệu không hợp lệ, load lại danh sách thể loại để người dùng chọn lại
        var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
        return Json(new { success = false, message = "Dữ liệu chưa chuẩn!", errors = errors });    
    }

    //5. Xóa phim
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
    //6. Trang sửa phim
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        // 1. PHẢI LẤY MOVIE TRƯỚC (Dùng Include để lấy kèm danh sách Genres đang có)
        var movie = await _context.Movies
                                .Include(m => m.Genres) 
                                .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        // 2. Lấy toàn bộ danh sách thể loại từ DB
        var allGenres = await _context.Genres.ToListAsync();

        // 3. Bây giờ mới có biến 'movie' để mà Select ID đây này
        var selectedGenreIds = movie.Genres.Select(g => g.Id).ToArray();

        // 4. Đổ vào ViewBag để gửi sang View
        ViewBag.GenreList = new MultiSelectList(allGenres, "Id", "Name", selectedGenreIds);

        return PartialView(movie);
    }
    //7. Lưu thay đổi sau khi sửa
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie, IFormFile? PosterFile, int[]? SelectedGenreIds)
    {
        if (id != movie.Id) return Json(new { success = false, message = "ID không khớp!" });

        if (ModelState.IsValid)
        {
            
            try
            {
                var movieInDb = await _context.Movies
                .Include(m => m.Genres)
                .FirstOrDefaultAsync(m => m.Id == id);

                if (movieInDb == null) return Json(new { success = false, message = "Không tìm thấy phim!" });
                // 3. Cập nhật các thông tin thay đổi

                movieInDb.Title = movie.Title;
                movieInDb.Year = movie.Year;
                movieInDb.Description = movie.Description;
                movieInDb.Director = movie.Director;
                movieInDb.Actors = movie.Actors;
                movieInDb.Duration = movie.Duration;
                movieInDb.TotalEpisodes = movie.TotalEpisodes;
                movieInDb.IsSeries = movie.IsSeries;
                movieInDb.IsActive = movie.IsActive;
                movieInDb.TrailerUrl = movie.TrailerUrl;
                movieInDb.CurrentStatus = movie.CurrentStatus;
                movieInDb.Country = movie.Country;
                movieInDb.IsCinema = movie.IsCinema;
                // 4. Logic URL bên ngoài (Ưu tiên nếu có nhập)
                if (PosterFile != null && PosterFile.Length > 0)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(PosterFile.FileName);
                    string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "posters");
                    
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    string filePath = Path.Combine(folderPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await PosterFile.CopyToAsync(stream);
                    }
                    movieInDb.PosterUrl = "/uploads/posters/" + fileName;
                }
                else if (!string.IsNullOrEmpty(movie.PosterUrl))
                {
                    movieInDb.PosterUrl = movie.PosterUrl; // Giữ nguyên link nếu không upload file mới
                }

                // 5. CẬP NHẬT THỂ LOẠI (Mối quan hệ Nhiều-Nhiều)
                movieInDb.Genres.Clear(); // Xóa hết danh sách cũ
                if (SelectedGenreIds != null)
                {
                    foreach (var genreId in SelectedGenreIds)
                    {
                        var genre = await _context.Genres.FindAsync(genreId);
                        if (genre != null) movieInDb.Genres.Add(genre);
                    }
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Cập nhật thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
        var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);

        return Json(new { success = false, message = "Dữ liệu không hợp lệ!", errors = errors });
    }

}