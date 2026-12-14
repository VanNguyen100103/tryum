# Bảo mật và phân quyền

- Quy trình kiểm tra chính thức ở [`../security/SECURITY_PLAN.md`](../security/SECURITY_PLAN.md); vấn đề đã gặp ở [`../runbooks/troubleshooting-log.md`](../runbooks/troubleshooting-log.md).
- Authorization phải kiểm tra ở API/server; ẩn nút trên Angular không thay thế kiểm tra quyền.
- Query/mutation dữ liệu tenant phải giữ tenant isolation và có test liên quan khi thay đổi.
- Không ghi secret vào git. Dùng `deploy/.env.example` làm mẫu; secret thật chỉ ở cấu hình runtime/secret store.
- Không trả stack trace, OTP, token hoặc thông tin xác thực trong response/log.
- Trước thay đổi auth, payment, webhook hoặc dữ liệu tenant, kiểm tra negative case và đường lỗi.
