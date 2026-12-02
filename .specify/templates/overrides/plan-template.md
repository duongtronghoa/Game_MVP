# Implementation Plan: [FEATURE]

**Branch**: [nhánh thật nếu có] | **Date**: [DATE] | **Spec**: [link]
**Input**: `specs/[NNN-short-name]/spec.md`

## Summary

[Kết quả cần đạt, FR/NFR liên quan, phạm vi MVP và phương án kỹ thuật.]

## Technical Context

| Quyết định | Giá trị/phiên bản | Nguồn xác minh hoặc trạng thái cần quyết định |
|------------|------------------|------------------------------------------------|
| Engine / runtime | Chưa xác định từ repository hiện tại | Cần quyết định trước implementation phụ thuộc engine |
| Language / dependencies | Chưa xác định | Theo engine được chọn |
| Target platform | PC offline, một máy, bàn phím | Constitution |
| Build / test tools | Chưa xác định | Kiểm tra stack thực tế |
| Performance / reference hardware | Chưa có ngưỡng được xác nhận | Ngưỡng mới phải ghi là đề xuất |

Thay nội dung mẫu trên bằng thông tin đã xác minh ở thời điểm lập plan.

## Constitution Check

Kiểm tra trước nghiên cứu và sau thiết kế. Mỗi mục có Pass/Fail/Not verified và căn cứ:
phạm vi người/bots; một core loop; input chuẩn; stack có căn cứ; owner/reviewer;
FR/NFR→TC; reserve 20–25%/tuần; asset/license; mô hình AI nếu liên quan.
Phần chưa rõ chỉ chặn công việc phụ thuộc; không ngăn nghiên cứu độc lập.

## Project Structure

### Documentation (this feature)

```text
specs/[NNN-short-name]/
  spec.md
  plan.md
  research.md
  data-model.md
  contracts/
  quickstart.md
  tasks.md
```

Chỉ tạo artifact có mục đích thật. `tasks.md` do bước tasks tạo.

### Source Code (repository root)

[Cây thư mục theo engine/repo đã xác minh; không áp đặt Unity hoặc web skeleton.]

## Architecture and Technical Contract

Ghi module/file ownership, chiều phụ thuộc, vòng đời trận, input/grid/entity/bomb/
explosion/bot/UI trong phạm vi; tọa độ, đơn vị thời gian, timestep và data ownership.
API cụ thể, side effects, lỗi và ví dụ gọi chỉ viết sau khi có căn cứ stack.

| Pattern | Selected/Rejected/Deferred | Vấn đề | Vì sao cách đơn giản hơn chưa đủ | Chi phí/rủi ro | TC |
|---------|----------------------------|--------|---------------------------------|----------------|----|

## Dependencies and Integration

| Deliverable/API đầu vào | Task phụ thuộc | Blocking/Non-blocking/External | Owner | Deadline nội bộ | Stub/fallback |
|------------------------|----------------|-------------------------------|-------|-----------------|---------------|

## Four-Week Delivery Plan

Lập phần lịch liên quan feature trong tổng bốn tuần; không cộng thêm bốn tuần cho
mỗi feature. Ghi ngày làm việc, giờ khả dụng/người và deadline khi đã biết.

| Milestone/block | Dev A output | Dev B output | FR/NFR/AST/TC | Input/dependency | Person-hours mỗi người | Reviewer | Acceptance | Review/fix/regression reserve |
|-----------------|--------------|--------------|--------------|------------------|------------------------|----------|------------|-------------------------------|

M1 baseline/contracts/spikes/assets; M2 playable core; M3 tích hợp/Alpha; M4 freeze,
regression/build/handover, điều chỉnh theo scope thực tế. Reserve 20–25% tổng
năng lực tuần, thể hiện bằng giờ và không tính trùng với effort tính năng.

## Validation and Traceability

| FR/NFR | Module/decision | Task khi đã sinh | TC | Lệnh/manual procedure | Evidence dự kiến | Report section |
|--------|-----------------|-----------------|----|-----------------------|------------------|----------------|

Kiểm thử tự động cho logic phù hợp, integration cho tương tác rủi ro, manual cho
hardware/input/visual cần thiết. Có thời điểm thực hiện từng TC và clean build.

## Assets and Risks

Liên kết AST/license và RISK có owner, trigger, mitigation, fallback, ảnh hưởng
Must-have. Nêu điều kiện cắt Could/Should, giữ các test bắt buộc.

## Complexity Tracking

Chỉ ghi ngoại lệ thật, lý do, lựa chọn đơn giản đã cân nhắc và quyết định liên quan.
