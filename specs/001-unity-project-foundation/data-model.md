# Data model foundation

- `InputButtons`: raw flags Up/Left/Down/Right/Primary; chưa phân giải hướng hoặc đặt bom.
- `UiButtons`: hướng menu, Confirm/Back/Replay/Quit; không đổi GameState.
- `SlotInput`/`UiInput`: readonly structs với Held/Pressed/Released. Short tap có cả
  Pressed và Released, Held=0. Cạnh consume đúng một lần; clear bỏ cạnh cũ.
- `InputFrame`: SampleTick long ≥0, Context, Suspended, Player1/2, Ui; không Unity
  type/list mutable. SampleTick là lần sample diagnostic, không tick gameplay.
- `FoundationSnapshot`: frame copy + Revision; Simulation giữ private, ReadSnapshot
  thuần. Snapshot cũ vẫn đúng sau Commit/session reset.
- Tile/world/seconds chưa có consumer nên chưa tạo type giả. Feature grid phải
  dùng TileCoord nguyên, bounds từ map; đổi world chỉ ở Presentation. Không dùng
  Vector2 làm ô hoặc float seconds làm deadline tick.

Context Menu/Gameplay/Results chọn qua diagnostic UI; đổi context clear/suppress.
Focus/device loss suspend tất cả maps; focus trở lại cần Resume tường minh và
nhả/nhấn lại phím. OnEnable validate/start; OnDisable/OnDestroy dispose.
