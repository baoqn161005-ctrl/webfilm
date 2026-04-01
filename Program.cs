using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.SignalR;
using webfilm.Hubs;
using webfilm.Services.Auth;
using webfilm.Services.Bookmarks;
using webfilm.Services.Email;
using webfilm.Services.Episodes;
using webfilm.Services.Genres;
using webfilm.Services.Interfaces;
using webfilm.Services.Movies;
using webfilm.Services.Reviews;
using webfilm.Services.Storage;
using webfilm.Services.Users;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Auth/Login";
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? string.Empty;
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? string.Empty;
})
.AddFacebook(options =>
{
    options.AppId = builder.Configuration["Authentication:Facebook:AppId"] ?? string.Empty;
    options.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"] ?? string.Empty;
});

builder.Services.AddSignalR();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IAuthSessionService, AuthSessionService>();
builder.Services.AddScoped<IBookmarkService, BookmarkService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<IEpisodeAdminService, EpisodeAdminService>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<IGenreAdminService, GenreAdminService>();
builder.Services.AddScoped<IMagicLinkService, MagicLinkService>();
builder.Services.AddScoped<IMovieAdminService, MovieAdminService>();
builder.Services.AddScoped<IMovieDiscoveryService, MovieDiscoveryService>();
builder.Services.AddScoped<IMovieFilterService, MovieFilterService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IUserAdminService, UserAdminService>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();

builder.Services.AddDbContext<WebFilmDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();
builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRouting();
app.MapHub<LoginHub>("/LoginHub");
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<WebFilmDbContext>();

    if (!context.Movies.Any())
    {
        context.Movies.AddRange(
            new Movie {
                Title = "Ánh Sáng Của Đôi Ta",
                PosterUrl = "https://image.tmdb.org/t/p/w500/vpnVM9BJyAgQHvn0sPvST6P4Xm7.jpg",
                IsActive = true,
                CreatedAt = DateTime.Now
            },
            new Movie {
                Title = "Luật Sư Bóng Ma",
                PosterUrl = "https://image.tmdb.org/t/p/w500/7WsyChQLEvIbsORvS3jsScy07rs.jpg",
                IsActive = true,
                CreatedAt = DateTime.Now
            },
            new Movie {
                Title = "Trực Ngọc",
                PosterUrl = "https://image.tmdb.org/t/p/w500/vpnVM9BJyAgQHvn0sPvST6P4Xm7.jpg",
                IsActive = true,
                CreatedAt = DateTime.Now
            },
            new Movie {
                Title = "Bụi Hoa Hồng",
                PosterUrl = "https://image.tmdb.org/t/p/w500/7WsyChQLEvIbsORvS3jsScy07rs.jpg",
                IsActive = true,
                CreatedAt = DateTime.Now
            },
            new Movie {
                Title = "Giang Hồ Dạ Vũ",
                PosterUrl = "https://image.tmdb.org/t/p/w500/vpnVM9BJyAgQHvn0sPvST6P4Xm7.jpg",
                IsActive = true,
                CreatedAt = DateTime.Now
            }
        );
        context.SaveChanges();
    }
}

app.Run();
