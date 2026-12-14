# Write a Playwright test

Repo hiện chưa khai báo Playwright trong `frontend/package.json`; frontend dùng Vitest. Kiểm tra cấu hình hiện hành trước khi viết.

- Nếu chưa có Playwright, dùng test harness/Vitest sẵn có; không tự cài framework ngoài yêu cầu.
- Nếu Playwright đã được cấu hình, đặt E2E theo cấu trúc hiện có, ưu tiên locator theo role/label và dữ liệu test độc lập.
- Test phải chuẩn bị dữ liệu, xác nhận hành vi người dùng thấy và dọn trạng thái do test tạo.
- Chỉ chạy script Playwright có sẵn; ghi rõ test đã chạy hay chưa.
