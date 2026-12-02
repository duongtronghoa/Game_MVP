# Feature Specification: Unity project foundation

**Feature Directory**: `specs/001-unity-project-foundation`
**Feature Branch**: `001-unity-project-foundation`
**Created**: 2026-10-28 | **Status**: Specified; acceptance thực thi còn chờ môi trường
**Input**: Yêu cầu trực tiếp triển khai nền tảng Unity/C# ngày 2026-10-28.
**Sources**: Master prompt; GDD §9.3, §12.7, §17.6–17.9; constitution draft 0.1.0;
`docs/SPECKIT-WORKFLOW.md`. Quyết định của người dùng thay trạng thái mở TR-01/DEC-03
cho foundation, không phê duyệt DEC-01/02, Arena, CFG-01 hay ratify constitution.

## Scope and MoSCoW

Kết quả là môi trường phát triển và scene chẩn đoán cho Dev A/B. Chưa có vòng chơi.

| Capability | Must/Should/Could/Won't | Lý do | Effort đề xuất | Rủi ro | Điều kiện kích hoạt/dừng |
| --- | --- | --- | --- | --- | --- |
| Project, contract, test/build tooling, tài liệu | Must | Hai dev dùng cùng nền tảng | 12h | Thiếu Editor | Hoàn thành phần độc lập; giữ acceptance bị chặn |
| Hai slot input và boot diagnostic | Must | Giảm rủi ro tích hợp sớm | 12h | Input/lifecycle | Chỉ diagnostic, không gameplay |
| Kiểm tra, review, sửa lỗi | Must | Có evidence thật | 8h reserve | Thiếu máy/thiết bị | Không đổi thành effort tính năng |
| Art/audio hoàn chỉnh, combat, bot, map, menu sản phẩm | Won't trong feature | Qua feature riêng | Chưa ước lượng | Scope creep | Cần spec riêng |
| DI framework, ECS, pooling, LFS | Deferred | Chưa có nhu cầu | 0h | Complexity | Chỉ mở khi có căn cứ |

Phạm vi sản phẩm vẫn giữ 1 người + 1/2 bot; 2 người; 2 người + 1/2 bot, tối đa
4 Actor. Diagnostic hai slot không kiểm chứng các cấu hình trận này.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Mở cùng nền tảng (Priority: P1)

Dev A/B checkout cùng source, mở cùng project và chạy kiểm tra bằng hướng dẫn.
**Why this priority**: Mọi feature sau phụ thuộc một toolchain tái lập.
**Independent Test**: TC-29, TC-30, TC-34, TC-36.

**Acceptance Scenarios**:

1. **Given** prerequisites đúng phiên bản, **When** mở project, **Then** package resolve,
   compile và hai scene có trong danh sách build, không cần tạo project thứ hai.
2. **Given** thiếu/sai Editor, **When** gọi script, **Then** có lỗi rõ, exit khác 0 và log.
3. **Given** build thành công, **When** mở bản Windows x64, **Then** hiển thị foundation
   diagnostic, có log khởi động, không yêu cầu mạng cho runtime.

### User Story 2 - Quan sát input hai người (Priority: P1)

Dev B xem trạng thái riêng của hai slot trên cùng bàn phím.
**Why this priority**: Tách lỗi routing phần mềm khỏi giới hạn bàn phím.
**Independent Test**: TC-31, TC-32; hardware theo TC-17.

**Acceptance Scenarios**:

1. **Given** scene diagnostic và một Keyboard, **When** phát input đồng thời theo KB-01,
   **Then** từng slot có press/held/release riêng; primary giữ không phát press lặp.
2. **Given** Menu/Gameplay/Results, **When** gửi phím, **Then** chỉ action hợp context
   xuất hiện; chuyển context xóa held/cạnh, không phát lại phím đang giữ.
3. **Given** đang giữ phím, **When** mất focus, **Then** held được xóa, dừng nhận input;
   lấy lại focus không tự resume, phải tiếp tục tường minh và nhả trước khi nhấn lại.

### User Story 3 - Khởi động và nối module an toàn (Priority: P1)

Dev A chạy Bootstrap hoặc sandbox trực tiếp, thấy dữ liệu diagnostic bất biến.
**Why this priority**: Có điểm tích hợp rõ trước khi triển khai simulation thật.
**Independent Test**: TC-33, TC-35.

**Acceptance Scenarios**:

1. **Given** Bootstrap, **When** Play, **Then** mở sandbox đúng một lần, một session,
   camera 2D và trạng thái đã khởi động.
2. **Given** sandbox, **When** lặp disable/enable hoặc reload 20 lần, **Then** session
   cũ được dispose, không listener cũ hoặc snapshot state cũ.
3. **Given** fixture/binding thiếu hoặc sai, **When** khởi tạo, **Then** có thông báo
   dễ hiểu và không session khởi tạo dở.

### Edge Cases

Hai slot nhấn cùng update; press và release trước lần đọc; giữ khi đổi context;
hai hướng đối nhau; mất focus/device; resume khi phím còn giữ; dispose lặp;
scene mở trực tiếp; build scene bị thiếu; đường dẫn có khoảng trắng; Editor sai patch.
Diagnostic giữ raw direction flags; luật phân giải hướng/di chuyển ở MEC-01 để feature sau.

## Requirements *(mandatory)*

### Functional Requirements

ID đã scan GDD và toàn repo: FR-01–16, NFR-01–05, TR-01–04, TC-01–28 có sẵn.
ID mới sau đây chỉ bổ sung foundation; không đổi ý nghĩa ID cũ.

| ID | Mô tả | Nguồn | Tiền điều kiện | Kết quả màn hình | Thay đổi trạng thái | MoSCoW | Owner | Reviewer | Phụ thuộc | Acceptance criteria | TC |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| FR-17 | Nền tảng dùng chung và test/build tái lập | User; TR-01/02/04; FR-13 phần tooling | Prerequisites | Scene chạy | Project/build artifact | Must | Dev A | Dev B | Editor | US1; exact patch; exit/log rõ | TC-29/30/34/36 |
| FR-18 | Input diagnostic hai slot theo nguồn KB-01 | User; FR-02/06/11 phần adapter | Keyboard; scene | Slot/context/edge | InputFrame value | Must | Dev B | Dev A | FR-17; KB-01 | US2; không tự lặp primary; clear-held | TC-31/32; TC-17 manual |
| FR-19 | Bootstrap/sandbox idempotent và lỗi cấu hình | User; FR-07 phần lifecycle | Scene/fixture | Boot/error rõ | Session mới; dispose cũ | Must | Dev A | Dev B | FR-17/18 | US3; 20 reset không listener cũ | TC-33/35 |
| FR-20 | Module/ownership/contract có thể tích hợp | User; GDD §12.7/17.6; CR-API-01 | Baseline stack | Snapshot chỉ đọc | State private Simulation | Must | Dev A | Dev B | TR-01 | Core độc lập engine, DAG; docs API thực | TC-29/30/33 |

### Non-Functional Requirements

| NFR ID | Mục tiêu | Cách đo | Môi trường | Ngưỡng và trạng thái đề xuất/đã xác nhận | TC |
| --- | --- | --- | --- | --- | --- |
| NFR-05 | Tái lập, không import cycle; đủ trace foundation | Metadata/compile/review | Repo + Editor baseline | Theo yêu cầu trực tiếp; review chéo Pending | TC-29/30/36 |
| NFR-04 | Offline runtime, clear-held; phân biệt hardware | Input mô phỏng và chạy Windows riêng | Editor/Windows; keyboard model khi manual | Không khẳng định rollover | TC-31/32/34; TC-17 |
| NFR-02 | Boot/restart smoke | 20 lifecycle reset | Editor baseline | Chỉ foundation; chưa đo ngưỡng startup/stability sản phẩm | TC-33/34 |

### Technical Constraints

TR-01: Unity 6.3 LTS/C#, exact patch ở `docs/technical-baseline.md`; TR-02 Windows
x64 offline keyboard; TR-03 core độc lập engine; TR-04 không dịch vụ/middleware trả phí.
User đã cho phép source foundation; thiếu Editor không chặn tạo artifact độc lập.

### Key Entities

Input context, slot input với held/pressed/released, diagnostic snapshot và session.
Không tạo Actor/Bomb/WorldState gameplay giả. Tick đo lần sample diagnostic, không
phải tick mô phỏng CFG-01. Snapshot là bản sao giá trị, giữ được sau sample/reset.

## Keybinding Reference

[KB-01, GDD §9.3](../../References/Alche-Boom_GDD_v1.0.md#93-ánh-xạ-phím-và-tùy-chỉnh-điều-khiển)
là mapping duy nhất. Asset runtime được sinh từ bảng, có source hash và công cụ check
drift. Movement theo master prompt; action binding vẫn đề xuất. Không chép bảng vào docs.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-01**: Hai dev có thể theo cùng quickstart để mở/chạy cùng project, 0 bước tạo project mới.
- **SC-02**: Hai slot nhận đúng input riêng từ một thiết bị; 0 primary press lặp khi giữ;
  0 held còn sau mất focus hoặc đổi context.
- **SC-03**: Sau 20 lần reset chỉ session mới nhận input; bản Windows hiển thị boot marker.
- **SC-04**: Mọi Must foundation có task, test và trạng thái/evidence; 0 claim Pass chưa chạy.

## Acceptance Test Design

| TC ID | FR/NFR | Mục tiêu | Level | Tiền điều kiện | Dữ liệu | Bước chạy | Expected | Actual | Status | Evidence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| TC-29 | FR-17/20; NFR-05 | Cấu trúc, DAG, meta, KB drift | static | Source | Project | tools/verify-foundation.ps1 | 0 lỗi | Chưa chạy | Not tested | Chưa có |
| TC-30 | FR-17/20 | Resolve/compile, core | Editor/EditMode | Editor baseline | Fixture source | tools/unity.ps1 EditMode | Compile sạch; XML >0 test, không fail/skip | Chưa chạy | Not tested | Chưa có |
| TC-31 | FR-18; NFR-04 | Shared keyboard, edges, contexts | EditMode integration | Input System | KeyboardState synthetic | SharedKeyboardInputTests | Slot/edge/context đúng | Chưa chạy | Not tested | Chưa có |
| TC-32 | FR-18; NFR-04 | Focus/context/device clear | EditMode + PlayMode/manual focus | Editor | Giữ phím | Test + Alt-Tab sandbox | Held=0; không tự resume | Chưa chạy | Not tested | Chưa có |
| TC-33 | FR-19/20; NFR-02 | Boot và 20 lifecycle reset | PlayMode | Editor | Hai scenes | FoundationLifecycleTests | Một session; state/listener cũ hết | Chưa chạy | Not tested | Chưa có |
| TC-34 | FR-17/19; NFR-04 | Build scene và chạy Windows | build + smoke/manual | Editor + Windows module | Bootstrap/sandbox | BuildWindows; SmokeWindows; chạy visible offline | marker; exit 0; hiển thị 2D | Chưa chạy | Not tested | Chưa có |
| TC-35 | FR-19 | Lỗi fixture/mapping | EditMode + PlayMode | Editor | Thiếu/sai fixture | Config tests | Báo lỗi rõ; session null | Chưa chạy | Not tested | Chưa có |
| TC-36 | FR-17; NFR-05 | Tooling lỗi sớm | tooling | PowerShell | Editor thiếu/sai | tools/unity.ps1 | Exit 2, log; không mở sai Editor | Chưa chạy | Not tested | Chưa có |

TC-16/17/28 gốc chỉ liên quan nguồn thiết kế, chưa được nghiệm thu toàn bộ từ test nền.

## Assumptions and Open Decisions

Clarify không cần: scope/stack đã được user chốt; chọn patch phát hành chính thức,
ghi rõ pinned khác installed. Không tự cài/nâng toolchain. Giờ nhóm thật, ngày bắt đầu,
model bàn phím, cross-review và phê duyệt action keys vẫn chưa có; không cản source
foundation nhưng chặn acceptance tương ứng. Không đổi constitution.
