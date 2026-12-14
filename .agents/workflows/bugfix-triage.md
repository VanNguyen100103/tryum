# Bug fix triage

1. Ghi bước tái hiện, kết quả mong đợi/thực tế; khoanh vùng frontend, API, DB hay hạ tầng.
2. Dùng log, code path và test để tìm nguyên nhân; sửa đúng lớp sở hữu.
3. Thêm test hồi quy phù hợp rồi sửa nguyên nhân gốc.
4. Kiểm tra auth, tenant isolation, migration và tương thích API.
5. Chạy kiểm tra liên quan; báo thay đổi, bằng chứng và phần chưa xác minh.
