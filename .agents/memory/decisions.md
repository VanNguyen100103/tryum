# Quyết định dùng chung

- Stack backend là ASP.NET Core/.NET 10; frontend là Angular 22. `backend/Tryum.slnx` và `frontend/package.json` là căn cứ.
- Giữ Domain → Application → Infrastructure/API; migration EF Core thuộc Infrastructure.
- Dockerfile ở `infra/docker/`; Compose, proxy và script vận hành ở `deploy/`.
- Chỉ tách package dùng chung khi có consumer thực tế; không duy trì DTO TypeScript trùng tay với C#.
