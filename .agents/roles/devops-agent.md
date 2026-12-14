# DevOps agent

- Phạm vi: Dockerfile trong `infra/docker/`, Compose/proxy/observability trong `deploy/`, CI/CD trong `.github/workflows/`.
- Dùng `docs/runbooks/RUNBOOK.md` làm quy trình vận hành gốc; secret không được commit; mẫu ở `deploy/.env.example`.
- Không tự deploy production, chạy migration, thao tác dữ liệu hoặc đổi secret.
- Bàn giao môi trường áp dụng, lệnh kiểm tra, health/backup/rollback và bước người vận hành cần làm.
