# Acceptance và truy vết Game_context v2.7

Ngày 2026-11-13. Đây là **thiết kế test**, không phải implementation/test result.
Tất cả QA-Qxx dưới đây có actual **chưa chạy game**, status **Not tested**,
evidence runtime **chưa có**. Check tài liệu/map/static trong
[audit](../reports/master-prompt-v3-audit.md) không đổi những trạng thái này.
Owner A/B và reviewer đối ứng là phân công dự kiến, chưa phải phê duyệt.

Namespace CTX27/R và QA-Q là nhãn local của báo cáo, không cấp đè FR/TC canonical.
GDD có FR01..16/TC01..28; foundation FR17..20/TC29..36; 002 FR21..23/TC37..44.
Context TC29..40 mang nghĩa khác, luôn viết CTX27/TC-xx. Khi tạo feature mới phải
scan lại ID cả repo rồi cấp canonical, giữ liên kết nguồn này.

## Requirement → module → task → test

Priority M=Must MVP đề xuất; S=Should conditional; C=Could. Precondition chung:
đúng version config/KB/map đã freeze trong feature, mode và actor hợp lệ; thay đổi
state chỉ qua Simulation. Source Game_context.md trừ ngoại lệ user đã ghi trong prompt.
Task Axx/Bxx định nghĩa tại [plan](../plans/master-prompt-v3-execution.md).
R-xx là cách viết gọn của CTX27/R-xx; Qxx là cách viết gọn của QA-Qxx.

| Requirement / nguồn | Kết quả quan sát được và acceptance | Priority / owner-reviewer | Module → task | QA / source TC |
| --- | --- | --- | --- | --- |
| CTX27/R-01 §1/2; user | Năm cấu hình 1P+1/2B, 2P+0/1/2B; từ chối 3 người/3 bot/tổng>4 trước mutate | M A/B | Validation/input → A01/A02, B02/B10 | Q02/Q13; TC-01 canonical |
| R-02 §1.3/9.1 | Grid13×11 đúng ASCII/spawn/U/O/W/V; 143 tâm ô roundtrip; Up giảm y | M A/B | Map/view → A02, B04 | Q01; TC-10/19 canonical |
| R-03 §2.3A/4.3 | Một KB; input30/60/120Hz không mất/lặp cạnh qua0/3 tick; focus clear/context lock | M B/A | Controllers/tick → B02/B03 | Q02/Q03; CTX27/TC-29 |
| R-04 §2.3B | Giữ hướng giữa bước, buffer6 tick; biên half-step7/8 với M15 chọn origin/dest đúng | M A/B | Movement → A03 | Q04; TC-02/03 canonical |
| R-05 §2.3C/D | Grace cho mọi Actor overlap, rời không tái vào; overlap6..9; invulnerability35 khi HP>1 | M A/B | State/collision → A03/A05 | Q05; CTX27/TC-03b |
| R-06 §2.2/11 | Fuse120/Aqua135, flame30; mỗi bom nổ/trả quota một lần; obstacle snapshot theo batch | M A/B | Combat → A04/A05 | Q06; CTX27/TC-06b/06c |
| R-07 §2.2/11.2 | Damage trước timeout10800; loại đồng thời hòa; replay/pause không stale settlement | M A/B | Lifecycle → A05/A12, B05 | Q06/Q11; CTX27/TC-07b |
| R-08 §2.4B | Bốn nhóm phản ứng có damage/state/timer/push/stun/fuse/shield đúng nguồn, không double damage | M A/B | Elements → A06/A07 | Q07; CTX27/TC-31..34 |
| R-09 §2.3E/2.4D | Actor slide8/bomb6; dừng khi collision, không cast skill; barrel5 ô; vent600/telegraph60 | M A/B | Terrain → A07 | Q08; nguồn chưa cấp TC riêng đầy đủ |
| R-10 §3.2 | Bốn class đúng stats/passives/CD/guards; PvP mở đủ; Ash mỗi crate60 một lần | M A/B | Characters → A08/A09 | Q09; CTX27/TC-38..40 |
| R-11 §2.1/3.2/8.3 | PvP normalized, rune tắt trừ custom allow; không đưa upgrade PvE vào chuẩn PvP | M A/B | Match/stats → A09, B11 | Q09/Q15 |
| R-12 §5.1 | D0..1000, mức150/350/800; A* cost tích lũy và heuristic phù hợp topology | M B/A | AI → B06/B07 | Q10 |
| R-13 §5.2 | Smoke che fuse trừ pre-latch; Cautious Probe/D350; không rò thông tin bom giấu | M B/A | Perception → B06/B09 | Q10; CTX27/TC-37 |
| R-14 §1.1/5 + safety contract | Chỉ đặt bom khi witness hợp lệ với delay/occupancy/chain/overload/cryo/slide/wait/horizon | M B/A | Forecast/bot → B08/B09, A13 | Q10; TC-12..15 canonical |
| R-15 §4/11.2 | Pure core,10 bước, một owner, read-only snapshots,0 B sau warm-up 6000 tick có tải | M A/B | Contracts/core → A01/A10/A11/A15 | Q11/Q12; CTX27/TC-36 |
| R-16 §4.2/5.3 | F1 heatmap0..1000/smoke350 và path; HUD class/CD/time/quota; help từ KB | M B/A | Presentation → B10/B11/B13 | Q13 |
| R-17 §1/4/12 + GDD FR12/13 | Windows offline đủ scene/audio/help/Credits;16 tổ hợp physical có actual; không critical | M B/A | Build/QA → A14/A18, B12/B14/B18 | Q13/Q14/Q18; TC-17/26 canonical |
| R-18 §6 | Score/Gold/Shard tách biệt, caps và hệ số rõ; settlement một lần/match, processed50 | S A/B | Economy → gói mở rộng60 h | Q16 |
| R-19 §6.2C/7 | Bounty sau Stage5 lặp+1 Shard; cosmetic không đổi combat; shop6 bước rollback/idempotence | S; cosmetics C A/B | Bounty/shop/UI → gói60 h/24 h | Q16/Q18 |
| R-20 §8.1/8.3 | Rune tổng cost≤3 slot, cost1/2, stats clamp; khác potion inventory | S A/B | Loadout → gói84 h | Q15; CTX27/TC-35 |
| R-21 §8.2/8.4 | Temporary items đúng cap/duration; Cross/Knockback/Dual deterministic và NonAlloc | S A/B | Items/run → gói84 h | Q15/Q12 |
| R-22 §9.2/9.3 | Stage1..5 và generator validate; Stage4 có3 bot là conflict chưa được giải quyết | S; procgen C A/B | Stage/map → gói84 h/24 h | Q17 |
| R-23 §9.4 | Boss Heavy3×3, hai phase50%, giáp/ice crush/speed/fuse đúng; cần chốt Actor cap | S B/A | Boss → gói84 h | Q17 |
| R-24 §10 | Hai profile độc lập, schema3, integrity/recovery/atomic commit; save lỗi không cộng reward | S A/B | Profiles/persistence → gói60 h | Q16; CTX27/TC-30 |

Mỗi requirement có trạng thái source hiện tại và evidence chung ở audit §3/5;
không coi bảng này là implementation. Extension tasks chưa cấp vào 20 ngày: khi trigger
đạt phải tạo task/feature cụ thể trước khi nhận coverage implementation. Không
khẳng định trace 100% tới code đã chạy cho 24 requirements; bảng là coverage thiết kế.

## Thiết kế quy trình test có oracle

Status chung **Not tested**, actual/evidence **chưa có**. Fixture/version/seed và
expected cần đóng vào feature trước implementation. Không tạo expected bằng cùng
helper combat/forecast đang được kiểm. Q14 cần người thật; các test khác synthetic
không thể thay nó. Mọi Q đều phải ghi environment/revision/config/command/log.

| QA / level / owner | Preconditions/data → steps | Expected và biên kiểm |
| --- | --- | --- |
| QA-Q01 unit+EditMode / A | Nạp ASCII context §9.1, map 13×11, gốc trên trái; đổi 143 tâm ô ra world và ngược; thử Up, row/spawn sai | Symbols/spawns/U/O/W/V khớp; rotate180 không khác; 143 roundtrip đúng; invalid báo lỗi. Không ép mirrorX/Y trái nguồn |
| Q02 integration / B | KB §2.3A; chuyển Menu/Running/Results; inject action của hai slot và 16 tổ hợp synthetic | Routing đúng KB; Enter chỉ dùng menu; không tự thêm belt key; hai slot độc lập. Synthetic không xác minh hardware |
| Q03 unit+PlayMode / B | Render 30/60/120Hz; một frame có 0 hoặc 3 tick; press-release-press; mất focus lúc held | Không tick thì giữ cạnh; ba tick chỉ giao cạnh một lần, giữ held cả ba; giữ order; focus clear/pause; resume tường minh; overflow báo lỗi |
| Q04 unit / A | M=15, progress0/1/7/8/14; input trong 6 tick cuối; đổi hướng giữa bước | Đặt bom đúng origin nửa đầu hoặc đích nửa sau; không đổi hướng giữa bước; không mất/lặp press; kiểm quota/block |
| Q05 unit / A | Hai Actor overlap ô bom; M=15 tại progress5/6/9/10; HP=2 | Cả hai rời được, bit clear sau rời, không tái vào; nhận damage từ đúng ô overlap; tối đa một hit/đợt và invulnerability35 tick |
| Q06 unit+integration / A | Fuse1/120/135; cycle hai bom; crate chắn; đảo thứ tự bom; round10799→10800 | Mỗi bom nổ/trả quota một lần; obstacle snapshot không đổi theo thứ tự; flame30; sát thương trước kết quả/timeout; loại đồng thời xử hòa |
| Q07 unit / A | Sáu ô dầu nối nhau; cleanse dầu/lửa; bom trên nước còn80 tick và Actor có shield; ice2×2 | BFS dầu cùng tick; flame30 rồi smoke180; cleanse/push1 ô đúng collision; overload80→40 một event; stun72/phá shield; Shatter tối đa1 damage/Actor và trả nước |
| Q08 unit+PlayMode / A | Actor/bom vào ice; va wall/crate/bomb/Actor; vent tại599/600, warning từ540 | Actor8 và bom6 tick/ô; không đổi hướng/skill khi trượt; dừng đúng luật; barrel5 ô có bounds; vent báo trước60 tick; không RNG bất ngờ |
| Q09 unit+PlayMode / A | Bốn class §3.2; cast ở tâm/giữa bước/trượt; Zephyr đẩy bom fuse10; hai Aqua tác động một bom; phá3 crate | Stats/passives/CD16/18/24/20s đúng; sàn fuse12; cryo chỉ cộng120 một lần; refund180 không âm; chuẩn PvP không rune, custom theo flag |
| Q10 unit+integration / B | Route oracle có danger theo thời gian; chain/overload/slide/grace/wait; hidden fuse với/không pre-latch | A* tối ưu theo cost mô hình; witness hợp lệ từng cạnh/horizon hoặc reject; không sửa world thật; không rò hidden fuse; hazard đã biết phải được tránh |
| Q11 unit+PlayMode / A | Trace10 bước; pause5s; reset20 lần; đọc snapshot giữa các tick; config sai | Order đúng §11.2; pause thêm0 tick; không stale held/bomb/timer/listener/reward; read không mutate; invalid không để state khởi tạo dở |
| Q12 profiler / A | Ghi Editor/backend/máy/seed/tải; warm-up rồi chạy6000 StepRound có bom/reaction/bot | Đo0 B trong scope StepRound; tách GUI allocation; FPS có sample/ngưỡng máy riêng; overflow không resize ngầm |
| Q13 PlayMode+standalone / B | Năm cấu hình Actor; build có startup scene; HUD/F1/path/help/SFX; máy không Editor và ngắt mạng | Chơi đủ hiệp/kết quả/pause/replay; heatmap0..1000 và smoke350; scene/audio/help đầy đủ; chạy offline |
| Q14 physical / B | Ghi model/layout/kết nối/OS/API; 16 tổ hợp bên dưới; đổi thứ tự nhấn/nhả, lặp3 lần | Ghi từng phím nhận/mất/stuck và actual; không bảo đảm mọi bàn phím; không bắt game đi chéo; thiếu người/thiết bị thì lần chạy Blocked |
| Q15 unit+UI / A | Should được bật; trang bị2+2 slot hoặc1+2; haste900/shield1200; fixtures Cross/Knockback/Dual | Rune cost tổng≤3, clamps đúng §8.3; cap/refresh tạm thời đúng; decorator deterministic/NonAlloc; custom policy rõ |
| Q16 unit+disk faults / A | Should bật; hai profile; duplicate receipt; thiếu balance; crash trước/sau tmp/bak/replace; tamper | Không double reward/âm tiền; commit hoặc rollback bền vững; recovery/schema đúng; Score khác currency; bounty sau Stage5 lặp+1; không gọi HMAC là chống gian lận tuyệt đối |
| Q17 integration / B | Should bật; đã quyết định encounter Stage4 và Actor cap cho Boss; Boss8HP,3×3,ice/armor | Hai phase tại50%; giáp nhận3 nguồn; nghiền ice→water; phase2 move13/fuse90; không thêm phase25%; progression đúng và không vượt cap |
| Q18 assets+packaging / B | Manifest file/hash/license/import; SFX/glyph tiếng Việt; optional cosmetics; clean clone | Credits khớp file; PixelFX tái tạo được; không đóng gói font gallery quyền riêng; cosmetic không đổi stats/hitbox; đủ provenance |

## Gate và cập nhật bằng chứng

M1: Q01..06 cơ bản, Q11, Q13 build smoke và review. M2: Q07..10, bốn class,
đủ cấu hình Actor. M3: mọi Must, Q11..13, UI/audio. M4: regression Must,
Q12/Q14/Q18, offline và máy sạch. Q15..17 chỉ bắt buộc khi kích hoạt gói tương
ứng; không ghi Pass chỉ vì chưa kích hoạt.

Khi chạy, tạo record gồm QA-ID/canonical TC, build revision/config SHA, hardware,
steps/command, expected/actual, status, log path, defect và reviewer. Giữ lịch sử
Fail và liên kết retest; không ghi đè thành Pass khi thiếu bằng chứng. Không gắn
TC foundation thành evidence cho core src; static check chỉ kiểm scope foundation.

## NFR/TR giữ ID và phiên bản nguồn

| ID | Nguồn/target và cách đo | Task / QA / trạng thái |
| --- | --- | --- |
| NFR-01 | GDD đề xuất p95≤20ms tại720p/10phút; context target60FPS và StepRound0 B. Hai target khác nhau, không suy một từ target kia; cần máy/ngưỡng được chốt | A11/A15/A16, Q12; Not tested |
| NFR-02 | GDD đề xuất cold start≤10s qua5 lần, soak30phút và20 replay; ghi build/máy/stopwatch/log | A12/A18, Q11/Q13; Not tested |
| NFR-03 | Menu bàn phím, chữ≥18px tại720p, dấu không cắt;5 người mới,4/5 hoàn thành tác vụ là giả thuyết GDD; nhận slot ngoài màu | B11/B13, Q13/Q18; Not tested |
| NFR-04 | Offline/clear-held/physical keyboard; yêu cầu GDD không cần account khác thiết kế local profile context. Hồ sơ core chưa bật profile; nếu bật thì local, không mạng | B02/B14/B18, Q03/Q13/Q14; Not tested |
| NFR-05 | Trace Must, build clean clone, DAG, reviewer khác tác giả và evidence theo version | A01/A19/B20, Q11/Q13/Q18 và audit; runtime/review còn thiếu |
| TR-01 | Version theo từng project, không lấy2022/URP của context ghi đè baseline | A01/B01, Q13; foundation thiếu patch |
| TR-02 | Windows x64 offline, bàn phím,2 người+2 bot theo user | R01, Q02/Q13/Q14 |
| TR-03 | Core C# độc lập Unity; source asmdef chỉ là bằng chứng tĩnh | A01/A11, Q11/Q12; compile chưa verified |
| TR-04 | Không dịch vụ/middleware trả phí theo baseline foundation | B12, Q18; dependency/license audit trước build |

## Ma trận16 tổ hợp cho QA-Q14 / TC-17

Tham chiếu action sang phím bằng KB-01 phiên bản feature đã chọn; không chép thêm
bảng key. UL/UR/DL/DR là cặp hướng giữ đồng thời Up+Left/Up+Right/Down+Left/
Down+Right; đó là kích thích input, không yêu cầu nhân vật di chuyển chéo.

| Nhóm P1 | P2 UL | P2 UR | P2 DL | P2 DR |
| --- | --- | --- | --- | --- |
| P1 UL | H01 | H02 | H03 | H04 |
| P1 UR | H05 | H06 | H07 | H08 |
| P1 DL | H09 | H10 | H11 | H12 |
| P1 DR | H13 | H14 | H15 | H16 |

Mỗi ô giữ hai hướng của mỗi người cùng action đặt bom của cả hai:6 phím.
Chạy thêm biến thể cộng action skill của cả hai:8 phím nếu KB/thiết bị hỗ trợ.
Với mỗi ô/biến thể: P1 nhấn trước rồi P2; đảo thứ tự; đổi thứ tự nhả; lặp3 lần.
Ghi model/kết nối/layout/API, expected phím theo KB, actual nhận/mất/stuck,
log hoặc video và kết quả từng lần. Mọi H01..H16 hiện **Not tested**; chưa người
nhấn/thiết bị thì không có physical Pass. NFR-04 chỉ nghiệm thu theo tập tổ hợp
và model được chọn, không đại diện tất cả bàn phím.
