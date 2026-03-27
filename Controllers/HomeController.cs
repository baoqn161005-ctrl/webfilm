using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using webfilm.Models;
using Microsoft.EntityFrameworkCore;

namespace webfilm.Controllers;

public class HomeController : Controller
{
    private readonly WebFilmDbContext _context;

    public HomeController(WebFilmDbContext context)
    {
        _context = context;
    }

    // Trang chủ hiển thị danh sách phim, có thêm tính năng tìm kiếm và lọc theo năm
    public async Task<IActionResult> Index(string searchString, int? year, bool? isSeries, bool? isCinema, string genre, string country, string sortOrder)
    {
        // 1. Khởi tạo query
        var moviesQuery = _context.Movies
        .Include(m => m.Genres) // Lấy luôn thông tin thể loại của phim để hiển thị trên View
        .Where(m => m.IsActive)
        .AsQueryable();

        bool isFiltering = false;

        // 2. Lọc theo tên phim
        if (!string.IsNullOrEmpty(searchString))
        {
            moviesQuery = moviesQuery.Where(m => m.Title.Contains(searchString));
            ViewBag.CategoryName = "Kết quả tìm kiếm: " + searchString;
            isFiltering = true;
            var results = await moviesQuery.ToListAsync();
            return View("Category", results); // <--- Trả về trang Category như ông muốn
        }

        // 3. Lọc theo loại phim (isSeries) - ĐÃ THÊM VÀO ĐÂY
        if (isSeries.HasValue)
        {
            moviesQuery = moviesQuery.Where(m => m.IsSeries == isSeries.Value);
            isFiltering = true;
            ViewData["CategoryName"] = isSeries.Value ? "Phim Bộ Mới" : "Phim Lẻ Mới";
        }

        // 4. Lọc theo năm phát hành (Dùng field Year của Movie thay vì CreatedAt)
        if (year.HasValue)
        {
            moviesQuery = moviesQuery.Where(x => x.Year == year.Value);
            isFiltering = true;
        }

        // Lọc theo thể loại (Genre)
        if (!string.IsNullOrEmpty(genre))
        {
            moviesQuery = moviesQuery
            .Where(m => m.Genres.Any(g => g.Slug == genre));

            var genreName = await _context.Genres
            .Where(g => g.Slug == genre)
            .Select(g => g.Name)
            .FirstOrDefaultAsync();

            isFiltering = true;
            ViewData["CategoryName"] = "Thể loại: " + (genreName ?? "Không xác định");
        }

        //Lọc phim chiếu rạp
        if (isCinema.HasValue && isCinema.Value)
        {
            moviesQuery = moviesQuery.Where(m => m.IsCinema == true);
            isFiltering = true;
            ViewData["CategoryName"] = "Phim chiếu rạp mới";
        }


        // 5. Logic Sắp xếp (Chỉ thực hiện 1 lần duy nhất)
        if (sortOrder == "oldest")
        {
            moviesQuery = moviesQuery.OrderBy(m => m.CreatedAt);
        }
        else
        {
            moviesQuery = moviesQuery.OrderByDescending(m => m.CreatedAt);
        }
        // Nếu không có tiêu đề, đặt mặc định
        if (ViewData["CategoryName"] == null) ViewData["CategoryName"] = "Tất Cả Phim";

        //Lấy 10 phim hot nhất (xếp theo ViewCount giảm dần)
        var hotMovies = await _context.Movies
            .Where(m => m.IsActive)
            .OrderByDescending(m => m.ViewCount)
            .Take(10)
            .ToListAsync();
        ViewBag.HotMovies = hotMovies;

        // 6. Thực thi truy vấn (Xóa cái OrderBy ở đây đi vì đã làm ở bước 5)
        var movieList = await moviesQuery.OrderByDescending(m => m.CreatedAt).ToListAsync();

        // 7. Lưu lại ViewData để hiển thị lại trên Form (Lưu ý tên key cho khớp với HTML)
        ViewData["CurrentSearch"] = searchString;
        ViewData["CurrentYear"] = year;
        ViewData["CurrentSeries"] = isSeries; // Đổi tên cho giống bên HTML ông viết
        ViewData["CurrentSort"] = sortOrder;

        return View(movieList);
    }
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    //Trang chi tiết phát phim

    public async Task<IActionResult> Watch(int id)
    {
        var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        var episodes = await _context.Episodes.Where(e => e.MovieId == id).ToListAsync();
        ViewBag.Episodes = episodes;

        return View(movie);
    }

    //Trang chi tiết hiển thị thông tin phim
    public async Task<IActionResult> Details(int id)
    {
        var movie = await _context.Movies
        .Include(m => m.Genres)
        .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        var episodes = await _context.Episodes.Where(e => e.MovieId == id).ToListAsync();
        ViewBag.Episodes = episodes;

        return View(movie);
    }

    // Trang Category lọc phim bằng thanh lọc
    public async Task<IActionResult> Category(List<string> genres, List<string> countries, List<string> types, List<int> years)
    {
        var query = _context.Movies
            .Include(m => m.Genres)
            .Where(m => m.IsActive)
            .AsQueryable();

        // 1. Lọc nhiều thể loại (Chuẩn)
        if (genres != null && genres.Any())
        {
            query = query.Where(m => m.Genres.Any(g => genres.Contains(g.Slug)));
        }

        // 2. Lọc nhiều quốc gia (Chuẩn)
        if (countries != null && countries.Any())
        {
            query = query.Where(m => countries.Contains(m.Country.Trim()));
        }

        // 3. Lọc nhiều Năm sản xuất (Sửa lỗi fix cứng 2026)
        if (years != null && years.Any())
        {
            // Kiểm tra xem năm của phim có nằm trong danh sách years được chọn không
            query = query.Where(m => m.Year.HasValue && years.Contains(m.Year.Value));
        }

        // 4. Lọc nhiều Loại phim (Sửa lại logic OR để chọn được nhiều loại cùng lúc)
        if (types != null && types.Any(t => !string.IsNullOrEmpty(t)))
        {
            // Tạo một biểu thức OR: lấy phim thỏa mãn bất kỳ loại nào được chọn
            query = query.Where(m => 
                (types.Contains("phim-bo") && m.IsSeries) ||
                (types.Contains("phim-le") && !m.IsSeries) ||
                (types.Contains("phim-chieu-rap") && m.IsCinema) ||
                (types.Contains("phim-hoat-hinh") && m.IsAnimation)
            );
        }

        var result = await query.OrderByDescending(m => m.CreatedAt).ToListAsync();

        await LoadFilterSideBar(genres, countries, types, years);
        
        // Đảm bảo nạp đầy đủ dữ liệu cho View để không bị lỗi NullReferenceException
        ViewBag.SelectedTypes = types ?? new List<string>();
        ViewBag.AllGenres = await _context.Genres.ToListAsync();
        ViewBag.SelectedGenres = genres ?? new List<string>();
        ViewBag.SelectedCountries = countries ?? new List<string>();
        ViewBag.SelectedYears = years ?? new List<int>();

        return View("Category", result ?? new List<Movie>());
    }

    private async Task LoadFilterSideBar(List<string> genres, List<string> countries, List<string> types, List<int> years) 
    {
        ViewBag.AllGenres = await _context.Genres.ToListAsync();
        ViewBag.SelectedGenres = genres ?? new List<string>();
        ViewBag.SelectedCountries = countries ?? new List<string>();
        ViewBag.SelectedTypes = types ?? new List<string>();
        ViewBag.SelectedYears = years ?? new List<int>();
    }

    // Trang cho thể loại phim
    public async Task<IActionResult> Genre(string slug)
    {
        var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Slug == slug);
        if (genre == null) return NotFound();

        var movies = await _context.Movies.Include(m => m.Genres)
        .Where(m => m.Genres.Any(g => g.Slug == slug)).ToListAsync();

        ViewBag.CategoryName = genre.Name;
        return View("Category", movies);
    }

    // Trang cho quốc gia
    [Route("quoc-gia/{name}")]
    public async Task<IActionResult> Country(string name)
    {
        if (string.IsNullOrEmpty(name)) return RedirectToAction("Index");

        // Giải mã URL (đề phòng trường hợp trình duyệt mã hóa các ký tự tiếng Việt)
        string decodedName = System.Net.WebUtility.UrlDecode(name);

        // Lọc phim: Dùng ToLower() để so sánh không phân biệt hoa thường
        var movies = await _context.Movies
            .Where(m => m.IsActive && m.Country.ToLower() == decodedName.ToLower())
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        ViewBag.CategoryName = "Phim " + decodedName;

        return View("Category", movies);
    }

    //Trang cho phim bộ/ lẻ
    [Route("{type:regex(^(phim-bo|phim-le|phim-chieu-rap)$)}")] 
    public async Task<IActionResult> MovieType(string type)
    {
        // 1. Khởi tạo query cơ bản
        var moviesQuery = _context.Movies.Where(m => m.IsActive).AsQueryable();

        // 2. Phân loại logic lọc dựa trên cái "type" từ URL
        switch (type)
        {
            case "phim-bo":
                moviesQuery = moviesQuery.Where(m => m.IsSeries == true);
                ViewBag.CategoryName = "Phim Bộ Mới";
                break;

            case "phim-le":
                moviesQuery = moviesQuery.Where(m => m.IsSeries == false);
                ViewBag.CategoryName = "Phim Lẻ Mới";
                break;

            case "phim-chieu-rap":
                // Lọc theo thuộc tính IsCinema mà anh em mình vừa thêm
                moviesQuery = moviesQuery.Where(m => m.IsCinema == true);
                ViewBag.CategoryName = "Phim Chiếu Rạp";
                break;

            case "phim-hoat-hinh":
                moviesQuery = moviesQuery.Where(m => m.IsAnimation == true);
                ViewBag.CategoryName = "Phim Hoạt Hình";
                break;
        }

        // 3. Thực thi lấy dữ liệu
        var movies = await moviesQuery.OrderByDescending(m => m.CreatedAt).ToListAsync();

        return View("Category", movies);
    }

    //Thanh tìm kiếm phim theo tên
    [HttpGet]
    public async Task<IActionResult> Suggest(string term)
    {
        if (string.IsNullOrEmpty(term)) return Ok (new List<object>());

        var movies = await _context.Movies
        .Where(m => m.Title.Contains(term) && m.IsActive)
        .Take(5)
        .Select(m => new{
            title = m.Title,
            slug = m.Slug,
            poster = m.PosterUrl,
            year = m.Year
        })
        .ToListAsync();
        return Ok(movies);
    }
}
