# Tryum — Hướng dẫn chung cho agent

Đây là hướng dẫn chung trong repo. Chỉ dẫn gần file hơn có thể bổ sung quy tắc cho thư mục đó. Đọc playbook liên quan trong `.agents/` và tài liệu gốc trong `docs/` trước khi thay đổi API, schema, bảo mật hoặc quy trình deploy.

## Quy tắc làm việc

- Giữ thay đổi gọn trong phạm vi yêu cầu; không tự ý đổi kiến trúc hay di chuyển mã nguồn.
- Backend là ASP.NET Core/.NET solution tại `backend/Tryum.slnx`; frontend là Angular tại `frontend/`.
- Tôn trọng ranh giới Domain → Application → Infrastructure → API hiện có. Không để Domain phụ thuộc lớp ngoài.
- API contract và quyết định dữ liệu phải khớp với tài liệu hiện hành. Nếu thay đổi contract/schema, cập nhật tài liệu trong `docs/` và migration.
- Không commit secret, token, thông tin cá nhân hoặc file `.env` thật. Dùng `deploy/.env.example` cho tên biến và giá trị mẫu an toàn.
- Không tự chạy migration phá hủy, xóa dữ liệu, deploy production hoặc thay secret.
- Trước khi kết thúc, nêu file đã sửa và kiểm tra đã thực hiện; không tuyên bố test thành công nếu chưa chạy.

## Nhiều agent

- Chỉ chia việc khi phần việc độc lập và ranh giới file rõ ràng.
- Báo rõ file/module phụ trách và bàn giao thay đổi API/schema cho agent phụ thuộc.
- Không tạo quy trình task board hoặc lock file nếu phiên làm việc hiện tại không cần phối hợp song song.

## Môi trường

- Áp dụng chi tiết trong `.agents/profiles/` cho local, staging và production.
- Local: build/test và dịch vụ giả lập; chỉ reset DB local khi dữ liệu có thể tái tạo.
- Staging: chạy kiểm tra theo `docs/runbooks/RUNBOOK.md`; backup trước migration, không drop bảng.
- Production: chỉ đọc log/metrics/health. Không tự deploy, migration, ghi DB hoặc thay secret.
