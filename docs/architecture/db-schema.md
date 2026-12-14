# Schema cơ sở dữ liệu

## Nguồn sự thật

- Entity/domain: `backend/src/Tryum.Domain/`.
- EF Core context và entity configuration: `backend/src/Tryum.Infrastructure/Persistence/`.
- Migration được lưu tại `backend/src/Tryum.Infrastructure/Persistence/Migrations/`.
- Test persistence/tenant isolation: `backend/tests/Tryum.UnitTests/Persistence/`.

Không duy trì bản chép tay danh sách cột trong tài liệu này. Khi sửa schema, thêm migration EF Core có thể review; kiểm tra tenant isolation và cập nhật test. Trên môi trường dùng dữ liệu thật, theo [`../runbooks/RUNBOOK.md`](../runbooks/RUNBOOK.md), backup trước migration và không reset/drop bảng.
