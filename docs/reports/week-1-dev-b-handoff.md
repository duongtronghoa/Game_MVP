# Bàn giao tuần 1 · Alche-Boom · Dev B

Cập nhật 30/11/2026 (ICT) · Dương Trọng Hòa (@duongtronghoa). **Issue #4 đã có review kỹ thuật PR #56 và kết quả kiểm lại trên patch ghim. Issue #5 đã có hồ sơ để Dev A review. Issue #7 đang chờ review #6 và hợp đồng dùng chung.** Scope là input tuần 1 với hai slot trên cùng Keyboard, UI mock và regression foundation. Việc triển khai Arena coordinator/combat ở các issue sau nằm ngoài lần bàn giao này. [Issue #5](https://github.com/NgocTien2005/Game-Development/issues/5), [Issue #7](https://github.com/NgocTien2005/Game-Development/issues/7)

## Revision và review Issue #4

| Revision/nhánh | Quan sát |
| --- | --- |
| Local main và local feat/unity-core-engine, 03441f0b4a5461186c88c49b497ad902b2c009d7 | Local main hơn origin/main một commit PixelFX gitlink. Trước audit có .gitignore, AGENTS.md và README.md đã sửa, cùng các DOCX, tài liệu, Credits và scaffolding Assets chưa track. Hai project độc lập |
| GitHub main, 5e3e8d6d6d219fa06f81e622de99e4b0f9205adc | Đã merge PR #2 foundation và #3 proposal 002. src ghim 6000.6.5f1, dùng prototype legacy. Unity/AlcheBoom ghim 6000.3.27f1, dùng Input System. Wrapper local trỏ Unity/AlcheBoom |
| GitHub docs/gdd-review-2-7-2, 73e18636264ba71f1f5026027beebe6c4cde593b | Hơn remote main sáu commit, kém 0. Ba commit đầu hợp nhất 001 vào src, thêm regression scene isolation và cập nhật hướng dẫn; commit c2caa74 chỉnh layout đề xuất 002; hai commit cuối cập nhật GDD/Game_context. Có duy nhất src, 6000.6.5f1 (3ff58d469c8a), Built-In 2D, wrapper target Windows x64. Hai scene diagnostic ở src/Assets/Scenes, backend Both để giữ prototype legacy và diagnostic Input System |

Đối chiếu trên GitHub qua compare API và archive ghim SHA trong thư mục tạm. Không tải thay file trong workspace. Lệnh git ls-remote bị Windows Application Control chặn libcurl-4.dll, API GitHub thay cho kết quả truy vấn ref. [So sánh main với nhánh GDD](https://github.com/NgocTien2005/Game-Development/compare/main...docs/gdd-review-2-7-2), [Bản ghi hợp nhất](https://github.com/NgocTien2005/Game-Development/blob/73e18636264ba71f1f5026027beebe6c4cde593b/docs/source-layout-migration.md)

### Review PR #56 ngày 30/11/2026

Dev A chọn layout hợp nhất src ở 73e1863 trong Issue #4 và yêu cầu Hòa review [PR #56](https://github.com/NgocTien2005/Game-Development/pull/56). Head d49745d96a47c3d5aa1d03f6dbebbbac03d5dc26 thêm một commit sửa wrapper kiểm version, fixture EditMode, Keyboard cho smoke headless và bản ghi T014/T016. PR vào main còn mở. ProjectVersion của head ghim **6000.6.5f1 (3ff58d469c8a)**. Dev A ghi EditMode 9/9, PlayMode 2/2, build và smoke Pass trên bản xuất 73e1863 với **6000.6.8f1 (237b6593792b)** và bản sửa cục bộ. Nhóm còn chờ quyết định patch sẽ đồng bộ. [Issue #4](https://github.com/NgocTien2005/Game-Development/issues/4), [verification của PR](https://github.com/NgocTien2005/Game-Development/blob/d49745d96a47c3d5aa1d03f6dbebbbac03d5dc26/specs/001-unity-project-foundation/verification.md)

Đối chiếu một project src, thứ tự hai scene diagnostic và chín GUID mẫu của source, fixture, scene và tests với foundation trước hợp nhất. Guard nhận chuỗi ProductVersion có dấu gạch dưới và revision từ Editor thực tế. Fixture EditMode sao chép settings, bật Input System player updates và khôi phục settings sau test. Test binding sai đi qua JSON có escape và đã xác minh bằng XML. FoundationSession chỉ thêm Keyboard riêng cho smoke khi không thấy Keyboard hiện có, rồi dispose input trước khi tháo thiết bị. Xác minh được source của nhánh fallback. Player bị Application Control chặn khi khởi chạy trên máy review nên lượt này chưa quan sát được nhánh đó trong player.

**Nhận xét review để Hòa gửi PR**

> Đã chạy lại head d49745d trên đúng patch ghim 6000.6.5f1: import/compile, EditMode 9/9, PlayMode 2/2, build Windows x64/Mono đều đạt. Smoke trên máy review Blocked vì Windows Application Control chặn player; kết quả smoke trên 6000.6.8f1 của Dev A là bằng chứng bổ sung riêng. Trước khi chốt T014/T016, nhờ xác nhận patch nhóm và đính kèm Unity smoke log cùng summary/hash của lượt chạy tương ứng. Có một lệch tài liệu nhỏ: docs/technical-baseline.md ghi Rider 3.0.38, manifest đã ghi 3.1.0.

Review kỹ thuật và evidence đã ghi cục bộ. T016 chờ Hòa và Tiên xác nhận trực tiếp. Kết quả 27/11 ở các bảng bên dưới là lịch sử của checkout tách project và lượt audit ban đầu.

Đã đọc AGENTS.md, README.md, Game_context.md, constitution 0.1.0 draft, workflow Spec Kit, GDD v1.0/2.7.2, spec/plan 001 và 002, verification 001 và CR-API-01. Game_context cục bộ 2.7 còn ghi 2022.3/URP và phạm vi rộng hơn. Nhánh GDD 2.7.2 chỉ rõ stack hợp nhất, còn phần thiết kế mục tiêu có Campaign, gamepad, bốn người thật và lộ trình rộng hơn. Bản bàn giao dùng giới hạn được giao cho tuần 1. KB-01 sản phẩm tham chiếu Word §9.3 bản 2.7.2, generated 001 tiếp tục truy vết GDD v1.0.

## Input gaps

| Thành phần | Hành vi hiện có và rủi ro |
| --- | --- |
| InputLatchBuffer → InputFrame trong src | Poll legacy ở Update. Chọn một hướng theo if/else, chốt ba cờ PlantBomb/UseSkill/UseBeltItem và xóa chúng khi ConsumeFrame. Không lưu release, thứ tự, số lần hoặc lifecycle context/epoch. Phím action legacy lệch KB-01 2.7.2. Xem diff theo action ở contract draft |
| GameBootstrap → FixedTickRunner → SimulationWorld | GameBootstrap.Update có DefaultExecutionOrder(-100), consume mỗi render và ghi đè mailbox từng slot bằng SetInput. Tick runner dùng accumulator float với Time.deltaTime clamp 0,25 s, gọi Step cho từng tick đến hạn. _inputs trong SimulationWorld được đọc mỗi Step và không reset sau Step. Về mặt source, zero-tick có thể bị ghi đè ở render sau, multi-tick có thể đọc cùng bool nhiều lần. Hậu quả gameplay phụ thuộc validate, chưa đo runtime |
| SharedKeyboardInput → diagnostic InputFrame/FoundationInputFrame | Hai slot trên một Keyboard, performed/canceled và Held/Pressed/Released bằng dictionary/set. ReadInputs dọn cờ ngay sau đọc. Press–release–press cho cùng action co thành cờ, thiếu thứ tự và multiplicity. Suppression theo action, cần fixture riêng với các control cùng action UI. Có context, suspend, clear và tháo callback; cần verify recovery và device/focus trước migration |
| FoundationSession → FoundationSimulation | Update đọc/commit mỗi render với sample index. Focus loss/app pause suspend, phục hồi qua UI chủ động; số revision là diagnostic. Kiểu diagnostic mang tên InputFrame trên checkout hiện tại, FoundationInputFrame trên nhánh hợp nhất. InputFrame prototype vẫn là type độc lập ở nhánh hợp nhất |
| Generated KB-01 | FoundationInput.json và FoundationInput.source.json khớp GDD v1.0, nguồn và hash được kiểm. Artifact 001 đa context, thiếu Slot/Action edge journal và binding Skill/Overlay của GDD 2.7.2. Bản 001 và prototype có các caller runtime khác nhau |
| Feature 002 | Có spec, checklist và plan status. Chưa có plan/tasks hoàn chỉnh, CR-API-02 đã review, journal, clock được nghiệm thu hay runtime fixture 002. PR #3 merge tài liệu đề xuất. Source prototype và diagnostic 001 không xác lập hoàn thành FR-21/22/23 |

## Review Issue #6 và bàn giao Issue #5

Dev A nhận [contract draft và KB-01 migration](../../specs/002-simulation-tick-handoff/contracts/input-handoff-dev-b-draft.md) để review. Cùng chốt commit outcome, nguồn action theo context, reset/epoch, xử lý overflow, lịch 60 Hz, khả năng replay, snapshot/events và quyền đọc của bot. Tách movement buffer và PlaceBombBuffer của CFG-02 khỏi input journal. Chưa có bằng chứng Dev A đã review contract này hoặc #6. [Issue #6](https://github.com/NgocTien2005/Game-Development/issues/6)

[Đầu vào plan/tasks/analyze của Dev B](../../specs/002-simulation-tick-handoff/dev-b-week-1-review.md) ghi dependency, owner, path, effort và finding theo feature 002. Trọng tâm review Issue #6 là trace 60 Hz/pause/catch-up/replay, RoundResult thắng/hòa, MAP/CFG, handoff hợp lệ, read-only và không rò dữ liệu bot. Plan/tasks/analyze chính thức thuộc phần phối hợp với Dev A khi baseline và hợp đồng được chốt. [Fixture TC-37–44 phần được giao, mock snapshot và manual](../qa/week-1-dev-b-input-fixtures.md). [Asset register/wireframe](../assets/week-1-dev-b-assets-and-wireframes.md).

## Kiểm tra và bằng chứng

### Lượt PR #56 ngày 30/11/2026 (ICT)

Codex chạy trên Windows 11 x64 bằng Editor 6000.6.5f1, archive GitHub riêng đúng head, không đổi patch/source và không dùng Library từ workspace. Công cụ làm việc trong thư mục tạm. Log, XML và hash được lưu dưới `artifacts/week-1-dev-b/pr56-d49745d-6000.6.5f1/` tại repo.

| Lệnh / phạm vi | Actual / trạng thái | Evidence trong thư mục trên |
| --- | --- | --- |
| tools/verify-foundation.ps1 · TC-29 | **Pass static**, exit 0, 60 GUID, 8 assemblies, 0 lỗi | static.log |
| tools/verify-foundation.ps1 -Core · TC-29 | Static đạt. Core console **Blocked**, wrapper exit 1 do máy thiếu runtime .NET 9 | core-wrapper.log |
| tools/unity.ps1 -Action EditMode · import/compile, TC-30/31/32/35 | **Pass**, exit 0, 9/9. Asset Database refresh, UPM và compile hoàn tất, có cảnh báo API obsolete. JSON lock giữ nguyên. Unity chuẩn hóa ProjectSettings và thêm SceneTemplateSettings.json trong archive | 20261130T031240478Z-EditMode/{unity.log,results.xml}, import-settings-diff.txt, project-settings.patch |
| tools/unity.ps1 -Action PlayMode · TC-32/33/35 | **Pass**, exit 0, 2/2. Có test 20 reset và cô lập prototype | 20261130T031358372Z-PlayMode/{unity.log,results.xml} |
| tools/unity.ps1 -Action BuildWindows · TC-34 | **Pass**, exit 0, Windows x64/Mono, có marker ALCHE_BOOM_BUILD_OK | 20261130T031415788Z-BuildWindows/unity.log, player-sha256.txt |
| tools/unity.ps1 -Action SmokeWindows -TimeoutSeconds 60 · TC-34 | **Blocked**, exit 5. Application Control chặn khởi chạy player, không có marker | 20261130T031504191Z-SmokeWindows/{tool.log,summary.json} |
| Đối chiếu Word §9.3, Game_context, generated JSON · #5 | **Pass kiểm tài liệu**. Tám dòng action khớp hai cột P1/P2 giữa Word và Game_context. JSON 001 có cặp binding Place trùng mục tiêu, UI.Quit lịch sử và chưa có Skill/Overlay | kb01-source-audit.log |
| TC-17/T015 · hardware | **Blocked**. Player review bị chặn khởi chạy và chưa có hai người thử với model bàn phím tham chiếu | [Fixture và procedure](../qa/week-1-dev-b-input-fixtures.md) |

SHA-256 player: `001aeebfb92718f8b49f0c0e0a03e313c54669552b08e952b2fee3ddd143683a`. T014 trên patch ghim đã có import, Unity tests và build. Smoke đúng patch còn thiếu. Kết quả lần này chưa bao phủ runtime 002.

### Lượt audit 27/11/2026 (ICT)

Môi trường 27/11/2026, Codex chạy trên Windows 11 x64 build 26300, .NET SDK 10.0.103, có runtime 8.0.24 và 10.0.3. Không có binary game hay build hash mới. Dữ liệu của feature 002 và asset import vẫn Not tested.

| Lệnh hoặc quy trình | Actual / trạng thái | Evidence |
| --- | --- | --- |
| GitHub compare và checkout audit, git diff --check, git diff --cached --check | Đã đọc ref/commit/PR/issue. Kiểm whitespace Git exit 0. #4–#7 đều mở và 0 comments. Không thấy PR review cho nhánh ứng viên | GitHub Issues và compare ở trên |
| tools/verify-foundation.ps1 trên 03441f0 | Pass static, exit 0, 46 GUID, 8 asmdef, 0 lỗi, có check KB-01 với SHA-256 40cf0d2e4ea0b1615fedfceab0cd07e88e16159d7c411c1d3902d9dd6465a58a | artifacts/foundation/static/verification.log hoặc dòng static trong core attempt bên dưới |
| tools/verify-foundation.ps1 trên archive 73e1863 | Pass static, exit 0, 60 GUID, 8 asmdef, 0 lỗi, cùng KB-01 hash | artifacts/week-1-dev-b/73e1863/static.log |
| tools/verify-foundation.ps1 -Core trên 03441f0 | Static đạt. Core **Blocked**: wrapper exit 1. Lần đầu Application Control cản apphost, lần ghi log báo thiếu runtime. Lệnh dotnet chạy DLL đòi runtime 9.0.0, còn dotnet --roll-forward Major gặp Application Control 0x800711C7. Chưa có kết quả assertions phiên này. Core ứng viên có kết quả lịch sử trong migration, chưa tái chạy | artifacts/week-1-dev-b/03441f0/verify-foundation-core.log |
| tools/unity.ps1 -Action EditMode / PlayMode / BuildWindows trên 03441f0, chọn EditorPath patch 6000.3.27f1 | **Blocked**, guard exit 2 cho cả ba vì thiếu executable đúng patch. Không có XML/import/build | artifacts/foundation/20261127T021302511Z-EditMode, 20261127T021302932Z-PlayMode, 20261127T021303272Z-BuildWindows |
| tools/unity.ps1 -Action SmokeWindows trên 03441f0 | **Blocked**, exit 2 vì chưa có Windows foundation build | artifacts/foundation/20261127T021303582Z-SmokeWindows |
| EditMode / PlayMode / build / smoke của 73e1863 | **Not tested trong lượt 27/11 của Dev B**. Đã xác nhận cài đặt Editor 6000.6.5f1 và Windows module trên máy. Lượt sau kiểm trên head PR #56 ở trên | Inventory và review #4 ở trên |
| tools/speckit.ps1 check và script PowerShell native | CLI check exit 1 vì thiếu uvx. Với SPECIFY_FEATURE_DIRECTORY=specs/002-simulation-tick-handoff, check-prerequisites.ps1 -Json -PathsOnly và resolver plan-template/tasks-template exit 0. Guard -RequireTasks -IncludeTasks exit 1 vì tasks.md chưa có | Kết quả lệnh trong phiên. Không gọi workflow run |
| Phần cứng TC-17/T015; fixtures 002 | TC-17/T015 **Blocked** cho lần chạy này vì chưa có player/revision và người thao tác thiết bị tham chiếu. Fixture 002 **Not tested**, đã ghi expected độc lập | [Fixture và procedure](../qa/week-1-dev-b-input-fixtures.md) |
| Kiểm tra Markdown và mock JSON bằng Python | Kiểm local link/anchor, code fence, các TC/AST được giao và khả năng parse JSON mock | artifacts/week-1-dev-b/markdown-check.log |

### Lệnh tái lập sau gate baseline

Chạy từ checkout sạch đúng revision đã thống nhất. Wrapper của nhánh hợp nhất trỏ src và tự xác minh đúng Editor. Lưu summary, Unity.log, test XML, build SHA-256, revision, package lock diff và thời gian.

```powershell
.\tools\sync-kb01.ps1 -Check
.\tools\verify-foundation.ps1 -Core
.\tools\unity.ps1 -Action EditMode -EditorPath $env:UNITY_EDITOR_PATH
.\tools\unity.ps1 -Action PlayMode -EditorPath $env:UNITY_EDITOR_PATH
.\tools\unity.ps1 -Action BuildWindows -EditorPath $env:UNITY_EDITOR_PATH
.\tools\unity.ps1 -Action SmokeWindows -TimeoutSeconds 60
```

Runner 001 mặc định lọc tên assembly test 001. Khi #7 có tests trên revision đã review, đặt test theo assembly và filter đã chốt, lưu XML thật. TC-17 yêu cầu test manual riêng trên player visible.

## Checklist nghiệm thu

### Issue #5 · AB-01-B1 · 9h

- [x] Audit input, đối chiếu branch, source, generated KB-01 và GDD 2.7.2.
- [x] Kiểm tám dòng action trong Word §9.3 với hai slot của Game_context tại head PR #56.
- [x] Kèm đề xuất nguồn KB-01, migration và draft journal/commit/lifecycle.
- [x] Giao fixture TC-37/38/39/40/42/44 và procedure TC-17/T015 với trạng thái thực.
- [x] Giao AST-01–05, license/fallback, wireframe và ví dụ mock dữ liệu.
- [ ] Dev A review migration và contract, ghi revision và quyết định action scope, commit, lifecycle. KB-01 sản phẩm chưa được kích hoạt.

### Issue #7 · AB-01-B2 · 6h

- [ ] #6 và CR-API-02 được review, baseline nhóm xác nhận, artifacts 002 đủ điều kiện triển khai.
- [ ] Journal hai slot giữ lặp và thứ tự, sequence/epoch/peek/ack sau commit, xử lý lifecycle và overflow.
- [ ] Unit tests và mock snapshot runtime đọc một chiều. TC-39/40/42 có kết quả; TC-37/38/44 xác minh các phần liên quan.
- [ ] Dev A review và hai Dev ghi evidence handoff cho Arena. Mock JSON hiện có phục vụ duyệt dữ liệu.

## File mới và PR nháp

| File | Nội dung |
| --- | --- |
| docs/reports/week-1-dev-b-handoff.md | Audit và gaps, review #4/#6, evidence, checklist và PR |
| specs/002-simulation-tick-handoff/contracts/input-handoff-dev-b-draft.md | Hợp đồng input và migration KB-01 |
| specs/002-simulation-tick-handoff/dev-b-week-1-review.md | Góp ý plan, tasks và analyze cho Dev A |
| docs/qa/week-1-dev-b-input-fixtures.md | Oracle test, mock snapshot và quy trình manual |
| docs/assets/week-1-dev-b-assets-and-wireframes.md | Register AST-01–05 và wireframe |

**PR dự thảo Issue #5**

Tiêu đề: docs(input): prepare Dev B week 1 handoff

> Refs #5, #4, #6. Đối chiếu prototype, diagnostic 001 và đề xuất 002. Trình review migration KB-01 §9.3 và contract FIFO hai slot, sequence/epoch, peek/ack/lifecycle. Bổ sung fixture, kịch bản hardware, mock diagnostic, wireframe và AST-01–05. Trên head PR #56, KB-01 Word và Game_context khớp phím. Static, EditMode, PlayMode và build 001 đạt trên patch ghim. Smoke và hardware còn Blocked. Đề nghị Dev A review các điểm mở trong contract cùng plan 002.

Commit đề xuất cho PR #5:

```text
docs(input): draft ordered handoff and KB-01 migration
docs(qa): add week-one input fixtures and acceptance evidence
docs(ui): record week-one wireframes and asset provenance
```

Commit dự kiến sau gate #7, khi source/tests đã hiện diện và kiểm chứng:

```text
feat(input): add ordered two-slot input journal
test(input): cover commit ack, lifecycle and overflow
```
