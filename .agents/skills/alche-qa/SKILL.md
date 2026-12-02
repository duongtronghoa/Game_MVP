---
name: alche-qa
description: "Thiết kế/chạy kiểm thử Alche-Boom, truy vết FR/NFR tới TC và evidence, regression và đánh giá release readiness. Dùng cho logic, integration, input đồng thời, reset và lỗi game; chứng minh thuật toán bot chuyên sâu thuộc alche-bot-safety."
---

# Kiểm thử và bằng chứng Alche-Boom

Các đường dẫn mô tả tính từ root repo. Đọc nhiệm vụ, spec/plan/contracts/code liên
quan, [constitution](../../../.specify/memory/constitution.md) và [GDD](../../../References/Alche-Boom_GDD_v1.0.md)
§15, §17.3–17.5, §17.14. Tham chiếu KB-01 tại §9.3, CFG-01 tại §4.4 và điều kiện
kích hoạt feature ở §14.1; không tạo bảng phím/thông số riêng cho QA.

## Chọn và thiết kế kiểm tra

- Phân biệt yêu cầu thiết kế test với yêu cầu chạy test. Kiểm kê build/test runner,
  revision, fixture và thiết bị thật trước thực thi. Không tạo project engine chỉ
  để chạy khi chưa có stack được xác nhận. Tiếp tục thiết kế test độc lập nếu thiếu build.
- Scan TC đã có trong GDD/specs trước cấp ID. Mỗi TC ghi FR/NFR, mục tiêu, level,
  tiền điều kiện, dữ liệu, bước/lệnh, expected đo được, actual, status và evidence.
  Truy vết hai chiều qua module/decision/task/report; tìm requirement/test mồ côi.
- Ưu tiên logic rủi ro cao và integration: fuse/interval boundary, propagation và
  vật cản, batch chain, swept damage/loại đồng thời, quota, kết quả, pause/focus,
  replay/reset/listener. Có independent expected fixture để tránh helper cùng sai.
  Test bot đối chiếu witness, no-path và forecast; dùng alche-bot-safety khi cần
  thẩm định mô hình. Giữ test cho mọi Must-have; Should/Could chỉ chạy khi kích hoạt.
- Test đủ cấu hình: một người + một/hai bots; hai người; hai người + một/hai bots.
  Kiểm tra đầu vào cấu hình không hợp lệ, thiếu map/spawn/asset và khởi tạo dở dang.
- Với thay đổi tài liệu/metadata nhỏ, kiểm tra nội dung/liên kết/định dạng tương ứng;
  không viết unit test chỉ so khớp câu chữ. Không áp coverage 100% làm mục tiêu máy móc.

## Input ứng dụng và phần cứng

TC-16 và TC-17 trong GDD kiểm hai lớp khác nhau. Event tổng hợp có thể kiểm routing
slot, nhấn/giữ/nhả, cạnh đặt bom, trật tự phím, phím đối nhau, clear-held sau focus
và ngữ cảnh menu. Nó không kiểm ma trận điện tử/rollover của bàn phím.

Hardware test cần người nhấn thật trên model/layout/kết nối được ghi cùng OS/API
input. Theo KB-01 hiện hành, thử hai hướng cùng hành động mỗi người, đổi thứ tự
nhấn/nhả và lặp; GDD TC-17 đề xuất 16 tổ hợp sáu phím. Giữ hai hướng không có nghĩa
game phải đi chéo; expected movement vẫn theo luật phân giải hướng đã xác nhận.
Không có thiết bị thì ghi giới hạn; khi tới lần chạy cụ thể bị cản trở, ghi Blocked.
Không kết luận mọi bàn phím đều đạt từ một model hoặc từ vị trí WASD/Arrow Keys.

## Thực thi và ghi kết quả

Chạy các check phù hợp, giữ command/procedure, exit code/log, build/config hash,
thời điểm, người chạy và environment. Chụp/đo thật khi cần; bảo toàn lịch sử Fail
và liên kết defect cùng regression sau sửa. Nếu crash/không chạy được, phân biệt
lỗi môi trường với hành vi sai bằng chứng cụ thể.

- **Not tested**: mới thiết kế hoặc chưa thực thi; actual chưa có.
- **Blocked**: có điều kiện cụ thể cản lần chạy, ghi điều kiện để gỡ.
- **Pass/Fail**: đã chạy, đối chiếu expected/actual và có evidence.

NFR threshold đề xuất chưa duyệt phải được giữ nhãn; ghi máy/driver/render setting,
phương pháp và sample khi đo. Không bịa FPS hoặc dùng số liệu toán trong
`References/Alche-Boom_Verification.json` làm Pass game, benchmark hay hardware test.

## Bàn giao

Cập nhật test record/trace/defect theo artifact của feature trong
[workflow](../../../docs/SPECKIT-WORKFLOW.md), kèm kết luận trong phạm vi đã kiểm.
Release cần clean build chạy theo hướng dẫn trên môi trường ghi nhận, đủ cấu hình,
offline, license/Credits và review developer khác. Không kết luận release-ready
khi còn Blocker/Critical hoặc test Must-have bắt buộc chưa đạt. Chưa chạy game thì
nêu tooling/document checks riêng, không hợp nhất hai loại kết quả.
