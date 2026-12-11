# Saved courtyard continuity — December 11, 2026

Local continuation from pushed `b7865e9cecd6505b94c297893b08737a218d9547`, in `~/Developer/Raccoon Row Review/2026-12-11-courtyard-timing`. This is a first-playable reliability increment before progression expansion. No economy tuning, new content, timing change or old-worktree reset is included.

## Confirmed failure and behavior

The baseline `Load(out bool)` returned null both for absent data and for an unsupported/unreadable existing save. Courtyard Awake then restored a fresh model and checkpointed it. A disposable version-3 fixture reproduced the overwrite (`baseline-reproduction.log`). The problem also affects unknown outfit schemas and a profile with no readable primary/backup.

`CourtyardSaveStore.Load()` now returns a result with an explicit Empty, Primary, Backup, Unreadable or NewerVersion status. Missing primary and backup allow a fresh visit. A valid primary loads normally; a corrupt/missing primary may recover a valid backup. A future snapshot or outfit version in either file protects both. Files that cannot be read, directories occupying a save path, oversized data, or corruption without a valid backup block startup. The existing 4 KiB limit and non-candidate temp file remain unchanged. `Write` rechecks the same boundary even for callers that never loaded first; it cannot overwrite protected files, backups or an interrupted temp file.

Blocked startup shows the existing illustrated background and a compact Retry panel. It does not display fabricated balances/residents, run the simulation, accept world actions or checkpoint a replacement profile. Retry re-reads the same files; when a supported valid save becomes available, normal Restore and checkpoint resume. A newer-version notice asks for an app update. There is no destructive reset or automatic migration from an unknown schema. Ordinary write failures during a running visit retain the existing unsaved-progress notice/retry behavior.

## Compatibility and gameplay

Version 1 plots 0/1 still migrate to stable anchors 8/11. Version 2 anchors, mirrored legacy placements, legacy green/orange/purple identities and pending traveler/reward are unchanged. Old saves gain the explicit outfit fields through the existing migration; intentional empty equipment remains empty. A locked four-Scrap haul is never rerolled. Backup recovery preserves the previous valid backup while repairing the primary. Receipt and Collection acknowledgment remain separate and do not grant again on relaunch.

ResidentTimingSmoke additionally verifies the existing global single-gesture policy: another resident's tap is ignored during a tap/release reaction and accepted after expiry. This is intentional ownership, not missing Pip registration. No gesture duration, pose or runtime handler changed in this continuation.

## Verification and evidence

Private evidence: `~/Library/Logs/RaccoonRow-save-continuity-20261211`. `source-before.json` fingerprints the published starting point; `parked-before.json` records the older worktree's balance/Android files. The native export has a separate complete source SHA-256 manifest and distinct disposable bundle ID. QA observers/fixtures are outside production source.

`SaveContinuitySmoke.Run` uses a fresh explicit preview directory and actual Courtyard Play Mode: seven protected-file cases, direct write-without-load, v1/v2 forward migration, backup repair, ignored interrupted temp, blocked Awake/update/pause/quit, failed Retry, successful Retry and one-time pending-trip settlement. The first baseline run fails on the reproduced overwrite; the fixed suite passes. A test-only missing SessionState default argument was corrected before running the suite.

Run this suite using the FirstPlayableAcceptance isolated batch convention with `-rr-save-preview -rr-save-preview-directory <new absolute directory>`; do not add `-quit`. It retains disposable profiles for inspection. Broader regression and native/portrait results are recorded at checkpoint completion below.

## Completed local checkpoint

All seven suites passed: SaveContinuitySmoke, ResidentTimingSmoke (30 appearance/facing cases, including the existing global gate), OutfitSmoke, CourtyardSmoke, BuildingMenuSmoke, PlacementSmoke and CourtyardLoopSmoke. The continuous loop covers ordinary first visit, both trips, Sort, move, Nest/Pip growth, 24-hour return and reload. No runtime animation/timing, model, route/grid or outfit code changed.

Actual Courtyard Play Mode at 360×640 displayed the protected future-save panel, rejected an unchanged Retry without modifying the file, then loaded a supported pre-outfit v2 profile through the same button. The restored portrait retained three legacy appearances including purple Pip, mirrored Stash/Sort and the durable +16 Scrap receipt (12 capped away Scrap plus the locked four-Scrap haul). The panel reuses approved surfaces and palette; no new art assets were introduced. The checkpoint was subsequently independently reviewed and authorized for publication and a signed iPhone build.

The existing iPhone 18 Pro / iOS 27.2 simulator ran a fresh ARM64 Simulator SDK export from these exact 127 Asset files, with only a private passive observer added in the isolated QA project. The bundle is `com.johnchang.raccoonrow.continuityqa`; its plist identifies `iphonesimulator27.2`. This is an unsigned Development simulator app, not an iPhone distribution artifact. The observer records actual state/touch count and captures frames; it does not position actors, inject input, accelerate time or change simulation.

Using Device Hub native simulated touch through the actual app: opened Build, saw immediate green preview, dragged to the red gate target with Place disabled, canceled, then built the Stash. Sent the first trip, backgrounded it with Home during Scavenging for 15.81 seconds, then resumed. Exactly one two-Scrap/one-Food haul and the Blue Bottle Cap arrived; dismissing the receipt kept Collection unread until opened. Normal controls upgraded Nest, recruited Pip with the default green bandana/backpack, removed both in Crew and saved. Cold terminate/relaunch retained the empty slots and original Milo/Bean looks without granting another haul.

In that same disposable app, a future-version primary with a valid backup showed protection. Retry and outside taps left primary and backup byte-identical. Corrupt primary/backup fixtures showed the unreadable notice and also remained unchanged. Restoring the backed-up supported profile then tapping Retry resumed normal play. Building select, Move to the gate, Cancel and a lower safe-area outside tap worked after recovery; final save retained Stash anchor 11, upgraded Nest, three residents, one completed trip, zero Scrap/Food and Pip's intentional empty slots. See `native/device-evidence/events.log`, preservation records and portraits under the private evidence root.

`provenance-verification.json` confirms all 127 exported Asset inputs exactly match the continuation source, all 83 approved art/resource/scene files match b7865e9, and the nine recorded parked balance/Android files are unchanged. Unity-generated empty Android icon defaults in this clean worktree were removed after the editor closed. No module installation, commit, push, upload or distribution build occurred.

Limits: native input is simulator-generated touch, not physical contact. This pass did not repeat a native all-style gesture/Sort sequence matrix; timing/gate/outfit regressions ran in the Editor suites. Physical touch, sustained frame pacing/thermals, real storage permission failures and OS memory-pressure eviction remain unverified. Directory/oversized fixtures cover blocked file access conservatively; backup recovery and future-schema protection are not a way to reconstruct truly corrupt data.

## Scope and next dependency

The accepted art, neck-bandana/backpack layering, route/grid constraints, first-playable economy and gesture times are unchanged. The older `codex/courtyard-balance-contract` checkout stays untouched. Its prepared immutable destination/balance contract was inspected read-only but not incorporated: this pass closes a reproduced data-loss gap rather than mixing a refactor into it. Before expanding progression, review that bounded contract against the current outfit/save boundary, then define a second destination and meaningful upgrade content/costs/art through the blueprint gate. Physical touch/performance and OS memory-pressure eviction remain independent acceptance.
