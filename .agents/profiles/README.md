# Environment profiles

Chọn profile phù hợp trước khi chạy lệnh có tác động. Đây là guardrails cho agent, không phải cấu hình runtime của app.

- `local/`: thao tác trong workspace và dịch vụ local có thể tái tạo.
- `staging/`: kiểm tra và quan sát; không thay đổi dữ liệu nếu chưa nằm trong quy trình được chỉ định.
- `production/`: chỉ đọc health/log/metrics; deploy, migration và ghi dữ liệu do người vận hành kiểm soát.

MCP server/credentials là cấu hình theo máy hoặc secret store; không commit `mcp.json` chứa endpoint nội bộ/token vào repo. Profile hiện chưa tự kết nối MCP nào.
