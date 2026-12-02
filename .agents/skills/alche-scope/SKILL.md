---
name: alche-scope
description: "Chốt hoặc rà soát MoSCoW, MVP, FR/NFR và kế hoạch effort/phụ thuộc của Alche-Boom cho Dev A/B trong bốn tuần. Dùng khi thay đổi scope hoặc roadmap; không thay cơ chế sinh artifact của Spec Kit."
---

# Phạm vi và kế hoạch Alche-Boom

Các đường dẫn mô tả trong skill tính từ root repository. Đọc yêu cầu hiện tại,
[constitution](../../../.specify/memory/constitution.md), [master prompt](../../../References/Alche-Boom_Master_Prompt_v2.md)
và các mục liên quan trong [GDD](../../../References/Alche-Boom_GDD_v1.0.md):
§0.3–0.4, §14, §17.3–17.4, §17.11–17.13. Đọc spec/decision mới hơn nếu đã có.

## Cách xử lý

1. Tách ràng buộc nguồn, đề xuất thiết kế, quyết định được xác nhận và bằng chứng
   triển khai. Arena/DEC-01, CFG-01, KB-01 và ngân sách 160 giờ trong GDD là đề xuất;
   không coi việc tồn tại GDD là phê duyệt. Giữ quyết định trực tiếp mới của người dùng.
2. Xác định một core loop có thể nghiệm thu. Lập MoSCoW với lý do, effort, rủi ro,
   acceptance; mỗi mục ngoài MVP có trigger, effort bổ sung và điều kiện dừng.
   Không tự mở lại các ý tưởng Deferred thành Must-have hoặc âm thầm bỏ Must-have.
3. Bảo toàn PC offline/bàn phím, tối đa hai người thật và hai bots, tổng không quá
   bốn. Đối chiếu năm cấu hình đề xuất ở GDD §1.6; cấu hình không hỗ trợ phải được
   ghi rõ cùng căn cứ quyết định. Chưa chọn engine khi TR-01/DEC-03 còn mở.
4. Tra ID toàn repo trước khi thêm. Khi đưa FR từ GDD vào spec, giữ ID và nguồn,
   chỉ rõ artifact định nghĩa chuẩn để các bản tham chiếu không tự thay đổi khác nhau.
   Mỗi FR có nguồn, tiền điều kiện, màn hình, thay đổi trạng thái, MoSCoW,
   owner/reviewer, dependency, acceptance đo được và TC. NFR có cách đo/môi trường/
   ngưỡng; ngưỡng chưa duyệt được ghi là đề xuất.
5. Ước lượng theo person-hours và độ khó, không theo số task. Hỏi/ghi giả định về
   giờ khả dụng, ngày bắt đầu và ngày nghỉ. GDD giả định 5 ngày × 4 giờ mỗi người
   mỗi tuần: 160 giờ nhóm, gồm 120 giờ công việc và 40 giờ chất lượng; chưa có actual.
   Không cộng những giờ này lần nữa theo từng FR hoặc cấp bốn tuần mới cho mỗi feature.
6. Chia M1–M4 và block có output riêng cho A/B, input, dependency, deadline nội bộ,
   reviewer, acceptance và giờ. Dành 20–25% tổng năng lực từng tuần cho review/
   tích hợp/sửa lỗi/regression, tránh tính trùng hoặc dùng reserve cho feature mới.
7. Phân loại dependency Blocking/Non-blocking/External; chỉ rõ API/deliverable,
   owner và mock/stub giảm chờ. Khi trễ, nêu actual/critical path, bỏ Could rồi
   điều chỉnh Should trước; đổi Must hoặc deadline cần quyết định có căn cứ.

## Đầu ra và kết nối Spec Kit

Cập nhật đúng scope/FR/NFR/roadmap/risk đang được yêu cầu, kèm quyết định còn mở và
liên kết TC/deliverable. Không tạo lại spec/plan/tasks trùng với artifact hiện có;
dùng các bước trong [workflow](../../../docs/SPECKIT-WORKFLOW.md) khi nhiệm vụ cần.
Kiểm tra mọi Must có owner, reviewer khác người viết, TC và lịch thực hiện; số giờ
phải cộng đúng và không vượt capacity đã xác nhận. Gate chưa được đánh giá/test
chưa chạy không được gọi Pass. Thiếu thông tin chỉ chặn phần phụ thuộc; tiếp tục
phân tích độc lập và hỏi câu có ảnh hưởng thực sự đến quyết định tiếp theo.
