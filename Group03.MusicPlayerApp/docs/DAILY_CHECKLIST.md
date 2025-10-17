# 🗓️ DAILY WORKFLOW CHECKLIST

Mục tiêu: Tiến độ nhịp nhàng, tránh nghẽn; ai cũng biết làm gì mỗi ngày.

## Mỗi sáng
- Pull main; cập nhật branch cá nhân (`feature/<role>-<task>`)
- Đọc `Issues` được assign; cập nhật TODO của mình
- Chạy app nhanh để xác thực môi trường OK

## Làm việc trong ngày
- Code theo contracts; nếu cần đổi contract → tạo PR/issue và ping liên quan
- Commit nhỏ, message rõ; push tối thiểu 2 lần/ngày
- Với UI: ưu tiên mock trước, wiring thật sau
- Với Services/Data: viết console/UT nhỏ để kiểm tra trước khi giao cho UI

## Cuối ngày
- Tạo PR (draft nếu chưa xong) + checklist test thủ công
- Cập nhật status ở Teams/Zalo + blockers (nếu có)

## Nhịp phối hợp
- TV1: chốt hợp đồng service sớm đầu tuần, cập nhật nếu thay đổi
- TV2 ↔ TV5: thống nhất FFT shape; fallback mock nếu chưa có
- TV3 ↔ TV4: sự kiện chọn bài, chuyển bài mượt
- TV6 ↔ TV1: migration & mapping thống nhất ngay khi đổi schema
