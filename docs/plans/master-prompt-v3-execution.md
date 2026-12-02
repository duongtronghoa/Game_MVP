# Hồ sơ thực thi engineering Alche-Boom v3

Ngày2026-11-13; status **thiết kế/kế hoạch đề xuất, chưa triển khai gameplay**.
Nguồn: [prompt v3.1](../../References/Alche-Boom_Master_Prompt_v3.md),
[context v2.7](../../Game_context.md), quyết định người dùng giữ2 người+2 bot/4tuần,
[baseline](../technical-baseline.md), [CR-API-01](../../specs/001-unity-project-foundation/contracts/CR-API-01.md),
spec001/002, source src và constitution draft. Không ratify constitution hay thay
plan002 bằng hồ sơ này. Task dưới đây là backlog engineering, chưa là tasks.md
của một feature được analyze/readiness review.

## 1. Kết quả mục tiêu và scope

Core loop: cấu hình người/bot → chọn class chuẩn PvP → validate MAP-01 → countdown
180tick → di chuyển/đặt bom/nguyên tố/kỹ năng → batch damage → kết quả trước hoặc
tại10800tick → replay/menu. Offline,≤2 người bàn phím,≤2 bot,≤4 Actor; đủ5 cấu hình
1P+1B,1P+2B,2P,2P+1B,2P+2B. Không gamepad, LAN/online.

| Gói | Priority đề xuất | Acceptance/trigger | Effort ước lượng thêm | Dừng/giới hạn |
| --- | --- | --- | --- | --- |
| Core Arena +4 class/4nhóm phản ứng/AI/input/UI/audio | Must | CTX27/R-01..17; đủ fixture độc lập và runtime gates | 240 h phát triển +80 h quality trong giả định320 h nhóm | Không tự bỏ Must khi trễ; re-estimate sau spike |
| Campaign5/Boss/slots/decorators | Should | M2 core pass; không còn unresolved encounter; free hours đủ toàn vertical slice trước D16 | A48+B36=84 h phát triển; quality21..28h thêm | Chưa cấp giờ trong baseline; không giả là làm xong tuần3 |
| Profiles/economy/shop/bounty/durable transactions | Should, bắt buộc cùng nhau khi bật progression | Schema/threat/recovery contracts; giao dịch rollback/idempotence | A44+B16=60 h phát triển; quality15..20h thêm | Không bật reward thật nếu save chưa bền; không dời save sang ngày sau freeze |
| Cosmetics/procgen/polish thêm | Could | Core và Should kích hoạt đã đạt; license sạch; đủ capacity trước freeze | A8+B16=24 h phát triển; quality6..8h thêm | Bỏ trước Should khi trễ; không lấy reserve |
| Gamepad/4người/LAN/online | Won't | Quyết định user2026-11-13 | 0h | Không đưa vào Could |

Các số là **ước lượng thô chưa được Dev A/B xác nhận**, không benchmark năng suất.
Toàn context cần thêm tối thiểu168 h phát triển và42..56h quality theo giả định này,
ngoài320 h core; không chứng minh toàn sản phẩm vừa4tuần. Foundation001/002 đã có
estimate lịch sử nhưng actual chưa ghi: số240/80 là envelope **toàn dự án**, không
320 h mới cộng lên chúng. Phải trừ actual trước khi nhận task còn lại. Nếu8h/ngày
không thật, tính lại: capacity=2×4×5×h; productive=0.75capacity.

## 2. Kiến trúc và phân công12 module

Đích kế hoạch gameplay: cấu trúc `src/Assets/Scripts/` đã có trên main, giữ Editor
6000.6.5f1. Đây không phải quyết định nâng/hạ foundation; foundation vẫn riêng và
tooling hiện tại không kiểm src. Không triển khai engine work khi chưa có feature
plan/test tooling cho đúng project. File có dấu * dưới đây là **đề xuất tạo**, chưa có.

| # | Module/context§4.2 | Owner / reviewer | Input → output | Nơi dự kiến; trạng thái thật |
| --- | --- | --- | --- | --- |
| 1 | Gameplay/Input latch | B/A | KB/context/focus → tick InputFrame | Controllers/InputLatchBuffer.cs có nhưng consume theo render, thiếu focus/context |
| 2 | Combat/Blast/Elements | A/B | World/intent → blast/reactions/damage/events | Simulation/SimulationWorld.cs có một phần; batch chain/4combo chưa đầy đủ |
| 3 | Map/Obstacles/Drops | A/B | MAP-01/config → grid/spawns/items | Simulation/MapLoader.cs*; hiện pattern15×13/sample hazards |
| 4 | Bot/Boss AI | B/A | filtered perception/forecast → intents | Controllers/AI/*; chưa có bot/Boss source trong src |
| 5 | Stage/Difficulty | A/B | stage/config → MatchConfig | Simulation/Stages/*; chưa có |
| 6 | Account/Auth/Persistence | A/B | profile credentials/schema → session/durable file | Bootstrap/Profiles/*; chưa có |
| 7 | Economy/Bounty | A/B | committed summary → RewardReceipt | Simulation/Economy/*; chưa có |
| 8 | Inventory/Characters/Cosmetics | B/A | profile/catalog/equip → validated loadout/view | Simulation sở hữu validation/stats; B sở hữu Controllers/Presentation UI; hiện enum/class stub |
| 9 | Rune/Run Decorators | A/B | runes/base stats → final stats/nonalloc behavior | Simulation/Loadouts/*; chưa có; BeltSlot potion trong ActorState không thay rune system |
| 10 | Events/Exchange | A/B | shard balance/recipe → atomic exchange | Simulation/Economy/* + Bootstrap persistence; chưa có |
| 11 | UI/HUD/Debug/Audio | B/A | committed snapshots/events → sprites/UI/SFX | Presentation/SimulationView.cs,DebugHUD.cs có; heatmap/audio/menu chưa có |
| 12 | Config/Data Validation | A/B | KB/CFG/map catalogs → ValidationResult | Contracts/GameConstants.cs có nhưng sai context; Simulation/Validation/* cần feature |

Import DAG thiết kế: Contracts không phụ thuộc engine; Simulation→Contracts;
Controllers/Presentation→Contracts; Bootstrap→cả4 để compose. Không có core→Unity
hoặc view→Bootstrap. Runtime: capture→coordinator→sim commit→snapshot/events→view.
Thực tế src Controllers/Presentation còn reference Simulation; đây là deviation
phải migration, không tuyên bố graph đã đạt. Foundation có graph độc lập đúng
boundary theo static check, không suy ra src đã đạt tương tự.

## 3. Contract proposal và impact

Các operation sau là thiết kế logic; **không phải API đã tồn tại/compile**.
Mọi API caller dùng main thread; no reentry. Input/seed/config đi qua validation;
intent của human và bot có cùng luật, bot không sửa state. Owner state=Simulation.
Units: grid cell integer, y down, time tick60Hz; world conversion chỉ Presentation.

| Port / file đề xuất | Owner; caller | Precondition → output/postcondition | Lifetime/lỗi/reset |
| --- | --- | --- | --- |
| Capture/Peek/Ack tick input; Contracts/InputFrame.cs + Controllers | B/A review; Bootstrap | Capture trong render; Peek(epoch,tick) không drain; Ack sau commit → cạnh đúng1tick, held đọc mỗi tick | Bounded ordered mailbox; overflow báo lỗi dừng, không silent drop; focus/pause clear & epoch mới |
| ValidateMatch/StartRound; Contracts/MatchConfig.cs* | A/B; Bootstrap | Chỉ mode/actors/map/KB/schema hợp lệ → initialized countdown hoặc lỗi định danh | Invalid không mutate world; reset actors/bombs/events/timers/seed/quota |
| StepRound; Contracts/ISimulation.cs | A/B; coordinator | Running+monotonic tick+valid intents →10 bước context§11.2, committed revision | Paused không advance; capacity error rõ; mọi damage trước outcome/timeout |
| ReadSnapshot/ReadEvents; Contracts/Snapshots.cs* | A/B; view/controller | Đọc không thay world; value copy hoặc caller-owned buffers với revision | Span chỉ tới lần commit tiếp theo nếu chọn view; không giữ ref lâu, event order/roundId/sequence rõ |
| ForecastDanger; Contracts/Forecast.cs* | A/B; bot | Snapshot/config/bom giả định → danger intervals/collision state theo combat thật | Scratch caller-owned, không mutate live world hoặc static buffer đang nested; overflow=inconclusive |
| FindEscape; Controllers/AI/TemporalSafety.cs* | B/A; bot | Filtered perception+pose+forecast → witness move/wait hoặc reject | Witness tick ranges/occupancy/grace/slide, horizon sống sót; expiry/revalidate sau world change |
| SetContext/Suspend/Resume/Reset/Dispose | B/A; Bootstrap | Explicit context transition → no stale held/edge/subscription | Idempotent teardown; focus quay lại không tự resume; reset20 lần |
| SettleReward/ExecuteShopTransaction/AtomicStore* | A/B; progression UI | Idempotency/duplicate/balance→stage→durable commit→apply receipt | Save fail rollback, no double-credit; `.tmp/.bak/replace` recovery fixture; chỉ kích hoạt cùng Should |

Impact src: thay InputFrame/ISimulation ảnh hưởng SimulationWorld, GameBootstrap,
FixedTickRunner, InputLatchBuffer, SimulationView, DebugHUD và tests mới.
Before: Bootstrap.Update consume mỗi render, runner.Step nhiều/0tick dùng cùng input.
After đề xuất: tick coordinator Peek→Step→Ack; render chỉ capture/present.
Không migrate foundation/CR-API-01 cùng lúc. Đầu vào 002 chỉ là nguồn ý tưởng,
TC-37..44 vẫn gắn feature002, không đổi nghĩa bằng sự tồn tại bảng này.
Migration cần feature spec/plan/contracts/tasks/analyze và review người còn lại
trước merge; QA-Q02/Q03 trong hồ sơ acceptance kiểm cả trước/sau. Không tự ký.

Patterns: Command=InputFrame/mailbox; Strategy=bot objective selection, không dùng
thay temporal validation; State=lifecycle chuyển rõ; Boss HSM chỉ khi Should bật;
Decorator=run bomb variants NonAlloc, không bắt ép cho một modifier; pooling=fixed
buffer/entity caps với fail rõ. Tất cả **Selected design / runtime chưa verified**.
Các `new` struct không tự là heap allocation; không kết luận GC từ grep chữ new.

## 4. Ledger4 tuần và task theo dependency

Giả định5 ngày làm việc/tuần,8h/ngày/người. Mỗi ngày6h development +2h quality.
Mỗi tuần mỗi người30+10=40h; nhóm60+20=80 h. Tổng mỗi người120+40=160 h;
nhóm240+80=320 h. Reserve25% mọi tuần. Ngày nghỉ là8ngày còn lại trong28ngày;
ngày bắt đầu/nghỉ cụ thể và actual đều **chưa có**. Không biến thời gian agent
soạn hồ sơ thành actual Dev A/B. Review tính trong2h quality, không tính lại vào6h.

Mỗi taskAxx có ownerA/reviewerB; Bxx ownerB/reviewerA. Mỗi ô dưới6h phát triển,
actual **chưa ghi**. Output/file là đề xuất trong src, không tự tạo file code.
Test authoring/fixtures thuộc6h; chạy review/integration/regression thuộc quality.

| Ngày / tuần | Task Dev A: output/file; dependency | Task Dev B: output/file; dependency | Acceptance liên kết |
| --- | --- | --- | --- |
| D1/W1 | A01 config/contract+project build readiness; GameConstants/ISimulation; nguồn context | B01 input/scene/HUD audit+test harness design; Controllers/Presentation; A01 schema stub | QA-Q01..03; chưa mở engine sai patch |
| D2/W1 | A02 MAP-01/validation/reset; MapLoader*; A01 | B02 tick mailbox/context/focus fixture; InputLatchBuffer; A01 frozen schema | QA-Q01..03,Q11 |
| D3/W1 | A03 movement/half-step/overlap/grace; Actor/BombState; A01/A02 | B03 capture/consume coordinator+bounded clock; Bootstrap/FixedTickRunner; B02 | QA-Q03..05 |
| D4/W1 | A04 fuse/visited batch/obstacle snapshot; SimulationWorld; A03 | B04 map/actor view/coordinate adapter; SimulationView; A02 snapshot contract | QA-Q01,Q05,Q06 |
| D5/W1 | A05 batch damage/result/countdown/timeout fixtures; SimulationWorld; A04 | B05 menu/pause/replay+help UI/scene definition; Presentation; B03/B04 | QA-Q03,Q06,Q11,Q13; M1 kiểm không giả Pass |
| D6/W2 | A06 oil BFS/smoke/cleanse; Elements*; A04/A05 | B06 filtered perception/influence0..1000; AI/Perception*; snapshot stub A01 | QA-Q07,Q10 |
| D7/W2 | A07 overload/ice/shatter/barrel/vent; Elements*; A06 | B07 weighted A*+cost/heuristic fixture; AI/Pathfinder*; B06 | QA-Q07,Q08,Q10 |
| D8/W2 | A08 class stats/passives/skill behaviors; Characters*; A03/A07 | B08 temporal forecast/witness/no-path; AI/TemporalSafety*; A07 forecast contract/B07 | QA-Q09,Q10 |
| D9/W2 | A09 anti-abuse/Ash/normalization and config validation; A08 | B09 bot strategy/replan/no-leak tests; AI/BotController*; B08 | QA-Q09,Q10,Q13 |
| D10/W2 | A10 deterministic replay/combat fixture suite; A03..A09 | B10 F1 heatmap/path view and all actor configs; DebugHUD*; B06/B09 | QA-Q07..Q10,Q13; M2 target |
| D11/W3 | A11 no-alloc capacity/error contracts and oracle comparison; core; A10 | B11 UI class selection/cooldown/range feedback; view; B10/A09 | QA-Q09,Q12,Q13 |
| D12/W3 | A12 reset/focus/result boundary fixture expansion; A05/A10 | B12 SFX/assets/import/license selection; Audio*; asset register | QA-Q11,Q13,Q18 |
| D13/W3 | A13 independently validate forecast vs combat/late chain; A07/B08 | B13 visual clarity/input context/help integration; B11/B12 | QA-Q03,Q07,Q10,Q18 |
| D14/W3 | A14 build validation/config/errors/offline packaging tooling; A01/A12 | B14 hardware16 chord test procedure/instrumentation and playtest script; B03/B13 | QA-Q13,Q14 |
| D15/W3 | A15 module/trace/API docs consolidation and profiling fixtures; A11/A13 | B15 clean-clone/build scene checks+trace/UI audit; B14/A14 | QA-Q12,Q13,Q18; M3/freeze readiness |
| D16/W4 | A16 freeze+performance diagnosis/remediation of measured issue; A15 | B16 physical test execution/data entry+defect isolation; B14 | QA-Q12,Q14; missing device remains Blocked |
| D17/W4 | A17 fix reproduced core defects/regression fixtures; A16 | B17 fix reproduced input/view defects/regression fixtures; B16 | Target affected QA, no new feature |
| D18/W4 | A18 clean Windows build/standalone offline diagnosis; A14/A17 | B18 regression/full actor configs+machine without Editor; B17/A18 build | QA-Q11..Q14,Q18 |
| D19/W4 | A19 TDD/contracts/measured results/known issues; A18 | B19 GDD alignment/report/demo capture; B18 | C01..18 & handover evidence |
| D20/W4 | A20 handover manifest/rehearsal/release audit; A19 | B20 reviewer checklist/license/build/video/report check; B19 | GateM4; no Critical/Blocker/missing Must test |

D16..20 là remediation/measurement/handover, không thêm Should/Could. Hai giờ
quality mỗi ngày dành cross-review/integration/regression của output hiện có;
task6h có test execution cần nhiều giờ phải reallocate phần development đó một
cách công khai, không ghi cùng actual hai lần. GateM2 là mục tiêu chứ không bảo
đảm: spike B08,4 reactions hoặc build readiness trễ sẽ đẩy critical path và chặn
Should. TạiD5/D10/D15 phải cập nhật remaining estimate; nếu >remaining productive
hours, nêu phần vượt và quyết định cần có. Ledger hiện chưa chứng minh khả thi.

Critical path: A01→A02/A03→A04→A06/A07→A08/A09 và B06→B07→B08→B09→B10→integration.
Không dependency vòng: A07 cung cấp forecast port/stub trước B08; A13 kiểm output
B08 sau, không chặn A07 bằng B08. B04 dùng snapshot fixture, B06 dùng perception
fixture; stub chỉ giảm chờ, không thay integration runtime. Scene/clean build
readiness A01/B01 là external gate cần đúng Editor và project không bị khóa.

## 5. Thẩm định thuật toán và risk

Với cạnh4hướng cost1+αD≥1, Manhattan thay đổi≤1 nên h(u)≤1+h(v)≤c(u,v)+h(v).
Đây là chứng minh consistency trên mô hình tĩnh, không chứng minh slide hay temporal
safety. Ví dụ α=.01: đường4bước đi qua một ôD=800 có cost 12; đường6bước toànD=0
cost 6 nên chọn vòng; penalty 1000 vẫn hữu hạn nên hard exclude cần rule riêng.
Deadline ví dụ giả định move15,4ô,margin12:60+12<120 đạt sơ bộ, nhưng lửa trên ô
thứ2 lúc arrival 30 vẫn phải reject. Những ví dụ là suy luận, chưa test game.

Nguồn A* sơ cấp: Hart, Nilsson, Raphael (1968), *A Formal Basis for the Heuristic
Determination of Minimum Cost Paths*, IEEE TSSC 4(2),100–107,
[bản ghi nhà xuất bản](https://ieeexplore.ieee.org/abstract/document/4082128/authors).
Đã thấy metadata/abstract qua search ngày2026-11-13; PDF Stanford bị timeout,
không nhận đã đọc toàn văn. Các nhãn Intransitive/Economies of Scope/Just-Broken
Symmetry trong context chưa có slide/bibliography cụ thể để xác minh học thuật;
giữ là vocabulary thiết kế, không tuyên bố có nghiên cứu thực nghiệm hỗ trợ balance.

| Risk giữ ID | Trigger hiện tại | Owner; mitigation / fallback | Gate |
| --- | --- | --- | --- |
| RISK-01 | Hai project/Editor, foundation thiếu patch, src no scene | A; chọn đúng scope tooling, scene/build trong feature; không downgrade | M1/import/build |
| RISK-02 | Actual/capacity thiếu, scope core phức tạp; Should168 h thêm | A/B; time ledger/ngày, re-estimate D5/10/15; bỏ Could rồi hoãn Should, Must cần user quyết định | M2/M3 |
| RISK-03 | Physical keyboard chưa test | B; ghi model/layout/API,16 chord thứ tự/lặp; chọn thiết bị thật khác nếu cần | TC-17/M4 |
| RISK-04 | Weighted A* không là safety; smoke thiếu tri thức | B; same-rule forecast+witness/no-path, reject when inconclusive | QA-Q10 |
| RISK-05 | PixelFX đã có gitlink nhưng clean clone chưa kiểm; font gallery quyền riêng | B; clean-clone/license file-by-file; geometry fallback có quyền rõ, giữ SFX | QA-Q18 |
| RISK-06 | Render drain,8step,partial reactions,reset chưa đủ | A; tick contract/batch independent expected/regression; không gọi code stub là Done | QA-Q03..11 |
| RISK-07 | Zero-GC/FPS chưa profile; static allocation chưa đủ | A; warm-up 6000 tick/tải, ghi máy; giảm VFX trước logic | QA-Q12 |
| RISK-08 | Thiếu review A/B/máy sạch/rubric/video | B; lịch review/người thử và manifest; report Pending khi chưa có | M4 |

HMAC với key trong game offline chỉ hỗ trợ kiểm toàn vẹn theo threat model, không
cam kết chống sửa bởi chủ máy. Không tự đổi SHA256 password schema trong context;
đánh dấu cần security review khi profiles được bật, không gán nhãn an toàn production.

## 6. Build và bàn giao

Hiện chỉ foundation có wrapper test/build; chạy đúng patch, không dùng để nhận
src Pass. src cần startup scene, build method và test assembly theo feature trước
release; không dựng lệnh `-executeMethod` trỏ vào method chưa có. Release package
cần source revision/config, exe+data, logs/tests, license/Credits, instructions,
video demo và report đúng định dạng được yêu cầu. Chưa có Word/PDF/video mới.
Developer còn lại phải review contract và test result trước merge; tất cả reviewer
ở hồ sơ này là phân công đề xuất, chưa phải chữ ký phê duyệt.
