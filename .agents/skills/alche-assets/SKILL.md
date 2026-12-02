---
name: alche-assets
description: "Lập hoặc rà soát asset register, nguồn/license, khả năng tích hợp và Credits cho Alche-Boom. Dùng khi chọn, thay hoặc đóng gói sprite, font, SFX, nhạc; không thay art direction hay tạo asset nếu nhiệm vụ chưa yêu cầu."
---

# Quản lý tài nguyên và Credits

Đường dẫn mô tả tính từ root repo. Đọc [GDD](../../../References/Alche-Boom_GDD_v1.0.md)
§8, §10, §13.4, §17.10, [master prompt](../../../References/Alche-Boom_Master_Prompt_v2.md)
phần Asset Register và [constitution](../../../.specify/memory/constitution.md).
Kiểm tra manifest, file thật và phạm vi phân phối nếu đã có. AST-01–06 trong GDD
là ứng viên thiết kế; nguồn đã đọc không đồng nghĩa archive đã được tải hoặc tích hợp.

## Kiểm tra theo tài nguyên thực dùng

1. Tra AST hiện có trước tạo ID. Xác định mục đích, ưu tiên và tiêu chí tương thích:
   kích thước ô/điểm neo/animation, alpha/import, glyph tiếng Việt, hoặc audio format/
   sample rate/bit depth/channels/loop theo loại. Mục tiêu thiết kế khác metadata
   file thực; ảnh preview không chứng minh bộ frame hay coverage font.
2. Mở nguồn chính xác của nhà cung cấp/tác giả và điều khoản áp dụng cho đúng gói/
   version. Ghi URL, ngày kiểm, tác giả, tên/version, file/hash khi có, license,
   attribution và quyền chỉnh sửa/phân phối theo điều khoản. Nếu không truy cập/
   không xác định được, ghi Unverified và bước xác minh, không đoán từ gói khác.
3. Khi nhiệm vụ có yêu cầu tải/thử, kiểm tra archive và license/readme kèm file
   cụ thể trước phụ thuộc. Phân biệt source page verified, license file verified,
   downloaded, compatibility tested và integrated. Không dùng một nhãn verified
   chung che các bước chưa làm. Lưu bằng chứng nguồn/license phù hợp với manifest.
4. Không tự gán MIT/CC0 cho sprite, font, âm hoặc tài nguyên tự tạo. Với tác phẩm
   nội bộ, ghi tác giả và thỏa thuận quyền thực, chưa có thì giữ chưa xác nhận.
   Với font, kiểm tra nghĩa vụ kèm copyright/license và điều kiện khi sửa/đặt tên;
   không tự đóng gói font hệ điều hành làm fallback.
5. Sau khi stack được xác nhận và task yêu cầu tích hợp, thử asset rủi ro sớm:
   font có dấu/cắt chữ, sprite đúng vùng nổ, animation không sai timing, SFX không
   clipping/voice chồng. Chưa có engine thì chỉ ghi khả năng đã kiểm chứng bằng
   công cụ hiện có; chưa được ghi integrated hoặc engine-compatible.
6. Chọn fallback có nguồn/quyền rõ, giữ luật gameplay và Must-have. GDD đề xuất
   hình học tự tạo khi sprite không phù hợp; không nhạc chỉ phù hợp AST-06 tùy
   chọn, không mặc nhiên bỏ SFX bắt buộc. Không lấy reserve kiểm thử cho asset mới.

## Đầu ra

Cập nhật register/Credits đúng phạm vi yêu cầu; dùng bảng hoặc thẻ đủ trường:
AST ID, tên/loại/mục đích, nguồn, tác giả, gói/version, license và bằng chứng,
quyền/attribution, thông số thực, vị trí lưu, owner, trạng thái từng bước, fallback,
lịch đánh giá/tích hợp và TC. Phần chưa biết ghi rõ Proposed/Unverified hoặc Deferred.

Credits và thư mục license của build phải khớp file/hash thực dùng, không tự ghi
ứng viên chưa tích hợp như đã dùng. Gắn TC-26 hoặc TC tương ứng; nêu asset còn chặn
đóng gói và việc cần làm, không tuyên bố giấy phép đã kiểm ở phiên này chỉ vì GDD
báo đã mở nguồn ở phiên trước. Skill này không tự cấp quyền mua, phát hành hoặc
thay đổi thỏa thuận sở hữu.
