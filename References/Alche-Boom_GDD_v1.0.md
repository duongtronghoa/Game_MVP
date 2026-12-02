# Alche Boom

Tài liệu thiết kế trò chơi và kiến trúc phần mềm

Phiên bản 1.0 | Ngày 23/10/2026 | Nhóm thực hiện Dev A và Dev B

Alche-Boom được đề xuất là game hành động chiến thuật 2D trên PC, chơi ngoại tuyến với những bình bom giả kim trong một đấu trường nhỏ. Phạm vi bốn tuần tập trung vào một vòng chơi hoàn chỉnh: chọn người và bot, phá vật cản, đặt bom có tính toán, thoát vùng nổ và xác định người sống sót. Hai người dùng cùng bàn phím; tổng số nhân vật không quá bốn.

Kết luận điều hành: phạm vi này có thể lập kế hoạch trong 160 giờ công với điều kiện hai developer có 20 giờ/tuần/người, chốt công nghệ và thử rủi ro input/AI ngay tuần đầu. Đây là đánh giá có điều kiện, chưa phải kết luận từ prototype. Roguelite, sinh bản đồ tự động, boss nhiều giai đoạn và AI cạnh tranh nâng cao được hoãn. Nguồn hiện có chưa cung cấp mã nguồn, đề bài môn học, build hay kết quả chơi thử.

## 0. Kiểm soát tài liệu và hướng dẫn sử dụng

### 0.1 Thông tin dự án và đơn vị chịu trách nhiệm

Tên dự án: Alche-Boom. Câu mô tả sản phẩm: Đặt bình bom, mở đường và tìm lối thoát. Dev A phụ trách luật mô phỏng và dữ liệu; Dev B phụ trách điều khiển, bot và trình bày. Hai người duyệt chéo. Phiên bản 1.0 là thiết kế đề xuất dùng để rà soát đồ án Kỹ thuật Phần mềm; chưa có bằng chứng sản phẩm đã triển khai.

### 0.2 Mục đích tài liệu và người sử dụng

Chương 1–11 quy định trải nghiệm người chơi và luật có thể quan sát. Chương 12–16 xác định ràng buộc, sản xuất, kiểm thử và bàn giao. Chương 17 chứa đặc tả yêu cầu, hợp đồng kỹ thuật, thuật toán, kế hoạch công việc, test và audit để hai developer thực hiện và người đánh giá truy vết. Phụ lục kỹ thuật được đặt riêng trong cùng báo cáo để giữ ranh giới GDD/TDD của mẫu.

### 0.3 Nhãn phạm vi, giả định và quyết định

Must-have/P0 là phạm vi bắt buộc của phương án MVP; Should-have/P1 và Could-have/P2 chỉ thực hiện khi qua cổng kích hoạt ở 14.1. Won’t-have nằm ngoài bốn tuần. Trạng thái thiết kế và trạng thái triển khai được theo dõi độc lập: Đề xuất không có nghĩa Đã duyệt hoặc Đã làm. Nhãn bằng chứng gồm Đã xác minh, Suy luận có căn cứ, Giả định cần xác nhận và Chưa thể kiểm chứng. Mọi số gameplay, ngưỡng hiệu năng và giờ khả dụng dưới đây là đề xuất chờ duyệt, trừ các ràng buộc lấy trực tiếp từ master prompt.

### 0.4 Lịch sử phiên bản và quyết định thiết kế

| Phiên bản | Thay đổi chính | Căn cứ và ảnh hưởng |
| --- | --- | --- |
| 1.0 ngày 23/10/2026 | Điền nội dung Alche-Boom vào 18 chương của mẫu; bổ sung phụ lục thực thi | Chỉ có mẫu và master prompt; không có bản GDD Alche-Boom cũ để so sánh |
| DEC-01 đề xuất | Một đấu trường cố định, một loại bom, cùng luật cho người và bot | Giảm nội dung phải xây dựng và giữ phạm vi hai người cộng bot |
| DEC-02 đề xuất | Bot dùng FSM, BFS và kiểm tra đường thoát theo thời gian | Ưu tiên hành vi kiểm thử được; A* có trọng số chỉ khảo sát ở 17.8 |
| DEC-03 chờ xác nhận | Chọn engine, ngôn ngữ và phiên bản tại block B01 | Chưa có repository game hoặc đề bài để quyết định hợp lệ |

### 0.5 Nguồn dữ liệu chuẩn và tham chiếu chéo

Đã đọc toàn bộ `References/06.0c. GDD_Mau_Thong_Nhat_Tieng_Viet.docx`, `References/Alche-Boom_Master_Prompt_v2.md` và README.md; đã kiểm kê workspace. README chỉ có tên repository. Hai tài liệu trong References là nguồn cấu trúc và ràng buộc; các ví dụ Lantern Keepers trong mẫu không phải dữ kiện Alche-Boom. Chưa có báo cáo cũ, đề bài/rubric, slide KTPM, mã nguồn game, cấu hình build, danh mục asset thực dùng và bàn phím tham chiếu. Danh sách UNV ở 17.13 quy định dữ liệu cần bổ sung.

Các mã MEC/FR/NFR/TR/AST/TC/RISK/DEC/B được giữ ổn định. Bảng KB-01 tại 9.3 là nguồn duy nhất cho phím; mọi hợp đồng và test đọc bảng này. Giá trị gameplay chuẩn đặt tại CFG-01 ở 4.4. Đường dẫn module ở 17.6 là bố cục logic đề xuất, sẽ ánh xạ sang engine sau DEC-03.

## 1. Tổng quan game và ý tưởng cốt lõi

### 1.1 Mô tả ý tưởng cốt lõi trong một câu

Alche-Boom là game đối kháng hành động chiến thuật 2D nhìn từ trên xuống, trong đó một hoặc hai người dùng chung bàn phím để điều khiển nhà giả kim, đặt bình bom phá đường và sống sót trước đối thủ cùng tối đa hai bot.

### 1.2 Tầm nhìn thiết kế và trải nghiệm nhập vai

Người chơi cần cảm nhận được nhịp căng thẳng ngắn giữa đặt bom và thoát hiểm, sau đó hiểu nguyên nhân mình thắng hoặc bị loại. Chủ đề giả kim thể hiện qua bình thuốc, bàn thí nghiệm và dấu hiệu cháy. Giá trị cốt lõi nằm ở khả năng đọc đấu trường và chọn thời điểm đặt bom; hệ phản ứng nguyên tố nhiều lớp không nằm trong MVP.

### 1.3 Các trụ cột thiết kế và mục tiêu không theo đuổi

Ba trụ cột: nguy hiểm đọc được qua ngòi nổ và hình vùng cháy; hai người bắt đầu chơi nhanh trên cùng máy; luật ngắn gọn có thể tái hiện trong test. Phạm vi loại trừ LAN/online, gamepad, bốn người thật, thế giới mở, chiến dịch roguelite và boss nhiều phase. Không đánh đổi điều khiển hai người hoặc bot bắt buộc để lấy nội dung trang trí.

### 1.4 Thể loại, góc nhìn và vai trò người chơi

Thể loại chính là đấu trường đặt bom theo ô. Người chơi trực tiếp điều khiển một nhân vật; bot là đối thủ độc lập với cùng giới hạn đặt bom và sát thương. Camera trực giao cố định cho thấy toàn bộ đấu trường. Người bị loại tiếp tục quan sát tới kết quả, không chỉ huy bot hay tác động đến trận.

### 1.5 Nền tảng mục tiêu và bối cảnh chơi

PC Windows là nền tảng đề xuất trong phạm vi PC ngoại tuyến; kiến trúc CPU, phiên bản Windows và cấu hình máy tham chiếu sẽ ghi sau khi chốt công nghệ. Một bàn phím là thiết bị chơi bắt buộc. Không cần chuột để hoàn thành luồng từ menu đến thoát game. Mục tiêu phiên gặp bạn bè là 5–10 phút với nhiều hiệp ngắn; chưa có dữ liệu thực nghiệm.

### 1.6 Chế độ chơi và thời lượng

Một chế độ Arena free-for-all được dùng cho mọi cấu hình: 1 người + 1 bot; 1 người + 2 bot; 2 người; 2 người + 1 bot; 2 người + 2 bot. Tổng nhân vật từ hai đến bốn, bot từ không đến hai; cấu hình một người không bot bị từ chối. Mỗi lần bắt đầu là một hiệp tối đa 180 giây mô phỏng, không tính pause. Hết hiệp có thể chơi lại hoặc về menu; MVP không có chiến dịch hoặc bảng điểm tồn tại qua các hiệp.

### 1.7 Tóm tắt phong cách hình ảnh và sắc thái

Pixel art 2D với nền phòng thí nghiệm tối vừa, sàn trung tính, nhân vật có đường viền và nhãn P1/P2/B1/B2. Bình bom có ngòi đếm nhịp rõ, lửa ngắn và hình dạng chữ thập. Âm thanh hài hước, gọn và báo trước nổ. Không dùng máu, hiệu ứng che kín màn hình hay rung camera bắt buộc.

### 1.8 Điểm khác biệt nổi bật

Lời hứa trải nghiệm là cuộc đấu giả kim gọn trên một bàn phím, có bot để người chơi luyện tập hoặc lấp chỗ trống. Điểm cần kiểm chứng là cảm giác đối đầu và độ rõ của đường thoát sau khi phá thùng. Đây là định hướng thiết kế, không phải tuyên bố sản phẩm độc nhất hoặc đã có lợi thế thị trường.

## 2. Người chơi mục tiêu thị trường và định vị sản phẩm

### 2.1 Nhóm người chơi chính và phụ

Nhóm chính là người thích trò chơi đối kháng cục bộ, luật học nhanh và các hiệp ngắn. Nhóm phụ là người chơi một mình muốn luyện với bot. Thiết kế không yêu cầu hiểu kiến thức hóa học. Hướng dẫn cần phục vụ người lần đầu chơi game theo ô; phân biệt nhân vật bằng chữ và hình dáng để giảm phụ thuộc nhận biết màu.

### 2.2 Game tương đồng và điểm khác biệt

Tham chiếu ở mức thể loại là dòng game đặt bom đấu trường; các cơ chế được phân tích theo phá vật cản, ngòi nổ và tự gây sát thương, không sao chép sprite, âm thanh, thương hiệu hoặc bản đồ của sản phẩm khác. Chưa thực hiện nghiên cứu đối thủ hay khảo sát thị trường, nên chưa chọn một danh sách so sánh thương mại có kết luận. Đối chứng nội bộ khi chơi thử là bản grey-box với cùng luật và không có lớp mỹ thuật giả kim.

### 2.3 Cam kết trải nghiệm và tiêu chí thành công

Trong thử nghiệm đề xuất với năm người mới, ít nhất bốn người tự xác định đúng phím của mình, đặt một bom và giải thích được vì sao bị loại sau tối đa hai hiệp. Mỗi người phải phân biệt được tường cứng, thùng phá được và vùng lửa bằng tín hiệu ngoài màu sắc. TC-20 và TC-21 ghi cách quan sát; hiện chưa có người tham gia hoặc kết quả.

### 2.4 Mục tiêu kinh doanh và giả thuyết phát hành

Mục tiêu trước mắt là một đồ án có bản chạy được và tài liệu bảo vệ. Không đặt giá bán, doanh số hay kế hoạch phân phối thương mại trong bốn tuần. Nếu muốn phát hành công khai, nhóm phải rà soát tên sản phẩm, quyền asset và điều kiện nền tảng trước khi mở phạm vi mới. Chưa có dữ liệu ngân sách tiền mặt hoặc tài trợ.

### 2.5 Mức độ phù hợp nội dung và dự kiến phân loại độ tuổi

Nội dung hướng tới người có thể đọc hướng dẫn ngắn và phối hợp phím: bạo lực hoạt hình, nổ và bị loại khỏi hiệp, không có máu. Chưa có phân loại tuổi chính thức. Nhóm đánh giá lại âm thanh, hiệu ứng chớp và thông điệp UI ở bản cuối; mọi nhãn tuổi khi phát hành phải theo nội dung và quy trình của nền tảng tương ứng.

## 3. Trải nghiệm người chơi mục tiêu và luồng chơi

### 3.1 Mục tiêu trạng thái thắng và thất bại

Mỗi nhân vật có một mạng trong hiệp. Sau khi giải quyết toàn bộ sát thương của cùng một tick, nếu còn đúng một nhân vật sống thì nhân vật đó thắng; không còn ai là hòa. Nếu còn từ hai nhân vật khi hết 180 giây, hiệp hòa. Thắng có thể thuộc bot. Người bị loại không hồi sinh trong hiệp. Kết quả được chốt đúng một lần và mọi điều khiển gameplay dừng.

### 3.2 Vòng lặp gameplay cốt lõi

Chọn cấu hình → vào đấu trường → quan sát đường đi và bom → đặt bình bom để phá thùng hoặc ép đối thủ → di chuyển tới nơi an toàn → tận dụng đường mới → sống sót hoặc bị loại → xem kết quả → chơi lại. Một quyết định đặt bom có chu kỳ hai giây ngòi nổ cộng thời gian lửa; nhịp thực tế cần hiệu chỉnh qua prototype.

### 3.3 Vòng lặp phụ và dài hạn

Vòng phụ là học tuyến đường và thời điểm đặt bom tốt hơn giữa các hiệp. MVP không có tiền tệ, mở khóa nhân vật, cấp tài khoản hoặc meta progression. Nâng tầm bom là Should-have độc lập, chỉ thêm khi MVP ổn định; nếu không được kích hoạt, mọi hiệp dùng cùng bộ thông số CFG-01.

### 3.4 Trình tự chơi theo từng thời điểm

Người chơi bắt đầu ở góc có hai ô kề trống. Nhấn hướng để đi một ô, nhấn hành động chính để đặt bom tại ô đang đứng yên, rồi rời đi qua hành lang. Bình hiện ngòi nhấp nhịp; sau thời hạn, lửa lan tới thùng đầu tiên và dừng. Thùng biến mất sau xử lý nổ, để lộ lối đi. Nếu người chơi đứng trong lửa, nhãn đổi sang Đã bị loại và họ xem phần còn lại của hiệp.

### 3.5 Luồng trạng thái game và màn hình

Boot → MainMenu → Setup → Countdown → Running → Results. Từ Countdown hoặc Running có thể sang Paused và trở lại đúng giai đoạn trước; mất focus tự chuyển sang Paused và xóa trạng thái phím giữ. Results → Countdown khi chơi lại với cùng cấu hình hoặc MainMenu. Esc ở Running chỉ pause; thoát ứng dụng qua menu có bước xác nhận. Lỗi cấu hình quay về Setup kèm thông báo. Không có chuyển Results → Running mà bỏ reset.

### 3.6 Đường cong độ khó và hướng dẫn nhập môn

Trang Trợ giúp giới thiệu bốn hướng, đặt bom và tự trúng bom bằng sơ đồ một góc an toàn. Cấu hình mặc định đề xuất là một người + một bot. Người chơi có thể chọn hai bot hoặc thêm người thứ hai trong Setup; AI vẫn dùng một mức hành vi, không tăng tốc hay được miễn sát thương. Không thêm tutorial có kịch bản phức tạp vào đường găng; TC-20 đánh giá khả năng học từ trang trợ giúp và một hiệp.

### 3.7 Nhịp phản hồi và phần thưởng

Đặt bom hợp lệ tạo sprite và tiếng đặt ngay trong tick xử lý; đặt bị từ chối hiện lý do ngắn. Nổ tạo hình lửa thống nhất với ô gây sát thương. Bị loại có nhãn chữ và hiệu ứng ngắn, không giữ sprite dễ nhầm là còn sống. Phần thưởng chính là kết quả thắng và cơ hội chơi lại; không phát vật phẩm hoặc điểm thưởng khi hạ đối thủ trong MVP.

## 4. Cơ chế gameplay và quy tắc trò chơi

### 4.1 Phân loại quy tắc và bảng thuật ngữ

Ô là đơn vị vị trí logic. Tick là bước mô phỏng 1/60 giây đề xuất. Tường cứng chặn di chuyển và lửa; thùng chặn di chuyển, bị phá bởi lửa và chặn tia ở vụ nổ đó. Bom là vật chặn sau khi chủ sở hữu rời ô; lửa là vùng gây loại trong thời gian hoạt động. Người và bot đều là Actor. MEC-01 đến MEC-08 liên kết FR và TC ở 17.3.

### 4.2 Di chuyển và vượt địa hình MEC-01

Di chuyển giữa tâm hai ô kề bốn hướng mất 15 tick, tương đương bốn ô/giây. Chỉ bắt đầu bước mới khi kết thúc bước cũ; không đổi hướng giữa bước. Giữ phím tiếp tục từng bước, nhả phím kết thúc bước đang đi rồi dừng. Hai hướng vuông góc cùng giữ dùng hướng được nhấn gần nhất; hai hướng đối nhau triệt tiêu trên trục đó, nếu còn trục hợp lệ thì đi trục còn lại. Cùng tick hòa ưu tiên dọc. Không có bước chéo. Tường, thùng và bom cấm vào chặn bước ngay từ đầu; actor không chặn actor. Mọi Actor dùng cùng luật.

### 4.3 Tương tác đối tượng và hành trang MEC-02

Hành động chính đặt bom tại ô tâm hiện tại khi Actor sống, đang đứng yên và chưa hết hạn mức bom. Nhấn trong lúc đi bị từ chối với dấu nhắc ngắn, không xếp hàng thực hiện muộn. Một lần nhấn tạo tối đa một yêu cầu; giữ phím không tự rải bom. Ô đã có bom hoặc lửa từ chối đặt và không trừ hạn mức. Nếu nhiều Actor cùng ô cùng tick yêu cầu đặt, xử lý theo ActorId tăng dần: yêu cầu thành công đầu tiên chiếm ô, yêu cầu sau nhận OccupiedCell. Khi nhấn hướng và đặt cùng tick tại tâm, xử lý đặt trước bước di chuyển theo thứ tự tick ở 17.6. Không có hành trang, nhặt bom hay tương tác từ xa.

### 4.4 Bom giả kim ngòi nổ và phạm vi MEC-03

Bảng CFG-01 dưới đây là tham số thiết kế đề xuất; thay đổi phải cập nhật test và mô hình safety. Giá trị tick là nguồn thời gian chuẩn để tránh sai khác giữa timer hiển thị và sát thương.

| Tham số CFG-01 | Giá trị đề xuất | Giới hạn và test |
| --- | --- | --- |
| Tốc độ và bước mô phỏng | 15 tick/ô; 60 tick/giây | TC-02; không di chuyển chéo |
| Fuse và lửa | 120 tick; lửa 30 tick | TC-04; khoảng nửa mở [bắt đầu, kết thúc) |
| Số bom còn hoạt động mỗi Actor | 1 | TC-03; trả hạn mức khi bom chuyển sang nổ |
| Tầm nổ | 2 ô theo bốn hướng và ô tâm | TC-05; không tính xuyên tường/thùng |
| Thời lượng hiệp và countdown | 10800 tick và 180 tick | TC-07; pause không làm giảm |
| Bot quyết định và margin | mỗi 6 tick; margin 12 tick | TC-12 đến TC-15; phải đo lại trên engine |

Bom đã đặt vẫn nổ nếu chủ bị loại. Chủ được ra khỏi bom vừa đặt, nhưng không quay vào sau khi rời; mọi Actor khác bị bom chặn ngay. Khi nổ, bom rời danh sách vật cản và tạo lửa; chủ chỉ được đặt bom mới nếu còn sống và thỏa điều kiện khác. Ngòi nổ không phụ thuộc nhạc, frame render hoặc số người.

### 4.5 Quy tắc lan nổ và tình huống biên MEC-04

Từ tâm, duyệt tối đa hai ô trên mỗi trục. Tường cứng dừng tia trước ô tường. Thùng nhận lửa, đánh dấu phá và dừng tia sau ô đó. Gặp bom thì kích nổ dây chuyền trong cùng tick, tia của bom trước dừng tại ô bom. Tất cả bom đến hạn/kích chuỗi trong một tick dùng cùng ảnh chụp vật cản đầu tick; phá thùng chỉ áp dụng sau khi gom đủ vùng nổ. Mỗi bom chỉ xử lý một lần; lửa chồng ô dùng hợp các khoảng gây hại, không tạo thêm mạng hay nhiều lần thưởng. TC-05, TC-06 và TC-25 kiểm tra ranh giới này.

### 4.6 Mối nguy đối thủ và chiến đấu MEC-05

Lửa loại mọi Actor chạm vùng gây hại, kể cả chủ bom. Không có sát thương do va chạm với Actor khác. Khi đang bước giữa hai tâm, Actor được xem chiếm cả ô xuất phát và ô đích cho mục đích sát thương; mô hình bảo thủ này phải được biểu diễn rõ bằng thân/đường chuyển động. Chỉ kiểm tra sống/thắng sau khi xử lý toàn bộ Actor cùng tick, tránh ưu tiên theo thứ tự danh sách. Bot không có thông tin input tương lai hoặc miễn nhiễm bom.

### 4.7 Mạng hồi sinh và checkpoint MEC-06

Actor chỉ có Alive hoặc Eliminated; một chạm lửa hợp lệ chuyển sang Eliminated đúng một lần, hủy chuyển động và yêu cầu input tiếp theo. Không có hồi sinh hoặc checkpoint trong hiệp. Chơi lại dựng mới toàn bộ grid, bom, lửa, Actor và timer từ cùng cấu hình. Tín hiệu giải thích tự trúng bom xuất hiện ở Results khi xác định được chủ nguồn nổ; hòa do nhiều người chết cùng tick vẫn giữ kết quả hòa.

### 4.8 Kinh tế tiền tệ và chi phí tiến triển MEC-07

Không áp dụng kinh tế trong MVP: không tiền ảo, cửa hàng, điểm kinh nghiệm hoặc mua bom. Hạn mức bom là tài nguyên chiến thuật ngắn hạn, không được tích trữ qua hiệp. Loại bỏ kinh tế dài hạn giúp kiểm thử cân bằng với một bộ thông số và phù hợp lịch 2 developer. Không có giao dịch tiền thật.

### 4.9 Nâng cấp và cân bằng MEC-08

Ứng viên Should-have FR-14 là một loại bột tăng tầm từ hai lên ba ô, tối đa một cấp, hết hiệu lực khi hết hiệp. Thùng chứa vật phẩm phải được ghi cố định trong dữ liệu, không suy đoán xác suất rơi. Chỉ bật khi qua gate ở 14.1; nếu bật phải thêm safety theo range mới và TC-23. Chưa có dữ liệu cân bằng, chưa đưa nâng cấp vào ngân sách Must-have hoặc mặc định khi chạy.

### 4.10 Vật lý va chạm và mô phỏng thế giới

Mô phỏng dựa trên ô, không dùng đẩy vật lý để quyết định luật. Actor có thể chồng vị trí với Actor khác để tránh bài toán kẹt đường giữa hai người và đặt chỗ đa tác tử. Không đẩy thùng, đá bom hoặc làm bom nảy. Hình vẽ chuyển động nội suy giữa tâm ô; vùng va chạm luật và hình lửa phải có thể so sánh ở chế độ debug nội bộ.

### 4.11 Yếu tố ngẫu nhiên cân bằng và tính xác định

Bản đồ và thùng của LVL-01 cố định. Thứ tự spawn cố định theo slot; bot chọn hòa theo thứ tự hướng chuẩn, nên đầu vào cùng tick và cấu hình phải tái hiện cùng trạng thái trong mô hình logic. Không cam kết deterministic giữa mọi nền tảng khi chưa có code. VFX trang trí có thể ngẫu nhiên nhưng không được tác động luật. Chế độ đổi bản đồ hoặc random item không thuộc MVP.

### 4.12 Lưu tải chơi lại và gỡ lỗi

Không lưu hiệp đang chơi hoặc lịch sử thắng thua. Đóng game bắt đầu lại từ MainMenu. Nếu FR-15 được kích hoạt, chỉ lưu tùy chọn âm lượng và hiển thị với phiên bản dữ liệu; file hỏng khôi phục mặc định và thông báo. Chế độ debug nội bộ cho nạp fixture, tick step và hiển thị grid phải bị tắt trong bản nộp; TC-24 kiểm tra bản sạch và TC-27 kiểm tra khởi tạo lỗi.

## 5. Nhiệm vụ màn chơi và tiến triển

### 5.1 Cấu trúc chiến dịch và sơ đồ mở khóa

Không có chiến dịch hoặc khóa màn. Setup → LVL-01 → Results là toàn bộ tuyến bắt buộc. Mọi cấu hình hợp lệ dùng cùng bản đồ và quy tắc. Chuyển cấu hình chỉ thực hiện trước countdown hoặc sau khi về menu, không thêm người/bot giữa hiệp.

### 5.2 Hướng dẫn và bản chơi thử đầu tiên

Trang trợ giúp có hình một bom và hai lối rẽ, chỉ rõ lửa đi thẳng và bị thùng chặn. Bản chơi thử kỹ thuật đầu tiên ở M2 phải cho hai người vào trận, đặt bom, tự bị loại và chơi lại. Bot ở M1 là spike an toàn độc lập; M3 tích hợp vào luồng đầy đủ. Một người chưa biết game được yêu cầu chọn cấu hình và tự thử đặt rồi tránh bom.

### 5.3 Đặc tả LVL-01 Phòng thử giả kim

LVL-01 là đấu trường 13 cột × 11 hàng, tính cả viền tường. Spawn P1=(1,1), P2=(11,9), B1=(11,1), B2=(1,9); chỉ dùng slot có mặt trong cấu hình. Mỗi góc có bảy ô trống bắt buộc gồm spawn, hai ô trên mỗi trục và hai ô rẽ, tạo đường thoát ba bước khỏi bom tầm hai. Trụ cứng đặt ở các giao điểm x và y đều chẵn bên trong; bố trí thùng cố định được ghi ở 17.1. Mục tiêu là sống sót tới kết quả, thời lượng tối đa ba phút mô phỏng.

### 5.4 Đường đi chính nhánh phụ và bản đồ

Các hành lang bao quanh trụ tạo nhiều vòng thoát; thùng phân tách đường đầu trận. Người chơi có thể phá thùng để mở đường đến trung tâm hoặc ép góc đối thủ. Không có cửa ra, hố sâu hay nhánh bí mật. Bản đồ ở 17.1 là fixture thiết kế; công cụ kiểm tra phải xác nhận spawn trống, ít nhất hai ô kề có thể đi và có khả năng nối vùng sau khi phá thùng. TC-10 bao gồm lỗi thiếu spawn.

### 5.5 Nhiệm vụ và điều kiện thử thách

Mục tiêu HUD duy nhất là Sống sót. Các nhiệm vụ dạy chơi là tác vụ kiểm thử, không phải hệ quest trong sản phẩm: di chuyển, đặt bom, tránh lửa và xem kết quả. Không thưởng điểm cho đứng yên hoặc kéo dài hiệp. Nếu hết giờ và còn nhiều người, hòa là kết quả hợp lệ để ngăn một hiệp kéo dài vô hạn.

### 5.6 Nhịp độ phụ thuộc và gợi ý

Đầu hiệp có countdown ba giây để nhận diện slot và phím. Góc spawn cung cấp lối thoát trước khi đặt bom đầu tiên, nhưng không bảo đảm người chơi sẽ chọn đúng đường. Gợi ý đặt bom không hợp lệ hiện ngắn gần HUD, không che ô chiến đấu. Sau hiệp, nút Trợ giúp luôn truy cập được để xem lại luật lan lửa và phím.

### 5.7 Hoàn thành và khả năng chơi lại

Results hiển thị người thắng hoặc Hòa, lý do timeout/nổ đồng thời nếu có, Chơi lại và Về menu. Chơi lại giữ số người/bot nhưng đặt lại mọi dữ liệu runtime. Không có thành tựu nền tảng hoặc bảng xếp hạng. Giá trị chơi lại đến từ người đối đầu và lựa chọn chiến thuật trên cùng bản đồ, cần được kiểm chứng bằng TC-20.

## 6. Thế giới trò chơi địa lý và môi trường

### 6.1 Bối cảnh thế giới và tổ chức không gian

Bối cảnh đề xuất là phòng thử của một hội giả kim, nơi các học việc tranh tài bằng bình nổ vô hại theo phong cách hoạt hình. Chỉ đấu trường có thể tương tác; giá sách và bàn thí nghiệm ngoài viền là nền. Không có khu trung tâm phải đi bộ qua trước mỗi hiệp.

### 6.2 Khu vực và địa điểm

AREA-01 là LVL-01 với bốn góc spawn và vùng giao tranh trung tâm. Mỗi góc có số slot và biểu tượng khác nhau, không thêm luật địa hình riêng. Nền khu trung tâm dùng họa tiết nhẹ để không gây nhầm với tường/thùng. Các khu vực khác được hoãn sau khi đánh giá MVP.

### 6.3 Tỉ lệ thế giới di chuyển và định hướng

Một ô logic là một đơn vị thiết kế; world unit của engine chưa xác nhận và phải ánh xạ ở DEC-03. Đi qua bốn ô trống mất một giây mô phỏng. Tọa độ nguyên có gốc ở góc trên trái, x tăng sang phải, y tăng xuống dưới. Không có teleport, leo cao hoặc camera xoay làm đảo hướng.

### 6.4 Đối tượng và vật thể tương tác

ENV-WALL có bề mặt liền cứng, ENV-CRATE có nắp/rạn dễ phân biệt, BOMB-01 có ngòi, FLAME-01 có tâm và bốn nhánh. Trạng thái thùng chỉ Intact/Destroyed; không dùng class State riêng cho từng ô. Đạo cụ ngoài viền không có collider logic và không thể đặt bom lên.

### 6.5 Thời tiết ngày đêm và thời gian

Không áp dụng chu kỳ thời tiết/ngày đêm. Ánh sáng nền cố định. Thời gian gameplay gồm countdown, timer hiệp, fuse và lửa theo tick; tất cả dừng trong pause. Đồng hồ hệ điều hành không quyết định thời điểm nổ hoặc thắng thua.

### 6.6 Ánh sáng và khả năng nhận biết môi trường

Ưu tiên nhận biết bom, lửa, Actor và đường trống. Bóng trang trí không làm vùng trống giống vùng cấm. Lửa phải phủ đúng ô nguy hiểm, không vẽ quá rộng đến ô an toàn. Nếu sprite nguồn không đáp ứng, dùng ô màu và viền tự tạo làm fallback trong prototype; không phụ thuộc shader đặc biệt.

### 6.7 Lưu trạng thái và kể chuyện qua môi trường

Thùng bị phá chỉ tồn tại tới hết hiệp. Chơi lại trả căn phòng về trạng thái gốc, thể hiện đây là các lượt thử độc lập. Bảng hiệu và bình mẫu tạo bối cảnh, không có nhật ký cần đọc hay biến thế giới lưu dài hạn. Đây là lựa chọn phạm vi, không phải lỗi thiếu hệ lưu.

## 7. Nhân vật trí tuệ nhân tạo và cốt truyện

### 7.1 Hồ sơ nhân vật người chơi

P1 và P2 là hai học việc giả kim có cùng năng lực. P1 dùng biểu tượng hình tròn, P2 hình tam giác; nhãn chữ được vẽ trên đầu. Ngoại hình không tạo chỉ số khác biệt. Danh tính và tên truyện là phần trang trí đề xuất, không cần viết tiểu sử dài để hiểu luật.

### 7.2 NPC thân thiện và tương tác

Không có NPC thân thiện điều khiển được hoặc trao nhiệm vụ trong MVP. Hướng dẫn hiển thị bằng trang Trợ giúp thay cho nhân vật dẫn chuyện. Vì vậy không cần hệ hội thoại, định tuyến nhiệm vụ hoặc lựa chọn trả lời.

### 7.3 Vai trò AI và hành vi

B1/B2 là đối thủ. Bot đọc cùng grid, vị trí hiện tại và bom đã xuất hiện; ưu tiên Escape → SeekTarget → PlaceBomb → Escape, với Idle khi chưa tìm được đường. Bot chỉ đặt bom khi đứng yên và mô phỏng chứng minh có lối thoát dưới dự báo hiện tại. Khi không có lối an toàn, từ chối đặt; khi đã bị vây có thể chết như người chơi. Không mô tả bot bất bại hoặc an toàn tuyệt đối. Mô hình, giới hạn và test nằm ở 17.7.

### 7.4 Danh sách nhân vật và mối quan hệ

P1 và P2 là đối thủ ngang quyền, không có đội hoặc sát thương đồng đội riêng. B1 và B2 cạnh tranh với tất cả Actor còn lại, kể cả nhau. Slot bị tắt không xuất hiện và không để lại bom/điểm spawn có tác động luật. Tên và hình dạng bot phải khác nhãn người thật.

### 7.5 Tiền đề và chủ đề cốt truyện

Tiền đề một câu trên màn tiêu đề: Các học việc tranh tài trong phòng thử giả kim. Chủ đề là nhanh trí và tự chịu hậu quả của bình bom. Trận đấu bắt đầu ngay từ Setup; không có bước ngoặt hoặc kết thúc truyện chặn gameplay. Cốt truyện dài được loại khỏi kế hoạch bốn tuần.

### 7.6 Tiến triển câu chuyện và phân nhánh

Không áp dụng phân nhánh hoặc tiến trình truyện. Kết quả thắng/hòa chỉ là kết quả hiệp, không mở khóa đoạn kết mới. Nếu mở rộng sau đồ án, cần FR mới và ước lượng nội dung, không diễn giải đây là phần đã được duyệt.

### 7.7 Cắt cảnh hội thoại và trình bày

Không có cắt cảnh hoặc lồng tiếng. Countdown khóa điều khiển ba giây nhưng vẫn hiển thị HUD và bảng phím; Results mở thao tác menu sau khi chốt kết quả. Không cần nút bỏ qua phim. Hoạt ảnh nổ không kéo dài thời gian gây hại ngoài CFG-01.

### 7.8 Hoạt ảnh nhân vật và biểu cảm

Mỗi Actor cần trạng thái đứng, di chuyển và bị loại. Mục tiêu nội dung là một frame đứng, hai frame đi cho mỗi hướng và hai frame loại; được phép dùng sprite tĩnh lật/hướng kết hợp nhãn trong fallback. Cần kiểm tra frame thật trước khi cam kết dùng gói ngoài. Không suy ra gói asset đã có đầy đủ animation chỉ từ hình preview.

## 8. Định hướng mỹ thuật và thiết kế tài nguyên

### 8.1 Cẩm nang mỹ thuật

Định hướng là pixel art có viền, sàn xám tím nhạt, trụ tối, thùng nâu và lửa vàng cam. Dấu nguy hiểm dùng hình ngòi/nhánh chữ thập, không chỉ đổi đỏ. Độ tương phản và khả năng nhận biết được đánh giá qua tác vụ TC-21 ở 720p; chưa có chứng nhận trợ năng hoặc art bible được duyệt.

### 8.2 Nhân vật môi trường và đạo cụ

Lưới mỹ thuật đề xuất 16 × 16 pixel/ô, phóng nguyên lần và giữ điểm neo tâm chân. Thùng nguyên có hình khối riêng; thùng đã phá không còn collider hoặc sprite gây nhầm. Nhân vật luôn nằm trong ô có thể đi. Bom và lửa tự tạo phải cùng kích cỡ lưới để không làm lệch cảm nhận phạm vi.

### 8.3 Hoạt ảnh và hiệu ứng hình ảnh

Ngòi bom phản ánh fuse còn lại; nửa giây cuối có nhịp rõ hơn nhưng không chớp toàn màn. Lửa hiển thị suốt khoảng gây hại rồi biến mất đúng lúc. Sự kiện loại Actor có hiệu ứng ngắn và nhãn trạng thái. Hạn chế số lớp VFX để không che bom cạnh nhau; TC-18 kiểm tra chồng nhiều vụ nổ.

### 8.4 Bố cục camera và khung hình

Camera cố định, chứa toàn bộ 13 × 11 ô và HUD ngoài vùng chơi. Tỉ lệ cửa sổ khác 16:9 dùng letterbox hoặc vùng nền thừa, không cắt viền bản đồ. Không rung, zoom động hoặc camera riêng cho từng người. Quy tắc camera tương ứng FR-10 và TC-19.

### 8.5 Màu sắc và độ dễ đọc

Nhãn P1/P2/B1/B2 và hình nhận diện giữ nguyên kể cả khi bỏ màu. Tường/thùng/bom phân biệt bằng hình và đường viền. Thông báo lỗi không chỉ phát tiếng. Văn bản gameplay mục tiêu ít nhất 18 px ở 1280 × 720 và không bị cắt khi có dấu tiếng Việt; đây là ngưỡng đề xuất của NFR-03.

### 8.6 Danh mục và quy tắc đặt tên

AST-01 nhân vật, AST-02 môi trường, AST-03 bom/lửa, AST-04 SFX và AST-05 font thuộc Must-have. AST-06 nhạc chỉ là Could-have. Đặt tên file theo `ast_03_bomb_idle_00`, dùng chữ Latin thường và gạch dưới. Bảng license ở 17.10 phân biệt nguồn đã đọc với file chưa tải; không có asset nào được coi Đã tích hợp tại thời điểm lập GDD.

## 9. Giao diện điều khiển và khả năng tiếp cận

### 9.1 HUD và truyền đạt trạng thái

HUD-01 hiển thị thời gian hiệp ở giữa phía trên, các slot cùng nhãn Alive/Eliminated và hạn mức bom khả dụng ở hai bên. Người xem phải phân biệt người thật và bot. Countdown và Paused có chữ lớn ở giữa; khi Results xuất hiện, timer ngừng và giao diện cho biết người thắng hoặc lý do hòa. HUD không che ô ngoài cùng hoặc fuse.

### 9.2 Menu và điều hướng

MainMenu gồm Bắt đầu, Trợ giúp, Credits và Thoát. Setup gồm số người 1/2, số bot 0/1/2, xác nhận và trở lại; nút bắt đầu vô hiệu khi không hợp lệ, kèm lý do. Pause gồm Tiếp tục, Trợ giúp, Về menu và Thoát; hai lựa chọn bỏ hiệp phải xác nhận. Toàn bộ menu sử dụng bàn phím. Không có trường nhập tên cần nhận văn bản trong lúc chơi.

### 9.3 Ánh xạ phím và tùy chỉnh điều khiển

KB-01 là bảng phím chuẩn duy nhất, phiên bản đề xuất 1.0. Chọn F và phím `/` của cụm phím chính vì là các phím thường, không cần numpad hoặc tổ hợp modifier; hai hành động chính khác nhau và không trùng điều hướng menu. Đây mới là đánh giá xung đột logic, chưa là xác minh điện tử bàn phím. Không hỗ trợ đổi phím trong phạm vi hiện tại; nếu bàn phím tham chiếu không nhận đủ tổ hợp, sửa KB-01 trước khi duyệt baseline rồi chạy lại toàn bộ TC-16/17. Không tạo bảng phím phụ khác trong code hoặc tài liệu.

| Hành động và ngữ cảnh | Player 1 hoặc phím chung | Player 2 |
| --- | --- | --- |
| Đi lên / trái / xuống / phải khi Running | W / A / S / D | Up / Left / Down / Right |
| Đặt bom khi Running | F | `/` ở cụm phím chính, không phải Numpad Divide |
| Hành động phụ | Không có, không gán | Không có, không gán |
| Điều hướng menu | W/S hoặc Up/Down; A/D hoặc Left/Right đổi giá trị | Phím chung theo ô bên trái |
| Xác nhận menu | Enter, chỉ trong menu và Results | Phím chung |
| Pause / resume / trở lại | Esc, theo trạng thái | Phím chung |
| Chơi lại | R tại Results; cũng có nút Chơi lại qua menu | Phím chung |
| Thoát | Q tại MainMenu mở xác nhận; hoặc chọn Thoát trong menu | Phím chung |
| Xác nhận / hủy thoát | Enter / Esc khi hộp xác nhận đang mở | Phím chung |

WASD và Arrow Keys ở hai vùng không bảo đảm chống ghosting/rollover; nhận nhiều phím phụ thuộc model và ma trận phím. Microsoft cung cấp demo kiểm tra tổ hợp và cảnh báo rằng một tổ hợp hoạt động không chứng minh mọi tổ hợp khác hoạt động [S-04]. TC-16 thử input ứng dụng; TC-17 cần người dùng nhấn thật trên model được ghi nhận. Input mô phỏng không chứng minh giới hạn phần cứng.

### 9.4 Camera và tùy chọn

Giữ camera cố định để hai người luôn thấy cùng thông tin. Cửa sổ tối thiểu mục tiêu 1280 × 720; tỉ lệ khác được giữ toàn đấu trường bằng vùng nền thừa. Không có tùy chọn camera tác động luật, không chuyển hướng điều khiển khi đổi kích thước. Mất focus tự pause và không tự chạy lại khi quay về.

### 9.5 Hướng dẫn và trợ giúp

Trang Trợ giúp đọc trực tiếp nhãn hành động từ KB-01: cách đi, đặt, luật tự trúng và dừng tia ở thùng. Hình chữ thập giải thích phạm vi nhưng không là tính năng hiển thị preview cho mọi bom trong hiệp. Có thể mở từ menu chính, pause và Results. Đóng trợ giúp trong pause quay về pause, không làm fuse tiếp tục chạy.

### 9.6 Phản hồi lỗi và trạng thái trống

Các lý do từ chối gồm Đang di chuyển, Đã có bom, Chưa có bom khả dụng và Không thể đặt trên lửa. Thông báo không lặp mỗi frame khi giữ phím. Sai dữ liệu map hiển thị Không thể bắt đầu đấu trường và cho trở lại Setup; không đưa Actor vào ô thiếu. Tệp âm thanh lỗi dùng fallback im lặng có hình báo tương ứng và ghi log, nhưng phát hành phải được rà soát AST trước.

### 9.7 Trợ năng và thiết kế hòa nhập

Tín hiệu quan trọng có hình/chữ đi kèm âm; camera không rung; nhãn slot không chỉ dựa màu. Menu có focus nhìn rõ, dùng được chỉ bàn phím. Mục tiêu chữ tối thiểu 18 px tại 720p và không nhấp nháy toàn màn là tiêu chí kiểm tra nội bộ. Đổi phím, screen reader và xác nhận tuân thủ tiêu chuẩn trợ năng đầy đủ chưa nằm trong phạm vi; ghi giới hạn này trong bàn giao.

### 9.8 Bản địa hóa và ngôn ngữ

MVP dùng tiếng Việt. Chuỗi UI đặt trong bảng dữ liệu có mã, không chèn chữ cố định vào sprite. Font phải có dấu tiếng Việt; kiểm tra các chuỗi Thắng, Hòa, Đã bị loại và Không thể bắt đầu. Tiếng Anh là ứng viên sau đồ án, chưa được tính trong lịch.

### 9.9 Luồng màn hình và wireframe

FLOW-01 theo 3.5 là nguồn chuyển trạng thái; không có màn đăng nhập. WF-01 bố cục chức năng: hàng trên là HUD; vùng giữa là toàn bản đồ 13 × 11; hàng dưới là gợi ý hành động/ngữ cảnh. Khi pause, lớp phủ trung tâm có focus và nền vẫn cho thấy trận đã đóng băng. Khi Results, phủ kết quả và hai nút rõ ràng. Đây là đặc tả wireframe bằng bố cục, chưa phải hình chụp sản phẩm.

## 10. Âm thanh âm nhạc và hội thoại

### 10.1 Bản sắc âm thanh

Âm thanh bình thủy tinh, tiếng ngòi và tiếng nổ hoạt hình tạo sắc thái thí nghiệm vui. Âm báo phải ngắn, phân biệt đặt hợp lệ, từ chối, nổ và kết quả. Không dùng âm thanh thay thế hoàn toàn hình lửa hoặc nhãn bị loại. Chưa có bản mix hoặc đánh giá mức âm thực tế.

### 10.2 Trạng thái âm nhạc và chuyển tiếp

Nhạc AST-06 là Could-have ngoài MVP. Nếu kích hoạt FR-16, chỉ có một loop menu/gameplay, giảm âm khi pause và dừng khi thoát. Điều kiện là nguồn gốc rõ ràng và không dùng quỹ regression; không đặt nhiều lớp nhạc thích ứng. Thiếu nhạc không ảnh hưởng gate Must-have.

### 10.3 SFX và phản hồi tương tác

AST-04 bao gồm bốn cue tối thiểu: đặt bom, nổ, bị loại và xác nhận menu/kết quả; cue từ chối có thể dùng chung tiếng UI thấp hơn. Gom nhiều vụ nổ cùng tick với giới hạn voice đề xuất tám để tránh chồng âm; con số phải đo ở TC-18. Sự kiện gameplay chỉ phát một lần sau khi commit trạng thái, không phát lại do UI render.

### 10.4 Hội thoại phụ đề và âm lượng

Không có lời thoại cần phụ đề. Nhãn văn bản giải thích các tín hiệu liên quan gameplay. Điều chỉnh âm lượng tổng trong phiên thuộc FR-12; ghi nhớ qua lần mở ứng dụng là FR-15 tùy chọn. Mặc định đề xuất 70%, có mute và vẫn chơi hiểu được khi mute.

### 10.5 Không gian âm và bàn giao

Âm thanh stereo đơn giản, không là dữ liệu giúp bot hay người thắng nhờ phần cứng âm thanh. File SFX đích đề xuất WAV PCM 44,1 kHz 16 bit mono; nhạc OGG stereo nếu được duyệt. Đây là đặc tả chuyển đổi, chưa phải thông tin file tải về. Phải ghi file thực tế và kiểm tra clipping/độ trễ trước khi tích hợp.

## 11. Chơi đơn nhiều người và tính năng trực tuyến

### 11.1 Vòng đời chơi một người

Người chơi chọn 1 người + 1 hoặc 2 bot, vào cùng Arena như chế độ hai người. Không cần tài khoản, mạng hay profile. Pause đóng băng toàn bộ logic; chơi lại reset hiệp. Không có save tiếp tục trận; cấu hình được giữ trong bộ nhớ phiên khi replay.

### 11.2 Multiplayer cục bộ và luật đối kháng

Hai người dùng KB-01 trên cùng bàn phím và cùng màn hình. Mọi Actor đối kháng tự do; không có đội hoặc hồi sinh cho đồng đội. Hai người có thể chơi riêng hoặc thêm một/hai bot. Luật thắng không ưu tiên người thật; bot sống cuối vẫn thắng. Tổng tối đa bốn Actor là ràng buộc cứng FR-01.

### 11.3 Quy mô và tham gia

Các cấu hình hợp lệ được liệt kê đầy đủ tại 1.6 và kiểm tra bằng TC-01. Setup là nơi duy nhất thay đổi số slot. Không có mời bạn, ghép trận, vào giữa hiệp hoặc một người điều khiển nhiều slot. Tên B1/B2 gắn slot cố định để tái hiện fixture.

### 11.4 Trạng thái bền vững và quyền quyết định

Không áp dụng trạng thái online. Một mô phỏng cục bộ sở hữu trạng thái hiệp; cả người và bot gửi ý định qua cùng điểm vào. UI chỉ đọc bản chụp trạng thái. Không có host/client, máy chủ, dự đoán mạng hoặc đồng bộ peer-to-peer.

### 11.5 Giao tiếp an toàn và kiểm duyệt

Không có chat chữ, chat giọng nói, UGC hoặc dịch vụ cộng đồng trong game. Người cùng phòng giao tiếp trực tiếp ngoài ứng dụng. Phiếu chơi thử do nhóm quản lý riêng với sự đồng ý của người tham gia, không yêu cầu nhập tên thật trong game.

### 11.6 Lỗi mạng và mất thiết bị

Mạng bị ngắt không làm thay đổi vòng chơi vì game ngoại tuyến. Mất focus tự pause; rút bàn phím có thể không được engine phát hiện tức thời nên hành vi cụ thể cần xác minh trên stack. Không cam kết tự kết nối lại thiết bị trước test. Người dùng có thể trở lại menu sau khi khôi phục điều khiển; TC-09 và TC-24 kiểm tra các đường đi có thể tái hiện.

## 12. Công cụ trình biên tập và ràng buộc kỹ thuật

### 12.1 Engine middleware và phụ thuộc

TR-01: engine/ngôn ngữ/phiên bản/toolchain chưa được xác nhận. Block B01 phải đọc đề bài và repository game nếu được bổ sung, sau đó khóa lựa chọn cùng hướng dẫn build tối thiểu. Không có căn cứ chọn Unity, Godot hoặc ngôn ngữ cụ thể. TR-02: PC ngoại tuyến và bàn phím theo master prompt. TR-03: core logic theo ô, tick và cấu hình; phần này là quyết định đề xuất có thể triển khai trên nhiều engine. TR-04: không thêm middleware trả phí hoặc dịch vụ mạng vào đường găng.

### 12.2 Công cụ dựng thế giới

Không xây trình biên tập riêng. Dữ liệu LVL-01 dùng bảng ô cố định và trình biên tập sẵn có của engine sau khi chốt. Bộ kiểm tra dữ liệu phát hiện kích thước sai, ký tự lạ, spawn bị chặn và cấu hình quá bốn Actor. Chạy kiểm tra trước khi mở countdown; TC-10/27 kiểm tra thông báo lỗi và không để lại state dở dang.

### 12.3 Nội dung và cấu hình theo dữ liệu

CFG-01 chứa timer, tốc độ, range và hạn mức; KB-01 chứa action mapping. Map chỉ lưu loại ô và spawn, không nhúng logic bot hoặc HUD. Runtime giữ bản cấu hình bất biến theo hiệp; muốn thay đổi phải bắt đầu hiệp mới. SchemaVersion dùng cho file cấu hình nếu có; dữ liệu thiếu trường bắt buộc bị từ chối rõ ràng.

### 12.4 Hiệu năng và thiết bị

NFR-01 đề xuất 95% frame có frame time không quá 20 ms ở 1280 × 720 trên máy tham chiếu do nhóm ghi model/CPU/GPU/RAM/OS. Đo một phiên 10 phút với bốn Actor và fixture nhiều bom; không dùng FPS trung bình làm tiêu chí duy nhất. NFR-02 đề xuất khởi động vào MainMenu trong 10 giây và không crash trong 30 phút kiểm tra. Chưa đo, chưa công bố cấu hình tối thiểu.

### 12.5 Độ tin cậy ngoại tuyến và dữ liệu

FR-13 yêu cầu giải nén và chạy không cần tải thêm dữ liệu trong lần chơi. Các lỗi map hoặc thiếu tài nguyên quan trọng phải được kiểm tra trước hiệp. Không có save tiến độ nên không cam kết phục hồi giữa hiệp sau crash. FR-15 nếu được bật phải ghi tệp tùy chọn qua tệp tạm rồi thay thế và có fallback mặc định khi file hỏng.

### 12.6 Quyền riêng tư và dịch vụ

MVP không truyền telemetry, không đăng nhập và không tải quảng cáo. Log cục bộ chỉ ghi phiên bản, lỗi và ID fixture; tránh đường dẫn chứa định danh khi gửi log cho người ngoài. Phiếu chơi thử và video chỉ thu khi có đồng ý, lưu riêng có thời hạn do nhóm xác định. Chưa có dịch vụ cloud cần thông báo trong sản phẩm.

### 12.7 TDD và tài liệu tích hợp

Phụ lục 17.6–17.9 là TDD logic và các quyết định thuật toán. Nó chưa phải API engine có thể biên dịch. Sau DEC-03, Dev A và Dev B phải ánh xạ từng thao tác logic sang tên, visibility, tham số/kiểu trả về, side effect và mã lỗi của stack thật qua CR-API-01. Gate M1 chặn nếu chưa có hợp đồng cụ thể và build smoke; không tự xem tài liệu ngôn ngữ trung lập là đã giải quyết phần này.

## 13. Kiếm tiền phát hành sở hữu trí tuệ và tuân thủ

### 13.1 Mô hình kiếm tiền

Không có mua hàng, quảng cáo hoặc thu phí trong phạm vi đồ án. Bộ nộp là bản Windows theo nền tảng được chốt ở B01, kèm mã nguồn và tài liệu theo rubric. Quyết định thương mại sau này cần một baseline khác và kiểm tra điều khoản engine/asset tương ứng.

### 13.2 Hồ sơ trình bày sản phẩm

Hồ sơ bảo vệ gồm bản chạy sạch, giải thích vòng chơi, sơ đồ kiến trúc, danh mục asset, báo cáo test và video nếu đề bài yêu cầu. Chưa có video gameplay để gắn làm bằng chứng. Bản GDD này cung cấp cấu trúc thuyết trình, không thay bằng chứng build hoặc kết quả thực nghiệm.

### 13.3 Quyền sở hữu

Chưa có thỏa thuận quyền giữa hai thành viên hoặc quy định sở hữu từ trường. Dev A/B cần ghi nhận nguồn mã, văn bản và mỹ thuật tự tạo trong hồ sơ; tên Alche-Boom chưa được rà soát nhãn hiệu. Không tự gán license MIT cho toàn bộ dự án hoặc quyền tài sản bên ngoài. Việc thương mại hóa không thuộc quyết định hiện tại.

### 13.4 Tài nguyên bên thứ ba và Credits

AST được ghi tại 17.10 với URL, giấy phép, trạng thái và fallback. Đã đọc trang nhà cung cấp cho Tiny Dungeon/Digital Audio và file OFL của Noto Sans [S-05–S-08]; chưa tải hoặc kiểm tra nội dung archive của các gói này. Credits dự kiến chỉ được đưa vào bản chạy cho tài nguyên thực dùng. Lưu cùng bản phát hành file license/copyright cần thiết; không đưa asset chưa rõ quyền vào gói nộp.

### 13.5 Nội dung và tuổi

Mô tả nội dung ở 2.5 áp dụng toàn bộ mỹ thuật và âm thanh: nổ hoạt hình, không bạo lực đồ họa. Giới hạn tần suất nhấp nháy và âm lượng được kiểm tra trong TC-18/21. Chưa nộp hồ sơ phân loại chính thức và không tự nhận đạt một nhãn tuổi cụ thể.

### 13.6 Phân phối và thông báo

README của bản chạy phải ghi số người, yêu cầu chung bàn phím, các giới hạn rollover đã quan sát trên model thử và tính ngoại tuyến. Không đăng lên cửa hàng hoặc phát hành công khai trong công việc soạn GDD này. Nếu sau này có phân phối, rà soát điều kiện nền tảng và quyền dữ liệu dựa trên phạm vi phát hành thật.

### 13.7 Ngân sách và rủi ro tài chính

Ước lượng hiện tại dùng giờ công, chưa quy đổi tiền: 160 giờ khả dụng giả định, 120 giờ công việc đã lập và 40 giờ review/tích hợp/sửa lỗi/regression. Máy phát triển và bàn phím được giả định có sẵn, cần xác nhận. Không có số liệu chi phí mua asset hoặc doanh thu để kết luận hiệu quả tài chính.

## 14. Phạm vi tính năng sản xuất và cột mốc

### 14.1 MoSCoW và điều kiện kích hoạt

| Phạm vi | Effort và lý do | Điều kiện chấp nhận hoặc dừng |
| --- | --- | --- |
| Must-have FR-01–13 và NFR-01–05 | 120 giờ lập kế hoạch, gồm thiết kế, build và kiểm tra; thêm 40 giờ quỹ chất lượng | Một loop Arena, tất cả cấu hình bắt buộc, bot và test đạt; không lấy giờ quỹ chất lượng cho tính năng mới |
| Should-have FR-14 nâng tầm | 6 giờ bổ sung, rủi ro cập nhật safety và cân bằng | Chỉ kích hoạt nếu M3 đạt sớm, còn năng lực bổ sung đã xác nhận ngoài 160 giờ; dừng nếu TC-23 hoặc bot range mới lỗi |
| Should-have FR-15 lưu tùy chọn | 4 giờ bổ sung, rủi ro file/quyền ghi | Cần MVP đạt và xác nhận thêm năng lực; dừng nếu lỗi file có thể chặn khởi động; fallback chỉ nhớ trong phiên |
| Could-have FR-16 nhạc | 2 giờ bổ sung, rủi ro nguồn và mix | Chỉ sau hai Should nếu thật cần và có giờ thêm; thiếu license hoặc regression thì bỏ |
| Won’t-have roguelite/sinh map | Chưa ước lượng đáng tin cậy, không đưa vào 160 giờ | Cần baseline mới; thay LVL-01 bằng sinh map làm tăng test đường đi và tính chơi được |
| Won’t-have boss nhiều phase/AI nâng cao | Chưa có prototype/effort; chi phí nội dung và kiểm thử cao | Giữ FSM tối thiểu; khảo sát A* không phải cam kết triển khai |
| Won’t-have LAN/online/gamepad/bốn người thật | Bị loại bởi ràng buộc master prompt | Không kích hoạt trong bốn tuần, không dùng làm fallback |

120 giờ là tổng cho Must-have và công việc phục vụ chúng, không phải tổng riêng từng FR cộng thêm lần nữa. Ước lượng là giả định lập kế hoạch, phải điều chỉnh bằng actual effort từ tuần đầu. Các mục ngoài MVP hiện mang trạng thái Deferred; không có phần trăm xác suất hoàn thành giả tạo.

### 14.2 MVP prototype và vertical slice

MVP là Arena LVL-01 có setup hợp lệ, điều khiển hai người, bom/lửa/chain, loại/thắng/hòa, pause, replay, bot an toàn tối thiểu, HUD và Credits. Prototype M2 chứng minh luật với hình khối. Alpha M3 kết nối đầy đủ mọi cấu hình và asset fallback. Vertical slice ở đây là một hiệp hoàn chỉnh từ menu tới replay có hình/âm đại diện; chất lượng thực phải do gate M3 xác nhận, không gọi prototype chưa hoàn thiện là sản phẩm cuối.

### 14.3 Cột mốc và gate

M1 chốt phạm vi/công nghệ/hợp đồng, có build smoke và spike input/safety. M2 có core loop hai người và test combat. M3 có Alpha với tất cả cấu hình và bot. M4 feature freeze, kiểm tra bàn phím và bản release sạch. Mỗi gate nhận Pass/Fail/Blocked sau bằng chứng: Pass chỉ khi deliverable Must-have và test bắt buộc của mốc đạt; Fail khi kết quả thực tế không đạt; Blocked khi thiếu đầu vào hoặc môi trường ngăn kiểm tra. Trạng thái hiện tại của cả bốn mốc là Not assessed. Chi tiết owner, reviewer và đầu ra ở 17.11.

### 14.4 Nhân sự và phụ thuộc

Chỉ Dev A và Dev B viết và review chéo; không giả định có QA/họa sĩ thứ ba. Dev B cần grid snapshot và quy tắc nổ của Dev A để tích hợp bot; Dev A cần InputFrame stub của Dev B để hoàn thiện loop. Hợp đồng dữ liệu chung bàn giao sớm B02, tránh hai module gọi ngược nhau. Thiết bị, đề bài và lựa chọn stack là phụ thuộc ngoài chưa xác nhận. Dependency map ở 17.11 chỉ rõ thời hạn và stub.

### 14.5 Rủi ro và giả định

Rủi ro cao nhất là công nghệ/giờ khả dụng chưa chốt, ghosting phần cứng, bot tự mắc kẹt và khác biệt giữa dự báo nổ với gameplay. RISK-01–08 ở 17.12 có trigger, người chịu trách nhiệm, giảm thiểu, fallback và tác động. Khả thi phụ thuộc việc spike các điểm này trước khi sản xuất toàn bộ nội dung.

### 14.6 Quản lý thay đổi

Mọi đề xuất thay Must-have hoặc KB-01/CFG-01 mở Change Request có mã FR/TC, nguyên nhân, số giờ, rủi ro và người duyệt. Hai dev cập nhật baseline rồi mới merge. Khi trễ, bỏ Could rồi Should đã kích hoạt; không âm thầm bỏ số người/bot, kiểm thử input hoặc regression. Nếu Must-have không thể xong, báo gate không đạt, trình phạm vi/thời hạn mới cho người có quyền duyệt; tài liệu không tự giả định đã được chấp thuận.

### 14.7 Bàn giao và trách nhiệm

Dev A bàn giao core, dữ liệu, build/release và trace; Dev B bàn giao input, AI, UI, asset/Credits và báo cáo thiết bị. Mỗi gói có test, log và hướng dẫn tái kiểm tra; người còn lại review. Người duyệt phạm vi môn học chưa xác định, không ghi tên giả. Không coi việc viết xong GDD là bằng chứng game đạt nghiệm thu.

## 15. Chơi thử kiểm thử chất lượng và đánh giá

### 15.1 Giả thuyết cần đánh giá

H-01: người mới hiểu đặt và tránh bom sau hai hiệp. H-02: hai người đọc được nhận diện của mình và điều khiển đồng thời trên bàn phím tham chiếu. H-03: bot có hành vi đặt bom và tìm đường thoát có thể giải thích, không bị kẹt do lỗi chuyển trạng thái. Các giả thuyết có thể thất bại; chưa có kết quả để khẳng định đúng.

### 15.2 Kế hoạch chơi thử

Tại M3/M4 mời năm tình nguyện viên chưa biết game, chia tác vụ một người với bot và hai người chung phím; không giả định họ đã đồng ý. Mỗi phiên 10–15 phút, ghi mã người tham gia ẩn danh, build hash, model bàn phím, tác vụ, lỗi thao tác và diễn giải nguyên nhân bị loại. Không hướng dẫn thêm ngoài trang Trợ giúp trước tác vụ đầu; ghi rõ nếu cần trợ giúp. Video chỉ ghi khi được phép.

### 15.3 Chỉ số và ngưỡng đề xuất

Ngưỡng trải nghiệm chờ duyệt: 4/5 người hoàn thành setup và tự đặt/tránh bom trong hai hiệp; 4/5 giải thích được luật tự trúng; mọi người phân biệt bốn slot trong ảnh không màu. NFR định lượng nằm ở 17.4. Mẫu năm người chỉ là kiểm tra định tính có ngưỡng nội bộ, không đủ suy rộng thị trường hoặc chứng minh khả năng tiếp cận phổ quát.

### 15.4 Kiểm thử chức năng và cơ chế

TC-01–28 ở 17.5 có tiền điều kiện, dữ liệu, bước và expected result. Unit tập trung grid/blast/reset; integration tập trung loop, input, bot và event; functional/manual tập trung menu, offline và phần cứng. Test chưa chạy đều là Not tested, actual chưa có. Riêng ví dụ toán A* ở 17.8 được kiểm tra bằng script oracle độc lập và được báo cáo tách khỏi test game.

### 15.5 Trợ năng và tương thích

TC-17 cần nhấn thật theo tổ hợp, lặp giữ/nhả; TC-19 kiểm tra 720p và tỉ lệ cửa sổ; TC-21 kiểm tra tiếng Việt và nhận diện không chỉ màu; TC-24 chạy sạch ngoại tuyến. Chưa có cấu hình thiết bị cụ thể. Ghi test bị chặn bởi thiếu thiết bị là Blocked lúc đến hạn thực thi, không biến thành Pass bằng input tổng hợp.

### 15.6 Mức lỗi và điều kiện phát hành

Blocker: không khởi động/không vào trận, crash, mất điều khiển hoặc không thể kết thúc. Critical: nổ sai vùng, sai thắng/hòa, bot không hoạt động trong cấu hình bắt buộc, input hai người thiếu chức năng trên bàn phím tham chiếu. Major: UI/âm thanh sai nhưng có lối tiếp tục. Minor: lỗi thẩm mỹ không cản hiểu luật. Không phát hành khi còn Blocker/Critical đã biết hoặc test Must-have bắt buộc chưa đạt. Lỗi nhẹ còn lại phải có chủ sở hữu, ảnh hưởng và chấp thuận rõ ràng.

### 15.7 Phản hồi thành thay đổi

Mỗi quan sát gắn build, FR/MEC/TC và bước tái hiện. Nếu nhiều người không hiểu vùng nổ, Dev B sửa tín hiệu trước khi tăng nội dung; Dev A xác nhận hình khớp vùng logic. Nếu đổi fuse/range/tốc độ, cập nhật CFG-01, safety và test biên. Chỉ đổi nhãn Đã kiểm chứng sau khi chạy lại tác vụ và lưu bằng chứng.

## 16. Phát hành vận hành và tổng kết

### 16.1 Release candidate và nộp bài

RC cần bản thực thi theo TR-01 đã chốt, asset/license, README build/run, GDD/TDD, source ở revision được review, test report và known issues. Hash gói nộp gắn báo cáo test. Chưa có RC hoặc commit triển khai hiện tại; GDD này là tài liệu đầu vào cho sản xuất.

### 16.2 Phiên chơi đầu và phục hồi lỗi

Máy mới mở MainMenu, xem Trợ giúp/Credits và bắt đầu cấu hình mặc định. Không cần file save trước. Nếu dữ liệu lỗi, hiển thị lỗi và cho về menu; nếu crash, lần mở lại bắt đầu phiên mới. README nêu rõ không phục hồi giữa hiệp. Đầu mối báo lỗi do Dev A/B thống nhất khi phát hành, chưa có email hoặc liên kết để ghi.

### 16.3 Bản vá và tương thích

Sau M4, chỉ sửa lỗi với regression liên quan; feature mới cần baseline khác. Nếu FR-15 được bật, thay schema tùy chọn phải có chuyển đổi hoặc fallback không chặn menu. Mỗi bản vá ghi version, nguyên nhân và test thực chạy. Không tự hứa lịch hỗ trợ dài hạn chưa có nguồn lực.

### 16.4 Vận hành trực tiếp và cộng đồng

Không áp dụng LiveOps, mùa giải, battle pass hoặc vận hành máy chủ. Phân phối đồ án và tiếp nhận lỗi thủ công là đủ cho phạm vi. Mọi mở rộng dịch vụ trực tuyến sẽ xung đột ràng buộc hiện tại và cần quyết định dự án mới.

### 16.5 Tổng kết sau dự án

Sau nghiệm thu, so sánh estimate/actual theo B01–B12, số lỗi lọt gate, kết quả input theo model và hành vi bot quan sát được. Ghi bài học kèm bằng chứng thay vì kể như đã xảy ra. Lưu fixture, test oracle và sơ đồ để tái sử dụng, nhưng không gộp kết quả mô hình độc lập vào thống kê độ ổn định game.

## 17. Phụ lục truy vết và tài liệu tham khảo

### 17.1 Thẻ đặc tả và bản đồ chuẩn

Thẻ ENT-ACTOR-01: vai trò người/bot; trạng thái Alive/Eliminated; di chuyển bốn hướng 15 tick/ô; một bom; bị lửa loại; tín hiệu nhãn slot và AST-01; test TC-02/03/07. Thẻ ENT-BOMB-01: ownerId, cell, placedTick, detonateTick, range; chuyển Armed → Exploded một lần; nổ do fuse hoặc chain; AST-03/04; TC-04/05/06. Thẻ ENT-CRATE-01: Intact/Destroyed, chặn di chuyển và tia, reset mỗi hiệp; AST-02; TC-05/08.

MAP-01 được định nghĩa chính xác bằng quy tắc dữ liệu sau: viền x=0/12 hoặc y=0/10 là tường; bên trong, x và y cùng chẵn là trụ. Mỗi góc có tập bảy ô an toàn. Góc P1: (1,1),(2,1),(3,1),(3,2),(1,2),(1,3),(2,3). Góc B1: (11,1),(10,1),(9,1),(9,2),(11,2),(11,3),(10,3). Góc B2: (1,9),(2,9),(3,9),(3,8),(1,8),(1,7),(2,7). Góc P2: (11,9),(10,9),(9,9),(9,8),(11,8),(11,7),(10,7). Ô còn lại có (x+y) chia hết cho 3 là thùng, còn lại là sàn. Thứ tự áp dụng là viền → trụ → ô an toàn → thùng → sàn. Không dùng seed ngẫu nhiên.

Bộ kiểm tra dữ liệu độc lập đã tìm được lối ba bước từ cả bốn spawn tới ô ngoài chữ thập tầm hai trên map khởi đầu; witness lưu trong Alche-Boom_Verification.json. Điều này chỉ kiểm tra hình học MAP-01, không thay thế TC-10 trên engine hoặc kiểm tra bom của đối thủ trong trận.

Ký hiệu: # tường/trụ; C thùng; . sàn; 1=P1, 2=P2, a=B1, b=B2. Nhãn spawn là vị trí logic, slot không dùng vẫn là sàn.

```text
#############
#1...C..C..a#
#.#.#.#C#.#.#
#..C..C..C..#
#.#.#C#.#.#C#
#C..C..C..C.#
#.#C#.#.#C#.#
#....C..C...#
#.#.#.#C#.#.#
#b....C....2#
#############
```

### 17.2 Thuật ngữ và trạng thái bằng chứng

FR là chức năng; NFR là chất lượng; TR là ràng buộc/công nghệ; MEC là cơ chế; AST là tài nguyên; TC là test; RISK là rủi ro; B là block công việc. Snapshot là bản chụp chỉ đọc; command là ý định được xử lý một lần; tick là bước logic. Pass/Fail thuộc kết quả kiểm tra; Not tested là chưa chạy; Not verified là kết luận chưa có đủ bằng chứng; Blocked chỉ dùng khi một lần thực thi/gate cụ thể không thể tiến hành. Bốn mức bằng chứng ở 0.3 không được thay bằng phần trăm tin cậy tùy ý.

### 17.3 Yêu cầu chức năng và ma trận truy vết

Tất cả FR hiện là Đề xuất, chưa triển khai hoặc kiểm chứng. Nguồn MP là master prompt mục nền tảng, kế hoạch và kiểm thử; nguồn DEC là quyết định thiết kế tại 0.4. Reviewer luôn là người còn lại. Mỗi thẻ dưới đây quy định màn hình và trạng thái để nghiệm thu, cùng đường dẫn ngược TC → FR.

#### FR-01 Thiết lập cấu hình

Nguồn: MP; DEC-01. Ưu tiên: Must-have. Owner: Dev B; reviewer: Dev A. Tiền điều kiện: MainMenu/Setup, chưa có hiệp.

Màn hình và dữ liệu: Hiển thị slot người/bot và lỗi cấu hình; tạo MatchConfig hợp lệ. Phụ thuộc: Không. Nghiệm thu: Cả 5 cấu hình ở 1.6 bắt đầu được; 1 người/0 bot, >2 người, >2 bot hoặc >4 Actor bị từ chối.

Truy vết: Setup; 1.6/11.2 → TC-01 → actual/bằng chứng ở 17.5, hiện Not tested → B01, B04, B07 tại 17.11.

#### FR-02 Điều khiển và di chuyển

Nguồn: MP; MEC-01; KB-01. Ưu tiên: Must-have. Owner: Dev B; reviewer: Dev A. Tiền điều kiện: Actor sống, Running, ô đích hợp lệ.

Màn hình và dữ liệu: Actor đi giữa tâm ô theo 4.2; InputFrame tách theo slot. Phụ thuộc: FR-08. Nghiệm thu: Mỗi bước đúng 15 tick, không chéo; hai người độc lập; nhả/phím đối nhau đúng quy tắc.

Truy vết: Input/Movement; 4.2/9.3 → TC-02, TC-16, TC-17 → actual/bằng chứng ở 17.5, hiện Not tested → B02, B04, B05, B10 tại 17.11.

#### FR-03 Đặt bom và hạn mức

Nguồn: DEC-01; MEC-02/03. Ưu tiên: Must-have. Owner: Dev A; reviewer: Dev B. Tiền điều kiện: Actor sống và đứng yên trong Running.

Màn hình và dữ liệu: Tạo một bom, cập nhật hạn mức/HUD hoặc báo lý do từ chối. Phụ thuộc: FR-02, FR-08. Nghiệm thu: Một nhấn tối đa một bom; giữ không lặp; từ chối lúc di chuyển, đầy quota, có bom/lửa; chủ ra được và không quay lại.

Truy vết: Bomb/Actor; 4.3/4.4 → TC-03 → actual/bằng chứng ở 17.5, hiện Not tested → B02, B05, B06 tại 17.11.

#### FR-04 Nổ vật cản và chain

Nguồn: DEC-01; MEC-03/04. Ưu tiên: Must-have. Owner: Dev A; reviewer: Dev B. Tiền điều kiện: Có bom Armed hoặc lửa hoạt động.

Màn hình và dữ liệu: Lửa khớp grid; cập nhật thùng/bom; event nổ một lần. Phụ thuộc: FR-03. Nghiệm thu: Nổ ở tick 120 tính từ đặt; lửa 30 tick; dừng trước tường và tại thùng/bom; chain trong cùng tick theo snapshot.

Truy vết: Combat/Grid; 4.4/4.5 → TC-04, TC-05, TC-06, TC-25 → actual/bằng chứng ở 17.5, hiện Not tested → B02, B05, B06 tại 17.11.

#### FR-05 Bị loại và kết quả

Nguồn: DEC-01; MEC-05/06. Ưu tiên: Must-have. Owner: Dev A; reviewer: Dev B. Tiền điều kiện: Có ít nhất hai Actor khởi đầu.

Màn hình và dữ liệu: Alive sang Eliminated; Results hiển thị thắng/hòa một lần. Phụ thuộc: FR-04. Nghiệm thu: Sau toàn bộ damage: 1 sống thắng, 0 sống hòa; hết 10800 tick còn nhiều sống hòa; bot có thể thắng.

Truy vết: Round; 3.1/4.6 → TC-07, TC-25 → actual/bằng chứng ở 17.5, hiện Not tested → B06, B07, B09 tại 17.11.

#### FR-06 Pause resume và focus

Nguồn: MP; FLOW-01. Ưu tiên: Must-have. Owner: Dev B; reviewer: Dev A. Tiền điều kiện: Countdown, Running hoặc Paused.

Màn hình và dữ liệu: Hiện lớp pause; dừng tick và xóa trạng thái phím khi mất focus. Phụ thuộc: FR-02. Nghiệm thu: Trong pause 5 giây không đổi timer/fuse/lửa/vị trí; quay lại không kẹt hướng và không tự resume.

Truy vết: Lifecycle/Input; 3.5/9.4 → TC-09 → actual/bằng chứng ở 17.5, hiện Not tested → B04, B06, B10 tại 17.11.

#### FR-07 Chơi lại về menu và thoát

Nguồn: DEC-01; MEC-06. Ưu tiên: Must-have. Owner: Dev A; reviewer: Dev B. Tiền điều kiện: Results hoặc menu hợp lệ.

Màn hình và dữ liệu: Reset WorldState; countdown mới hoặc menu/xác nhận thoát. Phụ thuộc: FR-05, FR-06. Nghiệm thu: 20 lần replay không giữ bom/lửa/Actor/event cũ; R chỉ hiệu lực tại Results; hủy thoát giữ trạng thái.

Truy vết: Lifecycle; 3.5/4.12 → TC-08, TC-11, TC-28 → actual/bằng chứng ở 17.5, hiện Not tested → B06, B09, B12 tại 17.11.

#### FR-08 Bản đồ và khởi tạo

Nguồn: DEC-01; LVL-01. Ưu tiên: Must-have. Owner: Dev A; reviewer: Dev B. Tiền điều kiện: MatchConfig hợp lệ và dữ liệu map.

Màn hình và dữ liệu: Đấu trường đúng ô/spawn hoặc lỗi có đường quay lại. Phụ thuộc: Không. Nghiệm thu: 13×11, spawn theo slot, 7 ô trống/góc và đường thoát 3 bước khỏi bom ban đầu; từ chối map sai kích thước/ký tự/thiếu spawn; không có state dở.

Truy vết: Grid; 5.3/17.1 → TC-10, TC-27 → actual/bằng chứng ở 17.5, hiện Not tested → B02, B04, B05 tại 17.11.

#### FR-09 Bot tối thiểu và safety

Nguồn: MP; DEC-02. Ưu tiên: Must-have. Owner: Dev B; reviewer: Dev A. Tiền điều kiện: Một hoặc hai slot bot; grid/danger snapshot hợp lệ.

Màn hình và dữ liệu: Bot di chuyển/đặt qua cùng command; hiện nhãn B1/B2. Phụ thuộc: FR-02, FR-03, FR-04, FR-08. Nghiệm thu: Mọi yêu cầu đặt có witness thoát theo 17.7; không có witness thì không đặt; có path khi bị đe dọa thì Escape; xử lý không có đường.

Truy vết: AI; 7.3/17.7 → TC-12, TC-13, TC-14, TC-15 → actual/bằng chứng ở 17.5, hiện Not tested → B02, B03, B07, B08, B09 tại 17.11.

#### FR-10 HUD camera và nhãn

Nguồn: DEC-01; HUD-01. Ưu tiên: Must-have. Owner: Dev B; reviewer: Dev A. Tiền điều kiện: Hiệp đã khởi tạo.

Màn hình và dữ liệu: Toàn bản đồ cùng timer, slot, hạn mức; UI chỉ đọc snapshot. Phụ thuộc: FR-01, FR-05. Nghiệm thu: Không cắt ô ở 720p/16:10; nhãn khác nhau, hiển thị Alive/Eliminated; timer/limit khớp state mỗi tick commit.

Truy vết: Presentation; 8.4/9.1 → TC-19, TC-21 → actual/bằng chứng ở 17.5, hiện Not tested → B07, B08 tại 17.11.

#### FR-11 Menu và trợ giúp

Nguồn: KB-01; FLOW-01. Ưu tiên: Must-have. Owner: Dev B; reviewer: Dev A. Tiền điều kiện: Ứng dụng khởi động.

Màn hình và dữ liệu: Focus rõ, chọn cấu hình và đọc luật bằng bàn phím. Phụ thuộc: FR-01, FR-06. Nghiệm thu: Tới trận, Results, Trợ giúp, Credits và Thoát không cần chuột; nhãn phím lấy từ KB-01; không có ngõ cụt menu.

Truy vết: Menus; 9.2/9.5 → TC-11, TC-20 → actual/bằng chứng ở 17.5, hiện Not tested → B01, B04, B07, B08 tại 17.11.

#### FR-12 Phản hồi âm thanh và Credits

Nguồn: MEC-03/05; AST-01–05. Ưu tiên: Must-have. Owner: Dev B; reviewer: Dev A. Tiền điều kiện: Có sự kiện commit và asset hợp lệ.

Màn hình và dữ liệu: Hình/SFX khớp sự kiện; âm lượng/mute trong phiên; Credits đúng tài nguyên. Phụ thuộc: FR-04, FR-05, FR-10. Nghiệm thu: Đặt/nổ/loại/menu có cue; mute vẫn hiểu luật; không phát sự kiện lặp; đủ license của file thực dùng.

Truy vết: Events/Assets; 10/13.4 → TC-18, TC-21, TC-26 → actual/bằng chứng ở 17.5, hiện Not tested → B03, B08, B09 tại 17.11.

#### FR-13 Bản chạy PC ngoại tuyến

Nguồn: MP; TR-01/02. Ưu tiên: Must-have. Owner: Dev A; reviewer: Dev B. Tiền điều kiện: Build từ revision đã review.

Màn hình và dữ liệu: Khởi động tới menu và chơi đủ cấu hình khi ngắt mạng. Phụ thuộc: FR-01–12; TR-01. Nghiệm thu: Giải nén đường dẫn có khoảng trắng/dấu, chạy trên máy tham chiếu không IDE và không mạng; kèm README/license.

Truy vết: Release; 12.5/16.1 → TC-22, TC-24, TC-26 → actual/bằng chứng ở 17.5, hiện Not tested → B01, B10, B11, B12 tại 17.11.

#### FR-14 Bột tăng tầm tùy chọn

Nguồn: MEC-08; Should-have. Ưu tiên: Should-have. Owner: Dev A; reviewer: Dev B. Tiền điều kiện: Đã duyệt thêm năng lực và kích hoạt ở 14.1.

Màn hình và dữ liệu: Nhặt vật phẩm cố định làm range 2→3 cho hiệp hiện tại. Phụ thuộc: FR-03, FR-04, FR-09. Nghiệm thu: Tối đa một cấp; safety tính range mới; reset về 2; TC-23 đạt trước merge.

Truy vết: Upgrade; 4.9 → TC-23 → actual/bằng chứng ở 17.5, hiện Not tested → Ngoài 160 giờ sau M3 tại 17.11.

#### FR-15 Lưu tùy chọn tùy chọn

Nguồn: Should-have; 4.12. Ưu tiên: Should-have. Owner: Dev B; reviewer: Dev A. Tiền điều kiện: Được kích hoạt; thư mục ghi hợp lệ hoặc lỗi có xử lý.

Màn hình và dữ liệu: Âm lượng hiển thị khôi phục khi mở lại; không lưu trận. Phụ thuộc: FR-12. Nghiệm thu: File hỏng/thiếu/read-only không chặn menu; mặc định rõ; không nạp tiếp hiệp.

Truy vết: Settings; 4.12/12.5 → TC-23, TC-27 → actual/bằng chứng ở 17.5, hiện Not tested → Ngoài 160 giờ sau M3 tại 17.11.

#### FR-16 Nhạc nền tùy chọn

Nguồn: Could-have; AST-06. Ưu tiên: Could-have. Owner: Dev B; reviewer: Dev A. Tiền điều kiện: Được kích hoạt; nguồn âm đã được duyệt.

Màn hình và dữ liệu: Một loop và hành vi giảm/dừng theo trạng thái. Phụ thuộc: FR-12. Nghiệm thu: Loop không khựng rõ ở nối; mute/pause đúng; không phát file thiếu giấy phép.

Truy vết: Audio; 10.2 → TC-18, TC-26 → actual/bằng chứng ở 17.5, hiện Not tested → Ngoài 160 giờ sau M3 tại 17.11.

Bảng ngược được thể hiện ngay trong mỗi TC ở 17.5 bằng cột yêu cầu liên quan. FR tùy chọn có block ngoài ngân sách, trạng thái Deferred; không bị tính là Must đã bỏ sót.

### 17.4 Yêu cầu phi chức năng và ràng buộc kỹ thuật

#### NFR-01 Hiệu năng

Đề xuất p95 frame time ≤20 ms ở 1280×720 trong 10 phút, 4 Actor và fixture nổ dày; log frame time và p95, kèm cấu hình/driver/build. Không có số đo hiện tại.

Môi trường/cách đo: Máy Windows tham chiếu chưa chọn; VSync/cấu hình render phải ghi. Test: TC-18. Thời điểm: B10, B11; Owner Dev A; reviewer người còn lại. Trạng thái chưa đo, ngưỡng đề xuất chờ duyệt.

#### NFR-02 Khởi động và ổn định

Đề xuất vào menu ≤10 giây ở 5 lần cold start; phiên 30 phút và 20 replay không crash hoặc treo; stopwatch/log cho thời gian và lỗi.

Môi trường/cách đo: Bản sạch trên máy tham chiếu, không IDE; đo mỗi lần riêng. Test: TC-08, TC-22, TC-24. Thời điểm: B11, B12; Owner Dev A; reviewer người còn lại. Trạng thái chưa đo, ngưỡng đề xuất chờ duyệt.

#### NFR-03 Khả dụng và dễ đọc

Đề xuất menu chỉ bàn phím; chữ ≥18 px ở 720p, không cắt dấu; 4/5 người hoàn thành tác vụ 15.3. Nhận diện slot không chỉ màu.

Môi trường/cách đo: 1280×720 và 1280×800; năm người mới tự nguyện, chưa có mẫu. Test: TC-11, TC-19, TC-20, TC-21. Thời điểm: B08, B09, B10; Owner Dev B; reviewer người còn lại. Trạng thái chưa đo, ngưỡng đề xuất chờ duyệt.

#### NFR-04 Ngoại tuyến và input

Không cần mạng/tài khoản; toàn bộ tổ hợp thao tác được chọn ở TC-17 phải nhận nhấn/giữ/nhả đúng trên model bàn phím tham chiếu, không kẹt key sau focus. Đây không là bảo đảm mọi bàn phím.

Môi trường/cách đo: Ghi model, kết nối, layout, OS và API input; test app và hardware tách biệt. Test: TC-09, TC-16, TC-17, TC-24. Thời điểm: B02, B10, B11; Owner Dev B; reviewer người còn lại. Trạng thái chưa đo, ngưỡng đề xuất chờ duyệt.

#### NFR-05 Bảo trì và tái lập

100% Must-have có FR→module→TC→kết quả/bằng chứng→mục; reviewer khác người viết; build từ revision sạch theo README; không vòng phụ thuộc trong module core.

Môi trường/cách đo: Repository thật và công cụ build sau TR-01; kiểm tra import/review/log. Test: TC-26, TC-28. Thời điểm: B03, B09, B12; Owner Dev A; reviewer người còn lại. Trạng thái chưa đo, ngưỡng đề xuất chờ duyệt.

TR-01–04 được xác định tại 12.1. TR-01 còn mở và là điều kiện của CR-API-01; không được ký nghiệm thu M1 khi thiếu engine/runtime/toolchain đã khóa. Cấu hình máy, driver, model bàn phím và build hash phải điền trong bản ghi thực thi, không tự tạo cho bản thiết kế.

### 17.5 Test cases và kết quả thực tế

Quy trình ghi kết quả: lưu `testId, buildHash, ngày, người chạy, môi trường, dữ liệu, actual, status, evidencePath, defectId`. Mỗi test sau hiện có actual = Chưa thực thi, status = Not tested, evidence = Chưa có. Khi chạy lại phải giữ lịch sử kết quả thay vì ghi đè Fail cũ. Các FR tùy chọn chỉ kiểm tra nếu có quyết định kích hoạt; test hiện vẫn được thiết kế để truy vết.

#### TC-01

Yêu cầu: FR-01. Mức: functional. Tiền điều kiện/dữ liệu: Setup sạch; 5 cấu hình hợp lệ ở 1.6 và các cặp (1,0),(3,1),(2,3).

Bước chạy: Chọn từng cấu hình, bắt đầu rồi thoát; thử trực tiếp dữ liệu sai.

Expected: Đủ slot đúng loại ở 5 cấu hình; dữ liệu sai báo lỗi, không vào countdown.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B04,07,11.

#### TC-02

Yêu cầu: FR-02. Mức: unit/integration. Tiền điều kiện/dữ liệu: Lưới trống có một tường; hai InputFrame từ KB-01.

Bước chạy: Giữ hướng 30 tick; nhả giữa bước; giữ hai hướng vuông góc/đối nhau, đổi thứ tự nhấn; thử vào tường.

Expected: Hai ô trong 30 tick; không chéo; nhả hoàn tất bước rồi dừng; quy tắc 4.2 đúng và không xuyên tường.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B02,04,05.

#### TC-03

Yêu cầu: FR-03. Mức: unit/integration. Tiền điều kiện/dữ liệu: Actor sống ở tâm; fixture quota, bom có sẵn, ô lửa, đang đi và hai Actor trùng ô.

Bước chạy: Nhấn/giữ/nhả; thử điều kiện bị cấm, ra bom rồi quay lại; đặt đồng thời cùng ô; nhấn hướng và đặt cùng tick.

Expected: Một nhấn một bom; giữ không lặp; từ chối không đổi quota; chủ ra được, không tái vào; trùng ô ActorId nhỏ thành công trước; đặt trước di chuyển tại tâm.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B05,06.

#### TC-04

Yêu cầu: FR-04. Mức: unit. Tiền điều kiện/dữ liệu: Đặt tại tick 0; fuse=120, flame=30.

Bước chạy: Quan sát state ở 119,120,149,150; pause riêng ở TC-09.

Expected: 119 còn Armed; 120 nổ và gây hại; 149 còn lửa; 150 hết lửa nếu không có lửa mới chồng.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B05,06.

#### TC-05

Yêu cầu: FR-04, FR-08. Mức: unit. Tiền điều kiện/dữ liệu: Fixture tâm (5,5), tường ở (5,4), thùng ở (6,5), sàn hướng còn lại.

Bước chạy: Kích nổ; so tập ô thực tế với tập expected độc lập; thử tầm sát viền.

Expected: Không lửa trên/sau tường; có lửa trên thùng, không ô sau; nhánh trống đủ range; không ra ngoài map.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B02,05,06.

#### TC-06

Yêu cầu: FR-04. Mức: integration. Tiền điều kiện/dữ liệu: Bom A chạm B; B chạm C; hai bom khác cùng tick gặp thùng chung.

Bước chạy: Kích A; chạy tới commit; đảo thứ tự lưu bom và chạy lại.

Expected: B/C cùng tick; mỗi bom một event; snapshot chặn như 4.5; kết quả không đổi khi đảo danh sách.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B06,09.

#### TC-07

Yêu cầu: FR-05. Mức: functional. Tiền điều kiện/dữ liệu: Fixture 2–4 Actor; một người/bot sống, chết đồng thời và timeout.

Bước chạy: Gây sát thương cùng tick; kiểm tra timeout 10799/10800; thử bot sống cuối.

Expected: Đúng 1 thắng, 0 hòa, timeout còn nhiều hòa; một event Results; bot có thể thắng.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B06,07,09.

#### TC-08

Yêu cầu: FR-07, NFR-02. Mức: regression. Tiền điều kiện/dữ liệu: Results sau hiệp có bom/lửa và bot; snapshot ban đầu đã lưu.

Bước chạy: Replay 20 lần xen kẽ thoát menu; so state reset, đếm listener và Actor.

Expected: Mỗi hiệp trở về MAP-01/CFG-01; không bom/lửa/timer cũ, không nhân bản listener; không crash.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B06,09,12.

#### TC-09

Yêu cầu: FR-06, NFR-04. Mức: integration/manual. Tiền điều kiện/dữ liệu: Countdown hoặc Running có bom và Actor đang đi trong fixture tương ứng.

Bước chạy: Pause 5 giây thật rồi resume; giữ hướng, mất focus, nhả ngoài app, quay lại.

Expected: Tick/vị trí/fuse/lửa/timer không đổi lúc pause; quay về vẫn Paused, không kẹt phím.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B04,06,10.

#### TC-10

Yêu cầu: FR-08. Mức: unit. Tiền điều kiện/dữ liệu: MAP-01 và biến thể thiếu spawn/spawn trên trụ/kích thước sai/ký tự lạ.

Bước chạy: Validate rồi thử StartMatch; tìm đường 3 bước ra ngoài chữ thập bom tầm 2 tại mỗi spawn.

Expected: Map chuẩn có 7 ô trống/góc và lối thoát ban đầu; lỗi trả InvalidMap, hiển thị lý do và không tạo world một phần.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B02,04,05.

#### TC-11

Yêu cầu: FR-07, FR-11, NFR-03. Mức: manual/functional. Tiền điều kiện/dữ liệu: Ứng dụng sạch, dùng đúng KB-01 và không chuột.

Bước chạy: Đi qua menu, Setup, Trợ giúp, Credits, pause, Results; thử R/Q/Enter ở sai ngữ cảnh; hủy thoát.

Expected: Focus nhìn rõ; tới mọi màn; phím sai ngữ cảnh không tác động; hủy không mất hiệp.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B04,07,08,12.

#### TC-12

Yêu cầu: FR-09. Mức: unit/integration. Tiền điều kiện/dữ liệu: Bot tâm ô; hành lang có 3 bước thoát hợp lệ và bom dự kiến.

Bước chạy: Gọi safety trên snapshot; kiểm tra witness từng khoảng; cho bot đặt và đi theo.

Expected: Được đặt khi có witness; đường thoát hợp luật/timing, ưu tiên Escape, không quay lại bom.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B02,03,07,08.

#### TC-13

Yêu cầu: FR-09. Mức: unit. Tiền điều kiện/dữ liệu: Bot bị tường/thùng/bom vây; một fixture chỉ có đường tới ô sẽ cháy.

Bước chạy: Thử đặt; thử tìm escape; chạy nhiều lần khi không đường.

Expected: Không có witness thì từ chối đặt; không crash/busy loop; trả NoPath có giới hạn.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B02,03,08.

#### TC-14

Yêu cầu: FR-09. Mức: unit/integration. Tiền điều kiện/dữ liệu: Bom chain làm deadline từ 120 xuống 48 tick; thùng thay đổi đường tia theo tick.

Bước chạy: Dự báo nổ theo hàng đợi thời điểm; so với combat fixture rồi thử đặt thêm bom.

Expected: Deadline sớm được dùng; trường hợp escape cần 63 tick bị từ chối; forecast và combat khớp cùng luật phá thùng.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B03,08,09.

#### TC-15

Yêu cầu: FR-09. Mức: integration/regression. Tiền điều kiện/dữ liệu: Fixture mép lửa; tốc độ 15 rồi 20 tick/ô; render 30/60/120 Hz; nhiều lần thử đặt.

Bước chạy: Giữ mô phỏng 60 tick/s, đổi render; đổi config tốc độ và replan khi có bom mới.

Expected: Không sai vùng swept; safety dùng tốc độ/tick hiện hành; quota vẫn 1; replan không tạo witness cũ.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B03,08,10.

#### TC-16

Yêu cầu: FR-02, NFR-04. Mức: integration. Tiền điều kiện/dữ liệu: Input adapter ứng dụng và event stream tổng hợp theo KB-01.

Bước chạy: Gửi nhấn/giữ/nhả hai hướng cùng hành động mỗi người; lặp đổi thứ tự và mất focus.

Expected: Mọi cạnh nhấn/nhả tới đúng slot, không lặp bom hoặc key kẹt; không suy ra kết luận hardware.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B02,04,10.

#### TC-17

Yêu cầu: FR-02, NFR-04. Mức: manual/hardware. Tiền điều kiện/dữ liệu: Bàn phím vật lý có model/layout/kết nối ghi trong log; người thử trực tiếp.

Bước chạy: Giữ W+D+F cùng Up+Left+phím /; thử 4 cặp vuông góc mỗi người thành 16 tổ hợp 6 phím, 10 chu kỳ mỗi tổ hợp; nhả xen kẽ, thêm ca đối nhau và single-axis.

Expected: App nhận đủ cạnh đúng slot; movement vẫn theo 4.2, không phải đi chéo. Ghi tổ hợp fail/model; không tuyên bố mọi bàn phím đạt.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B02 spike; 10 và 11 đầy đủ.

#### TC-18

Yêu cầu: FR-12, FR-16, NFR-01. Mức: integration/profiling. Tiền điều kiện/dữ liệu: 4 Actor, fixture nhiều bom; âm bật/tắt; nhạc chỉ nếu được kích hoạt.

Bước chạy: Chạy 10 phút, ghi frame time, kiểm tra event/voice; thay pause/mute và loop nhạc nếu có.

Expected: p95 theo NFR-01; cue không lặp, hình khớp hại, không che map; tối đa voice cấu hình; mute/nhạc đúng.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B08,10,11.

#### TC-19

Yêu cầu: FR-10, NFR-03. Mức: manual. Tiền điều kiện/dữ liệu: 1280×720, 1280×800 và thay cửa sổ.

Bước chạy: Vào trận/pause/Results, quan sát toàn viền và HUD; resize.

Expected: Không cắt map/nhãn; không đổi hướng hoặc world state; chữ mục tiêu đủ kích thước.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B08,10.

#### TC-20

Yêu cầu: FR-11, NFR-03. Mức: playtest/manual. Tiền điều kiện/dữ liệu: 5 người mới đồng ý; cùng build, KB-01 và tác vụ 15.2.

Bước chạy: Tự mở trợ giúp, setup và chơi 2 hiệp; ghi cần giúp, đặt/tránh bom và giải thích tự trúng.

Expected: Đánh giá ngưỡng 4/5 tại 15.3; lưu quan sát ẩn danh, không dùng làm kết quả trước khi thử.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B09,11.

#### TC-21

Yêu cầu: FR-10, FR-12, NFR-03. Mức: manual/accessibility. Tiền điều kiện/dữ liệu: Bản Việt, mute, ảnh/màn kiểm tra không màu, 720p.

Bước chạy: Phân biệt slot, tường/thùng/lửa; đọc chuỗi có dấu và thông báo từ chối; menu focus.

Expected: Nhận biết bằng nhãn/hình; không thiếu glyph/cắt chữ; chơi hiểu khi mute; không chớp toàn màn.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B08,09,10.

#### TC-22

Yêu cầu: FR-13, NFR-02. Mức: manual/release. Tiền điều kiện/dữ liệu: Máy tham chiếu, bản sạch, không IDE.

Bước chạy: Cold start 5 lần và ghi từng thời gian; chơi 30 phút xen cấu hình/replay.

Expected: Từng lần tới menu ≤10 giây theo ngưỡng đề xuất; không crash/treo; lưu log/build hash.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B11,12.

#### TC-23

Yêu cầu: FR-14, FR-15. Mức: unit/functional tùy chọn. Tiền điều kiện/dữ liệu: Chỉ chạy tính năng có CR kích hoạt; vật phẩm cố định và file tùy chọn.

Bước chạy: Nhặt hai lần, đo range và safety rồi replay; đổi âm lượng, mở lại app, thử file hỏng.

Expected: Range chỉ 2→3, reset về 2; safety đúng; tùy chọn lưu đúng và lỗi không chặn. Nếu chưa bật ghi Not tested và lý do Deferred.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: Sau M3 nếu kích hoạt.

#### TC-24

Yêu cầu: FR-13, NFR-02, NFR-04. Mức: manual/release. Tiền điều kiện/dữ liệu: Gói sạch; thư mục có dấu/khoảng trắng; mạng tắt.

Bước chạy: Giải nén theo README; chạy không công cụ dev; vào cả 5 cấu hình và thoát.

Expected: Không tải mạng/đăng nhập; đủ tài nguyên/runtime đóng gói; menu/hiệp/replay/thoát hoạt động.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B11,12.

#### TC-25

Yêu cầu: FR-04, FR-05. Mức: unit/regression. Tiền điều kiện/dữ liệu: Actor giữa hai ô; hai nguồn lửa chồng; bom chủ đã chết.

Bước chạy: Gây lửa ở ô xuất phát/đích trong bước; đảo thứ tự Actor; chạy tới Results.

Expected: Swept occupancy 4.6 đúng; mỗi Actor chỉ loại một lần; bom chủ chết vẫn nổ; không ưu tiên danh sách.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B06,09,10.

#### TC-26

Yêu cầu: FR-12, FR-13, FR-16, NFR-05. Mức: review/manual. Tiền điều kiện/dữ liệu: Danh sách file thật trong build và AST; nhạc nếu bật.

Bước chạy: Đối chiếu URL/license/copyright/attribution và hash; kiểm tra Credits, README và file license.

Expected: Mọi file có quyền đã xác minh; Credits đúng file thực dùng; AST-06 không lọt build nếu chưa duyệt.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B03,08,11,12.

#### TC-27

Yêu cầu: FR-08, FR-15. Mức: unit/integration. Tiền điều kiện/dữ liệu: Map thiếu trường; asset quan trọng thiếu; settings hỏng nếu FR-15 bật.

Bước chạy: Khởi tạo với từng lỗi; trở lại menu; sửa dữ liệu và bắt đầu lại.

Expected: Lỗi rõ, không world dở/treo; settings fallback nếu áp dụng; phục hồi sau sửa dữ liệu.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B05,10,12.

#### TC-28

Yêu cầu: FR-07, NFR-05. Mức: review/integration. Tiền điều kiện/dữ liệu: Repository ở revision sạch; hợp đồng và test đã cập nhật.

Bước chạy: Build theo README; kiểm tra dependency imports và PR review; replay hai hiệp đếm event/listener; audit FR/TC.

Expected: Không vòng core; không listener cũ; reviewer khác tác giả; tất cả Must có kết quả/bằng chứng hoặc gate không đạt.

Actual: Chưa thực thi. Status: Not tested. Evidence: Chưa có. Dự kiến: B03,09,12.

### 17.6 Kiến trúc và hợp đồng kỹ thuật

Đây là TDD logic đề xuất trước khi xác nhận stack. Cấu trúc module và thao tác dưới đây là đặc tả ngôn ngữ trung lập, không phải chữ ký API Unity/C#/Godot hoặc code đã có. Thiếu chữ ký theo stack thật được ghi UNV-02 và chặn M1; bản thiết kế không che khoảng trống này.

#### Sơ đồ module và quyền sở hữu

Luồng phụ thuộc mã một chiều: Contracts ← Simulation; Contracts ← Controllers; Contracts ← Presentation; Bootstrap → Simulation/Controllers/Presentation. Mũi tên chỉ module sử dụng module khác. Không có Simulation → UI hoặc Simulation → AI. Luồng runtime được Bootstrap phối hợp: Snapshot → Controllers → InputFrame → Simulation → Snapshot + Events → Presentation. Đây là hai loại luồng khác nhau, không phải một vòng import.

| Vùng logic đề xuất | Owner và quyền sửa | Trách nhiệm và phụ thuộc |
| --- | --- | --- |
| contracts | Dev A, Dev B duyệt thay đổi | Value types, enum, schema; không phụ thuộc module game |
| simulation/grid, combat, round | Dev A | Luật ô, bom, chain, damage, timer, kết quả; chỉ phụ thuộc contracts |
| controllers/input, ai | Dev B | Đọc input/snapshot, tạo ý định; chỉ phụ thuộc contracts, dùng query/snapshot qua port |
| presentation/ui, audio | Dev B | Hiển thị state và phản hồi event đã commit; chỉ contracts và adapter engine |
| bootstrap, build, tests/core | Dev A | Nối module, build; reviewer Dev B; tests AI/input do Dev B sở hữu |
| data, assets, licenses | Dev B cho asset; Dev A cho map/config | Dữ liệu bất biến, manifest nguồn; người còn lại review |

Cây trên là logical layout, không áp đặt Assets/Scripts hoặc cấu trúc Unity lên một repo chưa có. B01 phải ánh xạ vào thư mục chuẩn của engine và ghi file ownership thật. Đặt tên type là danh từ rõ nghĩa, action là động từ, ID ổn định; không dùng biến global mutable. Commit UTF-8, thống nhất formatter sau khi khóa ngôn ngữ. Unit logic độc lập engine khi thực tế cho phép; tránh tái tạo framework chung vượt phạm vi.

#### Kiểu dữ liệu đơn vị và ownership

TileCoord gồm x/y nguyên, giới hạn 0≤x<13, 0≤y<11. TickIndex là số nguyên không âm; mọi deadline dùng cùng clock của hiệp. Direction gồm Up/Left/Down/Right/None; ActorKind gồm Human/Bot; ActorLife gồm Alive/Eliminated; CellKind gồm Floor/HardWall/Crate; BombLife gồm Armed/Exploded. GameState gồm Boot/MainMenu/Setup/Countdown/Running/Paused/Results/Quit.

MatchConfig gồm schemaVersion, humanCount 1–2, botCount 0–2, mapId, configId; validate tổng 2–4 và có ít nhất một người. ActorState gồm id/slot/kind/life/cell/stepFrom/stepTo/stepProgress/activeBombCount/range; đang đứng thì stepFrom=stepTo. BombState gồm id/ownerId/cell/placedTick/detonateTick/range. FlameInterval là cặp tick [start,end) không gồm end. InputFrame chứa tick, danh sách MoveIntent và cạnh PlaceBomb, cùng action giao diện có ngữ cảnh. Event có eventId/roundId/tick/kind/payload value.

WorldState do Simulation sở hữu và chỉ module đó được sửa. WorldSnapshot là deep value hoặc view bất biến có vòng đời đến tick kế tiếp, phải chọn một cơ chế rõ tại CR-API-01; mặc định đề xuất bản sao giá trị vì lưới nhỏ. Controller không giữ tham chiếu mutable hoặc sửa Cell. Trường không tồn tại dùng Option/Result tường minh; không đưa null actor vào danh sách sống. ErrorCode gồm InvalidConfig/InvalidMap/InvalidState/UnknownActor/ActorEliminated/ActorMoving/BombQuota/OccupiedCell/Unsafe/NoPath/BudgetExceeded. Không dùng exception để báo thao tác gameplay bị từ chối; lỗi tài nguyên/khởi tạo được adapter chuyển thành lỗi có màn hình phục hồi.

#### Danh mục thao tác logic và ví dụ gọi

Visibility của tất cả port dưới đây là công khai ở biên module; state nội bộ là riêng. Đây là mô tả input/output cần ánh xạ thành chữ ký thật sau TR-01, chưa phải API của một ngôn ngữ đã chọn. Mọi thao tác chạy trên luồng mô phỏng chính, không đồng thời sửa state.

| Thao tác logic | Điều kiện đầu vào và kết quả | Side effect lỗi và ví dụ |
| --- | --- | --- |
| ValidateMatch | MatchConfig + MapData → kết quả hợp lệ hoặc lỗi có lý do | Thuần; config human=2,bot=2 hợp lệ; human=1,bot=0 trả InvalidConfig |
| StartRound | Config đã validate, trạng thái Setup/Results → snapshot tick 0 | Tạo world mới, hủy event/listener round cũ; cấu hình sai giữ state cũ và trả lỗi; replay dùng config trước |
| ReadInputs | Sự kiện phím + KB-01 + context + tick → InputFrame | Adapter giữ cạnh nhấn/nhả trong phiên; ClearHeld khi focus mất; F ở menu không thành PlaceBomb |
| StepRound | InputFrame đúng tick và Running/Countdown → snapshot + events | Mỗi lần một tick; lệnh sai state bị từ chối; Bootstrap gọi cho tick hiện tại đúng một lần |
| TryPlaceBomb | ActorId sống/đứng yên + world của tick xử lý → bombId hoặc ErrorCode | Chỉ thành công mới tăng quota/tạo bom; bot và người qua cùng lệnh; Actor đang bước trả ActorMoving |
| ForecastDanger | Snapshot + bom giả định tùy chọn → intervals theo ô và revision | Thuần, mô phỏng chain/phá thùng trên bản sao; dữ liệu sai trả lỗi; không sửa world thật |
| FindEscape | Actor pose + forecast + config → witness hoặc NoPath/BudgetExceeded | Thuần; witness chứa ô, tick rời/đến và chỗ chờ an toàn; giới hạn 17.7; bot bị vây trả NoPath |
| CommitEvents | Danh sách event sau tick → thông báo tới listener đang đăng ký | Theo eventId; presentation không gọi StepRound trong callback; unsubscribe khi hủy round |
| PauseResume | Context hợp lệ + lý do → GameState và resumeState | Dừng clock, xóa input khi mất focus; chỉ thao tác resume tường minh mới chạy tiếp |
| ReadSnapshot | roundId hiện hành → snapshot bất biến | Thuần; ID cũ trả InvalidState; UI không lấy mutable WorldState |

Ví dụ tích hợp: Bootstrap lấy snapshot revision r, Dev B tạo InputFrame cho tick k; Dev A StepRound áp dụng lệnh hợp lệ, cập nhật chuyển động/fuse, gom chain và damage, chốt kết quả rồi trả snapshot r+1 cùng events. Presentation đọc r+1 và phát SFX theo events. Bot gọi ForecastDanger trên r để thử bom, rồi FindEscape; nếu có witness thì gửi PlaceBomb qua InputFrame, không gọi sửa WorldState. Simulation vẫn revalidate lệnh ở k vì snapshot có thể cũ.

#### Thứ tự tick và vòng đời

Một tick Running: lấy snapshot đầu tick → đọc lệnh đã gom → validate/đặt bom tại pose hiện tại → tiến chuyển động một tick → lấy vật cản cho batch nổ → kích fuse/chain và gom ô lửa → áp phá thùng/bom → xử lý swept damage mọi Actor → cập nhật timer → chốt thắng/hòa → commit events/snapshot. Lửa mới gây hại trong tick nổ. Bom đặt ở k có deadline k+120; định nghĩa tick trong code phải giữ TC-04 làm oracle. Không cho controller hoặc event callback chen cập nhật vào batch.

Boot chỉ chuyển MainMenu sau khi tài nguyên tối thiểu hợp lệ; lỗi có thông báo. Setup cần ValidateMatch đạt mới vào Countdown. Countdown đủ 180 tick mới vào Running; countdown không giảm timer hiệp. Countdown/Running có thể Paused, lưu resumeState để quay đúng giai đoạn. Results chỉ về Countdown qua StartRound hoặc MainMenu. Quit chỉ sau xác nhận. Không có transition Running → Setup giữ world cũ. Khi rời một hiệp, dispose listener/adapter theo roundId.

#### Workflow Git và hợp đồng thay đổi

Đề xuất main + feature/FR-xx, không thêm develop vì nhóm hai người và thời gian ngắn. Main chỉ nhận PR đã được người còn lại review, build và test liên quan thực chạy. PR ghi mục đích, FR/TC, file ảnh hưởng, trạng thái actual, evidence và rủi ro. Không commit build tạm, secret hoặc ghi đè thay đổi của người khác; binary asset được phép theo manifest vì cần build. Tag RC chỉ sau gate M4.

Thay contracts/KB-01/CFG-01 cần CR nêu before/after, module ảnh hưởng, migration/test, effort và reviewer khác tác giả duyệt trước merge. Conflict do owner file xử lý cùng người có thay đổi va chạm, sau đó chạy regression liên quan; không đóng lỗi chỉ vì merge hết dấu conflict. Definition of Done: code đúng nhánh, review chéo, test/build có log thật, không thêm lỗi nghiêm trọng, tài liệu/trace cập nhật, bước tái kiểm tra và known issues rõ. Test chưa chạy được thì ghi lý do và gate tương ứng chưa đạt.

### 17.7 Bot BFS FSM và kiểm tra thoát bom

#### Vai trò thuật toán và trạng thái bot

Selected ở mức thiết kế: FSM dữ liệu + BFS không trọng số trên lưới bốn hướng cho mục tiêu thường, tìm kiếm trạng thái có thời gian cho thoát bom. BFS chọn đường ít bước trên đồ thị bước đều trong giả định đã nêu [S-02]. Không dùng Influence Map lan ảnh hưởng, Behavior Tree hoặc A* trong MVP. DangerIntervals là dự báo nhị phân theo thời gian, không được gọi là đã triển khai Influence Map.

FSM gồm Idle, SeekTarget, EvaluateBomb, Escape và Eliminated. Khi thấy đường hiện tại giao khoảng nguy hiểm, ưu tiên Escape. Khi có đối thủ/thùng tiếp cận được, SeekTarget chọn đường có thể đi hiện tại, không đi vào lửa/bom. Khi đứng yên tại vị trí có thể gây tác động, EvaluateBomb chạy safety; có witness thì gửi lệnh đặt, chuyển Escape; không có thì chọn đường khác hoặc Idle. Actor bị loại chuyển Eliminated và không sinh command. Bot quyết định mỗi sáu tick; replan sớm khi revision của bom/thùng thay đổi. Thứ tự hòa mục tiêu là khoảng cách bước, rồi ActorId/TileCoord để tái hiện.

#### Dự báo nổ và safety theo thời gian

Forecast dựng bản sao grid, bom, deadline và lửa hiện tại, thêm bom giả định. Duyệt các thời điểm nổ tăng dần; trong cùng thời điểm dùng snapshot vật cản đầu batch và hàng đợi chain đến khi không còn bom mới. Sau batch mới phá thùng và cập nhật vật cản cho thời điểm sau. Lưu hợp các khoảng lửa mỗi ô, bao gồm lửa đang cháy và ảnh hưởng thùng bị phá mở đường cho bom nổ muộn hơn. Bom đã nổ bị loại khỏi occupancy. Forecast và combat dùng cùng quy tắc công khai 4.5, nhưng TC-14 đối chiếu thêm tập ô expected độc lập để tránh cùng sai một helper.

Search state gồm (ô, tick tương đối, quyền rời bom mới đặt). Bot chỉ thử đặt khi tại tâm nên pose đầu không mơ hồ; khi thoát bom của người khác giữa bước, phải nối nốt đoạn bước hiện tại, không giả định dịch tức thời về tâm. Một cạnh move dài moveTicks; một cạnh wait dài một tick. Cạnh hợp lệ khi vật cản cho phép, bom không chặn lối và toàn khoảng đi không giao danger trên ô nguồn/đích theo swept occupancy. Ô có bom mới đặt cho chủ quyền rời một lần, không cho re-entry.

Mục tiêu là tới một ô có thể chờ an toàn qua hết horizon của mọi bom/lửa đang biết, cộng margin 12 tick. Với tối đa bốn bom Armed (mỗi Actor một), fuse tối đa 120 tick và lửa 30 tick, horizon đề xuất tối đa 162 tick từ hiện tại; ghi rõ nếu runtime cho phép range/fuse khác thì tính lại từ dữ liệu. Số trạng thái chặn trên 13×11×163×2 = 46.618, chưa trừ vật cản; giới hạn mở rộng bằng chặn trên này, không lặp vô hạn. Tìm kiếm dùng hàng đợi ưu tiên thời điểm đến vì move 15 tick và wait 1 tick có chi phí thời gian khác nhau; không dùng FIFO BFS thông thường để tuyên bố đường nhanh nhất trên cạnh không đều. Có thể mở rộng theo từng tick với FIFO nếu biểu diễn toàn bộ trạng thái chuyển động, nhưng đó là phương án khác cần CR.

Để bảo thủ, mở rộng danger sớm 12 tick về phía trước thời điểm bắt đầu và muộn 12 tick về phía sau thời điểm kết thúc khi kiểm tra cạnh. Không cộng margin lần nữa vào cùng test đường đã mở rộng. Khoảng reaction tối đa sáu tick được đưa vào đoạn chờ đầu và kiểm tra có an toàn khi chờ đó; khi phát hiện nguy hiểm tức thời có thể replan ngay nhưng không được bỏ qua điều kiện sát thương. Candidate không có witness hoặc vượt budget thì bot không đặt. Nếu mọi lối đều chết, bot được phép bị loại; không có bảo đảm cứu được trạng thái đã vô nghiệm.

#### Ví dụ thời gian và giới hạn

Mô hình tại tâm với ba bước hợp lệ: T_escape = T_reaction + tổng(moveTicks/60) + T_align. T_reaction=6/60=0,10 s, T_align=0 tại tâm, ba bước ×15/60=0,75 s, nên T_escape=0,85 s. Margin=12/60=0,20 s; 1,05 s < fuse 2,00 s chỉ là điều kiện sơ bộ cho deadline chung, sau đó vẫn kiểm tra từng cạnh/ô và thời gian chờ. Nếu chain kéo vụ nổ liên quan về 48/60=0,80 s thì 1,05 < 0,80 sai: từ chối ứng viên. Không dùng khoảng cách thẳng Euclid để bỏ qua góc rẽ hoặc vật cản. Các số này là ví dụ tính toán theo mô hình đề xuất, chưa đo engine.

Safety chỉ chứng minh tồn tại lộ trình dưới snapshot/dự báo và luật mô hình hiện tại. Bom mới của đối thủ hoặc config thay đổi có thể làm witness cũ mất hiệu lực; bot cần replan và không được tuyên bố an toàn tuyệt đối. Actor không chặn Actor nên không cần đoán ý định nhường đường. Nếu sau này thêm body blocking, đá bom hoặc di chuyển tự do, phải đổi mô hình, thêm state và làm spike trước khi giữ lời hứa safety. TC-12–15 bao phủ không đường, vật cản, chain, mép lửa, thay tốc độ/render và đặt nhiều lần.

### 17.8 Thẩm định lý thuyết và ví dụ A star

#### Nguồn và phạm vi sử dụng

A* được khảo sát từ bài gốc Hart, Nilsson và Raphael [S-01]; BFS và cách mô hình hóa đồ thị tham khảo hướng dẫn của Amit Patel [S-02]. FSM và event dùng tài liệu của tác giả Robert Nystrom [S-03a/b]. Các nguồn hỗ trợ khái niệm thuật toán/pattern; tham số fuse, margin, map và ngưỡng test là lựa chọn của dự án. Không có nguồn nào xác nhận Alche-Boom đã chạy hoặc có hiệu năng đạt mục tiêu.

| Chủ đề | Quyết định effort nằm trong lịch | Kiểm chứng hoặc lý do hoãn |
| --- | --- | --- |
| BFS/Flood Fill | Selected thiết kế; khoảng 3 giờ trong B03/B07 | TC-10/12/13; tìm đường hiện tại và kiểm tra nối vùng |
| FSM | Selected thiết kế; khoảng 3 giờ trong B03/B07 | TC-09/12/28; chuyển trạng thái có bảng, không nhiều cờ rời |
| Search theo thời gian | Selected safety; khoảng 6 giờ trong B02/B03/B08 | TC-12–15; cần deadline và đường thoát thực |
| A* có phạt nguy hiểm | Đã khảo sát, không dùng MVP; 1 giờ kiểm tra ví dụ trong B02 | Oracle độc lập dưới đây; không tính là implementation game |
| Influence Map | Deferred, chưa cấp giờ triển khai | Lưới nhỏ và nhu cầu nhị phân theo thời gian; chi phí hiệu chỉnh chưa có cơ sở |
| Behavior Tree | Rejected trong MVP, chưa cấp giờ | FSM ít trạng thái đủ; thêm framework tăng học và test |

Giờ khảo sát trên là phần của 120 giờ công việc B01–B12, không cộng thêm vào tổng. A* chỉ có ý nghĩa nâng cấp nếu profiling và chất lượng đường đi cho thấy cần; không cam kết trước baseline mới.

#### Công thức A star nhất quán

Trên lưới bốn hướng không chéo/teleport, c_step=1 đơn vị chi phí/bước, đặt D(v) trong [0,1] là penalty nguy hiểm của snapshot tĩnh, alpha≥0 có đơn vị chi phí. Chi phí cạnh là c(u,v)=1+alpha×D(v); g(start)=0, các g chưa gặp khởi tạo +∞; khi relax, g(v)=min(g(v),g(u)+c(u,v)); f(v)=g(v)+h(v). Ô không đi được không tạo cạnh. Không thu penalty tại start; thu khi đi vào ô, kể cả nếu một đường quay lại ô trước. Không cộng alpha×D(v) thêm lần nữa vào f vì g đã tích lũy.

h(v)=|vx−gx|+|vy−gy|. Mọi đường tới goal cần ít nhất Manhattan bước; mỗi cạnh tốn ít nhất 1, nên h không vượt chi phí thật còn lại. Với hai ô kề, h(u)≤1+h(v)≤c(u,v)+h(v), nên consistent theo giả định. Nếu c_min khác 1 thì nhân Manhattan với c_min; chéo/teleport cần chứng minh lại. Snapshot D bất biến trong một lần search; revision bom/thùng thay đổi thì hủy kết quả cũ và chạy lại. Nếu dùng heuristic không consistent, phải reopen khi g tốt hơn và bảo đảm điều kiện thuật toán tương ứng trước khi nói tối ưu. A* tối ưu với mô hình chi phí tĩnh, không tự chứng minh thoát lửa đúng thời điểm.

#### Ví dụ số và đối chiếu độc lập

Lưới 5×3 toàn sàn, start S=(0,1), goal G=(4,1), chỉ (2,1) có D=1, các ô khác D=0; alpha=4. Đường thẳng qua hàng y=1 dài bốn bước, chi phí lần lượt 1,5,1,1 nên tổng 8. Đường vòng qua hàng y=0 có sáu bước đều chi phí 1, tổng 6. Hàng y=2 có một đường đồng hạng 6.

| Ô của đường vòng minh họa | g và h | f |
| --- | --- | --- |
| (0,1) S | 0 và 4 | 4 |
| (0,0) | 1 và 5 | 6 |
| (1,0) | 2 và 4 | 6 |
| (2,0) | 3 và 3 | 6 |
| (3,0) | 4 và 2 | 6 |
| (4,0) | 5 và 1 | 6 |
| (4,1) G | 6 và 0 | 6 |

Nếu đi thẳng, tại (1,1): g=1,h=3,f=4; tại ô phạt (2,1): g=6,h=2,f=8. Không có đường chi phí <6: mọi đường tránh ô phạt phải đi thêm ít nhất hai bước ngoài khoảng cách 4; đường đi qua ô phạt tốn ít nhất 4+4=8. Script đã chạy A* và Dijkstra trên fixture này, cùng tổng chi phí 6; một bộ liệt kê đường đi đơn viết riêng, giới hạn chi phí không quá 8, cũng cho min=6. Vì chi phí cạnh ≥1, mọi đường tốt hơn đường thẳng 8 có không quá 8 bước; vòng lặp chỉ tăng chi phí nên không cần đường lặp đỉnh. Đó là oracle độc lập ngoài hai lượt search dùng chung đồ thị. Các thuật toán có thể chọn đường vòng đồng hạng khác nhau. Kết quả mô hình ở `Alche-Boom_Verification.json` không phải TC game, benchmark hay review source game.

#### Bảng thẩm định các luận điểm

Không có báo cáo Alche-Boom cũ; cột nội dung trước đây ghi rõ chưa có, chỉ phân tích tình huống do master prompt yêu cầu, không quy lỗi cho tác giả vắng mặt.

| ID và luận điểm cần thẩm định | Căn cứ giả định kết luận sửa | Trạng thái test và độ tin cậy |
| --- | --- | --- |
| REV-01 công thức f thêm penalty tại nút; bản cũ chưa có | S-01; lưới tĩnh/chi phí dương; tích lũy penalty vào g theo cạnh như trên | Ví dụ toán đã kiểm tra; game chưa có; TC-12/14 cho safety; tin cậy trong giả định đã nêu |
| REV-02 Manhattan luôn đúng; bản cũ chưa có | Chỉ đúng theo mô hình bốn hướng và c_min; đổi quy tắc phải chứng minh lại | Oracle fixture đã chạy; chưa xác minh implementation |
| REV-03 khoảng cách/tốc độ đủ chứng minh thoát; bản cũ chưa có | Lộ trình và intervals ở 17.7; kiểm tra chain, vật cản, reaction và swept | Đề xuất, TC-12–15 chưa chạy; độ tin cậy thực tế chưa xác định |
| REV-04 WASD/Arrow chắc chắn chống ghosting; bản cũ chưa có | S-04 và tính phụ thuộc model; KB-01 chỉ giảm xung đột logic | TC-17 chưa chạy; không có kết luận phần cứng |
| REV-05 mọi pattern đều cần; bản cũ chưa có | S-03a/b/c và bài toán cụ thể; chọn Command nhẹ/Observer, hoãn pattern không cần | Matrix 17.9 đã rà nội dung; TC-28 chưa chạy code |
| REV-06 scope lớn vẫn vừa 4 tuần; bản cũ chưa có | Năng lực giả định 160 giờ; MoSCoW 14.1 và lịch 17.11 | Khả thi có điều kiện; effort/skill/stack chưa xác minh |

### 17.9 Quyết định Design Patterns

#### Pattern Decision Matrix

Các trạng thái Selected/Rejected/Deferred dưới đây là quyết định thiết kế đề xuất, không phải ghi nhận code hiện tại. FSM là mô hình trạng thái; việc chọn FSM không đồng nghĩa bắt buộc mỗi state là một class GoF State.

| Pattern | Trạng thái và vị trí | Lý do chi phí và điều kiện xem lại |
| --- | --- | --- |
| Command nhẹ | Selected; InputFrame/MoveIntent/PlaceBombIntent ở Controllers→Simulation | Người và bot chung điểm vào; value command đủ, không thêm undo/replay framework |
| Observer theo danh sách event | Selected; Presentation nhận event sau commit | Tách hình/âm khỏi luật; cần thứ tự và dispose listener rõ |
| State class hierarchy | Rejected cho MVP | GameState/ActorLife enum và transition table đủ; xem lại nếu state có hành vi phức tạp đáng tách |
| Strategy | Deferred | Chưa có hai thuật toán cần hoán đổi runtime; port không là bằng chứng đã dùng Strategy |
| Decorator | Rejected | Một nâng range tùy chọn không cần xếp lớp hành vi; dùng dữ liệu capped |
| Factory pattern | Rejected | Khởi tạo slot theo config đơn giản; hàm tạo dữ liệu không cần hierarchy Factory |
| Object Pool | Deferred | Chưa profiling cho thấy allocation là vấn đề; đo NFR-01 rồi mới cân nhắc |

#### Command đã chọn

Bài toán là hai nguồn human/bot có thể xử lý khác luật nếu gọi trực tiếp vào Actor. Command nhẹ định nghĩa InputFrame cùng MoveIntent/PlaceBombIntent trong Contracts; InputAdapter và BotController tạo dữ liệu, Simulation là consumer duy nhất validate và áp dụng. So với gọi trực tiếp, lợi ích là test dùng cùng input port cho cả hai nguồn và từ chối lệnh sai state ở một nơi. Đây là cách áp dụng tối giản từ ý tưởng command và actor của S-03c. Chi phí là thêm schema và quy tắc tick/cạnh; lạm dụng thành class cho mọi phím sẽ tăng file không cần thiết. AC: cùng command của người/bot gây cùng state; TC-03/12/16. Owner Dev B cho producer, Dev A cho consumer; thay schema qua CR, rủi ro lệch tick phụ thuộc B02; bỏ pattern chỉ sau khi đánh giá lại các nguồn điều khiển.

#### Observer đã chọn

Bài toán là combat cần thông báo nổ/loại/kết quả cho UI và audio mà không phụ thuộc vào chúng. EventBatch, EventDispatcher, HudPresenter và AudioPresenter là các trách nhiệm logic; Bootstrap đăng ký và tháo đăng ký theo roundId. Simulation trả danh sách value event sau commit; UI không gọi ngược cập nhật world trong callback. Cách gọi trực tiếp đơn giản hơn ở một màn, nhưng dễ tạo phụ thuộc core→UI khi có cả audio và replay. Chi phí là quản lý listener, thứ tự và lỗi callback; quá nhiều event nhỏ tạo phụ thuộc ngầm. AC: một event/đối tượng/tick, không listener cũ sau 20 replay; TC-06/08/18/28. Dispatch theo thứ tự BombExploded, ActorEliminated, RoundEnded với eventId tăng; snapshot đã commit là nguồn UI. Lỗi audio không làm rollback gameplay. Owner Dev B, reviewer Dev A; chỉ đổi cơ chế sau profiling hoặc thay lifecycle đã được duyệt [S-03b].

### 17.10 Asset Specification và License Matrix

Ma trận được trình bày theo thẻ để giữ đủ trường mà không ép mười lăm cột vào trang A4. Tất cả vị trí lưu là đường dẫn logic đề xuất, chưa tồn tại trong project game. Source page verified chỉ nói đã đọc trang công bố; không nói đã tải, kiểm tra archive hoặc tích hợp. Ngày kiểm tra nguồn: 23/10/2026.

#### AST-01 Nhân vật P1 P2 B1 B2

Loại/mục đích: sprite 2D nhận diện bốn slot. Nguồn đề xuất Kenney, Tiny Dungeon 1.0, phát hành 2022; https://kenney.nl/assets/tiny-dungeon. Trang ghi tile 16×16, 130 file, Creative Commons CC0 [S-05]; giấy phép CC0 1.0 cho phép sao chép/chỉnh sửa/phân phối theo nội dung công bố [S-08], attribution không bắt buộc, Credits tự nguyện. Bộ file/định dạng/frames thực chưa kiểm tra; mục tiêu PNG RGBA, một đứng và hai frame đi/hướng, hai frame loại. Không coi animation mục tiêu là gói đã cung cấp. Lưu `assets/characters`, license trong `licenses/AST-01`. Owner Dev B; tìm và kiểm tra B03, tích hợp B08, TC-21/26. Trạng thái Proposed, source page verified, file/license archive unverified, chưa tải/thử/tích hợp. Fallback hình học tự tạo kèm nhãn và xác nhận quyền từ Dev B.

#### AST-02 Sàn trụ và thùng

Loại/mục đích: tileset môi trường LVL-01. Nguồn Kenney Tiny Dungeon 1.0 cùng URL AST-01; tác giả/nhà cung cấp Kenney, CC0 công bố trên trang [S-05/S-08]. Có thể chỉnh sửa/phân phối theo giấy phép; không yêu cầu attribution, dự kiến ghi tự nguyện nếu dùng. Mục tiêu tile PNG 16×16, sàn/tường/thùng một frame mỗi loại; texture thật và nội dung phù hợp chưa kiểm tra. Lưu `assets/environment`, license chung gói và liên kết manifest riêng AST-02. Owner Dev B; B03/B08; TC-05/19/26. Trạng thái Proposed, chưa tải hoặc tích hợp. Fallback tile hình học tự vẽ và bản đồ logic không đổi.

#### AST-03 Bình bom và vùng lửa

Loại/mục đích: sprite/VFX xác định nguy hiểm. Nguồn dự kiến tự tạo bởi Dev B trong B08, không có URL công bố hoặc gói đã tồn tại. Phiên bản đề xuất nội bộ 0.1, giấy phép dự án/quyền phân phối chưa được nhóm xác nhận; không tự gán MIT/CC0. Mục tiêu PNG RGBA 16×16: bom hai frame, tâm lửa hai frame, nhánh ngang/dọc/đầu tia hai frame; không cần sample rate. Lưu `assets/combat` và khai báo nguồn trong `licenses/AST-03`. Quyền chỉnh sửa/phân phối/attribution cần xác nhận với tác giả trước gói nộp; Credits ghi Dev B nếu thực tạo và được xác nhận. Chưa có file, chưa thử/tích hợp. Fallback ô màu và ngòi chữ do nhóm tự tạo, vẫn cần ghi nguồn. TC-04/18/26.

#### AST-04 Hiệu ứng âm thanh

Loại/mục đích: đặt/nổ/loại/menu. Nguồn Kenney Digital Audio 1.0, phát hành 2012, https://kenney.nl/assets/digital-audio; trang ghi 60 file, CC0 [S-06/S-08]. Attribution không bắt buộc; chỉnh sửa/phân phối theo CC0 công bố. File cụ thể, định dạng và sample rate của archive chưa kiểm tra; đích tích hợp đề xuất WAV PCM 44,1 kHz/16 bit mono, bốn cue ngắn. Lưu `assets/audio/sfx`, license `licenses/AST-04`. Owner Dev B; B03 đánh giá, B08 tích hợp, TC-18/26. Proposed, source page verified, chưa tải/thử/tích hợp. Fallback âm tổng hợp ngắn tự tạo kèm ghi quyền nguồn; không dùng file ngẫu nhiên từ Internet.

#### AST-05 Font giao diện tiếng Việt

Nguồn đề xuất Noto Project Authors, Noto Sans; https://github.com/google/fonts/tree/main/ofl/notosans và file license https://raw.githubusercontent.com/google/fonts/main/ofl/notosans/OFL.txt. Đã đọc file SIL Open Font License 1.1, copyright 2022 The Noto Project Authors [S-07]. Cho phép dùng/nhúng/chỉnh sửa/phân phối theo điều kiện OFL, cần giữ copyright/license; không bán font riêng, lưu ý Reserved Font Names khi sửa. Bản font/version/hash chưa khóa và coverage tiếng Việt chưa thử. Đích TTF/OTF phù hợp engine, cỡ UI mục tiêu ≥18 px tại 720p; frame/audio không áp dụng. Lưu `assets/fonts` và `licenses/AST-05/OFL.txt`. Owner Dev B; B03/B08; TC-21/26. Proposed, license text verified, file chưa tải/tích hợp. Fallback font có sẵn trong engine chỉ khi xác minh quyền phân phối và đủ glyph, không tự đóng gói font hệ điều hành.

#### AST-06 Nhạc nền tùy chọn

Could-have, không phải tài nguyên bắt buộc MVP. Nguồn dự kiến nhạc tự sáng tác hoặc nguồn ngoài sẽ chọn qua CR; chưa có URL, tác giả được xác nhận, tên gói/version hay giấy phép. Mọi quyền chỉnh sửa/phân phối/attribution còn Unverified. Đích đề xuất OGG stereo 44,1 kHz, loop khoảng 30 giây; không animation. Lưu `assets/audio/music` nếu được duyệt. Owner Dev B; chỉ sau M3 và năng lực bổ sung; TC-18/26. Trạng thái Deferred, chưa tải/thử/tích hợp. Fallback không nhạc, vẫn giữ SFX bắt buộc.

#### Credits theo tài nguyên thực dùng

Nội dung Credits dự kiến: Alche-Boom — Dev A và Dev B; nếu AST-01/02 được dùng, ghi Tiny Dungeon — Kenney — CC0 1.0; nếu AST-04 dùng, Digital Audio — Kenney — CC0 1.0; nếu AST-05 dùng, Noto Sans — The Noto Project Authors — SIL OFL 1.1, kèm copyright và bản OFL trong gói. AST-03 ghi người tự tạo theo thỏa thuận thực; AST-06 chỉ ghi sau khi chọn nguồn. TC-26 đối chiếu danh sách file/hash thực dùng với Credits; không ghi như thể các gói đã tích hợp.

### 17.11 Kế hoạch bốn tuần và phân công

#### Năng lực lịch và ngân sách

Giả định chưa xác nhận: mỗi developer 5 ngày/tuần ×4 giờ/ngày =20 giờ/tuần, tổng 40 giờ/tuần cho nhóm và 160 giờ/4 tuần. 28 ngày lịch gồm 20 ngày làm việc; ngày lịch 6–7,13–14,20–21,27–28 nghỉ, không gán deliverable. Không tự gán ngày bắt đầu thực tế vì chưa có lịch nhóm. Mỗi ngày làm việc, mỗi dev có 3 giờ công việc +1 giờ review/tích hợp/sửa lỗi/regression, tỷ lệ 25%. Tổng mỗi người 60 giờ công việc +20 giờ quỹ chất lượng =80 giờ; nhóm 120+40=160. Quỹ 40 giờ không dành cho FR-14–16.

Phân bổ 80/80 giờ là tổng estimate theo hai vùng công việc đã xác định, không suy từ số lượng task. Dev A gánh combat/release; Dev B gánh input/safety/presentation và asset. Khả năng thực chưa biết, phải ghi actual mỗi block và chuyển việc nếu một vùng vượt estimate; không khẳng định tải thực tế cân bằng trước tuần đầu. Reviewer mọi đầu ra của A là B và ngược lại. Khi thiếu đề bài/engine/thiết bị, gate liên quan giữ Blocked lúc đánh giá, không lấy ngày nghỉ làm giờ bắt buộc.

| Tuần và ngày lịch | Công việc A và B mỗi người | Quỹ chất lượng mỗi người |
| --- | --- | --- |
| M1 ngày 1–5 | B01 6h + B02 6h + B03 3h =15h | 5h; review contract, spike và sửa sai |
| M2 ngày 8–12 | B04 6h + B05 6h + B06 3h =15h | 5h; tích hợp loop và regression combat |
| M3 ngày 15–19 | B07 6h + B08 6h + B09 3h =15h | 5h; review AI/UI/assets và Alpha |
| M4 ngày 22–26 | B10 6h + B11 6h + B12 3h =15h | 5h; regression, sửa lỗi và RC |

#### M1 và các block tuần một

B01 — ngày lịch 1–2, ngày làm việc 1–2. Mục tiêu chốt đầu vào. Dev A 6h: đọc đề bài/repo nếu có, chốt TR-01/DEC-03, tạo project build smoke và FR/NFR; bàn giao toolchain/version, hướng dẫn build tối thiểu và danh sách thiếu. Dev B 6h: review scope, dựng Setup/KB-01 prototype, tạo danh sách AST và fixture test; bàn giao input diagnostic và các cấu hình FR-01/11. Đầu vào: hai References và đầu vào bổ sung từ nhóm; phụ thuộc External đề bài/stack. Nghiệm thu: build smoke thực chạy, có log và baseline thống nhất; nếu stack chưa chốt thì M1 chưa đạt. Review chéo trong 2h/người quỹ của block. Mã: FR-01/11/13, NFR-04, TR-01–04.

B02 — ngày 3–4, ngày làm việc 3–4. Dev A 6h: Contracts/grid query, quy tắc batch nổ, fixture MAP-01, script A*/Dijkstra; bàn giao schema và expected TC-05/10. Dev B 6h: adapter InputFrame, spike safety trên dữ liệu mock và thử tổ hợp hardware nếu có; bàn giao witness/no-path/chain cases. Đầu vào B01 và KB-01; blocking schema tối thiểu bàn giao giữa ngày 3 để B không chờ hết combat. Test dự kiến TC-02/05/10/12/13/16 và spike TC-17. Nghiệm thu: mock hợp đồng dùng được ở cả hai phía, thấy lỗi timing/input thật thay vì chỉ thảo luận. Quỹ 2h/người review/tích hợp. Mã FR-02/03/04/08/09, NFR-04.

B03 — ngày 5, ngày làm việc 5. Dev A 3h: khóa contract theo stack qua CR-API-01, kiểm tra dependency và source/build; Dev B 3h: hoàn thiện FSM/safety spike và kiểm tra license AST-01–05 từ file thật hoặc giữ fallback. Đầu ra A: TDD API cụ thể, README smoke, kết quả TC-28 phần architecture; B: bảng rủi ro bot/input và asset manifest/TC-26 bước đầu. Test TC-12–15 trên spike, chưa thay test tích hợp M3. Quỹ 1h/người: gate M1 và review chéo. Nếu không có bàn phím, ghi hardware chưa xác minh và lịch M4 phải có thiết bị. Gate M1: đủ stack/API, spike đường thoát/no-path/chain, lựa chọn asset khả dụng, không blocking nội bộ chưa xử lý; hiện Not assessed.

#### M2 và các block tuần hai

B04 — ngày 8–9, ngày làm việc 6–7. Dev A 6h: khởi tạo grid/Actor theo FR-08, state machine và snapshot/start; bàn giao world chạy countdown. Dev B 6h: Setup hợp lệ, input hai người và pause/focus UI dùng schema đã khóa; bàn giao vòng chuyển màn đầu. Đầu vào B03/M1 và mock; blocking StartRound/ReadSnapshot của A trước cuối ngày 8. Test TC-01/02/09/10/11/16. Nghiệm thu: hai người vào cùng map, đi và pause/resume đúng KB-01; không phụ thuộc sprite cuối. Quỹ 2h/người integration/review.

B05 — ngày 10–11, ngày làm việc 8–9. Dev A 6h: đặt/quota/fuse/blast/chain, lỗi map và damage; bàn giao fixture TC-03–06/27. Dev B 6h: hiển thị bom/lửa bằng fallback, trạng thái slot và lý do từ chối; kiểm tra hình khớp ô. Đầu vào B04, CFG-01 và batch contract; B dùng event stub trong khi A hoàn thiện blast. Nghiệm thu: timer/chain/range biên đúng unit expected, Actor có thể tự chết; không có kết luận safety AI production ở mốc này. Quỹ 2h/người; mã FR-02/03/04/08/10/12.

B06 — ngày 12, ngày làm việc 10. Dev A 3h: chốt thắng/hòa/timeout/reset và chạy TC-04–08/25; bàn giao core loop hai người. Dev B 3h: Results, replay và xác nhận thoát/pause; chạy TC-03/09/11, review combat. Quỹ 1h/người review A↔B và regression. Gate M2: hiệp hai người từ Setup tới Results/replay, chain/đồng thời/pause đạt; bug Blocker/Critical của mốc phải đóng. Input người và core là dependency chặn M3; hiện Not assessed.

#### M3 và các block tuần ba

B07 — ngày 15–16, ngày làm việc 11–12. Dev A 6h: tích hợp cấu hình slot, query/forecast adapter và kiểm tra bot cũng chịu damage; bàn giao fixture full game một/hai bot. Dev B 6h: FSM/BFS/temporal search từ spike, validate trước đặt và replan; bàn giao bot production tối thiểu cùng witness log. Đầu vào M2 và hợp đồng danger; blocking world query có từ B04, forecast batch tương thích cần đầu ngày 15. Test TC-01/07/11/12; mã FR-01/05/09/10/11. Nghiệm thu: tất cả cấu hình vào chơi được, bot không bypass quota/sát thương; quỹ 2h/người.

B08 — ngày 17–18, ngày làm việc 13–14. Dev A 6h: đối chiếu forecast/combat với oracle, ca không đường/chain/biên và event lifecycle; bàn giao kết quả TC-12–15/28 phần logic. Dev B 6h: HUD/camera, AST-01–05 hoặc fallback có nguồn, SFX/mute/Credits và chuỗi Việt; bàn giao bản hình/âm đại diện cùng manifest. Đầu vào B07 và license đã kiểm tra B03. Test TC-13/14/15/18/19/21/26. Nghiệm thu: AI từ chối ứng viên không chứng minh được thoát, chữ/nhãn đọc được, không asset không rõ quyền. Quỹ 2h/người.

B09 — ngày 19, ngày làm việc 15. Dev A 3h: build Alpha, kiểm tra reset/event và trace FR→TC; Dev B 3h: chạy toàn cấu hình, chơi thử TC-20/21 nếu có người đồng ý và ghi bug/known issues. Cross-review TC-06/07/08/14/28. Đầu vào B07/B08; deliverable A là Alpha hash và report, B là input/AI/UI/asset checklist có actual. Quỹ 1h/người gate M3. Gate: toàn Must feature có trên Alpha và test chức năng mốc đạt, không lỗi chặn; FR-14–16 vẫn Deferred nếu không có năng lực bổ sung. Hiện Not assessed.

#### M4 và các block tuần bốn

B10 — ngày 22–23, ngày làm việc 16–17. Feature freeze: chỉ sửa bug đã ghi và kiểm tra chất lượng. Dev A 6h: performance fixture, lỗi dữ liệu, regression combat và đóng lỗi A; bàn giao profiler log/TC-15/18/25/27. Dev B 6h: TC-09/16/17/19/21 trên bàn phím/máy tham chiếu, sửa lỗi B và ghi exact model/tổ hợp. Đầu vào Alpha; External bàn phím vật lý phải có tại ngày 22. Quỹ 2h/người review và regression các bản sửa. Không tạo tính năng mới.

B11 — ngày 24–25, ngày làm việc 18–19. Dev A 6h: RC từ revision sạch, cold start/soak/offline TC-01/18/22/24; Dev B 6h: hardware retest TC-17, playtest TC-20 và license TC-26, hoàn thiện README/known issues. Đầu vào bản sửa B10; deadline license/thiết bị trước hết ngày 24. Nghiệm thu: evidence gắn RC hash, đủ cấu hình, không phụ thuộc IDE/mạng. Quỹ 2h/người cross-review và sửa/regression cuối.

B12 — ngày 26, ngày làm việc 20. Dev A 3h: smoke/replay/build tái lập, TC-08/11/22/24/27/28 và gói nộp; Dev B 3h: kiểm tra chéo gói sạch, Credits/báo cáo/test actual/KB-01, TC-26/28. Quỹ 1h/người review RC và gate M4. Deliverable A: source revision + binary hash + hướng dẫn build; B: test report + asset/license + known issues; cùng ký checklist. Gate M4 Pass chỉ khi toàn Must đạt trên gói nộp, không Blocker/Critical, input hardware tham chiếu đã kiểm tra. Nếu thiếu thiết bị hoặc test bắt buộc chưa chạy thì Blocked; không tuyên bố release-ready. Ngày 27–28 không được coi là 2 ngày công sửa bù mặc định.

#### Dependency map và stub

| Dependency | Loại và deadline | Owner bàn giao và giảm chờ |
| --- | --- | --- |
| Đề bài + TR-01 → CR-API-01/B04 | External/Blocking; hết ngày 2 và API ngày 5 | Dev A xác nhận với đầu vào thật; nếu chưa có thì gate M1 Blocked, tài liệu logic vẫn làm tiếp |
| B02 Contracts → input/core/AI | Blocking; giữa ngày 3 | Dev A bàn giao TileCoord/InputFrame/Snapshot/Result; Dev B dùng fixture mock đã thống nhất |
| B04 grid snapshot → B05/B07 | Blocking; hết ngày 8 | Dev A giao query read-only và map validate; Dev B trình bày từ snapshot stub |
| B05/B06 blast rules → B07/B08 forecast | Blocking; hết ngày 12 | Dev A giao batch oracle và fixtures; Dev B spike trên dữ liệu trước M2 |
| AST/license → mỹ thuật/SFX/RC | External; ngày 5/18/24 | Dev B chọn fallback tự tạo nếu gói không phù hợp; không chặn core bằng art cuối |
| Bàn phím và người thử → TC-17/20 | External; thiết bị ngày 22, người thử trước ngày 24 | Dev B sắp lịch sớm; không giả người thử hay kết quả khi vắng |
| Art cuối và nhạc → core | Non-blocking | Core dùng hình học; nhạc Deferred; không đưa vào critical path |

Đường găng là stack/hợp đồng → core input/combat → bot tích hợp → regression/hardware → RC. Không có import cycle trong kiến trúc đề xuất; điều này còn phải kiểm tra trên code bằng TC-28. Mỗi gate ghi lỗi/rủi ro còn mở kèm quyết định tiếp tục, hoãn hoặc yêu cầu đổi phạm vi; bảng lịch chưa phải bằng chứng công việc đã làm.

### 17.12 Risk Register và xử lý trễ

| Rủi ro và trigger | Khả năng tác động owner | Giảm thiểu fallback và quyết định |
| --- | --- | --- |
| RISK-01 chưa chốt stack/rubric hết B01 | Chưa ước lượng xác suất; tác động cao; Dev A | Xin đầu vào thật, build smoke sớm; chưa có thì contract chỉ logic và M1 Blocked; không đổi stack tự ý; ảnh hưởng FR-13/toàn lịch |
| RISK-02 giờ khả dụng <20h/người/tuần hoặc actual vượt block >2h | Trung bình theo nhận định, chưa thống kê; cao; cả hai | Ghi actual hằng ngày; giữ 25% quỹ; bỏ Should/Could; thiếu Must thì cần duyệt lịch/phạm vi mới |
| RISK-03 thiếu/mất tổ hợp input TC-17 | Chưa biết vì thiếu model; cao; Dev B | Spike B02; sửa KB-01 và retest trước baseline hoặc chọn bàn phím tham chiếu khác có thật; không bỏ hai người; M4 chặn nếu chưa kiểm tra |
| RISK-04 forecast khác combat hoặc bot không có đường | Trung bình nhận định; cao; Dev B, A review | Fixture độc lập, giới hạn state và từ chối đặt khi thiếu witness; FSM đơn giản; không bỏ bot bắt buộc; TC-12–15 |
| RISK-05 license/archive/animation không phù hợp | Trung bình nhận định; vừa; Dev B | Kiểm B03, dùng hình học/tài nguyên tự tạo có nguồn; TC-26; không tự gán giấy phép |
| RISK-06 chain/damage sai thứ tự hoặc replay giữ listener | Trung bình nhận định; cao; Dev A | Batch snapshot, eventId/roundId, test đảo thứ tự/20 replay; TC-06/08/25/28; không phát hành lỗi critical |
| RISK-07 p95/khởi động không đạt | Chưa biết trước profiling; vừa/cao; Dev A | Đo B10; giảm VFX trang trí/voice trước, không cắt logic; Object Pool chỉ khi profile có căn cứ; TC-18/22 |
| RISK-08 thiếu máy sạch/người thử/thiết bị ngày 22–24 | Chưa biết; cao; Dev B | Xác nhận sớm; ghi giới hạn và Blocked test liên quan; không dùng automation để chứng minh rollover vật lý |

Các nhãn khả năng trên là nhận định lập kế hoạch, không phải tần suất đo. Protocol khi trễ: ghi nguyên nhân và bằng chứng actual → cập nhật đường găng/Must → bỏ Could rồi Should đã bật → owner đưa fallback, FR/TC bị ảnh hưởng và số giờ → reviewer đánh giá, người có quyền duyệt quyết định thay Must/lịch. Giữ test bắt buộc và regression; không lấy kết quả chưa chạy thay bằng Pass. Nếu đội không thể bảo toàn Must trong năng lực thật, báo gate không đạt và xin quyết định dự án, không tự tuyên bố khả thi.

### 17.13 Change log và điểm chưa thể xác minh

Change log phản ánh thay đổi từ mẫu giảng dạy sang báo cáo dự án, không phải diff với một báo cáo Alche-Boom cũ chưa được cung cấp.

| ID | Nội dung đã thay hoặc bổ sung | Lý do và mức ảnh hưởng |
| --- | --- | --- |
| CHG-01 | Thay nội dung Lantern Keepers bằng Arena Alche-Boom ở 0–16 | Tránh giữ cơ chế đèn/câu đố không liên quan; ảnh hưởng toàn tài liệu |
| CHG-02 | Bảo toàn 2 người cùng phím + tối đa 2 bot, thêm KB-01 | Ràng buộc master prompt; ảnh hưởng input/TC-16/17 |
| CHG-03 | Chốt bom/chain/damage/reset/timeout cùng CFG-01 | Quy tắc có thể quan sát và tái hiện; ảnh hưởng core và AI |
| CHG-04 | Chọn một MVP, hoãn scope lớn và pattern không cần | Năng lực 2 dev/4 tuần; ảnh hưởng nội dung và estimate |
| CHG-05 | TDD logic, FR/NFR/TC, asset register, kế hoạch/gate và audit | Đủ truy vết thực thi; không giả có code/test đã chạy |
| CHG-06 | Chuẩn hóa công thức A* và kiểm tra Dijkstra độc lập | Tách tính đúng mô hình chi phí khỏi safety động; không dùng A* trong MVP |

| Điểm chưa xác minh | Đầu vào cần và người xử lý | Tác động bước đóng |
| --- | --- | --- |
| UNV-01 báo cáo cũ/rubric/slide | File do nhóm/giảng viên cung cấp; Dev A | Đối chiếu yêu cầu bắt buộc, sửa FR và scope trước M1; chưa đánh giá được tuân thủ môn học đầy đủ |
| UNV-02 engine/runtime/code/toolchain | Repository và version thật; Dev A/B | Khóa TR-01, CR-API-01 với chữ ký API cụ thể và build smoke; chưa có code để review |
| UNV-03 kỹ năng/giờ nhóm/ngày bắt đầu | Lịch và năng lực thực của A/B | Cập nhật 160h và critical path, không tự coi 28 ngày đều làm |
| UNV-04 bàn phím/máy tham chiếu | Model/layout/CPU/GPU/RAM/OS; Dev B | Chạy TC-17,18,19,22,24 và ghi giới hạn hardware |
| UNV-05 archive asset và quyền nội bộ | File/hash/license, thỏa thuận AST-03/06; Dev B | TC-26; trang nguồn không đủ chứng minh file thật sạch/phù hợp |
| UNV-06 prototype và toàn test game | Build/hash/log/screenshot hoặc report thật; cả hai | Chạy TC, không suy Pass từ GDD; xác định hiệu năng/độ vui/safety thực tế |
| UNV-07 duyệt thông số và người duyệt | Quyết định CFG-01, NFR, KB-01, lịch; nhóm/giảng viên theo quyền thực | Chuyển thiết kế Đề xuất sang Đã duyệt bằng bản ghi có ngày/người |
| UNV-08 quyền sở hữu và phạm vi phân phối | Quy định trường/thỏa thuận nhóm; Dev A | Xác nhận trước gói nộp/phát hành; không tự gán license toàn dự án |

### 17.14 Build run release và bàn giao

Chưa có lệnh build/run cụ thể hợp lệ vì TR-01 chưa được xác nhận; không đưa một lệnh của engine đoán trước vào hướng dẫn. Checklist dưới đây là quy trình phải hiện thực thành README có thể chạy lại tại B01/B12.

1. Ghi engine/phiên bản/ngôn ngữ/SDK/OS/kiến trúc target, nguồn dependency và cách cài phù hợp rubric. Clone/checkout revision được review; ghi hash.
2. Dùng lệnh hoặc thao tác build chính thức của stack đã chốt; ghi nguyên văn lệnh, tham số, exit code và đường dẫn executable. Build ở thư mục sạch; không dùng binary cũ lẫn vào kết quả.
3. Validate MAP-01/CFG-01/KB-01 và manifest AST; chạy test tự động thực có và ghi log. Chưa có test runner thì chưa được ghi tự động Pass.
4. Đóng gói executable, data/runtime cần thiết theo engine, README Việt, Credits/license, known issues và test report. Tạo hash gói. Không đưa debug fixture/menu hoặc secret vào gói.
5. Giải nén ở máy tham chiếu không IDE, thư mục có dấu/khoảng trắng, ngắt mạng; mở executable, kiểm tra MainMenu/Trợ giúp/Credits rồi cả 5 cấu hình ở 1.6 theo TC-24.
6. Thử pause/focus, kết quả thắng/hòa, replay và thoát; ghi model bàn phím cùng actual TC-17. Đối chiếu test report với đúng hash vừa thử.
7. Reviewer khác tác giả xác nhận DoD và gate M4. Không có Blocker/Critical; lỗi nhẹ cần người chấp thuận, workaround và kế hoạch. Nếu thiếu test bắt buộc, giữ trạng thái chưa đủ điều kiện phát hành.

Hạn chế đã biết của phạm vi: một bản đồ, một loại bom, không lưu hiệp, không đổi phím, không online, bot không dự đoán bom tương lai và chưa bảo đảm trên mọi bàn phím. Không có build/game test thực tế kèm tài liệu ở thời điểm viết. Bằng chứng đã có chỉ gồm kiểm kê nguồn, kiểm tra công thức mô hình độc lập và kiểm tra cấu trúc/bố cục tài liệu.

### 17.15 Tài liệu tham khảo đã kiểm tra

Các nguồn web dưới đây đã mở ngày 23/10/2026. Nguồn tham khảo hỗ trợ đúng phạm vi mô tả, không được xem là asset đã tải hoặc bằng chứng triển khai. Hai tài liệu địa phương là đầu vào do người dùng cung cấp; không gán tác giả ngoài thông tin file.

S-00a. `References/06.0c. GDD_Mau_Thong_Nhat_Tieng_Viet.docx`. Mẫu GDD tiếng Việt thống nhất, ngày/phiên bản xuất bản không xác nhận ngoài nội dung file. Dùng cấu trúc 0–17 và nguyên tắc tách gameplay/TDD. SHA-256: 5E1B4B7F34B026D0DD0BE33987510383FC30EC5C46C6E8246DB33BC806701DCA.

S-00b. `References/Alche-Boom_Master_Prompt_v2.md`. Master Prompt v2.0, người cung cấp chưa ghi tác giả riêng. Nguồn ràng buộc PC/offline/2 developer/4 tuần/input/bot và audit. SHA-256: B7B99B94CC7F8BB57B257C1B69DAB2A65567D20AAF1D07644558ACEC9FAAF500.

S-01. Peter E. Hart, Nils J. Nilsson, Bertram Raphael (1968). A Formal Basis for the Heuristic Determination of Minimum Cost Paths. IEEE Transactions on Systems Science and Cybernetics, 4(2), 100–107. DOI: 10.1109/TSSC.1968.300136. Bản bài gốc truy cập: https://www.cs.auckland.ac.nz/courses/compsci709s2c/resources/Mike.d/astarNilsson.pdf. Hỗ trợ nền tảng heuristic graph search; ví dụ/penalty của dự án là suy luận riêng trong giả định ở 17.8.

S-02. Amit Patel (2014, trang ghi cập nhật tới 2023). Introduction to the A* Algorithm. Red Blob Games. https://www.redblobgames.com/pathfinding/a-star/introduction.html. Nguồn của chính tác giả minh họa BFS/Dijkstra/A*, frontier, graph representation và cost; dùng cho khảo sát thuật toán, không lấy asset trên trang.

S-03a. Robert Nystrom (2014). Game Programming Patterns, chương State. Bản thảo nguồn của tác giả: https://raw.githubusercontent.com/munificent/game-programming-patterns/master/book/state.markdown. Dùng khái niệm FSM và đánh giá mức cần thiết của State; không sao chép code triển khai.

S-03b. Robert Nystrom (2014). Game Programming Patterns, chương Observer. https://raw.githubusercontent.com/munificent/game-programming-patterns/master/book/observer.markdown. Dùng nguyên tắc tách nguồn sự kiện khỏi bên quan sát và cân nhắc chi phí coupling.

S-03c. Robert Nystrom (2014). Game Programming Patterns, chương Command. https://raw.githubusercontent.com/munificent/game-programming-patterns/master/book/command.markdown. Nguồn của tác giả về biểu diễn yêu cầu và dùng chung điểm vào Actor cho input/AI; triển khai value command là lựa chọn tối giản của dự án.

S-04. Microsoft Applied Sciences (không ghi năm trên trang). Keyboard Ghosting Interactive Demonstration. https://www.microsoft.com/applied-sciences/projects/anti-ghosting-demo. Hỗ trợ cách thử tổ hợp và giới hạn suy rộng kết quả; chưa trực tiếp chạy demo hoặc nhấn phím phần cứng trong công việc soạn báo cáo.

S-05. Kenney (2022, phiên bản 1.0 công bố). Tiny Dungeon. https://kenney.nl/assets/tiny-dungeon. Trang nguồn công bố 16×16, 130 file, CC0; chưa kiểm tra archive hoặc animation. Liên quan AST-01/02.

S-06. Kenney (2012, phiên bản 1.0 công bố). Digital Audio. https://kenney.nl/assets/digital-audio. Trang nguồn công bố 60 file và CC0; định dạng/sample rate thực chưa kiểm tra. Liên quan AST-04.

S-07. The Noto Project Authors (copyright 2022). Noto Sans OFL.txt, SIL Open Font License 1.1 (26/02/2007). https://raw.githubusercontent.com/google/fonts/main/ofl/notosans/OFL.txt. Dùng điều kiện đóng gói font AST-05; chưa khóa version/font binary.

S-08. Creative Commons (không ghi ngày trên trang đã đọc). CC0 1.0 Universal, bản tóm tắt quyền kèm liên kết legal code. https://creativecommons.org/publicdomain/zero/1.0/. Phạm vi sử dụng cho license công bố của S-05/06; không xác nhận nguồn gốc mọi file trước khi tải.

### 17.16 Double Check trước bàn giao

Kết quả dưới đây đánh giá tài liệu và phân biệt việc còn cần kiểm chứng trong sản phẩm. Pass tài liệu không phải Pass game. Mỗi mục dẫn bằng chứng cụ thể; những phần thiếu đầu vào/test thực được giữ Not verified.

| Check ID | Kết quả và bằng chứng | Hành động còn lại |
| --- | --- | --- |
| DC-01 ranh giới PC/offline/keyboard | Pass tài liệu: 1.3/1.6/11/FR-01/13 | Xác minh build TC-01/24; không thêm LAN/gamepad/bốn người thật |
| DC-02 phím chuẩn duy nhất | Pass tài liệu: KB-01 9.3; FR-02/11; InputFrame và TC-16/17 cùng tham chiếu | Đối chiếu code sau TR-01; TC chưa chạy |
| DC-03 ghosting | Not verified phần cứng: 9.3, TC-17, UNV-04 | Chọn model và thử tổ hợp thật; không kết luận từ vị trí WASD/Arrow |
| DC-04 MoSCoW và năng lực | Pass tính toán kế hoạch: 14.1, 17.11; 120+40=160h, 25% mỗi tuần | Xác nhận giờ/kỹ năng và actual qua UNV-03 |
| DC-05 FR đủ trường và roadmap | Pass cấu trúc: FR-01–16 tại 17.3, TC và B; FR tùy chọn Deferred ngoài 160h | Review nội dung với rubric và triển khai thật |
| DC-06 NFR/TC hai chiều | Pass cấu trúc: NFR-01–05/TC-01–28 có liên kết, actual/status/evidence | Duyệt ngưỡng và chạy test trên môi trường được ghi |
| DC-07 tài nguyên MVP | Not verified file: AST-01–05 có nguồn/license hoặc nhãn chưa xác minh ở 17.10 | Tải/kiểm/hash/archive/quyền tự tạo, chạy TC-26 |
| DC-08 patterns | Pass tài liệu: 17.9 có lựa chọn, chi phí, trách nhiệm và TC | Xác minh lợi ích trên code, không thêm pattern ngoài nhu cầu |
| DC-09 API và dependency | Not verified: 17.6/12.7/UNV-02 chỉ là contract logic | Khóa stack/chữ ký thật, CR-API-01, TC-28; gate M1 chưa đạt |
| DC-10 cân bằng effort | Pass số học estimate: A=80h, B=80h tại 17.11, không suy từ số task | Actual chưa có, có thể phải phân bổ lại |
| DC-11 quỹ từng tuần | Pass kế hoạch: 5h/người/tuần, 25% mỗi tuần | Ghi giờ thật; không dùng cho FR-14–16 |
| DC-12 milestone và review | Pass đặc tả: B01–12, bốn gate có output A/B và cross-review | M1–4 Not assessed, cần build/test/evidence thật |
| DC-13 A* chi phí và heuristic | Pass mô hình nhỏ: 17.8 và Verification.json, A*/Dijkstra=6, trực tiếp=8 | Không dùng kết quả này làm test game hoặc an toàn động |
| DC-14 safety động | Not verified implementation: 17.7 và TC-12–15 có timing/chain/đường/vật cản | Spike và test engine thật; so forecast với oracle |
| DC-15 tính trung thực test | Pass báo cáo: TC hiện Not tested, game chưa có; kiểm toán mô hình tách riêng | Khi chạy ghi actual, log, hash và defect |
| DC-16 nguồn và license | Pass truy cập nguồn đã liệt kê 17.15; Not verified binary/archive | Kiểm license file thực, bản quyền tự tạo và Credits trước RC |
| DC-17 thống nhất với code và rubric | Not verified: UNV-01/02/06, chưa có code/rubric/build | Cập nhật FR/TDD/TC/lịch theo bằng chứng; liệt kê mọi mâu thuẫn mới |
