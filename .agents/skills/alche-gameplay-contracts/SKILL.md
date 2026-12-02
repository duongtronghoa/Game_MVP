---
name: alche-gameplay-contracts
description: "Thiết kế hoặc rà soát luật gameplay, input, GameState và hợp đồng module/API của Alche-Boom. Dùng khi thay đổi grid, entity, bom, nổ, lifecycle hoặc interface chung; phần chứng minh an toàn bot thuộc alche-bot-safety."
---

# Luật gameplay và hợp đồng module

Đường dẫn mô tả tính từ root repo. Đọc [constitution](../../../.specify/memory/constitution.md),
[GDD](../../../References/Alche-Boom_GDD_v1.0.md) §3–4, §9.3, §12.7, §17.6, §17.9,
spec/contracts và code liên quan nếu có. GDD hiện là đề xuất; type/operation logic
không phải API engine đã tồn tại.

## Thiết kế từ luật quan sát được

- Xác định input, tiền điều kiện, thay đổi state, feedback, từ chối và phục hồi cho
  mỗi FR/MEC bị ảnh hưởng. Tham chiếu CFG-01 cho tham số; không rải giá trị riêng
  trong contract/test. Ghi rõ bản cấu hình và trạng thái đã duyệt hay đề xuất.
- Input chỉ có một nguồn KB-01 tại GDD §9.3, gồm ngữ cảnh menu/Running/Results.
  Tham chiếu hoặc sinh mapping từ nguồn chuẩn, không chép thành bảng thứ hai.
  Phân biệt cạnh nhấn/nhả và giữ; kiểm tra hai slot, phím đối nhau, mất focus,
  clear-held và pause. Bốn hướng di chuyển khác với khả năng giữ nhiều phím.
- Đối chiếu thứ tự tick của §17.6: lệnh đặt, chuyển động, batch fuse/chain,
  phá vật cản, swept damage, timer, kết quả và commit events/snapshot. Quy định
  đồng thời, biên khoảng thời gian, quota, quyền rời bom và reset theo luật đã chọn.
  Sửa thứ tự phải chỉ rõ test và forecast bị ảnh hưởng, không tự coi thứ tự đề xuất
  là implementation. Người và bot đi qua cùng cổng lệnh/validation.
- Lập transition hợp lệ của GameState và ActorLife, điều kiện pause/resume,
  roundId, replay, hủy listener và event một lần. Kiểm tra kết quả sau toàn bộ
  damage cùng tick để tránh ưu tiên theo thứ tự danh sách.

## Ranh giới kỹ thuật

Xác minh engine/ngôn ngữ/phiên bản/build từ repo hoặc quyết định trước khi viết
chữ ký API hay cây thư mục cụ thể. Chưa có stack thì ghi thao tác và dữ liệu ngôn
ngữ trung lập; không dựng project hoặc chọn engine chỉ để hoàn thành contract.

Đề xuất GDD tách Contracts, Simulation, Controllers, Presentation và Bootstrap.
Ghi chiều import một hướng và tách nó khỏi vòng dữ liệu runtime. Simulation sở hữu
WorldState; controller/UI đọc snapshot và gửi ý định, không sửa world trực tiếp.
Chốt snapshot copy/view, thời hạn sử dụng, nullability, ownership, đơn vị tile/
world/seconds/ticks, clock và phép đổi tọa độ sau khi xác minh stack.

Mỗi port/API cốt lõi có owner/file, caller, visibility, tham số, kiểu trả về,
pre/postcondition, side effects, lỗi và ví dụ gọi. Chọn cách đơn giản đủ nhu cầu;
Pattern Matrix ghi Selected/Rejected/Deferred và trạng thái thiết kế riêng với
triển khai. Không ép State class cho từng ô, Decorator cho một chỉ số hoặc Pool
khi chưa có profiling. Event sau commit cần thứ tự và tháo đăng ký rõ.

## Bàn giao và thay đổi

Cập nhật contract/data model/dependency map đúng feature trong [workflow](../../../docs/SPECKIT-WORKFLOW.md),
kèm FR/TC và ví dụ tích hợp cho hai dev. Khi đổi interface chung/KB-01/CFG-01,
ghi before/after, module bị ảnh hưởng, migration, effort và regression; developer
còn lại review trước merge. Phát hiện import cycle, quyền sửa state trái phép,
khác đơn vị hoặc reset thiếu dữ liệu trước khi kết luận đủ điều kiện tích hợp.
Không mô tả contract logic như code đã biên dịch/chạy.
