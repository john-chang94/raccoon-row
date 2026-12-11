# Legacy interaction timing — December 11, 2026

The timing pass preserves Raccoon Row’s approved randomly selected single-pose tap and three distinct release faces, and matches the **full original reaction durations**. The original five-frame release is not silently reintroduced. All cosmetic appearances share the same timing. Pickup threshold, responsive touch slop, valid landing rules, busy/UI priorities and shortest routing remain unchanged.

## Original source audit

Read-only original: `~/Desktop/projects/Dumpster Dynasty`, commit `c78ca88b991f88a717e85ab201852bd6db26ece2`. The four relevant scripts, enabled MainGame scene and four atlas JSON files match their versioned blobs byte-for-byte. The historical pickup introduction `accabfd` has the same held/drop constants and grumpy→sigh call path. No alternative newer preserved implementation was found in the projects/Developer/Logs trees. Private copies, hashes and frame counts: `~/Library/Logs/RaccoonRow-timing-20261211/legacy-source` and `legacy-audit.json`.

Actual call path:

1. `HomeBaseMvpController.Update` → `HandleTapSelection` / `HandleHeldRaccoonDrag`. The enabled `MainGame.unity` serializes `raccoonPickupHoldSeconds: 0.35`; `UpdateHeldRaccoonGesture` compares unscaled elapsed time with that value. `CompleteTap` calls `TryPlayRaccoonTapReaction`, or drops an already held resident. The original movement tolerance is 24 screen pixels.
2. `VisibleCrewController.TryPlayTapReaction` → `TryStartTemporaryCrewAnimation("gasp", ..., 1, 5.5f)`. The **5.5 fps argument is only a fallback**: authored FPS is requested.
3. `HomeBaseMvpController` supplies `RaccoonAnimationLibrary.GetAnimationFrames` and `GetAnimationFramesPerSecond`. `UseScoutTestAtlases=true`, so the implemented green Scout uses the test atlas; `gasp` resolves to **1 fps** with **two JSON frames**. The later art-pilot redirect only affects idle/walk, not these reactions. Other historical styles lack equivalent gesture atlas mappings; their absence is not carried forward as cosmetic behavior differences.
4. `PlayHeldRaccoonLoop` directly calls `PlayLoop` with **3 fps**, four held frames. It does not use a different authored rate.
5. `StartDroppedRaccoonReaction` plays **three grumpy frames**, then `UpdateTemporaryCrewAnimation` starts **two sigh frames**. Both calls explicitly disable authored FPS and force **1.2 fps**. Thus the library’s separate 1 fps sigh default is **not** the actual release rate.
6. `RaccoonWorldObjectView.PlaySequence` sets `frameDuration = 1 / fps`, shows the first frame immediately and marks completion only after the final frame’s full interval. One loop is requested. The nominal complete release is `(3 + 2) / 1.2 = 25/6 seconds`, plus render/update scheduling quantization. Legacy animation uses `Time.time`; pickup uses unscaled time. Raccoon Row retains its existing unscaled gesture clock.

## Exact comparison (seconds)

| Meaning | Versioned original | Raccoon Row before | Raccoon Row final |
| --- | --- | --- | --- |
| Pickup input threshold | 0.35 | 0.35 | 0.35 (unchanged) |
| Tap reaction | 2 frames × 1 = 2 total | one chosen pose, 0.45 total | one chosen pose, **2 total** |
| Held cadence | 3 fps: 1/3 per frame | 3 fps: 1/3 per frame | unchanged |
| Held loop | 4/3 total, repeating | 4/3 total, repeating | unchanged |
| Release grumpy phase | 3 × 5/6 = 2.5 | not separate | not separate |
| Release sigh phase | 2 × 5/6 = 5/3 | not separate | not separate |
| Full release duration | 5 × 5/6 = **25/6 ≈ 4.166667** | 3 × 0.24 = **0.72** | 3 × 25/18 = **25/6 ≈ 4.166667** |
| Each currently authored release face | original has 5 frames at 5/6 each | 0.24 | **25/18 ≈ 1.388889** |

Final three-face intervals are `[0, 25/18)`, `[25/18, 25/9)`, and `[25/9, 25/6)` seconds. This is a total-duration match with the approved current pose count, not a claim that three images reproduce the original five-image cadence. No new poses, classes, reward behavior or building redesign were introduced. Raccoon Row’s existing 14 logical-canvas-pixel pre-hold tolerance remains unchanged; it is not confused with the original’s physical-screen-pixel tolerance.

## Implementation and checks

`CourtyardView.ResidentInteraction.cs` records the source-based durations and explicit 3 fps held rate. Reaction expiry is a separately testable part of the same Update path. Capture tools read the actual drop interval so their contact sheets continue to sample each face after timing changes. The existing animation/gesture suites sample the new intervals.

`ResidentTimingSmoke` drives the actual pointer and expiry handlers in portrait Courtyard Play Mode across 30 resident/facing/outfit cases: all three old appearances and every shared outfit combination in both facings. It probes pickup/slop boundaries, held-frame boundaries and wrapping, tap/drop just before and after expiry (0.1 ms probes account for float clock precision), behavior ownership, valid landing, preserved outfits through saves and UI interruption. Float timestamps and frame scheduling mean completion happens on the next Update at/past the deadline; physical frame pacing is a separate acceptance check.

Verification results, native measurements and publication scope are recorded in the completion section below. Private evidence root: `~/Library/Logs/RaccoonRow-timing-20261211`.

## Approved design flexibility

Blueprint **§5.1.2 Interaction design flexibility** and AGENTS.md now record John’s planning permission: simplify/change building design or contact points, or redesign an interaction, if animation authoring becomes disproportionately difficult or time-consuming, preserving player intent where practical. It also applies to future raccoon-to-raccoon interactions. This pass does not redesign existing mechanics.

## Verification completion

Ten scoped suites pass in the isolated publication checkout: ResidentTimingSmoke (30 resident/facing/outfit cases), OutfitSmoke, OutfitInteractionSmoke, ResidentAnimationSmoke (39,820 Sort contact samples), illustrated-art/Courtyard checks, ResidentGestureSmoke, BuildingMenuSmoke, PlacementSmoke, GroundPresentationSmoke and CourtyardLoopSmoke. The building-menu fixture initially reused a populated disposable profile; rerunning the remaining suites with fresh unique profiles passes. The iOS export-compliance smoke also passes separately. Exact commands/results and raw logs are in `regression-results.json`, `run-regressions.py`, `finish-regressions.py` and `ios-compliance.log`. No runtime source changed after these successful suites.

The actual Courtyard scene also launched successfully in the existing editor at Portrait 360×640. A fresh isolated unsigned **SimulatorSDK/ARM64** development app (`com.johnchang.raccoonrow.timingqa`) was built with the pinned Unity 6000.3.15f1 editor and its already-installed matching iOS module, then exercised on the existing iPhone 18 Pro / iOS 27.2 simulator. No module install or distribution archive was made. A QA-only observer freezes autonomous wandering for reproducible targets, leaves unscaled gesture clocks untouched, and records actual native touch events and rendered frames. It is excluded from the publication source.

Native measurements (seconds, including render-frame quantization):

| Observation | Samples | Observed range |
| --- | --- | --- |
| Tap → normal | 4 | 2.016148–2.016389 |
| Pressed → held | 5 | 0.350000–0.366660 |
| Held-frame interval | 20 | 0.333260–0.350040 |
| Complete release → normal | 4 | 4.166915–4.174442 |

Milo, Bean and equipped Pip each receive real simulator tap/hold/release events. Bare Pip was tested through Collection → Crew, both wearable toggles, Save, tap/hold/release and app restart; the saved empty neck/backpack slots and bare rendered appearance survive reload. The first Bean release was superseded by a new Pip touch near its deadline; a separate uninterrupted Bean release measures 4.166915 seconds. All raw events are retained, including that interrupted observation. The 36-frame `native/native-timing-contact-sheet.png` shows every observed tap, held-loop and release face for the three residents plus bare Pip. `native/portrait-bare-reloaded.png`, full-resolution captures, `native/measurements.json` and export/Xcode logs preserve the evidence. The QA marker was retired and only the QA app was stopped afterward.

**Limits:** these are simulator touch events, not physical iPhone testing. Sustained native held-drag movement, invalid native drops, native busy-work controls, every native outfit/facing/work combination and physical frame pacing remain pending. Desktop model/handler/render tests cover those gameplay/visual combinations as documented in the outfit and animation reports. Freezing autonomous motion is not evidence of normal native main-loop timing. No distribution/upload/store action occurred.

## Publication boundary

Publish the reviewed art, fixed-length Sort arm, three-resident input, layered outfits, this timing pass and planning guidance from the isolated worktree `~/Developer/Raccoon Row Review/2026-12-11-courtyard-timing`. The audited iOS-only Boolean export hook is a separate commit; its source matches the verified build-4 hook and its focused regression passes. Runtime dependencies still contain no added networking/crypto/plugin libraries.

Leave the original checkout's parked `CourtyardBalance.cs`, `BalanceSmoke.cs`, their metadata, `Docs/BalanceContract.md`, balance-only README/RepositoryAudit changes, and Android PlayerSettings changes local. The publication copy of CourtyardModel/CourtyardSaveStore retains only the outfit additions; the balance portion of CurrentScope is also excluded. Generated test profiles, captures, QA observers, Unity exports and Xcode output remain under the private evidence directory. Publication commits and the verified remote SHA are recorded in the private completion report after push.
