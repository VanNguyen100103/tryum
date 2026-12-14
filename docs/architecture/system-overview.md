# Tổng quan kiến trúc

```text
Người dùng → Cloudflare / Caddy → Angular SPA (`frontend/`)
                                  │ HTTPS API
                                  ▼
                    ASP.NET Core (`backend/src/Tryum.Api`)
                       ├── Application — use cases/contracts
                       ├── Domain — entities/business rules
                       └── Infrastructure — EF Core, Redis, providers
                                  │
       PostgreSQL · Redis/Upstash · RabbitMQ · Cloudflare R2 · providers
```

## Vị trí mã nguồn

- Web: `frontend/src/` (Angular).
- API: `backend/src/Tryum.Api/Endpoints/` cùng các nhóm endpoint chuyên biệt.
- Use case/contracts: `backend/src/Tryum.Application/`.
- Entity/quy tắc miền: `backend/src/Tryum.Domain/`.
- EF Core, migration và tích hợp ngoài: `backend/src/Tryum.Infrastructure/`.
- Test backend: `backend/tests/`; workflow CI/CD: `.github/workflows/`.
- Hạ tầng triển khai: `deploy/` và `docker-compose.dev.yml`.

Backend giữ chiều phụ thuộc Domain → Application → Infrastructure/API. Chi tiết topology production và các node đang vận hành nằm trong [`../runbooks/RUNBOOK.md`](../runbooks/RUNBOOK.md).
