# Quickstart validation

Theo [setup](../../docs/unity-setup.md), [baseline](../../docs/technical-baseline.md).

```powershell
.\tools\sync-kb01.ps1 -Check
.\tools\verify-foundation.ps1
$env:UNITY_EDITOR_PATH = 'C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Unity.exe'
.\tools\unity.ps1 -Action EditMode
.\tools\unity.ps1 -Action PlayMode
.\tools\unity.ps1 -Action BuildWindows
.\tools\unity.ps1 -Action SmokeWindows
```

Expected: static 0 lỗi; XML tests >0 và không fail/skip; Windows64 build có cả hai
scenes; smoke log marker/exit 0. Batch smoke không thay manual visible/offline.
Chạy Bootstrap → sandbox; mở sandbox trực tiếp cũng hoạt động. Xem từng slot,
short tap/hold/release, context, Alt-Tab; focus về vẫn suspended, Resume rồi nhả/nhấn.
Kiểm disable/enable và reload. Hardware TC-17 cần người nhấn, model/layout/kết nối,
OS/build và tổ hợp theo GDD. Actual/evidence ghi verification, không sửa lịch sử GDD.
