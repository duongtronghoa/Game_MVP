# Việc chuẩn bị trước và hướng dẫn thao tác thủ công

Cập nhật ngày 02/12/2026 (ICT). PR #56 đã được approve và còn mở. PR #57 chứa hồ sơ #5 và đang chờ review. #6 chưa có CR-API-02 được review, nên #7 còn ở bước chuẩn bị. [PR #56](https://github.com/NgocTien2005/Game-Development/pull/56) · [PR #57](https://github.com/NgocTien2005/Game-Development/pull/57) · [Issue #6](https://github.com/NgocTien2005/Game-Development/issues/6)

## Bắt đầu từ đâu

1. **Có thể chạy TC-17/T015 ngay** nếu có hai người, một bàn phím thật và máy cho phép mở player. Dùng gói diagnostic ở phần dưới.
2. **Review #5 và #6 có thể tiến hành song song với test bàn phím.** Đầu vào gồm [hợp đồng nháp](../../specs/002-simulation-tick-handoff/contracts/input-handoff-dev-b-draft.md), [fixture mô tả](week-1-dev-b-input-fixtures.md) và [trace JSON TC-37/38/39/40/42](../../specs/002-simulation-tick-handoff/fixtures/ordered-input-traces.draft.json). Trace chứa expected để đối chiếu trước khi viết test runtime.
3. **Sau review #6**, triển khai #7 trên revision tương ứng. Chốt đầu vào tick, commit receipt, invalidation của epoch và recovery overflow trước khi nối vào code dùng chung. #9 cần #7/#8. #11 cần #9/#10.

## Bản đồ việc chuẩn bị và phụ thuộc

| Issue | Có thể chuẩn bị sớm | Điều kiện để triển khai hoặc nghiệm thu |
| --- | --- | --- |
| #5 | Hồ sơ tại #57. Đã kiểm hash, license và metadata trong [asset register](../assets/week-1-dev-b-assets-and-wireframes.md). Có thể chạy T015 | Review migration và contract. Ghi test vật lý theo actual hoặc Blocked |
| #7 | Trace hai slot và mock JSON cho tap ngắn, 0/nhiều tick, retry/ack, focus và overflow | #6 và CR-API-02 được review trước source journal, NUnit và mock runtime |
| #9, #11 | Wireframe và [bảng trạng thái UI](#bảng-trạng-thái-ui-9-và-11) để kiểm label, hành động và dữ liệu hiển thị | #9 cần #7/#8. #11 cần #9/#10. Sau đó nối coordinator, snapshot, context, countdown và reset thật |
| #13, #15 | Chuẩn bị ca bot thiếu lối thoát, chain, snapshot cũ. Kiểm nguồn và chọn ứng viên SFX, nhãn slot | #13 cần forecast #12. #15 cần #13/#14/#11 và build có SFX, Credits và đủ cấu hình |
| #17, #19 | Chuẩn bị bàn phím, phiếu TC-17, cấu hình 720p/16:10 và kịch bản offline | #17 cần Arena alpha #16. #19 cần #17 và ZIP Arena |
| #21, #23, #25, #27 | Kiểm kê thiết bị, chuẩn bị mẫu log mất kết nối. Chuẩn bị ca khói đối chứng và biểu diễn nguyên tố/lớp/overlay | #21 cần #20. #23 cần #22/#13. #25 cần #21/#24. #27 cần #23/#26 |
| #29, #31, #33, #35 | Chuẩn bị luồng Solo/Co-op, UI hồ sơ, ca lỗi giao dịch/loadout và hiển thị năm slot | #29 cần #28/#25. #31 cần #29/#30. #33 cần #32/#27. #35 cần #33/#34 |
| #37, #39 | Chuẩn bị checklist báo hiệu hai phase, vùng tác động, đọc rõ khi hai người chơi và kịch bản reset | #37 cần #36. #39 cần #37/#38/#35. Chạy mode đã được duyệt |
| #41, #43 | Chuẩn bị mẫu bảng regression thiết bị, màn hình và đối chiếu license/file trong ZIP | #41 cần #39. #43 cần #41/#42 và gói RC1 thật |
| #45, #47, #49, #51 | Xếp lịch người thử, máy thứ hai và kịch bản demo | #45 cần #44. #47 cần #45. #49 cần #48/#47. #51 cần #49/#50 và gói cuối |
| #53, #54 | Chuẩn bị ca file tùy chọn hỏng/read-only và tiêu chí license/cue nhạc nếu được chọn | #53 cần #30. #54 cần #52/#53/#43. Cả hai chờ nhóm duyệt thêm effort |

Nguồn phụ thuộc và acceptance là các mục Description và Acceptance Criteria trên [backlog GitHub](https://github.com/NgocTien2005/Game-Development/issues?q=is%3Aissue+assignee%3Aduongtronghoa).

## Mở gói diagnostic để thử bàn phím

Gói local nằm ở `artifacts/week-1-dev-b/t015-diagnostic-d49745d/AlcheBoom-T015-d49745d-Windows-x64.zip`. Đây là bản build diagnostic 001 ở head d49745d96a47c3d5aa1d03f6dbebbbac03d5dc26 từ PR #56, Unity 6000.6.5f1, Windows x64/Mono. CRC và SHA-256 của 166 file trong ZIP đã đạt. Test vật lý và chạy visible còn chờ người thực hiện. [Log build/smoke](../reports/week-1-dev-b-handoff.md#kiểm-tra-và-bằng-chứng)

1. **Chuẩn bị máy thử và bàn phím.** Dùng một bàn phím vật lý cho cả hai người. Ghi model từ nhãn, layout vật lý và Windows, USB/Bluetooth, cổng/hub nếu có, OS và thời điểm. Dùng tên viết tắt hoặc mã người thử khi chia sẻ log.
2. **Kiểm và giải nén ZIP.** Từ root repo chạy đoạn dưới. Nếu thử máy khác, chép nguyên ZIP rồi đổi biến `$zip` thành đường dẫn bản chép. Giữ nguyên cấu trúc giải nén.

   ```powershell
   $zip = (Resolve-Path -LiteralPath 'artifacts/week-1-dev-b/t015-diagnostic-d49745d/AlcheBoom-T015-d49745d-Windows-x64.zip').Path
   $expectedZip = '6b7f0faaa83f39af6df4575b4645212da17295be1eac5b5f1fa7188c68b56176'
   if ((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash -ne $expectedZip) {
       throw 'ZIP khác bản dự kiến. Kiểm tra lại bản đã chép.'
   }
   $sandbox = Join-Path $env:TEMP ('AlcheBoom-T015-' + (Get-Date -Format 'yyyyMMdd-HHmmssfff'))
   Expand-Archive -LiteralPath $zip -DestinationPath $sandbox
   $player = Join-Path $sandbox 'AlcheBoom.exe'
   $manifest = Get-Content -Raw (Join-Path $sandbox '_evidence/manifest.json') | ConvertFrom-Json
   if ((Get-FileHash -LiteralPath $player -Algorithm SHA256).Hash -ne $manifest.files.'AlcheBoom.exe') {
       throw 'Player khác manifest.'
   }
   $manifest | Select-Object revision, editor, target, kb01Source, kb01TableSha256
   ```

3. **Xem phím của chính build.** Primary là thao tác đặt bom trong fixture. Lấy action/path từ dữ liệu sinh đi kèm.

   ```powershell
   $mapping = Get-Content -Raw (Join-Path $sandbox '_evidence/FoundationInput.json') | ConvertFrom-Json
   $mapping.maps | ForEach-Object {
       $context = $_.name
       $_.bindings | Select-Object @{Name='Context';Expression={$context}}, action, path
   } | Format-Table -AutoSize
   ```

4. **Mở player có cửa sổ.** Giữ cửa sổ PowerShell để lấy log sau khi thoát.

   ```powershell
   $log = Join-Path $sandbox 'T015-player.log'
   & $player -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile $log
   ```

   Màn phải hiện **FOUNDATION SANDBOX**, có Context, Suspended, held, Last edge và primary press count. Bấm **Gameplay** trước khi chạy tổ hợp. Nếu Application Control từ chối mở, chụp thông báo, ghi **Blocked** và dùng máy phù hợp. Nếu player mở rồi báo Configuration error hoặc tự thoát, ghi actual và giữ log để phân loại.
5. **Kiểm visible/offline.** Thử một lượt riêng. Ngắt kết nối mạng trên máy thử theo quyền sử dụng, mở lại player từ thư mục giải nén, kiểm màn diagnostic lên rồi đóng bằng nút cửa sổ. Ghi trạng thái mạng, kết quả và log. Đổi tên log giữa hai lần chạy để giữ bằng chứng.

## Chạy TC-17/T015 bằng hai người

1. Mở [phiếu 16 tổ hợp](week-1-dev-b-input-fixtures.md#phiếu-chạy-tc-17t015) và điền revision, hash, layout, người thử và vị trí log. Bắt đầu với Suspended là False và cả hai slot held là None.
2. **Kiểm đơn từng slot.** Lần lượt nhấn, giữ khoảng một giây và nhả từng hướng rồi Primary. Kiểm held có cờ đúng khi giữ, nhả xong trở về None, Last edge hiện press/release và bộ đếm Primary tăng đúng một khi nhấn. Slot còn lại giữ nguyên.
3. **Thử 16 tổ hợp × 10 chu kỳ.** Mỗi người dùng cặp vuông góc ở hàng/cột tương ứng cộng Primary của slot. Trước một chu kỳ, ghi hai bộ đếm Primary. Giữ đủ sáu phím khoảng một giây rồi đọc hai dòng held và bộ đếm. Mỗi slot cần thấy hai hướng và Primary, bộ đếm mỗi slot tăng đúng một. Nhả xen kẽ từng phím, chừa đủ thời gian đọc Last edge trước phím kế. Xác nhận cả hai về None. Đổi người nhấn trước và đổi lượt hướng trước/Primary trước. Nhả hết giữa các chu kỳ. Khi sai, ghi ô P1/P2, chu kỳ, thứ tự nhấn/nhả và cạnh thiếu/thừa rồi lưu clip hoặc ảnh.
4. **Thử Alt-Tab hai cách.** Cách 1, giữ phím hai slot, Alt-Tab, nhả khi cửa sổ mất focus rồi quay lại. Kiểm Suspended là True và held là None. Bấm **Resume input**, nhấn lại và kiểm chỉ lần nhấn mới phát sinh cạnh. Cách 2, giữ phím xuyên lúc quay lại, bấm **Resume input** và kiểm lần nhấn mới chỉ được nhận sau khi nhả. Last edge và bộ đếm có thể còn giá trị lịch sử. Đọc Held, thay đổi bộ đếm và sample mới để phân biệt.
5. **Thử ca thêm.** Chạy một trục, hai hướng ngược, giữ Primary lâu. Chọn **Menu** và **Results**, dùng action đúng context trong mapping đã in, rồi thử đổi context khi đang giữ phím. Ghi lần nhấn được nhận lại sau khi nhả.
6. **Chốt actual.** Điền đạt/số đã chạy cho từng ô. Dùng **Pass** khi quan sát đúng toàn bộ expected của ca đã chạy, **Fail** khi có sai và evidence, **Blocked** khi có điều kiện cản, **Not tested** khi chưa thực hiện. Diagnostic hiển thị cờ theo sample. Tách nhấn/nhả qua các sample nếu cần đọc từng cạnh. Kiểm thứ tự nhiều cạnh trong một sample và tích hợp gameplay thuộc #7/#9. Giữ log, phiếu và clip rồi dẫn đường dẫn trong #5.

## Việc xác nhận và mẫu tin nhắn

1. Mở [PR #57](https://github.com/NgocTien2005/Game-Development/pull/57) và xem Files changed. Khi có review, đối chiếu nhận xét với revision, fixture và log. Với đề nghị đổi contract, ghi quyết định chung trước khi cập nhật expected.
2. Khi có bản CR-API-02 ở [#6](https://github.com/NgocTien2005/Game-Development/issues/6), đối chiếu trace JSON. Cần xác nhận tick, receipt commit/ack, epoch/suspend/reset và snapshot/events. Ghi phần đã đồng ý và phần cần sửa. Ghi riêng patch Unity dùng chung và kết quả smoke từ player chạy được.

**Mẫu nhắc #57 và xin đầu vào #6**

> Nhờ review PR #57, nhất là KB-01 và luồng commit/ack. Khi có CR-API-02 ở #6, gửi giúp mình link revision để đối chiếu tick, focus/reset và bắt đầu #7.

**Mẫu xác nhận patch và smoke #4**

> PR #56 đã có review. Nhờ chốt patch Unity dùng chung và gửi log smoke kèm SHA của player. Mình đã có bản diagnostic để chạy TC-17/T015 trên máy cho phép mở player.

**Mẫu gửi kết quả T015**

> T015 trên revision …, player SHA …, bàn phím/model/layout …, hai người thử. Đã chạy …/160 chu kỳ, … đạt, … lỗi. Focus/context …, visible/offline …. Log/clip ….

## Các ca cần người thật ở những tuần sau

### Arena alpha · #17 và #19

1. Lấy ZIP đã kiểm hash từ #16. Giải nén sạch, mở 1280×720 rồi thử thêm tỷ lệ 16:10. Ghi clip/ảnh nếu chữ cắt, focus nút khó thấy hoặc camera che map.
2. Lặp TC-17 trên Arena bằng KB-01 của build. Thử Menu → Running → Results, Alt-Tab, mute và Credits. Ghi UI và kết quả game khi có lỗi.
3. Sau #17, mở ZIP offline và thử năm cấu hình. Một người + một bot, một người + hai bots, hai người, hai người + một bot, hai người + hai bots. Mỗi cấu hình thử vào hiệp, chơi, xem kết quả, chơi lại và thoát. Lưu actual từng cấu hình và quay một vòng chơi có revision/hashes.

### Thiết bị và kiểm gói · #21, #25, #41, #43, #49

1. Với mode tay cầm đã được duyệt, ghi model, firmware nếu biết, loại kết nối và slot. Thử từng thiết bị, cắm/rút tại lobby và trong hiệp, về menu và kiểm Held/cooldown/feedback theo build. Ghi actual từng tổ hợp.
2. Với RC1, mở đúng ZIP sẽ phân phối. Đối chiếu tên file và license trong Credits với tài nguyên có mặt. Ghi tên/hash nếu có mục lạ hoặc thiếu, severity, bước tái lập và người xử lý. Với artwork/SFX nội bộ, người có quyền xác nhận tác giả và quyền phân phối.
3. Với ZIP cuối, chép nguyên gói sang máy thứ hai, kiểm SHA-256, giải nén sạch, thử offline trong phạm vi đã chốt và lưu actual. Dùng capture của đúng build cho slide/video.

### Campaign, playtest và demo · #31, #33, #37, #39, #45, #47, #51

1. Dùng bản đã xác nhận revision và mode. Thử Solo/Co-op từ menu đến màn được giao. Ghi người thử có tự vào/ra được không. Khi Stage 4 sẵn sàng kiểm năm nhãn slot. Khi Boss sẵn sàng thử báo hiệu hai phase, thắng/thua và reset.
2. Với RC2, mời người thử mở gói và hoàn thành một vòng theo hướng dẫn. Xin đồng ý trước khi quay. Ghi mã người thử, tác vụ, điểm vướng, lỗi tái lập và các thiết bị đã kiểm. Giữ log và clip theo hash.
3. Quay demo trên build đã có evidence. Quay mở offline, Arena, bot và Campaign nếu mode đã nghiệm thu. Diễn tập theo kịch bản 6 phút, phân vai hai người và chuẩn bị video đúng build cho sự cố thiết bị. Ghi bản gói đã kiểm chéo và kết quả diễn tập.

## Bảng trạng thái UI #9 và #11

Dùng bảng để đối chiếu [wireframe](../assets/week-1-dev-b-assets-and-wireframes.md#wireframe-1280720) trước khi nối connector gameplay. Tên field và lệnh runtime chờ contract tương ứng.

| Trạng thái | Dữ liệu hiển thị tối thiểu | Kiểm thử dự kiến |
| --- | --- | --- |
| Setup | Slot, bots, trạng thái hợp lệ, lý do từ chối, Bắt đầu/Quay lại | Cấu hình hợp lệ mở hiệp. Cấu hình lỗi giữ màn, hiện lý do và sửa được |
| Countdown | Giá trị đếm từ simulation, slot và khu vực Arena | Camera thấy đủ map. UI đếm theo snapshot. Input gameplay được khóa đến Running |
| Running | Timer, nhãn slot, dữ liệu bom/nhân vật từ snapshot, pause/focus | Zero/multi-tick đúng cạnh. HUD đọc snapshot. Alt-Tab và resume không phát input cũ |
| Results | Kết quả hiệp, Chơi lại/Về menu | Replay một lần tạo hiệp mới và vô hiệu Held/pending cũ. Về menu khôi phục context UI |

Trace #9 → TC-09/16/19/37–44 và #11 → TC-08/09/11/20. Ghi Unity version, resolution, test log và ảnh hoặc clip của build được thử.
