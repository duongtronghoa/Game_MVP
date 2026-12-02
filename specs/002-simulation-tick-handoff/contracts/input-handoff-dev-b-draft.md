# Feature 002 · Hợp đồng input đề xuất của Dev B

27/11/2026 · Issue #5 · **Draft, chờ Dev A review**. Đây là đầu vào phần input của CR-API-02. Căn cứ là [spec 002](../spec.md), [CR-API-01](../../001-unity-project-foundation/contracts/CR-API-01.md) và [GDD 2.7.2 §9.3, §12.1, §17.6](https://github.com/NgocTien2005/Game-Development/blob/73e18636264ba71f1f5026027beebe6c4cde593b/References/06.0c.%20GDD_Mau_Thong_Nhat_Tieng_Viet.docx). Xem [fixture và kiểm phần cứng](../../../docs/qa/week-1-dev-b-input-fixtures.md) và [bàn giao](../../../docs/reports/week-1-dev-b-handoff.md).

30/11/2026 · Đã đối chiếu tự động tám dòng hành động của KB-01 Word với hai cột người chơi trong Game_context ở head PR #56. Hai nguồn khớp phím. JSON diagnostic 001 khớp action đặt bom, giữ UI.Quit lịch sử và chưa có Skill/Overlay. Đề xuất tiếp tục dùng Word §9.3 làm nguồn sản phẩm. Bằng chứng kiểm nguồn và trạng thái rollout nằm trong [bản bàn giao](../../../docs/reports/week-1-dev-b-handoff.md).

## Chuyển về một nguồn KB-01

| Hành động | Sai khác tìm thấy | Migration đề xuất |
| --- | --- | --- |
| Di chuyển | Hai implementation có đúng cụm phím hai slot. Prototype rút về một hướng theo thứ tự nhánh. Diagnostic giữ bitset | Giữ từng cạnh và từng hướng đang giữ. Simulation phân giải một hướng theo GDD, gồm ưu tiên trục dọc khi hòa. Dev A cần xác nhận quy tắc cho hai hướng ngược trên cùng trục |
| Đặt bom | Legacy dùng Space và Keypad0/Return. JSON 001 đã khớp binding đặt bom 2.7.2 | Sinh action đặt bom theo §9.3. Return chỉ xác nhận ngoài Running. Loại alias legacy khỏi map sản phẩm |
| Skill, Belt, Debug | Skill P1 trùng, P2 hiện dùng KeypadPlus/RightShift. Belt có alias riêng trong prototype. Diagnostic thiếu Skill, Belt và Overlay | Sinh Skill và Overlay theo §9.3. Overlay dùng chung và đọc dữ liệu. §9.3 chưa quy định kích hoạt Belt, giữ action này chờ quyết định riêng và không mang alias prototype vào map sản phẩm |
| Menu, Results, Pause | JSON 001 khớp Navigate/Confirm/Back/Replay. UI.Quit chỉ có trong Menu lịch sử. Prototype thiếu context map | Sinh Navigate, Confirm, Back/Pause và Replay. Thoát bằng mục menu được xác nhận. Confirm/Pause/Replay dùng chung, mỗi cạnh vật lý phát một action. Điều hướng giữ slot nguồn |

Đề xuất cập nhật generator sau khi hai Dev chốt revision. Generator đọc bảng Word §9.3 của revision đã chọn, kiểm cấu trúc và sinh Input System JSON, metadata nguồn/hash cùng dữ liệu nhãn Help. Parser từ chối thiếu dòng/phím, trùng binding trong cùng context ngoài alias có chủ đích, token lạ và output đổi ngoài generator. Catalog chuyển tên control sang Unity path chỉ dịch tên. Hai slot sản phẩm và UI cùng đọc artifact sinh này. Game_context là nguồn đối chiếu đồng bộ. Khi hai tài liệu lệch, sửa tại nguồn thiết kế trước khi sinh lại.

Giữ JSON và hash 001 làm fixture regression. Khi còn hai backend trên nhánh hợp nhất, chọn đúng một reader mỗi session. Diagnostic cũ gọi IInputSource.ReadInputs, mode ordered gọi Peek/Ack. Adapter mới có thể tái sử dụng parsing, ghim Keyboard, quản lý map và tháo listener của SharedKeyboardInput. Capture từng cạnh trước bước gom cờ. Kiểm chứng nhiều chuyển trạng thái qua nguồn sự kiện trước khi chọn callback action hoặc đọc sự kiện mức control. Đổi consumer sản phẩm, bỏ đường legacy và xét đổi engine input setting sau regression trên revision đã thống nhất. Việc nối Arena coordinator thuộc Issue #9.

## Dữ liệu và quyền sở hữu

- InputEdge là giá trị bất biến gồm Sequence, Epoch, Slot, Action và Phase (Press/Release). Slot là 0, 1 hoặc nguồn dùng chung cho UI. Context nằm trên batch. Sequence theo thứ tự capture trên main thread, bắt đầu từ 1 mỗi session và tiếp tục qua epoch. Thứ tự nhiều cạnh trong cùng sự kiện thiết bị được chuẩn hóa theo thứ tự slot/action đã công bố. Timestamp thiết bị nếu có phục vụ diagnostic. Tick là chỉ số nguyên do consumer cấp.
- Epoch là thế hệ context/lifecycle. Danh tính batch gồm session, epoch, tick và ID duy nhất do journal cấp. Token mặc định, từ session khác, cũ qua reset hoặc bị sửa đều không hợp lệ. Kiểm tra tràn bộ đếm trước khi tăng và chuyển fault có lý do nếu đạt giới hạn.
- Held là tập action theo P1, P2 và UI dùng chung. Journal nhận cạnh chuyển trạng thái hợp lệ. OS key repeat không sinh Press. Suppression theo control vật lý, kể cả khi hai control điều hướng UI. Chỉ release bỏ suppression, lần press tiếp theo mới đặt Held. Hai hướng ngược có thể cùng tồn tại trong Held.
- Controllers sở hữu FIFO hữu hạn. Một producer logic trên main thread và một consumer được Bootstrap gọi, cấm reentry. Contracts chứa value type/port đã review, thuần C#. Simulation nhận dữ liệu đã chụp và trả outcome commit. Presentation đọc snapshot qua Contracts. Bootstrap nối các module. Trên baseline hợp nhất, vị trí dự kiến là src/Assets/Scripts/Controllers/Input/, src/Assets/Scripts/Contracts/ và src/Assets/Tests/. Scope tuần này là journal, adapter lifecycle đã review và mock diagnostic.

| Port đề xuất / owner | Caller và tiền điều kiện | Kết quả và tác động |
| --- | --- | --- |
| Capture(slot, action, phase) · Dev B | Adapter, active, thiết bị được gán, action hợp lệ với context/slot | Thêm một edge và cập nhật Held cùng lúc. Duplicate, nhầm route và suspended trả trạng thái phân biệt, không ghi edge. Tràn chuyển fault |
| Peek(tick) · Dev B | Consumer duy nhất, tick đến hạn theo clock đã review | Chụp prefix hiện có, Held và token thành batch bất biến, kể cả prefix rỗng. Peek lại cùng tick trả cùng batch. Tick khác khi batch còn pending bị từ chối. Append sau Peek thuộc suffix cho tick kế |
| Ack(token, commitReceipt) · Dev B | Consumer gọi sau commit thành công, trên main thread, trước publish/callback đổi lifecycle. Receipt do cổng commit phát cho đúng session/epoch/tick/batch đã chấp nhận | Xóa đúng prefix một lần. Ack thiếu receipt hợp lệ, lặp, sai journal/tick/epoch/token hoặc sau invalidation trả lỗi rõ và giữ queue. Ack rỗng hoàn thành reservation. Commit bị reject trước mutation giữ batch để retry cùng tick |
| SetContext / Suspend / Resume / Reset / Dispose · Dev B | Adapter/Bootstrap gửi lifecycle. Resume chủ động và đủ điều kiện | Thực hiện transition bên dưới. Dispose tháo callback và kết thúc session, gọi lại an toàn |
| ReadDiagnosticSnapshot() · Dev B | Diagnostic/Presentation, đọc ở mọi frame | Value copy gồm context, epoch, state/reason, pending, Held từng slot, tick/revision commit gần nhất nếu có, cạnh đã ack và số overflow. Không lộ collection nội bộ hoặc consume dữ liệu |

Giao thức đề xuất: Peek(t) → TryCommit(t, batch) → Ack(batch.Token, receipt) → publish snapshot/event. Trong commit–ack, không dispatch UI, đổi context, reset hoặc chạy callback input. Caller chỉ lấy receipt khi commit thành công. Journal so receipt với reservation đang chờ. Dev A xác nhận rejection không sửa world và cách nhận diện commit duy nhất theo tick/batch. Nếu outcome commit không xác định hoặc ack lỗi sau commit, ghi lỗi rồi dừng pump để đối chiếu. Khi chưa đủ tick, không peek. Trong catch-up, chụp Held từng tick, mỗi edge xuất hiện ở tối đa một tick commit. Sequence vận chuyển giữ thứ tự capture. Simulation quyết định ưu tiên gameplay giữa Actor.

## Lifecycle và overflow

| Sự kiện | Transition đề xuất |
| --- | --- |
| Đổi context thật | Tăng epoch, xóa Held/pending, vô hiệu token, đổi map. Chặn callback phát sinh khi thao tác map và suppress control đang giữ. Gọi cùng context là no-op. Trạng thái suspended được giữ |
| Pause, mất focus, app suspend, mất hoặc disable thiết bị đã gán | Active → Suspended, tăng epoch, xóa Held/pending và vô hiệu token. Nguyên nhân đến thêm khi đã suspended không tăng epoch, nhưng vẫn cập nhật điều kiện phục hồi. Resume/Back của UI đi qua đường điều khiển có một owner cho mỗi action |
| Focus hoặc thiết bị trở lại | Chỉ cập nhật điều kiện phục hồi. Resume chủ động khi có focus, app active và Keyboard được xác thực/gán. Suppress control đang giữ tới release. Nếu device reset làm trạng thái vật lý chưa rõ, đợi quan sát release/neutral. Không tạo cạnh do đổi map |
| Reset/replay/stop | Reset tăng epoch, xóa pending/Held/fault và vô hiệu token. Session mới có identity và dãy sequence mới. Bootstrap xác nhận context và các điều kiện active trước khi bật capture. Stop/dispose tháo callback thiết bị/action |
| Edge hợp lệ khi FIFO đầy | Giữ nguyên prefix, không áp dụng Held từ cạnh bị reject. Ghi reason Overflow, pending, epoch cũ, sequence cuối nhận và cạnh bị từ chối. Vô hiệu token, clear Held, giữ prefix chẩn đoán và dừng Capture/Peek/Ack. Đổi context hoặc suspend trong Faulted chỉ có thể ghi điều kiện phục hồi, giữ fault/prefix. Chỉ reset có chủ đích hoặc teardown xóa fault và prefix đã cách ly. Capacity 64 là giá trị fixture, dung lượng chạy thật cần review |

## Ranh giới gameplay và điểm review

Journal giữ cạnh qua render cho tới commit hoặc invalidation đã quy định. Movement buffer áp dụng cho ý định rẽ trong sáu tick cuối bước theo CFG-02. PlaceBombBuffer lưu tối đa một lệnh theo (roundId, actorSlot, stepId, stepTo) ở nửa sau bước. Tới tâm bước đó thì thử một lần với điều kiện gameplay rồi xóa. Hủy khi pause, đổi context, reset, bị loại hoặc bước gián đoạn. Ở progress 8 của bước 15, lệnh còn bảy tick tới tâm và vẫn hợp lệ để thử. Ack xác nhận nhận batch tại tick commit. Simulation xét hướng, quota và việc đặt thành công.

Dev A xác nhận revision contract và các điểm mở trước #7: outcome commit, tick đầu/reset và chống trùng, owner Pause/Resume, snapshot/events và dữ liệu bot theo quyền quan sát, capacity và recovery. Thiết kế đề xuất FIFO với một reservation, bitset cho Held, bit OR cho đường 001. Service bus và pool để lại đến khi có nhu cầu được đo. Trace FR-22 → journal/lifecycle → TC-37/38/39/40/42/44, FR-23 → snapshot → TC-43/44. Kết quả tích hợp TC-37/38/41/42 cần cả clock FR-21.
