# Recruit outfits — December 11 local checkpoint

Status: implemented and verified locally; **independent outfit review pending**. The preceding playable art and local resident-animation checkpoints were accepted before this work. This is not physical-device acceptance or a new distribution build.

## Approved wording and player behavior

John confirmed the approved green accessory is a **neck bandana**, not a forehead headband. The authoritative roadmap is `Docs/Raccoon_Row_Development_Blueprint.md`, Community summary, **§5.1.1 Approved recruit appearance and named roster**, and §5.7. `Docs/DecisionRecord.md`, “animation checkpoint accepted; recruit outfits authorized,” closes the terminology question. Backpack and all other approved requirements remain unchanged.

A newly recruited Pip receives the shared body/animation set with `green-neck-bandana` and `green-backpack`. Collection → Crew shows Milo, Bean and Pip by name. Selecting a resident shows a draft preview and independent Bandana/Backpack toggles, Save outfit and Cancel. Changes are free and have no effect on jobs, eligibility, stats, rewards or population limits. The current content offers each approved starter piece or an empty slot; no unapproved replacement artwork or shop has been invented. Stable wearable IDs allow later approved replacements.

Existing residents keep their complete appearances. Legacy green/orange residents and already-recruited purple Pip retain their original atlases and portraits. They can explicitly try the shared starter outfit, then restore Original look. This compatibility route preserves older baked appearances; it does not pretend their historical clothing has been decomposed. Newly authored shared-body attire is separate. The name list was read from the legacy `raccoon_name_catalog.asset` without modifying that project; Pip remains the existing recruit name, with Milo and Bean distinct starting names.

## Save contract and scope

The save envelope remains version 2. Optional `outfitVersion=1` and three stable resident records store original style, selected style and independent neck/backpack IDs. Missing outfit fields (`outfitVersion=0`) mean a legacy save. Explicit empty strings in version 1 mean intentionally unequipped pieces and survive reload. Recruitment applies the starter only to the new resident; restoring an old recruited save does not call that default. Unknown IDs/schema and null equipment are rejected. Captures deep-copy outfits and remain within the existing 4096-byte read limit.

No grid, geometry, placement validation, routing, collision footprint or Sort limb solver changed in this milestone. The balance contract, encryption export hook, project settings and prior art/animation work were retained. No commit, push, upload, signing change, module installation or distribution archive was made.

## Asset inventory and visual check

| Asset group | Disposition and review |
| --- | --- |
| SharedOutfitBody / Head / Arms SVG + PNG | New layered derivatives of the accepted resident construction. Preserve rounded silhouette, face identity, foot pivot, flat palette and accepted held-limb anatomy. Final pixel checks ensure no green clothing remains in these base layers. |
| SharedOutfitBandana SVG + PNG | Independent neck piece in 19 visible poses. Deliberately occluded in curled rest; no replacement forehead accessory. |
| SharedOutfitBackpack SVG + PNG | Backpack silhouette and front straps owned by one wearable ID in all 20 poses. Both disappear together in world, gestures and portraits. |
| Existing green/orange/purple atlases and portraits | Retained byte-for-byte. Explicit legacy compatibility, including old purple Pip. |
| Buildings, scenery, UI surfaces/icons, items, sorting limbs, clip/plaque | Retained byte-for-byte. Existing attachment catalog extended with optional pose-aligned outfit layers. |
| Crew panel | Reuses the accepted cream/sage surfaces; independent free toggles, named portraits, preview and explicit save/cancel. No store or gameplay mechanics. |

All five editable masters are under `Docs/Art/SharedOutfit*.svg`, exported at 1024 × 1280 with unchanged 4 × 5 registration and transparent padding. Source and rendering contract: [Art README](README.md#shared-recruit-outfit-layers--december-11). Order is body → backpack/straps → arms → bandana → head. Three Sort poses omit the near arm because the accepted fixed-segment runtime limb supplies it. Portraits crop the same equipped layers rather than using a second baked outfit thumbnail.

The canonical `Docs/References/raccoons/raccoon_scout.webp`, accepted `ResidentPoses.svg`, and accepted gesture construction were inspected before integration. Hand-authored solid-fill SVGs use hard shadow shapes and no gradients. The prototype sheet checks four combinations in both facings. A second visual pass checked actual 360 × 640 Courtyard render captures, all 20 poses, native phone portraits, rest/Nest and eat/prop contacts, near-arm integration and complete native gesture sequences. It removed three residual green paths from the shared head crop before final tests/captures. No Inkscape GUI reopening was needed. Independent owner review remains the gate for accepting this new outfit checkpoint.

## Verification and evidence

Private evidence root: `/Users/johnchang/Library/Logs/RaccoonRow-outfits-20261211`.

| Verification | Result / evidence |
| --- | --- |
| OutfitSmoke | PASS: new default; four combinations through JSON/disk reload; old v1/v2 saves and purple Pip; reversible original looks; names; invalid IDs/null/schema; capture isolation; no charge/gameplay changes; 100 layer cells and all 20 pose registrations. `tests/OutfitSmoke-final.log`. |
| OutfitInteractionSmoke | PASS: four combinations × two facings through shared tap, hold, drag, valid/invalid drop, busy negative control, roster gating and preserved outfit data. These are synthetic pointer phases through the real handlers. `tests/OutfitInteractionSmoke-final.log`. |
| Existing regressions | PASS: ResidentAnimationSmoke, ResidentGestureSmoke, illustrated art/Courtyard suite, BuildingMenuSmoke, PlacementSmoke and GroundPresentationSmoke. Includes fixed Sort limb lengths, legacy facings, clear routes and grid/placement rules. `tests/results.json` and individual logs. |
| Actual portrait Courtyard Play Mode | PASS: 165 final 360 × 640 captures: four outfits × 20 poses × both facings, four roster states and legacy purple roster. `captures/`, with contact sheets below. Console showed zero warnings/errors at checkpoint. Editor left out of Play Mode. |
| Native recruit/roster/save UI | PASS on disposable QA simulator profile: actual Welcome Pip defaults both pieces; existing two looks retained; cancel discards draft; bandana-only, backpack-only, neither and both saved; app terminate/relaunch preserves intentional neither; names/portraits update. `tests/native-*.json`, `captures/native-*.png`. These initial UI checks ran with normal autonomous motion. |
| Native gestures | PASS for actual simulator touch events on all three free residents: tap, held loop and released valid drop reactions. Shared Pip checked neither and both; native events report `touches=1`. `native-input/events.log`, 31 actual frames, `tests/native-input-results.json`. Targets were held stationary by a QA-only zero-timeScale fixture; gesture clocks and actual input handlers stayed unmodified. Build-menu open prevented resident interaction. |
| Native placement regression | PASS: real native drag moves building preview to red invalid gate area and green clear ground; Cancel returns main bar with 12 scrap and no building committed. `captures/native-placement-invalid.png`, `native-placement-valid.png`, `tests/native-final.json`. |

Review entry points:

- `previews/reference-and-live-portrait.png` — canonical character beside actual 360 × 640 Crew and courtyard views.
- `previews/roster-four-outfits-and-legacy.png` — preserved purple Pip and all four named outfit states at 360 × 640 each.
- `prototypes/layer-comparison.png` — isolated outfit combinations, both facings and representative poses (Sort near arm intentionally supplied at runtime).
- `previews/runtime-poses-0.png` through `runtime-poses-3.png` — complete 20-pose runtime contact sheets, both facings, for both/bandana-only/backpack-only/neither respectively.
- `previews/native-input-contact-sheet.png` — 31 recorded native simulator frames, labelled by resident/state/frame; originals in `native-input/`.
- `captures/native-starter-final.png` — final native Crew panel with both pieces equipped.
- `baseline/`, `checkout-before.json`, `local-before.patch`, `preservation-check.json`, `milestone-only.patch` — provenance, preserved prior work and this milestone's reviewable delta.

## Simulator preparation and limits

The matching Unity iOS module was already present at `/Applications/Unity/Unity-6000.3.15f1/PlaybackEngines/iOSSupport` (a sibling of Unity.app, explaining the earlier apparent mismatch). The successful build-4 `BUILD.md` was consulted. A fresh isolated QA export used the current source, **SimulatorSDK / ARM64**, Development configuration and distinct identifier `com.johnchang.raccoonrow.outfitqa`. Xcode 27.2 exposes the booted iPhone 18 Pro / iOS 27.2 in Device Hub. No module install or production app/save changes were needed.

Final export/build logs: `tests/simulator-final-export.log` and `tests/simulator-final-xcode.log` (`BUILD SUCCEEDED`). App: `tests/simulator-derived/Build/Products/Debug-iphonesimulator/RaccoonRowOutfitQA.app`. The capture observer and seeded profile exist only in the isolated `tests/project` copy. The observer freezes autonomous wandering solely for reproducible targets and records actual input and rendered frames. Its marker was retired and the QA app stopped after capture.

**Not verified:** physical iPhone touch/performance; sustained native held-drag movement and invalid resident drops; every combination/facing/rest/work contact through native touch; native busy-work negative control; native legacy-purple reload. These have desktop renderer/model/handler coverage as described, not equivalent native acceptance. The brief automation drag did not establish a held resident drag, so it is not counted. Native gesture capture at zero timeScale does not establish normal main-loop timing. No claim of pixel-identical mockups or final device polish is made.

## Changed implementation files

- Runtime: `CourtyardOutfits.cs` and `CourtyardView.Outfits.cs` (new); `CourtyardModel.cs`, `CourtyardSaveStore.cs`, `CourtyardAttachments.cs`, `CourtyardView.cs`, `CourtyardView.ResidentInteraction.cs`; corresponding new metadata.
- Art: five `SharedOutfit*.svg` masters, five `RaccoonRowShared*.png` exports and metadata; `Resources/CourtyardAttachments.json` extended.
- Verification: `OutfitSmoke.cs`, `OutfitInteractionSmoke.cs`, `OutfitReviewCapture.cs` and metadata.
- Documentation: Blueprint, DecisionRecord, CurrentScope, Art README, prior animation acceptance note and this report.

No additional development milestone was started. Ready for independent review of this checkpoint.

Final integrity: HEAD remains `2481ef29d6c8d6683b03f2b520e9ae5461268cdd` on `codex/courtyard-balance-contract`; 179 baseline files unchanged, 11 existing files extended and 26 milestone files added, with none removed. New metadata GUIDs are unique. The milestone whitespace check passes; whole-checkout `git diff --check` reports only pre-existing trailing spaces in the preserved `ProjectSettings.asset`. See `final-integrity.json`.

## Subsequent publication authorization

John subsequently authorized including this outfit work with the reviewed art/animation checkpoint, source-audited legacy gesture timing and separable verified iOS export hook in a commit/push pass. See [Legacy interaction timing](../LegacyInteractionTiming.md) for fresh regressions, simulator measurements and the publication boundary. The earlier checkpoint statements above describe that earlier state; physical-device and listed native coverage limits still apply.
