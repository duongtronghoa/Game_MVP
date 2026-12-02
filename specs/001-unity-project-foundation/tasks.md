# Tasks: Unity project foundation

**Input**: `specs/001-unity-project-foundation/` | Prerequisites: spec/plan.
Task code chỉ hoàn tất khi kiểm tra tương ứng chạy được; authoring chưa thay acceptance.

## Phase 1: Setup and Contracts

- [x] T001 Khóa stack/môi trường tại docs/technical-baseline.md.
- [x] T002 Ánh xạ port và ownership tại specs/001-unity-project-foundation/contracts/CR-API-01.md.
- [ ] T003 Tạo Unity/AlcheBoom/Packages, ProjectSettings, .editorconfig, .gitignore, .gitattributes và meta ban đầu.

## Phase 2: Foundational Dependencies

- [ ] T004 Viết Contracts/FoundationContracts.cs và Simulation/FoundationSimulation.cs cùng asmdef tại Unity/AlcheBoom/Assets/_Project/Scripts/.

## Phase 3: User Story 1 - Mở cùng nền tảng (P1)

Goal: project đúng patch, test/build tái lập. Independent test TC-29/30/34/36.

- [ ] T008 [US1] Tạo tools/unity.ps1 và Scripts/Editor/FoundationBuild.cs, kiểm lỗi sớm và log/exit.
- [ ] T010 [US1] Chạy static/core/EditMode/PlayMode qua tools/verify-foundation.ps1 và tools/unity.ps1; ghi specs/001-unity-project-foundation/verification.md.
- [ ] T011 [US1] Build/khởi động Windows x64 qua tools/unity.ps1; ghi log và manual visible/offline tại specs/001-unity-project-foundation/verification.md.

## Phase 4: User Story 2 - Input diagnostic (P1)

Goal: hai slot một Keyboard và clear-held. Independent test TC-31/32; hardware TC-17.

- [ ] T005 [US2] Sinh Data/FoundationInput.json từ KB-01 bằng tools/sync-kb01.ps1 và viết Controllers/Input/SharedKeyboardInput.cs dưới Unity/AlcheBoom/Assets/_Project/.
- [ ] T012 [US2] Nhấn thật và focus/context theo KB-01/TC-17, ghi model và evidence tại specs/001-unity-project-foundation/verification.md.

## Phase 5: User Story 3 - Boot/lifecycle (P1)

Goal: một session, scene trực tiếp hoạt động. Independent test TC-33/35.

- [ ] T006 [US3] Tạo Scripts/Bootstrap/{BootstrapLoader,FoundationSession}.cs và Scenes/{Bootstrap,FoundationSandbox}.unity dưới Unity/AlcheBoom/Assets/_Project/.
- [ ] T007 [US3] Tạo Scripts/Presentation/FoundationDiagnostics.cs dưới Unity/AlcheBoom/Assets/_Project/.
- [x] T009 [US3] Viết Tests/EditMode và Tests/PlayMode dưới Unity/AlcheBoom/Assets/_Project/ cho input/lifecycle/config.

## Phase Final: Integration, Regression and Handover

- [ ] T013 Cập nhật README.md, AGENTS.md, docs/unity-setup.md; converge tại specs/001-unity-project-foundation/convergence.md và review chéo Dev A/B.

## Task Metadata

Các đường dẫn rút gọn ở bảng này tham chiếu đường dẫn đầy đủ trong checklist trên.

| Task | US | FR/NFR/TC | Owner | Reviewer | Block | Effort h | Dependencies | Input | Output | Acceptance/evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| T001 | - | FR-17; TC-29 | A | B | M1 | 1 | - | Inventory/docs | baseline | Release/installed tách rõ |
| T002 | - | FR-20; TC-29 | A | B | M1 | 1 | T001 | GDD | CR-API-01 | API/data ownership rõ |
| T003 | - | FR-17; TC-29/30 | A | B | M1 | 2 | T001 | Baseline | Project/Git | Static + compile |
| T004 | - | FR-20; TC-30 | A | B | M1 | 2 | T002/003 | Contract | Core | Core check + Editor |
| T005 | US2 | FR-18; TC-31/32 | B | A | M1 | 4 | T004 | KB-01 | Input | Synthetic tests |
| T006 | US3 | FR-19; TC-33/35 | A | B | M1 | 4 | T004/005 | Ports | Scenes/boot | PlayMode |
| T007 | US3 | FR-19; TC-33 | B | A | M1 | 2 | T004 | Snapshot | View | PlayMode/visible |
| T008 | US1 | FR-17; TC-34/36 | A | B | M1 | 2 | T003/006 | CLI/API | Tooling | Negative + build |
| T009 | US3 | FR-18/19/20; TC-30–35 | B | A | M1 | 4 | T004/005/006/007 | Code | Tests | Authoring; execution T010 |
| T010 | US1 | FR-17–20; TC-29–33/35/36 | A+B | Chéo | M1 reserve | 3 | T008/009 | Test suite | Evidence | Test thực |
| T011 | US1 | FR-17/19; TC-34 | A+B | Chéo | M1 reserve | 2 | T010 | Compiled project | Build/log | Windows boot |
| T012 | US2 | FR-18; TC-17/32 | B | A | M1 | 2 | T005/006 | Keyboard | Manual record | Người nhấn thật |
| T013 | - | FR-17–20; NFR-05 | A+B | Chéo | M1 reserve | 3 | T010/011/012 | Evidence | Docs/review | Review Pending nếu chưa có |

Feature authoring 24h (A12/B12); verification/review 8h reserve, không tính trùng.

## Weekly Capacity and Reserve

| Week | A total | B total | Foundation feature | Reserve toàn tuần | % | Blocks |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 20h | 20h | 24h | 10h (8h foundation) | 25% | Compile/input/build/review |
| 2 | 20h | 20h | 0h đã cấp | 10h | 25% | Feature sau |
| 3 | 20h | 20h | 0h đã cấp | 10h | 25% | Integration/regression |
| 4 | 20h | 20h | 0h đã cấp | 10h | 25% | Freeze/build/handover |

Giả định 5 ngày/tuần, 4h/ngày; chưa biết ngày bắt đầu/giờ thật. Không kéo dài lịch.

## Dependency Order and Review

Thứ tự thực thi T001→002→003→004→005→006/007→008/009→010→011/012→013.
T007 có thể làm song song với T005 sau T004 bởi hai dev; không tạo agents.
US1 infrastructure trước, US2 input trước US3 boot. Ưu tiên source tối thiểu rồi
tests/acceptance; thiếu Editor chỉ chặn phần phụ thuộc. Scene owner A, view/input B;
không cùng sửa scene/prefab. Dev A/B review chéo Pending, không agent tự ký.

## Test Execution Record

Thiết kế ban đầu TC-29–36 đều **Not tested**, actual chưa có. Kết quả sau thực thi,
command/env/expected/actual/evidence tại [verification.md](verification.md).

T001/T002 là authoring tài liệu đã kiểm nội dung; T009 là authoring 11 test methods,
không là test execution. T003–008 đã có source nhưng acceptance engine chưa chạy;
giữ mở. T010/011 Blocked, T012 Not tested, T013 docs đã có nhưng review còn Pending.
Mọi review chéo con người vẫn Pending kể cả task authoring được tick.

## Phase 6: Convergence

- [ ] T014 [US1] Import bằng Editor 6000.3.27f1, review canonicalized Unity/AlcheBoom/ProjectSettings và Packages/packages-lock.json, chạy EditMode/PlayMode/BuildWindows/SmokeWindows rồi ghi evidence vào specs/001-unity-project-foundation/verification.md per FR-17–20, SC-01/02/03, F1 (partial).
- [ ] T015 [US2] Chạy manual visible/offline/focus và nhấn thật KB-01/TC-17, ghi model/layout/kết nối, actual và log/hash trong specs/001-unity-project-foundation/verification.md per FR-18, NFR-04, US2/AC3, F2 (partial).
- [ ] T016 Dev A/B review CR-API-01, source/scenes/meta, baseline resolved và onboarding theo docs/unity-setup.md; ghi reviewer/ngày/kết quả tại specs/001-unity-project-foundation/verification.md per NFR-05, Constitution III, T013, F3 (partial).

| Task | Owner | Reviewer | Dependency/status | Effort | Acceptance |
| --- | --- | --- | --- | --- | --- |
| T014 | Dev A+B | Chéo | Editor/license/Windows support; Blocked | Tiếp nối T003–011, không cộng lại estimate | UPM/compile, 11 tests, 20 reset, build/player evidence; sửa lỗi nếu có |
| T015 | Dev B | Dev A | T014 + keyboard/người nhấn; Not tested | Tiếp nối T012/T011 manual, không cộng lại | Focus/context đúng; TC-17 record; không suy mọi bàn phím đạt |
| T016 | Dev A+B | Người còn lại | T014/015; Pending | Quỹ review T013, không cộng lại | Reviewer khác tác giả và cùng mở project, không agent tự ký |
