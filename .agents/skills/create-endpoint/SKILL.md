# Create an API endpoint

1. Xem endpoint cùng nhóm trong `backend/src/Tryum.Api/Endpoints/`.
2. Kiểm tra Application contract, Domain rule, tenant context, auth policy và OpenAPI.
3. Đặt nghiệp vụ đúng lớp; endpoint xử lý HTTP và gọi service phù hợp.
4. Validate input; không tin tenant/user ID do client gửi; không log secret/payload nhạy cảm.
5. Thêm test phù hợp; nếu đổi contract, cập nhật Angular client và tài liệu gốc.
6. Chạy `dotnet test backend/Tryum.slnx` khi được yêu cầu kiểm tra.
