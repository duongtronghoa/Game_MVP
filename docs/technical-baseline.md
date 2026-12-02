# Technical baseline — Unity foundation

Quyết định ngày 2026-10-28 từ yêu cầu trực tiếp của người dùng, áp dụng TR-01/DEC-03
cho [foundation](../specs/001-unity-project-foundation/spec.md). Không ratify
constitution hoặc phê duyệt Arena, CFG-01, bot và gameplay mở rộng.

Cập nhật khi tách branch ngày 2026-11-07: tài liệu này chỉ áp dụng project
`Unity/AlcheBoom/` của feature 001. Project `src/` đã có trên `main` dùng
`6000.6.5f1` theo `src/ProjectSettings/ProjectVersion.txt`; đây là project khác,
không phải bằng chứng foundation đã import hay được nâng phiên bản. Không dùng
tooling foundation để mở hoặc thay version project `src/`.

## Stack được ghim

| Thành phần | Baseline | Lý do/trạng thái |
| --- | --- | --- |
| Editor | **Unity 6.3 LTS 6000.3.27f1**, revision **672d562a42a7** | Release 20/10/2026 đã xác minh; **chưa cài/chạy trên máy setup** |
| C# | Roslyn C# 9, tránh init-only/record serialized và feature không hỗ trợ | Theo compiler Editor, không theo SDK hệ thống |
| Runtime/API | Mono; .NET Standard 2.1 compatibility | Smoke Windows đơn giản, chưa cần IL2CPP/C++ |
| Project | `Unity/AlcheBoom/` | Trước setup chưa có engine project |
| Template/render | Source tương đương **2D Built-In** tối thiểu, không SRP asset/URP | Chưa chạy Hub template wizard vì thiếu Editor; camera orthographic |
| Target | Windows x64, offline, một Keyboard, hai slot người | Theo user; không services/network/gamepad |
| Input | `com.unity.inputsystem` **1.20.1** | Manual 6000.3 liệt kê released; registry/tarball đã đối chiếu |
| Tests | `com.unity.test-framework` **1.6.0**, core/builtin | Package reference từ manual 6000.3; chờ Editor resolve |
| IDE integration | `com.unity.ide.visualstudio` **2.0.23** | Dùng VS hiện có, hỗ trợ VS/VS Code |
| Modules | IMGUI, JSONSerialize, UIElements; UI transitively | Diagnostic/JSON; UIElements là dependency Input |
| Test dependency | `com.unity.ext.nunit` **2.0.3** | Lock baseline, chờ UPM canonicalize |
| Optional check | SDK .NET 9+; helper net9/C#9, không NuGet ngoài | Chỉ core độc lập, không thay Unity compiler/test runner |

`ProjectSettings/ProjectVersion.txt` là nguồn patch cho script/build guard.
`Packages/manifest.json` ghim dependencies. `packages-lock.json` được soạn baseline
từ metadata và core package contract, **chưa được UPM resolve thực**. Lần import đầu
cần giữ/review diff lock và ProjectSettings. Nếu core khác dự kiến, ghi resolved
version thật và evidence trước merge; không đổi version để dùng Editor cũ.

## Môi trường thực đã kiểm tra

Windows x64, 2026-10-28; Git ban đầu sạch, nhánh main. Không cài/nâng toolchain.

- Unity Hub Appx **3.22.5.65535** có thật; registry uninstall cũ còn ghi 3.6.1.
- Unity CLI **1.0.0-beta.13** chỉ dùng inventory/release lookup; không prerequisite
  của nhóm và không tự cập nhật dù CLI thông báo bản mới.
- Hub chỉ đăng ký **2022.3.13f1 x86_64**, có Windows standalone/WebGL directories.
  Folder 2021.3.32f1 chỉ còn `modules.json`, không có Editor executable.
- **6000.3.27f1 không có**; chưa xác minh license/Windows support của patch này.
- Visual Studio Community 2022 **17.14.16**; `vswhere -requires
  Microsoft.VisualStudio.Workload.ManagedGame` không trả installation: chưa phát
  hiện Unity workload; chưa xác minh Unity debugger.
- VS Code **1.142.0**, C#/C# Dev Kit đã có, Unity extension chưa có.
- SDK **9.0.305**, **10.0.101** đã có. Core check dùng SDK 10.0.101, LangVersion 9.0;
  không phải runtime .NET 10 trong Unity.

Inventory rút gọn đường dẫn cá nhân: `artifacts/foundation/environment/inventory.txt`.
Kết quả và giới hạn: [verification](../specs/001-unity-project-foundation/verification.md).

## Quyết định còn mở

KB-01 action keys vẫn đề xuất, hardware TC-17 chưa chạy. CFG-01 chưa copy vào code;
sample index không phải tick mô phỏng/seconds. Core loop, timing, bot, map, ngưỡng
NFR, giờ/ngày làm việc thật chờ feature/quyết định riêng. Review Dev A/B Pending.
Chưa đủ nghiệm thu M1/release.

## Nguồn chính thức đã đối chiếu

- [Unity 6000.3.27f1](https://unity.com/releases/editor/whats-new/6000.3.27f1)
  và `unity editors info 6000.3.27f1 --json` cho revision/stream/date.
- [Compiler Unity 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/overview-of-dot-net-in-unity/csharp-compiler).
- [Input cho 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-inputsystem),
  [registry metadata](https://packages.unity.com/com.unity.inputsystem),
  [Input 1.20 reference](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/index.html).
- [UTF core cho 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-core/com-unity-test-framework),
  [UTF 1.6.0 reference](https://docs.unity3d.com/Packages/com.unity.test-framework@1.6/manual/index.html).
- [Editor CLI 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/unity-editor/command-line-arguments/editor),
  [build CLI 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/building-and-publishing/build-command-line),
  [test CLI 6000.3](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/test-framework-introduction/reference-command-line).
- [BuildPlayer API](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/BuildPipeline.BuildPlayer.html),
  [SetApiCompatibilityLevel](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/PlayerSettings.SetApiCompatibilityLevel.html),
  [VS integration metadata](https://packages.unity.com/com.unity.ide.visualstudio).

Input tarball SHA-1 tải thật: `2436E68C60C469EDBCCEF8F6B3C319B9441F4675`, khớp
registry. Đã đọc package source kiểm actions/devices/initial-state API; tải package
ngoài project không phải UPM resolve/compile Pass.
