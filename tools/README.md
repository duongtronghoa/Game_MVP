# Công cụ và project đích

| Công cụ | Đích/phạm vi | Evidence |
| --- | --- | --- |
| speckit.ps1 | Wrapper ghim CLI, artifact specs/ | docs/SPECKIT-WORKFLOW.md |
| sync-kb01.ps1 | GDD KB-01 lịch sử → input JSON foundation | -Check không migrate sang context |
| verify-foundation.ps1 | Static/core của Unity/AlcheBoom | artifacts/foundation/static/ |
| unity.ps1 | Foundation6000.3.27f1: EditMode/PlayMode/BuildWindows/SmokeWindows | Không điều khiển src/ |
| inspect-reference-map.ps1 | ASCII map/số học trong tài liệu, không phải test game | Dùng -ReferencePath Game_context.md; reward example là fixture lịch sử, không chứng minh reward context |
| pixelfx/ | Submodule v0.3.0, gitlink a84159688af3ca37a4be05a0d422b94451b2e24e ở commit 03441f0 trên main cục bộ | Source/license local có; clean clone chưa kiểm |

PixelFX công bố tại [patch-gg/pixelfx](https://github.com/patch-gg/pixelfx).
Không chép gallery/font vào game. Trước integration cần verify clean clone;
giữ LICENSE/NOTICE, xem docs/assets/asset-register.md. Không cài lại/upgrade CLI.
