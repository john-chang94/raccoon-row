# Raccoon Row

A separate, clean Unity 6000.3.15f1 project. The previous Dumpster Dynasty project remains the source archive and is not edited by this prototype.

1. In Unity Hub choose **Add → Add project from disk** and choose this folder.
2. Open `Assets/DumpsterDynasty/Scenes/Courtyard.unity` if it is not already open.
3. Set the Game view to **9:16 (Portrait)** and press **Play**.
4. Choose **Build → Snack Stash**, the building appears immediately. Drag it across the courtyard (green is valid, red is invalid), then choose **Place**. Amber cells reserve walking/approach space; red cells are blocked. Cancel leaves the yard and Scrap unchanged. Watch a resident take a cookie and eat nearby while the other raccoon continues its routine.
5. Choose **Scavenge** to send an available resident to Back Alley. The yard remains usable during the trip. When the traveler returns, open **Collection** to see the first Blue Bottle Cap. Spend the first haul to **Upgrade Nest Pile**, then **Welcome Pip**.
6. Tap a placed Snack Stash or select it in **Build** to open its bottom bar. **Move** starts a free relocation with **Cancel** and **Confirm move**; **Upgrade** is an honest disabled placeholder until its stages are defined. A tap anywhere outside the selected menu restores the main bar without triggering anything beneath it. After recruitment and another ordinary haul, build the Sort Station; it has the same controls. The fixed Nest keeps its upgrade and recruit actions. Stop and restart normal Play Mode to reset.

This first-playable prototype uses the approved full-body raccoon poses and a full-bleed three-quarter courtyard with a wooded buffer between the hideout and the city.

## Project documents

- [Development blueprint](Docs/Raccoon_Row_Development_Blueprint.md) has the confirmed direction and the sole production roadmap. Its proposed milestones require scope approval.
- [Current scope](Docs/CurrentScope.md) defines the approved first playable. The [repository audit and reuse map](Docs/RepositoryAudit.md) records what the two checkouts support and recommends one bounded follow-up.
- [Art and UI references](Docs/References/README.md) index the approved style and courtyard geometry. [First-playable acceptance](Docs/FirstPlayableAcceptance.md) has the repeatable checks.
- [Decision record](Docs/DecisionRecord.md) and [November validation history](Docs/Archive/FirstPlayable-November2026.md) preserve earlier approvals and test evidence.

## Verification

The editor-only `DumpsterDynasty.Editor.CourtyardSmoke.Run` entry point opens the saved scene, starts Play Mode, and checks scene bindings, independent crew movement, rejected and cancelled placement, the one-time purchase during a trip, shared resident interactions, both gate crossings, the countdown and exactly one loot award. The Nest and cookie interaction are checked across the expanded valid placements, and the checks cover spacing, bounds and migration from older three-plot saves; and the first find cannot be awarded twice. In-memory fixtures also exercise both reward tiers and repeat trips. Use `-batchmode -nographics -projectPath <this folder> -executeMethod DumpsterDynasty.Editor.CourtyardSmoke.Run -logFile <path>` with this version of Unity (omit `-quit`; the smoke test exits when done). Success logs `DD_SMOKE_PASS`. This checks behavior in the saved scene, not graphical touch hit targets on a phone.

## Saves and device verification

Native builds checkpoint local progress, restore a valid backup if the primary is damaged, and settle pending trips on a return without replaying cutscenes or animations. To deliberately preview persistence on the Mac, launch Unity with `-rr-save-preview`; it uses a separate Editor test folder. The default Play Mode and smoke run do not write player saves. The `PlacementSmoke.Run` suite checks immediate preview, mouse/touch pointer phases, invalid boundaries, cancellation, stale-validity rejection, legacy IDs and disk reload. Add `-rr-save-preview -rr-save-preview-directory <isolated folder>` to that isolated batch run to also reload the actual Courtyard scene through its normal `Awake` save path. The `BuildingMenuSmoke.Run` suite checks exclusive outside dismissal (HUD, residents, other buildings and safe-area margins), pointer ownership, disabled Upgrade placeholders, real Nest growth, free moves, saved-facing compatibility, unchanged gate routes and normal scene reload. Run it in an isolated batch project with `-rr-save-preview -rr-save-preview-directory <new isolated folder>`. The batch tests use temporary fixture files and simulated short and 24-hour absences. See the [dated device results](Docs/Archive/FirstPlayable-November2026.md) for TestFlight, simulator and emulator evidence. Structured physical-device acceptance is still open.


## Mobile frame rate

The courtyard requests 60 fps on iOS and Android. Most non-interactive drawing runs only on Unity's repaint pass, and changing HUD labels are reformatted only when their displayed values change. Device refresh, power/thermal limits, and rendering cost can still lower the actual frame rate. The smoke test checks the configured target for a mobile active build target; measure frame times on hardware before treating 60 fps as verified.
