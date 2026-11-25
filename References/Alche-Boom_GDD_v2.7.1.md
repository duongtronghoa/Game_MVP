# Alche Boom Elemental Arena Game Design Document 2.7.1

**Ngày:** 19/11/2026  
**Trạng thái:** Bản thiết kế mục tiêu để review; chưa là xác nhận triển khai hoặc nghiệm thu.  
**Nguồn chính:** `Game_context.md` v2.7; GDD v1.0 là baseline lịch sử.  
**Đội:** Dev A và Dev B; reviewer của interface chung là developer còn lại.  

## 0. Mục đích, phạm vi và thứ tự nguồn

Tài liệu hợp nhất Concept, Proposal, Functional Specifications, Technical Specification và Level Design cho mục tiêu Alche-Boom. Vòng chơi MVP là một hiệp Arena từ cấu hình đến Results và replay, có bốn hệ nhân vật/phản ứng làm mục tiêu thiết kế. Campaign, kinh tế và nội dung trang trí mở rộng có điều kiện kích hoạt. Nội dung là yêu cầu/đề xuất thiết kế; trạng thái code, test và review phải được ghi riêng.

Thứ tự áp dụng: quyết định trực tiếp của người dùng và `AGENTS.md` → `Game_context.md` v2.7 cho gameplay → master prompt v3.1 và hồ sơ engineering → GDD v1.0 trong phạm vi lịch sử. Các ngoại lệ nguồn đã được sửa ngay tại các mục liên quan bên dưới. GDD v1.0, KB-01/CFG-01/MAP-01 cũ không bị ghi đè; feature mới cần migration có ảnh hưởng tới contracts, input, bot, HUD và TC.

| Quyết định/phạm vi | Trạng thái trong bản này |
| --- | --- |
| Windows x64 offline một máy, bàn phím; 1 người + 1/2 bot, 2 người, 2 người + 1/2 bot; ≤4 Actor | Ràng buộc đã được người dùng giữ; không có gamepad, LAN/online hoặc bốn người thật |
| Hai developer, bốn tuần/28 ngày lịch | Ràng buộc; giờ/ngày làm việc và tính khả thi chưa được xác nhận |
| Unity/C# | Đã chọn; hai project/version riêng như §1.3, không tự nâng/hạ hoặc gộp |
| Arena, CFG-02, bốn class, ma trận nguyên tố, AI A* | Mục tiêu thiết kế; phải qua feature contracts, estimate, test và review |
| Campaign/Boss/runes; economy/profile/shop; cosmetics/procgen | Should/Could theo gate, không giả đã được triển khai |
| Test, build, release | Chưa có Pass từ việc viết tài liệu; test mới là Not tested |

## 0.1. MoSCoW và điều kiện kích hoạt

| Mức | Phạm vi | Điều kiện |
| --- | --- | --- |
| Must mục tiêu | Một Arena loop MAP-01 13×11; năm cấu hình Actor; movement/bomb/chain/damage/results/pause/replay; bốn nhóm phản ứng; bốn class/PvP normalization/Ash Siphon; input latch; AI A*/forecast/witness; HUD/F1; SFX/Credits; Windows offline | Đặc tả feature và acceptance/test thật; không tự bỏ Must để vừa lịch |
| Should | Campaign năm tầng, Boss Heavy 3×3, rune slots/decorators | Core gate đạt, Stage 4/Boss Actor cap được quyết định, effort bổ sung đủ trước freeze |
| Should đi cùng nhau | Profiles, Score/Gold/Shard, shop/bounty, atomic save | Transaction/persistence/recovery phải có cùng lúc; không cộng thưởng chưa commit bền vững |
| Could | Reactive cosmetics, procedural map có validation, polish | Chỉ sau các gate trên và license/test đạt, không lấy giờ reserve |
| Won't | Gamepad, LAN/online, bốn người thật, physics engine quyết định luật core | Theo ràng buộc hiện hành |

## 0.2. Trạng thái xác minh

`Đề xuất` là nội dung thiết kế. `Đã xác minh` chỉ dùng khi có lệnh, môi trường, actual và evidence. Ví dụ toán học hoặc map JSON độc lập không là test game. `Not tested` là chưa chạy; `Blocked` chỉ dùng cho lần thực thi/gate cụ thể bị chặn. Bản GDD này không có quyền ký review thay Dev A/B.


## Nội dung thiết kế mục tiêu từ Game_context v2.7

> **Nguồn gameplay:** Game_context v2.7; bản GDD hợp nhất này là v2.7.1, trạng thái thiết kế đề xuất.  
> **Engine và ngôn ngữ:** Unity/C# đã được người dùng chọn. Foundation `Unity/AlcheBoom/` dùng Editor 6000.3.27f1, Built-In 2D; project `src/` khai báo 6000.6.5f1. Hai project là hai baseline riêng; không dùng 2022.3/URP làm version triển khai.  
> **Nền tảng/phạm vi:** Windows x64 offline trên một máy và một bàn phím; tối đa hai người thật, tối đa hai bot, tổng không quá bốn Actor. Campaign/co-op là Should-have có điều kiện.  
> **Đội ngũ phát triển:** 2 Developers (Dev A — Core Simulation, Combat & Element Engine, Persistence, Economy; Dev B — Input Manager, Smart AI & Influence Map, UI/Audio, Presentation)  

---

## QUY ƯỚC TRẠNG THÁI XÁC MINH TRONG TÀI LIỆU

Để đảm bảo tính trung thực kỹ thuật tuyệt đối và chuẩn mực báo cáo đồ án Kỹ thuật Phần mềm (KTPM), mọi tính năng và thông số trong tài liệu này được gắn một trong năm nhãn trạng thái:
* **`[ĐÃ CÓ TRONG GDD v1.0]`**: Nội dung kế thừa từ tài liệu thiết kế cơ sở đã qua thẩm định cấu trúc.
* **`[BẢN VÁ KỸ THUẬT - ĐÃ XÁC MINH LOGIC]`**: Các điều chỉnh bắt buộc nhằm khắc phục triệt để lỗ hổng logic (nuốt phím, kẹt góc nổ, nổ dây chuyền chu trình khép kín) được phát hiện qua rà soát độc lập.
* **`[ĐƯỢC ĐỀ XUẤT MỚI - ELEMENTAL & ARCHITECTURE]`**: Các hệ thống nâng cấp đột phá (Bản đồ nhiệt AI Influence Map với F1 Overlay, Mẫu thiết kế Decorator/Strategy, Trùm cuối 3x3 HSM) tích hợp từ hồ sơ thiết kế học thuật.
* **`[TÁI CẤU TRÚC HỌC THUẬT - BALANCE & GAMEPLAY]`**: Tái cấu trúc Ma trận Nguyên tố Đổi chiều & Khắc chế Vòng tròn (*Intransitive / Economies of Scope*), Chuẩn hóa 4 Lớp Nhân vật Giả kim (*Just-Broken Symmetry & Compensating Factors*), và Hệ thống Khe Cổ Ngữ (*Alchemical Loadout Slots*) kết hợp Trạm Chưng Cất Giữa Tầng (*Convexity Decorators*).
* **`[CHUẨN HÓA VẬN HÀNH & KHÔNG-RNG - V2.7]`**: Bộ chuẩn hóa vận hành loại bỏ rủi ro ngẫu nhiên bất công (Zero Untelegraphed RNG), kéo dài Cooldown kỹ năng kết hợp cơ chế Hấp Thụ Tro Tàn (*Ash Siphon*), chặn các góc biên kỹ năng cực đoan, bảo đảm Fair-Play AI trong khói, và quy chuẩn Zero-GC Allocation cho vòng lặp 60Hz.

---

## CHƯƠNG 1: TỔNG QUAN DỰ ÁN & GIẢI PHÁP ĐỘT PHÁ

### 1.1. Đặt vấn đề và Trụ cột Giải pháp
Các tựa game đặt bom truyền thống (Bomberman, Boom IT) tồn tại hai giới hạn lớn:
1. **Tính đơn điệu của tương tác không gian:** Vụ nổ chỉ kiểm tra va chạm tức thời theo 2 trục ngang/dọc, thiếu sự tương tác môi trường dài hạn.
2. **Sự phụ thuộc vào chỉ số may rủi:** Người chơi phụ thuộc nhiều vào việc đập thùng nhặt item ở đầu trận, dễ dẫn đến hiện tượng "lăn cầu tuyết" (Snowball effect) và thiếu chiều sâu chiến thuật đối kháng.

**Alche-Boom giải quyết bài toán trên thông qua 3 trụ cột kỹ thuật:**
* **Gameplay & Game Balance:** Chuyển dịch từ sát thương tức thời sang **Ma trận Phản ứng Nguyên tố 2 Chiều trên Lưới (Bidirectional Elemental State Machine)** với 4 nguyên tố tương tác tuần hoàn theo mô hình Bắc cầu ngược (*Intransitive Relationship / Rock-Paper-Scissors*) kết hợp Hiệp lực (*Synergies - Economies of Scope*). Mọi ô nguyên tố trên sàn xuất hiện hoàn toàn có quy luật và báo hiệu trước (*Zero Untelegraphed RNG*). Kỹ năng nhân vật đóng vai trò là "Con Át Chủ Bài Đột Biến" với Cooldown dài, giữ vững việc đặt bom làm cơ chế cốt lõi.
* **Trí tuệ nhân tạo (AI):** Phát triển AI Bot tự chủ dựa trên **Bản đồ Trọng số Nguy hiểm (Influence Map)** kết hợp thuật toán tìm đường $A^*$ và kiểm chứng an toàn thời gian thực (Temporal Safety Check), tích hợp cơ chế nhận thức công bằng trong Khói Đen (*Fair-Play AI Fog-of-War*) và phím tắt F1 hiển thị trực quan bản đồ nhiệt cho buổi bảo vệ đồ án.
* **Kiến trúc phần mềm:** Tách biệt tuyệt đối Mô phỏng xác định (Deterministic Simulation nhịp 60Hz) khỏi khung hình đồ họa (Render FPS); áp dụng triệt để các mẫu thiết kế hướng đối tượng (Decorator, Strategy, State Pattern, Hierarchical State Machine) tuân thủ nguyên lý SOLID và đặt mục tiêu **0 B allocation trong StepRound sau warm-up** theo phép đo profiler có ghi tải, máy và backend.

### 1.2. Thể loại, Đối tượng người chơi và Ý tưởng cốt lõi
* **Tên dự án:** **Alche-Boom: Elemental Arena**
* **Thể loại:** Tactical Action Arcade / Grid-Based Brawler / Co-op Roguelite Dungeon.
* **Ý tưởng cốt lõi (High Concept):** Người chơi hóa thân thành các học việc của Hội Giả Kim (Alchemical Guild), thi đấu đối kháng hoặc hợp tác vượt ải. Thay vì chỉ đặt bom nổ thông thường, các bình thuốc giả kim tạo ra các vùng nguyên tố trên sàn (dầu trơn, nước ngập, điện giật, băng trượt), cho phép người chơi phối hợp các phản ứng chuỗi dây chuyền và đòn khắc chế chéo (Counter-play) để lật ngược tình thế.
* **Đối tượng người chơi:**
  * *Nhóm chính (Party / Couch Play):* Một hoặc hai người thật chơi trên cùng một màn hình và một bàn phím, có thể thêm tối đa hai bot; tổng số Actor không quá bốn. Bốn hệ nguyên tố là bốn lựa chọn class, không tương ứng với bốn người thật. Hiệp Arena tối đa ba phút.
  * *Nhóm phụ (Solo / Co-op Campaign):* Người chơi đơn hoặc đôi cùng chinh phục chuỗi 5 tầng Hầm ngục Giả Kim có độ khó tăng dần và hạ gục Trùm Cuối khổng lồ Ignis Rex.

### 1.3. Công nghệ và Quy chuẩn Không gian 2D
* **Engine & công cụ:** Unity/C# là lựa chọn đã có; version/render pipeline phải lấy theo từng project thực (`Unity/AlcheBoom/` 6000.3.27f1 Built-In 2D; `src/` 6000.6.5f1). Simulation mục tiêu không phụ thuộc `UnityEngine`; va chạm luật dùng tọa độ ô nguyên $(x,y)$ và `stepProgress`. Tính xác định liên nền tảng và build vẫn cần test, không suy từ lựa chọn API.
* **Thông số Không gian Unity 2D chuẩn (`[BẢN VÁ KỸ THUẬT - B.3]`):**
  * `1 Tile logic = 1.0 Unity World Unit`.
  * Kích thước Sprite gốc: `16 × 16 px`, thiết lập `Pixels Per Unit (PPU) = 16`, `Filter Mode = Point (no filter)`, `Compression = None`.
  * Hệ tọa độ lưới logic $(x, y)$ có gốc $(0, 0)$ tại góc trên bên trái ($0 \le x < 13$, $0 \le y < 11$). Công thức ánh xạ sang tọa độ `Vector2` trong không gian Unity:
    $$\text{WorldPos}(x, y) = (x + 0.5, -y - 0.5)$$
  * Công thức ánh xạ ngược từ `WorldPos` về ô lưới:
    $$\text{GridCoord}(w_x, w_y) = (\lfloor w_x \rfloor, \lfloor -w_y \rfloor)$$

---

## CHƯƠNG 2: GAMEPLAY CỐT LÕI & MA TRẬN PHẢN ỨNG NGUYÊN TỐ

### 2.1. Vòng lặp Gameplay Tổng thể (Core & Meta Loop)
Vòng Arena Must dùng cấu hình → countdown → chiến đấu → Results → replay/menu. Tám bước dưới đây mô tả trải nghiệm đầy đủ **khi các gói Campaign/meta được kích hoạt**; các bước profile, cửa hàng, rune, thưởng và save không là tiền điều kiện để chạy Arena Must:
1. **Hồ sơ cục bộ nếu bật gói meta:** P1/P2 có thể đăng nhập hồ sơ riêng để tải tiến trình; Arena Must khởi động được khi chưa có hồ sơ hoặc dữ liệu kinh tế.
2. **Chuẩn bị:** Arena Must chọn một trong bốn class chuẩn PvP. Kho đồ, cửa hàng, Skin và Khe Cổ Ngữ tối đa ba slot chỉ hiện khi gói tương ứng được bật. Trong PvP chuẩn, `pvpNormalizeStats = true` và không áp dụng rune; Custom/PvE chỉ dùng rune nếu policy đã được duyệt.
3. **Khởi tạo & đếm ngược:** `ValidateMatch` kiểm mode/Actor/map/config; Arena Must không cần loadout rune. Nếu bật PvE/Custom và policy hợp lệ mới áp dụng rune; khóa điều khiển 180 tick (3 giây) đếm ngược.
4. **Chiến đấu trong Màn (In-Match Loop):** Di chuyển theo ô, đặt bình bom nguyên tố, phá thùng gỗ (`Crate`) để kích hoạt **Hấp Thụ Tro Tàn** giảm hồi chiêu, nhặt vật phẩm tạm thời và tung kỹ năng đột biến đúng thời điểm.
5. **Kích hoạt Phản ứng Nguyên tố & Đòn Khắc Chế 2 Chiều:** Tạo Bão Lửa, rửa trôi Dầu/dập Lửa bằng Nước, truyền điện quá tải rút ngắn ngòi nổ đối thủ, hoặc kích hoạt Vỡ Băng (*Shatter*) chữ X để lật ngược tình thế và phá vỡ lớp giáp của Boss.
6. **Chốt kết quả:** Khi hiệp kết thúc (Thắng/Thua/Hòa, tối đa 10800 tick = 180 giây), Arena Must chốt Results đúng một lần. Score/Gold/Shard chỉ tính và lưu nếu gói kinh tế/persistence đã được bật cùng transaction contract.
7. **Lưu tiến trình nếu bật gói meta:** Ghi phần thưởng xuống ổ đĩa theo giao dịch nguyên tử; cơ chế HMAC là đề xuất phát hiện sửa file theo threat model cần chốt, không bảo đảm chống gian lận tuyệt đối trên máy người chơi.
8. **Chơi lại hoặc tiến triển:** Arena Must có Chơi lại (`R`) và Về menu. Mua rune, cosmetics, bounty và chuyển màn chỉ có khi gói mở rộng tương ứng đã được kích hoạt và test.

### 2.2. Các Điều kiện Kết thúc Hiệp đấu & Quy tắc Ưu tiên
* **Thắng (Victory):**
  * *Trong chế độ Đấu trường (Arena):* Sau khi giải quyết toàn bộ sát thương trong cùng một tick, chỉ còn duy nhất 1 Actor ở trạng thái `Alive`.
  * *Trong chế độ Vượt ải (Campaign):* Tiêu diệt toàn bộ Bot trong màn (Màn 1–4) hoặc hạ gục Boss Ignis Rex (Màn 5) khi còn ít nhất 1 người chơi sống sót.
* **Hòa (Draw):** Tất cả Actor còn lại cùng bị loại trong cùng một đợt nổ, hoặc khi `roundTick == 10800` (180 giây) mà vẫn còn từ 2 bên đối địch trở lên sống sót.
* **Thua (Defeat):** Toàn bộ người chơi bị loại (`Eliminated`) trong khi Bot/Boss còn sống, hoặc hết giờ mà chưa hạ được Boss.
* **Quy tắc Ưu tiên tại Tick Timeout (`[BẢN VÁ KỸ THUẬT - A.4]`):** Tại đúng tick 10800, hệ thống bắt buộc thực thi **Xử lý nổ & Sát thương trước, Kiểm tra Timeout sau**. Nếu vụ nổ ở tick 10800 hạ đối thủ cuối cùng, người chơi sống sót được tuyên bố **Thắng** chứ không xử Hòa.
* **Mất Focus và Thoát trận:** Khi cửa sổ game mất focus (`OnApplicationFocus(false)`), game tự động chuyển sang `Paused`, xóa toàn bộ trạng thái phím đang giữ (`ClearHeldInputs`). Nếu người chơi chủ động thoát giữa trận (`Abandon Match`), toàn bộ tiền thưởng và vật phẩm sự kiện của hiệp đó bị hủy bỏ hoàn toàn.

### 2.3. Quy tắc Di chuyển, Đặt bom và Va chạm Đã Hiệu chỉnh

#### A. Bảng Ánh xạ Phím Chuẩn (`KB-01`)
KB-01 mục tiêu cho hai người trên một bàn phím. Đây là một phiên bản cần migration từ KB-01 lịch sử của foundation; không dùng hai bảng độc lập trong cùng feature. Khả năng nhận đồng thời nhiều phím phải đo trên model bàn phím thật:

| Hành động & Ngữ cảnh | Player 1 (Vùng trái) | Player 2 (Vùng phải) | Ghi chú Kỹ thuật |
| :--- | :--- | :--- | :--- |
| **Di chuyển Lên / Trái / Xuống / Phải** | `W` / `A` / `S` / `D` | `Up` / `Left` / `Down` / `Right` | Không đi chéo; hòa cùng tick ưu tiên trục dọc |
| **Đặt bom Nguyên tố** | `F` | `/` (cụm phím chính, cạnh `.`) | Chỉ bàn phím; kiểm nhấn thật |
| **Kích hoạt Kỹ năng Chủ động (Active Skill)** | `E` | `.` (cạnh `/`) | Chỉ bàn phím; kiểm nhấn thật |
| **Điều hướng Menu / Cửa hàng** | `W/S/A/D` | `Up/Down/Left/Right` | Dùng chung điều hướng UI |
| **Xác nhận Menu / Mua hàng** | `Enter` | `Enter` | Chỉ hiệu lực ngoài trạng thái Running |
| **Tạm dừng / Hủy** | `Esc` | `Esc` | Trong Running mở Pause Menu |
| **Chơi lại nhanh (Tại Results)** | `R` | `R` | Khởi tạo lại hiệp với cùng cấu hình |
| **Bật/Tắt AI Vision Overlay (Debug)** | `F1` | `F1` | Trực quan hóa Influence Map & Lộ trình Bot |

#### B. Cơ chế Di chuyển, Đệm Lệnh và Lượng tử hóa Đặt bom (`[BẢN VÁ KỸ THUẬT - 2.1 & B.4]`)
* **Bước đi theo ô:** Mỗi bước di chuyển giữa tâm hai ô kề nhau mất `moveTicks` (mặc định 15 tick = 0,25 giây, tương ứng 4 ô/giây). Nhân vật không đổi hướng khi đang ở giữa bước.
* **Cửa sổ Đệm Lệnh (`InputBufferTicks = 6` tick $\approx 100\text{ ms}$):** Nếu người chơi nhấn phím rẽ hướng hoặc đặt bom trong 6 tick cuối của bước đi hiện tại, lệnh được lưu vào bộ đệm và tự động thực thi ngay khi nhân vật chạm tâm ô đích.
* **Quy tắc Đặt bom Lượng tử hóa theo Nửa bước (`Half-Step Cell Snap`):** Triệt tiêu hoàn toàn lỗi nuốt phím khi đang chạy:
  * Khi `stepProgress == 0` (đang đứng tại tâm ô): Đặt bom ngay tại ô hiện tại.
  * Khi $1 \le \text{stepProgress} \le \lfloor \text{moveTicks} / 2 \rfloor$ (nửa đầu bước đi): Cho phép đặt bom tại ô xuất phát `stepFrom` (nếu ô đó chưa có bom/lửa) và cấp quyền đi xuyên tạm thời để bước tiếp sang `stepTo`.
  * Khi $\text{stepProgress} > \lfloor \text{moveTicks} / 2 \rfloor$ (nửa sau bước đi): Ghi nhận lệnh vào `PlaceBombBuffer` để tự động đặt bom tại tâm ô đích `stepTo` ngay khi hoàn tất bước đi.

#### C. Quy tắc Quyền Rời Bom Đa Tác tử (`graceActorMask`) (`[BẢN VÁ KỸ THUẬT - 2.2]`)
* Các Actor có thể đi xuyên qua nhau (`Actor-through-Actor`).
* Khi một quả bom được đặt tại ô $C$, cấu trúc `BombState` khởi tạo mặt nạ bit `graceActorMask` (4-bit) chứa tất cả các Actor hiện đang đứng tại ô $C$ hoặc đang bước dở qua ô $C$.
* Mọi Actor có bit bật trong `graceActorMask` đều được phép bước ra khỏi ô $C$. Ngay khi Actor rời hẳn khỏi ô $C$, bit của Actor đó bị xóa vĩnh viễn khỏi mặt nạ, biến quả bom thành vật cản cứng ngăn quay trở lại.

#### D. Mô hình Chiếm chỗ Sát thương (`Boundary Overlap Hitbox`) (`[BẢN VÁ KỸ THUẬT - 2.3]`)
* Trong bước đi có độ dài $M = \text{moveTicks}$ (mặc định 15 tick), nhân vật chỉ chiếm đồng thời cả ô xuất phát `stepFrom` và ô đích `stepTo` trong **cửa sổ giao thoa ranh giới** $\text{stepProgress} \in [\lfloor 0.4 M \rfloor, \lceil 0.6 M \rceil]$ (tức tick $6 \dots 9$ khi $M = 15$):
  * $1 \le \text{stepProgress} < \lfloor 0.4 M \rfloor$: Chỉ nhận sát thương tại `stepFrom`.
  * $\lfloor 0.4 M \rfloor \le \text{stepProgress} \le \lceil 0.6 M \rceil$: Nhận sát thương tại cả `stepFrom` và `stepTo`.
  * $\lceil 0.6 M \rceil < \text{stepProgress} < M$: Chỉ nhận sát thương tại `stepTo`.
* **Miễn nhiễm Ngắn sau khi Mất Máu (`Damage Invulnerability Frames`):** Khi một Actor có $\text{HP} > 1$ nhận sát thương từ lửa, Actor giảm $1\text{ HP}$ và nhận `invulnerableTicks = 35` tick (lớn hơn thời gian tồn tại của một đợt lửa là 30 tick) để không bị trừ liên tiếp nhiều điểm máu trong 1 vụ nổ.

#### E. Cơ chế Trượt Vật lý trên Sàn Băng (`Ice Slide Movement`) (`[CHUẨN HÓA VẬN HÀNH - V2.7]`)
Khi một Actor hoặc Quả bom bước hoặc bị đẩy vào ô có trạng thái `ElementalState.Ice` (Sàn Băng có $\text{Friction} = 0$):
* **Vận tốc Trượt của Actor:** Kích hoạt trạng thái `isSliding = true`. Tốc độ trượt được lượng tử hóa nhanh gần gấp đôi bước đi bộ: $\text{slideTicks} = 8\text{ tick/ô}$ ($\approx 7.5\text{ ô/s}$, so với tốc độ đi bộ tiêu chuẩn 15 tick/ô).
* **Bảo toàn Vector Quán tính:** Vector hướng trượt $\vec{d}_{\text{slide}}$ kế thừa nguyên vẹn từ hướng bước chân ngay trước khi chạm băng. Trong suốt quá trình trượt, Actor **không thể đổi hướng hoặc phanh lại** bằng phím di chuyển thông thường (ngoại trừ passive *Phong Hành* của Zephyr giúp làm chủ ma sát).
* **Điều kiện Dừng Trượt:** Quá trình trượt chỉ kết thúc khi:
  1. *Va chạm vật cản:* Chạm ô tường cứng, thùng gỗ (`Crate`), Thùng Phuy (`Barrel`) hoặc Quả bom $\to$ Actor dừng lại ngay tại tâm ô sàn băng kề trước vật cản.
  2. *Rời khỏi Sàn Băng:* Bước sang ô sàn thường (Normal Floor) hoặc ô vũng Dầu/Nước. Nếu bước vào ô Dầu, đà trượt bị triệt tiêu hoàn toàn ngay lập tức và Actor chịu hiệu ứng làm chậm 35%.
* **Quy tắc Trượt của Quả Bom:** Quả bom được đặt lên băng hoặc bị tác động lực (Lốc Xoáy của Zephyr) sẽ trượt theo đường thẳng với tốc độ $\text{bombSlideTicks} = 6\text{ tick/ô}$ ($10\text{ ô/s}$) tới khi chạm vật cản hoặc chạm Actor khác thì dừng lại.
* **Khóa Kỹ năng khi Trượt:** Actor đang trong trạng thái trượt (`isSliding == true`) không thể kích hoạt Active Skill để ngăn ngừa xung đột tọa độ nội suy.

---

### 2.4. Ma trận Phản ứng Nguyên tố Đổi chiều & Quy chuẩn Xuất hiện Sàn Đấu `[CHUẨN HÓA VẬN HÀNH - V2.7]`

#### A. Đối chiếu Phản biện Học thuật & Cơ sở Cân bằng
Theo lý thuyết thiết kế *Gameplay & Game Balance*:
1. **Khắc phục thiếu tính Bắc cầu ngược (*Intransitive Counter-play*):** Thay vì chỉ có chiều thuận (rải $\to$ nổ), ma trận bổ sung cơ chế Thủy khắc Hỏa (Nước dập Lửa, rửa sạch Dầu) và Vỡ Băng (Lửa/Điện đập vỡ Băng).
2. **Cân bằng Lợi ích (*Payoff & Gameplay Balance*):** Đưa hiệu ứng phụ Khói Đen cho Dầu+Lửa (tạo điểm mù hai chiều) và trao khả năng kích nổ sớm/phá khiên cho Nước+Điện, sát thương diện rộng cho Nước+Băng.
3. **Hiệp lực giữa các nhánh (*Synergies – Economies of Scope*):** Kết nối nhánh Dầu/Lửa và Nước/Điện/Băng qua phản ứng **Vỡ Băng (*Shatter*)** và **Hơi Nước Rửa Trôi (*Cleanse*)**.

#### B. Bảng Ma trận Tương tác Nguyên tố 2 Chiều (Combo & Counter-play)

Mỗi ô lưới `Tile(x, y)` duy trì một `ElementalState` với thời gian tồn tại $T_{\text{element}} = 300\text{ tick}$ ($5.0\text{s}$):

| Tương tác Nguyên tố | Loại Phản ứng | Cơ chế Hoạt động & Thuật toán trên Lưới | Giá trị Chiến thuật (*Tactical Payoff*) |
| :--- | :--- | :--- | :--- |
| **Dầu + Lửa** $\to$ **Bão Lửa & Khói Đen** (*Ignite & Smoke*) | **Combo Sát thương & Che tầm nhìn** | Duyệt hàng đợi BFS kích nổ tức thời toàn bộ các ô Dầu liên thông, gây 1 sát thương và phá thùng mềm. Sau khi lửa tắt (30 tick), ô đó để lại **Khói Đen (Smoke)** trong 180 tick (3.0s) làm khuất tầm nhìn cục bộ (*Fog of War* thu nhỏ) và ẩn bom bên trong. | Sát thương diện rộng mạnh nhất, tạo điểm mù chiến thuật để đặt bom phục kích nhưng đánh đổi bằng việc tự che khuất tầm nhìn của chính mình (*Upside & Downside*). |
| **Nước + Lửa/Dầu** $\to$ **Hơi Nước Rửa Trôi** (*Vaporize / Cleanse*) | **Counter-play (Thủy khắc Hỏa)** | Khi tia Nước chạm ô Dầu hoặc ô đang Cháy: **Rửa sạch vũng Dầu / Dập tắt Lửa ngay lập tức**, đồng thời sinh xung kích đẩy lùi mọi Actor/Bom tại ô đó ra xa 1 ô theo hướng nổ. | Cơ chế khắc chế trực tiếp (*Intransitive Counter*) giúp phá bẫy Bão Lửa của đối phương, mở đường thoát khẩn cấp và cứu đồng đội trong Co-op. |
| **Nước + Điện** $\to$ **Mạng Lưới Quá Tải** (*Overload*) | **Combo Khống chế & Kích nổ Sớm** | Duyệt Flood Fill lan truyền điện qua toàn bộ vùng Nước có khoảng cách Manhattan $\le 1$, gây Choáng 1.2s (72 tick). Dòng điện rút ngắn **50% thời gian ngòi nổ (`BombFuseTicks`)** của toàn bộ bom đang nằm trên vùng Nước đó và phá vỡ lớp Khiên tạm thời (`Aegis Elixir`) của kẻ địch. | Bù đắp việc không có sát thương trực tiếp bằng khả năng làm lệch nhịp tính toán né bom (phá vỡ *Temporal Safety* của đối thủ) và vô hiệu hóa buff phòng ngự. |
| **Nước + Băng** $\to$ **Sàn Băng & Phá Băng** (*Freeze & Shatter*) | **Combo Địa hình & Sát thương Thứ cấp** | Biến vùng Nước thành Sàn Băng ($\text{Friction} = 0$) trong 8.0s (480 tick) khiến Actor lẫn Bom bị trượt thẳng tới khi chạm vật cản. Nếu có vụ nổ Lửa hoặc tia Điện đánh trúng Sàn Băng, kích hoạt **Vỡ Băng (*Shatter*)** bắn mảnh nhọn gây 1 sát thương ra 4 ô chéo xung quanh ($(\pm 1, \pm 1)$) và trả lại vũng Nước. | Kết nối nhánh Băng với nhánh Lửa/Điện (*Economies of Scope*), biến Sàn Băng thành bẫy sát thương chữ X nếu phối hợp 2 bước. *(Quy tắc chống dồn: Mỗi Actor nhận tối đa 1 sát thương Shatter trong 1 đợt nổ)*. |

#### C. Sơ đồ Máy Trạng thái Bề mặt Ô Lưới (Tile State Machine)

```mermaid
graph TD
    Normal["NORMAL (Mặc định)"] -->|"Nổ Bom Dầu / Vỡ Thùng Dầu"| Oil["OIL (Dính Dầu / Giảm Tốc 35%)"]
    Normal -->|"Nổ Bom Nước / Vỡ Thùng Nước"| Water["WATER (Vũng Nước / Đẩy lùi 1 ô)"]
    
    Oil -->|"Gặp Tia Lửa"| Ignite["IGNITE (Bão Lửa Chuỗi - Duyệt BFS)"]
    Oil -->|"Gặp Nước (Cleanse)"| Water
    
    Ignite -->|"Sau 30 tick nổ"| Smoke["SMOKE (Khói Đen 3s - Che Fog & Ẩn Bom)"]
    Smoke -->|"Hết 180 tick"| Normal
    
    Water -->|"Gặp Tia Điện"| Electrified["ELECTRIFIED (Overload: Choáng 1.2s, -50% Ngòi Bom, Phá Khiên)"]
    Water -->|"Gặp Tia Lửa (Vaporize)"| Normal
    Water -->|"Gặp Khí Băng"| Ice["ICE (Sàn Băng 8s - Ma sát = 0, Trượt thẳng)"]
    
    Ice -->|"Bị Lửa / Điện đánh trúng"| Shatter["SHATTER (Vỡ Băng - Sát thương 4 ô chéo)"]
    Shatter --> Water
    
    Electrified -->|"Hết Hạn Điện"| Water
    Ice -->|"Hết 8s tan chảy / Bị Boss dẫm"| Water
    Water -->|"Hết 5s bốc hơi"| Normal
```

#### D. Quy chuẩn Xuất hiện Ô Nguyên tố trên Sàn Đấu (*Zero-Untelegraphed RNG*)
Để bảo đảm tính xác định và triệt tiêu yếu tố ức chế do "may rủi ngẫu nhiên dưới chân" (*RNG unfairness*), các ô nguyên tố trên sàn đấu xuất hiện theo **3 nguồn có quy luật chặt chẽ**:

1. **Nguồn 1: Thùng Phuy Nguyên Tố Cố Định trên Bản Đồ (*Elemental Barrels - 20%*):**
   * Trên bản đồ đấu, bên cạnh thùng gỗ thường (`Crate - C`), xuất hiện các **Thùng Dầu (`Barrel_Oil - O`)** và **Thùng Nước (`Barrel_Water - W`)** đặt tại các vị trí đối xứng gương.
   * Thùng Phuy hoạt động như chướng ngại vật mềm: Khi bị tia bom phá hủy, thùng vỡ tung và tràn nguyên tố ra **vùng chữ thập 5 ô (tâm và 4 ô kề cạnh)**. Người chơi chủ động quyết định thời điểm kích nổ thùng phuy để giăng bẫy chiến thuật.
2. **Nguồn 2: Mạch Địa Chấn Nguyên Tố (*Elemental Vents / Geysers - 10%*):**
   * Tại một số ô đặc biệt trên sàn đấu (các màn chuyên biệt như Stage 2, 4 hoặc Map đối kháng nâng cao), có các **Lỗ Thông Khí Địa Chấn (`Vent - V`)**.
   * Hoạt động theo chu kỳ xác định: Cứ sau mỗi $T_{\text{vent}} = 600\text{ tick}$ ($10.0\text{s}$), Vent sẽ phun trào Dầu hoặc Nước ra ô đó và 4 ô kề cận.
   * **Tín hiệu Báo trước Cố định (*Telegraphed Warning*):** Trong 60 tick ($1.0\text{s}$) trước khi phun trào, ô Vent sẽ rung chuyển mạnh và bốc hơi sủi bọt để người chơi nhận biết, chủ động né tránh hoặc lùa đối phương vào bẫy. **Tuyệt đối không phun trào ngẫu nhiên không báo trước!**
3. **Nguồn 3: Chủ Động từ Người Chơi & Bom (*Player-Driven Dynamics - 70%*):**
   * Đây là nguồn nguyên tố chủ đạo trong trận đấu: Bom của Ignis (rải Dầu sau mỗi chu kỳ), Bom của Aqua (để lại Nước khi nổ), Bom Nguyên Tố Kép (`DualElementDecorator`), và kỹ năng đặc thù của nhân vật.

---

## CHƯƠNG 3: HỆ THỐNG NHÂN VẬT GIẢ KIM & KỸ NĂNG ĐẶC TRƯNG

### 3.1. Đối chiếu Phản biện Học thuật: "Bom là Cốt Lõi, Kỹ Năng là Đột Biến"
Theo slide *Gameplay & Game Balance*:
1. **Nguy cơ spam kỹ năng biến game thành MOBA:** Nếu thời gian hồi chiêu quá ngắn (8s–12s), người chơi sẽ liên tục bấm chiêu, làm lu mờ nghệ thuật di chuyển, khép góc và gài bẫy ngòi nổ truyền thống của dòng game đặt bom. Kỹ năng phải là **"Con Át Chủ Bài Đột Biến (*Tactical Trump Card*)"** với thời gian hồi chiêu dài (16s–24s), đòi hỏi tính toán thời cơ chuẩn xác.
2. **Cơ chế Hấp Thụ Tro Tàn (*Ash Siphon - Anti-Turtle*):** Để tránh việc người chơi chạy trốn vào góc chỉ để chờ hồi chiêu, game bổ sung cơ chế: **Mỗi khi quả bom của người chơi phá vỡ 1 thùng gỗ mềm (`Crate`), thời gian hồi chiêu kỹ năng được giảm ngay 1.0s (60 tick)**. Người chơi muốn dùng chiêu nhiều lần bắt buộc phải chủ động đặt bom di chuyển mạo hiểm.
3. **Chặn các góc biên cực đoan (*Anti-Abuse Safeguards*):**
   * *Zephyr:* Đặt sàn ngòi nổ sau va chạm `MinFuseAfterImpact = 12 tick` ($0.2\text{s}$). Dù giảm 30 tick ngòi nổ, quả bom không bao giờ nổ ngay lập tức, đảm bảo nạn nhân luôn có cửa sổ phản xạ tối thiểu.
   * *Terra:* Trụ Thu Lôi cho phép Actor bước xuyên qua với tốc độ giảm 50% (`Permeable Slow`), hoặc trụ sẽ lập tức vỡ vụn nếu bị Actor cố tình bước đè lên từ cự ly 0 ô; triệt tiêu hoàn toàn mánh khóe cắm trụ nhốt đối thủ vào góc chết.
   * *Aqua:* Thêm cờ `hasBeenCryoFrozen: bool` trong `BombState`. Mỗi quả bom chỉ được đóng băng ngòi nổ tối đa 1 lần duy nhất trong suốt vòng đời, loại bỏ bẫy kéo dài vô hạn (*Infinite Stalling*).

### 3.2. Danh mục 4 Lớp Nhân vật Giả Kim Chuẩn hóa (*Just-Broken Symmetry*)

| Mã & Tên Nhân vật | Vai trò & Chỉ số Cơ sở (PvP Chuẩn hóa `HP = 1`) | Ưu điểm & Kỹ năng Bị động (*Passive*) | Nhược điểm Bù trừ (*Compensating Factor*) | Kỹ năng Chủ động (*Active Skill*) — Con Át Chủ Bài Đột Biến | Cooldown Chuẩn & Tick | Mở khóa (PvE) |
| :--- | :--- | :--- | :--- | :--- | :---: | :--- |
| **`CHAR_IGNIS`**<br><br>**Hỏa Giả Kim** | **Phá hủy / Kiểm soát vùng**<br><br>`HP=1`, `Move=15`, `Range=3`, `Quota=1` | **Hỏa Thể:** Khởi đầu tầm nổ dài hơn (`Range = 3`) và miễn giảm tốc trên Dầu. Quả bom đặt ra sau mỗi 8s (480 tick) tự động rải 1 ô Dầu tại tâm nổ. | **Đơn Độc:** Hạn mức trần số bom (`MaxQuota`) bị giảm đi 1 so với các nhân vật khác (khó đặt nhiều bom liên tiếp). | **Hỏa Xung (*Flame Burst*):** Phát xung nhiệt bán kính 1.5 ô: **đẩy lùi nhẹ kẻ địch/bom kề bên ra 1 ô** VÀ kích nổ tức thì mọi vũng Dầu trong vùng. *(Tự vệ hữu hiệu ngay cả khi chưa có Dầu)*. | **16s**<br>(960 tick) | Mặc định (0 Gold) |
| **`CHAR_ZEPHYR`**<br><br>**Phong Giả Kim** | **Cơ động / Đột kích**<br><br>`HP=1`, `Move=13` (Nhanh), `Range=1` (Ngắn), `Quota=2` | **Phong Hành:** Tốc độ di chuyển nhanh nhất game (`13 tick/ô` $\approx 4.62\text{ ô/s}$) và miễn trượt mất kiểm soát trên Sàn Băng. | **Hơi Thở Ngắn:** Bán kính nổ khởi đầu chỉ có `1 ô` (*Fastest Move, Low Range*); cần nhặt thêm item hoặc dựa vào đẩy bom để tấn công xa. | **Lốc Xoáy (*Gale Force*):** Thổi bay quả bom hoặc vũng nguyên tố trước mặt trượt thẳng 3 ô; nếu bom va vào tường/kẻ địch sẽ giảm 0.5s (30 tick) ngòi nổ, sàn tối thiểu chạm đáy là 12 tick ($0.2\text{s}$). | **18s**<br>(1080 tick) | Vượt Màn 1 (400 Gold) |
| **`CHAR_TERRA`**<br><br>**Thiết Lôi Giả Kim** | **Phòng thủ / Phản đòn**<br><br>`HP=1` (+1 Khiên Lôi nạp lại), `Move=16` (Chậm), `Range=2`, `Quota=1` | **Giáp Tĩnh Điện:** Có sẵn 1 lớp **Khiên Lôi** chặn 1 lần sát thương (khi vỡ cần 25s / 1500 tick không nhận sát thương để tự nạp lại — *Impermanence*); giảm 50% thời gian Choáng. | **Trọng Giáp:** Tốc độ bước đi chậm nhất (`16 tick/ô` $\approx 3.75\text{ ô/s}$). Khi Khiên Lôi bị vỡ, tốc độ trở về `15 tick/ô`. | **Trụ Thu Lôi (*Lightning Rod*):** Cắm 1 Trụ Thu Lôi tại ô trước mặt (tồn tại 4s / 240 tick): **chặn đứng tia nổ bom**, hút tia nổ về trụ và truyền điện xuống toàn bộ vùng Nước chạm trụ. Actor bước qua được (giảm tốc 50%, không bị nhốt). | **24s**<br>(1440 tick) | Vượt Màn 3 (800 Gold) |
| **`CHAR_AQUA`**<br><br>**Thủy Hàn Giả Kim** | **Khống chế / Hỗ trợ Co-op**<br><br>`HP=1`, `Move=15`, `Range=2`, `Quota=2` | **Thủy Triều:** Đi trên Nước được tăng 10% tốc độ; bom nổ luôn để lại 1 ô Nước tại đúng tâm đặt bom. | **Ngòi Ẩm:** Thời gian ngòi nổ bom tiêu chuẩn lâu hơn 15 tick (`135 tick` thay vì `120 tick` — cho đối thủ nhiều thời gian né hơn). | **Hàn Khí (*Cryo Pulse*):** Phóng luồng khí lạnh 2 ô phía trước, **đóng băng tức thì mọi ô Nước thành Sàn Băng** và đóng băng ngòi nổ của quả bom trúng chiêu thêm 2 giây (120 tick). Mỗi bom chỉ được đóng băng 1 lần duy nhất. | **20s**<br>(1200 tick) | Vượt Màn 2 (600 Gold) |

* **Đồng bộ Nhịp Kỹ năng & Giảm Hồi Chiêu:** Kỹ năng chủ động chỉ kích hoạt khi nhân vật đứng tại tâm ô (`stepProgress == 0`). Mỗi lần bom phá 1 thùng mềm, giảm ngay 60 tick ($-1.0\text{s}$) hồi chiêu qua cơ chế Hấp Thụ Tro Tàn.
* **Chuẩn hóa PvP Tuyệt đối:** Trong chế độ PvP Local, cả 4 nhân vật đều mở khóa sẵn để người chơi tự do lựa chọn chiến thuật đối kháng công bằng (*Zero-Gate PvP*).

---

## CHƯƠNG 4: KIẾN TRÚC TỔNG THỂ & CÁC MẪU THIẾT KẾ HỌC THUẬT

### 4.1. Sơ đồ Kiến trúc 5 Phân tầng Phân rã

```mermaid
graph TD
    subgraph Presentation_Layer ["1. Presentation Layer (Dev B)"]
        UI["UI / HUD / Shop / Auth Views"]
        Audio["Audio Presenter (SFX / Music / Reactive Jingles)"]
        Render["Grid & Actor View Interpolator"]
        Overlay["F1 AI Vision & Heatmap Overlay"]
    end

    subgraph Controller_Layer ["2. Controller & Input Layer (Dev B)"]
        InputLatch["InputLatchBuffer (Update -> FixedUpdate)"]
        BotAI["Bot Controller (Influence Map + A* + Fair-Play Safety)"]
        BossAI["Boss Controller (Hierarchical State Machine)"]
    end

    subgraph Bootstrap_Layer ["3. Application & Coordinator (Dev A)"]
        Boot["GameBootstrap & FixedTickRunner (60Hz)"]
        SaveMgr["AccountProfileService & Atomic Storage"]
        ShopEco["Economy, Shop & Loadout Service"]
    end

    subgraph Simulation_Layer ["4. Deterministic Core Simulation (Dev A)"]
        Sim["RoundSimulation (StepRound)"]
        Combat["Blast, Chain & BFS Queue Resolver"]
        Elements["Tile State Machine (2-Way Reactive Matrix)"]
        Grid["Grid & Entity State Manager"]
    end

    subgraph Contracts_Layer ["5. Shared Contracts & Data (Dev A & B)"]
        Contracts["Value Structs, Enums, Snapshots, Events, Configs"]
    end

    UI --> Boot
    InputLatch --> Boot
    BotAI --> Boot
    BossAI --> Boot
    Boot --> Sim
    Boot --> SaveMgr
    Boot --> ShopEco
    Sim --> Combat
    Sim --> Elements
    Sim --> Grid
    Sim --> Contracts
    Combat --> Contracts
    Elements --> Contracts
    BotAI --> Contracts
    BossAI --> Contracts
    SaveMgr --> Contracts
    ShopEco --> Contracts
    Boot --> Render
    Boot --> Audio
    Boot --> UI
    Boot --> Overlay
```

### 4.2. Đặc tả Trách nhiệm 12 Hệ thống Cốt lõi

| STT | Hệ thống (Module) | Owner | Mục đích & Trách nhiệm | Đầu vào (Inputs) | Đầu ra (Outputs) | Dữ liệu Quản lý |
| :---: | :--- | :---: | :--- | :--- | :--- | :--- |
| 1 | Gameplay & Input Latch | Dev B | Đọc phím tại `Update()`, chốt cạnh sang `FixedUpdate()`, quản lý đệm lệnh `InputBufferTicks` | Phím `KB-01`, Focus | `InputFrame` mỗi tick | `pendingEdgeFlags`, `HeldDirections` |
| 2 | Combat, Blast & Elements | Dev A | Xử lý ngòi nổ, nổ dây chuyền với tập `visitedBombs`, kích hoạt phản ứng 2 chiều BFS/Flood Fill/Shatter | `WorldState`, `BombState[]`, `TileState` | `CombatEvents`, sát thương, đổi trạng thái ô | `BombState[]`, `ActiveFlames`, `ElementalGrid` |
| 3 | Map, Obstacles & Drops | Dev A | Khởi tạo lưới 13×11, kiểm tra đường thoát spawn, quản lý Thùng Phuy, Mạch Địa Chấn và sinh vật phẩm | `MapData`, tọa độ thùng phá hủy | `CellKind[,]`, `DroppedItemState[]` | Lưới 13×11, danh sách vật phẩm trên sàn |
| 4 | Bot & Boss AI | Dev B | Điều khiển Bot (Influence Map + $A^*$ + Fair-Play Smoke Safety) và Boss (HSM 3x3 Heavy) | `WorldSnapshot`, `DangerForecast` | `MoveIntent`, `PlaceBombIntent`, `SkillIntent` | `BotBrainState`, `InfluenceHeatmap`, `BossState` |
| 5 | Stage & Difficulty | Dev A | Quản lý cấu hình màn chơi (Stage 1–5), áp dụng công thức scaling chỉ số cho Bot và Boss | `StageId`, `StageConfig` | `MatchConfig` gắn hệ số độ khó | `StageCatalog`, trạng thái mở khóa màn |
| 6 | Account, Auth & Persistence | Dev A | Đăng ký, đăng nhập hồ sơ cục bộ (SHA-256), kiểm tra toàn vẹn HMAC và lưu file nguyên tử | Tên hồ sơ, mã PIN, `AccountProfileData` | Kết quả xác thực, file `.json` bền vững | `AccountProfileData`, `SessionToken` |
| 7 | Economy & Bounty Calculator | Dev A | Tính điểm Score, Vàng, Shard và quản lý Hợp đồng Thử thách Luyện kim Tuần hoàn | `MatchSummary`, `StageRewardConfig` | `RewardReceipt` gắn `matchInstanceId` | Số dư Gold, EventShards, `processedMatchIds` |
| 8 | Inventory, Characters & Cosmetics | Dev B | Quản lý 4 lớp nhân vật, trang phục reactive VFX/SFX, kiểm tra điều kiện Loadout trước trận | `AccountProfileData`, yêu cầu Equip | `EquippedLoadout` cho `StartRound` | `ownedCharacterIds`, `ownedSkinIds`, `equippedLoadout` |
| 9 | Alchemical Loadout & Run Decorators | Dev A | Quản lý 3 Khe Cổ Ngữ (Belt Slots) tại Xưởng và chuỗi Decorator tại Trạm Chưng Cất giữa tầng hầm ngục | `EquippedRunes`, `ActiveDecorators`, BaseStats | `FinalActorStats`, `IBombBehavior` | Danh sách Cổ Ngữ trang bị, Decorator theo Run |
| 10 | Events & Event Exchange | Dev A | Quản lý nhiệm vụ tích lũy Tinh thể Philosopher's Shard và đổi vật phẩm tại quầy Sự kiện | Số dư `EventShards`, `ExchangeRecipeId` | Vật phẩm/Trang phục sự kiện mở khóa | Bảng quy đổi sự kiện, giới hạn đổi |
| 11 | UI, HUD & Debug Presentation | Dev B | Hiển thị Menu, Shop, HUD (Timer, HP, Quota, CD Kỹ năng), màn hình Kết quả, phím F1 Debug Overlay | `WorldSnapshot`, `EventBatch`, `AccountData` | Giao diện 1280×720, hiển thị Heatmap | Trạng thái Focus Menu, cờ bật Overlay |
| 12 | Configuration & Data Validation | Dev A | Nạp và kiểm tra tính hợp lệ của CFG-02, KB-01, MAP-01..05 trước khi bắt đầu trận | ScriptableObject / JSON config files | Kết quả `ValidationResult` | `GameConfig`, `MapCatalog` |

### 4.3. Kiến trúc Chốt Input Chống Nuốt Phím (`InputLatchBuffer`)
```csharp
// Minh họa kiến trúc chốt Input trong Unity C# (Thuộc Module Controllers/Input - Dev B)
public sealed class InputLatchBuffer 
{ 
    private Direction _heldDirectionP1; 
    private Direction _heldDirectionP2; 
    private bool _bombEdgeLatchedP1; 
    private bool _bombEdgeLatchedP2; 
    private bool _skillEdgeLatchedP1;
    private bool _skillEdgeLatchedP2;
    private bool _pauseEdgeLatched; 
 
    // Chạy mỗi Render Frame (30Hz / 60Hz / 120Hz) 
    public void SampleRenderFrameInput() 
    { 
        _heldDirectionP1 = ReadDirectionP1(); 
        _heldDirectionP2 = ReadDirectionP2(); 
 
        // Dùng phép OR-gán (|=) để không bao giờ mất cạnh nhấn ở màn hình tần số cao > 60Hz 
        _bombEdgeLatchedP1  |= Input.GetKeyDown(KeyCode.F); 
        _bombEdgeLatchedP2  |= Input.GetKeyDown(KeyCode.Slash); 
        _skillEdgeLatchedP1 |= Input.GetKeyDown(KeyCode.E);
        _skillEdgeLatchedP2 |= Input.GetKeyDown(KeyCode.Period);
        _pauseEdgeLatched   |= Input.GetKeyDown(KeyCode.Escape); 
    } 
 
    // Chạy đúng 1 lần đầu mỗi bước FixedUpdate (60Hz) 
    public InputFrame ConsumeForSimulationTick(int tickIndex) 
    { 
        var frame = new InputFrame( 
            tickIndex, 
            _heldDirectionP1, 
            _heldDirectionP2, 
            _bombEdgeLatchedP1, 
            _bombEdgeLatchedP2, 
            _skillEdgeLatchedP1,
            _skillEdgeLatchedP2,
            _pauseEdgeLatched 
        ); 
 
        // Xóa ngay lập tức các cạnh nhấn đơn để không lặp lệnh ở màn hình 30Hz
        _bombEdgeLatchedP1  = false; 
        _bombEdgeLatchedP2  = false; 
        _skillEdgeLatchedP1 = false;
        _skillEdgeLatchedP2 = false;
        _pauseEdgeLatched   = false; 
        return frame; 
    } 
 
    public void ClearAllOnFocusLost() 
    { 
        _heldDirectionP1 = Direction.None; 
        _heldDirectionP2 = Direction.None; 
        _bombEdgeLatchedP1  = false; 
        _bombEdgeLatchedP2  = false; 
        _skillEdgeLatchedP1 = false;
        _skillEdgeLatchedP2 = false;
        _pauseEdgeLatched   = false; 
    } 
}
```

### 4.4. Mẫu Thiết kế Decorator Pattern & Quy chuẩn Zero-GC Allocation `[CHUẨN HÓA VẬN HÀNH - V2.7]`
Để giảm allocation trong StepRound 60Hz, kiến trúc `Decorator` đề xuất interface NonAlloc. Mục tiêu 0 B chỉ được xác nhận sau warm-up, trên tải và scope profiler đã chốt; cần chứng minh dung lượng buffer, overflow, reentrancy và platform/backend trước khi triển khai:

```mermaid
classDiagram
    class IBombBehavior {
        <<interface>>
        +OnPlaced(Tile origin)
        +GetExplosionTilesNonAlloc(Tile origin, Span~Tile~ resultsBuffer) int
        +OnExplode(ReadOnlySpan~Tile~ affectedTiles)
    }

    class StandardBomb {
        +int range
        +GetExplosionTilesNonAlloc(Tile origin, Span~Tile~ resultsBuffer) int
        +OnExplode(ReadOnlySpan~Tile~ affectedTiles)
    }

    class BombModifierDecorator {
        <<abstract>>
        #IBombBehavior wrappedBomb
        +GetExplosionTilesNonAlloc(Tile origin, Span~Tile~ resultsBuffer) int
        +OnExplode(ReadOnlySpan~Tile~ affectedTiles)
    }

    class CrossShapeDecorator {
        +GetExplosionTilesNonAlloc(Tile origin, Span~Tile~ resultsBuffer) int
    }

    class KnockbackDecorator {
        +float force
        +OnExplode(ReadOnlySpan~Tile~ affectedTiles)
    }

    class DualElementDecorator {
        -bool isEvenBomb
        +OnPlaced(Tile origin)
        +OnExplode(ReadOnlySpan~Tile~ affectedTiles)
    }

    IBombBehavior <|.. StandardBomb
    IBombBehavior <|.. BombModifierDecorator
    BombModifierDecorator <|-- CrossShapeDecorator
    BombModifierDecorator <|-- KnockbackDecorator
    BombModifierDecorator <|-- DualElementDecorator
    BombModifierDecorator o-- IBombBehavior
```

**Mã nguồn C# Minh họa Tối ưu Hóa Không Rác Bộ Nhớ (Zero-GC):**
```csharp
// Bộ đệm tĩnh được cấp phát trước 1 lần duy nhất trong Simulation Runner (Không sinh GC)
private static readonly Tile[] s_tileBuffer = new Tile[64];
private static readonly Queue<int> s_blastQueuePool = new(32);
private static readonly HashSet<int> s_visitedBombsPool = new(32);

// Trong mỗi tick mô phỏng khi kích nổ:
public void ResolveExplosion(IBombBehavior bomb, Tile origin)
{
    // Sử dụng Span<Tile> trỏ trực tiếp vào bộ đệm tĩnh có sẵn:
    int count = bomb.GetExplosionTilesNonAlloc(origin, s_tileBuffer.AsSpan());
    ReadOnlySpan<Tile> affectedSpan = s_tileBuffer.AsSpan(0, count);
    
    // Gọi thực thi chuỗi phản ứng mà không cấp phát List hay Array mới trên Heap
    bomb.OnExplode(affectedSpan);
}
```

---

## CHƯƠNG 5: TRÍ TUỆ NHÂN TẠO THÔNG MINH & CHẾ ĐỘ TRÌNH DIỄN ĐỒ ÁN

### 5.1. Bản đồ Trọng số Nguy hiểm (Influence Map) kết hợp $A^*$ Pathfinding
AI Bot không dùng các lệnh kiểm tra va chạm cứng nhắc mà đánh giá không gian qua **Bản đồ nhiệt nguy hiểm** $D(x, y) \in [0, 1000]$ được cập nhật tại mỗi chu kỳ quyết định:
* Ô an toàn tuyệt đối: $D(x, y) = 0$.
* Ô có hiệu ứng môi trường bất lợi (vũng Dầu làm chậm, Sàn Băng trượt): $D(x, y) = 150$.
* Ô Mạch Địa Chấn đang rung chuyển cảnh báo (`Vent Warning`): $D(x, y) = 800$.
* Ô nằm trong tầm nổ của quả bom: Trọng số tỷ lệ nghịch với thời gian còn lại trước khi nổ ($t_{\text{remain}}$):
  $$D(x, y) = W_{\text{base}} \times \left(1 - \frac{t_{\text{remain}}}{T_{\text{fuse}}}\right) + W_{\text{chain}}$$
  Khi bom sắp nổ ($t_{\text{remain}} \to 0$), công thức tiến tới $W_{\text{base}}+W_{\text{chain}}$; muốn đạt 1000 phải chọn hệ số tương ứng. Cấm ô theo thời gian là quy tắc riêng của forecast, không suy từ một penalty hữu hạn. Hệ số, clamp và tie-break chờ feature contract.

### 5.2. Nhận Thức Công Bằng trong Khói Đen (*Fair-Play AI Fog-of-War*) `[CHUẨN HÓA VẬN HÀNH - V2.7]`
Để đảm bảo tính trung thực và công bằng giữa AI và người chơi:
1. Khi một ô mang trạng thái **Khói Đen (`isConcealedInSmoke = true`)**, Bot **bị tước quyền đọc thông tin ngòi nổ chính xác** của quả bom nằm bên trong khói (trừ khi Bot đã đứng kề ô đó $\le 1$ ô từ trước khi khói xuất hiện — cơ chế *Memory Latch*).
2. Ô Khói Đen được gán một trọng số rủi ro nghi vấn cố định $D(x, y) = 350$.
3. Thuật toán $A^*$ sẽ ưu tiên chọn lộ trình an toàn lộ thiên thay vì đi tắt qua khói. Nếu bị ép buộc phải bước vào khói, Bot chuyển sang trạng thái **Thận Trọng (*Cautious Probe*)**, bước chậm và không bao giờ "bắt bài" vị trí bom tàng hình của người chơi.

### 5.3. Chế độ Trực quan hóa Debug Overlay (Phím tắt F1) `[ĐÃ KIỂM CHỨNG HỌC THUẬT]`
Để phục vụ buổi bảo vệ đồ án Kỹ thuật Phần mềm, hệ thống tích hợp phím tắt **`F1`** kích hoạt **AI Vision Overlay**:
* Các ô sàn hiển thị dải màu trực quan từ **Xanh lá (An toàn - Trọng số 0)** $\to$ **Vàng (Nguy cơ thấp)** $\to$ **Đỏ rực (Tử địa - Trọng số 1000)** kèm chỉ số số nguyên $D(x, y)$ in nhỏ tại góc ô.
* Các ô Khói Đen hiển thị màu Tím Xám biểu thị vùng nghi vấn $D=350$ trong hệ thống AI.
* Đường dẫn tìm kiếm của $A^*$ hiển thị bằng đường kẻ vector nối các ô mục tiêu.

---

## CHƯƠNG 6: HỆ THỐNG KINH TẾ, TIỀN TỆ VÀ PHẦN THƯỞNG

### 6.1. Phân biệt Ba Nhóm Giá trị Kinh tế

| Loại giá trị | Tên trong Game | Vai trò & Mục đích | Cách nhận | Cách tiêu / Sử dụng | Giới hạn & Lưu trữ |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **A. Điểm số (Score)** | Điểm Khảo Hạch (Trial Score) | Đánh giá hiệu suất chiến đấu trong một màn chơi và xếp hạng thành tích (C, B, A, S) | Phá thùng, tiêu diệt Bot, gây sát thương/hạ Boss, hoàn thành nhanh, giữ còn nhiều máu | Không thể tiêu dùng như tiền. Dùng để quy đổi một phần sang thưởng hiệu suất cuối màn và lưu Kỷ lục cá nhân (HighScore) | Reset về 0 đầu mỗi màn; chỉ lưu BestScore mỗi màn trong hồ sơ tài khoản |
| **B. Tiền tệ thông thường (Soft Currency)** | Vàng Giả Kim (Aether Gold) | Tiền tệ kinh tế chính tạo động lực chơi lại và phát triển nhân vật | Nhận sau khi hoàn thành màn chơi (hoặc nhận mức hỗ trợ tối thiểu khi thua hợp lệ) theo công thức mục 6.2 | Mua Trang phục (Cosmetics), Mở khóa Nhân vật PvE và Mua/Nâng cấp Cổ Ngữ tại Xưởng | Số nguyên không âm, trần tối đa MaxGold = 999,999; lưu bền vững trong `AccountProfileData` |
| **C. Vật phẩm sự kiện (Event Tokens)** | Tinh Thể Giả Kim (Philosopher's Shard) | Đơn vị tích lũy đặc biệt từ thử thách khó/Boss để đổi phần thưởng độc quyền | Rơi ra khi phá Thùng Cổ Vật, lần đầu hạ Boss mỗi màn, đạt hạng S, hoặc **Thử Thách Luyện Kim Tuần Hoàn** | Đổi Trang phục Huyền thoại có hiệu ứng Phản hồi Kỹ năng tại quầy Event Exchange (tách biệt hoàn toàn với Aether Gold) | Số nguyên không âm, trần MaxShards = 9,999; quản lý riêng trong `AccountProfileData`, không tự hết hạn (do game Offline) |

### 6.2. Công thức Tính Điểm số và Thử Thách Luyện Kim Tuần Hoàn `[CHUẨN HÓA VẬN HÀNH - V2.7]`

#### A. Công thức Điểm số trong màn (MatchScore)
$$S_{\text{total}} = (N_{\text{crate}} \times 20) + (N_{\text{bot}} \times 250) + (N_{\text{boss}} \times 1000) + (N_{\text{item}} \times 50) + \mathbb{I}_{\text{win}} \times (T_{\text{remain}} \times 5 + \text{HP}_{\text{remain}} \times 150)$$

#### B. Công thức Tính Tiền thưởng Aether Gold (GoldReward)
$$\text{GoldReward} = \left\lfloor (R_{\text{base}}(s) + R_{\text{score}} + R_{\text{kill}} + R_{\text{boss}}(s) + R_{\text{obj}}) \times M_{\text{outcome}} \times M_{\text{repeat}}(s) \right\rfloor$$

#### C. Thử Thách Luyện Kim Tuần Hoàn (*Alchemical Bounty Trials* - Giải quyết Thiếu hụt Shard)
Để triệt tiêu hoàn toàn nguy cơ người chơi bị "kẹt tiến trình" không thể mua đủ cả 2 món huyền thoại (tổng chi phí 20 Shards):
* Sau khi người chơi đã mở khóa và hoàn thành Màn 5 lần đầu, hệ thống kích hoạt bảng **Hợp Đồng Thử Thách Luyện Kim**:
  * *Hợp đồng 1 (Tốc Chiến):* Hạ gục Boss Ignis Rex trong vòng $\le 90\text{s}$.
  * *Hợp đồng 2 (Vô Thương):* Hoàn thành Màn 5 mà không chịu bất kỳ lần sát thương nào (No-Damage Clear).
  * *Hợp đồng 3 (Khổ Luyện):* Đánh bại Boss mà không lắp bất kỳ Cổ Ngữ nào vào Loadout Slots (Zero-Loadout Challenge).
* Mỗi lần hoàn thành một Hợp đồng Thử thách thành công, người chơi nhận thưởng cố định **$+1\text{ Philosopher's Shard}$** (lặp lại không giới hạn). Vừa tạo chiều sâu thử thách Endgame, vừa đảm bảo tính bền vững cho hệ thống kinh tế.

### 6.3. Quy tắc Chốt Thưởng và Tính Bất biến (`matchInstanceId`)
Mỗi trận đấu sinh một mã GUID duy nhất `matchInstanceId`. Kết quả chỉ được chốt đúng 1 lần khi chuyển sang trạng thái `Results`. Hệ thống đề xuất lưu 50 `processedMatchIds` gần nhất để chặn cộng trùng gần đây. Giới hạn 50 không chứng minh chặn replay cũ vô hạn; chính sách idempotency bền vững cần chốt cùng persistence.

---

## CHƯƠNG 7: TRANG PHỤC, NHÂN VẬT VÀ CỬA HÀNG GIAO DỊCH

### 7.1. Hệ thống Trang phục & Phản hồi Kỹ năng (Reactive Cosmetics)
Tuân thủ tuyệt đối nguyên tắc **No Pay-to-Win**: Mọi trang phục nhân vật và hiệu ứng vỏ bình bom chỉ thay đổi hình ảnh hiển thị (Sprite/VFX/SFX), không làm thay đổi Hitbox hay thông số chiến đấu.

| Mã Vật phẩm | Tên Trang phục / Trang trí | Loại | Giá mở khóa | Nguồn mở khóa | Hiệu ứng Đặc biệt |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `SKIN_ALC_DEFAULT` | Áo Choàng Học Việc (Lam / Đỏ) | Character Skin | Mặc định (0) | Tạo tài khoản | Trang phục khởi đầu |
| `SKIN_ALC_EMERALD` | Giả Kim Thuật Sư Lục Bảo | Character Skin | $300\text{ Gold}$ | Cửa hàng Vàng | Hiệu ứng vạt áo phát sáng lục |
| `SKIN_ALC_CRIMSON` | Pháp Sư Lửa Đỏ Thẫm | Character Skin | $600\text{ Gold}$ | Cửa hàng Vàng | Vệt khói đỏ khi bước chạy |
| `SKIN_ALC_OCEAN` | Học Giả Thủy Triều | Character Skin | $500\text{ Gold}$ | Cửa hàng Vàng | Gợn sóng nước dưới chân |
| `BOMB_SKIN_ARCANE` | Bình Thủy Tinh Tinh Vân | Bomb Visual | $450\text{ Gold}$ | Cửa hàng Vàng | Tinh vân xoay tròn trong bình |
| `SKIN_ALC_AURORA` | **Đại Giả Kim Hoàng Kim** | Character Skin | $12\text{ Shards}$ | Quầy Sự Kiện | **Reactive VFX/SFX (Chroma Burst)** |
| `BOMB_SKIN_SOLAR` | **Bình Nổ Thái Dương** | Bomb Visual | $8\text{ Shards}$ | Quầy Sự Kiện | **Reactive VFX/SFX (Chime Jingle)** |

* **Phản hồi Chuỗi Kỹ năng:** Khi người chơi kích hoạt chuỗi phản ứng nguyên tố liên thông $\ge 4\text{ ô}$, trang phục `SKIN_ALC_AURORA` và bom `BOMB_SKIN_SOLAR` phát hào quang Chroma rực rỡ kèm tiếng chuông Jingle độc bản (*Mastery Reward*).

### 7.2. Quy tắc Giao dịch Cửa hàng 6 Bước Nghiêm ngặt
1. Idempotency Check $\to$ 2. Duplicate Guard $\to$ 3. Balance Check $\to$ 4. Staged Mutation $\to$ 5. Atomic Disk Commit $\to$ 6. Commit or Rollback.

---

## CHƯƠNG 8: HỆ THỐNG NÂNG CẤP CỔ NGỮ VÀ BIẾN THỂ BOM HẦM NGỤC

### 8.1. Hệ thống "Khe Trang Bị Cổ Ngữ (Alchemical Loadout Slots)"
* Mỗi nhân vật khi bước vào một màn chơi PvE chỉ có **tối đa 3 Ô Dung Lượng (*Memory / Belt Slots*)**.
* Các nâng cấp tại Xưởng Giả Kim được thiết kế thành **Bình Cổ Ngữ (Alchemical Runes)**. Người chơi dùng `Aether Gold` để mua và nâng cấp, trước trận đấu chọn kết hợp sao cho **tổng dung lượng $\le 3\text{ Slots}$**:

| Mã Cổ Ngữ | Tên Bình Cổ Ngữ | Dung lượng chiếm dụng | Tác dụng Gameplay theo Cấp (L) | Cấp tối đa ($L_{\max}$) | Giá mở khóa / Nâng cấp | Đánh đổi Chiến lược (*Strategic Trade-off*) |
| :--- | :--- | :---: | :--- | :---: | :--- | :--- |
| `UPG_BOOTS` | **Giày Thủy Ngân** | **1 Ô Slot** | Giảm $-1\text{ tick/ô}$ di chuyển ($15 \to 14\text{ tick/ô}$) | $L_{\max} = 1$ | $250\text{ Gold}$ | Chiếm ít chỗ, tăng linh hoạt né góc hẹp; nhưng không tăng khả năng tấn công |
| `UPG_POWDER` | **Bột Hỏa Tinh** | **1 Ô Slot** | Tăng $+1\text{ ô}$ bán kính tia lửa bom | $L_{\max} = 1$ | $300\text{ Gold}$ | Tăng tầm kiểm soát hành lang; buộc người chơi phải tự tìm góc né xa hơn |
| `UPG_FLASK` | **Đai Bình Kép** | **2 Ô Slots** | Tăng $+1$ hạn mức bom đặt đồng thời | $L_{\max} = 1$ | $600\text{ Gold}$ | Cho phép đặt bẫy gọng kìm; đổi lại chỉ còn đúng 1 Ô trống cho Boots hoặc Powder |
| `UPG_AEGIS` | **Giáp Giả Kim** | **2 Ô Slots** | Tăng $+1\text{ Max HP}$ trong màn PvE | $L_{\max} = 1$ | $500\text{ Gold}$ | Bảo hiểm sống sót trước Boss; đổi lại phải hy sinh Quota kép hoặc khả năng cơ động |

### 8.2. Vật phẩm Tăng Sức mạnh Tạm thời trong Màn (Temporary Items)

| Mã Vật phẩm | Tên Vật phẩm Tạm thời | Hiệu ứng trong màn | Thời hạn hiệu lực | Cộng dồn tối đa |
| :--- | :--- | :--- | :--- | :--- |
| `ITEM_TEMP_RANGE` | Bột Khuếch Tán (Catalyst Dust) | Tăng tầm nổ tạm thời $+1\text{ ô}$ | Tới khi kết thúc hiệp đấu hiện tại | Tối đa $+2\text{ ô}$ trong 1 hiệp |
| `ITEM_TEMP_SPEED` | Thuốc Gia Tốc (Haste Vial) | Giảm thời gian bước $-1\text{ tick/ô}$ | Hiệu lực trong 900 tick (15s), nhặt thêm làm mới thời gian | Không cộng dồn biên độ, chỉ làm mới thời gian |
| `ITEM_TEMP_QUOTA` | Bình Phù Phép (Spare Flask) | Tăng hạn mức đặt bom tạm thời $+1$ | Tới khi kết thúc hiệp đấu hiện tại | Tối đa $+1\text{ bom}$ trong 1 hiệp |
| `ITEM_TEMP_SHIELD` | Tinh Chất Hộ Thể (Aegis Elixir) | Tạo 1 tầng Khiên Tạm thời hấp thụ 1 lần nổ (bị phá hủy bởi tia Điện Overload) | 1200 tick (20s) hoặc tới khi nhận 1 đợt lửa/điện | Tối đa 1 tầng khiên tạm thời |

### 8.3. Pipeline Tính Chỉ số Cuối cùng (Stat Calculation Pipeline)
$$\text{FinalMoveTicks} = \text{clamp}\left(\text{BaseMoveTicks}_{\text{char}} - \mathbb{I}_{\text{slotBoot}} \cdot 1 - \mathbb{I}_{\text{hasteActive}} \cdot 1,\ 11,\ 16\right)$$
$$\text{FinalBombRange} = \text{clamp}\left(\text{BaseRange}_{\text{char}} + \mathbb{I}_{\text{slotPowder}} \cdot 1 + \text{tempRangeBonus},\ 1,\ 5\right)$$
$$\text{FinalBombQuota} = \text{clamp}\left(\text{BaseQuota}_{\text{char}} + \mathbb{I}_{\text{slotFlask}} \cdot 1 + \text{tempQuotaBonus},\ 1,\ 3\right)$$
$$\text{FinalMaxHP} = \text{clamp}\left(\text{BaseHP}_{\text{char}} + \mathbb{I}_{\text{slotAegis}} \cdot 1,\ 1,\ 3\right)$$

### 8.4. Cơ chế Trạm Chưng Cất Giả Kim Giữa Các Tầng (*Alchemical Distillation Chambers*)
Sau khi vượt qua mỗi tầng hầm ngục, người chơi được chọn 1 trong 3 biến thể bom duy trì cho run đó:
1. **Bình Khuếch Tán Chữ X (`CrossShapeDecorator`):** Nổ 4 đường chéo phạm vi 2 ô, giảm 1 ô đường thẳng.
2. **Bình Áp Suất (`KnockbackDecorator`):** Đẩy văng thùng gỗ và quái vật đi 2 ô.
3. **Bình Nguyên Tố Kép (`DualElementDecorator`):** Luân phiên đặt Bom Khởi tạo (Dầu/Nước) và Bom Kích hoạt (Lửa/Điện/Băng).

---

## CHƯƠNG 9: MÀN CHƠI, THUẬT TOÁN SINH MAP VÀ BOSS KHỔNG LỒ 3X3

### 9.1. Bản đồ Chuẩn MAP-01 và Phân bổ Thùng Phuy Nguyên Tố `[CHUẨN HÓA VẬN HÀNH - V2.7]`
Bản đồ 13 cột × 11 hàng tuân thủ quy tắc 6 lớp ưu tiên để đảm bảo tính đối xứng tuyệt đối. Bố trí thêm **Thùng Dầu (`O`)** và **Thùng Nước (`W`)** cùng **Mạch Địa Chấn (`V`)**:

```text
#############
#1...C..C..a#
#.#O#.#C#W#.#
#..C..U..C..#
#.#.#C#V#.#C#
#.C.U...U.C.#
#C#.#V#C#.#.#
#..C..U..C..#
#.#W#C#.#O#.#
#b..C..C...2#
#############
```
* `1, 2, a, b`: Vị trí xuất phát P1, P2, Bot1, Bot2 bảo đảm đường thoát 2 hướng ban đầu.
* `U`: Bốn thùng Nâng cấp cố định đối xứng tâm $(6, 5)$: $(6, 3)$, $(6, 7)$, $(4, 5)$, $(8, 5)$.
* `O, W`: Thùng Dầu (`O`) và Thùng Nước (`W`) đối xứng quay 180° qua tâm $(6, 5)$: $O(3, 2) \leftrightarrow O(9, 8)$, $W(9, 2) \leftrightarrow W(3, 8)$.
* `V`: Hai Mạch Địa Chấn tại $(7, 4)$ và $(5, 6)$ đối xứng tâm $(6, 5)$, chu kỳ 10s có rung chuyển báo trước 1s.

### 9.2. Thuật toán 4 Bước Sinh Bản đồ Tự động (Procedural Generation)
1. **Khởi tạo Khung Lưới** $\to$ 2. **Khu vực Xuất phát An toàn (Spawn Zone)** $\to$ 3. **Đào Đường Đi Xương Sống (Guaranteed Path)** $\to$ 4. **Rải Tường Mềm, Thùng Phuy & Vent (Perlin Noise)**.

### 9.3. Bảng Cấu hình Tiến trình 5 Màn chơi Chiến dịch

| Màn (Stage) | Tên Màn chơi | Cấu hình Kẻ địch | Chỉ số Kẻ địch (HP / Move / Range) | Đặc trưng Sàn Đấu | Mục tiêu Hoàn thành |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Stage 1** | Phòng Thử Sơ Cấp | $1\text{ Bot}$ (Học Việc) | HP = 1, Move = 16, Range = 2 | Bản đồ cơ bản, không có Vent | Diệt 1 Bot trong 180s |
| **Stage 2** | Hành Lang Phản Ứng | $2\text{ Bots}$ (Học Việc) | HP = 1, Move = 15, Range = 2 | Xuất hiện 2 Thùng Dầu + 2 Thùng Nước | Diệt 2 Bots trong 180s |
| **Stage 3** | Mê Cung Hỏa Thuật | $2\text{ Bots}$ (Giả Kim Sư) | HP = 2, Move = 15, Range = 3 | 2 Mạch Vent phun trào Dầu chu kỳ 10s | Diệt 2 Bots có giáp trong 180s |
| **Stage 4** | Đấu Trường Tứ Phương | **Chờ chốt encounter**: nguồn v2.7 đề xuất 3 bot, trái trần tối đa 2 bot | HP = 2, Move = 14, Range = 3, Quota = 2 là thông số nguồn, chưa duyệt cho encounter thay thế | Đầy đủ Thùng Phuy Dầu/Nước và 2 Vent Nước | Chỉ bật sau khi chốt phương án không quá 4 Actor và test lại độ khó |
| **Stage 5** | Lò Luyện Đại Homunculus | 1 Boss (Ignis Rex) + 1 bot hộ vệ **chỉ khi tính cả Boss trong trần ≤4 Actor**; co-op hai người cần xác nhận | Boss: HP = 8, Move = 14, Range = 4, Quota = 2 | Lò luyện trung tâm, sàn phun bốc hơi hỗn hợp | Hạ Boss trong 180s sau khi chốt luật Actor cap |

### 9.4. Thiết kế Trùm Cuối Ignis Rex 3×3: Kháng Trượt & Khắc Chế Phá Giáp `[CHUẨN HÓA VẬN HÀNH - V2.7]`
* **Thuộc tính Trọng Lượng Nặng (`Mass = Heavy`):**
  * Do thể tích khổng lồ $3 \times 3$, Boss **miễn nhiễm 100% với hiệu ứng trượt của Sàn Băng**.
  * Khi Boss bước chân lên ô Sàn Băng, lớp băng bị sức nặng của Boss **nghiền nát trở lại thành vũng Nước (`Ice Crushed to Water`) ngay lập tức**.
* **Cơ chế Phá Giáp Phase 1 (100% – 50% HP):**
  * Giáp Boss miễn nhiễm sát thương bom thường. Boss nhận sát thương phá giáp từ 3 nguồn:
    1. **Bão Lửa (Ignite):** Duyệt BFS nổ dầu quét trúng thân Boss.
    2. **Mạng Lưới Quá Tải (Overload):** Điện giật qua nước làm quá tải lõi năng lượng Boss.
    3. **Vỡ Băng (Shatter):** Mảnh vỡ băng bắn từ 4 góc chéo trúng hitbox $3 \times 3$ của Boss gây 1 sát thương phá giáp (đảm bảo hệ Thủy/Băng có giá trị cao trong trận Boss).
* **Phase 2 (Dưới 50% HP) — "Quá Tải Nguyên Tố":** Tăng tốc 13 tick/ô, ngòi nổ 90 tick lửa tím, kích hoạt sóng chấn động phá cột phụ.

---

## CHƯƠNG 10: ĐĂNG NHẬP CỤC BỘ VÀ BẢO VỆ DỮ LIỆU BỀN VỮNG

### 10.1. Mô hình Đa Hồ sơ Cục bộ (Local Multi-Profile Auth)
* Lưu trữ độc lập tại `Application.persistentDataPath/Profiles/profile_<accountId>.json`.
* Mật khẩu băm với muối: `passwordHash = SHA256(password + ":" + salt)`. Hỗ trợ P1 và P2.

### 10.2. Cấu trúc Dữ liệu Tài khoản (`AccountProfileData Schema`)
```json
{ 
  "schemaVersion": 3, 
  "accountId": "f47ac10b-58cc-4372-a567-0e02b2c3d479", 
  "username": "AlchemistHoa", 
  "authSalt": "9f86d081884c7d65", 
  "passwordHash": "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855", 
  "lastUpdatedUtc": "2026-11-05T14:00:00Z", 
  "currencies": { 
    "aetherGold": 650, 
    "philosopherShards": 5 
  }, 
  "inventory": { 
    "unlockedCharacters": ["CHAR_IGNIS", "CHAR_ZEPHYR", "CHAR_TERRA", "CHAR_AQUA"], 
    "ownedCosmetics": ["SKIN_ALC_DEFAULT", "SKIN_ALC_EMERALD"], 
    "equippedCharacterId": "CHAR_IGNIS", 
    "equippedCharacterSkinId": "SKIN_ALC_EMERALD", 
    "equippedBombSkinId": "BOMB_SKIN_DEFAULT" 
  }, 
  "loadoutConfig": { 
    "maxBeltSlots": 3, 
    "equippedRunes": ["UPG_BOOTS", "UPG_POWDER"] 
  }, 
  "purchasedRunes": { 
    "UPG_BOOTS": 1, 
    "UPG_POWDER": 1, 
    "UPG_FLASK": 0, 
    "UPG_AEGIS": 0 
  }, 
  "progression": { 
    "highestUnlockedStage": 3, 
    "stageRecords": { 
      "1": { "cleared": true, "bestScore": 1850, "bestRank": "S" }, 
      "2": { "cleared": true, "bestScore": 1420, "bestRank": "A" }, 
      "3": { "cleared": false, "bestScore": 450, "bestRank": "C" } 
    },
    "completedBounties": [
      "BOUNTY_STAGE5_FAST_CLEAR"
    ]
  }, 
  "settings": { 
    "masterVolume": 0.7, 
    "isMuted": false, 
    "pvpNormalizeStats": true 
  }, 
  "processedMatchIds": [ 
    "a1b2c3d4-0001-4000-8000-000000000001" 
  ], 
  "integritySignature": "7d865e959b2466918c9863afca942d0fb89d7c9ac0c99bafc3749504ded97730" 
}
```

### 10.3. Toàn vẹn dữ liệu và phục hồi lưu trữ offline
1. Chữ ký HMAC-SHA256 đề xuất $\to$ 2. Bộ lọc biên (Clamp Sanity) $\to$ 3. Quy trình ghi nguyên tử 3 bước (`.tmp` $\to$ `.bak` $\to$ `File.Replace`). Cần bổ sung quản lý khóa, migration schema, thứ tự fsync/replace theo API thực, thử lỗi đĩa và đường phục hồi trước khi bật. Dữ liệu ví dụ ở §10.2 không phải test vector.

---

## CHƯƠNG 11: TỔNG HỢP HẰNG SỐ CẤU HÌNH & TRẬT TỰ THỰC THI

### 11.1. Bảng Hằng số Cấu hình Chuẩn Dự án (`CFG-02`)

| Mã Tham số | Tên Tham số | Giá trị Chuẩn | Đơn vị | Phạm vi Điều chỉnh Cho phép |
| :--- | :--- | :---: | :---: | :--- |
| `TickRate` | Tần số mô phỏng xác định | 60 | tick / giây | Khóa cứng $60\text{ Hz}$ |
| `BaseMoveTicks` | Thời gian đi hết 1 ô cơ bản | 15 | tick / ô | $11 \dots 16\text{ tick/ô}$ |
| `InputBufferTicks` | Cửa sổ đệm lệnh rẽ/đặt bom | 6 | tick | $4 \dots 8\text{ tick}$ ($66.7 \dots 133.3\text{ ms}$) |
| `OverlapStart / End` | Cửa sổ sát thương ranh giới 2 ô | [6, 9] | tick (trên bước 15) | $[\lfloor 0.4 M \rfloor, \lceil 0.6 M \rceil]$ |
| `BombFuseTicks` | Thời gian ngòi nổ bom tiêu chuẩn | 120 | tick ($2.0\text{s}$) | $90 \dots 150\text{ tick}$ |
| `FlameDurationTicks` | Thời gian tồn tại của vùng lửa | 30 | tick ($0.5\text{s}$) | $20 \dots 45\text{ tick}$ |
| `ElementDurationTicks` | Thời gian tồn tại vũng nguyên tố | 300 | tick ($5.0\text{s}$) | $180 \dots 480\text{ tick}$ |
| `SmokeDurationTicks` | Thời gian tồn tại Khói Đen che tầm nhìn | 180 | tick ($3.0\text{s}$) | $120 \dots 240\text{ tick}$ |
| `FreezeDurationTicks` | Thời gian trơn trượt của Sàn Băng | 480 | tick ($8.0\text{s}$) | $360 \dots 600\text{ tick}$ |
| `SlideTicks` | Thời gian Actor trượt qua 1 ô băng | 8 | tick / ô | $6 \dots 10\text{ tick/ô}$ ($\approx 7.5\text{ ô/s}$) |
| `BombSlideTicks` | Thời gian Bom trượt qua 1 ô băng | 6 | tick / ô | $5 \dots 8\text{ tick/ô}$ ($10.0\text{ ô/s}$) |
| `VentPeriodTicks` | Chu kỳ phun trào của Mạch Địa Chấn | 600 | tick ($10.0\text{s}$) | $480 \dots 900\text{ tick}$ |
| `VentTelegraphTicks` | Thời gian báo hiệu sủi bọt trước khi phun | 60 | tick ($1.0\text{s}$) | $45 \dots 90\text{ tick}$ |
| `MinFuseAfterImpact` | Sàn ngòi nổ tối thiểu sau va chạm lốc xoáy | 12 | tick ($0.2\text{s}$) | $9 \dots 18\text{ tick}$ (Reaction Window) |
| `AshSiphonRefundTicks` | Giảm hồi chiêu kỹ năng mỗi khi phá 1 thùng | 60 | tick ($1.0\text{s}$) | $30 \dots 90\text{ tick}$ |
| `CD_Ignis_Ticks` | Thời gian hồi Hỏa Xung (Ignis) | 960 | tick ($16.0\text{s}$) | $720 \dots 1200\text{ tick}$ |
| `CD_Zephyr_Ticks` | Thời gian hồi Lốc Xoáy (Zephyr) | 1080 | tick ($18.0\text{s}$) | $900 \dots 1440\text{ tick}$ |
| `CD_Terra_Ticks` | Thời gian hồi Trụ Thu Lôi (Terra) | 1440 | tick ($24.0\text{s}$) | $1200 \dots 1800\text{ tick}$ |
| `CD_Aqua_Ticks` | Thời gian hồi Hàn Khí (Aqua) | 1200 | tick ($20.0\text{s}$) | $960 \dots 1500\text{ tick}$ |
| `LightningFuseReduction` | Hệ số rút ngắn ngòi nổ bom trên nước | 0.5 | tỷ lệ ngòi còn lại | $0.3 \dots 0.6$ |
| `TerraShieldRechargeTicks`| Thời gian nạp lại Khiên Lôi của Terra | 1500 | tick ($25.0\text{s}$) | $1200 \dots 1800\text{ tick}$ |
| `AquaFusePenaltyTicks` | Thời gian ngòi nổ cộng thêm của Aqua | 15 | tick ($0.25\text{s}$) | $10 \dots 30\text{ tick}$ |
| `MaxBeltSlots` | Hạn mức ô trang bị Cổ Ngữ Loadout | 3 | slots | Khóa cứng 3 slots |
| `InvulnerableTicks` | Thời gian miễn sát thương sau mất máu | 35 | tick ($0.58\text{s}$) | Luôn $> \text{FlameDurationTicks}$ |
| `RoundDurationTicks` | Thời gian tối đa của một hiệp đấu | 10800 | tick ($180\text{s}$) | $5400 \dots 14400\text{ tick}$ |

### 11.2. Trật tự Thực thi 10 Bước trong Một Tick Mô phỏng (`StepRound(k)`)
1. **Bước 1 (Expire Buffs, Smoke, Elements & Vents):** Giảm thời hạn `invulnerableTicks`, `tempBuffs`, `ElementalState`, `SmokeState`; kiểm tra chu kỳ `VentState` để kích hoạt báo hiệu hoặc phun trào; nạp lại Khiên Lôi cho Terra nếu đủ 1500 tick không chịu đòn; tính lại `FinalStats`.
2. **Bước 2 (Consume Inputs & AI Intents):** Thu thập `InputFrame` từ người chơi và lệnh từ Bot/Boss (áp dụng nhận thức công bằng trong Khói Đen $D=350$).
3. **Bước 3 (Resolve Bomb Placement & Skills):** Xét yêu cầu đặt bom và kích hoạt Active Skill theo thứ tự ActorId (Ignis phát Hỏa Xung đẩy lùi/kích dầu; Zephyr thổi lốc xoáy với sàn 12 tick; Terra cắm trụ; Aqua phóng Hàn Khí khóa ngòi 1 lần); khởi tạo `graceActorMask`.
4. **Bước 4 (Advance Movement, Ice Slide & Buffer Trigger):** Tiến `stepProgress` thêm 1 tick (hoặc theo nhịp `SlideTicks = 8` nếu `isSliding == true`); đẩy bom trượt theo nhịp `BombSlideTicks = 6`; khi Actor/Bom chạm tâm ô mới, cập nhật `cell = stepTo`, kiểm tra va chạm để dừng trượt hoặc tiếp tục trượt, xóa bit khỏi `graceActorMask` của bom đã rời, kích hoạt lệnh trong bộ đệm.
5. **Bước 5 (Snapshot Obstacles):** Chụp trạng thái tường/thùng/thùng phuy đầu đợt nổ.
6. **Bước 6 (Resolve Fuse, 2-Way Elemental Matrix & BFS):** Sử dụng các mảng tĩnh tái sử dụng (Zero-GC), đẩy bom hết giờ vào `s_blastQueuePool` với `s_visitedBombsPool`. Thực thi phản ứng 2 chiều:
   * *Bão Lửa & Khói:* Lửa gặp Dầu nổ chuỗi BFS; sinh Khói Đen 180 tick sau khi lửa tắt.
   * *Hơi Nước Rửa Trôi:* Nước gặp Dầu/Lửa dập lửa, rửa sạch dầu và đẩy lùi Actor/Bom 1 ô.
   * *Mạng Lưới Quá Tải:* Điện truyền qua Nước gây Choáng 1.2s, rút 50% thời gian ngòi nổ các bom trên vũng và phá Khiên Aegis.
   * *Vỡ Băng Shatter:* Lửa/Điện đánh trúng Sàn Băng gây 1 sát thương ra 4 ô chéo $(\pm 1, \pm 1)$ (không dồn sát thương trong 1 đợt tick) và hoàn trả lại vũng Nước.
   * Hoàn trả `activeBombCount` cho chủ bom ngay lập tức khi bom nổ.
7. **Bước 7 (Apply Crate/Barrel Destruction, Item Spawns & Ash Siphon):**
   * Chuyển thùng vỡ sang `Destroyed`; nếu là Thùng Phuy Dầu/Nước, tràn nguyên tố ra hình chữ thập 5 ô; nếu là ô $U$, sinh vật phẩm tăng sức mạnh.
   * **Kích hoạt Hấp Thụ Tro Tàn (*Ash Siphon*):** Với mỗi thùng gỗ mềm bị phá hủy bởi bom của người chơi, trừ ngay 60 tick ($-1.0\text{s}$) vào thời gian hồi chiêu kỹ năng của người chơi đó.
8. **Bước 8 (Resolve Item Pickups):** Kiểm tra Actor chạm ô vật phẩm để áp dụng hiệu ứng tạm thời.
9. **Bước 9 (Resolve Combat Damage):** Kiểm tra Actor còn sống có `invulnerableTicks == 0`: nếu ô hiệu lực (theo Boundary Overlap [6..9]) chạm vùng nổ/shatter, trừ Khiên Lôi (Terra) hoặc Khiên Aegis hoặc trừ HP và kích hoạt miễn nhiễm 35 tick.
10. **Bước 10 (Update Timer & Settlement):** Tăng `roundTick`, kiểm tra điều kiện Thắng/Thua/Hòa (sát thương Bước 9 luôn xét trước Timeout); chốt biên lai thưởng và kiểm tra Hợp đồng Thử thách khi hết trận.

---

## CHƯƠNG 12: KẾ HOẠCH TRIỂN KHAI 2 DEVELOPER & KIỂM THỬ

### 12.1. Dev A và Dev B trong bốn tuần

Lịch mục tiêu là bốn tuần, 28 ngày lịch. Giả định chưa được xác nhận: mỗi người làm năm ngày, tám giờ mỗi ngày; capacity nhóm 320 person-hours. Mỗi tuần giữ 20 giờ/80 giờ (25%) cho review, tích hợp, sửa lỗi và regression; phần phát triển còn 60 giờ/tuần, tổng 240 giờ. Nếu giờ thực khác, tính lại trước khi cam kết scope. Đây không phải bằng chứng toàn context vừa bốn tuần.

| Tuần | Dev A | Dev B | Gate và bằng chứng cần có |
| --- | --- | --- | --- |
| 1 | Contracts, map 13×11, movement, bomb, batch damage | Tick input, scene/view, menu, focus/pause | Build đúng project, fixture core, review chéo; gate chưa đánh giá |
| 2 | Bốn phản ứng, bốn class, skill, Ash Siphon | Perception, A*, temporal witness, bot, F1 | Test logic và tích hợp Must; gate chưa đánh giá |
| 3 | Replay, capacity/profiler, validation, packaging | HUD, help, SFX/Credits, input đồng thời | Đủ năm cấu hình, freeze candidate, test/review; gate chưa đánh giá |
| 4 | Sửa lỗi đo được, build sạch, report | Kiểm bàn phím thật, regression, handover | Không còn blocker/critical, mọi Must có actual/evidence; gate chưa đánh giá |

Campaign/Boss/runes, profiles/economy/shop/bounty và cosmetics/procgen là các gói Should/Could có điều kiện; không nằm sẵn trong 240 giờ phát triển core. Ngày bắt đầu, giờ/ngày thực, ngày nghỉ, actual và reviewer Dev A/B chưa được xác nhận. Xem hồ sơ thực thi để có task/effort/dependency dự kiến; tài liệu này không tự phê duyệt kế hoạch.

### 12.2. Kịch bản nguồn Game_context — namespace CTX27/TC
* **CTX27/TC-03b (graceActorMask khi đặt bom trùng ô):** Cả hai Actor bước ra bình thường không bị kẹt cứng; khi đã rời ô thì không thể bước ngược lại vào quả bom.
* **CTX27/TC-06b (Nổ dây chuyền chu trình khép kín):** Hai bom đặt cạnh nhau nổ đúng 1 lần, tập `s_visitedBombsPool` triệt tiêu đệ quy vô hạn.
* **CTX27/TC-06c (Hoàn trả hạn mức bom khi nổ sớm):** Bom bị kích nổ dây chuyền hoàn trả ngay `activeBombCount` cho chủ sở hữu tại tick đó.
* **CTX27/TC-07b (Ưu tiên sát thương trước Timeout tại tick 10800):** Sát thương diệt đối thủ ở Bước 9 xử Thắng trước khi xét Timeout ở Bước 10.
* **CTX27/TC-29 (Đồng bộ InputLatchBuffer ở màn hình 30Hz và 120Hz):** Không mất phím ở 120Hz và không lặp lệnh đôi ở 30Hz.
* **CTX27/TC-30 (Giao dịch Cửa hàng & Toàn vẹn HMAC-SHA256):** Kiểm tra lưu file nguyên tử và phát hiện sửa tay file JSON để tự động khôi phục bản sao lưu `.bak`.
* **CTX27/TC-31 (Bão Lửa Dầu + Lửa & Khói Đen):** Kích nổ 1 ô Dầu trong chuỗi 6 ô dầu liền kề; toàn bộ 6 ô nổ tức thì trong 1 tick, và sau 30 tick để lại Khói Đen trong 180 tick che khuất tầm nhìn.
* **CTX27/TC-32 (Hơi Nước Rửa Trôi - Vaporize/Cleanse):** Bom Nước nổ quét qua vùng Dầu đang cháy và ô dầu chưa cháy; dập tắt lửa tức thì, xóa sạch vũng Dầu và đẩy lùi Actor kề bên 1 ô an toàn.
* **CTX27/TC-33 (Overload Rút Ngắn Ngòi & Phá Khiên):** Tia Điện truyền qua Nước chạm quả bom đang đếm ngược ở tick 80; ngòi nổ lập tức giảm còn tick 40 và kẻ địch có khiên Aegis đứng trên nước bị hủy khiên ngay lập tức.
* **CTX27/TC-34 (Vỡ Băng Shatter Chữ X & Chống Dồn Sát Thương):** Tia lửa bom đánh trúng cụm $2 \times 2$ ô Sàn Băng; 4 ô vỡ băng cùng lúc nhưng Actor đứng giữa chỉ nhận đúng 1 sát thương duy nhất nhờ cửa sổ miễn nhiễm dồn sát thương trong cùng tick.
* **CTX27/TC-35 (Hạn Mức 3 Khe Cổ Ngữ Loadout):** Cố gắng trang bị đồng thời Đai Bình Kép (2 Slots) và Giáp Giả Kim (2 Slots) bị từ chối do vượt quá trần `MaxBeltSlots = 3`.
* **CTX27/TC-36 (Zero-GC Allocation trong 60Hz StepRound):** Chạy 6000 tick mô phỏng liên tục có nổ bom và phản ứng nguyên tố; số lượng heap allocation phát sinh đo bằng Unity Profiler bằng 0 byte.
* **CTX27/TC-37 (Fair-Play AI Perception trong Khói Đen):** Người chơi đặt bom bên trong Khói Đen; Bot cách 3 ô không có thông tin ngòi nổ, gán trọng số ô nghi vấn $D=350$ và không dự đoán trước điểm nổ.
* **CTX27/TC-38 (Sàn Ngòi Nổ Lốc Xoáy MinFuseAfterImpact = 12 tick):** Zephyr thổi quả bom chỉ còn 10 tick ngòi nổ va vào tường; ngòi nổ bị ghim cứng ở sàn 12 tick ($0.2\text{s}$) thay vì nổ ngay lập tức trong 0 tick.
* **CTX27/TC-39 (Aqua Đóng Băng Ngòi Nổ Duy Nhất 1 Lần):** Hai người chơi Aqua liên tiếp tung Hàn Khí trúng cùng 1 quả bom; quả bom chỉ nhận thêm 120 tick ở lần 1, lần 2 bị từ chối do cờ `hasBeenCryoFrozen == true`.
* **CTX27/TC-40 (Cơ Chế Hấp Thụ Tro Tàn Ash Siphon):** Ignis vừa tung Hỏa Xung (CD 960 tick), quả bom đặt ra nổ phá hủy 3 thùng gỗ mềm; thời gian hồi chiêu của Ignis lập tức giảm $3 \times 60 = 180\text{ tick}$ ($3.0\text{s}$), còn lại 780 tick.

---

Các mục trên là thiết kế mục tiêu; mọi tuyên bố triển khai, hiệu năng, an toàn bot và hoàn thành game cần kết quả test/build có môi trường, actual và evidence riêng.

## PHỤ LỤC A. Functional Specifications và truy vết

Các mã `CTX27/R-*` và `QA-Q*` là nhãn local của hồ sơ thiết kế, không cấp đè FR/TC canonical. Bảng sau bao phủ gameplay mục tiêu và mức ưu tiên; task ở đây là backlog engineering, chưa là `tasks.md` được gate. Mọi kết quả game là **Not tested** tới khi có actual/evidence.

### A.1. Requirement đến module task test

Priority M=Must MVP đề xuất; S=Should conditional; C=Could. Precondition chung:
đúng version config/KB/map đã freeze trong feature, mode và actor hợp lệ; thay đổi
state chỉ qua Simulation. Source Game_context.md trừ ngoại lệ user đã ghi trong prompt.
Task Axx/Bxx định nghĩa tại [plan](../docs/plans/master-prompt-v3-execution.md).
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

### A.2. Thiết kế test và oracle

Status chung **Not tested**, actual/evidence **chưa có**. Fixture/version/seed và
expected cần đóng vào feature trước implementation. Không tạo expected bằng cùng
helper combat/forecast đang được kiểm. Q14 cần người thật; các test khác synthetic
không thể thay nó. Mọi Q đều phải ghi environment/revision/config/command/log.

| QA / level / owner | Preconditions/data → steps | Expected và biên kiểm |
| --- | --- | --- |
| QA-Q01 unit+EditMode / A | Nạp ASCII context §9.1, map 13×11, gốc trên trái; đổi 143 tâm ô ra world và ngược; thử Up, row/spawn sai | Symbols/spawns/U/O/W/V khớp; rotate180 không khác; 143 roundtrip đúng; invalid báo lỗi. Không ép mirrorX/Y trái nguồn |
| QA-Q02 integration / B | KB §2.3A; chuyển Menu/Running/Results; inject action của hai slot và 16 tổ hợp synthetic | Routing đúng KB; Enter chỉ dùng menu; không tự thêm belt key; hai slot độc lập. Synthetic không xác minh hardware |
| QA-Q03 unit+PlayMode / B | Render 30/60/120Hz; một frame có 0 hoặc 3 tick; press-release-press; mất focus lúc held | Không tick thì giữ cạnh; ba tick chỉ giao cạnh một lần, giữ held cả ba; giữ order; focus clear/pause; resume tường minh; overflow báo lỗi |
| QA-Q04 unit / A | M=15, progress0/1/7/8/14; input trong 6 tick cuối; đổi hướng giữa bước | Đặt bom đúng origin nửa đầu hoặc đích nửa sau; không đổi hướng giữa bước; không mất/lặp press; kiểm quota/block |
| QA-Q05 unit / A | Hai Actor overlap ô bom; M=15 tại progress5/6/9/10; HP=2 | Cả hai rời được, bit clear sau rời, không tái vào; nhận damage từ đúng ô overlap; tối đa một hit/đợt và invulnerability35 tick |
| QA-Q06 unit+integration / A | Fuse1/120/135; cycle hai bom; crate chắn; đảo thứ tự bom; round10799→10800 | Mỗi bom nổ/trả quota một lần; obstacle snapshot không đổi theo thứ tự; flame30; sát thương trước kết quả/timeout; loại đồng thời xử hòa |
| QA-Q07 unit / A | Sáu ô dầu nối nhau; cleanse dầu/lửa; bom trên nước còn80 tick và Actor có shield; ice2×2 | BFS dầu cùng tick; flame30 rồi smoke180; cleanse/push1 ô đúng collision; overload80→40 một event; stun72/phá shield; Shatter tối đa1 damage/Actor và trả nước |
| QA-Q08 unit+PlayMode / A | Actor/bom vào ice; va wall/crate/bomb/Actor; vent tại599/600, warning từ540 | Actor8 và bom6 tick/ô; không đổi hướng/skill khi trượt; dừng đúng luật; barrel5 ô có bounds; vent báo trước60 tick; không RNG bất ngờ |
| QA-Q09 unit+PlayMode / A | Bốn class §3.2; cast ở tâm/giữa bước/trượt; Zephyr đẩy bom fuse10; hai Aqua tác động một bom; phá3 crate | Stats/passives/CD16/18/24/20s đúng; sàn fuse12; cryo chỉ cộng120 một lần; refund180 không âm; chuẩn PvP không rune, custom theo flag |
| QA-Q10 unit+integration / B | Route oracle có danger theo thời gian; chain/overload/slide/grace/wait; hidden fuse với/không pre-latch | A* tối ưu theo cost mô hình; witness hợp lệ từng cạnh/horizon hoặc reject; không sửa world thật; không rò hidden fuse; hazard đã biết phải được tránh |
| QA-Q11 unit+PlayMode / A | Trace10 bước; pause5s; reset20 lần; đọc snapshot giữa các tick; config sai | Order đúng §11.2; pause thêm0 tick; không stale held/bomb/timer/listener/reward; read không mutate; invalid không để state khởi tạo dở |
| QA-Q12 profiler / A | Ghi Editor/backend/máy/seed/tải; warm-up rồi chạy6000 StepRound có bom/reaction/bot | Đo0 B trong scope StepRound; tách GUI allocation; FPS có sample/ngưỡng máy riêng; overflow không resize ngầm |
| QA-Q13 PlayMode+standalone / B | Năm cấu hình Actor; build có startup scene; HUD/F1/path/help/SFX; máy không Editor và ngắt mạng | Chơi đủ hiệp/kết quả/pause/replay; heatmap0..1000 và smoke350; scene/audio/help đầy đủ; chạy offline |
| QA-Q14 physical / B | Ghi model/layout/kết nối/OS/API; 16 tổ hợp bên dưới; đổi thứ tự nhấn/nhả, lặp3 lần | Ghi từng phím nhận/mất/stuck và actual; không bảo đảm mọi bàn phím; không bắt game đi chéo; thiếu người/thiết bị thì lần chạy Blocked |
| QA-Q15 unit+UI / A | Should được bật; trang bị2+2 slot hoặc1+2; haste900/shield1200; fixtures Cross/Knockback/Dual | Rune cost tổng≤3, clamps đúng §8.3; cap/refresh tạm thời đúng; decorator deterministic/NonAlloc; custom policy rõ |
| QA-Q16 unit+disk faults / A | Should bật; hai profile; duplicate receipt; thiếu balance; crash trước/sau tmp/bak/replace; tamper | Không double reward/âm tiền; commit hoặc rollback bền vững; recovery/schema đúng; Score khác currency; bounty sau Stage5 lặp+1; không gọi HMAC là chống gian lận tuyệt đối |
| QA-Q17 integration / B | Should bật; đã quyết định encounter Stage4 và Actor cap cho Boss; Boss8HP,3×3,ice/armor | Hai phase tại50%; giáp nhận3 nguồn; nghiền ice→water; phase2 move13/fuse90; không thêm phase25%; progression đúng và không vượt cap |
| QA-Q18 assets+packaging / B | Manifest file/hash/license/import; SFX/glyph tiếng Việt; optional cosmetics; clean clone | Credits khớp file; PixelFX tái tạo được; không đóng gói font gallery quyền riêng; cosmetic không đổi stats/hitbox; đủ provenance |

## PHỤ LỤC B. Proposal, effort và rủi ro

Bốn tuần/28 ngày là lịch ràng buộc. Nếu giả định năm ngày làm việc, tám giờ/ngày/người là đúng, capacity nhóm 320 giờ, gồm 240 giờ phát triển và 80 giờ (25%) review/tích hợp/sửa lỗi/regression. Đây là envelope toàn dự án, không được cộng lại chi phí foundation/feature đã tiêu. Actual, ngày bắt đầu, thiết bị, rubric và reviewer cần được điền từ bằng chứng thật. Gói Should/Could phải estimate thêm và có gate/dừng; không cam kết toàn bộ context trong bốn tuần.

### B.1. Risk Register cập nhật

| ID | Trigger và tác động | Owner/reviewer; giảm thiểu và gate |
| --- | --- | --- |
| RISK-01 | Version Editor hai project hoặc build startup scene không sẵn; chặn kiểm chứng | Dev A/B; giữ version riêng, build smoke đúng project trước nhận Pass |
| RISK-02 | Actual giờ thấp hơn giả định 8h/ngày hoặc remaining estimate vượt 240h phát triển | Cả hai review; ledger hằng ngày, giữ 25% quality từng tuần; báo delta, không tự cắt Must |
| RISK-03 | Bàn phím thật nuốt tổ hợp P1/P2/skill | Dev B/A; thử 16 tổ hợp trên model ghi nhận, sửa KB chuẩn và regression trước baseline |
| RISK-04 | Forecast khác combat, A* không có witness hoặc AI đọc fuse ẩn | Dev B/A; oracle độc lập, test chain/smoke/slide, reject khi không có witness hoặc overflow |
| RISK-05 | Asset/font/SFX thiếu quyền hoặc không tương thích | Dev B/A; register file/hash/license và Credits đúng gói thực dùng |
| RISK-06 | Batch reaction/damage/reset sai thứ tự, duplicate event/reward | Dev A/B; fixture đảo thứ tự, 20 replay, idempotency và fault injection nếu meta bật |
| RISK-07 | 0 B StepRound hoặc p95 frame time không đạt | Dev A/B; đo profiler có tải, tối ưu sau bằng chứng, không bỏ luật Must |
| RISK-08 | Thiếu máy sạch, bàn phím, Editor đúng patch hoặc người chơi thử | Cả hai; đặt lịch sớm, ghi Blocked cho lần kiểm không thực hiện được, không suy Pass |
| RISK-09 | Stage 4 ba bot, Boss/hộ vệ vượt Actor cap hoặc độ khó không khả thi | Dev B/A; không bật Should cho tới khi encounter được chốt và test lại |

Các ID RISK-01..08 kế thừa ý nghĩa từ GDD v1.0 nhưng đã cập nhật trigger cho mục tiêu mới; RISK-09 là rủi ro mới của bản này sau khi rà ID hiện có. Mức xác suất/impact định lượng cần actual. Khi trễ: ghi nguyên nhân, cập nhật critical path, dừng Could rồi Should; thay Must hoặc deadline cần quyết định của người có quyền duyệt.


## PHỤ LỤC C. Concept, mỹ thuật, âm thanh và quyền tài nguyên

High concept, thể loại, trụ cột, bốn class và vòng chơi ở Chương 1–3 là Concept Document của bản này. Đối tượng chính là bạn bè chơi Arena trên một bàn phím; nhóm phụ là người chơi đơn với bot hoặc Campaign nếu được kích hoạt. Giả thuyết về độ dễ hiểu, cân bằng và sức hấp dẫn chưa có playtest. Không dùng ví dụ Lantern Keepers trong mẫu Word làm dữ kiện game.

Định hướng hình ảnh kế thừa GDD v1.0: pixel art 2D, ô 16×16 px/PPU16 là mục tiêu thiết kế, nhãn P1/P2/B1/B2 và hình dạng không phụ thuộc màu. Bản mục tiêu cần phân biệt rõ dầu/nước/điện/băng/khói, vùng nguy hiểm và trạng thái boss. Camera chung cố định nhìn toàn map; chữ tiếng Việt và icon phải kiểm ở 720p. Không coi art direction là asset đã tích hợp. Âm thanh đặt bom/nổ/loại/skill/element cần đi từ event đã commit, có cue hình khi mute. Nhạc, reactive cosmetics và polish là có điều kiện.

Asset register, license matrix và Credits phải gắn file/hash/nguồn/điều kiện license thực dùng; bản v1.0 §17.10 là danh mục đề xuất, không phải bằng chứng import. Bản Windows sạch phải kèm giấy phép cần thiết, hướng dẫn keyboard và known issues. Không tự kết luận quyền nhãn hiệu hoặc phát hành công khai.

## PHỤ LỤC D. Technical Specification và Level Design gate

Chương 4 và 11 mô tả kiến trúc, dữ liệu, `InputLatchBuffer`, Decorator và `StepRound(k)` mười bước. `Simulation` sở hữu state, controller/UI đọc snapshot và gửi intent; bot và người qua cùng validation. Tất cả interface/capacity/zero-allocation là thiết kế cho feature mới, không là API đã compile. Mỗi thay đổi chung cần before/after, ảnh hưởng module, migration, test và Dev A/B review chéo.

Chương 9 là Level Design mục tiêu: MAP-01 13×11 với spawn/U/O/W/V; Stage 1–5 và Boss là Should. MAP-01 của GDD v1.0 là fixture lịch sử khác nội dung, không thay nguồn. Stage 4 chưa có encounter hợp lệ dưới cap hai bot; Stage 5 phải quyết định Boss tính là Actor và cấu hình co-op. Procedural map chỉ bật sau khi có seed, validator spawn/đường đi/witness, không sinh hazard dưới chân người chơi không báo trước. Các map/stage cần ASCII hoặc dữ liệu versioned, acceptance và playtest riêng trước khi gọi hoàn chỉnh.

## PHỤ LỤC E. Những quyết định và bằng chứng còn thiếu

1. Chốt Stage 4 không quá hai bot và cách tính Boss/hộ vệ trong trần bốn Actor; đo lại độ khó sau quyết định.
2. Chốt hợp đồng kỹ thuật cho hệ số Influence Map, chính sách hard-exclude, queue input nhiều cạnh, dung lượng scratch buffers và scope profiler 0 B.
3. Chốt bảng hệ số Gold/rank, idempotency dài hạn, key/migration/recovery của profile trước khi bật economy.
4. Xác nhận giờ/ngày thực, ngày bắt đầu, rubric, môi trường test và capacity còn lại; không tự cắt Must.
5. Chạy Unity đúng version của từng project, test năm cấu hình, 16 tổ hợp phím thật trên bàn phím ghi model, build Windows sạch, profiler, playtest, license và review Dev A/B. Hiện các mục này chưa Pass.

## PHỤ LỤC F. Lịch sử và nguồn

GDD v1.0 ngày 23/10/2026 là baseline Arena lịch sử. Game_context v2.7 là nguồn gameplay mục tiêu. Master prompt v3.1 và các hồ sơ plan/QA ngày 13/11/2026 đã ghi ngoại lệ người dùng và thiết kế trace; GDD v2.7.1 hợp nhất nội dung thành tài liệu review. Không tự tạo FR/TC canonical mới trong lần biên tập này. Constitution vẫn draft; source/build/test trạng thái phải kiểm theo revision thực.
