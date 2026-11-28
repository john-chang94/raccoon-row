# Decision record

- **Clean project.** Start next to the original, not over it. Preserve the former prototype as reference. No legacy script, scenes or asset trees were carried over.
- **Selective visual reference.** Reuse exactly the canonical green- and orange-scarf CardArt thumbnail PNGs as temporary markers; characters are a design anchor, not an excuse to import uncertain legacy art.
- **First proof.** Implement one building the crew visibly uses on its own. This joins settlement placement and daily activity without settling the rest of the economy or locking the production layout.
- **Temporary presentation.** Fixed logical portrait canvas, originally three plot choices (now superseded by the grid), no persistent UI kit or production scene architecture. Assess actual touch behavior and visual art at the next milestone.
- **First gate trip.** Test both pillars together: the selected resident leaves and returns visibly, and the others stay active, and building stays available. The short one-resident trip and reward values are fixture tuning, not production balance or a restriction on future concurrent trips.
- **Source of truth and review.** John approved the current Play Mode baseline and named the finalized November 18 vision and vertical slice brief as the reference for Raccoon Row. Run routine playtests without asking John to retest each step. Bring significant changes in gameplay, scope, established character art, or major visual direction to John for review.
- **Courtyard life and first discovery.** Start with two staggered Nest Pile rest spots, use the existing thumbnail markers to block out the cookie handoff and seated snack, and guarantee the first Back Alley collectible without changing later scrap odds. Reserve production poses, Nest upgrade, recruitment, Sort Station, and persistence for later passes.
- **Growth and furnishing.** Guarantee enough from a normal first haul to upgrade the Nest and recruit Pip, using a distinct approved purple-scarf thumbnail. A movable Stash and optional Sort Station use vacant plots; a third resident shows why the upgrade matters without adding role stats. Sort is ambient, not additional currency.
- **Save boundary.** Store progress and the already chosen pending haul as a versioned local snapshot, with atomic replacement and a prior valid backup. Do not persist transient actor poses or replay them offline. Offline income rate and cap are prototype values. Keep normal Play Mode disposable; validate native persistence and app lifecycle separately on hardware.

- **First-visit UI.** Use the approved compact UI and Build & Placement mockups as layout references. Keep one in-yard dock, one compact tray and explicit placement/cancel; no tutorial or separate scavenge screen. Unlock the Sort tile only after Pip arrives. This is blockout UI polish for the current slice, not a production art decision or store update.

- **Grid placement.** Temporarily show the buildable strip during placement, snap to a footprint, show clearance failures, and commit only on Place or Move. Keep the existing economy and free relocation. The grid, footprint sizes, and lane geometry are prototype values. Keep entity appearance and movement non-gridlike in normal play. Ship no TestFlight update from this step.

- **Cosmetic-only residents.** No species classes, roles, exclusive jobs, or stat differences tied to appearance. Residents use the same snack, sort, and rest behaviors. The Scavenge button chooses an available resident in rotation without interrupting an active building visit; the compact HUD shows that resident. Old portrait filenames identify artwork only.

### Courtyard furnishings pass
- Used the approved found-to-fixed silhouettes for the three slice buildings: repurposed drawer with staggered mats, cookie crate and connected sorting workbench. A shallow canopy + the third mat make the one Nest upgrade readable. Wider ground mats reserve room for a future curled sleeping pose; current resident portraits are unchanged.
- The tray and resident use the same whole cookie at the handoff. The bite changes the prop silhouette; the Sort Station moves a visible salvage washer between trays. Existing footprints, plot selection, autonomous visits, progress and economy are unchanged.

### First collectible and resident poses
- A small New badge points to Collection after the first bottle cap, including when the first trip completes while away. Opening Collection dismisses it across launches. Old saves keep the cap without falsely flagging it as new. No popup, loot changes, or extra inputs.
- All three cosmetic looks have a curled ground-sleep drawing and a separate two-paw seated snack pose. Nook coordinates, role-free actions, snack duration, and the HUD portraits remain as before. The walk and Sort Station poses were deferred from this batch.

### Sorting reach
- Residents stop slightly to the right of the Sort Station so they no longer block the whole worktop. One visible washer stays in the source tray during reach, moves with the paw, and stays in the opposite tray after release. The next visit reverses the motion so the washer does not jump back. Same activity duration, clearance, role-free visitors, and no resource boost.

### Full-body walking
- Four equal 0.25-second pose holds drive alternating planted and lifted feet with a fixed foot size. Stride widens for the faster gate lead-in and return, and left/right facing follows actual horizontal movement. Vertical movement retains the last orientation. Movement and the idle/rest transition are based on the simulation rather than shared clock bobbing. The traveling portrait in the HUD stays unchanged.
- No changes to travel speed, pathing, scavenge duration, random outcomes, rewards or the 60 fps mobile display target. This is still a stylized sprite gait, not precision foot IK.

### Full-body sorting
- Sorting now keeps the standing silhouette and feet at the walking scale. The resident plants their feet and leans toward the tray; the active arm replaces the bench-side arm instead of adding another limb. The paw and single washer still share the same anchor while held. No changes to movement, activity or rewards.

## Quiet courtyard scenery
- Replace the rectangular skyline, fence and ground marks with one registered, editable flat scenery layer based on the approved Flat Gate sheet. Keep the existing skyline height, fence boundary, gate opening, four sparse weed locations and clear placement area; irregular muted patches stay disconnected. The gate art, grid, furniture anchors, resident actions, navigation, economy and saves are unchanged. No Nest charm is included.

### First-visit action clarity
- The first snack now hands off to a Scavenge cue instead of a permanent congratulatory message. Green emphasis follows Build, the first Scavenge, then the available Nest upgrade or Welcome Pip action; an open tray keeps its own Close control emphasized. The existing New badge remains separate and never blocks growth.
- Restored Stashes skip the snack-discovery message even though the session counter resets. Pip’s welcome lasts six seconds only after recruitment in this session, and cannot replace a newly available build action. Completed steps do not replay on return. No tutorial modal, new progression flags, save-format changes or gameplay changes.
