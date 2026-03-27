# 📋 BÁO CÁO PHÂN TÍCH TOÀN DIỆN DỰ ÁN WEBFILM

> **Ngày phân tích:** 27/03/2026  
> **Phạm vi:** Toàn bộ source code dự án `webfilm` — ASP.NET Core MVC + SQL Server

---

## 1. TỔNG QUAN DỰ ÁN

| Hạng mục | Chi tiết |
|---|---|
| **Framework** | ASP.NET Core MVC (.NET) |
| **Database** | SQL Server (LocalDB) via Entity Framework Core |
| **Auth** | Cookie + Google OAuth + Facebook OAuth + Magic Link (Email) |
| **Real-time** | SignalR (LoginHub) |
| **Frontend** | Bootstrap 5 + jQuery + Vanilla CSS/JS |
| **Email** | MailKit (SMTP Gmail) |

### Sơ đồ kiến trúc hiện tại

```mermaid
graph TB
    subgraph Frontend
        A[Views / Razor Pages] --> B[Bootstrap 5 + jQuery]
    end
    subgraph Backend
        C[HomeController] --> D[WebFilmDbContext]
        E[MoviesController] --> D
        F[AuthController] --> D
        G[AdminController] --> D
        H[EpisodesController] --> D
    end
    subgraph Services
        I[EmailSender] --> J[Gmail SMTP]
        K[LoginHub / SignalR]
    end
    D --> L[(SQL Server LocalDB)]
```

---

## 2. 🔴 LỖI NGHIÊM TRỌNG CẦN SỬA NGAY (Critical Bugs)

### 2.1 XSS Vulnerability — [Watch.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Home/Watch.cshtml) dòng 39

```csharp
@Html.Raw(Model.TrailerUrl)  // ⚠️ Render HTML thô từ DB → nguy cơ XSS
```

> [!CAUTION]
> Nếu `TrailerUrl` chứa mã JavaScript độc hại (do Admin hoặc bên thứ ba chèn), toàn bộ User truy cập trang Watch sẽ bị tấn công XSS. Cần sanitize hoặc chỉ cho phép embed từ domain tin cậy (YouTube, Vimeo).

### 2.2 Lộ thông tin nhạy cảm trong [appsettings.json](file:///d:/Project_WebPhim/webfilm/webfilm/appsettings.json)

```json
"ClientSecret": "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",
"AppSecret": "ee9ab4151e4fc6811fa482d620ae7b03",
"AppPassword": "xiqbxbmdflpgewdg"
```

> [!CAUTION]
> Google Client Secret, Facebook App Secret, và Gmail App Password **đang nằm trong source code**. Nếu push lên GitHub public, toàn bộ tài khoản bị compromised. **Phải dùng User Secrets hoặc Environment Variables ngay.**

### 2.3 Hardcoded Connection String trong [WebFilmDbContext.cs](file:///d:/Project_WebPhim/webfilm/webfilm/Models/WebFilmDbContext.cs) (dòng 28)

```csharp
=> optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;...");
```

> [!WARNING]
> Connection string bị hardcode trực tiếp trong code, bỏ qua config từ [appsettings.json](file:///d:/Project_WebPhim/webfilm/webfilm/appsettings.json). Thêm `#warning` compiler warning đã để lại nhưng chưa sửa.

### 2.4 Code "chết" trong [Admin/Index.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Admin/Index.cshtml) — dòng 375-390

Đoạn code JavaScript `deleteMovie` confirm + AJAX nằm **ngoài bất kỳ function nào**, sẽ **chạy ngay khi trang load** → gây lỗi runtime:

```javascript
// Dòng 375-390: Code ngoài function, chạy ngay khi load
if (confirm("Ông giáo có chắc chắn muốn tiễn biệt...")) {
    $.post('/Admin/DeleteMovie/' + id, ...);  // 'id' và 'title' undefined
}
```

### 2.5 Bug Logic tìm kiếm trong `MoviesController.Index()` — dòng 50-53

```csharp
if (!string.IsNullOrEmpty(searchString))
{
    // BUG: Lọc theo genres thay vì searchString!
    moviesQuery = moviesQuery.Where(m => m.Genres.Any(g => genres.Contains(g.Slug)));
}
```

Search bar trong Admin trang quản lý phim **không hoạt động đúng** — nó lọc theo genre thay vì tên phim.

### 2.6 Magic Link hardcode IP — [AuthController.cs](file:///d:/Project_WebPhim/webfilm/webfilm/Controllers/AuthController.cs) dòng 128-130

```csharp
string myIp = "10.21.6.41";
string port = "5265";
var callbackUrl = $"http://{myIp}:{port}/Auth/VerifyMagicLink?...";
```

> [!WARNING]
> Link đăng nhập sẽ **không hoạt động** nếu deploy trên server khác hoặc qua HTTPS. Cần dùng `Url.Action()` với absolute URL.

---

## 3. 🟡 VẤN ĐỀ CẤU TRÚC & KIẾN TRÚC (Architecture Issues)

### 3.1 Không có tầng Service / Repository

Toàn bộ business logic nằm trực tiếp trong Controller → vi phạm **Single Responsibility Principle**:

```
❌ Controller → DbContext (hiện tại)
✅ Controller → Service → Repository → DbContext (chuẩn)
```

**Cần tạo:**
- `IMovieService` / `MovieService`
- `IUserService` / `UserService`
- `IGenreService` / `GenreService`

### 3.2 Thiếu ViewModel / DTO

Các Controller trả thẳng Entity Model ra View → vi phạm separation of concerns:
- Không có `MovieCreateViewModel`, `MovieEditViewModel`
- Quá phụ thuộc vào `ViewBag` / `ViewData` → dễ null reference, khó test

### 3.3 Tên thư mục sai: `Servies` thay vì `Services`

```
📁 Servies/        ← Sai chính tả
📁 Services/       ← Đúng
```

### 3.4 Thiếu cấu trúc Areas

Admin và User nên tách thành Areas riêng biệt:
```
📁 Areas/
  📁 Admin/
    📁 Controllers/
    📁 Views/
  📁 User/
    📁 Controllers/
    📁 Views/
```

### 3.5 Inline CSS quá nhiều

~700 dòng CSS nằm inline trong [_Layout.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Shared/_Layout.cshtml), ~500 dòng trong [Index.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Home/Index.cshtml), ~300 dòng trong [Details.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Home/Details.cshtml)... Cần extract ra file [.css](file:///d:/Project_WebPhim/webfilm/webfilm/wwwroot/css/site.css) riêng.

---

## 4. 🟡 VẤN ĐỀ LOGIC & NGHIỆP VỤ (Business Logic Issues)

### 4.1 ViewCount không tăng khi xem phim

[Watch()](file:///d:/Project_WebPhim/webfilm/webfilm/Controllers/HomeController.cs#121-131) action trong [HomeController](file:///d:/Project_WebPhim/webfilm/webfilm/Controllers/HomeController.cs#12-16) **không tăng `ViewCount`** khi user xem phim:

```csharp
public async Task<IActionResult> Watch(int id)
{
    var movie = await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);
    // ❌ Thiếu: movie.ViewCount += 1; await _context.SaveChangesAsync();
    return View(movie);
}
```

### 4.2 Sidebar "Hot Trong Tuần" dùng dữ liệu giả

[Index.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Home/Index.cshtml) dòng 68-80: Sidebar hiển thị hardcoded "Tên phim hot thứ @i" và "1.2M lượt xem" thay vì lấy từ database:

```html
<div class="text-white small text-truncate">Tên phim hot thứ @i</div>
<small class="text-muted">1.2M lượt xem</small>
```

### 4.3 Sidebar "Đánh Giá Cao" hoàn toàn giả

Dòng 106-124: Hiển thị "Phim đỉnh cao số @i" với rating cố định 9.5 — không kết nối database.

### 4.4 Phân trang Admin tính sai tổng số trang

`MoviesController.Index()` tính `TotalPages` từ **toàn bộ Movies** thay vì từ **kết quả đã lọc**:

```csharp
int totalMovies = await _context.Movies.CountAsync();  // ❌ Đếm tất cả
// ✅ Phải đếm sau khi lọc: int totalMovies = await moviesQuery.CountAsync();
```

### 4.5 Tập phim không liên kết đúng với video

[Watch.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Home/Watch.cshtml) hiển thị `Model.TrailerUrl` cho **mọi tập phim**, không phân biệt episode nào. Cần lấy `Episode.VideoUrl` theo query param `ep`.

### 4.6 Slug không tự động tạo

Model [Movie](file:///d:/Project_WebPhim/webfilm/webfilm/Models/Movie.cs#6-54) có field `Slug` nhưng không có logic auto-generate slug từ Title khi tạo phim mới.

### 4.7 Xóa phim không xóa file poster

[DeleteMovie()](file:///d:/Project_WebPhim/webfilm/webfilm/Controllers/AdminController.cs#43-67) chỉ xóa record DB, không xóa file ảnh trên server → rác tích tụ.

### 4.8 Episodes thiếu Authorize

[EpisodesController](file:///d:/Project_WebPhim/webfilm/webfilm/Controllers/EpisodesController.cs#9-13) không có `[Authorize(Roles = "Admin")]` → bất kỳ ai cũng tạo được tập phim.

---

## 5. 🔵 VẤN ĐỀ UX/UI (User Experience Issues)

### 5.1 Trang Watch thiếu Video Player chuyên nghiệp

- Chỉ dùng `<video>` tag hoặc iframe thô
- **Thiếu:** Plyr.js hoặc Video.js player với controls đẹp, quality selector, pip mode

### 5.2 Không có trang User Profile

Menu dropdown có "Hồ sơ của tôi" nhưng link dẫn đến `#` — chưa implement.

### 5.3 Bookmark chưa hoạt động

Nút "Bookmark" trong header chỉ là link `href="#"` → không có chức năng thực tế.

### 5.4 Không có phân trang cho trang Category

Khi có nhiều phim, trang Category load toàn bộ → performance kém, UX xấu.

### 5.5 Footer links toàn là `#`

Tất cả link "Điều khoản", "Chính sách riêng tư", "Khiếu nại bản quyền"... đều không hoạt động.

### 5.6 Trang Error thiếu thiết kế

Trang [Error.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Shared/Error.cshtml) dùng template mặc định, không phù hợp với theme dark của web.

### 5.7 Thiếu Loading State / Skeleton Screen

Khi load danh sách phim, không có skeleton loading → user thấy trang trống.

### 5.8 Trang Admin không responsive tốt

Sidebar CSS có lỗi cú pháp (`min-vh-100;` không có property name), responsive trên mobile chưa hoàn chỉnh.

### 5.9 Nút "Tắt đèn" và "Báo lỗi" không hoạt động

Trang Watch có 2 nút nhưng không có JavaScript xử lý.

### 5.10 Không có SEO metadata

- Thiếu `<meta name="description">`
- Thiếu Open Graph tags cho chia sẻ mạng xã hội
- Thiếu structured data (JSON-LD) cho phim

---

## 6. 🟢 CẢI TIẾN & NÂNG CẤP ĐƯỢC ĐỀ XUẤT

### 6.1 Tính năng thiếu quan trọng

| # | Tính năng | Mức ưu tiên | Mô tả |
|---|---|---|---|
| 1 | **Hệ thống Comment/Review** | 🔴 Cao | Cho phép user bình luận, đánh giá phim (1-5 sao) |
| 2 | **Bookmark/Watchlist** | 🔴 Cao | Lưu phim yêu thích, xem lại danh sách đã lưu |
| 3 | **Lịch sử xem** | 🟡 Trung bình | Ghi nhớ phim đã xem, tập đã xem để tiếp tục |
| 4 | **Hệ thống thông báo** | 🟡 Trung bình | Thông báo khi phim yêu thích ra tập mới |
| 5 | **Trang User Profile** | 🔴 Cao | Đổi tên, avatar, xem lịch sử, quản lý bookmark |
| 6 | **Quản lý Genre (Admin)** | 🟡 Trung bình | CRUD thể loại trong admin panel |
| 7 | **Quản lý User (Admin)** | 🔴 Cao | Xem, ban, đổi role user |
| 8 | **Dashboard thống kê** | 🟡 Trung bình | Biểu đồ lượt xem, phim mới, user mới theo ngày/tháng |
| 9 | **Phân trang mọi nơi** | 🔴 Cao | Category, Search results, Episode list đều cần phân trang |
| 10 | **API cho Mobile** | 🟢 Thấp | REST API endpoints cho app mobile tương lai |

### 6.2 Cải tiến kỹ thuật

| # | Hạng mục | Hành động |
|---|---|---|
| 1 | **User Secrets** | Chuyển tất cả secrets ra khỏi [appsettings.json](file:///d:/Project_WebPhim/webfilm/webfilm/appsettings.json) |
| 2 | **Repository Pattern** | Tạo tầng Repository + Service |
| 3 | **ViewModels** | Tạo ViewModel cho từng trang thay vì dùng ViewBag |
| 4 | **Logging** | Thêm Serilog structured logging |
| 5 | **Caching** | Dùng `IMemoryCache` cho danh sách phim hot, thể loại |
| 6 | **Validation** | Thêm FluentValidation cho tất cả form input |
| 7 | **Error Handling** | Global exception handler middleware |
| 8 | **Migration** | Dọn dẹp migration history, thêm seed data chuyên nghiệp |
| 9 | **Unit Tests** | Thêm xUnit + Moq cho business logic |
| 10 | **CSS Extract** | Chuyển toàn bộ inline CSS ra file riêng |

### 6.3 Ý tưởng sáng tạo

| # | Ý tưởng | Mô tả |
|---|---|---|
| 1 | **Dark/Light Mode Toggle** | Cho phép user chuyển giao diện sáng/tối |
| 2 | **Trailer Preview on Hover** | Khi hover vào poster phim, auto-play trailer nhỏ (kiểu Netflix) |
| 3 | **Continue Watching** | Hiển thị section "Tiếp tục xem" với progress bar cho từng phim |
| 4 | **Smart Recommendations** | Gợi ý phim dựa trên thể loại đã xem, rating |
| 5 | **Watch Party** | Xem phim cùng bạn bè qua SignalR sync playback |
| 6 | **Keyboard Shortcuts** | Space = pause, →/← = tua, F = fullscreen |
| 7 | **Multiple Video Sources** | Cho phép chọn server khác nhau (Server 1, Server 2...) |
| 8 | **Progressive Image Loading** | Blur-up technique cho poster, lazy load ảnh |
| 9 | **Toàn màn hình rạp phim** | Khi "Tắt đèn", dim toàn bộ trang chỉ để lại video |
| 10 | **PWA Support** | Progressive Web App cho phép cài lên điện thoại |

---

## 7. CHECKLIST SỬA THEO THỨ TỰ ƯU TIÊN

### 🔴 Ưu tiên 1 — Sửa ngay (Bugs & Security)
- [ ] Sửa XSS vulnerability trong [Watch.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Home/Watch.cshtml) (sanitize `Html.Raw`)
- [ ] Chuyển secrets ra User Secrets / Environment Variables
- [ ] Xóa hardcoded connection string trong [WebFilmDbContext.cs](file:///d:/Project_WebPhim/webfilm/webfilm/Models/WebFilmDbContext.cs)
- [ ] Sửa dead code trong [Admin/Index.cshtml](file:///d:/Project_WebPhim/webfilm/webfilm/Views/Admin/Index.cshtml) (dòng 375-390)
- [ ] Sửa bug search trong `MoviesController.Index()` (dòng 50-53)
- [ ] Sửa Magic Link hardcode IP → dùng `Url.Action()` absolute URL
- [ ] Thêm `[Authorize]` cho [EpisodesController](file:///d:/Project_WebPhim/webfilm/webfilm/Controllers/EpisodesController.cs#9-13)

### 🟡 Ưu tiên 2 — Hoàn thiện chức năng
- [ ] Implement ViewCount tăng khi xem phim
- [ ] Thay dữ liệu giả sidebar bằng dữ liệu thật từ DB
- [ ] Sửa Watch.cshtml load đúng Episode.VideoUrl thay vì TrailerUrl
- [ ] Tự động generate slug khi tạo phim
- [ ] Thêm phân trang cho trang Category
- [ ] Sửa tổng trang phân trang Admin (đếm sau filter)
- [ ] Implement trang User Profile
- [ ] Implement Bookmark/Watchlist

### 🟢 Ưu tiên 3 — Cải tiến & Nâng cấp
- [ ] Tách inline CSS ra file riêng
- [ ] Tạo tầng Service/Repository
- [ ] Thêm ViewModel cho mỗi trang
- [ ] Sửa tên thư mục `Servies` → `Services`
- [ ] Thêm hệ thống Comment/Review
- [ ] Trang Admin dashboard thống kê
- [ ] Nút "Tắt đèn" và "Báo lỗi" hoạt động
- [ ] SEO metadata + Open Graph tags
- [ ] Custom Error pages phù hợp theme

---

## 8. ĐÁNH GIÁ TỔNG THỂ

| Tiêu chí | Điểm (1-10) | Nhận xét |
|---|---|---|
| **Cấu trúc code** | 4/10 | Thiếu Service layer, quá nhiều logic trong Controller |
| **Bảo mật** | 3/10 | XSS, lộ secrets, thiếu authorization |
| **Logic nghiệp vụ** | 5/10 | Nhiều tính năng chưa hoàn thiện, dữ liệu giả |
| **UX/UI** | 6/10 | Giao diện dark theme đẹp nhưng nhiều phần chưa functional |
| **Code Quality** | 4/10 | Dead code, hardcode values, inline CSS |
| **Khả năng mở rộng** | 3/10 | Monolithic, không có DI patterns |
| **Tổng thể** | **4.2/10** | Prototype tốt, cần nhiều cải tiến để production-ready |

> [!IMPORTANT]
> Dự án có nền tảng UI/UX tốt (dark theme đẹp kiểu Netflix), nhưng cần sửa các lỗi bảo mật nghiêm trọng và hoàn thiện nhiều tính năng trước khi có thể deploy cho người dùng thực.
