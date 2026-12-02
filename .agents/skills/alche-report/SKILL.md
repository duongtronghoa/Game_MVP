---
name: alche-report
description: "Viết hoặc rà soát báo cáo KTPM/GDD/TDD Alche-Boom bằng tiếng Việt từ yêu cầu, artifact và bằng chứng thật. Dùng cho tổng hợp báo cáo, truy vết, nguồn và audit trước bàn giao; không dùng cho mọi thay đổi code hoặc chỉ để chạy test."
---

# Báo cáo và audit tài liệu Alche-Boom

Đường dẫn mô tả tính từ root repo. Đọc yêu cầu báo cáo, [master prompt](../../../References/Alche-Boom_Master_Prompt_v2.md),
[GDD v1.0](../../../References/Alche-Boom_GDD_v1.0.md), [constitution](../../../.specify/memory/constitution.md)
và artifact/evidence liên quan thực có. Khi cần theo mẫu, đọc
[mẫu GDD DOCX](../../../References/06.0c.%20GDD_Mau_Thong_Nhat_Tieng_Viet.docx).
Mẫu chứa ví dụ Lantern Keepers; chỉ dùng cấu trúc/hướng dẫn, không lấy Unity,
gamepad, thông số, thị trường hoặc nhân sự minh họa làm dữ kiện Alche-Boom.

## Xác định phạm vi và nguồn

Lập danh sách tài liệu đã đọc/còn thiếu. Repo đã có GDD v1.0 dạng Markdown và
DOCX, khác với báo cáo cũ trước v1.0 chưa được cung cấp. Kiểm tra trạng thái repo
ở thời điểm làm việc, tránh lặp nhận định kiểm kê lịch sử của GDD như trạng thái
hiện tại. Đề bài/rubric, source game, build, hardware và asset có thể vẫn thiếu.

Phân biệt đã xác minh, suy luận có căn cứ, giả định cần xác nhận và chưa kiểm
chứng. Tách trạng thái thiết kế Đề xuất/Đã duyệt khỏi trạng thái triển khai và
test. `References/Alche-Boom_Verification.json` là bản ghi kiểm tra tài liệu/mô
hình độc lập trước đó; nó không phải source/test game và không chứng minh vừa tái
chạy. Có thể trích nội dung với nguồn và giới hạn, không nâng thành thực nghiệm game.

## Tổng hợp theo nhiệm vụ

- Viết tiếng Việt, giữ identifier/API/class tiếng Anh khi cần. Tách gameplay quan
  sát được trong GDD khỏi chi tiết triển khai của TDD. Giữ KB-01/CFG-01 là nguồn
  chuẩn được tham chiếu; không sao chép thành nhiều bảng tự sửa độc lập.
- Khi được yêu cầu báo cáo hoàn chỉnh, thực hiện các phần master prompt yêu cầu:
  scope/MVP/MoSCoW; thẩm định lý thuyết/công thức; FR/NFR/TC và trace; architecture/
  patterns/contracts; bot/safety nếu thuộc scope; input; AST/license/Credits;
  kế hoạch Dev A/B bốn tuần; test/evidence; risks/fallback; build/handover; nguồn;
  executive summary, change log, điểm chưa xác minh và Double-Check audit.
  Nếu chỉ sửa một mục, cập nhật phần đó và các liên kết bị ảnh hưởng, không tạo
  lại toàn bộ báo cáo hoặc giả định mọi phần khác vừa được kiểm chứng.
- Dẫn nguồn sơ cấp đã đọc cho luận điểm chuyên môn khi xác minh chúng; ghi tác
  giả, tên, năm, URL/DOI và phạm vi hỗ trợ thật. Thiếu nguồn thì ghi khoảng trống,
  không bịa trích dẫn hoặc coi nguồn được GDD liệt kê là đã mở lại ở phiên này.
- Giữ kết quả thật có môi trường, revision/config, procedure, actual và evidence.
  Test mới thiết kế là Not tested. Số giờ, ngưỡng NFR, cảm giác chơi và tính khả
  thi chưa đo phải có nhãn/điều kiện; không kết luận khả thi tuyệt đối.

## Audit trước bàn giao

Đối chiếu FR/NFR → module/decision → task/owner → TC → kết quả/evidence → mục báo
cáo hai chiều. Kiểm tra ID không trùng nghĩa/mồ côi, đủ Must-have, scope người/
bots, thống nhất KB/CFG, contracts theo stack thật, effort không tính trùng,
reserve 20–25% từng tuần và lịch review chéo. Không tự ký thay Dev A/B.

Nêu mâu thuẫn có nguồn/vị trí, tác động và đề xuất sửa; cập nhật các phần đã được
ủy quyền để nhất quán. Đổi Must-have hay quyết định còn mở phải giữ trạng thái
chờ quyết định; tiếp tục phần độc lập thay vì giả phê duyệt. Bảng audit có Check
ID, Pass/Fail/Not verified, evidence mục/ID và hành động còn lại; không tick toàn
Pass khi thiếu code/rubric/test. Pass tài liệu không phải Pass game.

Bàn giao báo cáo/đoạn sửa theo định dạng người dùng yêu cầu, change log đủ nghĩa,
điểm chưa thể xác minh và bước tái kiểm. Nếu nhiệm vụ tạo/sửa DOCX/PDF, dùng skill
artifact tương ứng khi khả dụng để render/kiểm layout trước khi giao file;
không nhận đã kiểm bố cục nếu chỉ trích xuất text. Chưa xác nhận engine thì nêu
build/run còn thiếu, không chèn lệnh engine suy đoán để làm báo cáo trông đầy đủ.
