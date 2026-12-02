# CR-API-01 — C# foundation contract

2026-10-28, Proposed for cross-review; source chưa Unity compile. Before: GDD
§12.7/17.6 là operation logic. After: API dưới đây tại
`Unity/AlcheBoom/Assets/_Project/Scripts/`. Owner Contracts/Simulation/Bootstrap Dev A;
Controllers/Presentation Dev B; reviewer người còn lại. Agent không thay cross-review.
Ảnh hưởng Controllers/Bootstrap/View/tests; chưa có caller gameplay để migrate.
Review schema dự kiến 2h trong reserve M1.

| Port/file | Caller | Input → output; điều kiện | Side effect/error/ownership |
| --- | --- | --- | --- |
| `IInputSource.ReadInputs(long sampleTick): InputFrame`, Contracts/FoundationContracts.cs | Bootstrap/tests | Tick ≥0 | Consume cạnh; sai tick ArgumentOutOfRangeException; không sửa simulation |
| `SetContext(InputContext context): void` | Bootstrap/UI | Menu/Gameplay/Results | Enum sai từ chối; disable/clear/suppress held |
| `Suspend(): void`, `Resume(): void` | Focus/Resume UI | Idempotent | Suspend khóa maps; resume tường minh |
| `Dispose(): void` | OnDisable | Gọi lặp được | Tháo action/device callbacks, hủy owned asset; dùng sau dispose ObjectDisposedException |
| `IFoundationSimulation.Commit(InputFrame frame): FoundationSnapshot` | Bootstrap | Diagnostic frame | State private Simulation/FoundationSimulation.cs; revision tăng |
| `ReadSnapshot(): FoundationSnapshot` | Bootstrap/tests | Không tham số | Thuần; value copy không giữ mutable state |
| `FoundationSession.StartSession(TextAsset bindings): bool` | OnEnable/tests | Generated KB JSON + Keyboard.current | Không nhân session; false/Error khi config sai |
| `FoundationSession.StopSession(): void` | OnDisable/Destroy/tests | Không tham số | Dispose input/Unbind view; bỏ state; idempotent |
| `FoundationDiagnostics.Present(FoundationSnapshot snapshot): void` | Bootstrap | Snapshot commit | Chỉ hiển thị; context/resume callback inject qua Bind, tháo qua Unbind |

Main thread only. Không global mutable state/service locator/event bus. Controller
sở hữu cloned InputActionAsset, không sở hữu Keyboard inject. Bootstrap sở hữu
session. Presentation không tham chiếu Simulation, chỉ nhận value và callback.
Ví dụ: `view.Present(simulation.Commit(input.ReadInputs(sampleTick)));` Không reenter Commit.

| Operation GDD | Ánh xạ |
| --- | --- |
| ReadInputs | Port thực ở trên; asset sinh từ KB-01 |
| ReadSnapshot | Diagnostic value, chưa WorldSnapshot |
| ValidateMatch/StartRound/StepRound | Deferred sang core feature |
| TryPlaceBomb/ForecastDanger/FindEscape | Deferred; không combat/chain/AI |
| PauseResume | Chỉ input Suspend/Resume; chưa clock round |
| CommitEvents | Deferred; chưa game events, input subscriptions có dispose thật |

Đổi interface cần before/after, callers, migration, units/ownership, effort, task/TC
ảnh hưởng và developer khác review trước merge. Regression TC-29–35; TC-16/28 gốc
chỉ tham chiếu phần liên quan, không được nhận đầy đủ Pass từ diagnostic.
