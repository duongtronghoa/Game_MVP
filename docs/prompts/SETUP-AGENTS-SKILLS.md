# Prompt thiết lập AGENTS.md và project skills cho Alche-Boom

Sao chép nội dung trong khối bên dưới vào phiên agent mở tại root repository.
Việc lưu prompt không tự thực thi nó. Prompt đã được thực thi ngày 2026-10-27:
`AGENTS.md` và sáu skill `alche-*` hiện đã có; có thể dùng lại để rà soát/cập nhật,
bảo toàn quyết định mới. Bộ `speckit-*` được Spec Kit quản lý riêng trong repo.

```text
Bạn đang làm việc trong repository game Alche-Boom. Hãy trực tiếp tạo hoặc cập
nhật AGENTS.md và bộ project skills cần thiết, rồi kiểm tra kết quả. Không dừng
ở việc đưa kế hoạch hoặc một prompt khác. Giữ phạm vi ở cấu hình làm việc, chưa
khởi tạo engine hay triển khai game trong nhiệm vụ này.

1. Khảo sát trước khi sửa
- Đọc toàn bộ References/, README.md, AGENTS.md nếu đã có, các SKILL.md liên quan,
  .specify/memory/constitution.md, docs/SPECKIT-WORKFLOW.md và các spec/code thật.
- Kiểm tra git status; bảo toàn nội dung người dùng và các thay đổi chưa commit.
- Ghi danh sách đã đọc/còn thiếu. Tài liệu master prompt là đầu vào thẩm định,
  chưa phải GDD hoàn chỉnh; ý tưởng được nhắc đến chưa đồng nghĩa đã chốt scope.
- Dùng skill-creator nếu có. Kiểm tra tài liệu Codex chính thức khi cần xác minh
  discovery/format. File chuẩn là AGENTS.md; project skills ở .agents/skills/.

2. Tạo AGENTS.md tại root
Viết ngắn gọn bằng tiếng Việt, gồm bối cảnh, nguồn yêu cầu, ràng buộc ổn định,
workflow, điều kiện hoàn thành, lệnh đã xác minh và bảng khi nào dùng skill nào.
Liên kết tài liệu chuẩn, tránh chép lại toàn bộ References hoặc constitution.

Giữ các ràng buộc:
- PC offline một máy, bàn phím; tối đa 2 người thật, có thể thêm 1–2 bots, tổng
  nhân vật không quá 4. P1 WASD, P2 Arrow Keys. Phân biệt các cấu hình 1 người
  + bots, 2 người, 2 người + 1 bot, 2 người + 2 bots.
- Một Keybinding Matrix duy nhất, phím hành động còn phải đánh giá. Không khẳng
  định layout bảo đảm không ghosting; tách application test và hardware test.
- Hai developer Dev A/Dev B, 4 tuần/28 ngày lịch; ghi ngày/giờ khả dụng. Giữ
  20–25% năng lực mỗi tuần cho review/tích hợp/sửa lỗi/regression.
- Một core loop MVP và MoSCoW; không tự đưa boss nhiều phase, roguelite, procedural
  generation hay AI phức tạp vào Must-have. Không tự chọn engine hoặc stack.
- ID FR/NFR/TR/AST/TC/RISK nhất quán; owner/reviewer, acceptance và evidence có
  thể truy vết. Test chưa chạy là Not tested, không ghi Pass hoặc bịa benchmark.
- Không giả định agent tự review hai lần là review chéo của hai developer.
- Cập nhật contract và đánh giá ảnh hưởng trước thay đổi interface chung; review
  bởi người còn lại trước merge. Tự tiếp tục công việc đã được ủy quyền; chỉ hỏi
  khi quyết định còn thiếu thực sự ảnh hưởng bước tiếp theo. Không xin lại quyền
  cho việc đọc, sửa tài liệu hoặc kiểm tra cục bộ đã nằm trong nhiệm vụ.
- Không tự commit/push/publish hoặc chạy cả workflow triển khai game chỉ vì đang
  setup. Không đưa đường dẫn cá nhân, secrets hoặc thiết lập global vào repo.

3. Tạo sáu skill có phạm vi rõ, tái sử dụng được
Tạo .agents/skills/<name>/SKILL.md cho:

- alche-scope: từ yêu cầu/tài liệu sang MoSCoW, MVP, FR/NFR, kế hoạch bốn tuần,
  effort và dependency cho Dev A/B. Dùng khi chốt/thay đổi scope hoặc roadmap;
  không lặp lại cơ chế tạo spec/plan/tasks đã có trong Spec Kit.
- alche-gameplay-contracts: mô hình grid/entity/input/bomb/explosion/GameState,
  module boundaries, file ownership, đơn vị, tọa độ, API contract và pattern
  decision matrix. Chỉ viết API/cây thư mục theo engine sau khi xác minh stack.
- alche-bot-safety: thiết kế/review bot và đường thoát bom. Nếu dùng A*, cộng
  danger penalty vào chi phí bước rồi tích lũy g; chọn heuristic theo luật di
  chuyển thật. Safety xét route, chuyển động/va chạm, fuse/blast/chain reaction,
  timestep, latency và margin; không chứng minh an toàn chỉ bằng distance/speed.
  Khi không chứng minh được đường thoát hợp lệ thì bot từ chối đặt bom. Có ví dụ
  nhỏ và oracle phù hợp khi kiểm chứng công thức/thuật toán.
- alche-qa: thiết kế/chạy kiểm tra logic, integration, input đồng thời và reset
  vòng chơi; ma trận FR/NFR→TC→kết quả/bằng chứng; regression và release readiness.
  Ghi môi trường, procedure, expected/actual, Pass/Fail/Blocked/Not tested. Test
  theo rủi ro; không tạo unit test chỉ để so khớp văn bản hoặc thay đổi nhỏ.
- alche-assets: Asset Register, nguồn/license/attribution, thử tương thích và
  Credits. Asset chưa kiểm tra là Proposed/Unverified; không tự gán MIT. Đọc
  điều khoản nguồn thật, ghi phần chưa xác minh và fallback phù hợp.
- alche-report: tổng hợp báo cáo KTPM tiếng Việt từ artifacts/code/evidence thật,
  đối chiếu References, kiểm tra truy vết, nguồn và các mâu thuẫn. Nêu phần chưa
  kiểm chứng; không dựng kết quả triển khai/kiểm thử hoặc báo cáo cũ không có.

Mỗi skill có YAML frontmatter name và description chính xác; description nêu
nhiệm vụ và trigger đủ phân biệt. Body có đầu vào, workflow vừa đủ, đầu ra và các
invariant đặc thù cần giữ. Skills phải đọc được độc lập với phiên chat này, dùng
đường dẫn tính từ root repo và đọc tài liệu theo nhu cầu. Giữ tự động discovery
mặc định; không ép load tất cả skill mỗi lượt. Chỉ thêm references/ hoặc scripts/
khi có lợi ích cụ thể, không tạo thư mục rỗng/scaffold TODO.

Không sửa/nhân bản skill speckit-* để thêm luật game. Chưa tạo unity/godot/unreal
skill khi engine chưa được xác nhận. Không phát sinh subagents hoặc tự bổ nhiệm
Dev A/Dev B cho agent nếu người dùng chưa yêu cầu làm việc nhiều agent.

4. Kết nối quy trình Spec Kit đã cài
- Kiểm tra .specify/init-options.json và skill đã có trước khi cài/chạy lại.
- Giữ constitution và overrides ở .specify/templates/overrides/ nhất quán với
  AGENTS.md. Bảo toàn quyết định đã xác nhận, ghi giả định còn mở.
- Trong Codex, dùng $speckit-constitution để cập nhật nguyên tắc khi cần;
  từng feature đi qua $speckit-specify → $speckit-clarify khi cần → $speckit-plan
  → $speckit-tasks → $speckit-analyze → $speckit-implement → $speckit-converge.
  Đây là lệnh trong chat, không phải lệnh PowerShell.
- Nhiệm vụ setup hiện tại không cấp quyền triển khai feature. Ghi câu lệnh gợi
  ý cho feature đầu tiên; chưa tự chạy implement/converge hoặc workflow run.
- Không tạo spec/plan/tasks giả như đã có quyết định MVP/stack. Tiếp tục phần
  tài liệu độc lập, ghi quyết định còn thiếu thay vì tự chốt.

5. Kiểm tra và bàn giao
- Kiểm tra frontmatter/name/description, liên kết, xung đột trigger, invariants
  và tính nhất quán giữa AGENTS.md, skills, constitution, templates.
- Chạy quick_validate.py của skill-creator nếu có; nói rõ giới hạn kiểm tra.
- Kiểm tra .\tools\speckit.ps1 check và template resolver trên môi trường hiện tại.
  Không đánh dấu game build/test Pass khi chưa có project engine.
- Báo file đã tạo/sửa, cách gọi từng skill, kiểm tra đã chạy và quyết định còn
  thiếu. Nếu skill chưa hiện ở phiên đang mở, hướng dẫn mở lại phiên.
```
