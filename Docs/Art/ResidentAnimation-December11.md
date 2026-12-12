# Resident animation/input checkpoint — December 11, 2026

**Sort reach superseded after physical feedback:** [the Sort/Nest correction](SortNest-December11.md) replaces the long 14/14-unit construction and distant contact targets described below. This document retains the historical acceptance record; it is not the current Sort art/geometry contract.

**Accepted locally — December 11, 2026.** The coordinating independent review inspected the live mouse sheet, all six Sort sequences and the test report and accepted the animation/interaction checkpoint. The coordinating review accepted the refined playable art **to proceed** before this work began; it did not assert pixel-identical mockups or final device polish. This pass changes only the deferred animation/input scope. The approved removable neck-bandana/backpack/shared-body follow-up was queued at this checkpoint and is now documented in RecruitOutfits-December11.md in Blueprint §5.1.1 and §5.7.

## Runtime changes and source contracts

- Pip now has a third atlas binding and tap-history slot. The previous two-slot arrays rejected slot 2 before gesture handling. All residents share the existing hit region, foreground depth priority, busy eligibility, 0.35-second hold threshold, tap pool, four-frame held loop and three-frame valid-drop reaction. No classes or abilities were added.
- Mouse input now follows the same IMGUI window-event coordinates as building/placement controls. Actual 360×640 Play Mode diagnostics showed a valid event at `(152.84,264.97)` while legacy `Input.mousePosition` reported `(3307,1120)` and missed every resident. Stationary holds advance from the last event point; ownership releases on mouse-up/cancellation/focus loss. The existing native touch-phase path and UI/building priorities remain separate.
- Sort now draws a fixed 14-unit upper arm and 14-unit forearm, each at uniform actor scale, rotating around a solved elbow. Neither texture stretches to the prop. The original three planted body bends, washer timing, tray contacts, footprint, approach and route remain. Legacy station facing mirrors the body/shoulder while keeping the unchanged approach lane. The elbow bends below the reach line in both station facings.
- Orange's four held poses now have rounded bent forearms and shorter rounded hind paws. Head, scarf, pack, tap/drop frames and registration remain.
- Pip's genuinely missing ten-frame sheet uses the accepted Pip head/hood, original body and purple scarf/straps. There is no Orange backpack substitution or character redesign.

| Editable source | Runtime export | Contract |
| --- | --- | --- |
| `OrangeResidentGestures.svg` | `Resources/RaccoonRowOrangeInteraction.png` | Existing 1024×768 page, 256-pixel cells; only held limb anatomy changes in this pass; original meta/GUID retained. |
| `PipResidentGestures.svg` | `Resources/RaccoonRowPipInteraction.png` | 1024×768, same ground pivot; 3 taps, 4 held, 3 drops, 2 blank padding cells. |
| `SortingLimbs.svg` | `Resources/RaccoonRowSortingLimbs.png` | 512×256, viewBox 64×32, two 32-unit cells; joints (6,16)→(20,16). |

All three sources use hard-edged solid fills and discrete outlines. Existing installed librsvg/Cairo exported them headlessly; Inkscape GUI was not reopened. Isolated full-sheet review preceded integration; runtime review checked every gesture frame in both facings and all Sort contact sequences at phone scale. Green gestures, common resident poses, portraits, accepted environment/building/UI art and canonical references are unchanged from art acceptance. The old single-arm furnishing cell is retained but inactive.

## Evidence and coverage

Private root: `/Users/johnchang/Library/Logs/RaccoonRow-animation-20261211/`.

- `captures/manifest.json` and **168 unedited 360×640 captures**: 108 Sort frames (3 styles × 2 saved station facings × 2 successive near/far transfers × 9 contact times) and 60 gesture frames (3 styles × 2 facings × all 10 frames). These are the actual Courtyard renderer with posed review state, not native input recordings. The manifest records foot, shoulder, elbow, paw, prop and timing.
- `previews/sort-sequence-{0,1,2}-{0,1}.png`: six complete Sort contact sheets. The first mirrored candidate crossed the face; that capture remains in `captures-first-contact-review/`, and the final sheets show the corrected lower elbow bend. Feet keep the planted datum throughout.
- `previews/gesture-runtime-sequences.png`: all 60 gesture frames in both facings; `previews/live-mouse-contact-sheet.png`: 24 representative frames captured after actual remote mouse events through normal Courtyard Update/OnGUI.
- `input/events.log`, `input/editor-input-extract.log`, `input/contact-index.json` and original portrait PNGs: live taps, all four held frames and all three valid release reactions observed for green, Orange and Pip with menus closed. Fixtures establish three roaming residents; input still goes through the real handlers. Early observer duplicates remain visible in the log and are not counted as independent trials; the helper now replaces its prior observer and uses unique capture names.
- `previews/` also retains isolated PNG/SVG candidates. `baseline/`, `checkout-before.json` and `local-before.patch` preserve the incoming source/art and local work. Earlier accepted portraits remain under the art-refinement evidence root.

**Input distinction:** the above live check uses native macOS window mouse events supplied by remote control, not physical finger input. The available remote drag primitive releases before the 0.35-second hold threshold; its short motion correctly remained a tap. Continuous hold-and-move and invalid landings are covered by simulated mouse/touch phases, not claimed as physically exercised drags. Both facings and every busy-state negative control are covered by the deterministic suite. The posed frame sequences demonstrate visuals, not input routing.

## Final verification

All six final-source isolated Unity runs exited 0 (`tests/results.json`):

| Suite | Scope |
| --- | --- |
| `ResidentAnimationSmoke` | Actual Courtyard startup/bindings; 30 occupied/6 blank atlas cells; distinct drop pixels; 3 residents × 2 facings; 180 varied taps; complete held/drop timing; valid/blocked drag; pointer ownership; all non-roaming busy activities; Pip occlusion; transient save/reset; stationary window hold and focus cancellation; **39,820 fixed-length Sort/contact samples** across fitting anchors, transfers and saved facings. |
| `IllustratedArtSmoke` + Courtyard suite | Solid-fill source and importer contracts, registered art dimensions; actual scene startup; shortest clear routes, safe areas/projection, attachments, Nest/Pip/Sort, persistence/recovery and lifecycle. |
| `ResidentGestureSmoke` | Existing timing, safe area, interruption, landing and interaction regression. |
| `BuildingMenuSmoke` | Outside-tap consumption, selection, free move/confirm/cancel, Nest upgrade, honest disabled upgrades, saved facing and reload. |
| `PlacementSmoke` | Legacy placement IDs, ground coverage, valid/invalid previews, boundary/approach restrictions, routes and confirmation. |
| `GroundPresentationSmoke` | Actual occupied footprints, selection/placement separation and flat base shadows. |

An intermediate BuildingMenu rerun reused its disposable save and failed the empty-yard fixture assumption. A fresh private profile passed; all final suites used clean relevant profiles. Earlier invalid-fixture, folded-joint and capture-helper attempts remain in private logs. During early capture preparation, an edit while Play Mode was still active triggered the known nonserialized-model reload issue; the blank run was rejected. The final fresh-entry capture and live mouse session completed with zero Console warnings/errors. No lifecycle workaround was added; Play Mode is stopped before further edits.

The regular editor intentionally uses `saveStore == null` in normal Play Mode. Persistent tests run only in separate opt-in private profiles. Production save/model/grid/navigation, existing building/placement handlers and save schemas were not edited. `preservation-check.json` records unchanged hashes for pre-existing balance/export-hook/settings work and the complete changed/new list. HEAD remains `2481ef29d6c8d6683b03f2b520e9ae5461268cdd`. No commit, push, upload or distribution build was made.

## Remaining verification boundary

The installed iOS 27.2 simulator runtime is available, but the exact pinned Unity 6000.3.15f1 editor exposes only `MacStandaloneSupport`; no current-source native iOS simulator build was practical without installing missing support. No module was installed and no older binary was substituted. Native simulator touch and physical iPhone testing remain unverified. Independent local review has passed. The separately authorized recruit-outfit follow-up may proceed; native and physical touch remain pending.
