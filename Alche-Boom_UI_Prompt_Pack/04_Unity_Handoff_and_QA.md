# Unity/Codex handoff — Alche-Boom

Đề xuất kỹ thuật, không triển khai code. Dùng sau khi style và scope được duyệt.

## Quy trình
1. Dùng Stitch wireframe và prototype để review flow, Menu, Setup, HUD, Pause, Results ở 720p. Giữ `DESIGN.md`, screen ID, ảnh gốc. Không dùng HTML/CSS làm code Unity.
2. Chuyển 1–2 ảnh chuẩn landscape vào GameUI AI custom style; khóa layout trước khi generate. Tách button/panel/frame/icon bằng manual segmentation, chỉ generate art còn thiếu; trạng thái đơn giản dùng tint và overlay focus thay vì ảnh riêng nếu đạt tương phản.
3. Kiểm alpha thật bằng checkerboard, không dùng ảnh có nền giả trong suốt; crop, kiểm pixel edge, padding; thử kéo giãn 9-slice. Giữ font/text độc lập. Background có thể là ảnh nguyên khung, nhưng không chứa chức năng/label. Lưu file license/terms, nguồn, ngày, hash, scope, tác giả/công cụ, quyền và Credits. Không coi asset AI là tự động hợp pháp; giữ project private và không upload asset không có quyền.
4. Tạo artifact bàn giao đề xuất ngoài repo; chỉ đưa vào `src/` khi nhóm duyệt feature. Các tên dưới đây là dự kiến, không tuyên bố thư mục/API đã có.

```text
UI_Handoff/
  DESIGN.md
  screen_inventory.md
  flow.md
  references/UI-01_main_menu.png
  references/UI-07_arena_hud.png
  assets/buttons/ui_btn_primary_normal.png
  assets/panels/ui_panel_frame.png
  assets/icons/ui_icon_bomb.png
  assets/backgrounds/ui_bg_workshop.png
  asset_manifest.csv
  component_specs.md
  QA_checklist.md
  licenses/
```

Manifest columns: asset_id, filename, component_id, source_url_or_generation_id, source_revision, style_id, license_terms, actual_width, actual_height, alpha_verified, pivot, slice_left, slice_bottom, slice_right, slice_top, import_filter, scope, sha256, approval_status. Blank unknowns; no invented checksums or licenses.

## Unity implementation recommendation
- Default uGUI + TextMeshPro (verify exact available package/version and font asset in target revision); existing main has uGUI 2.0, IMGUI debug and SpriteRenderer prototype. UI Toolkit is possible for retained-mode menus via UXML/USS but would add another workflow for a small group. Keep IMGUI for diagnostic only or migrate dev-only overlay in separately reviewed feature; do not change engine or pipeline.
- Screen Space Overlay canvas with Canvas Scaler, Scale With Screen Size, 1920×1080 reference, initial match width/height 0.5; validate actual effective text size and layout at 720p and 16:10. Use top/bottom stretch anchors and center board safe area. Do not set positions from screenshot pixel coordinates alone. World markers tracked in world space or converted into screen-space by view; never mutate logical coordinates. Use static menu canvas, separate dynamic HUD, and modal overlay only where needed (measure draw calls rather than create a Canvas per component). Keep EventSystem single and input route appropriate to chosen branch/approved KB-01.
- Proposed hierarchy: UIRoot > MenuCanvas > MenuShell / Setup / Help / Settings / Results; HUDCanvas > Timer / HumanSlots / BotSlots / Objective / KeyHints; OverlayCanvas > Countdown / Pause / Confirm / Error / Toast; DevOverlay (development-only); WorldView > Ground / TileEffects / Props / Actors / Telegraphs. Keep names/design consistent, adapt to repo review.
- Proposed prefabs `PF_UI_Button`, `PF_UI_Panel`, `PF_UI_Modal`, `PF_UI_PlayerSlot`, `PF_UI_ActorHUD`, `PF_UI_KeyHint`, `PF_UI_Timer`, `PF_UI_ResultPanel`; extension prefabs `PF_UI_ClassCard`, `PF_UI_RuneSlot`, `PF_UI_StageCard`, `PF_UI_BossHUD`, `PF_UI_ItemCard`. Prefab variants or style data for selected/disabled/danger; avoid duplicate layouts.
- Presentation only receives immutable/read-only snapshots and committed events through reviewed Contracts and dispatches commands via approved coordinator. Do not directly reference Simulation internals or mutate world; don't call proposed APIs until they exist and compile. Bind timer, quota, status/HP/shield/cooldown from runtime data; display last committed values and hide unavailable fields. Pause/focus and replay handled by lifecycle; input UI reads generated binding labels. Reward displays only committed transaction receipts, no optimistic balance. Subscribe/unsubscribe on view lifecycle; event sequence/id avoid duplicate feedback.
- Sprite import: Sprite (2D and UI), alpha transparency as appropriate, no mipmaps for fixed screen UI unless justified, clamp wrap, texture dimensions based on rendered size. Smooth UI assets Bilinear; pixel game sprites Point, exact approved PPU (candidate 16; prototype 32). Sprite Editor set border after checking actual artwork; 9-sliced Image Type Sliced. UI atlas by screen family or common UI, don't atlas giant backgrounds indiscriminately. Set max texture size 512/1024 for typical components; backgrounds 1920-class only where needed; use measured memory/compression and visual QA rather than arbitrary rules.
- TextMeshPro Noto Sans Vietnamese, font atlas include actual UI strings plus Vietnamese combining accents and digits, fallback if missing. Test no clipped descenders/diacritics. Avoid allocating formatted strings every frame; update timer only when displayed value changes, CD when visible tick/decimal changes, HP/quota on changes; don't rebuild dynamic LayoutGroup each tick. No Animator or Update script per icon if simpler state change works. Keep expensive blur/bloom/particles out, use baked shadow and tint. Profile separately Simulation and presentation; Zero-GC is a goal for core, not a claim about UI.

## Candidate assets / prior register
PR #57 proposes Kenney Tiny Dungeon (16 px, CC0 candidate) for AST-01/02, PixelFX MIT candidate for AST-03, Kenney Digital Audio CC0 candidate AST-04, Noto Sans OFL candidate AST-05. These are candidates, not integrated. Check archive and actual files, copyright and notice, compatibility and attribution before packaging. Links:
- https://kenney.nl/assets/tiny-dungeon
- https://kenney.nl/assets/digital-audio
- https://github.com/patch-gg/pixelfx/tree/a84159688af3ca37a4be05a0d422b94451b2e24e
- https://github.com/google/fonts/blob/main/ofl/notosans/OFL.txt
- https://github.com/NgocTien2005/Game-Development/blob/docs/ab-01-b1-input-handoff/docs/assets/week-1-dev-b-assets-and-wireframes.md

## Codex prompt — planning only
```text
Act as a Senior Unity UI Technical Designer for Alche-Boom. READ ONLY: inspect AGENTS.md, git status, current branch/commit, GDD 2.7.2 vs historical foundation, approved DESIGN.md, Master Context, screen/component IDs, exported PNG manifest, PR #56/#57 and issue #5/#9/#11/#15/#21/#25/#27/#29/#31/#33/#35/#37. Do not implement, edit, commit, push, change the Unity version/render pipeline or assume proposed contracts exist. Establish actual active project and package/input backend from current files; compare to main src/ 6000.6.5f1 and pending migration. Preserve user changes. Identify which data/ports are already present, draft, missing, or conflicting. Select the requested scope MVP_ARENA first; FULL_TARGET_272 must remain gated, with correct roster/capacity, local auth, Campaign and transactions. Use approved style assets and safe fallback geometry only.
Produce a feature plan using the repository's existing Spec Kit workflow and ID scheme. Map screen IDs to existing FR/TC/issues without creating conflicting FR IDs; propose prefab hierarchy, component state model, keyboard focus lifecycle, generated KB-01 hints, anchors/Canvas Scaler, layer order, import settings, 9-slice, Sprite Atlas, TextMeshPro Vietnamese, snapshot/event presentation binding, error/replay handling and asset license manifest. Document contract changes needing Dev A review, show dependencies and phased tasks with estimates clearly identified as estimates. Include 1080p/720p/16:10 tests, all legal actor configurations, focus lost, input fault, last actor/bot win/draw/timeout, repeated reset, no hidden smoke data, hazard exactness, localization and profiler plan. For FULL_TARGET_272 include Stage 4 five-actor HUD, boss armor transition, capacity-three runes, durable receipts and transaction rollback. Do not use foundation test results as gameplay proof. Output design/implementation plan and blockers only, with explicit handoff acceptance criteria. Wait for feature approval before any implementation in a later request.
```

## Acceptance checklist (planned, not tested)
- [ ] Approved style reference + tokens + matching UI kit, one version across both tools.
- [ ] Required A screens UI-01–10 have entry, Back, exit, invalid, replay and pause variants; B only activated by approved gates.
- [ ] Keyboard-only flow usable, focus visible, no duplicate Enter/Esc handling; input hints reflect approved KB-01; no unapproved remapping. Real shared keyboard rollover test recorded.
- [ ] 1920×1080, 1280×720, 16:10 and window resize verified in actual Unity build, Vietnamese glyphs and text fit, minimum 18px critical text at 720p.
- [ ] All legal A roster configs, four Arena actors in full target, 5-actor Stage 4 only if full target; no fake 8-player Arena.
- [ ] Whole board visible, exact hazard cells, clear slot labels and elemental shapes; smoke concealment preserved, F1 developer-only.
- [ ] Countdown and pause restore correct prior state; lost focus never auto-resume; Results outcome committed once, replay resets and no reward if abandoned.
- [ ] Extension: profiles local only; locked/empty/error/fail states; three-capacity belt, no competitive rune advantage; Gold/Shard/Score distinct; receipt/rollback; Boss phase 1 HP≥4, phase 2 HP≤3 and same-tick Campaign defeat logic.
- [ ] Asset transparent alpha, no baked dynamic text, correct pivots/slices and naming, provenance/license/Credits; no generated copyright claim without evidence.
- [ ] Verify UI state separation and no Simulation dependencies/mutations; actual build, screenshot comparisons, performance/memory/draw calls and core GC measured under stress, not assumed from mockups.
- [ ] Dev A review contracts/visual trace; Dev B records actual QA. Open PR status and scope decision reviewed before implementation.
