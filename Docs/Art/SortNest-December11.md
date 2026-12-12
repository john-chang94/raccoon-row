# Sort reach and Nest correction — December 11–12, 2026

Local correction following John's physical-phone screenshots. Baseline source is `99ae8be3573039ed25d9559048f2892a02e7704e`; the build number installed on the photographed phone was not independently verified. This is a review checkpoint, not physical-device acceptance. No commit, push, distribution build or upload was made.

## Reproduction and changes

The actual portrait Courtyard renderer reproduced the long straight Sort reach and upright feet painted over the Nest canopy. The original 14+14 arm could approach full extension even without scaling either sprite. A single projected Y of 411.8 for the whole front lip also put actors on the wrong side of its earlier diagonal spans. Those are visual failures; they do not prove that every apparent rail crossing was a collision failure.

The screenshot-aligned disposable save uses Sort anchor **8**, Stash anchor **36**, upgraded Nest and three original residents, including purple Pip. An initial comparable fixture used Stash 15; a normalized phone/canvas comparison identified its +0,+25.6 screen displacement, and the exact 36/8 layout was then replayed against both immutable baseline source and the correction. John's save was never read or changed.

- **Sort:** move the two portable trays to the reachable worker edge of each saved furnishing facing. Keep the world approach at center+(37,4), existing footprint, alternate transfer order, 0.38 s pickup, 1.28 s set-down and 1.8 s cycle. Use compact eight-unit upper/forearm art and an upright planted body. Maximum shoulder-to-paw span is 14.01232 of 16 units over both transfers/facings. The three-unit prop lift remains attached to the paw. Visual pose sequences, rather than that numerical bound alone, establish the silhouette improvement. The mirrored prop contacts intentionally stay on its reachable edge; they no longer reflect a far-away target across the bench.
- **Nest walking:** the outdoor visibility graph blocks the complete existing Nest rectangle, with the existing four-unit clearance. Explicit per-resident nook graphs retain the front entrance and block other bedding. A leaving resident retains its nook graph through the outer clearance boundary. No route failure falls back to a line through a solid. Placement IDs, saved locations and Nest spots remain unchanged.
- **Nest drawing:** the floor/boards/canopy initially render behind actors, then only the appropriate foreground Nest pixels are repainted over each resident. Rear/left walkers stay behind the structure; front/right walkers stay in front; valid nook occupants remain between back/canopy and front/end boards. The front opening remains clear. This rendering decision does not move a foot or alter collision.

## Asset inventory

| Source/export | Change and review |
| --- | --- |
| `SortingLimbs.svg` / `RaccoonRowSortingLimbs.png` | Short rounded segments matching the approved body proportions, solid fur/paw fills and discrete outline/shade. Existing 512×256 registration and GUID retained; joints now (6,16)→(14,16). |
| `ProjectedFurnishings.svg` / `RaccoonRowProjectedFurnishings.png` | Remove distant fixed tray marks; add reusable near-edge tray in spare cell 10. Preserve all other building shapes, palette, atlas dimensions, footprints and registration. |
| `NestOccluders.svg` / `RaccoonRowNestOccluders.png` | Exact copies of the existing rear/left/right board paths, split into a 2048×512 atlas for occlusion. No Nest redesign. |
| Resident bodies, faces, attire and gesture atlases; all other visible environment/UI/item assets | Retained. All three original appearances plus shared body with both pieces, neck bandana only, backpack only and neither were reviewed in both Sort facings. |

Candidates were exported and visually inspected before integration, then reviewed separately in full 360×640 portraits and complete contact sheets. No gradient, raster embed or filter was added to the vector sources. Independent coordinating review remains the next acceptance step; the prior art approval is not blanket approval of this correction.

## Verification

Ten Unity regression entry points pass: SortNestSmoke, CourtyardSmoke, PlacementSmoke, BuildingMenuSmoke, SaveContinuitySmoke, OutfitInteractionSmoke, ResidentTimingSmoke, ResidentAnimationSmoke, GroundPresentationSmoke and IllustratedArtSmoke. The latter includes the new occlusion atlas's dimensions/import contract and vector style checks.

- 96,000 actual model Tick segments across both fixture layouts, both Nest tiers and saved station facings: every active sleeper reaches and leaves its nook, sorting/snacks continue, rails/other mats remain clear, reload preserves layout/facing, Nest drops are rejected and clear front ground accepts a drop.
- 154 explicit routed segments cover front, rear, both ends, all nook approaches/exits and gate destinations; outdoor paths equal the shortest visibility-graph distance. Invalid starts remain stationary with an infinite route result.
- Placement retains the baseline 55 valid fresh layouts, 20 foreground anchors, and all 40 legacy IDs. Known gate route distances remain 169.260/175.377 without the test obstacle and 184.554/191.576 with it.
- Actual normal Play Mode playback before/after, 252 rendered Sort frames (seven appearances × two facings × two transfers × nine phases), and 29 boundary/rest portraits across both Nest tiers. The private harness is outside the checkout and is not part of the player.
- Native iPhone 18 Pro / iOS 27.2 Simulator playback uses pinned Unity 6000.3.15f1 with the existing exact iOS module. A separate Simulator SDK development app (`com.johnchang.raccoonrow.sortnestqa`) and disposable profiles preserve the real app's data. Its passive observer only records normal rendering, positions, activity ages and touch counts; it does not change the model, timing or input. The final runtime/resources/scenes/packages match the worktree byte-for-byte across 94 files. QA bundle/product/build/SDK overrides and the observer are confined to the external copy. Seven native cases include the exact layout in both saved Sort facings, both Nest tiers and two cold reloads; all three residents sort in both exact-layout facings.
- Simulator UI input exercised Build, selected-building Move, invalid preview over the Nest, valid green preview, Cancel, outside deselection, and a scavenge departure/return. A cold reload preserved anchors 36/8 in the exact fixture; the earlier comparable fixture also retained 15/8 and its single +2 scrap trip reward (89→91, trips 2→3) without a second credit.

Private evidence root: `/Users/johnchang/Library/Logs/RaccoonRow-sort-nest-20261211/`. See its `REPORT.md`, `regressions.json`, `review/`, baseline/after playback directories, `reproduction/`, `native/device-evidence/`, and `native/final-source-parity.json`. The native cases and frame counts are recorded separately so editor posed frames are not confused with simulator touch playback.

## Remaining acceptance

Review the complete phone-size sequences and actual native frames independently, especially mirrored Sort, rear/end occlusion and all nook entries/exits. On a later authorized physical build, replay the photographed layout on the phone: both tray directions, every appearance/outfit, rear/front/ends, each sleeping nook, resident drops near the Nest and a gate trip. Check a real in-place save update and Home-screen launch. Physical touch, hardware frame pacing and owner visual acceptance are not claimed by this pass.
