# Convergence — Unity project foundation

Ngày 2026-10-28. Đã kiểm prerequisites và đối chiếu spec/plan/tasks/constitution
với source, scene/settings/meta/tooling và evidence. Không extension hooks.
Kết quả: **tasks_appended**, chưa fully converged, chưa đạt M1/DoD/release.

Inventory: 4 FR, 4 SC, 9 acceptance scenarios; 10 quyết định thiết kế chính
(stack/render/input/tests/module/snapshot/lifecycle/Git/tooling/ownership),
5 principles constitution. Source foundation có đủ vùng theo plan, không thêm
combat/AI/map hoặc phê duyệt gameplay. Static/core đã thực chạy, engine chưa chạy.

| Finding | Gap | Severity | Source | Evidence | Work |
| --- | --- | --- | --- | --- | --- |
| F1 | partial | HIGH | FR-17–20; SC-01/02/03; US1/AC1/3; US2/AC1/2; US3/AC1/2/3 | Có source/11 test methods; thiếu Editor đúng patch, chưa UPM/Unity compile/tests/build/player | T014: import/canonicalize và toàn acceptance engine, nối T003–011 |
| F2 | partial | HIGH | FR-18; SC-02; US2/AC3; NFR-04 | Synthetic source chưa chạy; physical focus/input/TC-17 chưa có model/evidence | T015: manual visible/focus và hardware, nối T012 |
| F3 | partial | HIGH | NFR-05; Constitution III; CR-API-01; T013 | Không review chéo con người; chưa resolved baseline được hai dev cùng mở | T016: Dev A/B review và xác nhận onboarding, nối T013 |

3 partial/HIGH; không phát hiện missing source/contradicts/unrequested trong phạm
vi rà source. Đây không là khẳng định không lỗi compile/runtime. Không xóa/đổi
checkbox task cũ trong bước converge; append T014–016 tại Phase 6. Tasks authoring
T001/T002/T009 được đánh dấu ở implement trước converge; các task source còn lại
giữ mở vì acceptance phụ thuộc Editor/review. Không tính trùng effort tiếp nối.

Source cần sẵn sàng review sau import thật: 35 file Unity ngoài meta, 46 meta,
10 C# files, 8 asmdef. KB-01 source table giữ nguyên, tên control Arrow được dịch
theo Input System API. Chưa có gameplay config CFG-01 hoặc asset bên ngoài.

Tiếp tục `speckit-implement` cho T014–016 khi có môi trường/người thực hiện;
không cần tạo lại feature hoặc dùng Editor cũ. Giữ reserve 20–25% và re-estimate
phần lịch M1 còn lại như plan; không tự bỏ Must hoặc coi bốn tuần đã chắc chắn đủ.
