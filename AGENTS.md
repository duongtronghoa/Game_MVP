# Hướng dẫn agent cho Alche-Boom

## Bối cảnh và nguồn yêu cầu

Alche-Boom là đồ án game đặt bom theo ô. Repository có GDD, Spec Kit và source
foundation Unity tại `Unity/AlcheBoom/` (2026-10-28); chưa có gameplay/build được
kiểm chứng. Editor ghim 6000.3.27f1 chưa có trên máy setup. Tra cứu theo nhiệm vụ:

Cập nhật 2026-11-07: `main` còn có project riêng tại `src/`, khai báo Editor
6000.6.5f1. Baseline và tooling của feature 001 bên dưới chỉ áp dụng
`Unity/AlcheBoom/`; không di chuyển, ghi đè hoặc đổi version của `src/` khi thao tác
foundation. GDD DOCX 2.7.1 và `Game_context.md` là mục tiêu thiết kế mở rộng đã được
người dùng chọn; các ràng buộc bốn tuần/hai người dưới đây là baseline lịch sử của
foundation, không tự thay thế quyết định mục tiêu mới. Constitution vẫn draft.

- [Master prompt v3.0](References/Alche-Boom_Master_Prompt_v3.md): chuẩn hóa thống nhất toàn diện theo Game_context v2.7.
- [Master prompt v2.0](References/Alche-Boom_Master_Prompt_v2.md): baseline thẩm định lịch sử.
- [GDD v1.0](References/Alche-Boom_GDD_v1.0.md): thiết kế **đề xuất**, FR/NFR/TC,
  KB-01 (§9.3), CFG-01 (§4.4), TDD logic (§17.6), bot (§17.7) và kế hoạch (§17.11).
- [Constitution](.specify/memory/constitution.md): draft 0.1.0, chưa ratify.
- [Workflow Spec Kit](docs/SPECKIT-WORKFLOW.md): thao tác, templates và review gates.
- [Technical baseline](docs/technical-baseline.md), [Unity setup](docs/unity-setup.md)
  và [foundation evidence](specs/001-unity-project-foundation/verification.md).

Chỉ dẫn trực tiếp của người dùng được ưu tiên. Khi nguồn mâu thuẫn, nêu nguồn và
tác động, tiếp tục phần độc lập; chỉ hỏi quyết định còn thiếu ảnh hưởng bước tới.
Không coi ví dụ Lantern Keepers trong mẫu DOCX là yêu cầu của Alche-Boom.

## Ràng buộc phải giữ

- PC offline một máy, bàn phím; tối đa hai người thật, thêm tối đa hai bots, tổng
  không quá bốn Actor. Bao phủ một người + bots; hai người; hai người + một/hai bots.
  LAN/online, gamepad và bốn người thật nằm ngoài phạm vi.
- P1 WASD, P2 Arrow Keys. KB-01 là bảng phím duy nhất; các phím hành động trong
  GDD còn là đề xuất. Tham chiếu bảng đó, tránh tạo bản phím khác. Tách test input
  ứng dụng khỏi test nhấn thật; layout không bảo đảm tránh ghosting/rollover.
- Hai developer Dev A/Dev B, bốn tuần/28 ngày lịch; ghi giờ/ngày làm việc thật,
  giữ 20–25% năng lực mỗi tuần cho review, tích hợp, sửa lỗi và regression.
- Một core loop MVP, phân loại MoSCoW. Arena, CFG-01, lựa chọn thuật toán/pattern
  trong GDD chưa đồng nghĩa đã được phê duyệt hoặc triển khai. Giữ Should/Could
  theo điều kiện kích hoạt, không âm thầm bỏ Must-have.
- Người dùng đã chọn Unity/C# và cho phép triển khai foundation ngày 2026-10-28.
  Giữ Unity 6.3 LTS patch 6000.3.27f1, Built-In 2D, Windows x64; xem baseline trước
  phần phụ thuộc. Không mở project bằng Editor cũ/tự nâng toolchain. Gameplay cần
  feature riêng; lựa chọn engine không phê duyệt Arena/CFG-01/bot.
- Giữ ID FR/NFR/TR/AST/TC/RISK đã có; xem cả GDD và specs trước khi cấp ID mới.
  Truy vết yêu cầu → module/decision → task → TC → kết quả/bằng chứng → report.
- Test mới thiết kế là Not tested. Ghi môi trường, actual và evidence khi thực
  chạy; không suy Pass game từ GDD hoặc JSON kiểm chứng mô hình toán độc lập.
- Thay interface chung có đánh giá ảnh hưởng và cập nhật contract; developer còn
  lại review trước merge. Một agent tự review không thay review chéo Dev A/B.

## Chọn skill theo nhiệm vụ

Chỉ đọc skill phù hợp; giữ discovery tự động, không load toàn bộ mỗi lượt.
Gọi rõ bằng `$tên-skill` trong chat khi muốn chọn trực tiếp.

| Skill | Khi dùng |
|-------|----------|
| [alche-scope](.agents/skills/alche-scope/SKILL.md) | MoSCoW, MVP, FR/NFR, effort và lịch Dev A/B |
| [alche-gameplay-contracts](.agents/skills/alche-gameplay-contracts/SKILL.md) | Luật gameplay, input, state, module và API contract |
| [alche-bot-safety](.agents/skills/alche-bot-safety/SKILL.md) | Bot, pathfinding, dự báo nổ và chứng minh lối thoát |
| [alche-qa](.agents/skills/alche-qa/SKILL.md) | Thiết kế/chạy test, regression, trace và release readiness |
| [alche-assets](.agents/skills/alche-assets/SKILL.md) | Asset register, license, compatibility và Credits |
| [alche-report](.agents/skills/alche-report/SKILL.md) | Báo cáo KTPM, nguồn/bằng chứng và audit tài liệu |

Các skill `alche-*` cung cấp quy tắc nghiệp vụ; `speckit-*` quản lý các bước tạo
artifact. Giữ nguyên skill upstream, đặt tùy chỉnh template tại
`.specify/templates/overrides/`. Không tự tạo skill engine khi stack còn mở.

## Quy trình và lệnh công cụ

Trong chat: `$speckit-constitution` khi cập nhật nguyên tắc; từng feature đi qua
`$speckit-specify` → `$speckit-clarify` khi cần → `$speckit-plan` → `$speckit-tasks`
→ `$speckit-analyze` → `$speckit-implement` → `$speckit-converge`.
Không chạy các bước triển khai chỉ từ yêu cầu setup hoặc yêu cầu viết đặc tả.
Sửa lỗi nhỏ trong feature hiện có không cần dựng lại toàn bộ vòng Spec Kit.

Các lệnh tooling Spec Kit tại root:

```powershell
.\tools\speckit.ps1 check
.\tools\speckit.ps1 workflow info alche-boom
powershell -NoProfile -ExecutionPolicy Bypass -File .specify/scripts/powershell/resolve-template.ps1 spec-template -Json
```

Foundation có công cụ sau; static/core đã chạy, Unity tests/build còn Blocked vì
thiếu Editor đúng patch. Không suy Pass runtime từ static/core:

```powershell
.\tools\sync-kb01.ps1 -Check
.\tools\verify-foundation.ps1 -Core
$env:UNITY_EDITOR_PATH = 'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe'
.\tools\unity.ps1 -Action EditMode
.\tools\unity.ps1 -Action PlayMode
.\tools\unity.ps1 -Action BuildWindows
.\tools\unity.ps1 -Action SmokeWindows -TimeoutSeconds 60
```

Giữ Assets/meta, Packages/lock, ProjectSettings; không commit artifacts/caches.
KB-01 generator sinh JSON; không sửa binding bằng bảng phím thứ hai. Contracts và
Simulation không tham chiếu UnityEngine, state thuộc Simulation; xem CR-API-01.

Resolver cũng nhận `plan-template` và `tasks-template`. CLI được ghim phiên bản
trong wrapper; không tự cài lại/upgrade. `workflow run` có thể gọi `codex exec`
và sửa code; chỉ dùng khi nhiệm vụ thực sự yêu cầu thực hiện feature đó.

## Bàn giao thay đổi

Kiểm tra git status trước sửa, bảo toàn thay đổi người dùng. Dùng đường dẫn từ root
repo trong mô tả; tránh đường dẫn cá nhân/secrets trong artifact. Không tự commit,
push, publish hoặc khởi tạo subagents nếu chưa được yêu cầu.

Chạy kiểm tra phù hợp thay đổi; sửa tài liệu nhỏ chỉ cần kiểm tra nội dung/liên kết.
Nêu file đổi, lý do, lệnh/kết quả thật và giới hạn còn lại. Với code, DoD theo
constitution: đúng spec, build/test liên quan đạt, tài liệu/contract cập nhật,
known issues rõ và review của developer khác trước merge. Không nhận release-ready
khi còn lỗi nghiêm trọng hoặc test Must-have bắt buộc chưa đạt.
