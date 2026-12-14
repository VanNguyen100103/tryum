# Quy ước code

- Theo formatter, nullable/analyzer và naming convention sẵn có trong từng project; tránh đổi style diện rộng khi làm tính năng.
- Giữ Domain độc lập với framework/infrastructure; đặt use case ở Application và truy cập DB/tích hợp ngoài qua Infrastructure.
- Giữ Angular component tập trung vào UI; tái sử dụng service/model hiện có và xử lý loading, empty, error.
- Hạn chế abstraction mới nếu chưa có nơi dùng rõ ràng.
- Thay đổi hành vi nên có test gần module đó. Backend dùng solution `backend/Tryum.slnx`; frontend dùng scripts trong `frontend/package.json`.
- Commit/PR mô tả mục đích và rủi ro; không bao gồm secret hoặc file môi trường thật.
