# AST-01–05 và wireframe menu/HUD · Dev B tuần 1

27/11/2026 · Issue #5 · Owner Dev B, reviewer Dev A. Kế thừa register trong workspace và [GDD v1.0 §17.10](../../References/Alche-Boom_GDD_v1.0.md). GDD 2.7.2 §8.2 liệt kê nhóm bom/nổ, SFX/UI theo cách dễ hiểu thành các mã mới. Đề xuất giữ đúng nghĩa ID đã được truy vết trong §17.10, gồm AST-03 cho cả bom/lửa, AST-04 cho SFX và AST-05 cho font, rồi làm rõ cách diễn đạt trong lần review GDD. [GDD 2.7.2](https://github.com/NgocTien2005/Game-Development/blob/73e18636264ba71f1f5026027beebe6c4cde593b/References/06.0c.%20GDD_Mau_Thong_Nhat_Tieng_Viet.docx)

## Asset register

Thư mục trong bảng là vị trí **đề xuất** khi team chọn baseline src. Dev B chỉ chốt file và hash sau khi xem nội dung gói, quyền cụ thể và Unity import. Tất cả ứng viên bên ngoài dưới đây chưa được nhập vào game và chưa có kết quả tương thích Unity. AST-01–05 là Must-have theo register gốc.

| ID / mục đích | Nguồn và điều khoản đã kiểm trong phiên | Hiện trạng, đích lưu và tiêu chí thử | Fallback và TC |
| --- | --- | --- | --- |
| AST-01 · phân biệt P1/P2/B1/B2 | Kenney Tiny Dungeon 1.0. Đã kiểm trang, archive tải từ nhà cung cấp và CC0 trong License.txt. CC0 cho phép chỉnh sửa/phân phối, ghi nguồn tự nguyện. [Tiny Dungeon](https://kenney.nl/assets/tiny-dungeon), [CC0](https://creativecommons.org/publicdomain/zero/1.0/) | Tiles/ có 132 PNG 16×16, 74 có pixel trong suốt. Chưa chọn frame và chưa import. Đích src/Assets/Art/Characters: kiểm pivot, frame đứng/đi/bị loại và nhãn slot | Hình học tự tạo kèm nhãn slot, xác nhận tác giả/quyền phân phối nội bộ. TC-21/26 |
| AST-02 · sàn/tường/thùng | Cùng archive Tiny Dungeon 1.0 và điều kiện CC0 của AST-01. Ghi manifest riêng sau khi chọn file. [Tiny Dungeon](https://kenney.nl/assets/tiny-dungeon) | Đã kiểm kích thước tile. Đích src/Assets/Art/Environment: 16 px/16 PPU, Point, không nén, thử đọc loại vật cản ở 720p | Tile hình học có đường nét và provenance nội bộ, đợi xác nhận quyền. TC-05/19/26 |
| AST-03 · bom, nổ và vùng lửa | Source prototype nội bộ, quyền phân phối chưa xác nhận. Ứng viên PixelFX 0.3.0 (Patch/Hugo Duprez), gitlink a84159688af3ca37a4be05a0d422b94451b2e24e. Đã đọc LICENSE MIT và NOTICE local, license SHA-256 553C30B19CB6DC6F717885E3F1C96CE905085399F82645A2AB14A7671A3EB48F. Giữ copyright/license/notice của file thực dùng và xác minh quyền của hiệu ứng thích nghi trước khi xuất. [PixelFX](https://github.com/patch-gg/pixelfx/tree/a84159688af3ca37a4be05a0d422b94451b2e24e) | Sprite procedural 32 px/32 PPU trong prototype. Register cũ ghi bốn sheet đã xuất thử, chưa có Unity import. Đích src/Assets/Art/Combat: alpha/pivot đúng, vùng và thời điểm lửa theo snapshot/event đã commit. Độ dài sheet không cấp thời gian gây hại | Ô lửa, biểu tượng bom và timer tự tạo có provenance. Chốt tác giả/quyền trước đóng gói. TC-04/18/26 |
| AST-04 · tiếng đặt/nổ/bị loại/xác nhận UI | Kenney Digital Audio, trang công bố 1.0. Đã kiểm archive và CC0 trong License.txt. Chỉnh sửa/phân phối theo CC0, ghi nguồn tự nguyện. [Digital Audio](https://kenney.nl/assets/digital-audio), [CC0](https://creativecommons.org/publicdomain/zero/1.0/) | Có 62 Ogg Vorbis 44,1 kHz ngoài bản preview, gồm 47 mono và 15 stereo. Đích src/Assets/Audio/SFX. Chọn cue, nghe thử, đo peak và thử import trước khi quyết định định dạng đóng gói | Bốn cue tổng hợp nội bộ, xác nhận quyền tác giả/file. TC-18/26 |
| AST-05 · chữ Việt | Noto Sans, The Noto Project Authors. Đã khóa ứng viên TTF và OFL 1.1 cùng revision Google Fonts ghi upstream NotoSans v2.015. Phân phối font kèm copyright/OFL theo điều khoản của gói. [Font và OFL đã ghim](https://github.com/google/fonts/tree/8b0a1d0f5983c89bc2b93f1b5fb55f9e252744b5/ofl/notosans) | Kiểm cmap khớp mẫu tiếng Việt ở cả NFC và NFD. Đích src/Assets/UI/Fonts: thử Unity atlas, cách dấu hiển thị, chữ cắt ở 720p. Cỡ 18 px là đích thiết kế | Font engine hoặc font OFL khác sau khi xác minh license và glyph. Font Patch Pixel trong gallery có quyền riêng, theo NOTICE tại repo công cụ. TC-19/21/26 |

Trình tự đánh giá của Dev B: kiểm archive/license/hash → chọn file và fallback → thử import/crop/alpha/glyph/audio trên baseline đã chốt → Dev A review → ghi manifest file thật, source/derivative và kèm license đúng bản trong gói. Đối chiếu Credits và manifest trong TC-26. Không có build nào được nghiệm thu asset trong tuần này. Không cập nhật danh sách đã dùng khi các mục vẫn là ứng viên.

### Bằng chứng kiểm file ngày 30/11/2026

| File đã kiểm | SHA-256 |
| --- | --- |
| Tiny Dungeon ZIP | c109438ab06f65fd80f9b2686a4cf9c7c11dc64444b47333ec71d602f8bb5fc7 |
| Tiny Dungeon License.txt | 9f574a2f1f636a3db8a0665ba90212f34e2b5e61ecb533d77c05237766374111 |
| Digital Audio ZIP | 24e6ce28b76a6d8c89cff4d331e0965ff5c3de8a73c612028e9d363cc64e4f06 |
| Digital Audio License.txt | 654d24e000d1c3b2a1d2264151f49e273e8a26d24e26e9bffc2aeb48cea93815 |
| NotoSans[wdth,wght].ttf | bfb7bb691513f12e734dc346c03a03f784912432d7e3fa8e56efcf906fe86b3d |
| Noto Sans OFL.txt | cee9892f9f0cc8fe882c9e9537ee6a89621d86ee7ceaf70b02e2b2b1c25c061a |

Log và file gốc lưu trong artifacts/week-1-dev-b/asset-audit-2026-11-30. Python xác minh CRC của hai ZIP, kích thước/alpha PNG, metadata Vorbis và ký tự có glyph trong TTF. Mẫu “Tiếp tục · Hòa · Kết quả · Đã bị loại · Chơi lại · Đấu trường · Bắt đầu · Thoát về menu” có đủ 40/40 ký tự khác nhau ở NFC và 33/33 ở NFD, bỏ khoảng trắng. Đây là kiểm file. Kết quả Unity import, atlas, clipping, frame animation và asset trong build vẫn Not tested.

## Wireframe 1280×720

**Main Menu → Arena Setup → Running → Results**

```text
┌──────────────────────────────┐  ┌────────────────────────────────────────────┐
│ Alche-Boom                   │  │ Arena                         Thiết lập  │
│                              │  │                                            │
│  ▸ Đấu trường                │  │ P1  Đã gán    P2  Chưa tham gia             │
│    Cài đặt                   │  │ Bots  [1]     Số chỗ còn lại  2            │
│    Hướng dẫn                 │  │                                            │
│    Credits                   │  │ [Quay lại]                   [Bắt đầu]   │
│    Thoát                     │  │                                            │
│                              │  │ Dải gợi ý điều hướng lấy từ KB-01          │
└──────────────────────────────┘  └────────────────────────────────────────────┘

┌──────────────────────────────────────────────────────────────────────────────┐
│ P1  HP / Khiên  Bom 0/1         Đấu trường · 02:45          P2  HP / Khiên  │
│     Kỹ năng  Sẵn sàng                                      Bom 0/1 · CD    │
│                                                                              │
│             ┌────────────────────────────────────────────────┐               │
│             │              Sân chơi và nhãn slot             │    B1 / B2   │
│             │   Khi pause:  [Tiếp tục]  [Thoát về menu]       │    nếu có    │
│             └────────────────────────────────────────────────┘               │
│           Dòng trạng thái ngắn khi mất focus hoặc input bị lỗi               │
└──────────────────────────────────────────────────────────────────────────────┘

┌──────────────────────────────────────────────────────┐
│ Kết quả · Hòa                                        │
│ P1 / P2 / Bot theo slot · trạng thái cuối            │
│ [Chơi lại]                          [Về menu]         │
└──────────────────────────────────────────────────────┘
```

- Setup cho phép P1 + bots, hai người, hoặc hai người + bots theo scope tuần 1. Khi thiết lập không hợp lệ, hiển thị lý do cạnh Bắt đầu. Back quay đúng màn trước và giữ focus có thể thấy.
- HUD đọc snapshot đã commit. Slot có nhãn/icon ngoài màu. Khu vực giữa giữ sân đọc được ở 720p. Thời gian, HP/khiên, quota và cooldown lấy từ snapshot, ẩn trường chưa có dữ liệu hoặc chưa nằm trong mode. Results nhận kết quả Thắng/Hòa từ Simulation, một Replay cho một lần nhấn.
- Khi mất focus, hiển thị cửa sổ Tạm dừng và chờ Tiếp tục chủ động. Khi Overflow, hiển thị lỗi input và lựa chọn reset về trạng thái đã định. Help và các gợi ý phím lấy từ một KB-01 sinh tự động. Diagnostic có thể hiển thị context, epoch, Held hai slot, pending và lỗi từ [mock snapshot](../qa/week-1-dev-b-input-fixtures.md#mock-snapshot-cho-wireframe).
- Bản vẽ dùng các màn trong phạm vi tuần 1 để Dev A review bố cục và dữ liệu. Các dòng mock chưa có kết quả visual QA. Trace TC-19/21 cho layout/glyph, TC-40/43 cho lifecycle và snapshot.
