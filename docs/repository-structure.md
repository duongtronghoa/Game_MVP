# Cấu trúc repository Alche-Boom

Rà soát ngày 2026-11-13. **Không cần đưa `Unity/` vào `src/`.** Hai thư mục đang
chứa hai Unity project độc lập, không phải hai phần của cùng một project.
Tên thư mục chứa project không phải lý do kỹ thuật để gộp; đây là kết luận từ
ProjectVersion, Assets/Packages/ProjectSettings và đường dẫn tooling thực tế.

```text
Game/
├── AGENTS.md, README.md          hướng dẫn và bản đồ repo
├── Game_context.md              gameplay mục tiêu v2.7, giữ nguyên nguồn
├── References/                  master prompt, GDD và tài liệu đầu vào
├── .agents/, .specify/           skills và workflow/templates
├── specs/001-*/, 002-*/          artifact feature foundation/handoff
├── src/                         Unity project nguồn trên main: 6000.6.5f1
│   ├── Assets/                  Scripts, Audio, Scenes, Settings, Sprites + meta
│   ├── Packages/                manifest và lock
│   └── ProjectSettings/         cấu hình và ProjectVersion
├── Unity/AlcheBoom/              diagnostic foundation: 6000.3.27f1
│   ├── Assets/_Project/         foundation scripts/scenes/tests + meta
│   ├── Packages/
│   └── ProjectSettings/
├── docs/
│   ├── plans/                   kiến trúc/phân công/effort
│   ├── qa/                      acceptance và trace
│   ├── assets/                  asset/license register
│   └── reports/                 audit/checklist/kết quả được lưu trong Git
├── tools/                       CLI PowerShell và công cụ ngoài
└── artifacts/                   log/build/cache tạm, Git ignore
```

`Slide/`, `docx_extracted_content.txt`, `unity_compile_sprites.log` là dữ liệu local
đã ignore; không xóa/di chuyển vì không gây sai cấu trúc source và có thể đang
được người dùng/công cụ sử dụng. Output mới đặt tại artifacts/, report tại docs/.

| Project | Cách dùng | Giới hạn |
| --- | --- | --- |
| src | Mở đúng6000.6.5f1, source gameplay hiện có trên main | Chưa có scene được track hoặc scene trong BuildSettings; chưa nghiệm thu runtime |
| Unity/AlcheBoom | Chỉ6000.3.27f1, tools/unity.ps1 và verify-foundation.ps1 trỏ vào đây | Diagnostic, không đại diện game đầy đủ; patch còn thiếu trên máy |

Điều chỉnh đã làm: thêm README có meta cho bốn thư mục asset rỗng `src/Assets/`
Audio/Scenes/Settings/Sprites để Git giữ thư mục tương ứng folder meta; thêm tài
liệu điều hướng. Không sửa GUID folder cũ, không đổi source/settings/version.
Scripts đã có phân tầng rõ nên chưa cần đổi thành Assets/_Project chỉ để giống
foundation; di chuyển hàng loạt không tạo lợi ích tương xứng ở nhiệm vụ này.

`tools/pixelfx/` đã được track dưới dạng submodule ở commit `03441f0`, merge
fast-forward vào `main` ngày 2026-11-16. Gitlink ghim revision
`a84159688af3ca37a4be05a0d422b94451b2e24e`; `.gitmodules` khai báo URL.
Checkout local khớp gitlink. Xem [tooling inventory](../tools/README.md) và
[asset register](assets/asset-register.md). Clean clone và Unity integration
vẫn cần kiểm riêng trước khi phụ thuộc VFX trong build.

Nếu sau này hợp nhất project: cần chọn project/version đích riêng, kiểm khác biệt
Assets/Packages/settings/GUID, đổi đường dẫn tooling/docs, chạy import/tests/build/
smoke rồi mới retire project còn lại. Không copy chồng Assets hoặc đưa nguyên
Unity/AlcheBoom vào src/Assets.

Unity hướng dẫn giữ asset cùng meta và ghi rõ quy ước, đồng thời lưu ý folder rỗng
không được Git giữ. Đây là căn cứ cho sửa nhỏ nói trên; cấu trúc hai project là
quyết định bảo toàn baseline riêng của repo. [Unity: organizing your project](https://unity.com/how-to/organizing-your-project).
