# First playable acceptance

Before a release, follow the [release startup gate](ReleaseStartup.md). Build 11 shipped an unbound Courtyard controller from a faulty import cache despite a successful compile/archive. Require the automatic scene/controller guard and visible normal release-equivalent launch, first tap, save migration and relaunch evidence.

The accepted wooded-city environment and character art are frozen. Validate one continuous player loop before adding mechanics: autonomous home life, a player-built Snack Stash, a gate haul and discovery, Nest/Pip growth, optional sorting, then a useful and reliable return. See the [approved first-playable scope](CurrentScope.md) and the [development blueprint](Raccoon_Row_Development_Blueprint.md).

## Repeatable scene integration

`DumpsterDynasty.Editor.CourtyardLoopSmoke.Run` loads the saved Courtyard entry scene and lets its normal Update drive resident activity and gate travel. It invokes the model actions used by the HUD, then reloads the actual scene through the production save/restore boundary. It does **not** synthesize pointer input or measure device performance. Keep manual touch/render checks below alongside it.

Run in an isolated copy of the current Assets, Packages and ProjectSettings, never against the editor's open project. Use a new empty disposable save directory. The runner refuses a nonempty directory and retains its checkpoints for inspection. Do not add `-quit`: the asynchronous runner exits itself with 0 on success or 1 on failure.

```sh
# Set UNITY to the installed Unity 6000.3.15f1 executable.
: "${UNITY:?Set UNITY to the Unity executable}"
# Set RR_TEST_PROJECT to an existing isolated copy of this revision first.
: "${RR_TEST_PROJECT:?Set RR_TEST_PROJECT to the isolated project copy}"
RR_PROFILE=$(mktemp -d /private/tmp/rr-first-playable-save.XXXXXX)
"$UNITY" -batchmode -nographics -projectPath "$RR_TEST_PROJECT" \
  -buildTarget StandaloneOSX \
  -executeMethod DumpsterDynasty.Editor.CourtyardLoopSmoke.Run \
  -rr-save-preview -rr-save-preview-directory "$RR_PROFILE" \
  -logFile "$RR_PROFILE/../rr-first-playable-loop.log"
```

Expected terminal marker: `RR_FIRST_PLAYABLE_PASS`. The step markers cover:

1. Normal scene entry, two residents with staggered rest, movement, and the loaded 1280×2048 non-readable scenery resource.
2. Invalid placement, cancel without spending, confirmed Stash and autonomous pickup/seated snack; first-trip cue follows the payoff.
3. Both gate crossings, the locked preset reward once, first food/find, New acknowledgment and affordable Nest/Pip growth.
4. Pip reaching the added nook, a second ordinary trip, optional Sort occupancy/cost, blocked/cancel/free Stash relocation, and actual sorting plus another snack after moving.
5. The same progressed profile carrying a pending trip through a simulated 24-hour absence, actual scene Awake/Restore, capped away income and a durable receipt.
6. Duplicate pause/resume callbacks, immediate scene relaunch, receipt acknowledgment and another relaunch with unchanged rewards and no repeated first-visit prompts.

The existing `DumpsterDynasty.Editor.CourtyardSmoke.Run` remains the broader regression for grid/projection, gate/pose/prop contact, preset probabilities, legacy migration, corrupt-primary recovery, failed-write retry and receipt/New independence. Run it in an isolated copy without the editor-preview save arguments. No need to repeat it after documentation-only changes.

## Manual portrait loop

Use the ordinary Courtyard scene and normal controls at standard 360×640 and tall 360×840 Game view sizes. For a saved visit in Editor, opt in with `-rr-save-preview -rr-save-preview-directory <new disposable folder>`; normal Play Mode otherwise starts fresh. Never point this at a player save.

| Check | Expected result |
| --- | --- |
| Fresh entry, hands off | Two residents already do different things; silhouettes and blankets remain readable. |
| Build → Snack Stash | Cost and next action are clear; grid appears only while placing. |
| Invalid tap, disabled confirm, cancel | No spend or building; cancel restores the normal dock. |
| Select and confirm | One purchase at the selected anchor; resident approaches, picks up a cookie and eats nearby within about a minute. |
| First Scavenge | Thumbnail/count, Scavenging label and countdown stay readable; gate opens before both crossings, closes afterward; Build remains usable. |
| First haul and Collection | Scrap plus guaranteed first food/find once; New attached to Collection; opening it clears New while retaining the find. |
| Nest upgrade → Welcome Pip | One additional visible nook, then a third resident who reaches it; cue is brief and does not bury the next useful action. |
| Optional second trip and Sort | No first-find food repeated; blocked overlap explains spacing; a valid purchase leads to an autonomous one-washer sorting action. |
| Move Stash | Blocked/cancel preserves location and balance; free valid move preserves access and any already-carried cookie. |
| Relaunch progressed visit | Layout, crew, currency and finds persist; snack discovery/Pip welcome do not replay; autonomous life resumes. |
| Return from a pending trip | Already-added gains are shown once in the durable receipt; OK and Collection's New remain independent; reopening does not duplicate credit. |

Capture game-only entry, discovery/growth, an interaction, and restored state when the revision changes behavior or presentation. Record exact source hashes, profile paths, dimensions and assertion/log paths outside the checkout.

## Existing mobile devices

Reuse the existing Pixel 9 and iPhone 18 Pro only, with local development builds and disposable app data. Preserve existing disposable progress during an in-place update; use a separate explicitly disposable profile for a fresh run. No real-save erase, additional device, runtime download or store upload.

Check actual touch and safe areas, placement, gate/growth, OS Home/background, cold relaunch and one reward. On iOS, inspect the actual `Resources.Load<Texture2D>("RaccoonRowProjectedScenery")` result (dimensions, format, `isReadable`) when the toolchain is healthy. A successful export/native compile does not count as an installed runtime test. Stop repeated simulator stalls and report the unverified behaviors.

Physical-device first impression, sustained frame time, power/thermal behavior and OS memory-pressure eviction remain separate acceptance. Retain the 60 fps request, but never infer phone performance from Editor or simulator speed.

## Resident interaction checkpoint

In the ordinary courtyard, tap either roaming starting resident for one held expression. Hold for 0.35 seconds to lift it, then drag the ground shadow to unoccupied ground in the existing buildable yard or its front approach. A blocked yard target shows a cross, and releasing there returns the resident to its pickup spot. A valid release plays three reaction frames before roaming resumes. A blocked release, lost focus or second touch clears the gesture. Working and traveling residents are ineligible.

Run `ResidentGestureSmoke.Run` using the same isolated batch Play Mode convention as the courtyard smoke tests. It checks frame selection, pointer ownership, placement and trip arbitration, and a primary save written during a hold. Run `DumpsterDynasty.Editor.CourtyardLoopSmoke.Run` separately for the complete progression and away-return loop.

On December 3, 2026 the Pixel 9 emulator verified tap variation, Build interception, blocked and valid drag releases, and OS Home during a hold. The iPhone 18 Pro simulator verified a native tap, Build interception, stationary release with recovery, and a blocked drag. Both used disposable QA apps. First-time discovery on a physical phone remains open. That checkpoint covered the green resident. The orange parity test also checks equal-depth selection, foreground busy exclusion, pointer ownership and independent landing. Both native QA apps subsequently recorded an orange tap, four looping held cells, three ordered landing cells and a green tap. Pixel captured all three orange tap expressions. On iPhone the relaunched save contained the placed Stash and one completed trip. A passive QA observer supplied eligible coordinates for these native touch runs.

### Attachment motion and overlap

Use the green resident's leaf clip and the Snack Stash front-board plaque from the [attachment authoring guide](Art/README.md#removable-courtyard-attachments). From a fresh courtyard, place the Stash and follow the first snack visit through approach, tray contact, carry and seated bite. The clip should stay at the ear through facing changes, with the eyes, receiving paw and cookie distinguishable. The plaque stays on the crate as the resident passes it.

For repeatable depth checks, compare the same pose with both parts off, clip only and both parts on. Put the resident behind the crate, then in front. The crate should cover the resident wherever their silhouettes overlap on the far side. On the near side, visible plaque pixels should be a subset of its unobstructed silhouette. Pick up a free resident, drag across the crate and release on clear ground. Check the lifted figure, grounded shadow, three distinct landing expressions and first autonomous step at courtyard scale.


### Ground routes and placement

The grid extends across visible courtyard ground. Original plot IDs keep their eight-column encoding; appended IDs cover the remaining ground without renumbering saved placements. With the placement tray open, pick an outer center and compare the preview with the committed position after relaunch. A move onto occupied feet must be rejected before any cost or position changes.

Follow a roaming and a resting resident through the gate. On unobstructed ground the approach to the inside sill is straight. At a building, the foot should turn only at necessary clearance corners. On return the same rule applies from the sill to the home position. Watch each enabled Nest mat through its front entrance, including the third after upgrade. Test drops on unoccupied buildable floor, the walking apron, and the solid rear rail. Sleeping, snack and sorting capacity follow the existing activity rules.


## December 10 full-ground placement follow-up

- Open the saved Courtyard scene at 360×640 portrait. Build shows the full visible floor grid; selection immediately displays the correct Stash/Sort sprite.
- Drag through clear foreground cells, gate/fence, Nest, shrubs, a resident and an occupied furnishing. Keep the preview at the dragged snapped cell, green only when valid, red otherwise. Release does not confirm. Invalid Place/Move cannot spend or move anything.
- Confirm a clear extended placement, cancel relocation, then test a valid free move. Load through the normal opt-in Editor save path using an isolated directory; preserve placement and balance with no transient ghost.
- Keep all 40 existing anchor IDs and v1 plot migration. Validate Nest mats, cookie/sort contacts, arrival points, gate access and shortest clear routing after placement. The isolated first-visit fixture currently accepts 55 layouts, including 20 foreground positions; live feet can temporarily invalidate candidates.
- Run `PlacementSmoke.Run`, `DumpsterDynasty.Editor.CourtyardSmoke.Run`, and `ResidentGestureSmoke.Run`. The placement suite with the README's isolated save arguments exercises an actual Courtyard scene reload. Native iOS/Android touch and hardware performance remain unverified in this pass.


## December 10 selected-building controls

- Tap a placed Snack Stash or Sort Station, or select an owned item in Build. The building name and adjacent Move/Upgrade controls replace the main bar. No Flip, Back or “Move for free” subtitle. Upgrade is disabled and labeled “Not available yet”: no next-stage art, costs or benefits are defined for either furnishing.
- Tap anywhere outside the menu, including HUD, residents, another building, side/bottom margins and safe-area letterboxing. Deselect only: do not activate the control or resident underneath, or switch selection. A drag, canceled pointer or second touch must not turn into a tap. A subsequent fresh gesture can use the main bar or resident normally.
- Move opens Cancel and Confirm move with the full-ground grid and immediate preview. Drag over valid ground, gate and another furnishing. Invalid red previews stay at the pointed location and cannot confirm. Cancel restores the original placement and selection; confirmation returns to the selected bar. Both moves remain free. Outside dismissal does not interrupt placement.
- The fixed Nest exposes its existing Upgrade, then Welcome Pip. Before the first haul, Upgrade explains the prerequisite; after growth, it says Fully upgraded. Do not offer unsupported movement. Existing growth actions also remain available from the main yard.
- Save after a move and Nest/Pip growth, then reload through normal Awake. Positions, balance and any previously saved facing survive; transient selection/preview clear. Old v1 and v2 saves default to original facing. Passive mirrored attachments and cookie/washer contacts remain compatible with earlier saves; there is no active flip action.

`BuildingMenuSmoke.Run`, `PlacementSmoke.Run`, `ResidentGestureSmoke.Run` and `DumpsterDynasty.Editor.CourtyardSmoke.Run` passed in an isolated project. They cover exclusive mouse/touch-phase outside ownership, three safe-area layouts, placeholders without charge, real Nest growth, free move confirm/cancel, working interactions, old saves, actual scene reload and shortest clear routes. Visible 360×640 Courtyard Play Mode checks cover Build, immediate preview, red gate/Nest targets, confirmed placement, selected controls, disabled Upgrade, move/cancel, HUD/other-building/bottom/side dismissal and real Nest upgrade/recruitment. The continuous `CourtyardLoopSmoke.Run` also passed first visit, both trips, sorting, a 24-hour return, duplicate callbacks and durable receipts. Visible opt-in stop/restart retained the moved Stash, prior facing, Nest/Pip growth and seven Scrap with no selected menu; the Sort menu and canceled occupied move were also checked. Native simulator/device touch was not run: this Unity installation has only MacStandaloneSupport; no modules were installed. Private code baselines and test logs are under `~/Library/Logs/RaccoonRow-upgrade-menu-20261210`; portrait captures are retained in the private task transcript.

## December 11 save-continuity acceptance

- A missing primary/backup starts normally. An unreadable or newer-format existing save shows a compact Retry state and preserves all files; no fresh progress is written. Test Retry both before and after a readable supported file becomes available in an explicitly disposable QA profile.
- Load v1 and pre-outfit v2 fixtures forward: retain layout, mirrored placement, legacy Pip, locked rewards and durable receipts. Corrupt-primary recovery still uses and preserves the valid backup. Check intentional empty outfit slots separately.
- Run `SaveContinuitySmoke.Run`, the existing Courtyard/loop, outfit, placement/building suites and `ResidentTimingSmoke.Run`. The latter now checks a second resident during and after reaction expiry; the deliberate global single-gesture gate is unchanged.
- Use the current pinned editor's iOS support at `Unity-6000.3.15f1/PlaybackEngines/iOSSupport`; the older statements about an absent module were superseded by the verified build-4 and December 11 simulator exports. Native simulation still does not establish physical-device performance.
- Record the exact source hash manifest, base SHA, disposable bundle/profile and observation method. See [Save continuity](SaveContinuity.md).

## First-visit clarity checkpoint (December 13)

Follow the [normal-input fresh-save acceptance](FirstVisitGuidance.md#repeatable-acceptance) at both 320×568 and 360×640, including first placement cancellation, the low-haul post-Pip frame after the welcome fades, explicit already-paid receipts, Collection New focus, two manual routes and reload. A high first haul leaves exactly two Scrap after Nest/Pip; the low haul leaves zero. Sort is never a prerequisite. Automated model fixtures and queued mouse/native simulator input must be labeled separately from physical touch evidence.
