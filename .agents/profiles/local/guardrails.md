# Local guardrails

- Chỉ dùng dữ liệu/service local hoặc mock.
- Chỉ reset/seed DB local sau khi chắc chắn dữ liệu có thể tái tạo.
- Không đọc, in log hoặc commit secret thật; dùng file mẫu trong `deploy/.env.example`.
