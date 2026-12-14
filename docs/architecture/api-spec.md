# Quy ước API

## Nguồn contract

- Endpoint thật nằm trong `backend/src/Tryum.Api/`; kiểm tra code và client Angular trước khi sửa.
- OpenAPI/Scalar được bật trong môi trường Development tại `backend/src/Tryum.Api/Program.cs`; không mặc định endpoint tài liệu API được public ở production.
- `backend/src/Tryum.Api/Tryum.Api.http` chứa request mẫu để phát triển.

## Khi thêm hoặc đổi endpoint

- Dùng đúng nhóm endpoint và application service hiện hữu; giữ endpoint mỏng.
- Xác thực và authorization ở server; kiểm tra tenant context và quyền trên từng đường đọc/ghi.
- Validate request; giữ response/status code nhất quán với endpoint cùng nhóm.
- Đổi request/response phải cập nhật Angular client và test liên quan trong cùng phạm vi thay đổi.
- Không log token, OTP, mật khẩu, connection string hoặc payload nhạy cảm.
