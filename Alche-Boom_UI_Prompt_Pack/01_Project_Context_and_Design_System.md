# Alche-Boom — Project Context & Design System (draft v0.1)

Ngày đối chiếu: 02/12/2026. Chỉ dùng cho thiết kế; không phê duyệt gameplay, không sửa repo. Các số thiết kế UI dưới đây là đề xuất, không phải số đo.

## Cách sử dụng
1. Chọn một trong hai phạm vi: `MVP_ARENA` (mặc định cho sản xuất trước), `FULL_TARGET_272` (thiết kế mục tiêu theo PR #56; chưa merge). Có thể tạo concept cả hai, nhưng giữ màn mở rộng ở nhánh/nhóm riêng.
2. Dùng cùng bộ Project Context và cùng một Art Direction cho cả hai công cụ. Bắt đầu bằng Prompt 01–02. Chỉ khóa phong cách sau khi người dùng duyệt Menu + HUD. Nếu chưa chọn, DRAFT không phải LOCKED.
3. Sau Prompt 03, lưu ảnh Main Menu/HUD đã duyệt, bảng token, component IDs, `DESIGN.md` nếu công cụ xuất được. Gắn cùng bộ tham chiếu ở mỗi batch. Không dùng cả 4 art direction làm reference cùng lúc.
4. Mỗi prompt trong hai pack có phần guard chung để sử dụng độc lập; đính kèm file này hoặc dán mục Master Context + Style Lock nếu công cụ không giữ ngữ cảnh. Thay `[STYLE_ID]` bằng mã đã duyệt, `[SCOPE]` bằng một phạm vi; không yêu cầu công cụ truy cập repo riêng tư.

## Master Context (English — copy into tool)
ALCHE-BOOM: ELEMENTAL ARENA is an original offline Windows tactical grid-based bomb brawler, with alchemist apprentices, potion bombs, elemental reactions and local shared-screen combat. Its core is bomb placement, positioning, reading hazards, escape and counterplay — not a MOBA, gacha, management dashboard or website. Vietnamese player-facing copy; English internal identifiers. 1920×1080 master frame, 1280×720 minimum, 16:9 and 16:10 safe-area adaptation. No mobile-first layout.

Two scope profiles: MVP_ARENA = keyboard-only, 1–2 humans plus 0–2 bots, maximum four actors, legal combinations 1P+1B, 1P+2B, 2P, 2P+1B, 2P+2B; no mandatory auth, progression, or gamepad. FULL_TARGET_272 = extended design from open PR #56 / GDD 2.7.2, twelve-week target, local 1–4 humans via shared keyboard and gamepads, Arena max four actors, max four bots globally subject to mode/config validation, Solo/Co-op Campaign, Stage 4 may have two humans + three bots (five visible actors), stable slot capacity eight (not eight-player Arena). Extended features are concept-only until enabled by reviewed feature gates; never show unsupported modes as playable. No online/LAN/matchmaking/chat/real-money sales. Do not reinterpret historical foundation restrictions as a cancellation of the extended target.

Lifecycle: Boot → Main Menu → validated Setup → 3-second Countdown → Running → Results; explicit Pause/Resume, focus loss freezes the match and clears held input, never auto-resume. Replay resets the entire round with same config. 180-second max round, result committed after damage batch; Arena last actor alive wins (bot can win), draw if simultaneous elimination or timeout with multiple opponents. Campaign fails when no human survives, even if boss also dies, or when objective misses deadline. Results display committed outcome, no calculation by UI. Invalid configuration returns Setup with reason; abandon confirmation, no abandoned rewards. Read the actual source/contract when available, don't invent implementation.

KB-01 target: P1 WASD/F/E, P2 arrows/main-keyboard slash/period; shared menu navigation W/S or arrows and A/D or Left/Right to adjust; Enter confirm only outside Running; Esc pause/back, R replay on Results, F1 development AI overlay. Gamepad South bomb/West skill in full target; all other device labels from reviewed binding catalog. Legacy prototype uses different keys: never hard-code its hints as target. No invented rebinding or belt activation. Keyboard focus clearly visible. A single input owner per context; no duplicate submit. Device loss only shown if detected; explicitly resume after recovery.

Four classes (target config, not live verified values): Ignis fire / Flame Burst / 16s; Zephyr wind / Gale Force / 18s; Terra lightning-heavy defense / Lightning Rod / 24s; Aqua water-ice / Cryo Pulse / 20s. Show role, passive, active skill and compensating tradeoff; PvP unlocks all classes and normalizes stats, runes disabled by default; custom rune-enabled matches only if contract approved. Ash Siphon refunds skill cooldown when own bomb breaks a crate; UI reads event. Elemental surface states: normal, oil, water, fire, smoke, electrified, ice, shatter. Oil + fire = chained ignite/smoke; water + fire/oil = cleanse/knockback; water + electric = overload/stun/shortened fuse/shield break; water + ice = freeze; fire/electric on ice = diagonal shatter. No extra damage markers for safe cells. Preserve actual smoke concealment. A vent has a one-second telegraph before the configured eruption; draw only snapshot-provided cells. No random untelegraphed danger.

Campaign target: five stage cards, Stage 1 basic trial, Stage 2 reaction corridor, Stage 3 fire maze, Stage 4 four-way arena, Stage 5 homunculus furnace / Ignis Rex. Stage objectives, lock state and enemy counts come from reviewed config. Stage 4 five-actor co-op is valid only in full profile; do not hardcode UI to four total. Boss occupies 3×3 cells but one actor slot, 8 HP target; armor in phase 1 (HP≥4), phase 2 at HP 3 or less after committed batch; max 1 HP damage per tick. Phase 1 vulnerabilities Ignite, Overload, Shatter. Show armor/phase and exact committed hazard cells, not an invented weak-point hitbox. No fake revival/checkpoint.

Meta target: local P1/P2 profiles, local authentication/register/select, Aether Gold spendable, Philosopher's Shard exchange-only, Score not currency, C/B/A/S stage rank. No purchase or reward before durable transaction receipt. Cosmetics only change look/audio; PvE class unlock, inventory, cosmetics, event exchange, bounty trials after Stage 5 (fast clear ≤90s, no damage, zero-rune loadout). Three-capacity rune belt (not three mandatory items): Mercury Boots 1, Fire Powder 1, Twin Flask Belt 2, Alchemical Armor 2. Owned, locked, equipped, invalid capacity, insufficient gold, transaction pending/failed/retry, successful commit. Distillation Chamber offers one of three per-run modifiers (diagonal cross, knockback, dual element), not a separate paid shop. Show unlocks and reward values only from config/receipt; all mock amounts labeled in design notes.

Technical: Unity src/ 6000.6.5f1 Built-In on main; uGUI 2.0 installed, legacy input active on main, IMGUI diagnostic + procedural sprite prototype; pending #56 proposes merged foundation and Both input backend, #57 draft input/asset/wireframe. Never change engine/render pipeline or simulation. Use fixed orthographic, grid-aligned shallow 2.5D look via sprite height, baked bevel/shadows, layers; no perspective gameplay projection, no 3D collision or occlusion. 15×13 prototype vs target 13×11; fit board dynamically to viewport. Presentation consumes committed snapshots/events; UI sends intents only. Prefer reusable uGUI prefabs, separate static/dynamic/overlay Canvas, live text (Noto Sans Vietnamese), 9-sliced sprites, texture atlas, event-based updates, simple transitions, no expensive post-processing. F1 overlay dev-only (danger weights 0–1000, path, smoke uncertainty); never reveal concealed bombs in ordinary HUD. No static flattened UI screenshot as functional result.

## Art direction options
| ID | Concept | Palette (bg / panel / trim / accent) | UI identity & environment | Effort relative |
|---|---|---|---|---|
| A — Arcane Workshop | Premium stylized alchemy laboratory | #161C2B / #252E40 / #A78A57 / #E3C37B | Dark slate, brushed brass, engraved circles, glass flasks, shallow bevels, soft baked shadows; readable outline icons | 1.0× reference; low-medium |
| B — Pixel Guild | Retro 16-bit fantasy arcade | #222035 / #373049 / #C69859 / #F5D47D | Stepped pixel corners, 1–2 px outlines at source scale, chunky tile relief, pixel icon silhouettes; crisp scalable HUD text | 0.8–1.0×; low |
| C — Catalyst Circuit | Arcane industrial reactor | #101F26 / #20343D / #527980 / #8DE4D3 | Instrument plates, etched conductive lines, mechanical ports, dark laboratory floor, restrained luminous edges | 1.1–1.4×; medium |
| D — Illustrated Grimoire | Illustrated storybook guild | #222B28 / #3B4B3E / #B79B70 / #E8D7A9 | Parchment, carved wood and ink engravings, painted portraits, embossed book-tab menus, hand-painted tile depth | 1.5–2×; medium-high |
Estimates are comparative planning guesses, not measured effort or pricing. Recommended A with B-style grid sprites if reference test passes. D needs more bespoke art. All preserve the same mechanics, layout test fixture and Vietnamese text. Use only one theme in production.

## Proposed DS-A v0.1 — lock only after approval
Colors: BG #161C2B; surface #252E40; elevated #303C51; trim #A78A57; primary #E3C37B (text #161C2B); text #F2F0E8; secondary text #C0C8D7; muted #8B98AA; focus #FFF1B8 double outline with arrow; success #78D9A3 + check; warning #FFD166 + triangle; danger #FF7474 + cross/triangle; disabled #566173 + lock/label. Text on dark surface should meet 4.5:1 for ordinary text as design target; focus ring and meaningful boundary aim 3:1; verify actual composites.
Element identity: Ignis #FF8255 flame; Zephyr #7FE2AC spiral; Terra #E4C76B lightning/shield; Aqua #66C7FA droplet/snowflake. World surfaces: Oil #59426B bubble/drip; Water #3877AE ripples; Ice #A8DCEC diagonal facets; Electrified #F0D16A zigzag; Fire #FF9C45 cross-flame; Smoke #454652 opaque cloud; Shatter pale-blue diagonal shards. Actor identity independent of class: P1 blue circle `P1`, P2 rose diamond `P2`, P3 green triangle `P3` (full), P4 violet square `P4` (full); bots gray hexagonal `B1...` label. All actors require outline/silhouette and text; no color-only signaling. Boss `BOSS` distinct frame.
Typography: Noto Sans Regular/Medium/SemiBold/Bold (OFL candidate, check exact font file); optional display serif Noto Serif bold only if Vietnamese glyphs verified. At 1080p: 60 title, 42 screen, 32 section, 27 body/game labels, 24 secondary noncritical, timer 48, button 30. At 720p gameplay and critical labels >=18 actual px; never shrink critical text below that, reflow instead. Use tabular digits where available. Text is separate from sprites.
Spacing: 8px base at 1080p; 8/16/24/32/48/64; safe inset 48 at 1080p, 32 at 720p; buttons min 64 high at 1080p (approx 43 at 720p), focus ring 3–4px at 1080p. Panels corner 12px or beveled 12px (one motif); 2px stroke; one baked shadow (0,4,8, restrained opacity). Panel/button 9-slice edges 16–24 source pixels per asset subject to actual slice test. Icon 48/64 px master, 24–32 visible at 720p. No dense ornament in HUD. HUD top 110–140px at 1080p, bottom 56–72px hints; center board always fits, may use narrow side strips only if board remains legible. 16:10 adds neutral background or reflows groups; no stretch/crop gameplay.
Motion: selection/hover 100–150ms, confirm 120ms, modal fade 150–200ms, menu transition <=250ms; no mandatory screen shake, excessive flashing, live blur or full-screen particles. Time labels and cooldown from committed snapshot ticks, not UI animation. Text/outline and sound complement each other; mute must not hide information.

## Reusable component inventory
| ID | Parts and states | Data / behavior |
|---|---|---|
| C01 Button | primary/secondary/danger/icon; default, hover, pressed, focused, disabled | one submit, label live; focus separate from hover |
| C02 Panel | shell, header, body, footer, 9-slice | reusable with different sizes |
| C03 Modal | backdrop, header, message, two actions | focus trap, safe default cancel, restore focus |
| C04 PlayerSlot | ID, type, portrait, class, ready/empty/locked/eliminated | active roster config; human/bot not interchangeable |
| C05 ClassCard | portrait, element glyph, role/stats, skill/passive/tradeoff | selected, locked, unlocked, normalized |
| C06 Selector | arrows/stepper, tabs, radio/dropdown, toggle, slider, checkbox | keyboard focus, invalid reason, no invented settings |
| C07 KeyHint | live binding glyph/text | generated KB-01; context-specific |
| C08 Timer | mm:ss, countdown number, warning variant | committed clock, no independent win logic |
| C09 ActorHUD | label, alive state, HP pips, separate shield, quota, skill/CD, optional buff | hide unimplemented data, distinguish active/available bombs |
| C10 Meter | health pips/bar, shield, progress, cooldown radial/fill | max/current, warning, empty, active, ready, disabled |
| C11 Feedback | toast/status/error/tooltip | one per event; bounded queue; error actionable, no per-frame spam |
| C12 ItemCard | icon, name, category, price/currency, detail, lock/owned/equipped | data-driven; pending/receipt/error |
| C13 RuneBelt | capacity 3, 1/2-cell token, count, invalid/selected | sum cost <=3, normalize PvP; no invented upgrades |
| C14 StageCard | stage ID/name, objective, lock, score/rank/clear | config and profile; locked reason |
| C15 BossHUD | boss title, 8 pips target, armor, phase, vulnerability | committed state, no new weak-point rules |
| C16 WorldMarker | slot, fuse, vent warning, area pattern | exact cells, no concealed bombs exposed |
| C17 DebugOverlay | heatmap 0–1000, text, path, legend, context/epoch/held/pending | dev-only; no state mutation |
| C18 ResultPanel | outcome, reason, actor list, replay/menu, optional receipt | committed outcome; pending/retry/no reward states |
| C19 CurrencyChip | score vs Gold vs Shard icons | never merge these currencies; score not spendable |
| C20 ProfileTile | local profile/auth fields, missing/corrupt/retry | no real identity, no network; masked password |

## Screen inventory / trace (proposed UI IDs, not new FR IDs)
| UI ID | Type | Scope/prio | Required content | Trace |
|---|---|---|---|---|
| UI-01 | Screen | A Must | title, Play/Arena, Settings, Help, Credits, Exit; B variant adds Campaign and meta | FR-11/12/07, #11/15, PR57 |
| UI-02 | Screen | A Must | configuration 5 legal combos, player/bot slots, valid/invalid Start, Back | FR-01/08, #11/15 |
| UI-03 | Screen/overlay | A Must | controls, bomb/escape/self-hit; B reaction/skills and gamepad tabs | FR-02/11, #5/15/21/25 |
| UI-04 | Screen/modal | A Must | master volume/mute (session); screen options only reviewed; persisted settings optional | FR-12/15, #15/53 |
| UI-05 | Screen/modal | A Must | credits and licenses actually used | FR-12, #15/17/43 |
| UI-06 | Overlay | A Must | countdown 3,2,1; full HUD and slot ID, controls locked | FR-10/01, #9/11 |
| UI-07 | HUD | A Must | timer, P1/P2/B1/B2 status, quota; board center; HP/shield/CD if enabled | FR-03/05/10, #9 |
| UI-08 | Overlay | A Must | paused frozen board, resume/help/menu/exit, focus lost reason | FR-06/07, #7/11 |
| UI-09 | Screen/overlay | A Must | win/draw/bot win/elimination/timeout explanation, replay/menu | FR-05/07, #10/11 |
| UI-10 | Modal | A Must | invalid config/map, input fault, abandon/exit confirm | FR-01/06/07/08, #5/7/11 |
| UI-11 | Dev overlay | A target | F1 heatmap/path, filtered smoke, diagnostics; hidden release by policy | #27, PR57, TC-40/43 |
| UI-12 | Screen | B gated | mode choice + local lobby / roster, device assignment, four actors Arena | #21/25 |
| UI-13 | Screen/panel | B gated | four class choices, skill/passive/tradeoffs, normal/custom rules, cosmetics optional | #24/25 |
| UI-14 | HUD/state | B gated | HP/shield, CD, elements, fuse, status, rejection, Ash Siphon, vent | #20/21/24/25 |
| UI-15 | Screen | B gated | local profile select/register/login P1/P2, error recovery | #30/31 |
| UI-16 | Screen | B gated | Solo/Co-op setup, stage map 1–5, unlock and objective | #28/29/32/33 |
| UI-17 | HUD | B gated | campaign timer, objective, up to five roster slots stage 4, no arena four-slot assumption | #29/33 |
| UI-18 | Screen | B gated | stage results win/defeat, score/rank/reward receipt, retry/next/menu, completion | #29/34/38/39 |
| UI-19 | Screen | B gated | shop/inventory/class unlock/cosmetics, owned/locked/equipped; separate currencies | #30/34/35, context §6–7 |
| UI-20 | Screen/panel | B gated | rune shop and belt capacity 3, 1/2-slot items, transaction | #35, context §8 |
| UI-21 | Screen | B gated | distillation 3 choices, one per run; no extra paid items | #35, context §8.4 |
| UI-22 | Screen/tab | B gated | bounty trials after Stage 5, shard exchange | context §6–7, #34 |
| UI-23 | HUD/telegraph | B gated | Ignis Rex phase, armor, weakness, 3×3, exact affected cells | #36/37/38 |
| UI-24 | Modal | B gated | purchase/duplicate/insufficient funds, save/load/commit fail, device loss, retry | #30/31/35 |
| UI-25 | Screen/overlay | Could/optional | splash/loading only if needed; single reusable transition shell | proposed presentation only |
| UI-26 | Screen/overlay | B gated | Campaign final completion; re-use UI-18; not separate art required | #38/39 |

Not in scope: online, matchmaking, chat, mobile, cash store, battle pass, daily login, achievement leaderboard, PvP progression advantage, scripted tutorial/cinematics. Separate loading/splash, advanced settings and explicit gamepad mapping screens only if product requirements support them. States (not separate pages): focus, hover, pressed, selected, disabled, locked, active, cooldown, eliminated, warning, error, empty, pending, success.

## Flow
A: Boot → Main Menu → Setup → Validate → Countdown → Running → Results → Replay (Countdown after reset) or Menu. Menu ↔ Settings/Help/Credits; Menu → Exit Confirm. Setup invalid → Setup error. Countdown/Running → Pause (manual or focus loss) → prior state on explicit resume; Pause → Help → Pause; Pause → Abandon Confirm → Menu/Exit. F1 debug overlays Running, no transition in simulation.
B: Menu → Arena/Mode → Local lobby → Class/Loadout (only applicable) → same validation/arena flow. Menu → Campaign → Profile select/login if needed → Solo/Co-op → Stage select → class/runes → Countdown → Stage HUD → Stage results → if win and stage remains, Distillation → next stage; otherwise retry/menu; Stage 5 completion → Bounty unlock. Menu → Shop/Inventory/Event Exchange → details → confirm → pending → receipt or actionable failure → same screen. Do not imply that this exact navigation has been formally approved.

## Sources and confidence
- main: https://github.com/NgocTien2005/Game-Development/blob/main/AGENTS.md ; /blob/main/README.md ; /blob/main/src/Packages/manifest.json ; /blob/main/src/ProjectSettings/ProjectVersion.txt ; /tree/main/src/Assets/Scripts/Presentation
- open PR #56 https://github.com/NgocTien2005/Game-Development/pull/56 and #57 https://github.com/NgocTien2005/Game-Development/pull/57; #55 closed unmerged. PR reports diagnostic tests, not final game acceptance.
- GDD 2.7.2 resolution: https://github.com/NgocTien2005/Game-Development/blob/fix/ab-01-a1-unity-baseline-smoke/docs/gdd-review-resolution.md ; source Game_context.md on same branch.
- Wireframes & AST register: https://github.com/NgocTien2005/Game-Development/blob/docs/ab-01-b1-input-handoff/docs/assets/week-1-dev-b-assets-and-wireframes.md ; input contract draft in specs/002-simulation-tick-handoff/contracts/input-handoff-dev-b-draft.md on same branch.
- Local NhomHT-Proposal GDD 2.7.1 §8–9, §14, §17; Game_context v2.7; engineering v3. Historical four-week baseline differs from full 12-week target. No test/build run by this assistant. No source modified.
