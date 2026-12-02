# Rà soát GDD v1.0 với Game_context v2.7

Ngày rà soát: 2026-11-19. Phạm vi: **nội dung tài liệu**, không phải kiểm thử game hoặc phê duyệt thiết kế.

## 1. Nguồn và cách đọc checklist

- GDD cần rà: [bản DOCX ở root](../../Alche-Boom_GDD_v1.0.docx). SHA-256 của bản này trùng với [bản DOCX trong References](../../References/Alche-Boom_GDD_v1.0.docx); cả hai cùng ghi phiên bản 1.0, ngày 23/10/2026. [Bản Markdown](../../References/Alche-Boom_GDD_v1.0.md) được dùng để định vị mục và trích nội dung tương ứng.
- Nguồn đối chiếu: [Game_context.md](../../Game_context.md), tự ghi phiên bản 2.7 ở đầu file; [master prompt v3](../../References/Alche-Boom_Master_Prompt_v3.md) hiện ghi v3.1 và các ngoại lệ theo quyết định người dùng; [AGENTS.md](../../AGENTS.md) quy định baseline lịch sử và hai Unity project riêng.
- Tìm toàn repo không thấy năm file độc lập tên Concept Document, Proposal Document, Functional Specifications, Technical Specification, Level Design Document. Mục 4 đánh giá **độ bao phủ theo chức năng của năm loại hồ sơ**, không xác nhận đã sao chép đầy đủ từ năm file gốc chưa được cung cấp.
- `[x]` nghĩa là **đã đọc và đối chiếu mục**, không có nghĩa nội dung đã khớp. Ký hiệu: **Khớp** = cùng ý chính; **Một phần** = có nền nhưng thiếu đặc tả mới; **Lệch** = quy tắc khác; **Thiếu** = chưa có nội dung tương ứng; **Ngoại lệ** = context trái quyết định người dùng/baseline nên cần ghi sai khác, không chép nguyên.
- Các số, nhãn “đã xác minh” và TC trong context là **đặc tả nguồn**, không phải actual/Pass của game. Chưa chạy Unity, build, chơi thử hay test phần cứng trong lần rà này.

## 2. Kết luận

**GDD v1.0 chưa khớp Game_context v2.7.** GDD có cấu trúc rộng và đủ một phương án MVP Arena lịch sử, nhưng chủ động loại trừ nhiều hệ thống mà context đặt làm mục tiêu mới. Vì thế không thể đổi vài thông số rồi gọi là đồng bộ. Cần phát hành bản GDD mục tiêu mới có bảng nguồn/ngoại lệ, sau đó cập nhật FR/NFR/contract/TC/level/effort đồng thời. Không biến các đề xuất trong context thành tính năng đã triển khai hoặc đã được duyệt.

Các ngoại lệ đã được quyết định: tối đa **2 người thật + 2 bot**, tổng **≤4 Actor**; PC offline một bàn phím, không gamepad; **4 tuần/28 ngày lịch**. Context §1.2/§12.1 lại ghi 1–4 người, gamepad, bốn sprint mỗi sprint ba tuần. Context §1.3 dùng Unity 2022.3/URP, trong khi foundation `Unity/AlcheBoom/` ghim 6000.3.27f1/Built-In 2D và project `src/` khai báo 6000.6.5f1. Không gộp hoặc tự đổi version hai project.

## 3. Checklist đối chiếu từng mục của Game_context

Vị trí GDD dưới đây dùng số chương/mục trong GDD v1.0. Mọi ô `[x]` đã được kiểm tra; cột cuối ghi phần còn phải sửa hoặc lý do không thể coi là khớp.

| Đã kiểm | Context | GDD v1.0 | Kết quả và hành động |
| --- | --- | --- | --- |
| [x] | Mở đầu, nhãn trạng thái | 0.3–0.5 | **Một phần**: GDD biết tách đề xuất/triển khai; thiếu lịch sử nguồn 2.7 và ngoại lệ. Context tự xưng “chính thức” nhưng các nhãn thiết kế không chứng minh code/test. |
| [x] | 1.1 Vấn đề, ba trụ cột | 1.1–1.3, 1.8 | **Lệch**: GDD nhấn một bom/một Arena; thiếu ma trận nguyên tố, AI Influence Map và mục tiêu kiến trúc tương ứng. |
| [x] | 1.2 Thể loại, người chơi, high concept | 1.4–1.6, 2 | **Ngoại lệ**: giữ tối đa hai người thật, bàn phím; mở rộng high concept nguyên tố/co-op theo mục tiêu có điều kiện. |
| [x] | 1.3 Engine và quy chuẩn 2D | 6.3, 8.2, 12.1, 17.6 | **Ngoại lệ/Một phần**: GDD chưa khóa engine ở v1; nay phải ghi riêng hai project/version. Bổ sung world mapping, PPU và quy ước y xuống cho feature mục tiêu sau khi đối chiếu source. |
| [x] | 2.1 Core/meta loop | 3.1–3.5, 4.8, 4.12 | **Lệch**: GDD chỉ Setup→Arena→Results; thiếu profile, loadout, reward, shop, save, campaign. Gắn MoSCoW/điều kiện bật, không hứa tất cả trong MVP. |
| [x] | 2.2 Kết quả, ưu tiên timeout | 3.1, 4.6–4.7, 17.6 | **Một phần**: cùng ý damage trước kết quả và timeout 10800; thiếu quy tắc Campaign/Boss, focus/abandon/reward. Khóa biên tick bằng test. |
| [x] | 2.3 Di chuyển/đặt bom/va chạm | 4.2–4.6 | **Lệch tổng thể**: các nhánh A–E dưới đây thay đổi trực tiếp FR-02/03, MEC-01/02/03/05 và safety oracle. |
| [x] | 2.3A KB-01 | 9.3, FR-02/11 | **Lệch**: GDD chỉ có di chuyển/đặt; context thêm skill và F1. Migration phải có một bảng phím chuẩn cho feature, đồng bộ binding/help/TC; physical ghosting vẫn chưa kiểm. |
| [x] | 2.3B Di chuyển, buffer, half-step | 4.2–4.3, FR-02/03 | **Lệch**: GDD từ chối đặt khi đang đi; context cho đặt nửa bước/đệm sáu tick. Cần oracle các biên `stepProgress` 0/7/8/14. |
| [x] | 2.3C `graceActorMask` | 4.4, 17.6 | **Lệch**: GDD cho chủ bom đi ra; context cấp quyền cho mọi Actor đang chiếm ô. Cập nhật `BombState`, va chạm và forecast. |
| [x] | 2.3D Boundary Overlap, i-frames | 4.6, 17.6 | **Lệch**: GDD chiếm hai ô suốt bước; context chỉ ở cửa sổ 6..9 khi M=15, HP>1 có 35 tick miễn sát thương. |
| [x] | 2.3E Trượt băng | 4.2, 4.10 | **Thiếu**: Actor trượt 8, bom trượt 6 tick/ô, khóa skill, dừng theo vật cản; phải có luật và test riêng. |
| [x] | 2.4 Phản ứng nguyên tố | 4.4–4.6, 17.1 | **Thiếu tổng thể**: các nhánh A–D phải được viết thành MEC/CFG/tile state/map/TC nhất quán, không chỉ thêm hiệu ứng hình ảnh. |
| [x] | 2.4A Cơ sở cân bằng | 1.3, 4.9, 15.1 | **Thiếu**: chưa có giả thuyết/đối chứng cho counter-play hai chiều và rủi ro snowball. Cần tách lý thuyết khỏi kết quả chơi thử. |
| [x] | 2.4B Ma trận phản ứng | 4.4–4.6 | **Thiếu**: dầu/lửa→khói, nước dập/rửa, điện qua nước, băng/shatter; xác định thứ tự, thời lượng, damage và va chạm. |
| [x] | 2.4C Tile State Machine | 4.1, 6.4, 17.6 | **Thiếu**: GDD chỉ Floor/Wall/Crate; bổ sung trạng thái, transition, xung đột phản ứng cùng tick. |
| [x] | 2.4D Nguồn nguyên tố | 5.3, 17.1 | **Lệch**: map cũ không có barrel/vent; nguồn 20/10/70 trong context là định hướng, không phải tần suất đã đo. |
| [x] | 3.1 Bom/skill/Ash Siphon | 4.3–4.9, 7.1 | **Thiếu**: GDD không có active skill, cooldown dài, Ash Siphon hoặc anti-abuse. |
| [x] | 3.2 Bốn lớp nhân vật | 7.1, FR-02/03 | **Thiếu**: GDD một bộ chỉ số chung; bổ sung Ignis/Zephyr/Terra/Aqua, passive, trade-off, cooldown, PvP normalization và TC. |
| [x] | 4.1 Kiến trúc 5 tầng | 12.7, 17.6 | **Một phần**: GDD có Contracts/Simulation/Controllers/Presentation/Bootstrap nhưng không có services profile/economy/elements/Boss; phân biệt sơ đồ thiết kế với code thực. |
| [x] | 4.2 Mười hai hệ thống | 14.4, 17.6, 17.11 | **Một phần**: owner cũ có, nhiều module mới chưa có contract/task/TC; phải tái lập trace hai chiều. |
| [x] | 4.3 `InputLatchBuffer` | 9.3, 17.6 | **Một phần**: GDD có `InputFrame` và focus clear, chưa có spec chốt cạnh render→tick, skill và giới hạn nhiều cạnh giữa hai tick. |
| [x] | 4.4 Decorator/Zero-GC | 17.9, NFR-01 | **Lệch**: GDD chọn Command/Observer và không chọn Decorator cho MVP. Decorator là điều kiện khi bật runes; yêu cầu 0 B phải có scope/tải/warm-up/profiler và chứng minh dung lượng buffer. |
| [x] | 5.1 Influence Map + A* | 7.3, 17.7–17.8 | **Lệch**: GDD chọn FSM/BFS, A* chỉ ví dụ khảo sát; context đòi danger theo thời gian và A*. Cập nhật witness thoát cùng luật combat. |
| [x] | 5.2 AI nhìn trong khói | 7.3, 17.7 | **Thiếu**: chưa có Memory Latch/Cautious Probe hoặc ranh giới thông tin bot được phép đọc. |
| [x] | 5.3 F1 overlay | 9.1–9.3, 12.7 | **Thiếu**: cần HUD/đường đi/heatmap, quy định chỉ hiện debug hay build nộp và kiểm chữ/màu. |
| [x] | 6.1 Ba giá trị kinh tế | 4.8, 13.1 | **Lệch**: GDD loại kinh tế và save khỏi MVP lịch sử; nếu bật target mới phải thêm Score/Gold/Shard cùng schema và cap. |
| [x] | 6.2 Điểm, Gold và Bounty | 4.8, 13.7 | **Thiếu tổng thể**: cả ba công thức/nguồn thưởng cần định nghĩa đầu vào, giới hạn, cách làm tròn và TC độc lập trước khi bật economy. |
| [x] | 6.2A Công thức điểm | 3.7, 4.8 | **Thiếu**: cần nguồn counter, đơn vị `T_remain` và rank thresholds; không tính score từ sự kiện lặp. |
| [x] | 6.2B Công thức Gold | 4.8, 13.7 | **Thiếu**: các hệ số `R_*`, `M_*` chưa có bảng giá trị đầy đủ trong context; chưa đủ oracle tính thưởng. |
| [x] | 6.2C Bounty tuần hoàn | 3.3, 4.8 | **Thiếu**: điều kiện mở, repeat, chống cộng trùng và ranh giới reset cần FR/TC khi bật Stage 5. |
| [x] | 6.3 `matchInstanceId` | 4.12, 17.6 | **Thiếu**: quy tắc chốt một lần và save/rollback chưa có; giới hạn 50 ID chỉ là bộ nhớ hữu hạn, không đủ chứng minh “mọi tình huống”. |
| [x] | 7.1 Cosmetics | 8, 13.4, 17.10 | **Một phần**: GDD có art/asset nhưng thiếu catalog/giá/không đổi hitbox/stats và provenance từng file. |
| [x] | 7.2 Shop sáu bước | 4.8, 12.5 | **Thiếu**: cần hợp đồng giao dịch, crash recovery, rollback và test lỗi đĩa trước khi bật economy. |
| [x] | 8.1 Rune slots | 4.9 | **Lệch**: GDD chỉ có bột tăng tầm tạm; context có loadout ba slot, giá, giới hạn và PvP policy. |
| [x] | 8.2 Temporary items | 4.9 | **Một phần**: có một item tùy chọn, thiếu bốn loại/cap/duration/refresh. |
| [x] | 8.3 Stat pipeline | CFG-01, 17.6 | **Thiếu**: cần thứ tự áp dụng modifier/clamp và test biên, nhất là khi bot dự báo theo range động. |
| [x] | 8.4 Trạm giữa tầng/decorators | 5.1, 17.9 | **Lệch**: GDD loại campaign và Decorator; chỉ đưa vào Should có gate/effort/contract. |
| [x] | 9.1 MAP-01 mới | 5.3, 17.1 | **Lệch**: cùng kích thước 13×11/spawn, nhưng ASCII map và ký hiệu U/O/W/V khác. Không gọi hai MAP-01 là cùng một fixture. |
| [x] | 9.2 Sinh map | 4.11, 5.4 | **Lệch**: GDD dùng map cố định; context mô tả 4 bước sinh. Cần quy tắc seed/validator/witness trước khi bật Could. |
| [x] | 9.3 Stage 1–5 | 5.1–5.7 | **Thiếu/Ngoại lệ**: GDD chỉ LVL-01; Stage 4 ghi 3 bot, trái cap ≤2 bot. Cần quyết định encounter, không tự giảm số địch. |
| [x] | 9.4 Boss 3×3 | 7.3, 14.1 | **Thiếu/Ngoại lệ**: GDD loại boss nhiều phase; Boss + bot hộ vệ phải được tính vào trần Actor trước khi cho hai người co-op. |
| [x] | 10.1 Profile local | 4.12, 11.4, 12.6 | **Lệch**: GDD không cần tài khoản; context yêu cầu hai profile. Chỉ bật cùng persistence/economy và quyết định UI/khôi phục. |
| [x] | 10.2 Schema profile | 12.3, 17.6 | **Thiếu**: schema v3, migration, version, phạm vi thông tin và ví dụ dữ liệu chưa vào GDD; ví dụ hash trong context cần ghi là dữ liệu minh họa, không là test vector. |
| [x] | 10.3 HMAC/clamp/atomic save | 12.5 | **Thiếu**: cần chỉ rõ key lifecycle, thứ tự commit/recovery, quyền ghi; không suy HMAC trên máy người chơi là chống gian lận tuyệt đối. |
| [x] | 11.1 CFG-02 | 4.4 CFG-01 | **Lệch**: cùng một số giá trị nền (60Hz, fuse120, flame30, round10800), nhưng schema/param mở rộng khác; phải giữ hai version riêng và migration có test. |
| [x] | 11.2 `StepRound(k)` 10 bước | 17.6 | **Lệch**: GDD có tick đơn giản, chưa có skills/elements/items/reward; khóa thứ tự sự kiện, snapshot, timeout, side effects bằng contract và TC. |
| [x] | 12.1 Dev A/B, 4 sprint | 14, 17.11 | **Ngoại lệ**: context thực chất 12 tuần; quyết định người dùng là 4 tuần/28 ngày. Lập lại capacity theo giờ/ngày thực và reserve 20–25% mỗi tuần. |
| [x] | 12.2 TC-01..40 | 15, 17.5 | **Lệch**: GDD có TC-01..28, context bổ sung 03b/06b/06c/07b và 29..40 nhưng không cùng namespace với TC-29..44 đã dùng ở feature khác. Dùng nhãn nguồn `CTX27/TC-*`, cấp ID canonical mới sau rà toàn repo; tất cả test mới là Not tested. |

### Kiểm ngược từng chương GDD

Checklist này kiểm rằng không có chương GDD nào bị bỏ qua khi so với context. Các chương ít hoặc không có mục tương ứng vẫn phải được giữ trong bản GDD mới với nhãn phạm vi phù hợp.

| Đã kiểm | GDD | Tác động |
| --- | --- | --- |
| [x] | 0 Kiểm soát tài liệu | Cập nhật version, nguồn 2.7, ngoại lệ và trạng thái phê duyệt/triển khai. |
| [x] | 1 Tổng quan | Viết lại high concept và trụ cột theo mục tiêu, ghi giới hạn actor/input. |
| [x] | 2 Người chơi/thị trường | Giữ giả thuyết người chơi; nghiên cứu đối thủ/rubric vẫn chưa có bằng chứng. |
| [x] | 3 Trải nghiệm/luồng | Thêm meta loop, campaign/profile có điều kiện; không trộn với core loop MVP. |
| [x] | 4 Cơ chế | Viết lại MEC/CFG cho movement, bom, nguyên tố, skill, item, reward. |
| [x] | 5 Màn/tiến triển | Giữ LVL lịch sử làm version; thêm MAP-01 mới và Stage 1–5 có gate. |
| [x] | 6 Thế giới/môi trường | Thêm trạng thái ô, ice/smoke/vent và readability; phần lore vẫn là đề xuất. |
| [x] | 7 Nhân vật/AI/cốt truyện | Thêm 4 class, bot A*/perception, Boss; story chưa được context đặc tả đầy đủ. |
| [x] | 8 Mỹ thuật/asset | Bổ sung biểu đạt 4 nguyên tố, class, boss, cosmetics, license; chưa có asset tích hợp được suy từ GDD. |
| [x] | 9 UI/input/trợ năng | Version hóa KB-01; thêm skill/F1/shop/profile nếu scope bật; TC-17 physical riêng. |
| [x] | 10 Âm thanh | Thêm cue nguyên tố/skill/boss/shop khi scope bật, giữ Credits theo file thực. |
| [x] | 11 Chế độ chơi | Phân biệt PvP chuẩn hóa với Campaign/co-op và custom; giữ offline/cap. |
| [x] | 12 Kỹ thuật | Ghi project/version thật, CFG-02, contracts, tick 10 bước, persistence nếu bật. |
| [x] | 13 Phát hành/quyền | Giữ không thương mại trong đồ án, bổ sung quyền asset/cosmetics và dữ liệu profile. |
| [x] | 14 Scope/kế hoạch | Rebaseline MoSCoW, effort/critical path, gate; không coi toàn bộ context là cam kết 4 tuần. |
| [x] | 15 QA | Thêm TC cho từng luật mới, NFR/profiler/hardware; actual/evidence vẫn trống nếu chưa chạy. |
| [x] | 16 Bàn giao | Cập nhật release criteria cho feature thực bật; không tuyên bố RC từ tài liệu. |
| [x] | 17 Phụ lục | Tái lập FR/NFR/TR/AST/TC/RISK, contract, bot safety, asset, lịch, nguồn và Double Check; giữ ID cũ cho phạm vi lịch sử. |

## 4. Checklist năm loại hồ sơ cần có trong GDD

| Đã kiểm | Loại hồ sơ | GDD v1.0 đã có | Chưa hoàn thiện để đáp ứng mục tiêu mới |
| --- | --- | --- | --- |
| [x] | Concept Document | Tên, high concept, trụ cột, thể loại, người chơi, art tone, USP ở §1–2, 6–8. | Concept nguyên tố/4 class/co-op khác v1; bằng chứng đối thủ và cảm giác chơi chưa có. |
| [x] | Proposal Document | Mục tiêu đồ án, phạm vi MoSCoW, Dev A/B, mốc, effort, rủi ro, bàn giao ở §0, 13–16, 17.11–17.14. | Estimate 160h dựa 20h/tuần/người là giả định lịch sử; target mới chưa có estimate/critical path/actual/rubric, context 12 tuần trái quyết định. |
| [x] | Functional Specifications | MEC, FLOW/KB/CFG, FR-01..16, NFR-01..05, TC-01..28 và trace tại §3–5, 9, 17.3–17.5. | FR/acceptance cho nguyên tố, skill, map, bot A*, F1, profile/economy/campaign chưa được tích hợp; ID context xung đột; test chưa chạy. |
| [x] | Technical Specification | Kiến trúc logic, state/API dự kiến, tick, bot safety, patterns, assets, build ở §12, 17.6–17.10, 17.14. | Contract C#/Unity hiện tại, 10 bước, tile state, zero-GC proof, persistence, schema migration và version hai project chưa được GDD v1 khóa. |
| [x] | Level Design Document | LVL-01 13×11, spawn, 7 ô an toàn, map ASCII, tuyến chơi và kiểm tra map ở §5–6, 17.1. | MAP-01 context khác fixture; thiếu Stage 1–5, barrel/vent/U, boss 3×3, encounter cap, map gen validator, layout/pacing và playtest theo từng stage. |

**Kết luận về “đầy đủ”:** Năm nhóm nội dung đều **có chỗ đứng** trong GDD v1.0, nhưng không nhóm nào đủ để khẳng định đã bao gồm toàn bộ target v2.7. Do năm file gốc độc lập không có trong repo, không thể xác nhận mức bao gồm nguyên văn của chúng.

## 5. Bất thường và việc sửa theo ưu tiên

| Ưu tiên | Bằng chứng | Tác động và sửa đề xuất |
| --- | --- | --- |
| P0 | Context mở đầu/§1.2, §9.3, §12.1 so với AGENTS/master prompt | Ghi bảng ngoại lệ chính thức: actor, gamepad, 4 tuần, engine theo project; chốt Stage 4 và Boss co-op trước khi viết FR/level. |
| P0 | GDD §4.3/4.6/4.4 so với context §2.3B–E, §2.4, §11.2 | Rebaseline luật mô phỏng đồng bộ movement, damage, bomb, tile reaction và forecast; thay đổi một luật phải kéo theo CFG, state, UI và test. |
| P0 | GDD §9.3/FR-02/TC-16–17 so với context §2.3A | Chọn KB phiên bản target duy nhất, sinh binding/help; ghi test ứng dụng và test nhấn thật riêng. |
| P0 | GDD §17.3–17.5 và context §12.2; QA hiện đã dùng canonical TC-29..44 | Tạo crosswalk `CTX27/TC-*`→TC canonical mới, không ghi đè nghĩa ID; lập trace requirement→module/task→TC→actual/evidence. |
| P1 | Context §5.1 | Công thức `D=W_base(1-t_remain/T_fuse)+W_chain` chưa định nghĩa hai hệ số, clamp/tie-break và điều kiện hard-exclude; câu “tiến tới 1000” chỉ đúng dưới điều kiện bổ sung. Chốt oracle trước khi đưa vào Technical Specification. |
| P1 | Context §6.2–6.3, §7.2, §10.1–10.3 | Bảng reward thiếu hệ số/rank; bộ nhớ 50 ID không chặn replay cũ vô hạn; thiếu key/recovery/migration cho profile. Viết hợp đồng giao dịch và test fault injection trước khi bật meta loop. |
| P1 | Context §4.3–4.4, §11.2 | OR latch boolean gom nhiều lần nhấn trước tick thành một; cần nêu policy hoặc queue nếu mỗi cạnh phải được bảo toàn. Bộ đệm 64 ô/queue/hashset và mục tiêu 0 B cần chứng minh capacity/scope/reentrancy; không ghi “đã đạt” khi chưa đo. |
| P1 | Context §9.1–9.4 | Cùng mã MAP-01 nhưng nội dung khác v1; version fixture, định nghĩa quy tắc đối xứng/seed/validator, xử lý Stage 4 ba bot và Boss tính Actor. |
| P1 | GDD §0.4, §12.1/17.6 và context header | GDD nói DEC-03 chờ chọn engine, nay lựa chọn Unity/C# đã có; cập nhật trạng thái và chỉ rõ foundation khác `src/`, không đổi toolchain. |
| P2 | Context đầu file và §10.2; GDD §0.5/17.13 | Context mở bằng “PHẦN II: NỘI DUNG CHÍNH THỨC FILE README.md” dù là `Game_context.md`, tự ghi v2.7 trong khi nơi khác gọi 2.7.1; làm rõ revision/title. JSON ví dụ phải gắn nhãn giả lập, tránh được đọc là tài khoản/test vector thật. |
| P2 | GDD §2.2, §15, §17.15–17.16 | Tiếp tục hoàn thiện nghiên cứu người chơi/đối thủ, chỉ số cân bằng, nguồn tham khảo và rubric; mọi nhận định trải nghiệm, license, test và khả thi phải kèm bằng chứng thực. |

## 6. Checklist đóng audit và giới hạn

- [x] Kiểm Git status trước khi viết; không sửa hai GDD DOCX, Markdown, context, source hoặc project settings.
- [x] Xác nhận hai bản DOCX v1.0 cùng SHA-256 và đọc nội dung DOCX; dùng Markdown để định vị mục.
- [x] Đối chiếu từng tiểu mục đánh số trong 12 chương context, kể cả các nhánh A–E/A–D và test.
- [x] Kiểm ngược 18 chương GDD (0–17) và năm nhóm tài liệu.
- [x] Tách “có trong GDD”, “mục tiêu context”, “ngoại lệ người dùng”, “đã triển khai” và “đã test”.
- [ ] Đối chiếu nguyên văn với năm file độc lập: chưa có file nguồn trong repo.
- [ ] Ký duyệt bản GDD mới, phạm vi Stage 4/Boss, effort và feature contracts: chưa có quyết định/bằng chứng.
- [ ] Chạy game/build/TC/đo profiler/nhấn phím thật/review Dev A/B: ngoài phạm vi audit tài liệu, chưa được đánh dấu Pass.

Kiểm tra lần này là đọc file, so sánh nội dung, đối chiếu ID/đường dẫn và trạng thái Git. Không chạy Unity hoặc sửa GDD. Báo cáo này là checklist để biên tập bản GDD mục tiêu tiếp theo.
