# Feature Specification: Simulation tick and input handoff

**Feature Directory**: `specs/002-simulation-tick-handoff`
**Feature Branch**: `002-simulation-tick-handoff` (dựa trên `001-unity-project-foundation`)
**Created**: 2026-10-29 | **Status**: Draft proposal; planning only, chưa implement

**Artifact status, 2026-11-07**: Có spec nháp và checklist yêu cầu; `plan.md`
chỉ ghi trạng thái chờ lập kế hoạch. Chưa có research/data-model/CR-API-02,
tasks, analysis hoặc verification cho feature 002. Commit/push theo feature không
nghiệm thu thiết kế hay cho phép triển khai runtime.
**Input**: Áp dụng ý tưởng phù hợp của tài liệu tham khảo thành feature tiếp theo,
giữ source foundation và gameplay baseline. Yêu cầu hiện tại cho phép lập artifact,
không cho phép tự triển khai feature/gameplay.
**Sources**: [reference-adaptation](../../docs/reference-adaptation.md) §3/8/9;
GDD §4.2/4.3/17.6; foundation001; constitution draft0.1.0; user 2026-10-29.

## Scope and MoSCoW

Đầu ra tương lai là clock/input handoff có diagnostic chứng minh nhận cạnh đúng
một lần khi render và simulation khác nhịp. Chưa có game loop có Actor/map/bomb.
Must ở bảng này là tiêu chí của **feature ứng viên**, chưa phê duyệt gameplay rộng hơn.

| Capability | MoSCoW | Lý do | Effort đề xuất | Rủi ro | Trigger/dừng |
| --- | --- | --- | --- | --- | --- |
| Clock và input transport | Must trong002 | Chặn tích hợp tick/input sau | 10h công việc | Consume sai nhịp, backlog | Sau foundation gate; không đổi luật |
| Diagnostic view/migration/tests authoring | Must trong002 | Quan sát và regression | 4h công việc | Dual consumer; session leak | Giữ test001, không thay bằng test mới |
| Review/integration/regression | Must trong002 | Evidence thật | 4h reserve | Thiếu Editor/reviewer | Không chuyển reserve thành feature |
| World grid/combat/AI/round timer | Won't trong002 | Gameplay cần feature/scope riêng | 0h cấp ở002 | Scope creep | Quyết định core loop/CFG trước feature sau |
| Buffer bomb đến actor-ready, half-step/grace/overlap | Won't trong002 | Đổi luật GDD | 0h cấp | Forecast/AC đổi | CR riêng trước phần phụ thuộc |
| URP/gamepad/profiles/elements/F1 | Won't trong002 | Ngoài baseline hoặc scope | 0h cấp | Toolchain/keys/effort | Không nhập từ code tham khảo |

Giữ phạm vi sản phẩm:1 người+1/2bot;2người;2người+1/2bot, tổng≤4 Actor.
002 chỉ kiểm hai input slot; không coi đó là test toàn cấu hình trận.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Không mất/lặp cạnh ở biên tick (Priority: P1)

Dev B theo dõi journal và tick consumers khi đổi lịch render.
**Why this priority**: Tránh đưa drain theo render vào gameplay clock.
**Independent Test**: TC-37/38/39/40.

**Acceptance Scenarios**:

1. **Given** nhiều lần render chưa đủ một tick, **When** nhận press/release,
   **Then** batch còn pending và được giao đúng một lần ở tick kế commit.
2. **Given** một render có ba tick đến hạn, **When** consumer chạy,
   **Then** edges chỉ giao tick đầu; Held được đọc ở cả ba, không nhân primary press.
3. **Given** hai tap nhận qua callbacks và hai slot, **When** peek/ack,
   **Then** giữ sequence/slot/press-release; peek lặp cùng tick không mất/lặp batch.
4. **Given** đổi context/focus/session, **When** tiếp tục,
   **Then** không replay batch cũ, không tự resume hoặc biến phím giữ thành press mới.

### User Story 2 - Diagnostic chạy bằng clock độc lập render (Priority: P1)

Dev A thấy tick/revision/held/edge counters và backlog mà view không sửa state.
**Why this priority**: Có bằng chứng tích hợp trước grid/combat.
**Independent Test**: TC-37/38/41/42/43/44.

**Acceptance Scenarios**:

1. **Given** cùng tổng thời gian fixture và tick-assigned trace, **When** đổi lịch
   render30/60/120, **Then** tổng tick và số edge đã ack đúng oracle; không khẳng định
   mọi input vật lý rơi cùng tick ở mọi FPS.
2. **Given** pause5 giây wall-time, **When** resume tường minh,
   **Then** không cộng năm giây đó vào clock, không catch-up thành hàng loạt input.
3. **Given** catch-up vượt quota hoặc journal đầy, **When** xử lý,
   **Then** backlog còn thấy được; overflow/invalid input dừng rõ, không silent drop.
4. **Given** render lặp/reset20 lần, **When** xem snapshot,
   **Then** view chỉ đọc; session cũ không còn callback; smoke001 vẫn giữ ý nghĩa.

### Edge Cases

Zero/multi ticks; press-release-press trước consume; context đổi khi pending; focus
và device loss; ack tick sai/ack lặp; consumer fail; queue capacity+1; thời gian âm,
overflow số; backlog; snapshot cũ; directions đối nhau. Chưa chọn luật rẽ/movement.

## Requirements *(mandatory)*

### Functional Requirements

Scan toàn repo gồm References: FR-01–20/TC-01–36 tồn tại; source REF2.5/TC-29–32
khác nghĩa foundation. Cấp FR-21–23, TC-37–44; không đổi TC-29–36.

| ID | Mô tả | Nguồn | Tiền điều kiện | Kết quả màn hình | Thay đổi trạng thái | MoSCoW | Owner | Reviewer | Dependency | Acceptance | TC |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| FR-21 | Clock diagnostic theo thời gian, tick liên tiếp, bounded catch-up | User; GDD17.6; adaptation3 | Valid fixture, running diagnostic | Tick/backlog | Clock owned Simulation | Must002 | Dev A | Dev B | FR-17/20 | US2 AC1–3; không skip tick | TC-37/38/41/42 |
| FR-22 | Input System event handoff, một owner drain và ack theo tick | User; REF2.5§4.3 điều chỉnh | Một Keyboard, context hợp lệ | Slot/counter/pending | Journal/mailbox Controllers | Must002 | Dev B | Dev A | FR-18/21; CR-API-02 | US1 AC1–4; chỉ edge đã ack bị bỏ | TC-37–40/42/44 |
| FR-23 | Presentation chỉ đọc, epoch/lifecycle/mode migration rõ | User; GDD17.6; FR-19 | Snapshot commit | Revision/error/suspended | View không sửa simulation | Must002 | Dev A | Dev B | FR-21/22; foundation | US2 AC2–4; regression001 | TC-41/43/44 |

### Non-Functional Requirements

| ID | Mục tiêu | Đo/môi trường | Ngưỡng/trạng thái | TC |
| --- | --- | --- | --- | --- |
| NFR-05 | DAG/ownership, có evidence và review | Static + Unity baseline | Không core→engine; reviewer khác tác giả; chưa nghiệm thu | TC-43/44; TC-29 cũ |
| NFR-04 | Shared Keyboard/context/focus | Synthetic + manual tách | Không input stale; không nhận ghosting từ software | TC-40/44; TC-17 cũ |
| NFR-02 | Session reset, lỗi dễ hiểu | 20 reset/invalid fixture | Đề xuất acceptance002; không là soak/latency sản phẩm | TC-42/43/44 |

### Technical Constraints

Giữ TR-01–04 và [baseline](../../docs/technical-baseline.md). Một main-thread
coordinator; input Dynamic Update; không legacy input/gamepad. Không chọn rate
gameplay thay CFG-01. Giá trị60Hz/max4step/capacity64 là **fixture kỹ thuật đề xuất**
cho kiểm thử, không CFG-02 hoặc tuning được duyệt.

### Key Entities

Clock credits, tick index, epoch, ordered edge batch, Held snapshot, peek/ack token,
diagnostic snapshot. Input nhận được khác input đã hợp lệ gameplay; không có Actor
state, movement buffer hoặc BombState trong feature này.

## Keybinding Reference

[KB-01 GDD §9.3](../../References/Alche-Boom_GDD_v1.0.md#93-ánh-xạ-phím-và-tùy-chỉnh-điều-khiển)
duy nhất; generated JSON giữ nguồn/hash. Không thêm E/Period/F1 hoặc sửa action
đề xuất thành approved. API transition dùng action identifier, không bảng key mới.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-05**: 0 mất/lặp edge **đã capture hợp lệ** trong zero/multi-tick fixtures;
  giới hạn overflow báo rõ, không suy bảo đảm mọi input vật lý.
- **SC-06**: Với tổng1s fixture,60 tick commit theo oracle, không bỏ tick khi catch-up;
  pause interval không được cộng vào thời gian hoạt động.
- **SC-07**: 20 reset không dữ liệu/callback cũ; render-only đọc không consume edges
  hoặc tăng simulation revision.
- **SC-08**: 3/3 FR có task/TC; test001 vẫn giữ; runtime/review thiếu không ghi Pass.

## Acceptance Test Design

Tất cả dưới đây mới thiết kế: actual **Chưa thực thi**, status **Not tested**, evidence
**Chưa có**. Thiếu Editor hiện chặn future integration, không đổi test thiết kế thành Pass.

| TC | FR/NFR | Goal/level | Preconditions/data | Steps | Expected |
| --- | --- | --- | --- | --- | --- |
| TC-37 | FR-21/22 | Zero tick / unit+integration | Rate60 fixture; elapsedUs4000,4000,4000,4000,1000; press/release từ render đầu | Capture mỗi render; chỉ peek khi due; ack khi commit | Trước17ms có0 tick; sau17ms có1; edges pending rồi ack một lần |
| TC-38 | FR-21/22 | Multi tick / unit+integration | ElapsedUs50000; một press còn held; hai slot | Chạy3 ticks | Tick đầu edges một lần; tick sau edges rỗng, held giữ;0 duplicate primary |
| TC-39 | FR-22 | Order/multiplicity/ack / unit | Press-release-press cùng action, sequence1/2/3; fake consumer fail | Capture, peek hai lần; ack đúng/sai/lặp | Peek cùng tick trả cùng batch; order/multiplicity giữ; ack đúng một lần; failure không silent drain |
| TC-40 | FR-22; NFR-04 | Context/focus / integration | Pending hai slot và UI; đang giữ phím | Switch Menu/Gameplay/Results, suspend/device loss, focus về | Epoch cũ vô hiệu; UI không primary; suspended đến resume; fresh press sau release |
| TC-41 | FR-21/23 | Time partition/pause / unit+PlayMode | Lịch30/60/120 render có elapsedUs tổng1000000; rate60;5s paused | Replay fixture, resume, so tick/edge counts | 60 tick theo oracle; paused5s thêm0; cùng tick-stamped trace tái lập, không claim physical timing invariant |
| TC-42 | FR-21/22; NFR-02 | Backlog/overflow / unit | 250000us=15ticks; max4/frame; capacity64 edges; invalid time | 4 pump calls thêm elapsed0 sau call đầu; gửi65th edge/negative/overflow | Commit4+4+4+3; tick liên tiếp; full báo lỗi+halt, không ghi đè; invalid không mutate state |
| TC-43 | FR-23; NFR-05 | Read-only view / unit+PlayMode | Cached snapshot+pending edges;20reset | Read/render nhiều lần giữa tick; reset | Snapshot cũ không đổi, revision/queue không đổi khi đọc; không callback cũ |
| TC-44 | FR-22/23; NFR-04/05 | Migration / EditMode+PlayMode+manual | Editor baseline; old flag mode và new ordered mode; generated KB | Chạy tests001+002, sai-mode/double consumer, build/smoke001; physical riêng | Old API không giả ordered events; sai-mode bị từ chối rõ; không cycle; regression001 có evidence thật |

## Assumptions and Open Decisions

Không clarification cần thiết để lập thiết kế transport độc lập gameplay. Mode mới,
fixtures, peek/ack và clock policies là đề xuất kỹ thuật phải review trước code/merge.
Core loop/CFG-01, action keys, actual giờ, bàn phím và CR luật vẫn mở, không là tiền
đề phê duyệt qua feature002. Implementation chưa được yêu cầu. Foundation T014
import/compile/test/build và T016 review là prerequisites integration; T015 manual
vẫn mở ở gate riêng. Không ratify constitution, cài toolchain hoặc tạo subagents.
