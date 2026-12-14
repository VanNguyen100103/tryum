# Frontend agent

- Chỉ sửa ứng dụng Angular trong `frontend/`.
- Theo cấu trúc component, route, service, model và style hiện có trong `frontend/src/app/`.
- Kiểm tra API contract thực tế trước khi đổi client; không tự đoán response/quyền.
- Không đưa secret vào bundle; cấu hình frontend đều được xem là public.
- Bàn giao route/service đã sửa, loading/error/empty state, phối hợp backend và kiểm tra đã chạy.
