# Kết quả kiểm tra setup — 2026-10-23

Môi trường: Windows, Windows PowerShell 5.1, uv 0.11.7, Python 3.11.9 qua uv,
Spec Kit 1.2.3 tại commit `5ea8b1cf0a38699340a38e00d02770308997d8c0`.
Các kết quả sau chỉ dành cho tooling/cấu hình, chưa xác minh game.

| Check | Thực hiện | Kết quả quan sát |
|-------|-----------|------------------|
| CLI version | `powershell -NoProfile -ExecutionPolicy Bypass -File tools/speckit.ps1 --version` | Exit 0, `specify 1.2.3` |
| Công cụ | `.\tools\speckit.ps1 check` | Exit 0, Codex CLI available, Specify CLI ready |
| Template resolution | Gọi `resolve-template.ps1 <name> -Json` cho spec-template, plan-template, tasks-template; so sánh với file override bằng nội dung UTF-8 | Cả ba khớp override, chạy trên Windows PowerShell |
| Workflow install | `tools/speckit.ps1 workflow add --dev docs/workflows/alche-boom.yml` | Exit 0, installed `alche-boom` v0.1.0 |
| Workflow discovery | `workflow info alche-boom` và `workflow list` qua wrapper | Exit 0; hai input bắt buộc, chín step, ba review gate |
| Workflow source | So sánh byte nguồn `docs/workflows/alche-boom.yml` và bản cài `.specify/workflows/alche-boom/workflow.yml`; parse YAML và kiểm tra ID step | Nguồn/bản cài khớp, ID step không trùng |
| Upstream skills | Parse YAML frontmatter; so tên folder/name, description; SHA-256 theo `.specify/integrations/codex.manifest.json` | Mười skill có metadata hợp lệ và hash khớp bản upstream |
| Dry-run tạo feature | `create-new-feature.ps1 -DryRun -Json -ShortName bootstrap-check 'Tooling smoke check'` | JSON có DRY_RUN true; không tạo `specs/` hoặc `.specify/feature.json` |
| Wrapper error handling | Gọi command không tồn tại `not-a-command` | CLI trả exit 2, wrapper truyền đúng exit 2; đây là negative check chủ động |
| Nội dung và liên kết | Parse link cục bộ/fence trong README, workflow guide, prompt; kiểm tra Git whitespace | Link có đích, fence cân bằng; `git diff --check` không phát hiện lỗi nội dung tracked |
| Bảo toàn References | So SHA-256 file master prompt trước/sau setup | Không đổi: `B7B99B94CC7F8BB57B257C1B69DAB2A65567D20AAF1D07644558ACEC9FAAF500` |

Không chạy `workflow run`, `codex exec`, game build, test gameplay, benchmark,
hardware input test hoặc kiểm tra cross-review của Dev A/B. Runtime end-to-end
của automation vẫn **Not tested**; kiểm tra YAML/discovery không thay việc đó.

Tại lần setup 2026-10-23 chưa tạo `AGENTS.md` hoặc các skill `alche-*`: đầu ra cho
phần đó là prompt tại `docs/prompts/SETUP-AGENTS-SKILLS.md`. Mười skill khi ấy là
skill `speckit-*` do CLI chính thức tạo. Kết quả thực thi prompt nằm ở phần dưới.

Chưa có mã nguồn game, asset tích hợp hoặc quyết định engine/MVP để xác minh các
phần đó. Constitution là **draft 0.1.0**, không thể hiện nhóm đã phê duyệt stack hay
scope chi tiết. Không commit, tạo nhánh, push hoặc thay cấu hình Codex toàn cục.

## Thực thi prompt AGENTS và skills ngày 2026-10-27

Đã tạo [AGENTS.md](../AGENTS.md) và sáu skill tại `.agents/skills/`:
`alche-scope`, `alche-gameplay-contracts`, `alche-bot-safety`, `alche-qa`,
`alche-assets`, `alche-report`. Mỗi skill chỉ cần SKILL.md, có name/description và
trigger riêng; không thêm runtime dependency, thư mục rỗng hoặc thiết lập tắt
implicit invocation. Chỉ đọc skill phù hợp theo bảng trong AGENTS.md, gọi trực
tiếp trong chat bằng `$alche-scope`, `$alche-qa` hoặc tên skill tương ứng.

Đã cập nhật README, workflow guide và trạng thái prompt để trỏ tới cấu hình mới.
Spec template override hiện tham chiếu KB-01 trong GDD, không sinh bảng phím thứ
hai. Constitution và workflow YAML giữ nguyên; các nguyên tắc chưa được ratify
không bị chuyển thành quyết định đã duyệt.

### Nguồn đã đọc và giới hạn kiểm kê

- `References/Alche-Boom_Master_Prompt_v2.md`: ràng buộc và yêu cầu thẩm định.
- `References/Alche-Boom_GDD_v1.0.md`: toàn bộ thiết kế đề xuất, KB-01/CFG-01,
  FR/NFR/TC, contracts logic, mô hình bot, kế hoạch và danh sách chưa xác minh.
- `References/Alche-Boom_GDD_v1.0.docx`: trích xuất text OOXML, đối chiếu với
  Markdown; các phần ngoài text tương ứng là bìa/mục lục. Không kiểm layout/render.
- `References/06.0c. GDD_Mau_Thong_Nhat_Tieng_Viet.docx`: nội dung mẫu/hướng dẫn
  và ví dụ Lantern Keepers được đọc qua text OOXML; ví dụ không trở thành yêu cầu game.
- `References/Alche-Boom_Verification.json`: kiểm chứng mô hình/tài liệu được báo
  cáo trước đó; không tái chạy mô hình hoặc coi các số đó là test game trong lần này.
- Prompt setup, README, constitution, workflow guide/YAML, init-options, ba
  template override và các chỉ dẫn Spec Kit liên quan plan/tasks đã được đối chiếu.

Repo hiện đã có GDD v1.0; phần còn thiếu là engine/ngôn ngữ/toolchain và source
game/build; đề bài/rubric/slide KTPM; quyết định duyệt scope, KB-01/CFG-01/NFR,
ngày bắt đầu/giờ khả dụng; máy/bàn phím tham chiếu; asset archive/quyền tài nguyên
tự tạo và bằng chứng test game. Những phần này không chặn việc tạo cấu hình agent.

### Các kiểm tra đã thực thi

| Check | Cách thực hiện và bằng chứng | Kết quả |
|-------|-----------------------------|---------|
| Sáu skill | Chạy `skill-creator/scripts/quick_validate.py` trên từng thư mục `alche-*`, qua Python 3.11 với UTF-8 và PyYAML | Cả sáu exit 0, `Skill is valid!` |
| Định dạng/liên kết | Parse link Markdown cục bộ có giải mã khoảng trắng, kiểm UTF-8, fenced blocks, trailing whitespace và đích link trong AGENTS, sáu skill và docs | Đạt; mọi link cục bộ được kiểm có đích |
| Công cụ hiện tại | `.\tools\speckit.ps1 check` | Exit 0; Codex CLI available; Specify CLI ready |
| Template hiện tại | Gọi PowerShell `resolve-template.ps1` với spec-template, plan-template, tasks-template và so nội dung UTF-8 với override | Cả ba trả đúng override của dự án |
| Upstream | So SHA-256 mười `speckit-*` với manifest cài đặt | Khớp cả mười, không sửa skill chính thức |
| Phạm vi sửa file | So hash toàn bộ file trước/sau nhiệm vụ | Không xóa file; năm References và constitution không đổi; workflow nguồn/bản cài khớp và không đổi |
| Whitespace Git | `git diff --check` cùng kiểm tra file mới bằng nội dung | Không phát hiện lỗi whitespace |
| Giới hạn thực thi | Kiểm repo không có `specs/` hoặc `.specify/feature.json` mới; không gọi workflow run/implement/converge | Chỉ tạo cấu hình và cập nhật docs; chưa chọn engine hoặc triển khai game |

Rà soát nội dung cũng đối chiếu trigger của sáu skill với nhiệm vụ tương ứng,
giữ trạng thái đề xuất của Arena/KB-01/CFG-01, A* khảo sát ngoài MVP, phân biệt
FSM/BFS với search theo thời gian, và tách evidence mô hình khỏi test game.
Validator tĩnh chỉ kiểm cấu trúc/name/frontmatter; chưa có kiểm thử hành vi bằng
agent độc lập hoặc phiên runtime mới, chưa xác minh UI discovery ở mọi client.
Nếu skill chưa hiện trong phiên đang mở, mở lại phiên tại root repo hoặc yêu cầu
agent đọc đúng SKILL.md. Không coi kiểm tra cấu hình này là build/test gameplay,
hardware input test hay review chéo Dev A/B.
