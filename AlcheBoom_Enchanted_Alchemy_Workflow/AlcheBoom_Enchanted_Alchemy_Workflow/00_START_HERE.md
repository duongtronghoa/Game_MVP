# Alche-Boom — ChatGPT + Stitch + Codex | Workflow v3 — A: Enchanted Alchemy

Ngày: 02/12/2026. Thay thế workflow S01–S12/G01–G12 cũ về mặt mỹ thuật. Không dùng GameUI AI. Không tự đổi game mechanics. Tất cả đường dẫn dưới đây tương đối so với thư mục gói. Bạn đã chọn A — Enchanted Alchemy ngày 02/12/2026. Gói này chỉ có hai PNG tham chiếu A, không phải sprite production. Không cần chọn lại style.

## 1. Cấu hình một lần
1. Giải nén ZIP ngoài Unity, ví dụ `D:\Design\AlcheBoom_Enchanted_Alchemy_Workflow`.
2. Mở `02_STYLE_SELECTION.md` để kiểm tra lựa chọn A đã được điền sẵn. Hai ảnh A đã nằm trong `handoff/references/MainMenu.png` và `ArenaHUD.png`; không cần đổi tên hay copy từ B/C/D. Giữ nguyên file gốc.
3. `01_CONTEXT.md`, `02_STYLE_SELECTION.md` đã được copy sẵn vào `handoff/`. `source/` chứa đặc tả lịch sử để Codex đối chiếu khi cần; không đưa nguyên GDD lên Stitch. Nếu code hoặc GDD mới khác, ghi conflict, xin nhóm duyệt; không coi concept là hợp đồng gameplay.
4. Dùng ChatGPT Project hiện tại hoặc một chat riêng có đúng file; Stitch tạo project mới `Alche-Boom – Production A`. Project cũ giữ wireframe chức năng. Không dùng prompt S03 cũ trước khi xác nhận mỹ thuật.
5. Mỗi prompt bên dưới chỉ chạy một lần/batch rồi duyệt. Mỗi lần mở chat mới, đính kèm context, style, DESIGN.md nếu đã có, và 1–2 ảnh liên quan. Nếu Stitch không nhận Markdown, dán nguyên phần cần thiết bằng text; ảnh chọn trực tiếp trên canvas hoặc tải lên. Không phụ thuộc vào link private.

## 2. Lộ trình và file truyền giữa công cụ
| Bước | Công cụ / prompt | File đính kèm hoặc copy | Đầu ra / lưu vào | Gate |
|---|---|---|---|---|
| 0 | ĐÃ XONG — Chọn A | `handoff/references/` | `02_STYLE_SELECTION.md`, 2 PNG chuẩn | A — Enchanted Alchemy đã chọn; concept chưa phải runtime |
| 1 | ChatGPT C01 | `01_CONTEXT.md`, `02_STYLE_SELECTION.md`, 2 PNG chuẩn | `handoff/ART_DIRECTION.md`, `handoff/asset_backlog.csv` | Duyệt thẩm mỹ, phạm vi, asset budget |
| 2 | Stitch S01 | 2 PNG chuẩn, `01_CONTEXT.md`, `ART_DIRECTION.md`, `02_STYLE_SELECTION.md` | Main Menu + Arena HUD reference trong canvas | Không quay về dashboard; HUD đúng chức năng |
| 3 | Stitch S02 | 2 frame đã duyệt, ART_DIRECTION + context | `handoff/DESIGN.md`, `component_specs.md` draft | Duyệt token, UI kit, focus; lưu ảnh |
| 4 | ChatGPT C02–C04 | 2 PNG, DESIGN.md, ART_DIRECTION, component_specs | `handoff/assets/ui/` + manifest | Test alpha, không chữ, 9-slice, duyệt vertical slice |
| 5 | Stitch S03–S04 | DESIGN.md, frame chuẩn, component board, UI asset đã duyệt nếu hỗ trợ | `handoff/screens/` core, `screen_inventory.md`, `flow.md` | MVP prototype hoàn chỉnh |
| 6 | Codex X01–X02 | toàn bộ handoff đã có, source/repo thật | kế hoạch + Main Menu/Settings/Help prototype thật | Build, 720p, focus; chưa cần asset chiến đấu đầy đủ |
| 7 | ChatGPT C05–C08 | refs HUD, ART_DIRECTION, DESIGN.md, tile/animation contracts từ X01 | `handoff/assets/world/` + manifest | 1 tile+wall+crate+hero+bomb+effect pilot; chưa nhân rộng |
| 8 | Codex X03–X04 | asset MVP đã duyệt, screen flow, contracts, screenshots | X03 pilot → duyệt → lặp C05–C08 bổ sung asset → X04 lifecycle/HUD, test | Match chạy thật, không đổi simulation |
| 9 | Stitch S05–S07 + ChatGPT C09 | same style; full-scope context + X01 blockers | Campaign/shop/boss layouts, asset mở rộng cần thiết | Chỉ thiết kế, không giả playable |
| 10 | Stitch S08 + ChatGPT C10 | toàn bộ frame + manifests | audited DESIGN, QA, handoff | Freeze version; lỗi sửa riêng |
| 11 | Codex X05–X06 | audited pack + approved contracts | QA/PR và full target theo feature gate | Không tuyên bố pass nếu chưa chạy |

**S01–S08 trong gói này là bộ prompt Stitch mới, không phải S01–S12 cũ.** C01–C10 là prompt ChatGPT, X01–X06 là Codex.

Prompt nằm trong `prompts/01_CHATGPT.md`, `prompts/02_STITCH.md`, `prompts/03_CODEX.md`. Các file mẫu nằm trong `handoff/templates/`. Sao chép mẫu ra `handoff/` và bỏ `.template` trong tên trước khi điền. Không ghi đè bản đã duyệt.

Xem `03_TRANSFER_CHECKLIST.md` để biết chính xác file nào gửi kèm mỗi prompt.

## 3. Mở Codex trong VS Code (Windows)
- Nếu đã có repo local: mở folder root `Game-Development` trong VS Code, không clone lại. Nếu chưa có: `git clone https://github.com/NgocTien2005/Game-Development.git` (đăng nhập GitHub có quyền), sau đó `cd Game-Development` và `code .`.
- Cài extension Codex chính thức của OpenAI nếu chưa có, mở panel, đăng nhập. Dùng chế độ làm việc với workspace local; không cần cấp quyền toàn bộ máy. Nếu đang có thay đổi chưa commit, không reset/stash tự động; yêu cầu Codex X01 kiểm tra.
- Kiểm tra `git status`, `git branch --show-current`, `git log -1 --oneline`. Chỉ tạo branch sau khi biết nhánh nền nhóm chọn và working tree sạch hoặc đã thống nhất cách bảo toàn thay đổi. Ví dụ `git switch -c feat/ui-vertical-slice` từ nhánh nền được duyệt; tên này chỉ là đề xuất, dùng quy ước repo nếu khác.
- Copy `handoff/` vào `docs/ui-handoff/` tại repo root (hoặc đường dẫn đã thống nhất). Source lịch sử có thể copy vào thư mục tham chiếu ngoài Assets nếu repo chưa có. Không copy ảnh concept vào Assets. Đừng commit file nghiên cứu dung lượng lớn, cache, raw variants, ZIP nếu chưa đồng ý. Chỉ đưa runtime asset đã duyệt vào Unity Assets sau X01.
- Mở Unity Hub → Add project → chọn thư mục project thật (dự kiến `src/`, phải xác minh X01). Dùng đúng version trong ProjectSettings/ProjectVersion.txt; không nâng cấp render pipeline hoặc editor tự động.
- Trong Codex dán X01 và yêu cầu đọc file local. Không cần plugin nối ChatGPT–Stitch. Chuyển giao bằng ảnh PNG, Markdown, manifest và Git; Stitch HTML/CSS chỉ để xem layout, không phải mã C# hay prefab. Nếu export DESIGN.md không có, tự lưu nội dung từ Stitch/ChatGPT sau khi duyệt. Codex đọc các file đã lưu, không tự thấy canvas/chat.
- Chạy X02–X06 từng phần; yêu cầu diff và báo cáo kết quả test thực tế. Bạn mở Unity, kiểm tra Inspector/Play Mode/console/build và screenshot thật. Nếu Codex có Unity CLI, cho phép lệnh test đúng project/editor, không tắt bảo mật. Không tự động commit/push/main merge khi chưa duyệt.

## 4. Quy tắc quyền và kỹ thuật
- Main Menu: background clean + logo + button skin + live TMP text; sprite có alpha thực. Gameplay: tile/sprite/animation/VFX riêng biệt, không dùng ảnh arena hoàn chỉnh làm background chiến đấu. Có thể dùng scenery tĩnh bên ngoài lưới.
- Tách các layer, crop với padding, thử 9-slice; kích thước/Pivot/PPU từ contract thực tế. Đừng đổi PPU cả dự án. Import UI mượt (Bilinear), pixel art Point nếu đúng style. Texture atlas vừa đủ; giant backgrounds riêng. Không tạo physics/render pipeline mới.
- Tạo asset nguồn gốc hợp pháp, không tái tạo logo/nhân vật có bản quyền, ghi AI contribution/nguồn/phiên bản/license và file notice. Chỉ merge approved asset; mock text/phím/HP không phải dữ liệu thật.
- Tham khảo: https://openai.com/policies/terms-of-use/ ; https://policies.google.com/terms ; https://thuvienphapluat.vn/van-ban/So-huu-tri-tue/Integrated-document-6154-2026-VBHN-ND-BVHTTDL-Decree-elaborating-Law-Intellectual-Property-regarding-copyrights-731265.aspx ; https://blog.google/innovation-and-ai/models-and-research/google-labs/stitch-ai-ui-design/ ; https://developers.openai.com/learn/codex
- Chưa chạy Stitch mới, chưa sinh production sprites, chưa kiểm build hay edit repo. Source trong gói là bản lịch sử; Codex X01 phải xác minh lại. Thư mục, tên prefab, thứ tự batch và kỹ thuật tối ưu là đề xuất; sửa theo repo/nhóm. Không suy diễn phần mềm hỗ trợ export nào nếu account không có.
