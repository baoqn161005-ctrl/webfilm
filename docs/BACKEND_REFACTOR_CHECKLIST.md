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

- [ ] Tạo `IBookmarkService` và chuyển logic bookmark khỏi `HomeController`
- [ ] Tạo `IReviewService` và chuyển logic review khỏi `ReviewsController`
- [ ] Tạo `IMovieFilterService` hoặc `IMovieQueryService` cho filter/query phim
- [ ] Gom logic `Json(success/message)` về helper hoặc base controller
- [ ] Gom logic build claims vào helper/service auth
- [ ] Tách `MagicLinkService` cho token + verify + final login
- [ ] Bỏ `ViewBag` dữ liệu form movie, đưa về viewmodel đầy đủ
- [ ] Gom query lấy phim hot/top-rated vào service riêng

## Admin / Business Services

- [ ] Tách `GenreAdminService`
- [ ] Tách `EpisodeAdminService`
- [ ] Tách `UserAdminService`
- [ ] Hoàn thiện CRUD backend còn thiếu cho admin user
- [ ] Hoàn thiện CRUD backend còn thiếu cho admin genre

## Safety / Production Readiness

- [ ] Khóa toàn bộ route admin bằng `[Authorize(Roles = "Admin")]`
- [ ] Đổi action xóa sang `POST` hoặc `DELETE` + antiforgery
- [ ] Validate upload poster: loại file, kích thước, tên file an toàn
- [ ] Tách `IFileStorageService` cho upload ảnh
- [ ] Chuẩn hóa logging backend
- [ ] Dọn warning nullability ở backend

## Notes

- Build sạch gần nhất sau khi thêm `ICurrentUserService`: `2026-03-31`
- Trạng thái xác minh: `0 Warning(s), 0 Error(s)` với lệnh build chuẩn của dự án
