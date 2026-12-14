# Production guardrails

- Chỉ đọc health, logs và metrics.
- Không ghi DB, chạy migration/deploy, đổi secret, xóa resource hoặc chạy lệnh có tác động.
- Khi có sự cố, bàn giao bằng chứng và hướng xử lý cho người vận hành.
