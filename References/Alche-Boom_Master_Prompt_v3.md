# MASTER PROMPT v3.1 — KIẾN TRÚC, PHÂN CÔNG VÀ THỰC THI ALCHE-BOOM

> File giữ tên v3 để không phá liên kết. Cập nhật ngày 2026-11-13 từ v3.0.
> Nguồn gameplay: [Game_context.md v2.7](../Game_context.md), không có file tên `Game context.md` trong repo.
> Quyết định trực tiếp của người dùng ngày 2026-11-13: **giữ AGENTS: tối đa 2 người + 2 bot, 4 tuần**.
> Đây là chỉ dẫn thiết kế, sản xuất và kiểm chứng; không phải bằng chứng game đã hoạt động.

## PHẦN 0: NGUỒN CHUẨN VÀ TÍNH TRUNG THỰC

Đọc Git status, [AGENTS](../AGENTS.md), context, constitution draft, spec/contracts,
source và evidence trước khi sửa. Bảo toàn thay đổi người dùng; không tự commit,
push, publish hoặc khởi tạo subagents.

Thứ tự áp dụng: chỉ dẫn trực tiếp người dùng → ràng buộc AGENTS và baseline từng
project → gameplay context v2.7 → GDD/spec lịch sử trong phạm vi riêng. Không
coi một nhãn “đã xác minh” trong tài liệu nguồn là kết quả chạy test ở phiên hiện tại.

| Khác biệt nguồn | Cách áp dụng bắt buộc |
| --- | --- |
| Context header/§1.2: 1–4 người, gamepad | Ngoại lệ người dùng: ≤2 người bàn phím, ≤2 bot, tổng ≤4 Actor; không gamepad/LAN/online |
| Context §12.1: 4 sprint × 3 tuần | Ngoại lệ người dùng: 4 tuần/28 ngày lịch; không ngầm đổi thành 12 tuần |
| Context header/§1.3: Unity 2022.3/URP | Giữ project thực: `src/` 6000.6.5f1; foundation `Unity/AlcheBoom/` 6000.3.27f1/Built-In 2D. Không nâng/hạ hay gộp project |
| Context Stage 4 có 3 bot | Không nhận cấu hình 3 bot vào baseline; ghi deviation và chờ quyết định encounter thay thế, không âm thầm giảm khó |
| Context Stage 5 Boss + bot hộ vệ | Cần làm rõ Boss có tính vào Actor cap trước khi bật co-op; không tạo Actor thứ 5 |
| Context gọi toàn bộ thiết kế “chính thức” | Tách thiết kế mục tiêu, scope từng feature, code thực và kết quả nghiệm thu |

Nhãn báo cáo: **[ĐÃ XÁC MINH]** có lệnh/log; **[SUY LUẬN CÓ CĂN CỨ]** là phân tích;
**[GIẢ ĐỊNH CẦN XÁC NHẬN]** là capacity/tham số chưa quyết định;
**[CHƯA THỂ KIỂM CHỨNG]** là thiếu môi trường hoặc thực nghiệm.
Test mới thiết kế = `Not tested`; lần chạy bị chặn = `Blocked`; chỉ `Pass/Fail`
khi đã thực thi và có actual/evidence. Viết tiếng Việt, giữ identifier chuyên môn.

## ROLE & OBJECTIVE

Đóng vai Principal Software Architect, Technical Producer và QA Lead để:

1. Đồng bộ chỉ dẫn với context, ghi mọi ngoại lệ và xung đột có nguồn.
2. Xuất hồ sơ kiến trúc/contracts, requirements/trace, kế hoạch Dev A/B, asset,
   test/risk/handover và checklist có bằng chứng.
3. Khi triển khai code, đi đúng feature Spec Kit: specify → clarify khi cần →
   plan → tasks → analyze → implement → converge. Tài liệu tổng thể không thay
   implementation plan đã review; không dựng gameplay chỉ để tick checklist.

## RÀNG BUỘC CỐT LÕI

### 1. Nền tảng, Actor và điều khiển

PC Windows x64 offline một máy, một bàn phím. Bao phủ 1 người + 1/2 bot; 2 người;
2 người + 1/2 bot. Không bốn người thật, gamepad, LAN hoặc online.

**Nguồn bàn phím duy nhất cho gameplay mục tiêu:** context **§2.3A KB-01**.
Không sao chép thành bảng độc lập hay thêm phím belt không có trong nguồn.
Foundation vẫn dùng KB-01 lịch sử tại GDD §9.3 và JSON generator hiện có;
đây là hai phiên bản thiết kế khác nhau, không phải hai bảng được phép tự sửa.
Migration cần diff action/schema, sinh binding và cập nhật controller/HUD/help/test
cùng lúc. Chưa migration thì không nói code đã theo context.

Input phải chốt cạnh qua zero/multiple simulation ticks, xóa held khi mất focus,
phân biệt Menu/Running/Results. Không suy chống ghosting từ WASD/Arrow Keys.
TC-16 kiểm input ứng dụng; TC-17 phải có người nhấn thật, model/kết nối bàn phím
và đủ 16 tổ hợp theo phiên bản KB được chọn; không suy di chuyển chéo từ giữ hai hướng.

### 2. Nhân sự, thời gian và scope

Dev A sở hữu Contracts/Simulation/combat/elements/config/persistence/economy;
Dev B sở hữu input/bot/Boss controller/presentation/UI/audio/QA integration.
Mỗi artifact chung có reviewer là developer còn lại; một agent không ký thay.

4 tuần/28 ngày lịch. **Giả định kế hoạch**: 5 ngày × 8h/người/tuần = 320 person-hours
nhóm; chưa có ngày bắt đầu, actual giờ hoặc cam kết 8h. Mỗi tuần dành 20–25%
capacity cho review/tích hợp/sửa lỗi/regression; dùng 25% để lập ledger:
60 h phát triển + 20h chất lượng/nhóm/tuần, tổng 240 h + 80 h. Không cộng lại chi phí
foundation/002 đã tiêu vào một ngân sách mới. Nếu chỉ có 4h/ngày, capacity nhóm
còn 160 h và phải re-estimate, không tự giữ toàn scope với nửa capacity.

**MoSCoW là đề xuất sản xuất, không phải cắt thiết kế context:**

| Mức | Phạm vi | Điều kiện |
| --- | --- | --- |
| Must mục tiêu MVP | Một Arena loop MAP-01 13×11; đủ cấu hình người/bot; movement/bomb/chain/damage/results/pause/replay; ma trận 4 nhóm phản ứng; 4 class/normalization/Ash Siphon; input latch; AI A*/forecast/witness; HUD/F1; SFX/Credits; test/build offline | Chỉ nghiệm thu với feature contracts/tests và evidence thật; không bỏ Must để vừa lịch |
| Should mục tiêu mở rộng | Campaign 5 tầng, Boss Heavy 3×3, 3 rune slots, stat pipeline và run decorators | Core gate đạt, encounter conflict được giải quyết, estimate vừa capacity còn lại trước freeze; nếu thiếu thì ghi chưa triển khai |
| Should đi kèm tiến trình | Profiles/auth, Score/Gold/Shard, shop/event/bounty/atomic save | Persistence/transaction phải đi cùng khi bật kinh tế; không bật cộng thưởng khi chưa durable commit |
| Could | Reactive cosmetics, procedural map đã validate, polish bổ sung | Sau Must/Should cần thiết, đủ license/tests, không lấy reserve hoặc thêm feature sau freeze |
| Won't | LAN/online/gamepad/bốn người thật, vô tận, physics engine quyết định core | Theo quyết định người dùng; không coi là Could |

Không cam kết toàn bộ context sẽ hoàn thành trong 4 tuần trước estimate và gate.
Nếu Must vượt capacity, báo delta/critical path và xin quyết định; không tự giảm Must.

## PHẦN 1: GAMEPLAY, THUẬT TOÁN VÀ THẨM ĐỊNH

### 1.1. Không gian, input và chuyển động

Context §1.3/2.3/9.1/11 là nguồn: MAP-01 **13×11**, gốc trên trái, y tăng xuống;
`WorldPos=(x+0.5,-y-0.5)`, inverse dùng floor; 1 tile = 1 world unit;
sprite gốc 16×16, PPU16, Point, Compression None.
Không cho đổi hướng giữa bước; buffer 6 tick, half-step snap, graceActorMask,
Boundary Overlap theo M thực; M=15 có cửa sổ 6..9. HP>1 có invulnerability35 tick.
Actor slide8 và bomb slide6 tick/ô là hai tham số khác nhau; skill khóa khi trượt
và chỉ dùng ở tâm ô. Giữ các điều kiện dừng/Zephyr miễn trượt trong context.

### 1.2. Ma trận nguyên tố và nguồn xuất hiện

Áp dụng context §2.4, không thay bằng damage đơn chiều:

| Tương tác | Hành vi cần đặc tả/test |
| --- | --- |
| Dầu + Lửa | BFS toàn vùng dầu liên thông, damage/phá thùng; lửa30 tick rồi khói180 tick |
| Nước + Lửa/Dầu | Dập lửa/rửa dầu tức thì và đẩy Actor/Bom 1 ô theo hướng, có collision rule |
| Nước + Điện | Flood fill nước liên thông, stun72 tick, giảm **50% ngòi còn lại** theo event, phá Aegis; không clamp10 hoặc chia đôi lặp mỗi tick |
| Nước + Băng; Lửa/Điện + Băng | Ice480 tick; Shatter 4 ô chéo damage1, tối đa1 damage/Actor/đợt, trả về nước |

Nguồn nguyên tố theo §2.4D: barrels đối xứng, vent600 tick/telegraph60, hành động
player/bomb. Tỷ lệ20/10/70 là định hướng trong nguồn, không giả thành tần suất đã đo.
Không phát sinh hazard ngẫu nhiên dưới chân không báo trước. CFG-02 là bảng context
§11.1; không trộn với CFG-01 lịch sử. Fuse chuẩn **120**, Aqua **135**, flame **30**.

### 1.3. Nhân vật và cân bằng

Tham chiếu đầy đủ passive/nhược điểm/unlock tại context §3.2; bảng dưới là baseline
đối chiếu, không thay nguồn cấu hình:

| Class | HP / Move / Range / Quota | Active / CD |
| --- | --- | --- |
| Ignis | 1 / 15 / 3 / 1 | Flame Burst bán kính1.5: đẩy1 ô + kích dầu; 960 tick/16s |
| Zephyr | 1 / 13 / 1 / 2 | Gale Force đẩy bom/nguyên tố3 ô; impact giảm30 nhưng sàn12 tick; 1080/18s |
| Terra | 1 + Khiên Lôi / 16 / 2 / 1 | Lightning Rod240 tick chặn blast/truyền điện, đi xuyên giảm tốc50%; CD1440/24s |
| Aqua | 1 / 15 / 2 / 2 | Cryo Pulse2 ô, freeze fuse+120 một lần/bom; 1200/20s |

Ash Siphon cho mỗi crate bị bom người chơi phá: refund60 tick, không âm/không đếm
trùng. Terra shield recharge1500; khi vỡ move15. Chuẩn PvP mở đủ class và
`pvpNormalizeStats=true`; runes chỉ PvE hoặc custom `allowRunesInPvP=true`.
Không gọi bốn class có toàn bộ chỉ số giống nhau; HP bằng nhau vẫn có passive khác.

### 1.4. Influence Map, A* và temporal safety

Context §5: **D∈[0,1000]**, bất lợi150, vent warning800, smoke350; giữ công thức
phụ thuộc fuse/chain và overlay màu/đường A*. Với cost không âm:
`c(u,v)=1+αD(v)`, `g(v)=g(u)+c(u,v)`, `f=g+h`, α≥0, Manhattan cho cạnh4 hướng
chi phí≥1. Bất đẳng thức `h(u)≤c(u,v)+h(v)` là suy luận trên mô hình này;
không áp nguyên xi khi slide/teleport tạo cạnh dài rẻ. Ô tử địa phải bị hard-block
bằng forecast thời gian; penalty 1000 vẫn hữu hạn, không tự bảo đảm tránh ô.

Smoke: bot không đọc fuse bom bị che, trừ Memory Latch khi đã kề≤1 ô **trước khi
khói xuất hiện**; gán350 và Cautious Probe. Không thay bằng “tầm nhìn luôn1 ô”.
Controller nhận perception đã lọc; oracle đầy đủ chỉ dùng QA, không cho bot đọc lén.

`T_escape + T_margin < T_available` chỉ là kiểm deadline sơ bộ, không đủ chứng minh
an toàn. Tìm witness theo `(cell,t,pose,grace,slide,status)` với wait, occupancy
giữa bước, toàn khoảng lửa, chain/overload/vent/rod/cryo, cùng luật combat và horizon.
Không có witness hoặc không biết hazard bị che thì từ chối đặt; không khẳng định
bất tử trước thay đổi chưa quan sát. Margin phải được quyết định trong feature;
context chưa quy định18 tick, không tự biến giá trị đó thành CFG-02.

### 1.5. Tiến trình và nội dung mở rộng

Giữ toàn bộ thiết kế context §6–10 trong backlog có điều kiện: Score khác Gold và
Shard; công thức reward không tự bổ sung hệ số còn thiếu; matchInstanceId settlement
một lần/processed50; bounty lặp+1 Shard sau Stage5; cosmetics không đổi combat;
shop6 bước idempotency→duplicate→balance→staged→disk→commit/rollback.
3 **rune loadout slots** không phải túi3 potion; temporary items có thời hạn/cap
theo §8.2; stat clamps11..16/1..5/1..3/1..3 theo §8.3; run decorators theo §8.4.
Campaign Stage1..5 theo §9.3, Boss §9.4 có **2 phase tại50%**, Heavy nghiền Ice về
Water, phase1 giáp nhận Ignite/Overload/Shatter; phase2 move13/fuse90. Không thêm
phase25%/tự hủy/lava. Auth/schema3/atomic3 bước theo §10; HMAC không bảo đảm chống
người kiểm soát binary/key offline, cần threat/crash model và test recovery.

## PHẦN 2: REQUIREMENTS, ID VÀ DONE

Giữ FR/NFR/TR/AST/TC/RISK đã có. Đọc GDD/specs trước cấp ID; không đổi nghĩa TC-29–44
đang dùng cho foundation/002 thành TC cùng số trong context. Trích nguồn bằng
namespace **CTX27/TC-xx**; các requirement mở rộng dùng **CTX27/R-xx** ở hồ sơ
thực thi cho tới khi có feature spec cấp ID canonical. Mỗi requirement có nguồn,
precondition, observable result/state, priority, owner/reviewer, dependency,
acceptance, task, TC, actual/evidence. Không coi danh mục context TC-01..40 là
40 tests đã mô tả đủ hoặc đã chạy.

DoD: đúng spec/contracts; compile/tests/build liên quan đạt; evidence có config/
revision/môi trường; review developer khác; docs/trace cập nhật; regression đạt;
không Critical/Blocker. GC target đo riêng **StepRound** đã warm-up với tải và
buffers hữu hạn; không đổi thành lời hứa toàn ứng dụng0 B không đo.

## PHẦN 3: KIẾN TRÚC VÀ HỢP ĐỒNG

5 tầng Contracts, Simulation, Controllers, Presentation, Bootstrap. Import DAG:
Simulation→Contracts; Controllers/Presentation→Contracts; Bootstrap compose các
tầng. Nếu code thực có view/controller→Simulation, ghi deviation/migration;
không vẽ diagram như thể đã sửa. Phân biệt import graph và runtime dataflow.
Contracts/Simulation C# thuần `noEngineReferences:true`. State thuộc Simulation;
controller gửi intent, view đọc snapshot, không sửa world.

**StepRound10 bước**, theo context §11.2:
1. Expire buffs/smoke/elements/vents và tính stats.
2. Consume human/AI intents có perception filtering.
3. Resolve placement/skills/grace theo ActorId.
4. Movement/slide/buffer/grace release.
5. Snapshot obstacles đầu blast batch.
6. Fuse/element reactions/visited-bomb BFS và quota return.
7. Crate/barrel destruction, drops, Ash Siphon.
8. Item pickup.
9. Batch combat damage/shields/invulnerability/overlap.
10. Timer/settlement; damage trước timeout10800.

Contract catalog phải có port/file, owner/caller, units, input/output, pre/post,
ownership/lifetime snapshot/span, invalid/capacity behavior, main-thread/reentry,
reset và migration. Bao phủ input/tick, ValidateMatch/Start/Step, snapshot/events,
forecast/witness và persistence/shop khi kích hoạt. Không coi pseudo-code context
là API đã compile; không dùng static scratch chung cho nested explosions gây ghi đè.

Patterns: Command cho input; Strategy cho bot; state/HSM cho lifecycle/Boss;
Decorator NonAlloc cho run variants; pooling cho buffer/entity có capacity.
Từng pattern có vấn đề/giải pháp/tradeoff và trạng thái Design/Implemented/Tested.
Không thêm SuddenDeath, phase Boss hoặc thread input không có trong context.

## PHẦN 4: ASSET REGISTER VÀ LICENSE

16×16/PPU16/Point/None theo context; không cho32px/PPU16 làm mặc định không lý do.
Giữ AST-01..06; mở rộng VFX trong AST-03 với nguồn/file/hash/version/tác giả/license/
attribution/import/frame/pivot/fps, owner/fallback/status/evidence.
`tools/pixelfx` dùng candidates `explosions/barrel-explosion`, `ice/frost-nova`,
`lightning/chain-lightning`, `holy/divine-shield`. Kiểm LICENSE/NOTICE từng file;
font gallery không tự thuộc MIT. Export sheet không chứng minh Unity compatible
hay integrated. CREDITS chỉ ghi tài nguyên/tool thực có và tách planned candidates.
Kiểm dependency có thể tái tạo từ clean clone; thư mục local không phải submodule
portable nếu chưa có gitlink/.gitmodules được track.

## PHẦN 5: KẾ HOẠCH DEV A/B VÀ QUALITY GATES

Lập ledger4 tuần/20 ngày làm việc trong28 ngày lịch; nghỉ cuối tuần được ghi rõ,
ngày bắt đầu/giờ thật còn thiếu. Task có ID duy nhất/file/owner/reviewer/input/
output/dependency/estimate/actual/acceptance/TC. D1..D20 là thứ tự ngày làm việc,
không phải ngày lịch hoặc thứ trong tuần đã biết.

| Mốc | Đầu ra mục tiêu | Gate |
| --- | --- | --- |
| M1/Tuần1 | Contract/config/map/input/clock, basic movement/bomb/chain/view | Compile/build smoke, input integration và review; có lỗi/thiếu Editor thì Blocked |
| M2/Tuần2 | Elements, class/skills/Ash, bot/perception/forecast/F1 | TC nguyên tố/anti-abuse/safety; đủ cấu hình2 người+2 bot; không chỉ1 người+1bot |
| M3/Tuần3 | Hoàn thiện MVP, UI/audio/lifecycle/regression; Should chỉ nếu trigger đạt | Alpha đúng scope; cập nhật actual/re-estimate; chưa đủ gate không gọi Alpha đạt |
| M4/Tuần4 | Freeze D16, profiling/hardware/offline/build/report/video | Không thêm atomic save hay tính năng mới D17 sau freeze; sửa lỗi có regression |

Tối thiểu20–25% reserve **từng tuần**. Tạo tính năng mới, thiết kế test và xây
fixture là công việc phát triển; reserve dành review/chạy tích hợp/sửa/regression.
Không nhét feature vào “ngày dự phòng”. Should/Could có effort bổ sung và điều
kiện dừng; chậm Must cần quyết định scope/deadline, không giả khả thi tuyệt đối.

## PHẦN 6: QA, TRACE, RISK VÀ BÀN GIAO

Trace hai chiều: requirement→decision/module→task/owner→TC→actual/evidence→report.
Test logic cần fixture expected độc lập: fuse boundary, batch/cycle/quota, overlap,
timeout10800, reset20 lần, input30/60/120Hz, barrels/vents,4 reactions, class guards,
forecast/witness/no-path/smoke leak. Persistence/shop/bounty chỉ nghiệm thu khi bật.

CTX27/TC-36:6000 tick StepRound có tải và profiler0 B sau warm-up; ghi CPU/GPU/RAM,
OS/Editor/backend/resolution/seed/sample. 60FPS là target cần máy tham chiếu và đo,
không lấy0 GC làm bằng chứng60FPS. TC-17 physical tách synthetic input.
Lưu lệnh, exit code, timestamp, revision/config hashes, expected/actual/log; không
ghi path cá nhân hoặc secrets trong report. Risk reuse RISK-01..08, ghi trigger/
owner/mitigation/remaining; thêm subcase có namespace thay đổi nghĩa ID cũ.

Release: clean Windows build, máy không có Unity/offline, đủ cấu hình, license/
Credits, review Dev A/B, no Critical/Blocker; source/build/demo/report Word/PDF
khi thực sự được yêu cầu tạo artifact. Báo cáo Markdown không giả là đã xuất DOCX.

## PHẦN 7: CHECKLIST KIỂM TOÁN

Mỗi C có **hai cột**: tài liệu/thiết kế và code/runtime; trạng thái Pass/Fail/
Not verified/Blocked, link evidence và hành động còn lại. Không tick toàn bộ từ
việc tạo file. Giữ18 điểm để so sánh với v3.0:

- [ ] C-01: Scope offline/2 người/2 bot/4 Actor và mọi ngoại lệ context đã ghi.
- [ ] C-02: KB-01 một nguồn mỗi phiên bản; migration code/HUD/help/test rõ.
- [ ] C-03: Ghosting disclaimer và physical test riêng.
- [ ] C-04: MoSCoW/capacity/triggers rõ; không tự cắt Must hoặc bỏ phần context.
- [ ] C-05:4 nhóm phản ứng, barrel/vent và anti-stacking đúng nguồn.
- [ ] C-06:4 class/passive/skill/guards/CD16–24s/Ash đúng context.
- [ ] C-07: PvP normalized/zero-gate; rune/custom policy.
- [ ] C-08: A* danger0..1000, accumulated cost, heuristic assumptions/hard exclusions.
- [ ] C-09: Witness temporal với movement/chain/status/horizon; reject khi thiếu.
- [ ] C-10: Smoke350/Memory Latch/Cautious Probe không rò fuse.
- [ ] C-11:5 tầng, import DAG và runtime flow tách bạch; đủ12 module context.
- [ ] C-12: Pure C# core/noEngineReferences và kiểm tra thật.
- [ ] C-13: StepRound10 bước/Zero-GC được đo đúng phạm vi.
- [ ] C-14: Patterns có lý do/tradeoff và trạng thái thực.
- [ ] C-15:4 tuần28 ngày/20 ngày giả định; reserve20–25% mỗi tuần và actual.
- [ ] C-16: Task/file ownership/reviewer/dependency/critical path/capacity rõ.
- [ ] C-17: Asset/license/Credits/PixelFX reproducibility và compatibility evidence.
- [ ] C-18: Trace đủ requirements/core/meta/campaign→TC→evidence, không đụng ID.

## PHẦN 8: ĐẦU RA VÀ THỰC THI

1. Kiểm kê repo/source/toolchain và đưa kế hoạch file sửa/tạo trước mutations.
2. Sửa prompt cho khớp context kèm bảng before/after/ngoại lệ; giữ context gốc.
3. Xuất báo cáo cấu trúc, hồ sơ kiến trúc/12module/contracts, MoSCoW/ledger/tasks,
   acceptance/trace, asset/Credits/risk và checklist C-01..18 có trạng thái thật.
4. Chạy kiểm tra phù hợp; log raw ở artifacts/ (ignored), đưa kết quả cần review
   vào docs. Test mới không có actual phải Not tested.
5. Tách hoàn thành hồ sơ khỏi hoàn thành game; nêu phần chưa thực hiện và blocker
   cụ thể. Khi cần code feature, làm đủ Spec Kit/readiness/contracts trước.
6. Không tự đổi baseline engine/project hay tham số gameplay ngoài context; ghi
   proposal/impact và chỉ hỏi quyết định còn thiếu chặn bước tiếp theo.

Hồ sơ thực thi phiên2026-11-13: [audit/checklist](../docs/reports/master-prompt-v3-audit.md),
[kế hoạch/kiến trúc](../docs/plans/master-prompt-v3-execution.md),
[acceptance/trace](../docs/qa/game-context-v27-acceptance.md),
[asset register](../docs/assets/asset-register.md),
[cấu trúc repo](../docs/repository-structure.md).
