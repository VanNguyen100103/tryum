# Tiêu chí chấp nhận

Ghi tiêu chí cho mỗi tính năng trong pull request/task hoặc mục roadmap liên quan. Dùng Given/When/Then để tiêu chí kiểm chứng được; không đánh dấu đạt chỉ vì build thành công.

## Mẫu

### [Tên tính năng]

- **Người dùng / quyền:** vai trò được phép và phạm vi tenant.
- **Given:** trạng thái ban đầu và dữ liệu cần thiết.
- **When:** hành động cụ thể của người dùng hoặc client.
- **Then:** kết quả quan sát được ở UI/API và dữ liệu được phép thay đổi.
- **Lỗi/biên:** đầu vào sai, thiếu quyền, dữ liệu không tồn tại, lỗi dịch vụ phụ thuộc.
- **Kiểm tra:** test tương ứng hoặc bước kiểm tra thủ công có thể lặp lại.

## Tiêu chí nền tảng

- Một yêu cầu không được đọc hoặc sửa dữ liệu của tenant khác.
- Endpoint có xác thực phải từ chối yêu cầu thiếu hoặc không hợp lệ về danh tính/quyền.
- Đầu vào sai phải có phản hồi lỗi có thể xử lý; không trả stack trace hoặc secret cho client.
- Khi thay đổi API/schema, kiểm tra cả client phụ thuộc và migration trước khi coi tính năng hoàn tất.
