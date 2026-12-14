# Release and deploy

1. Xem CI trong `.github/workflows/` và quy trình trong `docs/runbooks/RUNBOOK.md`.
2. Rà build/test, migration, biến môi trường, backup, health check và rollback.
3. Giữ staging trước production; backup trước migration.
4. Agent chuẩn bị thay đổi/lệnh/runbook; production deploy do người vận hành kiểm soát.
5. Sau phát hành, kiểm tra health/metrics theo runbook và ghi nhận bước rollback nếu cần.
