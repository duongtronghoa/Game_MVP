# Alche-Boom — bản sao đọc gọn

Bản sao độc lập từ working tree ngày 25/11/2026. Đây là source và tài liệu để đọc/tiếp tục phát triển, **chưa phải game hoặc build đã nghiệm thu**. Thư mục này không chứa lịch sử Git và không sửa repository gốc.

## Đọc theo thứ tự

1. [Bối cảnh thiết kế](Game_context.md) — mục tiêu gameplay gốc.
2. [GDD v2.7.1](References/Alche-Boom_GDD_v2.7.1.md) — luật và yêu cầu chi tiết; các mục mở rộng vẫn cần quyết định phạm vi.
3. [Kế hoạch engineering 4 tuần](docs/plans/master-prompt-v3-execution.md) — module, phân công A/B, phụ thuộc, effort và rủi ro. Đây là kế hoạch đề xuất, chưa là bằng chứng triển khai.
4. [Acceptance và truy vết](docs/qa/game-context-v27-acceptance.md) — các ca kiểm tra được thiết kế; kết quả game hiện là **Not tested**.
5. [Code Unity](src/Assets/Scripts/) — xem các assembly theo thứ tự Contracts → Simulation → Controllers → Presentation → Bootstrap.
6. [Credits](CREDITS.md) — trạng thái tài nguyên thực sự có trong bản sao.

## Mở project

Mở **`src/`** bằng Unity Editor **6000.6.5f1**. Giữ nguyên `src/Assets` cùng mọi file `.meta`, `src/Packages/manifest.json`, `packages-lock.json` và `src/ProjectSettings`. Unity sẽ tự tạo lại `Library`, `Temp` và file IDE khi mở.

`src/Assets/Scripts` hiện là prototype simulation hai người trên map mẫu; bot, Campaign và nhiều luật trong GDD chưa có trong code này. `src/ProjectSettings/EditorBuildSettings.asset` chưa khai báo scene; các thư mục Audio/Scenes/Settings/Sprites chỉ có README giữ chỗ. Vì vậy bản sao **chưa có đường chạy/build game hoàn chỉnh**. Chưa có kết quả Unity test/build/smoke xác nhận cho `src/`.

## Phạm vi làm việc hiện được giữ

PC offline, bàn phím P1 WASD/P2 Arrow Keys, tối đa hai người thật và hai bot, tổng không quá bốn Actor. Kế hoạch core dùng giả định bốn tuần và dành thời gian riêng cho review, tích hợp, regression. GDD mô tả mục tiêu rộng hơn; Campaign/progression cần gate và thêm capacity, còn gamepad hoặc năm Actor không thuộc phạm vi đang giữ. GitHub Issues 12 tuần là backlog khác, chưa thay thế kế hoạch này.

## Vì sao bản sao ngắn

Chỉ giữ một Unity project (`src/`) và các tài liệu cần để hiểu yêu cầu → kế hoạch → code → acceptance. Không chép project diagnostic `Unity/AlcheBoom/`, Spec Kit/agent setup, PixelFX chưa tích hợp, DOCX/slide, report lịch sử, build, log, cache hay `.git`. Những thứ đó vẫn ở repository gốc. Ba tài liệu Markdown được sửa **link nội bộ trong bản sao** để tránh trỏ tới file không mang theo; code và Unity settings được copy nguyên trạng.