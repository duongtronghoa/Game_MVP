# Asset register và compatibility audit

Ngày2026-11-13. Giữ AST-01..06 của GDD§17.10. Status nguồn/file/license/export/
Unity integration là các cột độc lập; không coi ứng viên trong GDD là asset đã dùng.
Owner mọi AST là Dev B, reviewer Dev A; chưa có chữ ký review/quyền nội bộ.

| ID / mục đích | Nguồn/tác giả/version/license | File thực / thông số / nơi lưu | Trạng thái và fallback / QA |
| --- | --- | --- | --- |
| AST-01 nhân vật4slot | GDD đề xuất Kenney Tiny Dungeon1.0; nguồn chưa mở lại phiên này | src SimulationView tạo sprite bằng code,32px/PPU32; không có imported sprite | Gói Kenney chưa tải/tích hợp; quyền artwork nội bộ cần xác nhận. Fallback hình học có nhãn slot; Q18 |
| AST-02 floor/wall/crate | GDD đề xuất Tiny Dungeon; không nhận CC0 của file chưa kiểm | Sprite procedural trong SimulationView; context đích16px/PPU16/Point/None | Không đổi art direction; compatibility/16px migration chưa làm; Q01/Q18 |
| AST-03 bomb/flame/reactions | Code nội bộ + PixelFX0.3.0 candidates dưới đây | Local source có,4sheet PNG/JSON xuất thử trong artifacts/master-prompt-v3/pixelfx | Local license đọc; export/check đạt; chưa Unity import/timing/hitbox/pivot verify; Q07/Q18 |
| AST-04 SFX | GDD đề xuất Kenney Digital Audio1.0, chưa kiểm lại archive | src/Assets/Audio chỉ README; chưa file audio | Proposed,không có sample rate thực. Đích WAV PCM44.1kHz/16bit mono là đề xuất. Fallback SFX tự tổng hợp có quyền rõ; Q13/Q18 |
| AST-05 font tiếng Việt | GDD đề xuất Noto Sans/OFL; chưa tải/kiểm lại file | DebugHUD dùng engine GUI,không có font file được khóa hash | Chưa kiểm glyph/embedding license; không đóng gói font OS/gallery. Fallback font engine sau kiểm quyền và dấu; Q18 |
| AST-06 music tùy chọn | Chưa chọn tác giả/gói/quyền | Không file thực | Deferred, không nhạc là fallback; không thay SFX Must; Q18 |

Ứng viên bên ngoài chưa tích hợp không được đưa vào Credits build như tài nguyên
đã dùng. [CREDITS](../../CREDITS.md) hiện ghi tool đã dùng xuất thử và nguồn nội bộ
chưa chốt quyền. Source page Kenney/Noto của GDD là lịch sử, không được ghi
“verified ngày2026-11-13” khi chưa truy cập lại gói/file.

## PixelFX pipeline đã thực thi

Checkout local `tools/pixelfx`, package0.3.0, revision
`a84159688af3ca37a4be05a0d422b94451b2e24e`; source công bố
[patch-gg/pixelfx](https://github.com/patch-gg/pixelfx) từ README local, chưa kiểm
remote hiện tại. Có LICENSE MIT (copyright2026 Patch/Hugo Duprez), NOTICE ghi
adaptations Sprite Fusion/Hollow Crown. `gallery/fonts/NOTICE.md` ghi Patch Pixel
**All rights reserved, không thuộc MIT**; không dùng font đó trong game.

LICENSE SHA256 `553C30B19CB6DC6F717885E3F1C96CE905085399F82645A2AB14A7671A3EB48F`.
NOTICE SHA256 `2F55A853D19896CA41AF3D35A47324EC51C1A07A23D90266B0691F2564D89716`.
License source local đã đọc; chưa chứng minh quyền cho mọi derivative/export bằng
một nhãn MIT toàn gallery. Khi phân phối cần kèm license/notice đúng file dùng.

| AST-03 candidate | SHA256 source .js | Frame canvas / frames / rate | Kết quả thực / hạn chế |
| --- | --- | --- | --- |
| explosions/barrel-explosion | C236B304E8333DE82B770D839FFCC0925C78F95F7A25DC6C185F7D848D4A7DA3 |300×240 /157 /30FPS | Export/check Pass; hoạt ảnh5.2s có thùng/chờnổ, không khớp flame 30 tick/.5s nếu gắn nguyên sheet |
| ice/frost-nova |6A3D7A4E08B7E2329B70332B22FC4B31C2E8A01CFE6DC437CA1086DD62730394 |288×192 /103 /30FPS | Export/check Pass; hiệu ứng vòng, chưa là Shatter4ô chữX; cần crop/adapt có kiểm hitbox feedback |
| lightning/chain-lightning |2E5CD0818E7B7DEB6592839FEF34996643951B2F1F8EC5CB5DC7AA6D22292EAB |248×104 /55 /30FPS | Export/check Pass; không biểu diễn sẵn topology floodfill nước |
| holy/divine-shield |2852DEEC2089497BB8875D5A8C3DCE37899FC5E19DABE68E34D1663F7358B2CB |88×84 /72 /30FPS loop | Export/check Pass; pivot/scale/duration theo shield gameplay chưa tích hợp |

Đã xem contact sheets cả4: đọc được motif lửa/băng/điện/khiên; canvas lớn khác
tile 16 px. Không gắn ảnh minh họa với collider hoặc dùng độ dàianimation quyết
định hazard. PPU/pivot/sorting/alpha/crop và timing phải thử trong Unity trước
integration. Không có asset mới nào được chép vào game trong nhiệm vụ này.

Lệnh chạy từ `tools/pixelfx/`:

```powershell
node tools/check.mjs explosions/barrel-explosion ice/frost-nova lightning/chain-lightning holy/divine-shield
node tools/render.mjs explosions/barrel-explosion ice/frost-nova lightning/chain-lightning holy/divine-shield --sheet --no-actor --seed 1 --out ../../artifacts/master-prompt-v3/pixelfx
```

Check exit0: `4 effects: 4 pass, 0 fail, 0 with warnings`. Export lần đầu EPERM
trong sandbox; chạy lại được cấp quyền exit0, tạo4 PNGsheet+4 JSON và4 contact.
Đây là **tool/export Pass**, không QA-Q18 game Pass. Output ignored ở artifacts/.

Trước sử dụng trong build: gitlink/.gitmodules đã được merge vào `main` cục bộ
ở commit `03441f0`; task B12 vẫn cần kiểm clean clone, lưu source/derived
manifest+hash, kèm LICENSE/NOTICE, adapt theo tile/timing và test Unity. Nếu cần
chọn/thay bộ khác phải ghi nguồn/quyền/effort; không tự giảm gameplay để vừa VFX.
