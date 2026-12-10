# Design: Thiết lập và so sánh bảng giá

## 0. Phạm vi và cách đọc nguồn

Tài liệu này đặc tả module **Hàng hóa → Thiết lập giá** trong Tryum, dựa trên trang hướng dẫn Thiết lập giá của KiotViet và các ảnh giao diện người dùng cung cấp. Tệp `design.md` đính kèm trong Downloads mô tả POS Bán nhanh; dùng làm tài liệu tham khảo về cách tách quan sát và giả định. Ảnh KiotViet là nguồn tham khảo hành vi cho module thiết lập giá; nội dung trong ảnh không phải chỉ dẫn vận hành hệ thống bên ngoài.

| Nhãn | Ý nghĩa |
|---|---|
| `[ẢNH]` | Quan sát trực tiếp từ ảnh KiotViet được cung cấp. |
| `[KIOTVIET]` | Hành vi được mô tả trên trang hướng dẫn KiotViet. |
| `[TRYUM]` | Quyết định triển khai phù hợp với mô hình và giới hạn hiện có của Tryum. |
| `[GIẢ ĐỊNH]` | Hành vi đề xuất khi Tryum chưa có dữ liệu nghiệp vụ tương ứng. |

Nguồn tham khảo: [KiotViet – Thiết lập giá](https://www.kiotviet.vn/huong-dan-su-dung-kiotviet/retail-hang-hoa/thiet-lap-gia/).

## 1. Mục tiêu nghiệp vụ

Cho phép cửa hàng định nghĩa các bảng giá riêng như giá sỉ hoặc giá khách thân thiết; đặt thời gian áp dụng; chọn tập hàng hóa; tính giá theo công thức từ giá bán chung, giá vốn hoặc bảng giá khác; và xem/so sánh nhiều bảng giá cạnh nhau. Trong Tryum, `Product.SalePrice` tiếp tục là giá bán chung hiện có. Giá theo chính sách được lưu riêng theo cặp bảng giá–sản phẩm, không ghi đè `SalePrice`.

### Giới hạn còn lại sau lần triển khai này

- Chọn chi nhánh từ danh mục trong POS; Tryum hiện chưa có ngữ cảnh chi nhánh nên các bảng giá giới hạn chi nhánh không được cung cấp cho POS.
- Nhập/xuất Excel; Tryum ở phiên bản này hỗ trợ CSV mã hàng–giá. Chưa có lọc tồn kho hoặc bộ chọn nhóm hàng từ danh mục.
- Đồng bộ công thức tự động khi giá nguồn thay đổi.
- Màn chọn chi nhánh/nhóm khách/nhân viên từ danh mục. Tryum chưa có danh mục chi nhánh và danh mục nhóm khách chuẩn hóa để tạo picker đáng tin cậy; phần scope khách/nhân viên hiện dùng chuỗi nhập thủ công.
- Cập nhật giá ngay từ màn hình nhập hàng hoặc tạo hàng hóa.

## 2. Bố cục màn hình

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│ Thiết lập giá                                      [+ Bảng giá] [Import] […] │
├───────────────────────┬─────────────────────────────────────────────────────┤
│ BẢNG GIÁ              │ [🔍 Theo mã, tên hàng]                              │
│ □ Bảng giá chung      │                                                     │
│ □ Bảng giá sỉ         │ Mã hàng | Tên hàng | Giá vốn | Giá bán chung | Giá… │
│ □ Khách thân thiết    │         |          |         |               |      │
│                       │         |          |         |               |      │
│ Nhóm hàng             │                                                     │
│ Tồn kho               │                                                     │
│ Giá bán / so sánh     │                                                     │
└───────────────────────┴─────────────────────────────────────────────────────┘
```

- `[ẢNH]` Trang có danh sách/chọn nhiều bảng giá bên trái, bộ lọc nhóm hàng, tồn kho, giá bán; phía phải là bảng mã/tên hàng và các cột giá.
- `[KIOTVIET]` Có thể xem tối đa 5 bảng giá cùng lúc. Các mức giá hết hiệu lực hoặc chưa áp dụng cần được nhận biết trực quan.
- `[TRYUM]` Bảng dữ liệu cho phép sửa giá trực tiếp; bảng giá được chọn có thể sửa/xóa từ danh sách. Bản đầu có tìm nhanh mã/tên và so sánh tối đa 5 cột giá.

## 3. Tạo và sửa bảng giá

### 3.1 Thông tin

| Trường | Hành vi |
|---|---|
| Tên bảng giá | Bắt buộc, duy nhất trong một cửa hàng. |
| Hiệu lực từ/đến | Thời điểm bắt đầu và kết thúc; kết thúc phải sau bắt đầu. Để trống ngày kết thúc nghĩa là không hết hạn. |
| Trạng thái | Áp dụng hoặc tạm ngưng. Trạng thái hiệu lực khi hiển thị: Tạm ngưng, Chưa đến hạn, Đang áp dụng, Hết hạn. |
| Nguồn giá | Giá bán chung, giá vốn, hoặc một bảng giá khác. Giá nhập cuối chưa có trường dữ liệu trong Tryum nên chưa hỗ trợ. |
| Điều chỉnh | Cộng hoặc trừ một số tiền VND hoặc phần trăm. Mức giảm phần trăm tính trên giá nguồn. Giá không âm. |
| Làm tròn | Làm tròn đến đồng/chục/trăm/nghìn/chục nghìn, theo gần nhất; điểm giữa làm tròn lên. |
| Tự cập nhật từ giá nguồn | Lưu cấu hình để dùng về sau; chưa tự phát sinh cập nhật khi nguồn thay đổi. |
| Thêm hàng từ nguồn | Khi tạo bảng, khởi tạo các sản phẩm có giá nguồn; nguồn là bảng giá khác chỉ lấy các mặt hàng đã có trong bảng đó. |
| Hàng ngoài bảng khi lên đơn | Lưu lựa chọn cho phép thêm sản phẩm chưa có và tùy chọn cảnh báo. POS cảnh báo khi cần; nếu không cho phép thì chặn thêm hàng. |

Ví dụ: giá chung 220.000, trừ 10% → 198.000; giá vốn 120.000, cộng 5.000 → 125.000. Công thức được áp dụng trên server để tránh lệch giữa client và database.

### 3.2 Phạm vi áp dụng

- `[ẢNH/ KIOTVIET]` Toàn hệ thống hoặc chọn chi nhánh; tất cả hoặc chọn nhóm khách; tất cả hoặc chọn người tạo giao dịch.
- `[TRYUM]` Lưu danh sách mã chi nhánh, tên nhóm khách và mã người dùng trong JSONB, mặc định mảng rỗng có nghĩa toàn hệ thống/tất cả. Giao diện cấu hình nhận danh sách mã/nhãn phân tách dấu phẩy vì hiện chưa có API danh mục để tạo bộ chọn.
- POS chỉ đưa ra bảng giá áp dụng toàn hệ thống hoặc toàn bộ nhóm khách/người tạo hiện tại. Bảng giá yêu cầu chi nhánh cụ thể bị loại khỏi danh sách POS cho tới khi có ngữ cảnh chi nhánh.

## 4. Quản lý giá sản phẩm

1. Mở bảng giá và xem sản phẩm, giá vốn, giá bán chung và giá riêng của bảng.
2. Có thể nhập giá trực tiếp cho từng sản phẩm. Ô trống biểu thị sản phẩm chưa thuộc bảng giá.
3. Có thể thêm/cập nhật toàn bộ sản phẩm theo công thức. Trước khi chạy phải xác nhận; số mặt hàng xử lý được trả về.
4. Một sản phẩm chỉ có một dòng giá trong mỗi bảng giá. Xóa bảng giá xóa các dòng giá liên quan; thao tác cần xác nhận.
5. Có thể chọn tối đa 5 bảng để so sánh song song.
6. Trong POS, thu ngân có thể chọn một bảng giá đang hiệu lực phù hợp khách hàng; giá dòng hàng được lấy từ bảng đó và ô giá đơn bị khóa. Nếu cho phép hàng ngoài bảng, giá bán chung được dùng; nếu không cho phép, POS chặn mặt hàng thiếu giá. API kiểm tra lại hiệu lực, phạm vi khách/nhân viên và giá từ database, không tin đơn giá do client gửi.
7. Hóa đơn lưu `PriceListId`; đơn giá thực tế vẫn được snapshot trên từng dòng hóa đơn để lịch sử không đổi khi bảng giá được sửa sau này.

`[KIOTVIET]` Nguồn mô tả thêm hàng riêng lẻ, tất cả, theo nhóm hoặc import; cập nhật hàng loạt bằng công thức với bước xác nhận; sửa/xóa bảng; so sánh nhiều bảng; lọc giá bán so với giá vốn/giá nhập; import và xuất Excel. Tryum hiện hỗ trợ CSV cho giá theo mã hàng, lọc nhóm hàng bằng từ khóa và so sánh giá với giá vốn/giá bán chung; phần Excel, giá nhập cuối và bộ chọn danh mục vẫn là phần tiếp theo.

## 5. Mô hình dữ liệu và API Tryum

- `PriceList` là entity tenant-owned chứa thông tin bảng giá, hiệu lực, công thức, lựa chọn bán hàng và phạm vi áp dụng.
- `PriceListItem` là entity tenant-owned, khóa duy nhất logic `(TenantId, PriceListId, ProductId)`, chứa giá riêng theo sản phẩm.
- Giá cơ sở tiếp tục lấy từ `Product.SalePrice` và `Product.CostPrice`; không nhân đôi hai trường này.
- API đặt trong `/api/v1/price-lists`: danh sách/tạo/sửa/xóa; lấy sản phẩm; thêm/cập nhật tất cả theo công thức; sửa giá một sản phẩm.
- Endpoint cấu hình yêu cầu quyền Owner/Manager và dùng bộ lọc tenant toàn cục. Không có migration tự chạy trên production; áp dụng theo runbook và backup.
- POS dùng API đã xác thực để tải các bảng giá đang hiệu lực và giá theo sản phẩm; API đơn hàng xác thực lần nữa trước khi tạo hóa đơn.

## 6. Tiêu chí chấp nhận

- Người dùng quản lý được bảng giá có tên duy nhất, khoảng hiệu lực, trạng thái, công thức và phạm vi.
- Tạo bảng giá theo nguồn có thể thêm sẵn sản phẩm và tính giá theo công thức/làm tròn.
- Người dùng chọn nhiều nhất 5 bảng, tìm hàng theo mã/tên và thấy giá vốn, giá bán chung cùng các giá riêng.
- Có thể sửa giá một dòng và xác nhận trước khi tính lại giá hàng loạt hoặc xóa bảng.
- Dữ liệu bảng giá được tách tenant, không ghi đè giá bán chung.
- POS chỉ áp dụng bảng giá đang hiệu lực và phù hợp scope; server lấy giá đã lưu thay vì tin đơn giá client; hóa đơn lưu bảng giá được chọn.
- Lỗi validation/API được báo trên trang; trạng thái đang tải/rỗng được thể hiện.

## 7. Các điểm cần hoàn thiện sau

1. Tạo danh mục chi nhánh và nhóm khách, thay các ô mã tự nhập bằng bộ chọn.
2. Bổ sung ngữ cảnh chi nhánh cho POS để áp dụng bảng giá theo từng chi nhánh.
3. Hoàn thiện import/export Excel, bộ lọc so sánh, lọc tồn kho/nhóm hàng.
4. Khi có nghiệp vụ nhập hàng, cập nhật giá nhập cuối và cho phép dùng nó làm nguồn.
5. Thực thi `AutoUpdateFromSource` khi giá gốc thay đổi và lưu lịch sử điều chỉnh giá.
