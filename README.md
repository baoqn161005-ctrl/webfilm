# WebFilm

WebFilm là website xem phim online xây bằng ASP.NET Core MVC, Entity Framework Core và SQL Server.

## Chức năng chính

- Trang chủ hiển thị phim mới, phim hot, phim chiếu rạp, phim hoạt hình và top rated.
- Xem chi tiết phim, danh sách tập và trang xem phim.
- Tìm kiếm phim và gợi ý tìm kiếm.
- Lọc phim theo thể loại, quốc gia, năm và loại phim.
- Đăng nhập bằng Google, Facebook và magic link qua email.
- Bookmark phim, hồ sơ người dùng và cập nhật tên hiển thị.
- Đánh giá phim, tính điểm trung bình.
- Khu vực quản trị để quản lý phim, thể loại, tập phim và người dùng.

## Công nghệ

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- SignalR
- MailKit
- Bootstrap + Razor Views

## Cấu trúc thư mục

```text
webfilm/
├─ Controllers/
│  ├─ Admin/
│  │  ├─ AdminController.cs
│  │  ├─ MoviesController.cs
│  │  ├─ GenresController.cs
│  │  ├─ EpisodesController.cs
│  │  └─ UsersController.cs
│  ├─ Api/
│  │  └─ ReviewsController.cs
│  └─ Public/
│     ├─ HomeController.cs
│     └─ AuthController.cs
├─ Data/
│  └─ WebFilmDbContext.cs
├─ Hubs/
│  └─ LoginHub.cs
├─ Migrations/
├─ Models/
│  ├─ Entities/
│  │  ├─ Movie.cs
│  │  ├─ Genre.cs
│  │  ├─ Episode.cs
│  │  ├─ User.cs
│  │  ├─ Review.cs
│  │  ├─ Bookmark.cs
│  │  └─ MovieGenre.cs
│  └─ ErrorViewModel.cs
├─ Services/
│  ├─ Email/
│  │  └─ EmailSender.cs
│  ├─ Interfaces/
│  │  ├─ IEmailSender.cs
│  │  ├─ IMovieAdminService.cs
│  │  └─ IUserProfileService.cs
│  ├─ Movies/
│  │  └─ MovieAdminService.cs
│  └─ Users/
│     └─ UserProfileService.cs
├─ ViewComponents/
│  ├─ GenreMenuViewComponent.cs
│  └─ TopRatedViewComponent.cs
├─ ViewModels/
│  ├─ Auth/
│  │  └─ MagicLinkLoginViewModel.cs
│  ├─ Movies/
│  │  └─ MovieFormViewModel.cs
│  └─ Users/
│     └─ ProfileViewModel.cs
├─ Views/
├─ wwwroot/
├─ Program.cs
├─ appsettings.json
└─ webfilm.csproj
```

## Chạy dự án

1. Cấu hình `ConnectionStrings:DefaultConnection` trong `appsettings.json`
2. Cấu hình OAuth và SMTP nếu dùng đăng nhập ngoài hoặc magic link
3. Chạy migration database
4. Chạy ứng dụng:

```powershell
dotnet run
```

## Ghi chú

- Dự án đã được refactor theo hướng tách lớp `Controllers`, `Services`, `ViewModels`, `ViewComponents` để dễ mở rộng hơn.
- Các service hiện đã tách cho luồng quản trị phim và hồ sơ người dùng, phù hợp cho các bước refactor tiếp theo.
