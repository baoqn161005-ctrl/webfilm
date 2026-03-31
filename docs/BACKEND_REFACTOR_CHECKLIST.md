# Backend Refactor Checklist

Checklist này là ngu?n theo dõi chính cho ph?n backend.
Nguyên t?c:
- M?i h?ng m?c hoàn thành s? d?i t? `[ ]` sang `[x]`
- Ch? tick khi dã build s?ch
- Uu tiên gi?m DRY mà không d?i hành vi

## Core Structure

- [x] Tách l?i cây thu m?c backend theo `Controllers/Admin`, `Controllers/Public`, `Controllers/Api`
- [x] Tách `WebFilmDbContext` sang `Data/`
- [x] Tách entity sang `Models/Entities`
- [x] Chu?n hóa namespace cho controller chính
- [x] Tách service co b?n: `EmailSender`, `MovieAdminService`, `UserProfileService`
- [x] Tách viewmodel co b?n: movie form, profile, magic-link login

## Current User / Identity Access

- [x] T?o `ICurrentUserService`
- [x] Cài `GetEmail()`
- [x] Cài `GetUserAsync()`
- [x] Cài `GetUserIdAsync()`
- [x] Ðang ký `IHttpContextAccessor`
- [x] Ðang ký DI cho `ICurrentUserService`
- [x] Refactor `HomeController` dùng `ICurrentUserService`
- [x] Refactor `ReviewsController` dùng `ICurrentUserService`
- [ ] Refactor `AuthController` dùng `ICurrentUserService` ? các ch? phù h?p

## DRY Cleanup

- [x] T?o `IBookmarkService` và chuy?n logic bookmark kh?i `HomeController`
- [x] T?o `IReviewService` và chuy?n logic review kh?i `ReviewsController`
- [x] T?o `IMovieFilterService` ho?c `IMovieQueryService` cho filter/query phim
- [x] Gom logic `Json(success/message)` v? helper ho?c base controller
- [x] Gom logic build claims vào helper/service auth
- [x] Tách `MagicLinkService` cho token + verify + final login
- [x] B? `ViewBag` d? li?u form movie, dua v? viewmodel d?y d?
- [x] Gom query l?y phim hot/top-rated vào service riêng

## Admin / Business Services

- [ ] Tách `GenreAdminService`
- [ ] Tách `EpisodeAdminService`
- [ ] Tách `UserAdminService`
- [ ] Hoàn thi?n CRUD backend còn thi?u cho admin user
- [ ] Hoàn thi?n CRUD backend còn thi?u cho admin genre

## Safety / Production Readiness

- [ ] Khóa toàn b? route admin b?ng `[Authorize(Roles = "Admin")]`
- [ ] Ð?i action xóa sang `POST` ho?c `DELETE` + antiforgery
- [ ] Validate upload poster: lo?i file, kích thu?c, tên file an toàn
- [ ] Tách `IFileStorageService` cho upload ?nh
- [ ] Chu?n hóa logging backend
- [ ] D?n warning nullability ? backend

## Notes

- Build s?ch g?n nh?t sau DRY cleanup complete: `2026-03-31`
- Tr?ng thái xác minh: `0 Warning(s), 0 Error(s)` v?i l?nh build chu?n c?a d? án
