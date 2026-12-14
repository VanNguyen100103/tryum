# Tài liệu dự án Tryum

```text
docs/
├── product/       PRD, tiêu chí, roadmap và TODO
├── architecture/  Kiến trúc, API và dữ liệu
├── conventions/   Quy ước code và bảo mật
├── runbooks/      Setup local, vận hành và troubleshooting
├── setup/         Hướng dẫn payment và SMS
├── security/      Kế hoạch bảo mật
└── PROJECT_STRUCTURE.md
```

## Nguồn tham chiếu

- `product/ROADMAP.md` là nguồn hiện hành về module và trạng thái tính năng.
- `runbooks/RUNBOOK.md` là runbook vận hành/deploy chính.
- `runbooks/troubleshooting-log.md` là sổ sự cố đã gặp.
- `security/SECURITY_PLAN.md` là kế hoạch kiểm tra bảo mật/chất lượng.
- Model/migration EF Core và endpoint trong backend là nguồn thực tế cho schema/API.

Tài liệu sản phẩm, kiến trúc, setup, bảo mật và vận hành được gom trong `docs/`. Hướng dẫn agent ở `.agents/`; root giữ `AGENTS.md` bootstrap để Codex nạp nội dung hướng dẫn đó.
