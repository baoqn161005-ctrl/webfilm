using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webfilm.Controllers;
using webfilm.Models;

namespace webfilm.Controllers.Admin;

[Authorize(Roles = "Admin")]
public class GenresController : AppController
{
    private readonly WebFilmDbContext _context;

    public GenresController(WebFilmDbContext context)
    {
        _context = context;
    }

    [Route("Admin/ManageGenres")]
    public async Task<IActionResult> ManageGenres()
    {
        var genres = await _context.Genres.OrderByDescending(g => g.Id).ToListAsync();
        return PartialView("~/Views/Admin/ManageGenres.cshtml", genres);
    }

    [Route("Admin/CreateGenre")]
    public IActionResult Create()
    {
        return PartialView("~/Views/Genres/Create.cshtml");
    }

    [HttpPost]
    [Route("Admin/CreateGenre")]
    public async Task<IActionResult> Create(Genre genre)
    {
        if (!ModelState.IsValid)
        {
            return ErrorJson("Dữ liệu không hợp lệ, kiểm tra lại nhé!");
        }

        if (await _context.Genres.AnyAsync(g => g.Slug == genre.Slug))
        {
            return ErrorJson("Slug này đã tồn tại rồi ông giáo ơi!");
        }

        _context.Add(genre);
        await _context.SaveChangesAsync();
        return SuccessJson("Thêm thể loại mới thành công!");
    }
}
