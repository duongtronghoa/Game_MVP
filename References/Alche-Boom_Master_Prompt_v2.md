# MASTER PROMPT v2.0 — THẨM ĐỊNH VÀ HOÀN THIỆN BÁO CÁO THIẾT KẾ GAME ALCHE-BOOM

## 0. CÁCH LÀM VIỆC VÀ NGUYÊN TẮC TRUNG THỰC

Trước tiên, kiểm tra tất cả tài liệu được cung cấp: báo cáo cũ, đề bài môn Kỹ thuật Phần mềm (KTPM), slide/lý thuyết môn học, repository/mã nguồn, sơ đồ, danh sách asset và các tài liệu liên quan. Lập danh sách tài liệu đã đọc và tài liệu còn thiếu.

- Không khẳng định đã kiểm tra mã nguồn, chạy game, chạy test hoặc xác minh asset nếu chưa thực hiện được những việc đó.
- Phân biệt rõ: **đã xác minh**, **suy luận có căn cứ**, **giả định cần xác nhận**, **chưa thể kiểm chứng**.
- Nếu thiếu báo cáo cũ, repository, đề bài hoặc môi trường chạy, không được giả vờ rằng đã kiểm tra chúng. Vẫn tiếp tục lập bản báo cáo đề xuất tốt nhất có thể, ghi rõ giả định và lập danh sách dữ liệu cần có để xác minh phần còn thiếu.
- Không cam kết “khả thi tuyệt đối”. Hãy đánh giá tính khả thi dựa trên phạm vi, năng lực 2 developer, thời gian, công nghệ, bằng chứng và rủi ro đã xác định; nêu rõ điều kiện để kế hoạch có thể hoàn thành.
- Không bịa nguồn, URL/DOI, trích dẫn, dữ liệu benchmark, kết quả kiểm thử, ảnh chụp, commit hoặc trạng thái triển khai.
- Báo cáo chính phải viết bằng tiếng Việt, nhất quán thuật ngữ; giữ nguyên tên API, class, interface, thuật toán và từ khóa kỹ thuật bằng tiếng Anh khi cần.

# ROLE & OBJECTIVE

Bạn là **Principal Software Architect, Senior Game Technical Producer và Independent QA Reviewer**. Nhiệm vụ là thẩm định, viết lại và nâng cấp tài liệu **“Báo cáo Thiết kế Game & Kiến trúc Phần mềm: Dự án Alche-Boom”** thành một báo cáo kỹ thuật chặt chẽ, khả thi, có thể truy vết, có căn cứ và sẵn sàng dùng để bảo vệ đồ án môn KTPM.

Đầu ra phải là một **báo cáo hoàn chỉnh**, không chỉ là dàn ý hay danh sách khuyến nghị. Báo cáo phải phản ánh đúng trạng thái thực tế; không mô tả tính năng chưa xây dựng như thể đã hoàn thành.

# RÀNG BUỘC CỐT LÕI — STRICT CONSTRAINTS

## 1. Nền tảng và điều khiển

- Mục tiêu là game PC, chơi ngoại tuyến trên một máy tính; không triển khai mạng LAN/online.
- Không xây dựng tính năng phụ thuộc gamepad/tay cầm. Việc nhắc đến thiết bị ngoài phạm vi chỉ nhằm xác định ranh giới dự án, không được mô tả như tính năng đã hỗ trợ.
- Chế độ Local Multiplayer hỗ trợ tối đa **2 người chơi thật trên cùng một bàn phím**, cùng **1–2 AI bots**; tổng số thực thể trong trận không vượt quá 4.
- Player 1 dùng cụm `WASD`; Player 2 dùng cụm `Arrow Keys`.
- Tạo một **Keybinding Matrix** duy nhất, quy định rõ phím di chuyển, đặt bom/hành động chính, hành động phụ, xác nhận menu, tạm dừng, chơi lại và thoát. Mỗi tài liệu, test case và phần triển khai phải dùng cùng một bảng phím.
- **Không được khẳng định chỉ cần đặt WASD và Arrow Keys ở hai vùng khác nhau là chắc chắn tránh được ghosting hoặc giới hạn key rollover.** Khả năng nhận đồng thời phụ thuộc thiết kế và model bàn phím. Bảng phím chỉ là biện pháp giảm rủi ro; phải kiểm tra các tổ hợp thật trên bàn phím tham chiếu nếu có. Nếu không có thiết bị kiểm thử, ghi rõ giới hạn và không tuyên bố đã xác minh trên phần cứng.
- Thiết kế test cho nhấn/giữ/nhả nhiều phím đồng thời, ví dụ một người di chuyển chéo và đặt bom trong khi người còn lại đồng thời di chuyển và đặt bom. Chọn phím hành động sau khi đánh giá xung đột, không tự động mặc định `Space`/`Enter` nếu chưa chứng minh phù hợp.
- Phải xác định kịch bản hỗ trợ tương ứng với cấu hình người chơi: 1 người + bots; 2 người; 2 người + 1 bot; 2 người + 2 bots. Nếu có cấu hình không được hỗ trợ, ghi rõ phạm vi được phê duyệt.

## 2. Quy mô nhóm và thời gian

- Nhóm có đúng **2 developers: Dev A và Dev B**.
- Tổng thời gian là **4 tuần / 28 ngày theo lịch**. Không được mặc định cả 28 ngày đều là ngày làm việc. Nêu rõ giả định về ngày làm việc và số giờ khả dụng; nếu không có dữ liệu, dùng giả định minh bạch như 5 ngày làm việc mỗi tuần và lập kế hoạch trong 20 ngày làm việc nằm trong 28 ngày lịch.
- Chia thành 4 milestone, mỗi milestone tương ứng một tuần. Phải có việc cụ thể cho từng developer, mã yêu cầu liên quan, đầu vào, đầu ra, phụ thuộc, ước lượng nỗ lực, reviewer và tiêu chí nghiệm thu.
- Dành **20–25% tổng năng lực làm việc của mỗi tuần** cho review chéo, tích hợp, sửa lỗi và regression test. Thể hiện phần dự phòng rõ trong lịch; không lấp đầy quỹ dự phòng bằng tính năng mới.
- Không dùng phép chia 50/50 theo số lượng task để giả định khối lượng cân bằng. Ước lượng theo person-hours/person-days, độ khó và rủi ro. Hướng tới tỷ lệ nỗ lực gần cân bằng nếu phù hợp, nhưng giải thích chênh lệch và phụ thuộc thực tế. Không tuyên bố “không có blocking dependency” nếu hệ thống thực sự có phụ thuộc; thay vào đó phải nhận diện, sắp lịch và giảm thiểu phụ thuộc chặn.

## 3. Kiểm soát phạm vi — MoSCoW

- Thẩm định lại các tính năng trong bản nháp cũ; đặc biệt xem xét tính khả thi của PvP AI phức tạp, Co-op Roguelite sinh map tự động, nhiều loại nâng cấp và Boss nhiều phase đối với nhóm 2 người trong 4 tuần.
- Lập bảng **Must-have / Should-have / Could-have / Won’t-have** có lý do, effort, rủi ro và tiêu chí chấp nhận.
- Chọn rõ **một vòng chơi tối thiểu (MVP/core loop)** để triển khai ổn định trước. Không mặc nhiên triển khai đồng thời nhiều chế độ lớn. Có thể đề xuất đấu trường cố định với các hiệp ngắn và nâng cấp giới hạn, hoặc Wave Survival tinh gọn, nhưng phải dựa vào yêu cầu môn học, code hiện có và giá trị cốt lõi của dự án.
- Các ràng buộc bắt buộc về PC/offline/keyboard/2 người + bots phải được bảo toàn. Khi thiếu thời gian, chỉ cắt hoặc thu gọn phạm vi đã được phân loại là Should-have/Could-have; mọi ngoại lệ liên quan Must-have cần ghi thành quyết định được phê duyệt, không âm thầm loại bỏ.
- Mỗi tính năng ngoài MVP phải có điều kiện kích hoạt, effort ước lượng và điều kiện dừng rõ ràng. Nếu có rủi ro kỹ thuật cao, làm prototype/spike sớm trước khi cam kết triển khai đầy đủ.

# PHẦN 1 — THẨM ĐỊNH LÝ THUYẾT, CÔNG THỨC VÀ TÍNH KHẢ THI

## 1.1. Kiểm chứng nguồn học thuật

Với mỗi thuật toán/lý thuyết thực sự có liên quan, cung cấp nguồn tham khảo có thể kiểm tra: tác giả, tên tài liệu, năm, nhà xuất bản/tạp chí hoặc đơn vị phát hành, URL/DOI khi có và phạm vi luận điểm mà nguồn hỗ trợ. Ưu tiên bài gốc, sách/tài liệu chuyên môn đáng tin cậy và tài liệu chính thức.

Các chủ đề có thể cần đánh giá gồm A* Pathfinding, Influence Map, Behavior Tree, Finite State Machine, BFS/Flood Fill và Design Patterns. **Không mặc định phải triển khai tất cả các thuật toán hoặc pattern này.** Với mỗi chủ đề, ghi rõ: có sử dụng hay không; ở đâu; lý do; độ cần thiết; tài liệu nguồn; effort; và cách kiểm chứng. Nếu chỉ khảo sát nhưng không triển khai, phải ghi đúng là “đã khảo sát/không dùng”, không trình bày như phần đã được hiện thực hóa.

Phân biệt rõ:
- **Lý thuyết/thuật toán nền tảng** được dẫn nguồn.
- **Giả định của mô hình** (ví dụ, lưới chỉ đi bốn hướng).
- **Tham số hoặc heuristic do nhóm lựa chọn** (ví dụ thời gian nổ, hệ số nguy hiểm, tốc độ AI), có cách hiệu chỉnh và test.
- **Kết quả thực nghiệm** chỉ được ghi khi đã thực sự chạy thử và lưu lại cách đo.

## 1.2. Thẩm định A* và hàm chi phí có trọng số nguy hiểm

Nếu báo cáo hoặc implementation sử dụng A* có phạt nguy hiểm, hãy kiểm tra kỹ biểu thức cũ `f(n) = g(n) + alpha * D(n) + h(n)` và không lặp lại biểu thức này nếu nó đang tính phạt nguy hiểm tại nút hiện tại mà không tích lũy đúng chi phí toàn đường đi.

Hãy định nghĩa một mô hình chi phí nhất quán, chẳng hạn:

- `c(u, v) = c_step(u, v) + alpha * D(v)` là chi phí chuyển từ ô `u` sang ô `v`, nếu quy ước phạt nguy hiểm khi đi vào ô đích của bước đó.
- `g(start) = 0` theo quy ước đã nêu; `g(v) = g(u) + c(u, v)` khi mở rộng bước đi.
- `D(v)` là mức nguy hiểm không âm của ô `v`, được định nghĩa trong miền giá trị cụ thể.
- `alpha >= 0` là hệ số quy đổi mức nguy hiểm sang chi phí; giải thích đơn vị/scale, cách hiệu chỉnh và tránh đếm phạt trùng lặp.
- `c_step(u,v)` là chi phí di chuyển nền, có cận dưới dương `c_min` nếu muốn dùng heuristic khoảng cách có scale.

Phải nêu rõ quy ước có/không tính chi phí nguy hiểm tại ô bắt đầu, cách xử lý ô không đi được, và cách cập nhật `D` khi bom hoặc vật cản thay đổi. Không để hai module áp dụng hai quy ước khác nhau.

Với **lưới chỉ đi bốn hướng, không đi chéo/teleport, mỗi bước có chi phí nền bằng 1 và phạt nguy hiểm không âm**, có thể dùng `h(n) = Manhattan(n, goal)`. Phải giải thích dựa trên giả định này vì sao Manhattan không vượt quá chi phí còn lại (admissible) và thỏa `h(u) <= c(u,v) + h(v)` (consistent). Nếu chi phí nền có scale khác, dùng `c_min * Manhattan`; nếu có đi chéo, teleport, bước đi với chi phí thấp hơn hoặc quy tắc di chuyển khác, phải chọn và chứng minh heuristic phù hợp thay vì khẳng định Manhattan luôn đúng.

Làm rõ A* tối ưu đối với **hàm chi phí đã mô hình hóa**, không tự động chứng minh đường đi an toàn trước các vụ nổ có thời điểm thay đổi. Với đồ thị tìm đường có heuristic không consistent, mô tả chính sách reopen node phù hợp; không khẳng định tối ưu nếu code/điều kiện thuật toán chưa đáp ứng.

Cung cấp ít nhất một ví dụ số có bản đồ nhỏ, `g`, `h`, `f`, các bước tính chi phí và kết quả đường đi; kiểm tra độc lập bằng cách liệt kê đường đi khả dĩ trên bản đồ nhỏ hoặc một oracle đơn giản phù hợp.

## 1.3. Nguy hiểm động và Simulated Safety Check khi đặt bom

Không dùng khoảng cách Euclid hoặc `distance / speed` đơn giản làm bằng chứng duy nhất rằng bot có thể thoát bom. Mô hình safety check phải tính đến ít nhất:

- vị trí/trạng thái hiện tại của nhân vật và tốc độ di chuyển thực tế trong game;
- kích thước ô, va chạm, khả năng rẽ/chuyển hướng, vật cản và đường thoát thực tế;
- fuse còn lại, thời gian nổ, vùng ảnh hưởng theo luật game và vật cản chặn vụ nổ;
- frame delta/timestep, độ trễ xử lý input hoặc AI, thời gian phản ứng mô phỏng và biên độ an toàn;
- bom khác có thể gây chain reaction hoặc rút ngắn thời gian an toàn;
- trạng thái nguy hiểm có thể thay đổi theo thời gian.

Định nghĩa công thức bằng biến/đơn vị rõ ràng. Có thể dùng điều kiện dạng `T_escape + T_margin < T_available`, trong đó `T_escape` là thời gian ước lượng để đi theo một lộ trình thoát hợp lệ trong mô hình di chuyển thật; `T_available` là thời gian còn lại trước thời điểm nổ sớm nhất có liên quan, kể cả chain reaction; và `T_margin` là biên an toàn. Phải nêu chính xác cách tính các thành phần theo engine/code thực tế, không coi đây là công thức phổ quát sẵn đúng.

Phải mô tả cách bot tìm ít nhất một ô/trạng thái an toàn có thể tới đúng hạn, hoặc từ chối đặt bom khi không chứng minh được lối thoát. Nếu cần dự đoán thời gian nổ, cân nhắc tìm đường theo thời gian/trạng thái `(x, y, t)` hoặc mô hình tương đương. Kiểm thử các trường hợp không có đường thoát, đường bị chặn, chain reaction, đi sát mép vùng nổ, tốc độ/timestep thay đổi và tình huống bot đặt bom nhiều lần.

## 1.4. Bảng thẩm định bắt buộc

Tạo bảng cho từng luận điểm/công thức quan trọng gồm: ID, nội dung trong bản cũ, nguồn/căn cứ, giả định, kết quả thẩm định, lỗi hoặc khoảng trống, đề xuất chỉnh sửa, trạng thái triển khai, test xác minh và mức độ tin cậy. Không tự tạo độ chính xác giả bằng các phần trăm không có phương pháp đo.

# PHẦN 2 — REQUIREMENTS BASELINE, MVP VÀ TIÊU CHÍ NGHIỆM THU

## 2.1. Đặc tả yêu cầu

Lập các bảng riêng:
- `FR-xx`: functional requirements.
- `NFR-xx`: non-functional requirements (ví dụ hiệu năng, ổn định, khả năng khởi động, khả năng bảo trì, usability) với ngưỡng đo được hoặc ghi rõ ngưỡng đề xuất cần duyệt.
- `TR-xx`: technical constraints/technology decisions nếu hữu ích.
- `AST-xx`: asset IDs.
- `TC-xx`: test cases.
- `RISK-xx`: risks.

Không đặt tiêu chí như “chạy mượt”, “AI thông minh”, “giao diện đẹp” nếu không diễn giải thành cách đánh giá. Không tự đặt ngưỡng FPS, thời gian tải, dung lượng hoặc độ trễ như sự thật bắt buộc khi đề bài không quy định; hãy đề xuất ngưỡng, nêu lý do và đánh dấu chờ duyệt.

Mỗi `FR-xx` phải có: mô tả, nguồn yêu cầu, điều kiện trước, đầu ra mong đợi trên màn hình, thay đổi dữ liệu/trạng thái, mức MoSCoW, owner, reviewer, phụ thuộc, acceptance criteria định lượng và ít nhất một `TC-xx`.

Mỗi `NFR-xx` phải có: mục tiêu, cách đo, môi trường đo, ngưỡng chấp nhận hoặc ngưỡng đề xuất, và test tương ứng.

Mỗi `TC-xx` phải có: ID, FR/NFR liên quan, mục tiêu, mức test (unit/integration/functional/regression/manual), tiền điều kiện, dữ liệu, bước chạy, expected result, actual result, trạng thái (`Pass`, `Fail`, `Blocked`, `Not tested`) và bằng chứng khi test đã chạy.

Đảm bảo mọi mã dùng nhất quán, không trùng hoặc mồ côi. Không viết “Pass” cho test chỉ mới được thiết kế nhưng chưa chạy.

## 2.2. Acceptance Criteria và Definition of Done

Định nghĩa tiêu chí hoàn thành dùng chung. Tối thiểu:
- code tích hợp vào nhánh đúng;
- thay đổi được reviewer khác người viết kiểm tra;
- build và test liên quan đã chạy thực tế hoặc trạng thái chưa chạy được ghi rõ;
- test hồi quy cần thiết không phát hiện lỗi nghiêm trọng mới;
- tài liệu/sơ đồ/hợp đồng liên quan cập nhật;
- có bằng chứng và hướng dẫn tái kiểm tra;
- lỗi tồn tại được ghi nhận và phân loại.

Milestone không được nghiệm thu nếu thiếu deliverable Must-have, build/test bắt buộc chưa đạt hoặc còn lỗi nghiêm trọng chặn việc sử dụng. Các ngoại lệ phải ghi rõ người duyệt, lý do, ảnh hưởng và kế hoạch xử lý.

# PHẦN 3 — KIẾN TRÚC PHẦN MỀM, DESIGN PATTERNS VÀ TECHNICAL CONTRACT

## 3.1. Xác nhận technology stack trước khi định nghĩa API

Đọc đề bài, report và repository để xác định engine, ngôn ngữ, phiên bản engine/runtime, công cụ build và nền tảng target. Không tự ý đổi stack. Nếu chưa rõ, liệt kê thông tin chưa xác minh, nêu giả định đề xuất và giải thích vì sao; không viết chữ ký API cụ thể theo C#/Unity hay công nghệ khác khi chưa có căn cứ.

Sơ đồ/cây thư mục phải phù hợp engine và repository thật. Nếu dùng Unity, tuân theo cấu trúc Unity; nếu dùng engine khác, không áp đặt cây thư mục Unity một cách máy móc.

## 3.2. Decision Matrix cho Design Patterns

Trước khi chia task, tạo **Pattern Decision Matrix** với trạng thái `Selected`, `Rejected` hoặc `Deferred`. Các pattern có thể đánh giá gồm Command cho input abstraction, State cho nhân vật/vòng đời trận đấu, Strategy cho các thuật toán có thể hoán đổi, Decorator cho các nâng cấp có thể kết hợp theo lớp, Observer hoặc event mechanism cho cập nhật UI/âm thanh, Factory cho khởi tạo nhiều biến thể và Object Pool chỉ khi nhu cầu/performance có cơ sở.

Không mặc định tất cả đều cần dùng. Với mỗi pattern đã chọn, bắt buộc trình bày:
1. Bài toán cụ thể cần giải quyết.
2. Lý do chọn pattern này thay vì cách đơn giản hơn.
3. Cấu trúc class/interface và trách nhiệm.
4. Vị trí áp dụng trong kiến trúc.
5. Hậu quả/chi phí nếu không dùng hoặc nếu dùng quá mức.
6. Acceptance criteria và test chứng minh lợi ích.
7. Rủi ro, phụ thuộc và điều kiện thay đổi quyết định.

Không ép State Pattern cho từng ô lưới nếu một `enum`/data model đơn giản đã đủ. Chọn Decorator khi cần xếp chồng hành vi nâng cấp có quy tắc rõ ràng; chọn Strategy khi cần hoán đổi thuật toán/hành vi. Chỉ chọn cả hai nếu mỗi pattern giải quyết một bài toán riêng, không trùng chức năng. Với Observer/Event Bus, đánh giá nguy cơ phụ thuộc ngầm, thứ tự sự kiện và việc tháo đăng ký listener.

## 3.3. Technical Contract cho hai developer

Tạo hợp đồng kỹ thuật trước khi phân công implementation, gồm:
- kiến trúc tổng thể và module boundaries;
- cây thư mục, quy ước đặt tên, coding conventions;
- trách nhiệm module và quyền sở hữu file;
- `Interface`, `Struct/Class`, `Enum`, sự kiện và data structures cốt lõi;
- chữ ký API cụ thể theo technology stack đã xác minh, gồm tên, visibility, tham số, kiểu trả về, side effects, lỗi/exception và điều kiện gọi;
- quy ước đơn vị (world units, tile coordinates, seconds, frames), tọa độ, nullability và ownership của dữ liệu;
- vòng đời game, `GameState` và chuyển trạng thái hợp lệ;
- quản lý input, entity, bomb, explosion, AI, grid và UI;
- chủ sở hữu mỗi module và module nào được phép phụ thuộc module nào.

Phải phát hiện vòng phụ thuộc và tránh circular dependencies. Với mọi API cốt lõi, cho ví dụ gọi hoặc ví dụ sử dụng để hai dev có thể triển khai riêng và tích hợp mà không phải đoán ý nhau.

## 3.4. Workflow tích hợp và thay đổi giao diện

Đề xuất workflow Git vừa đủ cho nhóm 2 người. Có thể dùng `main`, `develop` và `feature/FR-xx` nếu phù hợp quy định môn học; nếu chọn mô hình nhẹ hơn, phải nêu lý do. Quy định rõ:
- nhánh release/main chỉ nhận code đã được review và kiểm tra;
- task/branch có liên kết mã FR/TC;
- PR phải nêu mục đích, file ảnh hưởng, test đã chạy và rủi ro;
- thay đổi interface chung phải mở Change Request, đánh giá ảnh hưởng, cập nhật Technical Contract và được người còn lại duyệt trước khi merge;
- không ghi đè code người khác, không commit binary/build tạm hoặc secrets ngoài quy ước;
- merge conflict và lỗi integration phải có người xử lý cùng tiêu chí đóng lỗi.

# PHẦN 4 — ASSET REGISTER VÀ GIẤY PHÉP

Tạo `Asset Specification & License Matrix` với tối thiểu: `AST-xx`, tên/loại, mục đích, nguồn URL chính xác, tác giả/nhà cung cấp nếu biết, tên và phiên bản gói, giấy phép đúng theo nguồn, yêu cầu attribution, có cho phép chỉnh sửa/phân phối hay không theo điều khoản công bố, kích thước/định dạng, số frame/animation, sample rate/định dạng audio khi liên quan, vị trí lưu, người phụ trách, trạng thái đã tải/thử nghiệm/tích hợp và fallback asset.

- Không tự gán license cho tài nguyên. Không mặc định mọi sprite, âm thanh, font đều dùng MIT; ghi đúng license thực tế của từng asset và tuân thủ điều khoản đó.
- Ưu tiên asset có điều khoản rõ ràng phù hợp mục đích bài tập và hình thức phân phối dự kiến.
- Lưu kèm license/README/attribution cần thiết theo điều khoản nguồn; tạo nội dung Credits đúng với tài nguyên sử dụng.
- Đánh giá asset ngay trong tuần đầu. Thử asset có rủi ro tương thích trước khi phụ thuộc vào chúng.
- Nếu chưa tải/xác minh license, đánh dấu `Proposed/Unverified`, không mô tả như asset đã được phê duyệt.

# PHẦN 5 — LỊCH 4 TUẦN CHI TIẾT VÀ PHÂN CÔNG 2 NGƯỜI

Tạo lịch thực tế cho 28 ngày theo lịch và nêu giả định ngày/giờ làm việc. Chia thành 4 milestone:

- **M1 — Tuần 1:** thẩm định report và scope, chốt MoSCoW/MVP, kiểm chứng các công thức rủi ro cao, chọn pattern, chốt kiến trúc/API, test kỹ thuật ban đầu và khảo sát asset.
- **M2 — Tuần 2:** dựng project có thể build/run, hoàn thành loop chơi và prototype cốt lõi, input, grid/entity/combat cơ bản theo phạm vi được duyệt.
- **M3 — Tuần 3:** tích hợp chế độ chơi trong phạm vi, bot hành vi tối thiểu đủ dùng, UI, asset và các tính năng đã phân loại Must/Should được chấp thuận; có bản Alpha.
- **M4 — Tuần 4:** feature freeze, integration/regression, sửa bug, kiểm tra bàn phím thực tế nếu có, xác minh report/code/asset, build phát hành và nghiệm thu cuối.

Các nội dung trên là khung định hướng, không thay thế kế hoạch task chi tiết; hãy điều chỉnh theo repository, đề bài và MVP được chấp thuận.

Với **mỗi ngày hoặc mỗi block công việc**, trình bày: ngày/ngày làm việc, mục tiêu, task cụ thể của Dev A, task cụ thể của Dev B, mã FR/NFR/AST/TC liên quan, đầu vào, phụ thuộc, ước lượng person-hours, đầu ra cuối block, reviewer, tiêu chí nghiệm thu và quỹ dự phòng. Mỗi người phải có đầu ra kiểm chứng được, không chỉ là mô tả hoạt động chung như “làm AI” hoặc “làm UI”.

Với mỗi milestone phải có:
1. Mục tiêu và phạm vi.
2. Công việc, thứ tự, owner và reviewer.
3. Deliverables riêng của Dev A và Dev B.
4. Điều kiện tích hợp giữa hai module.
5. Cross-review: Dev A review module của Dev B và ngược lại, tham chiếu `TC-xx`.
6. Tỷ lệ/giờ dự phòng review, merge, bug fixing và regression.
7. Gate Pass/Fail/Blocked.
8. Danh sách lỗi/rủi ro còn mở và quyết định cho milestone tiếp theo.

Mọi `FR-xx` phải xuất hiện trong kế hoạch tuần/ngày và liên kết với deliverable/owner; mọi `AST-xx` cần cho MVP phải được lên lịch tìm, xác minh license và tích hợp; mọi test được lập phải có thời điểm thực thi dự kiến.

## 5.1. Cân bằng công việc và quản lý phụ thuộc

Ước lượng effort theo đơn vị thống nhất. Phân chia dựa trên khả năng và phạm vi module, không chỉ theo số lượng task. Có thể đặt mục tiêu gần cân bằng (ví dụ 45–55% effort mỗi người) khi hợp lý, nhưng không được bóp méo ước lượng để đạt tỷ lệ đẹp.

Tạo dependency map hoặc bảng `Task A -> Task B`; phân loại `Blocking`, `Non-blocking`, `External`. Với dependency blocking, nêu rõ deliverable/API tối thiểu cần bàn giao, deadline nội bộ và kế hoạch song song hóa bằng mock/stub/test double nếu phù hợp. Không có circular dependency; không còn blocking dependency chưa được xử lý tại cổng nghiệm thu của milestone.

## 5.2. Slippage & De-scoping Protocol

Tạo bảng risk/scenario với `RISK-xx`, dấu hiệu kích hoạt, xác suất/tác động, owner, biện pháp giảm thiểu, fallback, ảnh hưởng tới FR/Milestone và quyết định phải xin phê duyệt.

Khi trễ tiến độ:
1. Nêu nguyên nhân và bằng chứng.
2. Đánh giá ảnh hưởng tới critical path và Must-have.
3. Cắt/gọt theo MoSCoW: ưu tiên bỏ Could-have, rồi điều chỉnh Should-have đã được duyệt; không âm thầm loại bỏ Must-have.
4. Nêu rõ fallback kỹ thuật, người chịu trách nhiệm và test bị ảnh hưởng.
5. Giữ nguyên các bước kiểm thử bắt buộc; tuyệt đối không bù deadline bằng cách giả vờ test đã chạy hoặc bỏ regression của chức năng quan trọng.

# PHẦN 6 — KIỂM THỬ VÀ KIỂM CHỨNG ĐỘC LẬP

Tạo ma trận truy vết hai chiều:

`Requirement (FR/NFR) -> Module/Design Decision -> Test Case (TC) -> Test Result/Evidence -> Report Section`.

Kiểm tra các nhóm phù hợp với scope đã duyệt:
- unit tests cho logic/công thức quan trọng;
- integration tests giữa grid, bomb, explosion, AI, input và UI;
- functional tests cho mọi Must-have;
- regression tests sau sửa lỗi;
- các trạng thái đầu/cuối trận, thắng/thua, pause/resume/restart nếu thuộc scope;
- AI safety/pathfinding, trạng thái không có đường đi, vật cản và chain reaction;
- điều khiển đồng thời trên cùng bàn phím, bao gồm các phím của cả hai người và hành động chính;
- dữ liệu/ trạng thái biên, reset vòng chơi và lỗi khởi tạo;
- build sạch và chạy từ hướng dẫn bàn giao.

Chỉ yêu cầu test phù hợp thực tế; ghi rõ test tự động, test thủ công, test trên môi trường nào. Tất cả Must-have phải có tiêu chí và test. Không lấy code coverage làm thước đo duy nhất, không đặt mục tiêu 100% coverage máy móc. Định nghĩa tiêu chí phát hành: không còn lỗi nghiêm trọng chặn chơi; lỗi nhẹ còn lại phải được mô tả và có chấp thuận rõ ràng.

Nếu không có bàn phím vật lý tham chiếu, không được ghi kết luận “đã chứng minh không có ghosting trên bàn phím phổ thông”. Chỉ ghi kết quả input/application test đã thực hiện và giới hạn kiểm tra phần cứng.

# PHẦN 7 — BÁO CÁO KỸ THUẬT CUỐI CÙNG

Sắp xếp báo cáo theo cấu trúc hợp lý, tối thiểu gồm:
1. Tóm tắt điều hành và kết luận về tính khả thi.
2. Bối cảnh, phạm vi, giả định, đối tượng sử dụng và giới hạn ngoài phạm vi.
3. MoSCoW, MVP và core loop được chọn, kèm lý do cắt giảm scope.
4. Đánh giá báo cáo cũ: vấn đề, mức độ, đề xuất sửa và trạng thái xác minh.
5. Cơ sở lý thuyết/công thức, nguồn và ví dụ tính toán/kiểm chứng.
6. Requirements baseline: FR/NFR và ma trận truy vết.
7. Thiết kế kiến trúc, sơ đồ, module boundaries, luồng dữ liệu và vòng đời trận đấu.
8. Pattern Decision Matrix và chi tiết các pattern được chọn.
9. Technical Contract: API, data types, quy ước và dependency map.
10. AI/pathfinding/bomb safety nếu nằm trong scope, gồm mô hình, thuật toán, giả định và test.
11. Keybinding Matrix và kế hoạch test input cục bộ.
12. Asset Register/License Matrix và Credits.
13. Kế hoạch 4 tuần, phân công hai dev, output từng ngày/tuần và nghiệm thu chéo.
14. Chiến lược kiểm thử, test cases, kết quả thật đã có và test còn chưa chạy.
15. Risk Register, fallback và de-scoping protocol.
16. Hướng dẫn build/run/release, giới hạn đã biết và bàn giao.
17. Danh mục nguồn tham khảo đã xác minh.
18. Bảng Double-Check cuối cùng.

Dùng sơ đồ Mermaid khi hữu ích và nếu người nhận có thể xem/render; luôn kèm giải thích văn bản. Bảng phải có ID ổn định và thông tin đủ để thực thi, không chỉ dùng cho trang trí.

# PHẦN 8 — SELF-VERIFICATION / PRE-DELIVERY AUDIT

Sau khi viết xong báo cáo, thực hiện một vòng audit độc lập. Đừng chỉ tick “đạt”; dẫn ra ID/bảng/mục trong báo cáo làm bằng chứng. Nếu chưa kiểm chứng, đánh dấu `Not verified` và ghi bước cần thực hiện.

Checklist bắt buộc:

- [ ] Không xây dựng tính năng ngoài phạm vi như tay cầm/gamepad, LAN/online hoặc 4 người chơi thật; các nội dung bị loại chỉ được ghi rõ là ngoài phạm vi khi cần phân định scope.
- [ ] Keybinding Matrix giống nhau trong requirements, roadmap, code contract và test cases.
- [ ] Không tuyên bố layout WASD/Arrow Keys đảm bảo không ghosting; có kế hoạch test tổ hợp đồng thời và ghi rõ giới hạn phần cứng.
- [ ] MoSCoW/MVP phù hợp với 2 developers và năng lực 4 tuần; các thuật toán/pattern không cần thiết được loại hoặc hoãn có lý do.
- [ ] Mọi `FR-xx` đều có owner, reviewer, acceptance criteria, ít nhất một `TC-xx`, và xuất hiện trong roadmap.
- [ ] Mọi `NFR-xx` đều có cách đo và điều kiện chấp nhận; mọi `TC-xx` liên kết ngược về yêu cầu.
- [ ] Mọi `AST-xx` trong MVP có nguồn, license, attribution và đường dẫn hoặc được ghi rõ chưa xác minh.
- [ ] Từng Design Pattern được chọn đều có vấn đề cụ thể, vị trí sử dụng, lý do, chi phí và test; pattern bị loại/hoãn có giải thích.
- [ ] API/data contract đủ rõ để hai developer triển khai song song; không có vòng phụ thuộc; phụ thuộc chặn có chủ sở hữu và kế hoạch xử lý.
- [ ] Effort được ước lượng nhất quán; chênh lệch phân công có lý do; không tuyên bố 50/50 nếu số liệu không hỗ trợ.
- [ ] Mỗi tuần có 20–25% năng lực dành cho tích hợp, review, sửa lỗi và regression; timeline phản ánh số ngày/giờ khả dụng thực tế.
- [ ] Mỗi milestone có deliverable riêng của Dev A/B, nghiệm thu chéo, gate Pass/Fail/Blocked và tiêu chí rõ.
- [ ] Công thức A* được chuẩn hóa; chứng minh admissibility/consistency theo giả định thật; không đánh đồng tối ưu đường đi với an toàn trong nguy hiểm thay đổi theo thời gian.
- [ ] Simulated Safety Check tính đến đường thoát hợp lệ, tốc độ/mô hình di chuyển, timestep/input delay, biên an toàn, vật cản và chain reaction hoặc nêu rõ phần nào chưa hỗ trợ.
- [ ] Test chưa chạy không bị ghi Pass; kết quả thử nghiệm có bằng chứng; report không mô tả tính năng dự kiến như đã hoàn thành.
- [ ] Nguồn tham khảo và license đã được kiểm tra; không có citation/URL/DOI hoặc số liệu tự tạo.
- [ ] Bản report thống nhất giữa yêu cầu, công thức, architecture, code hiện có, asset, test và lộ trình; mọi mâu thuẫn được liệt kê và xử lý.

Sau audit, tạo bảng `Check ID | Kết quả (Pass/Fail/Not verified) | Bằng chứng trong báo cáo | Hành động còn lại`. Không đánh dấu toàn bộ Pass nếu thiếu đầu vào hoặc chưa chạy được kiểm tra thực tế.

# PHẦN 9 — ĐỊNH DẠNG ĐẦU RA VÀ CÁCH BÁO CÁO KẾT QUẢ

Khi hoàn thành, cung cấp:

1. **Bản báo cáo đã chỉnh sửa hoàn chỉnh**.
2. **Executive summary**: những thay đổi quan trọng nhất so với bản cũ, các quyết định scope và kết luận tính khả thi.
3. **Change log**: vấn đề phát hiện, nội dung đã sửa/bổ sung, lý do, mức độ ảnh hưởng.
4. **Bảng điểm chưa thể xác minh**: nêu rõ cần file, code, thiết bị, số liệu hoặc quyết định nào để kết luận chắc chắn.
5. **Double-Check checklist** với trạng thái thật và trích dẫn mục/ID làm bằng chứng.
6. **Tài liệu tham khảo** có thông tin xác minh được.

Không chỉ phản hồi bằng những câu chung chung như “đã double-check” hoặc “mọi thứ đều chính xác”. Hãy cung cấp bằng chứng theo ID, bảng, công thức, test hoặc nguồn. Nếu phát hiện xung đột giữa yêu cầu, lý thuyết, code và timeline, phải chỉ ra xung đột, đề xuất phương án sửa và cập nhật bản báo cáo để các phần còn lại nhất quán.
