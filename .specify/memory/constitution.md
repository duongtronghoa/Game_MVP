# Alche-Boom Constitution

**Version**: 0.1.0 | **Status**: Draft baseline | **Created / Last Amended**: 2026-10-23
**Ratified**: Chưa có quyết định phê duyệt riêng của nhóm.

Baseline này chuyển các ràng buộc trong References/Alche-Boom_Master_Prompt_v2.md
thành nguyên tắc làm việc. Nó chưa chốt engine, MVP, phím hành động hoặc ngưỡng hiệu năng.

## Core Principles

### I. Giữ đúng phạm vi và năng lực

- Game PC, offline trên một máy, điều khiển bàn phím; tối đa hai người thật, có thể
  thêm một đến hai bots, tổng số nhân vật không quá bốn. Đặc tả bao phủ các cấu hình
  một người + bots, hai người, hai người + một bot, hai người + hai bots.
- P1 di chuyển bằng WASD, P2 bằng Arrow Keys. Các hành động còn lại dùng duy nhất
  một Keybinding Matrix được liên kết từ đặc tả, implementation và test.
- Nhóm có Dev A và Dev B, bốn tuần / 28 ngày lịch. Ghi số ngày làm việc và giờ khả
  dụng; dành 20–25% năng lực từng tuần cho review, tích hợp, sửa lỗi và regression.
- Chọn một core loop MVP, đánh giá MoSCoW; roguelite, sinh map, boss nhiều phase
  và AI phức tạp chưa phải tính năng được cam kết.

### II. Đặc tả có thể truy vết

- Mỗi FR có nguồn, tiền điều kiện, kết quả màn hình, thay đổi trạng thái, MoSCoW,
  owner, reviewer, phụ thuộc, acceptance criteria đo được và TC tương ứng.
- Dùng namespace FR, NFR, TR, AST, TC, RISK nhất quán toàn dự án. Tra cứu ID đã
  có trước khi cấp ID mới; không đổi ID đã được tham chiếu chỉ để sắp xếp lại.
- Mỗi NFR có môi trường, cách đo và ngưỡng; ngưỡng mới được ghi là đề xuất cho đến
  khi có quyết định. Không biến giả định thành yêu cầu đã được phê duyệt.
- Duy trì liên kết Requirement → module/decision → task → TC → evidence → report.

### III. Kiến trúc dựa trên công nghệ thực tế

- Kiểm tra repository và tài liệu trước khi xác định engine, ngôn ngữ, phiên bản,
  build và test runner. Thiếu căn cứ thì đề xuất lựa chọn và ghi phần chưa rõ.
- Chốt quyết định công nghệ trước implementation phụ thuộc engine hoặc API cụ thể.
  Có thể tiếp tục đặc tả, khảo sát và thiết kế không phụ thuộc engine trong lúc chờ.
- Module có chủ sở hữu, interface, đơn vị, tọa độ, ownership dữ liệu và chiều phụ
  thuộc rõ; tránh vòng phụ thuộc. Pattern chỉ chọn nếu giải quyết vấn đề cụ thể.
- Thay đổi interface dùng chung phải có đánh giá ảnh hưởng, cập nhật contract và
  được developer còn lại review trước merge.

### IV. Logic bom và AI có mô hình kiểm chứng được

- Luật di chuyển, va chạm, fuse, blast propagation, vật cản và chain reaction phải
  được đặc tả nhất quán trước khi dùng để dự đoán nguy hiểm.
- Nếu dùng A* với danger penalty, tích lũy penalty trong chi phí đường đi g;
  heuristic phải phù hợp luật di chuyển. Đường tối ưu theo chi phí không chứng minh
  an toàn trước vụ nổ theo thời gian.
- Bot đặt bom cần chứng minh đường thoát hợp lệ theo mô hình chuyển động/thời gian,
  kể cả timestep, độ trễ, margin và chain reaction, hoặc từ chối đặt bom.

### V. Bằng chứng và tài nguyên trung thực

- Phân biệt đã xác minh, suy luận, giả định và chưa kiểm chứng. Chỉ ghi Pass khi
  đã thực thi test và có bằng chứng; test mới thiết kế là Not tested.
- Kiểm tra input ứng dụng không xác minh ghosting/rollover trên bàn phím vật lý.
- AST có nguồn, license, attribution và trạng thái; asset chưa kiểm tra ghi
  Proposed/Unverified. Không bịa nguồn học thuật, license hoặc số đo.

## Development Workflow and Quality Gates

- Từng feature đi theo specify → clarify khi cần → plan → tasks → analyze →
  implement → converge. Sửa lỗi nhỏ trong feature hiện tại không cần tạo cả bộ
  spec mới; cập nhật requirement/test liên quan khi hành vi thay đổi.
- Plan kiểm tra constitution trước nghiên cứu và sau thiết kế, kèm roadmap,
  owner/reviewer, person-hours, dependency và quỹ dự phòng.
- Mọi Must-have cần acceptance test phù hợp. Ưu tiên test logic rủi ro cao và test
  tích hợp; sửa tài liệu đơn giản chỉ cần kiểm tra tính nhất quán/liên kết.
- Hoàn thành nghĩa là thay đổi đúng spec, developer khác review, build/test liên
  quan đạt, tài liệu/contract cập nhật và lỗi còn lại được ghi nhận. Chưa có môi
  trường/test phải báo Blocked hoặc Not tested, chưa đủ điều kiện phát hành.
- Không tự gán vai Dev A/Dev B cho hai lần tự review của cùng một agent.

## Governance

Chỉ dẫn trực tiếp của người dùng và quyền thực thi của phiên làm việc được ưu tiên.
References là đầu vào yêu cầu; constitution này diễn giải chúng cho quy trình.
Khi có mâu thuẫn, ghi nguồn và ảnh hưởng; tiếp tục phần việc độc lập đã được
ủy quyền. Chỉ hỏi quyết định còn thiếu có ảnh hưởng thật đến bước tiếp theo.

Thay đổi Must-have hoặc baseline cần quyết định có người duyệt và lý do;
không lặng lẽ cắt tính năng để kịp lịch. Khi sửa nguyên tắc, tăng version phù hợp,
cập nhật ngày, ghi ảnh hưởng tới templates/specs/contracts/tests. Quy trình ở
docs/SPECKIT-WORKFLOW.md; hướng dẫn agent riêng sẽ ở AGENTS.md khi được tạo.
