using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;

[Authorize(Roles = "Admin")]
public class EpisodesController : Controller
{
    private readonly WebFilmDbContext _context;

    public EpisodesController(WebFilmDbContext context)
    {
        _context = context;
    }
    //1. Trang danh sách tập phim của 1 bộ phim
    public IActionResult Create(int movieId)
    {
        ViewBag.MovieId = movieId; // Truyền MovieId sang View để biết tập phim này thuộc phim nào
        return View();
    }
    //2. Xử lý lưu link phim
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Episode episode)
    {
        if (ModelState.IsValid)
        {
           // Logic xử lý link YouTube: Chuyển link thường thành link Embed
            if (episode.VideoUrl.Contains("youtube.com/watch?v="))
            {
                episode.VideoUrl = episode.VideoUrl.Replace("watch?v=", "embed/");
            }

            _context.Add(episode);
            await _context.SaveChangesAsync();
            
            // Lưu xong quay lại trang chi tiết của phim đó
            return RedirectToAction("Details", "Movies", new { id = episode.MovieId });
        }
        return View(episode);
    }
}