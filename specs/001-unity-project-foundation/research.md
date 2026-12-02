# Research và quyết định

2026-10-28. Đã đọc AGENTS, constitution, workflow, master prompt, GDD trọng tâm
§9.3/12.7/17.6–17.9; không specs trước. Không spawn agents theo yêu cầu user.

- Decision: pin 6000.3.27f1/672d562a42a7, release 20/10/2026 chính thức. Rationale:
  đúng dòng LTS user chọn. Alternative: không dùng Editor 2022 cũ, không tự cài/nâng.
- Decision: source 2D Built-In tối thiểu và IMGUI diagnostic. Rationale: chưa art
  sản phẩm. Alternative: URP, full 2D feature set và UI framework deferred.
- Decision: Input 1.20.1 (released cho 6000.3), UTF core 1.6.0, VS 2.0.23.
  Rationale: official manual/registry. UTF core không nằm public registry 1.6.0;
  không downgrade sang registry 1.4.6. Resolve thực chờ Editor.
- Decision: generate maps từ KB-01, một injected Keyboard. Rationale: không cần
  exclusive PlayerInput pairing; giữ short taps và suppress held qua context/focus.
- Decision: snapshot diagnostic value, không WorldState gameplay giả. Rationale:
  kiểm ownership/DAG mà không duyệt CFG-01.
- Decision: test CLI không `-quit`; yêu cầu XML có test thực chạy. Build dùng
  BuildPipeline.BuildPlayer và Mono Windows64; Unity CLI beta chỉ dùng inventory.

Nguồn chính thức và trạng thái máy: `docs/technical-baseline.md`.
