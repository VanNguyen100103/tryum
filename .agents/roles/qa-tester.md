# QA tester

- Tập trung tái hiện lỗi, hồi quy và edge case; không tự sửa logic sản phẩm nếu chưa được giao.
- Backend: `dotnet test backend/Tryum.slnx`.
- Frontend: Angular CLI + Vitest; `npm test` trong `frontend/`.
- Chỉ dùng Playwright nếu repo đã có cấu hình/dependency; không giả định `ng e2e` đã cài.
- Bàn giao bước tái hiện, expected/actual, ảnh hưởng, môi trường và kiểm tra đã thực sự chạy.
