# Alche-Boom

Game PC offline đặt bom theo ô. Thiết kế mục tiêu mở rộng nằm trong
[Game_context](Game_context.md) và GDD DOCX 2.7.1, gồm Arena local, chiến dịch,
nguyên tố và tiến trình. Các spec foundation giữ phạm vi kỹ thuật và lịch sử riêng;
sự tồn tại của source không chứng minh gameplay đã được kiểm thử hoặc nghiệm thu.

Repository có hai project Unity độc lập:

- [src](src/): source đã có trên `main`, khai báo Editor **6000.6.5f1**.
- [Unity/AlcheBoom](Unity/AlcheBoom/): diagnostic foundation của feature 001,
  ghim **6000.3.27f1**, có Bootstrap, input hai slot, contracts và test/build tooling.
  Unity compile/tests/build của foundation còn Blocked theo evidence hiện có.

Tooling `tools/unity.ps1` chỉ điều khiển project foundation. Chọn đúng project và
Editor; không tự đồng bộ hoặc nâng/hạ phiên bản giữa hai project.

Rà soát ngày 2026-11-13: giữ **tối đa 2 người + 2 bot, 4 tuần** theo quyết định
người dùng; gameplay đối chiếu Game_context v2.7. Không cần đưa `Unity/` vào `src/`.
Xem [cấu trúc repo](docs/repository-structure.md),
[master prompt v3.1](References/Alche-Boom_Master_Prompt_v3.md),
[báo cáo và checklist thực thi](docs/reports/master-prompt-v3-audit.md),
[kiến trúc/kế hoạch Dev A-B](docs/plans/master-prompt-v3-execution.md),
[acceptance/trace](docs/qa/game-context-v27-acceptance.md) và
[asset register](docs/assets/asset-register.md).
Đây là hồ sơ thiết kế/audit; các gate runtime chưa đạt không được coi là đã hoàn thành.

- [Tài liệu đầu vào](References/Alche-Boom_Master_Prompt_v2.md)
- [GDD v1.0 đề xuất](References/Alche-Boom_GDD_v1.0.md)
- [Hướng dẫn agent và cách chọn skill](AGENTS.md)
- [Quy trình Spec Kit và cách sử dụng](docs/SPECKIT-WORKFLOW.md)
- [Prompt tạo AGENTS.md và project skills](docs/prompts/SETUP-AGENTS-SKILLS.md)
- [Constitution draft](.specify/memory/constitution.md)
- [Technical baseline và môi trường thực](docs/technical-baseline.md)
- [Mở project, IDE, test/build và Git](docs/unity-setup.md)
- [Feature foundation](specs/001-unity-project-foundation/spec.md)
- [Kết quả/evidence](specs/001-unity-project-foundation/verification.md)
- [Đề xuất tick/input handoff 002](specs/002-simulation-tick-handoff/spec.md)
- [Trạng thái kế hoạch 002](specs/002-simulation-tick-handoff/plan.md)
- [Thẩm định nguồn v2.5 cho đề xuất 002](docs/reference-adaptation.md)

Branch `001-unity-project-foundation` đóng gói source/tooling foundation;
`002-simulation-tick-handoff` dựa trên branch 001 và chỉ thêm tài liệu đề xuất cùng
công cụ kiểm tra tài liệu/map. Feature 002 chưa có implementation plan, tasks,
contract mới hoặc runtime implementation; các kiểm thử của nó vẫn Not tested.

Kiểm tra công cụ tại root repo bằng PowerShell:

```powershell
.\tools\speckit.ps1 check
```

Trong chat Codex, bắt đầu với `$speckit-specify` để soạn đặc tả feature. Đọc
workflow trước khi lập kế hoạch hoặc triển khai; MVP gameplay vẫn cần chốt riêng.
