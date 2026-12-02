# Áp dụng tài liệu tham khảo vào Alche-Boom

## Phạm vi bản ghi và trạng thái đóng gói 2026-11-07

Đây là bản thẩm định nguồn v2.5 theo baseline lịch sử của foundation 001, không
phải đánh giá project `src/` hoặc thay thế thiết kế mục tiêu Game_context v2.7 và
GDD DOCX 2.7.1 đã được người dùng chọn. Các kết luận giới hạn thiết bị, bốn tuần,
map và scope bên dưới chỉ có ý nghĩa trong baseline/nguồn được ghi tại thời điểm đó.
Ngân sách đề xuất chưa được đo hoặc phê duyệt lại cho mục tiêu sản phẩm mới.

Feature 002 hiện có spec nháp và checklist; plan thực thi, contract, tasks,
analysis và runtime evidence chưa hoàn thành. Báo cáo này cung cấp đầu vào cho
bước lập kế hoạch sau, không chứng minh các artifact hoặc chức năng ấy đã có.

Ngày 2026-10-29. Phạm vi: thẩm định, bổ sung thiết kế/contract/acceptance và kế hoạch;
không triển khai gameplay. `References/`, trạng thái Git của chúng và `.gitignore`
giữ nguyên. Tài liệu mới là **nguồn ý tưởng**, không thay quyền quyết định của user.

## 1. Nguồn, trạng thái và kết luận

Đã đọc AGENTS, [master prompt](../References/Alche-Boom_Master_Prompt_v2.md),
[GDD v1.0](../References/Alche-Boom_GDD_v1.0.md),
nguồn tham khảo v2.5 tại `References/Tài liệu chưa có tiêu đề.md`, constitution
draft, baseline/setup/workflow, toàn bộ artifact foundation và source/runtime/tests
liên quan. Rubric môn học, actual giờ Dev A/B, model bàn phím, Unity runtime evidence
và review chéo vẫn chưa có. Không đọc/đánh giá lại bố cục DOCX trong nhiệm vụ Markdown.

Giữ Unity 6000.3.27f1, C#/Built-In 2D/Windows x64; tối đa hai người, hai bot,
bốn Actor; offline/một Keyboard; bốn tuần và 20–25% reserve. Tái kiểm inventory:
Hub vẫn chỉ đăng ký Editor 2022.3.13f1; không mở project bằng Editor đó.
Foundation là diagnostic, chưa WorldState/StepRound/combat/AI/persistence.

| Nhãn trong nguồn | Đối chiếu | Cách dùng tại đồ án |
| --- | --- | --- |
| “Chính thức”, “hoàn chỉnh cao nhất”, phần II yêu cầu làm README | Không có quyết định nhóm/rubric hoặc bằng chứng tương ứng; còn mâu thuẫn nội bộ | Không ghi đè README; giữ nguồn nguyên bản, dùng báo cáo này |
| “Đã chốt DEC-03” cho Unity 2022/URP | Trái quyết định trực tiếp Unity 6.3/Built-In | Không áp dụng; xem technical-baseline |
| “Đã có trong GDD v1.0” | Chỉ một phần tương đồng; GDD bản thân vẫn đề xuất | Truy về đúng mục GDD, không nâng thành luật đã duyệt |
| “Bản vá đã xác minh logic” | Không kèm source/test/build; một số thay đổi luật và map còn sai so với mô tả | Phân biệt review suy luận, model check và test runtime |
| “Đã kiểm chứng học thuật” cho F1 overlay | Không có nghiên cứu/nguồn dẫn chứng trong mục đó | Ý tưởng hỗ trợ quan sát; không chứng minh thuật toán đúng/an toàn |
| “Giả định cần playtest”, zero-upgrade clear/ROI | Chưa có phiên chơi, asset/map/gameplay | Giữ hypothesis, không cam kết khả năng vượt màn/cân bằng |

Nguồn GDD cũng có ghi nhận lịch sử “chưa có engine”; trạng thái hiện tại phải đọc
theo foundation/baseline mới hơn. Constitution không được ratify qua việc đọc nguồn.

## 2. Bảng đối chiếu và hướng xử lý

Nhãn: **Áp dụng** = chọn cho tài liệu/thiết kế trong phạm vi; **Khảo sát** = cần
spike có evidence trước quyết định; **Mở rộng** = chờ scope/feature riêng;
**Không phù hợp** = trái baseline trực tiếp. Effort là person-hours đề xuất,
không actual; phần deferred chưa cấp giờ vào lịch. FR/TC cũ giữ nguyên ý nghĩa.

| Nội dung | Mục nguồn v2.5 | Baseline/code hiện tại | Khác biệt | Lợi ích | Effort/rủi ro | Hướng xử lý | Artifact/FR/TC |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Editor/render/target | Đầu trang, §1.3 | ProjectVersion 6000.3.27f1, Built-In; Input System | 2022/URP; header 2D Core nhưng thân URP | Chuẩn hóa stack | Migration không cần thiết | **Không phù hợp**, giữ baseline | technical-baseline; TR-01/02; FR-17 |
| Player/device/timebox | Header, §1.2/12.1 | ≤2 người +≤2 bot, ≤4 Actor; 4 tuần | 1–4 người/gamepad; 4 sprint ×3 tuần =12 tuần; Stage 4 có 3 bot | Nhận diện scope creep | Vượt ràng buộc cứng | **Không phù hợp**; không coi là fallback | Master prompt; FR-01; TC-01/17 |
| Contracts và module | §4.1/4.2 | 5 runtime asmdef; Simulation chỉ Contracts; Bootstrap compose | 12 hệ thống gồm shop/boss; sơ đồ trộn import và runtime | Ownership rõ | Review 1h trong 002; cycle nếu UI↔Bootstrap là import | **Áp dụng** ranh giới; không tạo 12 service rỗng | CR-API-01/02; FR-20; TC-29/28 |
| Input latch | §4.3 | SharedKeyboardInput có callbacks, HashSet pressed/released; ReadInputs drain | Snippet legacy GetKeyDown, chữ ký InputFrame khác | Không mất cạnh do caller drain sai nhịp | 002 tổng 14h +4h reserve; migration consumer | **Áp dụng** nguyên tắc; thay API minh họa bằng thiết kế Input System | 002; FR-21/22; TC-37–40 |
| Render/simulation tách nhịp | §1.3/4.3 | FoundationSession.Update commit mỗi render; SampleTick diagnostic | Chưa scheduler/StepRound; không là defect gameplay đã xảy ra | Chuẩn bị clock/input boundary | Catch-up, backlog và input epoch | **Áp dụng** thiết kế clock/handoff, không đổi CFG-01 | 002; FR-21/23; TC-37/38/41–44 |
| World/grid conversion | §1.3 | Chưa TileCoord/world mapper; GDD §6.3 y tăng xuống | Đề xuất tâm ô (x+0.5,-y-0.5), PPU16 | Rõ đơn vị/chiều trục | Mapper/asset spike 1–2h, chưa cấp | **Áp dụng** quy ước thiết kế mapper; PPU/art vẫn đề xuất | §5 dưới đây; FR-08/10; TC-10/19 |
| Move/bomb input buffering | §2.3B | GDD §4.2/4.3 không đặt khi moving, không xếp lệnh muộn | Lưu lệnh 6 tick cuối/đặt tại đích | Có thể tăng cảm giác điều khiển | Playtest 2–4h nếu mở; forecast/ordering đổi | **Mở rộng** dưới CR luật; chưa áp dụng | §4; FR-02/03; TC-02/03/15 |
| Half-step placement | §2.3B | Chỉ đặt tại tâm đứng yên | Đặt tại stepFrom hoặc queue stepTo | Giảm yêu cầu dừng để đặt | Tác động fuse/pose/safety; xung đột cửa sổ 6 tick | **Mở rộng**, không gọi là sửa lỗi latch | FR-03/09; TC-03/12–15 |
| graceActorMask | §2.3C | GDD owner có quyền rời, actor không chặn nhau; source chưa bomb | Cấp quyền cho mọi actor đang chiếm/đi qua ô | Tránh kẹt nếu luật mới cho nhiều người rời | Schema, occupancy và witness đổi; chưa có bug engine | **Mở rộng** cần CR, giữ câu hỏi co-occupancy cho feature gameplay | FR-03/09; TC-03/12/25 |
| Boundary overlap/HP/iframes | §2.3D/§3 | GDD swept source+target toàn bước, một chạm loại | Chỉ overlap 40–60%; nhiều HP và 35 tick miễn nhiễm | Có thể khớp hình tốt hơn | Damage oracle/AI phải đổi; thêm balance | **Mở rộng**, không thay swept hiện tại | FR-05/09; TC-07/14/25 |
| Queue/visited chain | §11.2, TC-06b/c | GDD §4.5 đã yêu cầu một lần, snapshot vật cản; source chưa combat | Nêu cấu trúc queue/set và hoàn quota | Chống cycle/duplicate event | Acceptance bổ sung; thực thi trong combat feature, không cộng dự án mới | **Áp dụng** invariants và ca test, chưa code | §4; FR-03/04; TC-03/06/25 |
| Damage trước timeout | §2.2/11.2, TC-07b | GDD sau toàn damage mới settlement | Cần oracle tại đúng deadline, campaign loss không thuộc Arena | Bỏ ưu tiên theo thứ tự actor | Test bổ sung, không coi bug đã tồn tại | **Áp dụng** làm rõ GDD, không nhận campaign | FR-05; TC-07/25 |
| Influence Map/A* | §5.1/12.1 | GDD BFS/FSM cho mục tiêu; temporal search cho safety; A* khảo sát | Trọng số hữu hạn không tự cấm ô; chưa công thức g đầy đủ | Có thể thử chất lượng đường đi khi có nhu cầu | Spike 3–6h chỉ sau MVP/có thêm năng lực | **Khảo sát**, không thay BFS/safety | §6; FR-09; TC-12–15 |
| Forecast/witness | §5.2 | GDD đã mô tả chain/timing/margin/revision | Horizon162 không còn đủ căn cứ nếu thêm elements/quota/skill | Giữ cùng mô hình combat/forecast | Phụ thuộc luật chốt, kiểm oracle riêng | **Áp dụng** checklist/witness; không hardcode horizon mới | §6; FR-09; TC-12–15/28 |
| Debug overlay | §5.3 | Diagnostic có raw input, chưa AI/forecast | F1 là binding mới; “xanh an toàn tuyệt đối” quá mức | Quan sát deadline/witness/NoPath | Spike 2–3h sau bot; không lấy reserve feature | **Khảo sát** read-only overlay sau có dữ liệu; không gán F1 bây giờ | FR-09/10; TC-14/19/24; KB-01 |
| Elements/skills | §2.4/3/11 | Một bomb kind đề xuất; không E/Period, không HP/skills | Oil/water/ice/lightning, cooldown, knockback | Hướng mở rộng trải nghiệm | Chưa estimate đáng tin; đổi core và safety | **Mở rộng** qua scope/spec riêng | FR-02–05/09; KB-01/CFG-01 |
| Decorator/Strategy/HSM/BT | §4.4/9.4/12.1 | GDD §17.9 dùng Command nhẹ; Observer deferred ở foundation | Ép nhiều pattern khi chưa multiple behaviors | Có ích khi nhu cầu thực xuất hiện | Class/forecast combinatorics; chưa profiling | **Không chọn** cho MVP; **Khảo sát** khi scope có căn cứ | §6; FR-20/09; TC-28 |
| Map/đối xứng/U | §9.1 | MAP-01 GDD cố định; Unity chưa map loader | Một U sai tọa độ, 6 ô khác GDD, mirror claim sai | Có check cấu trúc độc lập | Sửa map phải là decision khác; không chỉnh nguồn | **Áp dụng** audit/acceptance, không import map mới | §5; FR-08/14; TC-10/23/27 |
| Campaign/procedural/boss | §9.2–9.4 | Won't trong 4 tuần; ≤2 bots | Random walk không tự bảo đảm mọi layout; boss3×3/5stage | Ý tưởng sau MVP | Cần baseline năng lực mới; Stage4 trái bot cap | **Mở rộng**; variant 3bot **Không phù hợp** | FR-01/08/09; RISK-02/04 |
| Economy/shop/upgrades/cosmetics | §6–8 | GDD không currency/profile, FR-14 chỉ range tạm Should | Meta progression, nhiều buff, stats khác người/bot | Hướng tái chơi chưa đo | Chưa estimate; mất cân bằng/nguồn asset | **Mở rộng**; không âm thầm mở FR-14/15 | FR-14/15; TC-23; §7 |
| Profile/HMAC/save | §6.3/7.2/10 | Chưa persistence; FR-15 chỉ optional settings | Auth, currency ledger, chống gian lận/atomic quá mức | Một số transaction ideas tái dùng khi cần | Threat model/crash/concurrency tests; chưa cấp giờ | **Mở rộng**; chỉ giữ hạn chế kỹ thuật trong báo cáo | §6/7; FR-15; TC-23/27 |
| Lịch và QA | §12 | 001 chưa nghiệm thu; TC-29–36 đã dùng | 12 tuần, 32 TC chưa được liệt kê đủ, ID đụng nghĩa | Trace đúng, không nhận Pass giả | Ledger và test mapping cần review | **Áp dụng** ledger bốn tuần + ID namespace | §8/9; tasks 002 pending; NFR-05 |

## 3. Input: điều đã có và thiết kế bổ sung

Code đối chiếu: `SharedKeyboardInput` dùng `performed/canceled`, giữ Held và tập
Pressed/Released, xóa hai tập sau ReadInputs. `FoundationSession.Update` gọi một lần
mỗi render và commit snapshot diagnostic. `FoundationSimulation` chỉ tăng Revision;
không có accumulator, FixedUpdate, movement/combat. Vì vậy không được khẳng định
nguồn đã tìm thấy/làm xong bản vá “nuốt phím trong game”.

Snippet §4.3 dùng `UnityEngine.Input.GetKeyDown/KeyCode`, không tương thích lựa chọn
Input System only (`activeInputHandler: 1`) và không khớp constructor InputFrame hiện
có. Nó còn thiếu phần đọc hướng, release/context/device/order và lifecycle dispose.
OR-latch giữ **sự có mặt** của press, không giữ số lượng/thứ tự hai tap trước consume.
Current HashSet cũng có giới hạn này; đó là semantics diagnostic, chưa chứng minh lỗi
gameplay. Không thay API cũ bằng code mẫu.

Thiết kế chọn cho [002-simulation-tick-handoff](../specs/002-simulation-tick-handoff/spec.md):

1. Input System xử lý Dynamic Update; callbacks chốt event trước coordinator Update.
   Bootstrap capture một lần/render; UI route riêng, gameplay edges vào mailbox.
2. Không có simulation tick: không drain mailbox để vẽ UI. Nhiều tick: batch pending
   chỉ ở tick đầu được commit; các tick sau giữ Held, không lặp edges.
3. Journal có sequence/epoch, giữ press/release/tap nhận được từ callbacks; không giữ
   Unity CallbackContext sống ngoài callback. Mode sample cũ vẫn có hợp đồng riêng.
4. Peek/ack bảo đảm lỗi commit không âm thầm mất batch; overflow báo lỗi và dừng,
   không lặng lẽ ghi đè/drop đầu vào. Clear khi focus/context/reset ngăn replay cũ.
5. Clock thuần dùng wall-time microseconds và tick credits; render chỉ nhận snapshot
   bất biến và alpha, không sửa simulation. Không dựa mặc định FixedUpdate là 60Hz.
6. Đây là vận chuyển ý định tới tick, **không** đệm PlaceBomb đến khi actor hết moving.
   Tại tick tới, gameplay sau vẫn được từ chối ActorMoving theo GDD.

Không cam kết sự kiện vật lý luôn rơi cùng tick ở mọi render FPS: chính sách hiện
đề xuất gán batch quan sát cho tick kế chưa commit. Tái lập chỉ xét cùng tick-assigned
trace/config/order; time slicing không đủ chứng minh determinism xuyên platform.
AC được đề xuất trong spec 002; CR-API-02 cho backlog, pause/epoch và migration
chưa được lập. Unity mô tả Dynamic/Fixed
update khác nhau; không đọc trực tiếp device state trong FixedUpdate khi chọn Dynamic.
[Input System 1.20 UpdateMode](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/api/UnityEngine.InputSystem.InputSettings.UpdateMode.html).

## 4. Các luật cần CR và acceptance tương thích GDD

Các dòng “before” là thiết kế GDD đề xuất hiện hành, chưa là gameplay đã triển khai.

| Đề xuất | Before → after nếu nhận | Contract/forecast/regression | Quyết định hiện tại |
| --- | --- | --- | --- |
| InputBufferTicks | Nhấn đặt khi moving bị từ chối → lưu tới tâm đích | Pending intent/expiry/cancel/context và thời điểm fuse; TC-02/03/09/12–15 | Chưa áp dụng; không nhầm mailbox transport với game buffer |
| Half-step | Tâm đứng yên → đặt stepFrom ở nửa đầu hoặc stepTo khi đến | Bomb pose, placedTick, quyền rời, input ordering; TC-03/04/12–15/25 | Chưa áp dụng; nguồn chưa giải quyết nửa sau 7 tick của M15 với buffer6 |
| graceActorMask | Chỉ owner rời → mọi co-occupant/crossing actor rời | BombState mask, clear khi rời hẳn, forecast start rights/re-entry; TC-03/12/25 | Chưa áp dụng; co-occupancy là câu hỏi thiết kế cho combat feature, không source bug đã xác nhận |
| Boundary overlap | Damage chiếm cả hai ô toàn bước → chỉ cả hai trong 40–60% | Một occupancy predicate dùng cho damage/forecast/witness; TC-14/15/25 và biên p5/6/9/10/M | Chưa áp dụng; giữ swept GDD |
| HP/iframes | Chạm lửa bị loại → trừ HP/miễn nhiễm | ActorLife/HP/events/config, khoảng lửa chồng; TC-07/25 | Mở rộng; 35>30 không chứng minh mọi chuỗi lửa dài đều an toàn |

Acceptance được bổ sung vào thiết kế review, để combat feature hiện thực sau:

- **TC-06/cycle** (FR-04): A→B→A, nhiều nguồn cùng kích B, đảo danh sách; mỗi bombId
  Armed chuyển Exploded một lần, đúng một event và một lần trả quota. Queue/visited
  chống lặp không thay snapshot vật cản của batch. Không phá thùng giữa hai tia.
- **TC-03/chain-quota** (FR-03/04): chain sớm trả hạn mức đúng một lần ở tick nổ;
  đặt mới vẫn theo thứ tự tick GDD (placement trước batch), không tự đặt lần hai sau nổ.
- **TC-07/deadline** (FR-05): đúng deadline CFG-01, sau toàn damage còn một Actor
  (người hoặc bot) thì thắng; không còn ai hòa; còn ≥2 thì timeout hòa. Không xét
  “mọi người thật chết thì thua ngay” khi Arena còn nhiều bot; không ưu tiên thứ tự Actor.
- **TC-25/interval**: giữ [start,end), union lửa chồng và swept toàn bước; check biên
  end−1/end, actor cùng chết, bom owner đã bị loại; expected độc lập khỏi helper forecast.

Status tất cả case mới thiết kế này: **Not tested**, actual/evidence chưa có. Đây là
subcase mô tả dưới TC gốc, không chiếm lại TC-29–36 và không đổi luật GDD trong References.

## 5. Map và quy đổi tọa độ: kiểm tra thực đã chạy

Lệnh tái kiểm (read-only):

```powershell
.\tools\inspect-reference-map.ps1 -ReferencePath 'References/Tài liệu chưa có tiêu đề.md'
```

Evidence: `artifacts/reference-adaptation/map-inspection.json` (có source SHA-256).
Đây là **kiểm tra tài liệu/mô hình toán**, không phải TC-10 hoặc test Unity Pass.

- Map nguồn §9.1 có 11 hàng, tất cả dài 13; spawn 1/a/b/2 đúng (1,1)/(11,1)/(1,9)/(11,9).
- U thực: (6,3), (4,5), **(10,5)**, (6,7). Mô tả nguồn yêu cầu **(8,5)** thay (10,5).
- Sau chuẩn hóa nhãn spawn thành floor, số cặp ô khác nhau: mirror X=10, mirror Y=9,
  xoay180=15. Không có “đối xứng gương tuyệt đối”. Đã so toàn map, không chỉ bốn U.
- So ASCII GDD: đổi C→U tại (6,3)/(4,5)/(10,5), C→floor tại (5,7)/(8,7), floor→U
  tại (6,7): tổng 6 ô đổi. GDD không cam kết map gương hoàn toàn; tính bất đối xứng
  của GDD không tự là lỗi. Không sửa MAP-01 hoặc nhập UpgradeCrate vào baseline.
- Round-trip công thức center→world→grid đúng 143 tâm ô trong mô hình. Với mapper
  tương lai, bounds đọc từ map, trả lỗi ngoài biên (x=13 hoặc y=11 ở fixture), không
  clamp thành ô hợp lệ. Kiểm cả biên âm, origin và chiều y; không dùng world float
  để quyết định va chạm. 1 tile=1 unit chỉ là lựa chọn mapper đề xuất, PPU chưa asset-proof.

AC cho TC-10/27: loader từ chối hàng dài sai/ký tự lạ/spawn ngoài biên/bị chặn;
spawn/path expected độc lập; nếu yêu cầu mirror thì định nghĩa phép biến đổi và so
mọi CellKind, không chỉ nhãn spawn. Map mới cần ID/config version/decision riêng.
Đường random-walk hoặc Perlin không tự bảo đảm exit/spawn/witness sau mọi lần sinh.

## 6. Bot, patterns và độ tin cậy của các khẳng định

Giữ BFS/FSM mục tiêu và temporal search GDD, chưa thêm A*/Influence Map/Behavior Tree.
Nếu khảo sát A*: edge cost tích lũy trong g, f=g+h; heuristic theo giả định bốn
hướng/c_min dương, blocked cells bị loại khỏi graph riêng. D hữu hạn (kể cả1000)
không tự cấm ô; D=0 không chứng minh an toàn tương lai. Công thức §5.1 chỉ tiến tới
Wbase+Wchain, không tự tới1000 nếu không có ràng buộc trọng số; cần miền/clamp và
cách hợp nhiều bom. Tham khảo triển khai có cost/neighbor riêng của
[Amit Patel](https://www.redblobgames.com/pathfinding/a-star/implementation.html),
không suy thành chứng minh temporal safety.

Forecast phải theo snapshot batch combat, bom giả định trên bản sao; tìm witness
gồm ô/tick rời-đến/wait, quyền rời bom, pose giữa bước, reaction delay, revision và
horizon từ các interval cuối. Không cộng margin hai lần. Không có witness hoặc
hết budget thì từ chối đặt. Horizon162 chỉ có căn cứ dưới CFG-01 giả định giới hạn
bom/fuse/flame; thêm quota3, nguyên tố/skill/boss làm mất căn cứ đó. Test TC-12–15
phải đối chiếu expected độc lập và invalidation khi snapshot/config đổi.

Overlay hữu ích để hiển thị interval/deadline, witness/NoPath và revision; không
dùng “an toàn tuyệt đối”, không cho debug ghi WorldState. Chưa gán F1/E/Period vì
KB-01 chưa có chúng. Nếu kích hoạt overlay, review mapping ở nguồn KB trước,
đánh dấu development-only và test build sạch TC-24. Không mở scope UI sản phẩm.

Command value giải quyết biên input, explicit snapshot đủ foundation. Observer
game events chỉ thêm sau có event thật, post-commit và dispose rõ. Strategy cần ít
nhất nhu cầu hoán đổi hành vi có test; Decorator cần luật stacking/order và forecast
cùng shape/effect. Chưa có nhu cầu thì giữ enum/data, không class cho từng tile,
không DI/ECS/pool/HSM/BT chỉ để đủ mẫu thiết kế.

Determinism là mục tiêu có điều kiện: cùng config/map version, tick-assigned inputs,
stable iteration/tie-break, random seed nếu có, không wall-clock/physics trong luật,
và snapshot regression. Integer coordinates/fixed frequency riêng lẻ không bảo đảm
100% xuyên runtime/platform; hiện chưa có mô phỏng game để đo.

Persistence/auth đều deferred. HMAC là MAC dùng secret key, không là chữ ký số hay
bảo đảm chống sửa binary/offline rollback; giới hạn này suy từ việc attacker kiểm
soát client/secret. Danh sách50 ID chỉ chặn receipt còn giữ, không “mọi tình huống”.
[RFC2104](https://www.rfc-editor.org/info/rfc2104/).

File.Replace có điều kiện file/quyền/volume/platform và tạo backup; rename/replace
khác durable power-loss guarantee. Nếu mở save feature phải có first-save, flush,
backup validation, crash recovery, concurrent writers và fault-injection trên FS
thật. Không nhận “mất điện hoàn toàn không hỏng” chỉ từ ba bước mô tả.
[Microsoft File.Replace](https://learn.microsoft.com/en-us/dotnet/api/system.io.file.replace?view=net-9.0).

Không dùng SHA256(password+salt) đơn lẻ làm thiết kế password storage mới;
password hashing cần hàm phù hợp và threat model. Đây chỉ là audit, không thêm auth.
Ví dụ authSalt trong nguồn có16 hex=8 bytes, khác16 bytes mô tả.
[OWASP Password Storage](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html).

## 7. Nội dung hoãn và điều kiện mở

| Nhóm | Điều kiện cần trước khi mở | Effort/điều kiện dừng |
| --- | --- | --- |
| Buffer/half-step/grace/overlap | CR luật có before/after, playtest mục tiêu, chốt occupancy/placement và Dev A/B review | Spike2–4h/luật nếu có năng lực; chưa cấp giờ; dừng nếu witness/regression sai |
| A*/heatmap/overlay | Bot temporal baseline có evidence; có vấn đề đường đi/quan sát cụ thể | Spike A*3–6h, overlay2–3h ngoài lịch đã cấp; không lấy reserve cho feature |
| Elements/characters/HP | Scope/core-loop mới, blast/movement/config contracts và safety model cập nhật | Chưa estimate; không cam kết trong bốn tuần |
| Campaign/map generator/boss | Quyết định scope/thời hạn riêng và vẫn tuân ràng buộc người/bot nếu baseline không đổi | Chưa estimate; Stage4 ba bot không được nhận vào baseline |
| Economy/shop/profile/save | Giá trị sản phẩm rõ, threat/crash model, persistence feature riêng | Chưa estimate; FR-15 tùy chọn không bao gồm toàn bộ hệ này |
| Art/PPU/cosmetics | Asset/license/compatibility register thật | Không tải/đổi asset trong nhiệm vụ này |

Ví dụ tính reward1640 điểm/412 Gold đúng số học theo giả định nguồn; không chứng
minh cân bằng, ROI hoặc bốn tuần đủ. Không nhập Score/Gold/Shard/CFG-02 vào project.

## 8. Ánh xạ TC và tránh đụng ID

Scan toàn repo kể cả References bị ignore trước cấp ID: FR-01–20, NFR-01–05,
TR-01–04, AST-01–06, RISK-01–08; TC-01–36 đã có. SC mới dùng05–08.
Nguồn mới mang namespace trích dẫn **REF2.5/**; không có quyền ghi đè TC canonical.

| ID trong nguồn | Đích/thao tác | Trạng thái |
| --- | --- | --- |
| REF2.5/TC-03b | Gắn impact vào TC-03/12/25 dưới CR grace; không đổi quyền owner hiện hành | Deferred luật |
| REF2.5/TC-06b | TC-06/cycle ở §4 | Not tested |
| REF2.5/TC-06c | TC-03/chain-quota và TC-06 | Not tested |
| REF2.5/TC-07b | TC-07/deadline, TC-25 | Not tested |
| REF2.5/TC-29 | Phân rã TC-37/38/39/40 cho002; **TC-29 foundation vẫn static** | Not tested |
| REF2.5/TC-30 | Shop/save/HMAC deferred; **TC-30 foundation vẫn resolve/compile** | Chưa cấp TC canonical mới |
| REF2.5/TC-31 | Element BFS deferred; **TC-31 foundation vẫn shared keyboard** | Chưa cấp TC canonical mới |
| REF2.5/TC-32 | Skills/CD deferred; **TC-32 foundation vẫn focus** | Chưa cấp TC canonical mới |
| REF2.5/TC-17 trong sprint gamepad | Không thay TC-17 keyboard hardware GDD | Không phù hợp |
| Tiêu đề TC-01..32 | Nguồn chỉ liệt kê8 case chi tiết ở §12.2, không đủ32 executed tests | Không dùng làm coverage/Pass |

## 9. Feature tiếp theo, ngân sách và quyết định còn thiếu

Chọn ứng viên **002 Simulation tick and input handoff**, trước gameplay grid/round.
Scope chỉ clock/input transport/diagnostic snapshot, không bom/di chuyển thật.
Đã có đặc tả nháp và checklist yêu cầu. File plan ban đầu mới là template;
chưa có research, data-model, CR-API-02, quickstart, tasks hoặc báo cáo analyze.
Các bước plan/tasks/analyze còn chờ thực hiện; implementation chưa được yêu cầu.
Chưa ratify hoặc thông qua review readiness bằng việc sinh artifact hay tạo commit.

Ước lượng002: 14h công việc (A6/B8) +4h quality reserve (A2/B2).
Foundation001 vẫn dùng estimate24h +8h reserve, không suy từ agent làm tài liệu thành
actual giờ người. Ledger bốn tuần/Dev A-B và task chi tiết cho 002 chưa được lập;
các test mục tiêu hiện chỉ được thiết kế trong spec 002, đều Not tested.
Hai feature chiếm38/120h công việc và12/40h reserve trong giả định160h tổng;
**thay phần tương ứng** của estimate GDD, không cộng lên160h. 82h công việc còn lại
chưa được chứng minh đủ toàn FR-01–13/bot/assets; RISK-02 cần actual/re-estimate,
không tự bỏ Must hoặc đổi thành12 tuần.

Trước implement engine phải đóng001 T014 (Editor/import/test/build) và T016 review
contract; T015 keyboard/visible vẫn là gate riêng không được quên. Thiết kế này có
thể review độc lập lúc thiếu Editor. Chưa có quyết định gameplay nào chặn việc viết
artifact002; các CR luật, key mới, core loop/CFG-01 và lịch/giờ thật chờ bước phụ thuộc,
không cần hỏi để nhập các mở rộng chưa được yêu cầu.

## 10. File/module ảnh hưởng và kiểm tra

- Tạo báo cáo này, `tools/inspect-reference-map.ps1`, bộ artifact002.
- Đề xuất bổ sung contract 002 để làm rõ destructive read và giới hạn flags;
  CR-API-01/data-model001 và API/source foundation giữ nguyên trong nhánh này.
- README/workflow thêm đường dẫn và trạng thái đề xuất 002; baseline/setup tiếp
  tục mô tả foundation 001. `References`, `.gitignore`, constitution, toàn bộ Unity
  source/settings/meta và task checkbox001 giữ nguyên so với branch 001.
- Nếu002 được implement sau: Contracts/Input port, Controllers event journal/mailbox,
  Simulation clock/probe, Bootstrap coordinator, Presentation snapshot và tests là
  các vùng cần review. Không tạo thêm chiều Controllers→Bootstrap hoặc core→Unity.

Nguồn v2.5 là đầu vào local không được version-control; chạy công cụ kiểm tra map
cần cung cấp lại đúng file bằng `-ReferencePath`. Các kết quả số ở báo cáo gắn với
nguồn v2.5, không tự áp cho Game_context v2.7. Chưa có `verification.md` của 002;
kiểm tra tài liệu/map không là evidence Unity hoặc triển khai clock/input handoff.

## 11. Tái kiểm công cụ khi chia commit ngày 2026-11-07

Đã chạy `tools/inspect-reference-map.ps1` với nguồn v2.5 local và output tại
`artifacts/feature-split/002-map-inspection.json`, exit 0. Actual: map 13×11,
U thiếu (8,5) và dư (10,5); mirrorX/mirrorY/rotate180 lần lượt 10/9/15 cặp khác;
143 tâm ô round-trip đúng trong mô hình; ví dụ số học Score=1640, Gold=412.
Các giá trị khớp bản thẩm định v2.5, không áp cho map v2.7 đã sửa. Đây là kiểm tra
read-only trên tài liệu/số học; mọi TC runtime của feature 002 vẫn Not tested.
