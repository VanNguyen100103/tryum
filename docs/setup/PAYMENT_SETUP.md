# Thanh toán chuyển khoản + webhook SePay

Tài liệu ngắn để cấu hình và kiểm thử luồng: **POS tạo hóa đơn → hiện VietQR → khách chuyển khoản → SePay gọi webhook → API tự xác nhận đơn**.

## 1. Luồng hoạt động

```
POS (Angular)                API (.NET)                         SePay
     │  POST /api/v1/orders      │                                │
     ├──────────────────────────>│ tạo Order + OrderLine          │
     │                           │ + Payment(Transfer, Pending)    │
     │  GET  /orders/{id}/vietqr │                                │
     ├──────────────────────────>│ sinh URL ảnh VietQR            │
     │  <img src="img.vietqr.io">│ (amount + addInfo = HD000123)  │
     │                           │                                │
     │  (khách quét mã)          │                                │
     │                           │   POST /api/v1/payments/sepay/webhook
     │                           │<───────────────────────────────┤
     │                           │ verify HMAC + chống trùng       │
     │                           │ khớp mã HD... → Confirmed       │
     │  poll GET /orders/{id}    │                                │
     ├──────────────────────────>│ Status = Completed             │
     │  → đóng QR, in hóa đơn    │                                │
```

## 2. Cấu hình

### API (local: `appsettings.Development.json`)

```jsonc
"SePay": {
  "WebhookSecret": "dev-sepay-secret-change-me", // Secret Key tạo trên SePay
  "ApiKey": "",                                  // dùng thay HMAC nếu muốn
  "BankBin": "970436",                           // Vietcombank; xem https://api.vietqr.io/v2/banks
  "BankName": "Vietcombank",
  "AccountNumber": "0000000000",                 // thay bằng số thật
  "AccountName": "TRYUM DEMO",
  "VietQrTemplate": "compact2",
  "PublicApiUrl": "http://localhost:5111",
  "TimestampToleranceSeconds": 300,
  "AllowSimulation": true
}
```

> Production đặt qua biến môi trường (`deploy/.env` → `docker-compose.prod.yml`):
> `SEPAY_WEBHOOK_SECRET`, `SEPAY_BANK_BIN`, `SEPAY_ACCOUNT_NUMBER`, `SEPAY_ACCOUNT_NAME`… (xem `deploy/.env.example`).

### Trên my.sepay.vn

1. **Webhooks → Thêm webhook**
2. URL: `https://<API_DOMAIN>/api/v1/payments/sepay/webhook`
3. Bảo mật: **HMAC-SHA256** → tạo Secret Key → dán vào `SEPAY_WEBHOOK_SECRET`
4. Tài khoản: **Tất cả tài khoản** · Loại giao dịch: **Tiền vào**
5. Lưu. Có thể bấm **Gửi thử** của SePay (payload mẫu) — API trả 200 nếu chữ ký đúng.

Trang **Cài đặt** trong app hiển thị đúng URL webhook, chế độ bảo mật và tài khoản nhận tiền (số tài khoản được che 4 số cuối).

## 3. Bảo mật & chống trùng

- Chữ ký: `X-SePay-Signature = "sha256=" + HMAC_SHA256(secret, "{X-SePay-Timestamp}.{raw_body}")`.
  API đọc **raw body** (không parse rồi serialize lại) và từ chối timestamp lệch quá ±5 phút.
- API Key (nếu chọn): `Authorization: Apikey <key>`, so sánh constant-time.
- Chống trùng: bảng `payment_webhook_events` có `UNIQUE(provider, event_id)`; SePay retry/replay
  cùng `id` giao dịch sẽ trả 200 nhưng **không cộng tiền lần hai**.
- Hóa đơn chỉ được cộng tiền khi nội dung chuyển khoản chứa mã dạng `HD000123`.
- Webhook chưa cấu hình secret ở môi trường Production sẽ bị từ chối (503) — fail closed.

## 4. Kiểm thử không cần tiền thật

### Cách A — nút “Giả lập (dev)” trên POS

1. Chạy API với `ASPNETCORE_ENVIRONMENT=Development` (hoặc bật `SePay:AllowSimulation`).
2. Bán một đơn chọn **Chuyển khoản** → màn hình QR hiện ra.
3. Bấm **Giả lập (dev)** → API tạo payload y như SePay và gọi thẳng processor.

### Cách B — gọi API bằng curl

```bash
curl -X POST http://localhost:5111/api/v1/payments/sepay/simulate \
  -H "Authorization: Bearer <access_token>" \
  -H "Content-Type: application/json" \
  -d '{"orderCode":"HD000123"}'
```

### Cách C — gửi webhook thật (đã ký) vào endpoint

```bash
TS=$(date +%s)
BODY='{"id":92704,"gateway":"Vietcombank","transferType":"in","transferAmount":180000,"content":"HD000123 chuyen tien","referenceCode":"FT240123"}'
SIG="sha256=$(printf '%s' "$TS.$BODY" | openssl dgst -sha256 -hmac "$SEPAY_WEBHOOK_SECRET" -hex | sed 's/^.* //')"

curl -X POST https://<API_DOMAIN>/api/v1/payments/sepay/webhook \
  -H "Content-Type: application/json" \
  -H "X-SePay-Timestamp: $TS" \
  -H "X-SePay-Signature: $SIG" \
  --data "$BODY"
# → {"success":true}
```

## 5. Lưu ý triển khai

- API nằm sau Caddy: `UseForwardedHeaders()` đã bật để `X-Forwarded-Proto` giữ HTTPS,
  tránh `UseHttpsRedirection` trả 307 cho webhook (SePay chỉ nhận 200/201).
- Chạy migration: `dotnet ef database update` hoặc để `APPLY_MIGRATIONS_ON_STARTUP=true`
  (migration `AddSales` tạo bảng `orders`, `order_lines`, `payments`, `payment_webhook_events`
  và sequence `order_code_seq`).
- Không commit secret thật. Nếu nghi lộ, tạo Secret Key mới trên SePay và cập nhật env.
