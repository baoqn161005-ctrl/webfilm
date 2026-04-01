# UI Checklist

Checklist này dùng để theo dõi tiến độ nâng cấp giao diện web phim lên mức đẹp, hiện đại và gần production hơn.

Nguyên tắc:
- Chỉ tick khi phần giao diện đã làm xong và kiểm tra trực tiếp trên màn hình
- Ưu tiên hoàn thành `P0` trước, sau đó mới đến `P1` và `P2`
- Nếu một hạng mục ảnh hưởng nhiều màn hình, chỉ tick khi đã đồng bộ toàn bộ

## P0: Phải Có

- [x] Chuẩn hóa màu chủ đạo, màu nền, màu nhấn, màu text
- [x] Chọn 1 hệ font nhất quán cho toàn site
- [x] Chuẩn hóa button, input, badge, card, modal
- [x] Chuẩn hóa spacing, border-radius, shadow
- [x] Làm lại header gọn và hiện đại hơn
- [x] Làm search box đẹp hơn, dễ dùng hơn
- [x] Làm mobile menu dùng tốt
- [x] Thiết kế lại hero/banner trang chủ
- [x] Sắp lại các section trang chủ có thứ bậc rõ ràng
- [x] Chuẩn hóa card phim dùng chung toàn site
- [x] Thêm hover effect đẹp cho card phim
- [x] Hiển thị badge như `HD`, `Full HD`, `Tập mới`, `Hot`
- [x] Làm lại trang chi tiết phim theo kiểu cinematic
- [x] Nút `Xem ngay` nổi bật hơn
- [x] Bố cục mô tả, thể loại, năm, diễn viên, đạo diễn rõ ràng hơn
- [x] Làm lại trang xem phim cho rõ player và danh sách tập
- [x] Làm rõ trạng thái tập đang xem
- [x] Làm lại trang category/filter cho dễ nhìn
- [x] Hiển thị active filter rõ ràng
- [x] Làm phân trang đẹp hơn
- [x] Làm empty state đẹp khi không có phim
- [x] Làm lại modal đăng nhập
- [x] Làm lại trang profile
- [ ] Làm lại trang bookmark/watchlist
- [x] Responsive tốt cho mobile và tablet

## P1: Nên Có

- [x] Thêm backdrop lớn cho trang chi tiết phim
- [x] Có section `phim liên quan`
- [x] Có section `đề xuất cho bạn`
- [x] Có skeleton loading cho danh sách phim
- [x] Có loading state cho tìm kiếm
- [x] Có error state đẹp cho các thao tác AJAX
- [x] Tối ưu dropdown thể loại/quốc gia
- [x] Tối ưu layout footer
- [x] Thêm icon đồng bộ toàn site
- [x] Đồng bộ các form admin/public
- [x] Làm dashboard admin rõ khối hơn
- [x] Làm table admin đẹp và dễ scan hơn
- [x] Chuẩn hóa toast/alert/success/error message
- [x] Cải thiện typography cho title phim, mô tả, metadata
- [x] Tối ưu tỷ lệ ảnh poster và fallback ảnh lỗi

## P2: Polish Cao Cấp

- [x] Thêm animation page-load nhẹ
- [x] Thêm stagger reveal cho section trang chủ
- [x] Thêm micro-interaction cho hover/click
- [x] Thêm transition cho dropdown và modal
- [x] Có glass/gradient/subtle texture hợp lý
- [x] Tối ưu cảm giác `cinema` cho trang detail/watch
- [x] Có continue watching UI
- [x] Có lịch sử xem giao diện đẹp
- [x] Có chip/filter tag đẹp hơn
- [x] Tối ưu toàn bộ mobile spacing thủ công từng màn

## Ưu Tiên

1. Design system
2. Header + home page
3. Movie card dùng chung
4. Detail page
5. Watch page
6. Category/filter
7. Auth/profile/bookmark
8. Admin polish
