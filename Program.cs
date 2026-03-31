using Microsoft.EntityFrameworkCore;
using webfilm.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.SignalR;
using webfilm.Hubs;
using webfilm.Services.Email;
using webfilm.Services.Interfaces;
using webfilm.Services.Movies;
using webfilm.Services.Users;

var builder = WebApplication.CreateBuilder(args);
// 1. Cấu hình xác thực (Authentication)
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Auth/Login"; // Đường dẫn nếu chưa đăng nhập mà đòi vào chỗ cấm
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
})
.AddFacebook(options =>
{
    options.AppId = builder.Configuration["Authentication:Facebook:AppId"];
    options.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
});

builder.Services.AddSignalR();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IMovieAdminService, MovieAdminService>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();

builder.Services.AddDbContext<WebFilmDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews();

// 2. Cấu hình phân quyền (Authorization)
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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

    // Nếu bảng Movies chưa có dữ liệu thì mới thêm vào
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
