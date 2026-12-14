# Chạy dự án local

## Frontend Angular

```powershell
cd frontend
npm ci
npm start
```

## Backend ASP.NET Core

```powershell
dotnet restore backend/Tryum.slnx
dotnet run --project backend/src/Tryum.Api/Tryum.Api.csproj
```

API cần cấu hình DB và các dịch vụ tùy tính năng. Xem `backend/src/Tryum.Api/appsettings.Development.json`, `docker-compose.dev.yml` và `deploy/.env.example`; không commit secret thật.

## Kiểm tra

```powershell
dotnet test backend/Tryum.slnx
cd frontend
npm test
```

Lệnh chỉ là hướng dẫn; kiểm tra phụ thuộc và service cần thiết đã sẵn sàng trước khi chạy.
