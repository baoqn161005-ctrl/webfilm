# Backend Refactor Checklist

Checklist này là nguồn theo dõi chính cho phần backend.
Nguyên tắc:
- Mỗi hạng mục hoàn thành sẽ đổi từ `[ ]` sang `[x]`
- Chỉ tick khi đã build sạch
- Ưu tiên giảm DRY mà không đổi hành vi

## Core Structure

- [x] Tách lại cây thư mục backend theo `Controllers/Admin`, `Controllers/Public`, `Controllers/Api`
- [x] Tách `WebFilmDbContext` sang `Data/`
- [x] Tách entity sang `Models/Entities`
- [x] Chuẩn hóa namespace cho controller chính
- [x] Tách service cơ bản: `EmailSender`, `MovieAdminService`, `UserProfileService`
- [x] Tách viewmodel cơ bản: movie form, profile, magic-link login

## Current User / Identity Access

- [x] Tạo `ICurrentUserService`
- [x] Cài `GetEmail()`
- [x] Cài `GetUserAsync()`
- [x] Cài `GetUserIdAsync()`
- [x] Đăng ký `IHttpContextAccessor`
- [x] Đăng ký DI cho `ICurrentUserService`
- [x] Refactor `HomeController` dùng `ICurrentUserService`
- [x] Refactor `ReviewsController` dùng `ICurrentUserService`
- [ ] Refactor `AuthController` dùng `ICurrentUserService` ở các chỗ phù hợp

## DRY Cleanup

- [x] Tạo `IBookmarkService` và chuyển logic bookmark khỏi `HomeController`
- [x] Tạo `IReviewService` và chuyển logic review khỏi `ReviewsController`
- [x] Tạo `IMovieFilterService` hoặc `IMovieQueryService` cho filter/query phim
- [x] Gom logic `Json(success/message)` về helper hoặc base controller
- [x] Gom logic build claims vào helper/service auth
- [x] Tách `MagicLinkService` cho token + verify + final login
- [x] Bỏ `ViewBag` dữ liệu form movie, đưa về viewmodel đầy đủ
- [x] Gom query lấy phim hot/top-rated vào service riêng

## Admin / Business Services

- [x] Tách `GenreAdminService`
- [x] Tách `EpisodeAdminService`
- [x] Tách `UserAdminService`
- [x] Hoàn thiện CRUD backend còn thiếu cho admin user
- [x] Hoàn thiện CRUD backend còn thiếu cho admin genre

## Safety / Production Readiness

- [x] Khóa toàn bộ route admin bằng `[Authorize(Roles = "Admin")]`
- [x] Đổi action xóa sang `POST` hoặc `DELETE` + antiforgery
- [x] Validate upload poster: loại file, kích thước, tên file an toàn
- [x] Tách `IFileStorageService` cho upload ảnh
- [x] Chuẩn hóa logging backend
- [x] Dọn warning nullability ở backend

## Notes

- Build sạch gần nhất sau safety phase: `2026-03-31`
- Trạng thái xác minh: `0 Warning(s), 0 Error(s)` với lệnh build chuẩn của dự án

