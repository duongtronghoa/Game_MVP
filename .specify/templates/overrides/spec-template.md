# Feature Specification: [FEATURE NAME]

**Feature Directory**: `specs/[NNN-short-name]`
**Feature Branch**: [nhánh thật nếu có; độc lập với tên thư mục]
**Created**: [DATE] | **Status**: Draft
**Input**: User description: "$ARGUMENTS"
**Sources**: [nguồn, phần/mục và quyết định liên quan]

<!-- Viết bằng tiếng Việt, thay ô mẫu. Đọc constitution và docs/SPECKIT-WORKFLOW.md.
Scan ID toàn dự án. Không mặc định engine, MVP, phím hành động hay ngưỡng hiệu năng. -->

## Scope and MoSCoW

Mô tả kết quả chơi được của feature và quan hệ với core loop MVP.

| Capability | Must/Should/Could/Won't | Lý do | Effort đề xuất | Rủi ro | Điều kiện kích hoạt/dừng |
|------------|------------------------|-------|----------------|--------|--------------------------|

Ghi ngoài phạm vi, giả định, quyết định đã xác nhận và thông tin còn thiếu.
Nếu liên quan chọn người/bots, nêu đủ các cấu hình bắt buộc trong constitution.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - [Tên hành trình] (Priority: P1)

[Hành trình người chơi và giá trị quan sát được.]

**Why this priority**: [lý do]
**Independent Test**: [cách tái kiểm tra và TC liên quan]

**Acceptance Scenarios**:

1. **Given** [tiền điều kiện], **When** [hành động], **Then** [kết quả đo được].

Thêm story thực sự cần; không nhân bản story mẫu để đủ số lượng.

### Edge Cases

Liệt kê trường hợp biên phù hợp feature: input nhấn/giữ/nhả đồng thời, reset/pause,
vật cản, chain reaction, không có lối thoát. Không mặc định tất cả thuộc feature này.

## Requirements *(mandatory)*

### Functional Requirements

| ID | Mô tả | Nguồn | Tiền điều kiện | Kết quả màn hình | Thay đổi trạng thái | MoSCoW | Owner | Reviewer | Phụ thuộc | Acceptance criteria | TC |
|----|-------|-------|----------------|------------------|---------------------|--------|-------|----------|-----------|---------------------|----|

### Non-Functional Requirements

| NFR ID | Mục tiêu | Cách đo | Môi trường | Ngưỡng và trạng thái đề xuất/đã xác nhận | TC |
|--------|----------|---------|------------|----------------------------------------|----|

### Technical Constraints

Ghi TR khi có căn cứ, tách quyết định công nghệ khỏi nhu cầu người chơi.

### Key Entities

Mô tả thực thể/trạng thái; chưa viết class/API theo engine chưa được chọn.

## Keybinding Reference

Liên kết tới KB-01 trong References/Alche-Boom_GDD_v1.0.md §9.3 nếu liên quan input,
không tạo bảng phím thứ hai. WASD/Arrow Keys là ràng buộc master prompt; các phím
đặt bom/menu/pause/restart/thoát trong KB-01 là đề xuất cần đánh giá/xác nhận.
Không khẳng định layout phím bảo đảm không ghosting hoặc đã qua hardware test.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-[next ID]**: [kết quả quan sát được, cách đo, căn cứ/ngưỡng đề xuất].

## Acceptance Test Design

| TC ID | FR/NFR | Mục tiêu | Level | Tiền điều kiện | Dữ liệu | Bước chạy | Expected | Actual | Status | Evidence |
|-------|--------|----------|-------|----------------|---------|-----------|----------|--------|--------|----------|

Actual để chưa chạy, status Not tested khi chỉ thiết kế. Pass/Fail chỉ dành cho test
đã chạy; Blocked khi xác định được điều kiện cản trở thực thi.

## Assumptions and Open Decisions

Ghi giả định, tác động và người cần quyết định. Đưa câu hỏi quan trọng về scope/
trải nghiệm sang clarify; không tự coi đề xuất là phê duyệt. Cập nhật khi có trả lời.
