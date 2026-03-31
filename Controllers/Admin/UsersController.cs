using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using Microsoft.AspNetCore.Authorization;

namespace webfilm.Controllers.Admin
{
    [Authorize(Roles = "Admin")] 
    public class UsersController : Controller
    {
        private readonly WebFilmDbContext _context;

        public UsersController(WebFilmDbContext context)
        {
            _context = context;
        }

        // URL: /Admin/ManageUsers
        [Route("Admin/ManageUsers")]
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _context.Users.OrderByDescending(u => u.Id).ToListAsync();
            return PartialView("~/Views/Users/ManageUsers.cshtml", users);
        }
    }
}
