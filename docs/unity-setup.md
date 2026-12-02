# Mở và kiểm tra Unity foundation

Project: `Unity/AlcheBoom/`. Xem [baseline](technical-baseline.md),
[feature](../specs/001-unity-project-foundation/spec.md),
[kết quả thực](../specs/001-unity-project-foundation/verification.md).
Source đã tạo; Unity compile/runtime/build chưa chạy vì thiếu Editor đúng patch.

Hướng dẫn này chỉ cho feature 001 trên branch `001-unity-project-foundation`.
Project `src/` nhập từ `main` có version riêng `6000.6.5f1`; không chọn nhầm
project hoặc dùng các lệnh bên dưới để nâng/hạ phiên bản của nó.

## Prerequisites và mở project

1. Unity Hub hiện có → cài **6000.3.27f1 Windows x86_64** song song Editor cũ,
   từ [release chính thức](https://unity.com/releases/editor/whats-new/6000.3.27f1).
   Không mở bằng 2022/auto-upgrade, không cần cài lại Hub hoặc IDE.
2. Kích hoạt license hợp lệ qua Hub. Windows Editor cần standalone Windows/Mono
   support: kiểm `Editor/Data/PlaybackEngines/windowsstandalonesupport` và build
   availability. **Không cần Windows IL2CPP/C++** cho baseline Mono. Nếu thiếu support,
   bổ sung/repair đúng patch qua Hub, không lấy module Editor cũ. Không cần Android/WebGL.
3. Hub → Projects → Add project from disk → `Unity/AlcheBoom/`, chọn đúng patch.
   Không tạo project template khác trong repo. Chờ import/UPM; lần đầu cần mạng
   tải package. Player mục tiêu chạy offline sau build.
4. Console/Package Manager: Input 1.20.1, UTF core 1.6.0, VS integration 2.0.23.
   Lock đang là baseline chưa resolved; review diff sau import, ghi exact versions
   thật nếu core khác. Không xóa meta để sửa lỗi.
5. Mở `Assets/_Project/Scenes/Bootstrap.unity`, Play → FoundationSandbox.
   Mở FoundationSandbox trực tiếp cũng được. Game view có tiêu đề, context,
   hai slot held/last edge/primary count; camera orthographic.
6. Nếu thiếu fixture/view reference, xem lỗi Game view/Console, restore scene
   references, chạy generator rồi restart Play. Không thêm service thay thế.

Editor Settings: Force Text, 2D default behavior; Version Control: Visible Meta Files.
Build list: Bootstrap trước FoundationSandbox. Không thêm layer/sorting layer mới.

## IDE hiện có

Ưu tiên Visual Studio 2022 17.14.16. Nếu thiếu Unity workload, Visual Studio Installer
→ Modify installation hiện tại → Game development with Unity → Visual Studio Tools
for Unity. Giữ phiên bản IDE, không nâng theo setup này. Unity → Edit → Preferences
→ External Tools → External Script Editor → VS 2022; Regenerate project files rồi
mở script. `.csproj/.sln` được sinh không commit. Xác minh IntelliSense/Attach to Unity
với breakpoint thật sau import; hiện chưa kiểm.

VS Code đã có C#/C# Dev Kit. Nếu chọn dùng, bổ sung extension Unity chính thức
`visualstudiotoolsforunity.vstuc`, giữ integration 2.0.23 và chọn Code trong External
Tools. Không thêm package deprecated `com.unity.ide.vscode`.

## Test và build PowerShell

Chạy tại root, đóng Editor đang mở project trước batch. PowerShell 5.1+; dùng
`powershell -NoProfile -ExecutionPolicy Bypass -File` nếu policy chặn script.

```powershell
.\tools\sync-kb01.ps1 -Check
.\tools\verify-foundation.ps1
# Optional, SDK + runtime/targeting pack .NET 9; chỉ core độc lập.
.\tools\verify-foundation.ps1 -Core
$env:UNITY_EDITOR_PATH = 'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe'
.\tools\unity.ps1 -Action EditMode
.\tools\unity.ps1 -Action PlayMode
.\tools\unity.ps1 -Action BuildWindows
.\tools\unity.ps1 -Action SmokeWindows -TimeoutSeconds 60
# Có thể thay biến môi trường bằng tham số:
.\tools\unity.ps1 -Action EditMode -EditorPath $env:UNITY_EDITOR_PATH
```

Tests chỉ chọn assembly nhóm; không `-quit` vì Test Runner tự đóng. XML bắt buộc
>0 test, không fail/skip/inconclusive. Mỗi invocation có `tool.log`, `summary.json`,
và khi Unity chạy có `unity.log`/`results.xml` tại
`artifacts/foundation/<UTC>-<Action>/` (Git ignore).
Exit 0 đạt; 2 prerequisite thiếu/sai; 3 Unity/build fail/timeout; 4 XML/test fail;
5 player smoke fail. Timeout không phải Pass.

Build tại `artifacts/foundation/build/AlcheBoom.exe` cùng Data/Mono/runtime files;
chuyển máy phải giữ cả thư mục. SmokeWindows chạy batch/headless, đợi marker sau
3 sample rồi thoát; không thay manual visible/offline. Mở exe bình thường khi ngắt
mạng, xác minh cửa sổ/camera/input, lưu player log/hash riêng. Không dùng
`-foundationSmoke` ở lần manual; có thể dùng `-logFile <path>` cho log cụ thể.

## Input và dữ liệu chuẩn

[KB-01, GDD §9.3](../References/Alche-Boom_GDD_v1.0.md#93-ánh-xạ-phím-và-tùy-chỉnh-điều-khiển)
là mapping duy nhất. `tools/sync-kb01.ps1` đọc bảng sinh `Data/FoundationInput.json`
(TextAsset, nạp qua InputActionAsset.FromJson) và `FoundationInput.source.json`
(table hash/status). Đổi phím: review KB-01 trước, chạy generator không `-Check`,
giữ meta và regression. Không edit binding JSON hoặc viết bảng khác.

Cùng Keyboard inject cho cả hai slot; một cloned asset, không PlayerInput/manager.
Menu/Gameplay/Results chỉ là context diagnostic. Press/release gom tới sample;
hold không lặp primary press; raw direction có thể gồm hướng đối nhau. Context đổi
xóa held/cạnh. Focus/device loss suspend; lấy focus lại cần Resume input tường minh,
nhả/nhấn lại phím. Nút Resume chỉ hoạt động khi application có focus.

Synthetic tests kiểm routing/context/edges/lifecycle. TC-17 cần người nhấn thật,
model/layout/kết nối/OS/build và 16 tổ hợp sáu phím theo GDD; Alt-Tab/nhả ngoài cửa
sổ/quay lại/thử lại. Chưa kết luận ghosting/rollover.
CFG-01 chưa đưa vào code; SampleTick là số sample diagnostic, không timer gameplay.

## Module và hai developer

| Module | Phụ thuộc | Owner đề xuất | Reviewer |
| --- | --- | --- | --- |
| Contracts | System, không UnityEngine | Dev A | Dev B |
| Simulation | Contracts, không UnityEngine | Dev A | Dev B |
| Controllers/Input, AI tương lai | Contracts + engine/InputSystem | Dev B | Dev A |
| Presentation | Contracts + engine | Dev B | Dev A |
| Bootstrap | Các runtime modules, composition root | Dev A | Dev B |
| Editor/build/core tests | Editor/test-only | Dev A | Dev B |
| Input/PlayMode tests | Test-only | Dev B | Dev A |

State private ở Simulation; snapshot value copy. View không gọi Simulation.
Bootstrap inject callback context/resume, tháo bằng Unbind; input subscriptions
dispose trong OnDisable/Destroy. Không global mutable state, DI framework/lookup ẩn.
Chi tiết API/đơn vị/migration tại
[CR-API-01](../specs/001-unity-project-foundation/contracts/CR-API-01.md).

Mỗi scene/prefab có một owner sửa trong task, báo trước khi cùng chạm file; tách
prefab/view để giảm conflict. Move/rename qua Unity, commit asset cùng meta; không
regenerate GUID/copy riêng asset thiếu meta. Có thể cấu hình UnityYAMLMerge từ Editor
khi cần, nhưng phải xem scene sau merge. Hiện chưa asset lớn nên chưa cần LFS.

Không commit caches, builds, logs, test XML hoặc IDE files; giữ Assets/meta,
Packages/lock và ProjectSettings. Interface đổi cần người còn lại review caller/test
impact; agent tự review không thay Dev A/B. Giữ reserve 20–25%/tuần, giờ thật còn chờ.

## Known issues và bước tiếp

Thiếu Editor đúng patch chặn import/resolve/compile/Unity tests/build/player; scene,
settings và lock cần canonicalize lần đầu. Physical input/review chéo chưa làm.
Không combat/map/bot/round clock. Foundation build đạt không làm TC gameplay Pass.
Đóng acceptance foundation trước, rồi specify grid/round lifecycle và chốt core
loop/CFG-01 riêng.
