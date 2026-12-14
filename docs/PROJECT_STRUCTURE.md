# Cấu trúc dự án Tryum

```text
Tryum/
├── .agents/
│   ├── orchestrator.md  Điều phối và tổng hợp agent
│   ├── roles/           architect, frontend-agent, backend-agent, qa-tester, devops-agent
│   ├── profiles/        local, staging, production + guardrails (không commit mcp.json chứa secret)
│   ├── rules/           Quy tắc chung, trỏ tới AGENTS.md/docs
│   ├── skills/          create-endpoint, build-ui-component, write-playwright-test
│   ├── workflows/       feature-delivery, bugfix-triage, release-deploy
│   └── memory/          decisions.md, known-issues.md
├── .github/workflows/
│   ├── ci.yml           Build/test backend .NET và frontend Angular
│   ├── build-api.yml    Build/publish API image
│   ├── deploy-web.yml   Deploy frontend
│   ├── security.yml, dast.yml, pentest-ai.yml
│   ├── a11y.yml, uptime.yml, nightly-check.yml
│   └── ai-dev.yml, auto-maintain.yml
├── docs/
│   ├── PROJECT_STRUCTURE.md
│   ├── product/         prd.md, acceptance-criteria.md, ROADMAP.md, TODO.md
│   ├── architecture/    system-overview.md, api-spec.md, db-schema.md
│   ├── conventions/     coding-style.md, security-and-rbac.md
│   ├── runbooks/        local-setup.md, RUNBOOK.md, troubleshooting*.md
│   ├── setup/           PAYMENT_SETUP.md, SMS_SETUP.md
│   └── security/        SECURITY_PLAN.md
├── backend/             ASP.NET Core: Api, Application, Domain, Infrastructure, tests
├── infra/docker/        Dockerfile.api, Dockerfile.api.auto, Dockerfile.web
├── deploy/              Compose, Caddy/Nginx, giám sát và script vận hành
├── frontend/             Angular SPA
├── scripts/              Công cụ repo (a11y, ...)
├── coordination/         task-board, locks, handoff-notes, contracts-changelog
├── .gitignore            Quy tắc bỏ qua file cho toàn repo (phải nằm ở root)
├── .dockerignore         File loại trừ khỏi Docker build context
├── docker-compose.dev.yml Stack phát triển local
└── AGENTS.md             Bootstrap nạp hướng dẫn đầy đủ từ `.agents/AGENTS.md`
```

Mã nguồn backend là .NET (`backend/Tryum.slnx`); frontend là Angular. Tài liệu vận hành chính nằm trong `docs/runbooks/`; cấu hình deploy thực tế nằm trong `deploy/`. Hướng dẫn trong `.agents/` mô tả cách làm việc, không thay thế cấu hình runtime.

Workflow hiện có chưa tách riêng `e2e.yml`; kiểm thử nằm trong CI hiện tại và frontend dùng Vitest. Không thêm workflow E2E riêng cho tới khi dự án có E2E runner và mục tiêu chạy rõ ràng.

Tài liệu Markdown sản phẩm, vận hành, setup và bảo mật được gom trong `docs/`. Hướng dẫn dành cho agent nằm trong `.agents/`; `AGENTS.md` ở root chỉ giữ bootstrap để Codex tự nạp hướng dẫn.

Dockerfile nằm trong `infra/docker/`; Compose, Caddy/Nginx, giám sát và script vận hành nằm trong `deploy/`.

`.gitignore` không thể chuyển vào `.github/`: Git chỉ áp dụng `.github/.gitignore` cho file bên trong `.github/`, nên các quy tắc cho `backend/`, `frontend/` và root sẽ mất tác dụng.
