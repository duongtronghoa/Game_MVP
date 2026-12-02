# Quy trình Spec Kit cho Alche-Boom

## Trạng thái thiết lập

Feature [002-simulation-tick-handoff](../specs/002-simulation-tick-handoff/spec.md)
được đóng gói trong branch cùng tên, dựa trên `001-unity-project-foundation`.
Hiện có spec nháp, checklist, bản ghi plan còn chờ lập và
[thẩm định nguồn v2.5](reference-adaptation.md). Chưa có tasks/CR-API-02/analyze/
verification hoặc code 002; không ghi nhận đã chạy các bước còn thiếu và không
tự chạy implement từ yêu cầu chia commit.

Đóng gói ngày 2026-11-07: feature 001 được tách thành branch
`001-unity-project-foundation`, gồm đặc tả, source diagnostic, test/tooling và
onboarding. Các trạng thái Blocked/Pending vẫn giữ nguyên; tạo commit không đóng
gate nghiệm thu. Project `src/` nhập từ `main` là nguồn riêng với Editor riêng,
không phải đích của tooling foundation.

Cập nhật 2026-10-28: người dùng đã chọn Unity/C# và yêu cầu triển khai foundation.
Feature [001-unity-project-foundation](../specs/001-unity-project-foundation/spec.md)
đi qua specify/plan/tasks/analyze/implement/converge trong chat, không chạy
`workflow run`/subagents. Xem [baseline](technical-baseline.md) và
[verification](../specs/001-unity-project-foundation/verification.md).
Các ghi nhận 2026-10-23/27 bên dưới là lịch sử trước foundation; engine hiện đã
chọn nhưng Editor đúng patch, smoke và review chéo vẫn còn thiếu. Constitution
giữ draft, gameplay MVP chưa được chốt qua yêu cầu foundation.

Ngày 2026-10-23: đã khởi tạo Spec Kit **1.2.3** cho integration **codex**, script
**PowerShell**, feature numbering **sequential**. CLI trong `tools/speckit.ps1`
ghim commit `5ea8b1cf0a38699340a38e00d02770308997d8c0` của release `v1.2.3`.
Wrapper dùng uvx, không thay CLI toàn cục. Cần Git, uv, Python 3.11+ và Codex;
uv có thể tải runtime/dependencies khi chạy trên máy mới.

Giữ nguyên skill/template core của Spec Kit; bản license upstream kèm tại
[`licenses/spec-kit-LICENSE.txt`](licenses/spec-kit-LICENSE.txt).

Ngày 2026-10-27: đã thực thi
[`prompts/SETUP-AGENTS-SKILLS.md`](prompts/SETUP-AGENTS-SKILLS.md), tạo
[`AGENTS.md`](../AGENTS.md) và sáu skill `alche-*` trong `.agents/skills/`, bên cạnh
mười skill `speckit-*`, constitution draft và ba template override đã có.
Các skill `alche-*` bổ sung quy tắc nghiệp vụ vào từng bước Spec Kit, không thay
skill chính thức. Dùng bảng chọn skill trong AGENTS.md và chỉ đọc skill phù hợp.

References hiện có GDD v1.0 dạng Markdown/DOCX và JSON kiểm chứng mô hình/tài liệu.
GDD đề xuất Arena, KB-01 và CFG-01; đó chưa là quyết định đã được phê duyệt hay
bằng chứng game chạy. Engine/ngôn ngữ, lịch bắt đầu, giờ khả dụng, ngưỡng NFR và
phần cứng tham chiếu vẫn cần xác nhận. Phím hành động đã có đề xuất tại KB-01,
không tạo bảng phím mới hoặc coi chúng đã vượt qua hardware test.

## Các nguồn và nơi lưu

| Artifact | Vai trò |
|----------|---------|
| `References/Alche-Boom_Master_Prompt_v2.md` | Đầu vào ràng buộc/thẩm định; chưa phải GDD/code hoàn chỉnh |
| `.specify/memory/constitution.md` | Nguyên tắc xuyên suốt, hiện draft 0.1.0 |
| `.specify/templates/overrides/` | Template spec/plan/tasks của Alche-Boom, ưu tiên trước template core |
| `.agents/skills/speckit-*/SKILL.md` | Skill chính thức do Spec Kit quản lý |
| `AGENTS.md`, `.agents/skills/alche-*/SKILL.md` | Hướng dẫn repo và skill nghiệp vụ có trigger riêng |
| `References/Alche-Boom_GDD_v1.0.md` | Thiết kế đề xuất; KB-01/CFG-01, FR/NFR/TC và TDD logic |
| `specs/NNN-short-name/` | Spec, plan, contracts, tasks và evidence từng feature khi được tạo |
| `.specify/feature.json` | Con trỏ feature cục bộ, được `.specify/.gitignore` loại khỏi Git |
| `docs/workflows/alche-boom.yml` | Nguồn workflow dự án, chạy trực tiếp bằng CLI hoặc cài theo ID |

Chỉ dẫn trực tiếp của người dùng và quyền phiên được ưu tiên. Khi nguồn mâu thuẫn,
chỉ rõ xung đột, tác động và quyết định cần có; tiếp tục việc độc lập.
Không tự nâng giả định thành quyết định đã được nhóm duyệt.

## Bắt đầu trong chat Codex

Mở phiên tại root để discovery skill. Nếu phiên chưa liệt kê skill vừa thêm, mở
lại phiên; cũng có thể yêu cầu agent đọc đúng SKILL.md để dùng.
Các lệnh `$speckit-*` bên dưới nhập vào **chat**, chạy từng bước và xem đầu ra.

1. `$speckit-constitution`: đọc References và baseline draft, cập nhật khi có
   quyết định mới. Không cần tạo lại constitution cho mỗi feature.
2. `$speckit-specify <mô tả feature>`: xác định người chơi, kết quả, MoSCoW, FR/NFR,
   acceptance và TC. Dùng override; cấp ID sau khi scan ID toàn dự án.
3. `$speckit-clarify`: giải quyết câu hỏi ảnh hưởng scope/trải nghiệm.
   Chốt core loop, cấu hình người/bot và phím liên quan trước phần phụ thuộc.
4. `$speckit-plan <stack/phiên bản đã xác nhận>`: research, data model, contracts,
   quickstart và kế hoạch. Có Constitution Check trước/sau thiết kế.
5. `$speckit-tasks`: task theo story, file thật, owner/reviewer, FR/TC, dependency,
   effort và lịch test; reserve 20–25% theo tuần trong tổng lịch bốn tuần.
6. `$speckit-analyze`: đối chiếu spec/plan/tasks/constitution; sửa mâu thuẫn nghiêm
   trọng, thiếu Must-have hoặc TC trước implementation. Chạy lại sau sửa artifacts.
7. `$speckit-implement`: làm task theo dependency; kiểm tra phù hợp, ghi kết quả
   thật và review còn chờ. Không tick hoàn tất chỉ vì code đã được sinh.
8. `$speckit-converge`: đối chiếu code với đặc tả, ghi việc còn lại. Lặp implement
   và converge khi có task còn mở; vẫn cần review chéo và release checks thực tế.

`$speckit-checklist` kiểm tra độ rõ/đủ của yêu cầu, không thay kết quả thực thi test.
`$speckit-taskstoissues` chỉ dùng khi có yêu cầu tạo issue trên dịch vụ bên ngoài;
không nằm trong bước setup này.

Ví dụ mở đầu **chỉ để soạn đặc tả**, chưa quyết định chế độ chơi:

```text
$speckit-specify Chuyển phương án Arena MVP trong References/Alche-Boom_GDD_v1.0.md
thành đặc tả feature. Giữ FR/NFR/TC hiện có và tham chiếu KB-01/CFG-01, ghi câu hỏi
cần chốt và phân biệt thiết kế đề xuất với quyết định đã duyệt. Bảo toàn PC offline,
tối đa 2 người chung bàn phím, 1–2 bots và tối đa 4 Actor. Có acceptance tests cho
Must-have. Chưa chọn engine, triển khai code hoặc coi GDD là phê duyệt toàn bộ scope.
```

## Hai developer và Git

- Dùng mô hình nhẹ `main` + nhánh feature/FR liên quan. Dev A/B có nhánh riêng,
  merge qua review của người còn lại. Chưa cần `develop` nếu môn học không bắt buộc.
  Setup này không tạo nhánh hoặc commit.
- Spec Kit 1.2.3 tách branch khỏi feature directory; core không tự quản Git nếu
  chưa cài git extension. Extension này chưa cài trong setup hiện tại.
- Chọn feature bằng `SPECIFY_FEATURE_DIRECTORY` hoặc con trỏ cục bộ; không suy ra
  feature chỉ từ nhánh. Mỗi checkout có con trỏ riêng, tránh hai phiên tranh cùng file.
- Contracts có owner và review trước merge. `[P]` chỉ đánh dấu task độc lập về
  file/dependency, không tự khởi tạo nhiều agent.
- PR nêu mục đích/FR, file ảnh hưởng, kiểm tra đã chạy, evidence và giới hạn còn lại.
  Không tự commit/push/merge trong nhiệm vụ chỉ yêu cầu setup.

Chọn lại feature đã tồn tại trong PowerShell, thay bằng đường dẫn thực tế:

```powershell
$env:SPECIFY_FEATURE_DIRECTORY = 'specs/001-your-feature'
powershell -NoProfile -ExecutionPolicy Bypass -File .specify/scripts/powershell/check-prerequisites.ps1 -Json -PathsOnly
```

## CLI và workflow có review gates

Nhập các lệnh sau trong terminal tại root, không thay cho skill trong chat:

```powershell
.\tools\speckit.ps1 --version
.\tools\speckit.ps1 check
.\tools\speckit.ps1 workflow list
.\tools\speckit.ps1 workflow info alche-boom
```

Workflow dự án đi qua specify → review spec → plan → review plan → tasks → analyze
→ review readiness → implement → converge. Gate là nơi review artifact cụ thể,
không phải bộ kiểm tra tự động. Khi cần clarify/sửa finding, làm trong chat rồi
tiếp tục gate. YAML dùng command ID `speckit.specify`; chat dùng `$speckit-specify`.

Workflow có nguồn ở `docs/workflows/alche-boom.yml`. Khi sửa nguồn, cập nhật bản cài:

```powershell
.\tools\speckit.ps1 workflow add --dev .\docs\workflows\alche-boom.yml
```

Chỉ chạy automation khi đã muốn thực hiện feature và có scope/stack xác nhận.
Nó gọi `codex exec`, dùng phiên/tài khoản và có thể thay đổi code:

```powershell
.\tools\speckit.ps1 workflow run alche-boom --input 'feature=<mô tả đã chốt>' --input 'technical_context=<engine/version, language, build/test tools đã chốt>'
```

Setup chưa chạy automation/feature game nào. Converge đánh giá một lượt; nếu còn
task mở, tiếp tục implement/converge trong chat. Có thể dùng trực tiếp file YAML
thay ID `alche-boom` trong `workflow run` để chạy nguồn chưa cài.

## Kiểm tra template và môi trường

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .specify/scripts/powershell/resolve-template.ps1 spec-template -Json
powershell -NoProfile -ExecutionPolicy Bypass -File .specify/scripts/powershell/resolve-template.ps1 plan-template -Json
powershell -NoProfile -ExecutionPolicy Bypass -File .specify/scripts/powershell/resolve-template.ps1 tasks-template -Json
```

Đây là kiểm tra công cụ/template. Chưa có engine project nên chưa có game build/
test để kết luận Pass; chưa có hardware test để xác nhận ghosting. Khi chốt stack,
bổ sung lệnh build/run/test thật vào AGENTS.md và feature quickstart, chạy clean
build rồi ghi môi trường/kết quả. Kết quả setup ở
[`SETUP-VERIFICATION.md`](SETUP-VERIFICATION.md).

## Nguồn chính thức đã đối chiếu

- [Spec Kit v1.2.3](https://github.com/github/spec-kit/tree/v1.2.3)
- [Codex integration](https://github.com/github/spec-kit/blob/v1.2.3/docs/integrations/codex.md)
- [Template overrides](https://github.com/github/spec-kit/blob/v1.2.3/docs/guides/customization.md)
- [OpenAI: AGENTS.md](https://learn.chatgpt.com/docs/agent-configuration/agents-md)
- [OpenAI: Build skills](https://learn.chatgpt.com/docs/build-skills)
