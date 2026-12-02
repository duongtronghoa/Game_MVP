# Feature 002 · Đầu vào plan, tasks và analyze của Dev B

30/11/2026 · **Bản nháp cho Issue #6**, phát triển từ [spec 002](spec.md), [trạng thái plan](plan.md) và [workflow Spec Kit](../../docs/SPECKIT-WORKFLOW.md). Dev A sở hữu plan, clock và review phần input. Dev B giao [contract draft](contracts/input-handoff-dev-b-draft.md) và [fixture](../../docs/qa/week-1-dev-b-input-fixtures.md) để hai Dev chốt trong feature 002 hiện có. Plan/tasks/analyze chính thức và review input đang chờ.

## Plan · Phần Dev B

| Quyết định | Đề xuất và căn cứ cần chốt |
| --- | --- |
| Tech stack, project path | Issue #4 ghi Dev A chọn src ở 73e1863. PR #56 bao gồm revision đó, thêm patch diagnostic và ghim Unity 6000.6.5f1 (3ff58d469c8a), C#, Built-In 2D, Windows x64, Input System 1.20.1 và UTF 1.8.0. Dev A ghi lượt bổ sung 6000.6.8f1 (237b6593792b), lựa chọn đồng bộ patch còn chờ nhóm. Xem [đối chiếu checkout](../../docs/reports/week-1-dev-b-handoff.md#revision-và-review-issue-4) |
| Boundary | Contracts và Simulation thuần C#. Controllers sở hữu journal, Bootstrap có một consumer, Presentation chỉ đọc giá trị. Giá trị vận chuyển tách khỏi InputFrame prototype và FoundationInputFrame diagnostic |
| Clock và commit | Dev A chọn một clock 60 Hz và định nghĩa tick đầu, pause, catch-up, replay, reject/commit và event ordering. 4 tick/pump và 64 edges là tham số fixture, cần quyết định riêng trước dùng cho runtime. Giữ credit chưa xử lý thấy được |
| Handoff tuần 1 | Dev B bàn giao journal/lifecycle, test và mock snapshot sau gate. Dev A đối chiếu shape của InputFrame, snapshot/events, bot perception và RoundResult Win/Draw. #9 sẽ nối coordinator Arena; #8/#10 xử lý combat và luật mô phỏng bên ngoài gói tuần 1 |
| Constitution check | Đạt về cấu trúc đề xuất: tối đa hai slot input, nguồn KB-01 đơn nhất, DAG, trace FR/NFR/TC, owner/reviewer rõ. Chờ xác nhận: patch nhóm, actual giờ/ngày và reserve, review contract, asset license file và runtime. Bot safety và luật combat không thuộc acceptance journal |
| Rủi ro | RISK-03: rollover theo model, cần T015. RISK-05: archive/asset rights, TC-26. Rủi ro kỹ thuật: nhiều cạnh trong cùng Input System update, read mode chạy song song, lỗi giữa commit–ack, overflow và stale token. Có fixture đảo thứ tự, retry và fault. Chốt các điểm này trong CR-API-02 |

Effort hiện có là 9h cho #5, 6h cho #7, 4h cho #4 và 11h cho #6. Đề xuất chia 9h của #5 thành audit/KB-01 2,5h, contract 3h, fixtures/hardware procedure 2h, asset/wireframe 1,5h. Chia 6h của #7 theo bảng dưới. Đây là effort dự kiến, chưa có giờ làm thực hoặc tổng capacity tuần từ hai Dev. Ví dụ nếu mỗi Dev xác nhận 19h, 15h issue + 4h reserve riêng tương đương 21%. Review chéo, tích hợp/sửa và regression thêm lấy từ reserve, không cộng lại effort kiểm thử đã nằm trong issue.

## Tasks · Phần đề xuất cho tasks.md của 002

| Hạng mục | Owner / reviewer | Phụ thuộc | Dự kiến đầu ra và nghiệm thu |
| --- | --- | --- | --- |
| Baseline #4 | Dev A / Dev B | Chọn revision nhóm | T014 import/compile, XML EditMode/PlayMode, Windows x64 build/smoke 001 và evidence T016. Xác nhận regression command/path trước khi dùng |
| Contract #5 / #6 | Dev A + Dev B, review chéo | Draft #5 và baseline #4 | CR-API-02, clock 60 Hz, MAP/CFG đã chọn, outcomes commit và RoundResult, dependency map, coverage. Ghi cụ thể revision và kết quả review |
| FR-22 · US1 · Journal/lifecycle · #7 · 3h | Dev B / Dev A | #6 và CR-API-02 đã review, scope/path đã chốt | Cây dự kiến src/Assets/Scripts/Controllers/Input/OrderedInputJournal.cs và value types theo contract. FIFO hai slot, token và fault. TC-39/40/42 |
| FR-22 · US1 · Tests #7 · 2h | Dev B / Dev A | Journal và định nghĩa adapter trên baseline | Tests dự kiến src/Assets/Tests/EditMode/OrderedInputJournalTests.cs, fixture lifecycle ở test assembly phù hợp. TC-39/40/42 và phần kiểm độc lập TC-44. TC-37/38 dùng fake consumer, sau đó đối chiếu thêm clock thật thuộc #6 |
| FR-23 · US2 · Mock snapshot #7 · 1h | Dev B / Dev A | CR-API-02 thống nhất dữ liệu đọc, journal ổn định | Mẫu diagnostic immutable có tick/epoch/held/pending/fault và fixture không mutate qua từng pha. TC-43 phần mock; Dev A giữ ownership PlayMode reset 20 lần |
| FR-21/22/23 · US1/US2 · Regression và bàn giao | Dev A + Dev B, review chéo | T014/T016, phần đã chạy của hai Dev | Trace TC-37/38/41/42 với clock khi có, TC-44 migration, evidence runtime, và kết quả review. T015 ghi riêng. Lưu XML/log và thông tin revision trong verification 002 |

Task ID chính thức, lịch và file contract chia sẻ được chốt khi sinh tasks.md. Chạy lần lượt plan → review plan → tasks → analyze trên cùng feature directory, rồi xử lý finding trước implement. Không dùng thay đổi input để mở rộng coverage trong các issue tuần 2.

## Analyze · Findings để đưa vào review chung

| Mức / nguồn | Finding | Hành động và evidence cần |
| --- | --- | --- |
| Chặn implementation · #6/#7 | Layout baseline có revision do Dev A đề xuất ở PR #56, còn patch đồng bộ đang chờ review #4. Issue #6 chưa có review chung về clock/input/snapshot. PR #56 chỉ mang planning status của 002, chưa có tasks.md và CR-API-02 | Hai Dev review CR-API-02 trên revision đã xác nhận, điền plan và sinh tasks chính thức. Sau đó chạy analyze và cập nhật checklist |
| Cao · FR-22, TC-39/40/44 | Spec 002 ghim KB-01 v1.0 và ngoài phạm vi Skill/Overlay, GDD 2.7.2 có Skill/Overlay. Nhánh hợp nhất dùng Both, diagnostic và prototype dùng hai reader, còn spec yêu cầu mode ordered không legacy | Tách mục tiêu migration sản phẩm khỏi fixture 001 và phạm vi journal #7, chỉ bind action đã chốt cho mode đang dùng. Review proposal KB-01 và chỉnh lần lượt spec/plan/contracts, regression dual-reader |
| Cao · FR-21/22, TC-37/38/39/42 | Hai render Update độc lập của prototype và accumulator float không xác nhận tick ownership. Cần định nghĩa thất bại commit trước/sau thay state, clock pause/replay/catch-up và duplicate token | Dev A nối clock fixture 60Hz với fake journal. Đối chiếu expected ở 4/16/17/50/250 ms, partition 30/60/120 FPS và pause 5 giây, trace từng tick. Chốt commit outcome trước code phụ thuộc |
| Cao · FR-23, NFR-05, TC-43/44 | Cần ranh giới mock/live và quyền xem dữ liệu bot. Kiểu FoundationInputFrame đã có trên nhánh hợp nhất, API 002 vẫn đang thiết kế | Hai Dev review snapshot immutable, quyền sở hữu events, thời điểm publish và lọc dữ liệu bot. Giữ CR-API-01 diagnostic truy vết riêng |
| Trung bình · NFR-02/04, TC-17/40/42 | Focus/disable/order cần cả synthetic và physical. Capacity fixture chưa xác định tải thật. AST taxonomy giữa GDD cần diễn đạt nhất quán | Ghi điều kiện gỡ Blocked cho T015, lý do fault và phép reset. Đối chiếu [asset register tuần 1](../../docs/assets/week-1-dev-b-assets-and-wireframes.md) |

Coverage thiết kế cho phần input: FR-22 có TC-37–40/42/44, FR-23 có phần mock TC-43 và migration TC-44, NFR-02/04/05 có fixture tương ứng. FR-21 và acceptance tích hợp còn phụ thuộc clock của Dev A. Kết quả này là review bản nháp. Lần chạy Speckit analyze chính thức cần spec/plan/tasks đầy đủ.
