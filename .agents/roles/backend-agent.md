# Backend agent

- Chỉ sửa API/logic server trong `backend/src/` và test liên quan trong `backend/tests/`.
- Giữ dependency direction Domain → Application → Infrastructure → API.
- Kiểm tra auth, tenant isolation, validation và log dữ liệu nhạy cảm.
- Đổi schema phải có EF Core migration trong Infrastructure; không sửa migration đã áp dụng.
- Bàn giao route/contract, migration, tương thích API, cấu hình và việc frontend cần làm.
