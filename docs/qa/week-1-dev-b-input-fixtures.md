# Fixture input và kịch bản bàn phím · Dev B tuần 1

27/11/2026 · Issue #5 soạn fixture cho Issue #7. ID, FR và mức kiểm thử theo [spec 002](../../specs/002-simulation-tick-handoff/spec.md). Expected áp dụng [contract draft](../../specs/002-simulation-tick-handoff/contracts/input-handoff-dev-b-draft.md). Tất cả test 002 bên dưới là **Not tested**, actual chưa có, evidence runtime chưa có.

02/12/2026 · Có [trace JSON cho TC-37/38/39/40/42](../../specs/002-simulation-tick-handoff/fixtures/ordered-input-traces.draft.json) để kiểm expected và [hướng dẫn mở gói T015](work-ahead-and-manual-guide.md#mở-gói-diagnostic-để-thử-bàn-phím).

## Fixture tổng hợp

Mỗi ca dùng session mới, context Running/Gameplay trừ khi ghi khác, Held rỗng và clock 60 Hz fixture. P1/P2 chỉ slot 0/1. Ký hiệu +/− là Press/Release. Ở test journal, đưa action trực tiếp vào capture; ở test adapter, phát event Input System vào một Keyboard thử nghiệm theo KB-01 của revision test. Oracle là danh sách cạnh viết trước ở bảng. So sánh đầy đủ sequence, epoch, slot, action và phase, cộng Held, số pending, kết quả ack và tick commit. Fake consumer chỉ ghi trace sau commit được chấp nhận. Dùng timestamp thiết bị xác định khi kiểm adapter và không suy tick assignment vật lý từ lịch render tổng hợp.

| TC / yêu cầu / mức | Dữ liệu và thao tác | Expected độc lập |
| --- | --- | --- |
| TC-37 · FR-21/22 · unit + integration | Render đầu đưa P1 Place+ rồi Place−. Bơm lần lượt 4000, 4000, 4000, 4000, 1000 μs. Đếm lần peek và commit | Sau 16 ms: 0 peek, 0 commit, pending 2, P1 Held rỗng. Sau 17 ms: 1 tick commit; batch [1 P1 Place+, 2 P1 Place−]; ack xong pending 0 |
| TC-38 · FR-21/22 · unit + integration | Capture P1 Place+, P2 Left+; không có event mới, bơm 50.000 μs một lần | 3 tick liên tiếp. Batch tick đầu [1 P1 Place+, 2 P2 Left+]; tick 2 và 3 có 0 cạnh. Cả ba có đúng hai Held đã ghi. Đúng 1 cạnh đặt bom được giao |
| TC-39 · FR-22 · unit | Gửi P1 Place+, P2 Up+, P1 Place−, P1 Place+, P2 Up−. Peek tick 7 và reject commit. Gửi P2 Right+ trong khi batch còn pending. Peek lại tick 7. Thử peek tick 8, ack thiếu receipt, receipt từ batch khác, token mặc định, token của session khác và token đã thay tick. Commit 7 thành công, ack với receipt hợp lệ, ack lặp, rồi peek tick 8 | Batch tick 7 giữ [1 P1 Place+, 2 P2 Up+, 3 P1 Place−, 4 P1 Place+, 5 P2 Up−] với cùng token, Held P1 Place và P2 rỗng. Pending sau append = 6. Các thao tác không hợp lệ giữ pending 6. Ack hợp lệ giữ đúng suffix [6 P2 Right+] và pending 1. Ack lặp giữ pending 1. Tick 8 có Held P1 Place và P2 Right |
| TC-39 · FR-22 · unit/adapter | Xếp tuần tự nhiều state event trong một input update, cùng P1 Place+ / − / + và thêm OS repeat khi đang giữ. Nhấn hai hướng ngược ở P2. Thử slot ngoài phạm vi, action sai context và default token | Ba chuyển trạng thái Place hợp lệ vượt qua adapter theo đúng thứ tự. Repeat không thêm cạnh. Held giữ hai hướng P2. Mỗi đầu vào sai trả trạng thái phù hợp, không đổi queue. Luật chọn hướng thuộc consumer gameplay |
| TC-40 · FR-22, NFR-04 · integration | Menu có pending điều hướng; đổi Running khi còn giữ cùng control. Gửi release rồi press lại. Trong Running giữ phím ở cả hai slot, có batch đã peek, lần lượt lặp subcase Pause, mất focus, app suspend, mất/disable Keyboard. Thử ack token cũ, restore, resume sai điều kiện rồi resume đúng, nhả và nhấn lại. Chuyển Results, Replay/Reset và dispose session | Chuyển context/suspend/reset làm mất hiệu lực token cũ. Pending và Held rỗng ở epoch mới; chỉ press mới sau release tạo input. Restore không tự resume. Recovery chưa đủ tiếp tục khóa. Results có một Replay dùng chung qua binding nguồn, không có action Place. Replay tạo thế hệ mới và không replay edge cũ. Dispose không để subscription cũ nhận event |
| TC-42 · FR-21/22, NFR-02 · unit | Clock riêng: bơm 250.000 μs rồi ba lần thêm 0 μs, quota 4. Journal riêng: gửi 64 chuyển trạng thái xen kẽ press/release hợp lệ, peek rồi gửi cạnh 65. Sau đó thử ack, peek, resume và explicit reset. Test riêng timestamp/elapsed âm ở clock, counter tới biên nếu API cho phép inject seed | Clock chạy [4,4,4,3], tick liên tiếp, backlog [11,7,3,0]. Journal giữ đủ 64 cạnh phục vụ chẩn đoán, sequence cuối 64, fault rõ tại cạnh 65, Held rỗng và token cũ vô hiệu. Resume không gỡ fault. Reset xóa dữ liệu lỗi rồi nhận cạnh mới ở epoch mới. Elapsed âm không mutate; counter overflow có fault rõ |
| TC-44 · FR-22/23, NFR-04/05 · static + EditMode + PlayMode | Kiểm mapping sinh lại và source/hash theo từng mode. Chạy test 001 và ordered 002 trên baseline đã chốt. Thử cấu hình hai reader cùng session, sai mode và stop/start scene liên tục | Legacy giữ API/fixture của 001. Mode ordered nhận đúng một reader và từ chối dual consumer. Mapping sản phẩm chỉ có action của KB-01. Không cycle, core không tham chiếu Unity. Review kết quả 001 build/smoke và TC-17 như hai bằng chứng riêng |
| TC-43 · FR-23, NFR-05 · bổ trợ mock | Ghi một snapshot rồi append/ack/reset. Giữ bản cũ và đọc lặp giữa tick. Reset 20 lần ở fixture tích hợp của Dev A | Snapshot cũ giữ nguyên, mỗi lần đọc không đổi pending, revision hay số ack. Không callback cũ sau reset. Dev A phụ trách TC-43 tích hợp theo spec |

TC-37/38/42 dùng tham số fixture trong spec. Dev A cung cấp trace clock/commit dùng cho integration. Acceptance phần clock của TC-41 thuộc Issue #6. Sau gate, dùng NUnit cho journal, fake commit và snapshot, thêm Input System fixture cho TC-40/44 trong test assemblies tương ứng của baseline. Lưu XML, log, revision và test filter trong evidence. Check tách phần build/smoke T014 và T015.

## Mock snapshot cho wireframe

Ví dụ tĩnh của Dev B trước ack tick 7 ở TC-39, ngay sau khi đã nhận cạnh 6. Đây là dữ liệu minh họa cho diagnostic. Held live phản ánh cạnh mới, còn Held của batch 7 đã được chụp trước cạnh 6. Tick/revision commit là dữ liệu do consumer báo.

```json
{
  "context": "Gameplay",
  "epoch": 1,
  "state": "Active",
  "reason": null,
  "pendingEdges": 6,
  "held": { "P1": ["Place"], "P2": ["Right"], "UI": [] },
  "lastCommittedTick": 6,
  "committedRevision": 6,
  "ackedEdges": 0,
  "overflowCount": 0
}
```

Presentation thay toàn bộ view value khi có snapshot mới. Fixture UI có thể đổi sang mẫu Suspended với reason FocusLost, Held rỗng và không tick mới, hoặc Faulted với reason Overflow, Held rỗng và pending cách ly. Các giá trị trên chưa là DTO runtime.

## TC-17 / T015 · người thật và thiết bị thật

**Blocked ngày 30/11/2026.** Đã build được player diagnostic trên head PR #56, nhưng Windows Application Control chặn lần khởi chạy. Cần bản diagnostic visible trên máy cho phép chạy, Keyboard tham chiếu có model/layout xác nhận, và hai người nhấn thật. Chưa có actual hay evidence vật lý. TC-17 nguồn: [GDD v1.0 §17.5](../../References/Alche-Boom_GDD_v1.0.md#tc-17). Với build sản phẩm sau migration, lấy binding từ GDD 2.7.2 §9.3 qua [đề xuất KB-01](../../specs/002-simulation-tick-handoff/contracts/input-handoff-dev-b-draft.md). Với diagnostic 001, dùng đúng layout do JSON fixture lịch sử sinh và ghi mã hash vào log.

1. Ghi thời điểm ICT, người vận hành, commit, build SHA-256, KB-01 source/hash, phiên bản Editor/Input System, OS, model/firmware nếu biết, layout vật lý và OS, kết nối USB/Bluetooth và kiểu cổng/hub. Chạy player ở chế độ thấy được, kiểm Help, focus, và smoke offline theo T015. Mở trace có slot/action/phase, Held, context và epoch nếu mode hỗ trợ. Diagnostic 001 chỉ quan sát flags theo sample, nên ghi rõ phần đo thứ tự/đếm nhiều tap cần bản ordered và tránh gom nhiều thao tác trong cùng sample.
2. Xác nhận từng slot đơn lẻ nhận cả nhấn, giữ, nhả và thao tác đặt bom một lần mỗi lần nhấn. Phối hợp hai người trên cùng bàn phím. Mỗi người dùng một trong bốn cặp vuông góc (Lên+Trái, Lên+Phải, Xuống+Trái, Xuống+Phải) cùng action đặt bom lấy từ KB-01. Chạy tích Descartes 4×4 = 16 tổ hợp sáu phím, 10 chu kỳ mỗi tổ hợp. Đổi ai nhấn trước, bấm action trước/sau hướng, nhả xen kẽ và nhả hết giữa chu kỳ. Ghi thêm ca chỉ một trục, hai hướng đối nhau, tap và giữ dài.
3. Khi đang giữ phím, chuyển focus sang cửa sổ khác. Thử nhả khi ở ngoài, và thử giữ xuyên lúc quay lại. Kiểm game/diagnostic yêu cầu resume chủ động, Held/pending cũ bị xóa, không điều khiển khi chưa resume, và phục hồi ở lần nhấn mới sau khi nhả. Thử Menu → Running → Results với phím chung, không phát action sai context. Ghi lỗi riêng cho mất USB hoặc Bluetooth nếu thực hiện được.
4. Đối chiếu đúng slot và từng cạnh quan sát được, không stuck Held hoặc phát thêm action do repeat. Giữ hai hướng không yêu cầu chuyển động chéo. Đánh Pass theo tổ hợp và model đã thử, ghi Fail theo từng chu kỳ có lỗi, expected/actual, clip/log và mã defect nếu có. Ghi rõ có tái hiện trên bàn phím thứ hai hay không. Event tổng hợp của TC-16/40 kiểm hành vi phần mềm. Kết quả vật lý chỉ áp dụng cho thiết bị, layout và cấu hình trong lần chạy.

| Run / tổ hợp / chu kỳ | Expected | Actual | Status | Evidence / defect |
| --- | --- | --- | --- | --- |
| TC-17/T015 ngày 27/11/2026 | Có trace hardware, visible/offline/focus theo procedure | Chưa bấm thật và chưa có player từ revision đã chọn | Blocked | Xem [bàn giao T014](../reports/week-1-dev-b-handoff.md) |
| TC-17/T015 ngày 30/11/2026 | Có trace hardware, visible/offline/focus theo procedure | Player head d49745d đã build, bị Application Control chặn chạy. Chưa có người thao tác hoặc trace phần cứng | Blocked | Xem [kết quả PR #56](../reports/week-1-dev-b-handoff.md) |

### Phiếu chạy TC-17/T015

- Lượt chạy, thời điểm ICT và người thử —
- Revision, SHA-256 player, KB-01 source/hash và API input —
- Model, firmware nếu biết, layout vật lý/OS, kết nối và cổng bàn phím —
- OS, bản diagnostic hoặc Arena, thư mục log/clip —

Mỗi ô là **số chu kỳ đạt / số chu kỳ đã chạy**. Thêm hành động đặt bom của mỗi slot theo KB-01 cho cả 16 tổ hợp. Chạy 10 chu kỳ mỗi ô. Dấu — là chưa có dữ liệu.

| P1 ↓ / P2 → | Lên + Trái | Lên + Phải | Xuống + Trái | Xuống + Phải |
| --- | --- | --- | --- | --- |
| Lên + Trái | — | — | — | — |
| Lên + Phải | — | — | — | — |
| Xuống + Trái | — | — | — | — |
| Xuống + Phải | — | — | — | — |

| Ca bổ sung | Expected | Actual / trạng thái / evidence |
| --- | --- | --- |
| Nhả phím khi cửa sổ mất focus | Lúc quay lại vẫn suspended; resume chủ động; Held sạch | — |
| Giữ phím xuyên qua lần lấy lại focus | Sau resume chờ nhả rồi nhấn mới ở cả hai slot | — |
| Hai hướng ngược, một trục, tap và giữ dài | Trace đúng slot; một lần nhấn tạo một cạnh, giữ dài không lặp Place | — |
| Visible/offline và Menu → Running → Results | Context hiện đúng; action đúng ngữ cảnh; thấy phản hồi và nút resume | — |

Mỗi lỗi ghi ô P1/P2, chu kỳ, thứ tự nhấn/nhả, cạnh thiếu hoặc thừa, log/clip và defect nếu có.
