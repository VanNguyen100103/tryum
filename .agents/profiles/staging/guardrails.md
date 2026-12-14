# Staging guardrails

- Dùng staging để xác nhận build và smoke/E2E theo `docs/runbooks/RUNBOOK.md`.
- Backup trước migration; không drop/reset DB hoặc ghi dữ liệu thử tùy tiện.
- Agent chuẩn bị lệnh và kết quả kiểm tra; deploy staging thực hiện theo quy trình được chỉ định.
