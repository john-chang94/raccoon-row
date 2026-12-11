# Illustrated courtyard refinement — December 11, 2026

**Accepted to proceed — December 11, 2026.** The coordinating independent review accepted the refined playable art after inspecting selected-Sort, build and collection portraits against the approved sheets and verification report. This clears the art-first gate for the scoped animation/input corrections. It does not assert pixel-identical mockups or final device polish. Preserve these art sources/tests; outfit implementation remains queued until the animation checkpoint is independently verified.

## Result and preserved contracts

The entrance now has fuller rounded warm gate leaves, a gold paw badge, broader masonry caps and amber lanterns. Varied roof heights, widths, a water tower and teal/sage/tan city clusters sit behind stronger layered forest masses. The Sort Station gains a repair board, tag, mismatched tins and cloth at its existing tray contacts. The communal Nest keeps its long footprint but adds cream bedding, three back cushions, padded sleeping quilts and a patched shallow cloth canopy. Decorative back cushions do not add sleeping capacity. Actual growth still controls the third sleeping mat/Pip arrival.

The rounded surface/icon family is retained. A compact rounded wordmark and resource pills add headline personality without moving action/input rectangles. The wordmark contains outlined vector paths from the installed font, not a bundled font file. These changes do not copy mockup-only controls, extra stages or economy values.

All three portraits and embedded pose-sheet heads now use hard-edged solid colors traced from the current approved-identity art. Existing facial shape, expressions, outfits and registrations are retained. The green gesture sheet receives the same color treatment at its original cells. Orange gestures and the common pose sheet retain all body/pose paths, transforms and clips outside the replaced head definitions. No new animation pose, handler, slot registration, body class or cosmetic pipeline was introduced. These were the retained animation issues at art acceptance. Their subsequent scoped correction and verification are recorded in [ResidentAnimation-December11.md](ResidentAnimation-December11.md); this document preserves the art-pass boundary.

| Editable source in `Docs/Art` | Runtime PNG (Resources unless stated) | Registration |
| --- | --- | --- |
| `ProjectedFurnishings.svg` | `RaccoonRowProjectedFurnishings.png` | 2048×1536; 512×384 viewBox; four columns of 128-unit cells, existing cell indices/pivots. Stash, Sort, Nest, canopy, three mats, shadow, posts, lip. |
| `ProjectedScenery.svg` | `RaccoonRowProjectedScenery.png` | 1280×2048; viewBox `-140 -200 640 1024`; original overscan, fence/gate endpoints, exterior clip and ground/foreground registrations. |
| `FlatGateAtlas.svg` | `RaccoonRowFlatGate.png` | 512×512; 128×128 viewBox; original left/right leaf UV cells and unused post cell. |
| `UiSurfaces.svg` (retained) | `RaccoonRowUiSurfaces.png` | 1024×512; eight 64-unit cells, 4×2; existing nine-slice borders. |
| `UiIcons.svg` (retained) | `RaccoonRowUiIcons.png` | 512×256; eight 32-unit cells, 4×2. |
| `UiWordmark.svg` | `RaccoonRowUiWordmark.png` | 640×112; full page, transparent padding; 157×28 logical-pixel display. |
| `ResidentPortraitGreen.svg`, `ResidentPortraitOrange.svg`, `ResidentPortraitPip.svg` | `Art/raccoon_thumbnail_scout.png`, `Art/raccoon_thumbnail_hauler.png`, `Art/raccoon_thumbnail_sneak.png` | 1000×1100 each; same image registration/identity. |
| `ResidentPoses.svg` | `RaccoonRowResidentPoses.png` | 1024×2048; original 256×512 source, cells and pivots. Only head color geometry replaced. |
| `GreenResidentGestures.svg` | `RaccoonRowResidentInteraction.png` | 1024×768; same 4×3 cells, first ten populated and final two blank. |
| `OrangeResidentGestures.svg` | `RaccoonRowOrangeInteraction.png` | 1024×768; same 4×3 cells and body/pose paths. Only head color geometry replaced. |

The twelve current SVG sources contain no gradients, filters or embedded raster images. Export the entire transparent page at the listed dimensions; do not trim or recenter. Preserve existing texture metadata/GUIDs, including the legacy Gate repeat/mipmap/NPOT contract and resident atlas NPOT import settings. The new wordmark follows the UI texture import settings. The illustrated-art test checks these explicit existing contracts, not a blanket new importer policy.

Inkscape's GUI crashed twice during the pass. Do not restore its recovery windows as part of this work. The successful export route used the already-installed librsvg/Cairo libraries directly in a small private native renderer, without opening the GUI, installing modules or modifying SVG registration. Source and executable are under the private evidence `prototypes/export-svg.c` and `prototypes/export-svg`; `GIO_MODULE_DIR` points to the private empty `prototypes/empty-gio` directory. A compatible full-page SVG renderer may be used in future; verify exact dimensions, transparency and output at portrait size. No production asset depends on that private executable at runtime.

`GroundPresentation` still draws flat contact shadows and the light selected footprint on actual occupied cells, independently of placement validity colors. Runtime changes in this refinement are limited to wordmark loading/drawing and quiet resource pill drawing. Cookie/plaque/washer mounts, routes, occupied/approach footprints, saves, menus, gestures and legacy facing remain unchanged.

## Evidence and verification

Private root: `/Users/johnchang/Library/Logs/RaccoonRow-art-refinement-20261211/`.

- `comparisons/selected-vs-reference.png`: selected Sort Station beside canonical furnishing sheet; actual image is 360×640.
- `comparisons/build-vs-reference.png`: immediate green Stash preview beside canonical build sheet; actual image is 360×640.
- `comparisons/collection-vs-reference.png`: populated courtyard/collection beside canonical UI/interaction sheet; actual image is 360×640.
- `comparisons/courtyard-before-after.png`: earlier unaccepted live checkpoint, current live courtyard and approved courtyard reference.
- `comparisons/asset-contact-sheet.png`: all world/UI exports, all three portraits, complete green/orange gestures and common resident poses.
- `captures/01-fresh-courtyard.png` through `10-populated-yard.png`, with `index.json`: named unedited gameplay images, including red invalid gate and green free-move previews. All original timestamps are retained. Two extra intermediate captures from a selection-toggle/trip misclick are not claimed as move evidence.
- `tests/illustrated-art-and-courtyard.log`: final exit 0; twelve SVG source contracts, dimensions/imports, actual Courtyard startup, shortest routes, projection/safe areas, attachments, Nest/Pip/Sort, save recovery and lifecycle checks passed.
- `tests/BuildingMenuSmoke.log`, `PlacementSmoke.log`, `GroundPresentationSmoke.log`, `ResidentGestureSmoke.log`: final exit 0; outside-tap consumption/HUD/safe areas, free move/confirm/cancel, placeholder/real upgrades, legacy mirrored contacts, actual Awake save reload, all 40 legacy placement IDs, 55 accepted layouts, 20 foreground anchors, red/green pointer phases and ground presentation passed. Gesture suite covers green/orange only and does not establish Pip support or natural sorting limbs.
- `tests/results.json`, `preservation-check.json`, `changed-files.txt` and `RESULTS.md`: final test results, baseline comparison and checkpoint report. The preceding 174-file checkout snapshot and copies remain in `checkout-before.json` and `baseline/`.

Two initial importer-test assumptions incorrectly required the legacy Gate to use the newer UI import settings; only the assertion was corrected. A third run used a copied stale disposable Library and failed scene startup with a missing script. The disposable cache was set aside and a fresh import passed all five suites. Earlier failed logs remain clearly named alongside final logs; no production metadata, scene binding or signing setting was changed to work around them.

A separate fresh actual 360×640 Courtyard Play Mode session covered immediate/invalid/valid preview, selection/light footprint, free move/cancel, outside-HUD dismissal, two real gate trips, existing Nest growth/Pip arrival, Sort purchase and collection. No Console errors or warnings occurred. Play Mode was stopped before script edits; the earlier live-assembly-reload incident was not repeated. Native simulator touch and physical iPhone acceptance of these changed assets remain unverified. No duplicate device build or distribution was attempted.

Full-sheet reference review and actual runtime inspection are complete for this checkpoint. Independent coordinating visual review accepted proceeding to the scoped animation/input pass on December 11. The approved shared-body/removable headband/backpack direction remains roadmap-only in Blueprint §5.1.1 and §5.7, with the December 11 decision record.
