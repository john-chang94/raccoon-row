# Stepped contacts and compact UI — December 13, 2026

This isolated review candidate starts at build 12's published `08285b5fb35db8f97a58721eb9f5a1c6ade5fd2f`, in `~/Developer/Raccoon Row Review/2026-12-13-stepped-interactions`, branch `codex/stepped-interactions-20261213`. John reported stretched-looking Sort arms, a traveling clothespin, and unclear UI on iPhone. His approved animation rule is authoritative in [Blueprint §5.1.3](Raccoon_Row_Development_Blueprint.md#513-authored-stepped-animation-approved-december-13-2026). UI references govern illustrated treatment; John explicitly permits improvements to layout and UX.

## Verified original animation reference

Read-only source: `~/Desktop/projects/Dumpster Dynasty`, pinned Unity 6000.3.15f1, Git HEAD `c78ca88b991f88a717e85ab201852bd6db26ece2`. That working copy has pre-existing changes; the evidence manifest records the exact inspected working bytes, not an assertion that they equal HEAD. Actual PNGs and JSON frame records under `Assets/_Project/Sprites/Atlases_test` were inspected, including a contact sheet of the stationary sequences below.

| Exact PNG | Frames | Selected playback rate | Nominal one-loop duration |
| --- | ---: | ---: | ---: |
| `raccoon_scout_idle.png` | 8 | 2 fps | 4 s |
| `raccoon_scout_sort_gear.png` | 10 | 3 fps | 10/3 s |
| `raccoon_scout_polish_gem.png` | 10 | 3 fps | 10/3 s |
| `raccoon_scout_eat_cookie.png` | 8 | 4 fps | 2 s |
| `raccoon_scout_held.png` | 4 | 3 fps | 4/3 s |
| `raccoon_scout_sleep_ground.png` | 3 | 1.2 fps | 2.5 s |
| `raccoon_scout_sleep_sitting.png` | 3 | 1.2 fps | 2.5 s |
| `raccoon_scout_celebrate.png` | 3 | 1.5 fps | 2 s |
| `raccoon_scout_sigh.png` | 2 | 1 fps | 2 s |
| `raccoon_scout_gasp.png` | 2 | 1 fps | 2 s |
| `raccoon_scout_grumpy.png` | 3 | 1.2 fps | 2.5 s |
| `raccoon_scout_train_fail.png` | 6 | 1.2 fps | 5 s |

The actual call path is `Assets/_Project/Scripts/Map/RaccoonAnimationLibrary.cs`: `UseScoutTestAtlases = true` (line 24), scout-ID selection, `GetAnimationFramesPerSecond` (239) → `GetScoutTestAtlasFramesPerSecond` (647); sort/polish constants are at 31–32. `VisibleCrewController.cs` selects polish/sort plans (1433/1444), constructs a one-loop animation step (1510 onward), then calls `view.PlaySequence` with the library's rate (1226). `RaccoonWorldObjectView.cs` sets `frameDuration = 1 / fps` and advances the sprite index in `Update` (187–218). These are held sprite frames, not interpolated poses. Nominal duration is frame count divided by rate, not a promise of wall-clock behavior under stalled frames. The older eight-frame `raccoon_scout_sleep.png` exists but is not the selected ground/sitting branch above. No legacy raster or unrelated mechanics were imported.

Raccoon Row keeps its already approved input timing: tap reaction 2 s, hold threshold 0.35 s, held-frame cadence 3 fps, release/drop 25/6 s. This pass does not replace its 1.8 s Sort activity with the original game's 10/3 s work duration.

## Reproduced causes and scoped correction

**Clothespin:** normal Courtyard playback after a real model Backlot settlement reproduced the detached prop at 750×1624. The resident stayed in its inspect pose while the prop moved away. The old `GUIUtility.RotateAroundPivot` operation combined a canvas-space paw with a scaled/translated parent GUI matrix. [Unity's implementation](https://github.com/Unity-Technologies/UnityCsReference/blob/master/Modules/IMGUI/GUIUtility.cs) pre-multiplies its pivot rotation. The correction explicitly post-multiplies the local paw-pivot rotation into the existing canvas transform. This preserves the paw under DPI/safe-area translation and mirroring. No actor ownership or cleanup bug was substituted for that reproduced transform error.

`KeepsakePoseFrame` selects eight holds at 0, 0.3, 0.6, 1.1, 1.7, 2.3, 2.8 and 3.0 s through the unchanged 3.2 s activity. The paw has rest/intermediate/lifted positions; the prop has discrete tilts. Its 14 actor-unit size, original sprite, attachment layers and feet remain fixed. No smoothing, orbit, size interpolation or durable state is added. Existing eligibility, dispatch/pickup interruption, traffic cancellation and reload cleanup remain authoritative.

**Sort (refined after independent review):** mathematically rigid segments alone did not ensure a natural silhouette. The first local two-piece candidate was rejected because its elbow seam read as stacked blocks and its mirrored work hand pointed away from the bench. Sort now selects four complete authored arm silhouettes (rest, near-edge A, small lift, near-edge B), separately drawn for each facing. There is no runtime segment rotation, length scaling or interpolation in the Sort renderer. The original body, feet, tail, head and outfit layers retain their registration and size; the relaxed arms use the original paths. The working arm has one continuous outline and a short bend rather than an outlined elbow joint.

`Docs/Art/SortContacts.svg` is the editable 4×4 source for `RaccoonRowSortContacts.png`. Original armless body and foreground layers share the same (200,388) source pivot and 54 actor-unit host; four arm cells per facing share that host. `CourtyardView.SortContact.cs` selects these cells, and `CourtyardAttachments.DrawSortOutfit` substitutes only the Sort body/arm layers while preserving catalog order and wearable filtering. Other action and portrait rendering is unchanged. The near-side hand works when unmirrored; the opposite hand works when mirrored so both make contact on the bench side of the unchanged approach. Paw metadata in the SVG is checked against the actual projected prop coordinates. The previously proposed hanging tray was removed; the original furnishing artwork is restored exactly.

The eight explicit phase holds remain at 0, 0.2, 0.38, 0.6, 0.83, 1.06, 1.28 and 1.52 s in the unchanged 1.8 s cycle. Pickup/release remain at 0.38/1.28 s. The four arm silhouettes are reused across those holds; successive cycles reverse the same short transfer. Feet and body do not translate. Phone-scale and enlarged chronological sheets cover two cycles, both saved facings, three legacy appearances and all four shared outfit combinations. These are authored-pose fixture evidence, distinct from natural runtime playback.

## UI evidence and changes

The six supplied physical screenshots `IMG_2100.PNG`–`IMG_2105.PNG` were inspected against the current game and these canonical illustrated sheets in `Docs/References/Mockups`:

- `ChatGPT Image Dec 2, 2026, 06_40_37 PM-1.png` — courtyard palette, framing and warm illustrated surfaces.
- `ChatGPT Image Dec 2, 2026, 06_40_40 PM-4.png` — illustrated interaction/UI treatment, not a required navigation layout.

| State / supplied evidence | Observed gap | Candidate behavior |
| --- | --- | --- |
| HUD / 2104–2105 | Header floated lower on tall phones; small dock symbols; Collection reused the Cap identity | Header and trip/status stack align with safe-area top. Existing dock gets larger symbols and a separate keepsake-box Collection icon. World projection remains unchanged. |
| Destination picker / 2103 | Dense similar lines and weak separation of dispatch action | Two compact route cards prioritize route, resident/status and a distinct Send action. Existing automatic resident choice and one-tap dispatch remain. |
| Return / 2100 | Compact summary and detailed receipt appeared together; aggregate amounts looked repeated | Compact strip is hidden while details are open. Details say “Rewards already added,” then show each named resident/route and its reward once. Done only acknowledges. Panel height follows content. |
| Finds / 2101 | Item, route and explanation competed | Item title leads, route is secondary, descriptions use a consistent left edge. Existing ownership/unread semantics remain. |
| Crew/outfit / 2102 | Save/Cancel competed with global navigation; weak selected resident/tab | Collection owns its lower panel while open. Strong selected Crew/Finds and resident states; separate Close, outfit toggles, primary Save and secondary Reset. Unchanged draft reads “Outfit saved.” Original look remains available. Close discards an unsaved draft, as before. |

New controls use 44 canvas-unit heights (about 46 points on the tested mini viewport, about 39 pixels at 320-wide desktop capture); the global dock is 51 units high. This is not a claim of Dynamic Type, VoiceOver, or an audited 44-physical-point minimum on every possible device. No new screen, manual crew picker, reward, cost, progression, or active-trip screen is introduced.

## Verification and boundary

Private evidence is under `~/Library/Logs/RaccoonRow-stepped-interactions-20261213`; `REPORT.md` indexes the original candidate; `sort-refinement/REPORT.md` supersedes its Sort-specific implementation and evidence. Both retain exact logs, snapshots, contact sheets, source hashes and native recordings. Nothing in that folder is a production import.

- Pinned Unity focused checks: `SteppedPoseSmoke`, `KeepsakeSmoke`, `BacklotSmoke`, `GateReservationSmoke`, `SaveContinuitySmoke`, `OutfitInteractionSmoke`, `BuildingMenuSmoke`, `SortNestSmoke`, `InputSystemSmoke`, `ResidentTimingSmoke`, `PlacementSmoke`, `CourtyardStartupSmoke`, and full `CourtyardSmoke`.
- The new pose check covers exactly four Sort arm cells, SVG-to-rendered-paw registration, constant pose holds, bounded bench-side contacts in both transfers/facings, unchanged rigid keepsake dimensions, and invariant keepsake paw pivots across 0.889×, 1×, 2.083× and 3× transforms and translated world locations. Existing tests that required continuous motion or the old tray center were updated to the approved discrete-contact contract; their initial failures remain in the private logs.
- Actual canonical Courtyard Play Mode captures at 320×568, 360×640 and 750×1624. The editor capture harness uses disposable progression fixtures and queued Input System mouse events through the real UI; it is not native input. Natural activity captures advance ordinary model/view updates. Posed variant sheets intentionally freeze chosen ages and are identified separately.
- An isolated iPhone 13 mini simulator, QA bundle `com.johnchang.raccoonrow.steppedqa`, uses canonical scene startup, ordinary input and a passive observer only. Native XCUITest taps walk from a fresh save through Stash cancel/place, Back Alley, credited named return, Nest/Pip, outfit Save/Reset, two concurrent routes, clothespin Collection, Sort and relaunch. A separate legacy/mirrored fixture demonstrates natural curiosity → native continuous hold/drag → valid Drop → recovery/reload. Fixture setup is not a physical save or hardware test.
- Save/reward/model/balance/navigation/input sources, scene binding, packages and release startup guard are unchanged. The original working projects and inspected legacy files are preserved. This local simulator export is unsigned and cannot substitute for a Device SDK release build.

Physical iPhone replay, native multitouch, Android runtime, prolonged performance and accessibility acceptance remain unverified. The existing courtyard has no camera zoom/pan control; transform tests cover supported display scales/offsets, not a newly invented camera feature. Other historical animation families have not been broadly redesigned in this scoped Sort/keepsake correction. Independent review of this candidate remains required; no publication or delivery of a game build is authorized in this pass.
