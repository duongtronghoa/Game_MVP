# Bảng truyền file theo từng prompt — A

Tất cả đường dẫn bên dưới tính từ `handoff/`, trừ prompt files nằm ở `prompts/`. `M` = `references/MainMenu.png`, `H` = `references/ArenaHUD.png`; `CTX` = `01_CONTEXT.md` + `02_STYLE_SELECTION.md`; `ART` = `ART_DIRECTION.md`; `DS` = `DESIGN.md` + `component_specs.md`; `WC` = `WORLD_ASSET_CONTRACT.md`. Chỉ gửi file đã có; file chưa có là đầu ra dự kiến. Lưu từng prompt và nguồn ảnh trong manifest. Trong cùng chat/project đã có file, không cần đính kèm lại trừ khi agent không thấy.

| Prompt | Công cụ | Gửi kèm / đọc | Lưu đầu ra |
|---|---|---|---|
| C01 | ChatGPT text | CTX, M, H | ART, asset_backlog.csv |
| S01 | Stitch | CTX, ART, M, H | screens/UI-01_MainMenu.png, UI-07_ArenaHUD.png |
| S02 | Stitch | CTX, ART, M, H, 2 frame S01 | DESIGN.md, component_specs.md, screens/ComponentBoard.png |
| C02 | ChatGPT image | M, ART, DESIGN.md | assets/ui/bg_main_menu.png |
| C03 | ChatGPT image | M, ART | assets/ui/logo.png |
| C04 | ChatGPT image | M, H, DS, ART; chọn một family/call | assets/ui/source/ + sprite đã QA + asset_manifest.csv |
| S03 | Stitch | CTX, DS, approved MainMenu, asset UI đã duyệt | screens/UI-03,04,05,10 PNG |
| S04 | Stitch | CTX, DS, M/H, frame S03 | screens/UI-02,06,07,08,09,10 PNG; screen_inventory.md, flow.md |
| X01 | Codex | repo thật + docs/ui-handoff/ hiện có | báo cáo read-only; lưu IMPLEMENTATION_PLAN.md, WC sau duyệt |
| X02 | Codex | repo + approved plan, DS, core screens, UI sprites, manifest | code/prefabs/tests cho menu; báo cáo thực tế |
| C05 | ChatGPT image | H, ART, WC | assets/world/tiles/ floor/wall/crate pilot |
| C06 | ChatGPT image | H, ART, WC, class reference | assets/world/actors/ pilot idle, sau đó action/class |
| C07 | ChatGPT image | H, ART, WC, world pilot | assets/world/states/ bomb/surface sprites |
| C08 | ChatGPT image | H, ART, WC, approved sprites | assets/world/vfx/ effect source frames |
| X03 | Codex | repo + WC + world pilot + manifest | playable presentation pilot (nếu core sẵn sàng) |
| X04 | Codex | repo + core screen inventory/flow + approved assets | MVP Arena HUD/lifecycle and tests |
| S05 | Stitch | CTX, DS, M/H, MVP frames | screens/ lobby + campaign |
| S06 | Stitch | CTX, DS, M/H, S05 | screens/ shop + loadout |
| S07 | Stitch | CTX, DS, H, prior HUD | screens/ combat + boss + errors |
| C09 | ChatGPT image | ART, DS, WC, approved extended screens | assets/ extended only when approved |
| S08 | Stitch | CTX, ART, DS, all approved screens, manifest | audited DESIGN.md, inventory/flow, QA report |
| C10 | ChatGPT text/processing | manifests, actual source PNGs, WC, QA | validated assets + manifest + notice updates |
| X05 | Codex | repo, reviewed gate/specs, approved extension assets | one approved full-target feature |
| X06 | Codex | repo, whole approved handoff | QA evidence, PR draft, notices |

## Pilot bắt buộc
Sau C05–C08 tạo đúng 1 floor/wall/crate, 1 hero idle, 1 potion bomb và 1 hazard. Chạy X03 với pilot trước khi yêu cầu sản xuất đủ 4 class, animation và tất cả VFX. Nếu sai camera/PPU/pivot/alpha, sửa pilot trước; không nhân rộng lỗi. Sau X03 đạt, lặp C05–C08 theo asset backlog cho các family còn thiếu rồi chạy X04.

## Khi Stitch không thể tải file
Dán phần văn bản cần thiết của CTX/ART/DS vào cùng prompt, hoặc dùng design-system import nếu có; chọn các frame và ảnh tham chiếu đúng. Nếu không thể render giống concept, không cố sửa lại mỹ thuật bằng hàng loạt prompt: dùng clean background và sprite ChatGPT ở bước C02–04 làm visual asset, Stitch giữ layout/flow. Không có yêu cầu cài API hay plugin liên kết các công cụ.
