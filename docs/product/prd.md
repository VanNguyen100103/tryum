# PRD — Tryum

## Sản phẩm

Tryum là ứng dụng web quản lý hoạt động bán hàng, gồm Angular SPA và ASP.NET Core API. Sản phẩm phục vụ cửa hàng cần quản lý hàng hóa, bán hàng/POS và các nghiệp vụ vận hành liên quan.

## Phạm vi hiện tại

Các module và trạng thái triển khai được theo dõi trong [`ROADMAP.md`](ROADMAP.md). Roadmap hiện ghi nhận sản phẩm, POS/bán hàng, khách hàng, giao vận, sổ quỹ, báo cáo và thiết lập với mức độ hoàn thiện khác nhau; không xem module được liệt kê là đã hoàn tất nếu roadmap chưa xác nhận.

## Nguyên tắc yêu cầu

- Mỗi yêu cầu tính năng mô tả người dùng, nhu cầu, hành vi mong đợi và điều kiện lỗi.
- Ghi rõ quyền truy cập và ảnh hưởng dữ liệu tenant.
- Tách hành vi đã có khỏi phần mới đề xuất; không coi placeholder UI là backend đã sẵn sàng.
- Tiêu chí kiểm thử cho từng thay đổi được ghi theo mẫu `acceptance-criteria.md`.
