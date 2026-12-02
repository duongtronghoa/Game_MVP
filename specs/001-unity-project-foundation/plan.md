# Implementation Plan: Unity project foundation

**Branch**: `001-unity-project-foundation` | **Date**: 2026-10-28 | **Spec**: [spec.md](spec.md)

## Summary

FR-17–20: source Unity 2D Built-In tại `Unity/AlcheBoom`, input hai slot,
Bootstrap/sandbox, contract nhỏ, tests và PowerShell. Chưa có vòng chơi.

## Technical Context

| Quyết định | Giá trị/phiên bản | Căn cứ/trạng thái |
| --- | --- | --- |
| Editor | Unity 6.3 LTS 6000.3.27f1, revision 672d562a42a7 | Release chính thức + Unity CLI; chưa cài |
| Compiler/API/backend | Roslyn C# 9; .NET Standard 2.1; Mono Windows | Manual 6000.3; tránh init/record |
| Template/render | Tương đương 2D Built-In tối thiểu, không URP | Scaffold source; chưa chạy Hub wizard |
| Input/tests/IDE integration | Input 1.20.1; UTF core 1.6.0; VS 2.0.23 | Manual 6000.3 + registry |
| IDE | Visual Studio 2022 17.14.16 | vswhere; Unity workload chưa thấy |
| Target/tooling | Windows x64, PowerShell 5.1+ | User; SDK máy chỉ kiểm core độc lập |
| Performance/hardware | Chưa baseline | Không cấp ngưỡng mới |

Nguồn và môi trường thật: [technical-baseline](../../docs/technical-baseline.md).

## Constitution Check

Trước research và sau thiết kế: scope/offline/keyboard, KB duy nhất, stack được
user chọn, owner/reviewer/trace, reserve 25%: đạt ở mức thiết kế. Không đổi MVP,
cấu hình người/bot, constitution draft 0.1.0. Không thêm asset bên ngoài. Bot safety
không áp dụng. Editor smoke/hardware/review chéo **Not verified**, chặn acceptance
tương ứng. Không extension hooks. Chỉ dẫn không subagents của user ưu tiên skill.

## Project Structure

Feature gồm spec/plan/research/data-model/contracts/quickstart/tasks.
`Unity/AlcheBoom/Assets/_Project/` gồm Scenes, Scripts/{Contracts,Simulation,
Controllers/Input,Controllers/AI,Presentation,Bootstrap,Editor}, Data, Prefabs, Art,
Audio, UI, Tests/{EditMode,PlayMode}. Thư mục chưa dùng có README mục đích;
không class/assembly AI rỗng.

## Architecture and Technical Contract

Contracts không UnityEngine; Simulation chỉ Contracts, giữ diagnostic state private.
Controllers chỉ Contracts + InputSystem/engine; Presentation chỉ Contracts + engine.
Bootstrap compose trực tiếp; Editor/tests assemblies riêng. Không service locator,
singleton mutable/DontDestroyOnLoad. Bootstrap chuyển sandbox; sandbox sở hữu
session OnEnable/OnDisable. Snapshot value giữ được sau sample/reset.
Tick diagnostic là số lần sample, không tick CFG-01; không sao chép CFG-01 vào code.

Input maps sinh từ KB-01, có source hash và check drift. Cùng một Keyboard inject
cho hai slot; cloned asset giới hạn devices đúng Keyboard đó, không PlayerInput.
Callbacks gom press/release kể cả short tap. Context/focus clear và suppress phím
đang giữ đến khi nhả. Device loss suspend. Không auto resume khi focus về.

[CR-API-01](contracts/CR-API-01.md) ghi API, owner/caller và các operation deferred.

| Pattern | Trạng thái | Bài toán/cách chọn | Chi phí/rủi ro | TC |
| --- | --- | --- | --- | --- |
| Command value | Selected | InputFrame tách controller/state | Schema review | TC-31 |
| Explicit snapshot call | Selected | Bootstrap gọi Present sau Commit | Không event bus | TC-33 |
| Observer game events | Deferred | Chưa có game event; input callback dispose thật | Listener lifecycle | TC-33 |
| DI/ECS/pool/State hierarchy | Rejected cho foundation | Constructor + enum đủ | Tránh framework | TC-29 |

## Dependencies and Integration

| Đầu vào | Phụ thuộc | Loại/owner | Hạn | Fallback |
| --- | --- | --- | --- | --- |
| Editor/license/Windows support | Resolve/test/build | External/Dev A | Trước M1 acceptance | Source/static/core check; không dùng 2022 |
| KB-01/Contracts | Input/UI | Blocking/Dev A+B | Trước integration | Fixture có nguồn đề xuất |
| Keyboard model/người nhấn | TC-17 | External/Dev B | Trước release | Not tested |

## Four-Week Delivery Plan

Phần B01/M1 trong lịch GDD, không thêm bốn tuần. Giả định chưa xác nhận: 5 ngày
×4h/người/ngày =20h/người/tuần; ngày bắt đầu/giờ thật chờ nhóm.

| Block | Dev A | Dev B | FR/TC | Effort/người | Reviewer | Acceptance | Reserve |
| --- | --- | --- | --- | --- | --- | --- | --- |
| M1/B01 | Project/core/build/docs | KB/input/view/tests | FR-17–20; TC-29–36 | 12h A; 12h B | Người còn lại | Smoke evidence | 4h A+4h B trong quỹ tuần |
| M2 | Feature core riêng | Feature UI riêng | Spec sau | Chưa cấp | Chéo | Theo spec | 5h/người |
| M3 | Tích hợp riêng | AI/view riêng | Spec sau | Chưa cấp | Chéo | Theo spec | 5h/người |
| M4 | Freeze/build | QA/handover | Spec sau | Chưa cấp | Chéo | Theo spec | 5h/người |

Mỗi tuần 40h tổng, 10h reserve (25%). Tuần 1 foundation 24h feature +8h reserve;
còn 6h feature khác +2h reserve. Không coi agent là Dev A/B.
Estimate foundation này lớn hơn riêng B01 trong GDD; bao gồm phần contract/input
ở B02/B03. Chưa có căn cứ rằng 6h còn lại đủ các spike/asset deliverable M1 khác.
Nhóm cần ước lượng lại phân bổ trong bốn tuần từ giờ khả dụng thật, giữ Must và
reserve; không suy rằng toàn bộ lịch GDD vẫn vừa hoặc M1 đã đạt.

## Validation and Traceability

| FR/NFR | Module | Task | TC | Kiểm tra | Evidence/report |
| --- | --- | --- | --- | --- | --- |
| FR-17; NFR-05 | Project/tooling | T001/003/008/010/011 | TC-29/30/34/36 | Static; unity.ps1 | artifacts/foundation; verification.md |
| FR-18; NFR-04 | Controllers/Data | T004/005/009/010/012 | TC-31/32; TC-17 | Synthetic + manual | XML/log; verification.md |
| FR-19; NFR-02 | Bootstrap/View | T006/007/009/010/011 | TC-33/34/35 | PlayMode/Windows | XML/log; verification.md |
| FR-20; NFR-05 | Contracts/Simulation | T002/004/009/010/013 | TC-29/30/33 | Core/Editor/review | Log/review; verification.md |

## Assets and Risks

Không thêm art/audio/font bên ngoài; IMGUI built-in chưa thay AST-01–06.
RISK-03 hardware còn mở. Thiếu Editor/license/module chặn nghiệm thu; Dev A cài
đúng patch song song khi có điều kiện. Không giảm Must tests. Review chéo Pending.

## Complexity Tracking

Không ngoại lệ kiến trúc. ProjectSettings/scene/meta ban đầu tạo từ source;
Editor canonicalize khi import, diff cần review. Lockfile soạn từ metadata và core
package contracts, chưa tuyên bố UPM resolved.
