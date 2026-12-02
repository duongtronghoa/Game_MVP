# Báo cáo cấu trúc và thực thi master prompt v3

Ngày **2026-11-13**, Asia/Saigon. Revision đầu phiên `5e3e8d6`, branch `main`.
**Đã sửa prompt và hoàn thành hồ sơ engineering. Game và các gate runtime chưa
hoàn thành.** Không có cơ sở đánh dấu toàn bộ checklist sản phẩm là Pass.

## 1. Kết luận

**Không cần đưa `Unity/` vào `src/`.** Đây là hai Unity project khác version và
mục đích. Giữ `src/` 6000.6.5f1 và foundation 6000.3.27f1; bổ sung README cùng
meta để Git giữ bốn thư mục asset rỗng. Không đổi source gameplay, GUID cũ hoặc
toolchain. Xem [cấu trúc và lý do](../repository-structure.md).

File nguồn đúng tên là **Game_context.md**. SHA256:
`4DEBBCE2F7D6B45A8120990A4F0005B6A60A7C64519BD33BB2C54D4D19719265`.
Đã đọc nguồn v2.7 và giữ nguyên nội dung. Người dùng đã chọn trong phiên này:
**“Giữ AGENTS: tối đa 2 người + 2 bot, 4 tuần.”** Vì vậy prompt theo gameplay
context, với ngoại lệ rõ về số người, gamepad, thời gian và engine từng project.

Master prompt tăng nội dung lên **v3.1**, giữ tên file v3 để bảo toàn liên kết.
Bản trước sửa được lưu local tại
`artifacts/master-prompt-v3/master-prompt-v3.before.md`.
Các spec lịch sử và constitution draft không bị thay thế bởi hồ sơ này.

## 2. Đối chiếu và cập nhật prompt

| Nguồn context | Sai khác trong v3.0 | v3.1 đã sửa |
| --- | --- | --- |
| Đường dẫn nguồn | ../../Game_context.md sai cấp | ../Game_context.md |
| Header, §1.2, §12.1 | Không giải thích khác biệt 1–4 người/gamepad/12 tuần | Ghi ngoại lệ theo quyết định người dùng: 2 người + 2 bot, 4 tuần |
| §1.3 engine | Không phân biệt thiết kế 2022/URP với project thực | Giữ version của hai project; không nâng/hạ hoặc gộp |
| §2.3A KB-01 | Bảng phím thứ hai Space/Enter/Numpad/Shift/Ctrl/Q | Tham chiếu nguồn context; ghi migration từ KB lịch sử của foundation |
| §1.3, §9.1 map | 15×13 | 13×11, gốc trên trái, world mapping và PPU16 |
| §2.3 movement | Thiếu các luật half-step/grace/overlap | Bổ sung buffer6, half-step, graceActorMask, overlap6..9 và invulnerability35 |
| §2.3E ice | Không phân biệt nhịp trượt | Actor8, bomb6 tick/ô; khóa skill và các điều kiện dừng |
| §2.4 elements | Thiếu constraints và nguồn xuất hiện | Flame30 → smoke180; overload50% ngòi còn lại; Shatter một damage/đợt; barrels/vents/telegraph |
| §5.1 influence | D∈[0,100] | D∈[0,1000], các mức150/350/800, hard exclusion theo thời gian |
| §5.2 smoke | Bot luôn chỉ nhìn bán kính1 | Không đọc hidden fuse; ngoại lệ Memory Latch từ trước khi có khói; Cautious Probe |
| Safety | Bất đẳng thức deadline bị coi là đủ; margin18 tự thêm | Witness cho từng chuyển động và horizon; margin phải chốt trong feature |
| §3.2 Ignis | Range2, line3 ô | Range3; Flame Burst bán kính1.5, đẩy1 ô và kích dầu |
| §3.2 Zephyr | Move12, quota1, dash xuyên bom | Move13, range1, quota2; Gale Force3 ô, impact giảm30 nhưng sàn12 |
| §3.2 Terra | Move18, shield3s, CD22 | Move16, Khiên Lôi, rod240, recharge1500, CD24s |
| §3.2 Aqua | Cleanse dạng quạt | Cryo Pulse2 ô, freeze fuse+120 một lần; fuse135, quota2 |
| §11.1 config | Fuse180/3s | Fuse120/2s, Aqua135, flame30; clamps và rune slots theo nguồn |
| §11.2 tick | 8 bước | 10 bước, snapshot vật cản, damage trước timeout |
| §9.4 Boss | 3 phase60%/25%, lava/tự hủy | 2 phase tại50%, Heavy nghiền băng, giáp nhận3 nguồn, phase2 move13/fuse90 |
| §8 runes/items | Nhầm rune loadout với túi3 potion | Tách rune capacity, temporary items và run decorators |
| §6/7/10 meta | Thiếu profile/bounty/transaction; save để Could sau freeze | Giữ toàn bộ trong backlog; save là dependency khi bật progression |
| Lifecycle | Tự thêm SuddenDeath | Bỏ luật không có nguồn |
| §4.4, TC36 | Hứa0 B toàn ứng dụng/hiệp | Đo scope StepRound sau warm-up với6000 tick; tách FPS và UI |
| §12.2 IDs | TC nguồn có thể đè foundation/002 | Dùng CTX27/TC-xx; giữ canonical TC-29..44 |
| Lịch/effort | 8h/ngày như dữ kiện; Should mặc nhiên hoàn thành tuần3 | Ghi giả định, actual còn thiếu, reserve25% từng tuần và trigger/effort bổ sung |
| Asset/checklist | Export bị lẫn với integration; checklist dễ hiểu thành toàn Pass | Tách source/license/export/runtime và trạng thái tài liệu/sản phẩm |

Prompt đã khớp gameplay nguồn trong phạm vi các ngoại lệ đã ghi. **Repository
chưa đồng bộ toàn bộ với context:** source `src/` còn lệch; spec001/002 giữ phạm
vi lịch sử. Stage4 có3 bot trong context vẫn là xung đột, không tự giảm encounter.

## 3. Finding từ source thực tế

Đây là kiểm tra tĩnh, chưa phải lỗi đã tái hiện bằng runtime test.
Các đường dẫn dưới tính từ `src/Assets/Scripts/`.

| Finding | Evidence | Tác động / việc tiếp theo |
| --- | --- | --- |
| Config/map khác context | Contracts/GameConstants.cs:15×13, fuse180, TerraCD1320, slide6, quota cap5 | A01/A02/A08/A09; phải cập nhật state/forecast đồng bộ |
| Input và help khác KB | Controllers/InputLatchBuffer.cs; Presentation/DebugHUD.cs | B02/B13; migration một nguồn cho binding/help/test |
| Consume theo render | GameBootstrap.Update consume; FixedTickRunner.Step0/n lần dùng input lưu trong sim | Nguy cơ mất cạnh ở0 tick/lặp ở nhiều tick; B02/B03, QA-Q03 |
| Tick/lifecycle chưa đủ | SimulationWorld.Step8 bước; kết quả chưa có timeout10800; chưa có focus/pause/replay đầy đủ | A05/A12/B05, QA-Q06/Q11 |
| Chain và phản ứng còn thiếu | BFS buffers khai báo nhưng detonation chưa dùng visited-bomb queue; dầu chỉ tạo khói, băng chỉ trả nước | A04/A06/A07; chưa đủ oil BFS và Shatter damage |
| Overload sai luật | ProcessBombFuses dùng Min(fuse,10) khi Electric | A07; nguồn yêu cầu giảm50% ngòi còn lại theo event |
| Skills khác nguồn | Ignis stub; Zephyr dash; Terra Aegis3s; Aqua cleanse | A08/A09; thiếu rod/cryo/guards/passives |
| Grace/overlap/invulnerability thiếu | BombState chưa có grace/cryo flag; DamageCell theo Coord tức thời | A03/A05; forecast phải dùng cùng luật |
| AI và meta chưa có | Chưa thấy source bot/A*/profiles/economy/stages/decorators trong src | B06..B10 và gói Should; enum không chứng minh implementation |
| Tọa độ và art khác | CellCoord.Up tăngy; SimulationView dùng y lên, sprite32px/PPU32 | B04/B12; context quy định y xuống và PPU16 |
| Build thiếu startup scene | Assets/Scenes không có .unity; EditorBuildSettings m_Scenes:[] | A01/B01/A14; AutoBootstrap không thay scene của build |
| Core boundary có bằng chứng tĩnh | Contracts/Simulation của cả hai project đặt noEngineReferences:true | Chỉ static; không suy ra Unity compile/runtime đạt |

Không chỉnh source gameplay trong phiên audit. Foundation static checks chỉ nói
về foundation. Máy hiện có thư mục Editor6000.6.5f1; thiếu patch6000.3.27f1.
Log `unity_compile_sprites.log` có sẵn trước phiên ghi exit1, không phải test mới.

## 4. Checklist thực hiện yêu cầu và từng phần prompt

Checkbox dưới nghĩa là đã tạo/kiểm hồ sơ, **không phải game Pass**.

- [x] Kiểm Git status trước sửa và bảo toàn thay đổi có sẵn.
- [x] Kiểm hai project, version và tooling; báo cáo quyết định về Unity/src.
- [x] Chỉnh cấu trúc nhỏ: bốn folder asset rỗng có README+meta; thêm điều hướng.
- [x] Đọc context và master prompt; sửa prompt v3.1, ghi bảng sai khác/ngoại lệ.
- [x] Ghi quyết định người dùng về 2 người + 2 bot và 4 tuần.
- [x] Phần0/Role/Constraints: nguồn, trạng thái, scope và DoD trong prompt/plan.
- [x] Phần1: thẩm định gameplay, A*, temporal safety, balance và giới hạn chứng minh.
- [x] Phần2:24 requirement,18 test design, namespace, acceptance và trace trong QA.
- [x] Phần3:5 tầng,12 module, contracts, impact và patterns trong plan§2–3.
- [x] Phần4: AST-01..06, CREDITS, PixelFX license/check/export/visual audit.
- [x] Phần5:4 tuần, ledger,40 task Dev A/B, reserve, dependency và risk trong plan.
- [x] Phần6: trace, test procedure, trạng thái và handover trong QA/plan/audit.
- [x] Phần7:18 điểm audit tách thiết kế/runtime/evidence/action bên dưới.
- [x] Phần8: kế hoạch đã thông báo trước sửa; ghi check thật và giới hạn.
- [ ] Code toàn MVP/context, compile/test/build, hardware, profiler và review Dev A/B:
  **chưa đạt**. Không dùng tài liệu đã tạo để tick thay.

Thay đổi sẵn có đầu phiên: `.gitignore`, `AGENTS.md`, master prompt untracked và
`tools/pixelfx/` untracked. Không tự commit/push, xóa checkout hoặc tạo subagents.

## 5. Audit C-01..C-18

Thiết kế Pass nghĩa là đã có quy định/coverage. Fail(static) nghĩa là source thấy
thiếu/trái yêu cầu, chưa phải execution failure. Không có Pass game ở bảng này.

| C | Tài liệu/thiết kế | Code/runtime | Evidence / hành động còn lại |
| --- | --- | --- | --- |
| C-01 | Pass: scope và5 cấu hình | Not verified | R01, Q13, B10; src mới khởi tạo2 human |
| C-02 | Pass: KB version/migration | Fail(static) | Audit§3, R03, Q02; keys/help chưa khớp |
| C-03 | Pass: physical riêng | Not verified | Q14, B14/B16; chưa model/chord actual |
| C-04 | Not verified về khả thi | Not verified | Plan§1/4, RISK-02; cần actual/re-estimate |
| C-05 | Pass: matrix/barrel/vent | Fail(static) | R08/09, Q07/08, A06/07 |
| C-06 | Pass: class/CD16–24/guards | Fail(static) | R10, Q09, A08/09 |
| C-07 | Pass: normalization/custom | Not verified | R11, Q09/Q15; mode/loadout chưa đủ |
| C-08 | Pass: cost và heuristic | Fail(static) | R12, Q10, B06/07; chưa A*/Influence |
| C-09 | Pass: witness requirements | Fail(static) | R14, Q10, B08/09; chưa temporal safety |
| C-10 | Pass: Memory Latch/350 | Fail(static) | R13, Q10, B06/09; chưa perception |
| C-11 | Pass:5 tầng/12 module/DAG | Not verified | Plan§2; src còn dependency khác proposal |
| C-12 | Pass: pure-core requirement | Pass(static); runtime Not verified | Asmdef/source đã đọc; foundation static exit0 |
| C-13 | Pass:10 bước/profiler protocol | Fail(static)8 bước; profiler Not tested | R15, Q12, A10/11/15 |
| C-14 | Pass: patterns/tradeoff | Not verified | Plan§3; phần lớn chưa có code |
| C-15 | Pass: ledger4 tuần/25% | Not verified về actual | Plan§4;8h/ngày chưa được xác nhận |
| C-16 | Pass:40 task/owner/dependency | Not verified về review/effort thật | A01..20/B01..20; cần Dev A/B review |
| C-17 | Pass: register/Credits/hash | Tool check/export Pass; integration Not tested | Asset register, Q18; gitlink đã merge, clean clone chưa kiểm |
| C-18 | Pass: trace thiết kế24R→18Q | Not verified về code/test | QA; extension chưa cấp task implementation |

## 6. Kiểm tra đã chạy

Môi trường Windows/PowerShell, source revision đầu phiên nêu trên; core project
targetnet9.0; Node CLI có sẵn. Không mở Editor, cài Editor hoặc nâng toolchain.
Các path evidence dưới tính từ root repo. Các test game QA-Q01..18 vẫn Not tested.

| Lệnh | Exit / actual | Evidence và giới hạn |
| --- | --- | --- |
| git status --short |0; phát hiện thay đổi đầu phiên | Kiểm kê, không reset thay đổi |
| tools/sync-kb01.ps1 -Check |0; hash40cf0d2e4ea0b1615fedfceab0cd07e88e16159d7c411c1d3902d9dd6465a58a | Foundation khớp KB lịch sử, chưa migration context |
| tools/verify-foundation.ps1 -Core |1; static46 GUID/8 assembly/0 failures; core exe bị Application Control chặn | artifacts/foundation/static/core.log; retry ngoài sandbox và sau khi phiên đổi quyền vẫn Blocked |
| tools/verify-foundation.ps1 |0;46 GUID/8 assembly/0 failures | artifacts/foundation/static/verification.log; static only |
| tools/unity.ps1 -Action EditMode | Shell exit1, summaryExit2; thiếu6000.3.27f1 | artifacts/foundation/20261113T081901268Z-EditMode/summary.json; Blocked trước launch |
| tools/inspect-reference-map.ps1 -ReferencePath Game_context.md -OutputPath artifacts/master-prompt-v3/map-inspection.json |0;13×11,4U đúng vị trí; rotate180 mismatch0, mirrorX/Y mỗi12;143 roundtrip | Model tài liệu; ví dụ reward1640/412 trong tool là fixture lịch sử, không test reward context |
| node tools/check.mjs với4 effect IDs, từ tools/pixelfx |0;4 pass,0 fail,0 warnings | Tool/source check, không game |
| node tools/render.mjs với4 effect IDs --sheet --no-actor --seed 1 --out ../../artifacts/master-prompt-v3/pixelfx | Lần đầu EPERM/exit1; retry được cấp quyền exit0;157/103/55/72 frames |4 PNG sheet,4 JSON,4 contact; đã xem ảnh; chưa Unity import/integration |

Chi tiết lệnh PixelFX đầy đủ ở [asset register](../assets/asset-register.md).
Log/build/cache để trong artifacts/ ignored; kết quả cần review lưu trong docs.

## 7. Điểm còn mở

1. Hoàn thiện Spec Kit feature cho gameplay trước code: spec/plan/contract/tasks/
   analyze. Hồ sơ này không thay status001/002 hoặc cho phép mở Editor sai patch.
2. `src/` cần startup scene và build/test tooling đúng project. Foundation thiếu
   Editor6000.3.27f1; executable core check bị Windows Application Control chặn.
3. Ngày bắt đầu,8h/ngày và actual chưa có. Không cam kết toàn context trong4 tuần.
4. Campaign cần giải quyết Stage4 có3 bot, cách tính Boss vào Actor cap và guard
   co-op. Reward coefficients/ranking và bot margin cần contract cụ thể.
5. TC-17 physical, profiler6000 tick/FPS, máy sạch/offline, license build và review
   Dev A/B chưa đủ; **chưa release-ready**. Chưa tạo Word/PDF/video/exe mới.

Nguồn đã đọc: AGENTS, context, prompt v3.0, các mục luật/ID/assets/QA của GDDv1.0,
constitution, baseline/workflow/reference-adaptation, spec001/002, CR-API-01,
source hai project/tooling, PixelFX LICENSE/NOTICE. Chưa render lại GDD DOCX2.7.1
hoặc đọc rubric chưa được cung cấp; không lấy Lantern Keepers làm yêu cầu.
Nguồn Unity về cấu trúc/meta đã mở và dẫn ở báo cáo cấu trúc; A* metadata có
giới hạn PDF timeout ghi trong plan§5.

## 8. Kiểm tra cuối phiên

Cập nhật Git ngày 2026-11-16: `main` cục bộ fast-forward từ `5e3e8d6` lên
`03441f0`, có `.gitmodules` và gitlink `tools/pixelfx`; checkout khớp revision.
Các nhận định “chưa có gitlink” trong bản audit ngày 2026-11-13 là trạng thái
lịch sử trước merge. `origin/main` vẫn ở `5e3e8d6` vì chưa push.

Kiểm tra nội dung/liên kết/metadata bằng Python tại root, exit **0**; kết quả lưu
`artifacts/master-prompt-v3/content-verification.json`:

- 9 tài liệu và 42 liên kết local tồn tại; code fences cân bằng, không ký tự thay
  thế Unicode hoặc trailing whitespace trong bộ tài liệu kiểm.
- Đủ C-01..18;20 dòng ngày làm việc đúng tuần;40 task A01..20/B01..20;
  24 requirement và18 thiết kế test không thiếu/trùng số.
- Metadata cả hai project:32 GUID trong src,46 trong foundation; không trùng
  trong từng project, không thiếu/orphan meta. Đã sửa một GUID mới sai độ dài
  trong README Sprites trước lần kiểm đạt; không đổi GUID cũ.
- Hash context giữ nguyên; ProjectVersion của cả hai project khớp HEAD.
  Sáu hash PixelFX source/license/notice trong register khớp file thực.
- `git diff --check` exit0. Các thay đổi tracked ngoài README vẫn chỉ là
  `.gitignore` và `AGENTS.md` có sẵn trước phiên; không đổi gameplay/source cũ.

Đã thử lại core check sau khi phiên đổi quyền: executable vẫn bị Windows
Application Control chặn. Không gỡ chính sách máy hoặc dùng cách khác để vượt
chặn; trạng thái core/runtime vẫn Blocked/Not verified như §6.

Đây là Pass cho kiểm tra hồ sơ và metadata, không thay QA runtime, physical
keyboard, profiler hoặc review developer khác.
