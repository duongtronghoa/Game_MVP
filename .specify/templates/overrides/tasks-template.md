---
description: "Alche-Boom tasks with two-developer ownership, dependencies and test evidence"
---

# Tasks: [FEATURE NAME]

**Input**: `specs/[NNN-short-name]/` | **Prerequisites**: spec.md, plan.md

## Format and Completion Rules

Giữ checklist Spec Kit: `- [ ] T001 [P] [US1] Mô tả có đường dẫn file chính xác`.
`[P]` chỉ dùng khi file tách biệt và không có blocking dependency. Nó thể hiện
khả năng làm song song của nhóm, không tự cấp quyền khởi tạo subagents.
`Txxx` duy nhất trong feature; tham chiếu toàn dự án dùng đường dẫn feature + ID.
FR/NFR/TC/AST/RISK dùng ID nhất quán toàn dự án.

Mọi Must-have có task kiểm chứng tương ứng; không coi kiểm thử bắt buộc là optional.
Chọn test theo rủi ro; sửa tài liệu nhỏ không đòi unit test mô phỏng nội dung.
Chỉ tick hoàn tất khi output và kiểm tra cần thiết đã có; ghi rõ review còn chờ.

## Phase 1: Setup and Contracts

[Checklist thật: quyết định stack, build/run tối thiểu, interface/ownership nếu cần.
Không giữ ví dụ database/auth/web API không liên quan game.]

## Phase 2: Foundational Dependencies

[Checklist cho các đầu vào thật sự chặn story, contract/spike và integration.]

## Phase 3: User Story 1 - [Title] (Priority: P1)

**Goal**: [đầu ra quan sát được]
**Independent Test**: [TC và cách chạy]

### Verification Tasks

[Checklist test phù hợp FR/NFR của story; thời điểm chạy và expected rõ.]

### Implementation Tasks

[Checklist implementation theo module và đường dẫn của engine đã chọn.]

Thêm phase cho story thật sự có trong spec, giữ traceability US/FR/TC.

## Phase Final: Integration, Regression and Handover

[Checklist clean build, reset state, tích hợp input/bomb/bots/UI phù hợp feature,
asset/license, evidence, cập nhật contract/report và cross-review.]

## Task Metadata

Mỗi checklist task có một dòng metadata, không chỉ gán owner cho cả phase.

| Task | US | FR/NFR/AST/TC | Owner | Reviewer | Milestone/block | Effort person-hours | Dependencies | Input | Output/file | Acceptance/evidence |
|------|----|---------------|-------|----------|-----------------|---------------------|--------------|-------|-------------|---------------------|

## Weekly Capacity and Reserve

| Week | Dev A total hours | Dev B total hours | Feature effort | Reserve hours | Reserve % | Integration/review/regression blocks |
|------|-------------------|-------------------|----------------|---------------|-----------|-------------------------------------|

20–25% tổng năng lực mỗi tuần dành cho reserve; không tính trùng công việc hoặc
giả định 28 ngày lịch đều là ngày làm việc. Giải thích lệch effort, không ép 50/50.

## Dependency Order and Review

Ghi critical path, deadline bàn giao, mocks/stubs, xung đột file và owner giải quyết.
Dev A review output Dev B và ngược lại; chưa có người review thì ghi Pending.

## Test Execution Record

| TC | Task | FR/NFR | Environment | Procedure/command | Expected | Actual | Status | Evidence |
|----|------|--------|-------------|-------------------|----------|--------|--------|----------|

Status: Not tested, Blocked, Pass, Fail. Không ghi Pass cho test mới được sinh.
