# Foundation verification — 2026-10-28

Source authored, **chưa nghiệm thu foundation/M1**. Không có Unity Editor đúng patch;
không mở project bằng 2022. Không build hoặc Unity test nào được ghi Pass.
Đây không là báo cáo kiểm thử gameplay.

## Tái kiểm khi tách commit ngày 2026-11-07

Branch bàn giao: `001-unity-project-foundation`, dựa trên `origin/main` tại
`b61b9a0`. Chỉ đóng gói source foundation đã có và hiệu chỉnh metadata/onboarding;
không thay project `src/` hoặc triển khai feature 002.

Đã chạy `powershell -NoProfile -ExecutionPolicy Bypass -File
tools/verify-foundation.ps1 -Core`, exit 0: KB-01 khớp hash ở dưới, 46 GUID,
8 assemblies, 0 static failures và 7 core assertions đạt. Kết quả này chỉ là
static/core check bằng C# 9, không phải Unity compile, Input System runtime,
PlayMode, build, hardware hoặc review chéo. Log mới nhất do tooling sinh tại
`artifacts/foundation/static/verification.log` và `core.log`, không commit artifacts.

Các bản ghi ngày 2026-10-28 bên dưới được giữ làm lịch sử thực thi. Chưa có kết quả
Unity/hardware/review mới để đóng T014–016 hoặc nghiệm thu foundation.

## Môi trường và dữ liệu

Windows x64; Git ban đầu sạch, branch main; working tree chưa commit, không có
build hash vì chưa tạo binary. Base HEAD `ac6b118b55ba5e6a9acef3a607f3d31c341a2d9a`,
foundation còn trong working tree chưa commit. Editor ghim 6000.3.27f1/revision 672d562a42a7, installed
Editor 2022.3.13f1. Hub Appx 3.22.5.65535, VS 2022 17.14.16, SDK 9.0.305/10.0.101.
Core check dùng SDK 10.0.101/C#9; Unity compiler/runtime chưa chạy. Chi tiết
`docs/technical-baseline.md`, `artifacts/foundation/environment/inventory.txt`.

Fixture: JSON sinh từ KB-01 table SHA-256
`40cf0d2e4ea0b1615fedfceab0cd07e88e16159d7c411c1d3902d9dd6465a58a`.
Không CFG-01 gameplay fixture. Assets/scripts/meta được tạo mới lần đầu, không
thay GUID có sẵn. Package lock là baseline soạn trước resolve.

## Test record

| TC / requirement | Procedure và expected | Actual | Status | Evidence |
| --- | --- | --- | --- | --- |
| TC-29; FR-17/20; NFR-05 | `tools/verify-foundation.ps1 -Core`: valid JSON, meta/GUID, scene refs, assembly boundaries, KB drift, settings/control names | 46 GUID assets/folders (gồm root), 8 asmdef; 0 static failure; core 7 assertions đạt. Không Unity compile | **Pass — static/core scope** | `artifacts/foundation/static/verification.log`, `static/core.log` |
| TC-30; FR-17/20 | `tools/unity.ps1 -Action EditMode`: resolve/compile + tests XML | Prerequisite guard báo thiếu Editor; exit 2, không XML | **Blocked** | `artifacts/foundation/20261028T154347786Z-EditMode/tool.log`, `summary.json` |
| TC-31; FR-18; NFR-04 | SharedKeyboardInputTests synthetic routing/press/hold/release/short tap/context | Test source đã có; EditMode runner chưa chạy | **Blocked** | Cùng Editor prerequisite; chưa runtime evidence |
| TC-32; FR-18; NFR-04 | Synthetic suspend/device + PlayMode focus + manual Alt-Tab | PlayMode guard thiếu Editor, exit 2; manual chưa chạy | **Blocked** (automated); **Not tested** (manual) | `artifacts/foundation/20261028T154348151Z-PlayMode/tool.log`, `summary.json` |
| TC-33; FR-19/20; NFR-02 | PlayMode Bootstrap/direct sandbox, 20 resets, một session | Chưa chạy do thiếu Editor | **Blocked** | Cùng PlayMode prerequisite log |
| TC-34; FR-17/19; NFR-04 | BuildWindows, rồi SmokeWindows; tiếp manual visible/offline | Build guard thiếu Editor exit 2; player guard không có executable exit 2; chưa tạo player | **Blocked** | `artifacts/foundation/20261028T154348470Z-BuildWindows/`; `20261028T154254357Z-SmokeWindows/` |
| TC-35; FR-19 | Missing map/fixture → lỗi rõ, session không khởi tạo dở | Test source đã có; chưa chạy Editor | **Blocked** | EditMode/PlayMode prerequisites ở trên |
| TC-36; FR-17; NFR-05 | Không Editor/sai patch phải exit 2 trước khi mở project | Ba action thiếu Editor exit 2; Editor 2022 bị từ chối với version thực `2022.3.13f1_5f90a5ebde0f`, exit 2 | **Pass — guard scope** | `artifacts/foundation/20261028T154253986Z-EditMode/tool.log` và ba log thiếu Editor |
| TC-17 gốc; FR-02/NFR-04 | Người nhấn thật theo KB-01, ghi model/layout/kết nối/build | Chưa có phiên hardware test; chưa có model tham chiếu | **Not tested** | Chưa có |
| NFR-05 cross-review | Dev A/B khác tác giả review contracts/scene/build | Chưa có reviewer con người | **Not tested / Pending** | Chưa có |

Core assertions kiểm snapshot cũ không đổi sau Commit, slot value không alias,
revision, sample index, session mới reset, từ chối sample âm và context lạ. Đây là
implementation core hiện tại, không mô hình toán GDD và không chứng minh InputSystem.

Lần gọi ban đầu truyền `-EditorPath ''` qua native PowerShell bị CLI bỏ chuỗi rỗng
(parameter binding exit 1); đã chạy lại đúng cách bằng bỏ tham số/unset biến môi
trường, có log exit 2 ở bảng. Không coi lỗi invocation đó là Unity test failure.
Lần core đầu cảnh báo MSB3539 về output path; đã chuyển property sang
Directory.Build.props, chạy lại không cảnh báo. Không xóa lịch sử lỗi để giả clean run.
Review source package phát hiện nhãn Arrow trong KB-01 cần dịch thành control names
`upArrow/leftArrow/downArrow/rightArrow`; generator đã sửa và chạy lại, KB table hash
không đổi. Runtime validator/test source bổ sung cho control không tồn tại; test
Unity tương ứng vẫn chưa chạy. Static catalog kiểm các tên baseline hợp lệ.

Spec Kit `tools/speckit.ps1 check` và `workflow info alche-boom` đã chạy exit 0,
logs tại `artifacts/foundation/static/speckit-check.log`, `speckit-workflow.log`.
Prerequisite resolver tìm đúng feature; `git diff --check` không báo lỗi. Ignore
probes xác nhận caches/artifacts bị ignore và Assets/meta/Packages/ProjectSettings
không bị ignore. Các check này không chứng minh runtime.

Source stage: T001/T002/T009 authoring hoàn tất, T003–008 đã tạo nhưng chưa đóng
acceptance engine; T010/011 Blocked, T012 Not tested, T013 review Pending.
Converge append T014–016, không có task giả Pass để đóng feature.

## Workflow và thay đổi

Specify: feature mới, FR-17–20/TC-29–36 cấp sau scan GDD/repo; spec checklist đạt
10 tiêu chí nội dung, clarify không cần vì user đã chốt scope/stack. Plan/tasks dùng
template overrides và scripts setup của repo. Analyze trước implementation:
4 FR/13 tasks, 4/4 FR có task/test, 0 Critical/High mâu thuẫn trong source design;
blocker môi trường/review giữ rõ, không ký gate nghiệm thu. Không extensions hooks.
Implement làm source độc lập và kiểm tra khả dụng. Converge xem
[convergence.md](convergence.md); không tuyên bố hội tụ hoàn toàn khi acceptance còn thiếu.

Nhóm file bàn giao: Unity Assets/meta/Packages/ProjectSettings; `tools/unity.ps1`,
`sync-kb01.ps1`, `verify-foundation.ps1`, optional core helper; spec/plan/contracts/
tasks/evidence summary; README, AGENTS, setup/baseline, Git/format config. Constitution,
GDD và skill upstream không đổi. Không commit/push/publish/subagents.

| Nhóm file tạo/sửa | Mục đích |
| --- | --- |
| `Unity/AlcheBoom/Assets/_Project/Scripts/Contracts/FoundationContracts.cs`, `Simulation/FoundationSimulation.cs` | Port/value snapshot, state diagnostic độc lập engine |
| `Scripts/Controllers/Input/SharedKeyboardInput.cs`, `Presentation/FoundationDiagnostics.cs` dưới `_Project` | Shared keyboard và view đọc snapshot |
| `Scripts/Bootstrap/{BootstrapLoader,FoundationSession}.cs`, `Scripts/Editor/FoundationBuild.cs` dưới `_Project` | Scene lifecycle/composition và Windows build |
| `Tests/EditMode/{FoundationCoreTests,SharedKeyboardInputTests}.cs`, `Tests/PlayMode/FoundationLifecycleTests.cs` dưới `_Project` | 11 test methods thiết kế, chưa Unity chạy |
| 8 `.asmdef`, 2 scene `.unity`, 2 JSON Data, 5 README thư mục, 46 `.meta` | Module boundaries, fixture và cấu trúc/content GUID ban đầu |
| `Unity/AlcheBoom/Packages/{manifest,packages-lock}.json`, 6 file ProjectSettings | Pin stack, render/input/serialization/build scenes |
| `tools/{unity,sync-kb01,verify-foundation}.ps1`, `tools/Foundation.CoreChecks/` | Test/build/guard/generator/static và core check thật |
| `specs/001-unity-project-foundation/` | Spec, design, CR-API-01, tasks, trace/evidence/converge |
| `docs/{technical-baseline,unity-setup}.md`, README, AGENTS, workflow status | Onboarding, môi trường, handover |
| `.editorconfig`, `.gitignore`, `.gitattributes` | Format, loại caches/output, giữ line-ending rule Spec Kit hiện có |

## Việc thủ công còn thiếu

Cài đúng Editor song song, license/Windows support; import và review canonicalized
settings/lock; chạy EditMode/PlayMode/build/player visible offline; hardware TC-17
và review chéo. Quy trình tại `docs/unity-setup.md`. Gameplay TC cũ, performance,
AI/combat/map/menu chưa nằm trong kết quả này. Feature tiếp theo phù hợp sau khi
đóng acceptance foundation: grid/round lifecycle với core loop/CFG-01 được chốt riêng.
