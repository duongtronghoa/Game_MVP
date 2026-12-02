---
name: alche-bot-safety
description: "Thiết kế hoặc kiểm chứng pathfinding, dự báo nổ và đường thoát bom của bot Alche-Boom, gồm A* khi được yêu cầu khảo sát. Dùng cho timing, chain reaction, witness thoát và lỗi AI; không dùng cho roadmap hoặc QA tổng quát."
---

# Kiểm tra đường thoát bom của bot

Đường dẫn mô tả tính từ root repo. Đọc [GDD](../../../References/Alche-Boom_GDD_v1.0.md)
§4, §17.6–17.8 và TC-12–15, [master prompt](../../../References/Alche-Boom_Master_Prompt_v2.md)
§1.2–1.3, [constitution](../../../.specify/memory/constitution.md), config/contracts
và implementation hiện có. Xác định nguồn nào là đề xuất, nguồn nào đã xác nhận.

GDD đề xuất FSM + BFS không trọng số cho đường đi thông thường; safety dùng tìm
kiếm trạng thái có thời gian. A* chỉ được khảo sát ngoài MVP. Không tự thay lựa
chọn này bằng A*, Influence Map hoặc Behavior Tree; ghi lý do/effort nếu đề xuất đổi.

## Dự báo và tìm witness

1. Xác định pose thực, đang ở tâm hay giữa bước; tốc độ, kích thước ô, va chạm,
   quyền rẽ, swept occupancy, timestep và độ trễ điều khiển. Dùng CFG hiện hành;
   không hardcode thông số đề xuất của GDD thành quy tắc phổ quát.
2. Mô phỏng snapshot riêng có bom giả định, fuse còn lại, lửa hiện có và vật cản.
   Forecast phải cùng luật batch/chain/phá thùng với combat: deadline sớm do chain,
   vật cản được phá ở thời điểm khác nhau và hợp khoảng nguy hiểm theo ô đều có tác động.
   Không sửa world thật trong phép thử.
3. Tìm đường theo state tương đương `(x, y, t, quyền rời bom)`, kể cả wait nếu cần.
   Giữa bước phải xử lý phần đường còn lại; không dịch tức thời về tâm. Kiểm tra
   cả đoạn đi và đoạn chờ trên các ô nhân vật chiếm, khoảng lửa `[start,end)` và
   thời điểm arrival. Chủ có thể rời bom mới đặt nhưng không tự nhận quyền tái vào.
4. Tính reaction/input delay, frame/timestep và margin bằng đơn vị rõ ràng. Nếu
   đã mở rộng danger intervals bằng margin thì không cộng lại margin vào cùng
   phép kiểm. `T_escape + T_margin < T_available` chỉ là kiểm tra deadline sơ bộ;
   vẫn phải xác minh từng cạnh và trạng thái đích qua horizon liên quan.
5. Với move/wait có thời lượng khác nhau, dùng ưu tiên thời điểm đến hoặc biểu
   diễn từng tick có trạng thái chuyển động đầy đủ; FIFO BFS trên cạnh không đều
   không chứng minh đường nhanh nhất. Chặn horizon/state expansions theo map,
   số bom và config thật; không lặp vô hạn khi vô nghiệm.
6. Trả witness gồm route, tick rời/đến, khoảng chờ, config/snapshot revision và
   giả định. Không tìm được witness hoặc hết budget thì từ chối đặt bom. Trạng
   thái đã vô nghiệm có thể khiến bot chết; không hứa cứu được mọi tình huống.
7. Revalidate lệnh đặt ở simulation và bỏ witness cũ khi bom/vật cản/config thay
   đổi. Bom tương lai của đối thủ chưa xuất hiện không nằm trong chứng minh;
   kết luận chỉ đúng dưới snapshot, mô hình và horizon đã ghi.

## Khi khảo sát A* có danger penalty

Định nghĩa `c(u,v) = c_step(u,v) + alpha * D(v)`, `g(start)=0`, relax bằng chi phí
cạnh tích lũy, `f(v)=g(v)+h(v)`. Ghi miền D không âm, scale/đơn vị alpha không âm,
quy ước không thu penalty tại start, ô cấm và chính sách snapshot/revision. Không
cộng danger thêm lần nữa vào f sau khi nó đã nằm trong g.

Manhattan nhân c_min dùng khi lưới chỉ bốn hướng, không teleport/chéo, mọi cạnh có
chi phí nền ít nhất c_min dương. Giải thích admissible/consistent theo giả định;
đổi luật phải chứng minh lại. Heuristic không consistent cần chính sách reopen
phù hợp trước kết luận tối ưu. Tối ưu chi phí tĩnh không chứng minh an toàn động.

## Kiểm chứng và đầu ra

Gắn FR/TC, mô hình/giả định, witness hoặc lý do từ chối, giới hạn và cách tái kiểm.
Dùng fixture nhỏ, số cụ thể và oracle độc lập: expected blast không chỉ gọi lại
helper đang kiểm tra; A* đối chiếu Dijkstra/liệt kê đường phù hợp. Bao phủ bị vây,
đường chặn, chain deadline, mép lửa, đổi tốc độ/timestep/render, replan và đặt lặp.
JSON Verification trong References chỉ lưu kết quả mô hình được báo cáo trước đó;
không gọi nó là test game hoặc kết quả tái chạy ở phiên hiện tại. Chưa có engine
thì có thể kiểm chứng mô hình theo nhiệm vụ, chưa thể kết luận implementation an toàn.
