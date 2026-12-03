# Repository audit and legacy reuse map

Static inspection on December 3, 2026. Raccoon Row runtime baseline is `15765c4ad2f914653d60a3c9e514e90867dee25d` on `main`, with the owner’s new blueprint and four PNGs present locally. The separate Dumpster Dynasty Unity checkout is clean on `main` at `c78ca88b991f88a717e85ab201852bd6db26ece2`. Legacy paths below are relative to that checkout. Both target Unity 6000.3.15f1. This pass did not run either game, audition audio, run tests or rebuild.

- **Confirmed design:** [blueprint §2 and confirmed art/interaction requirements](Raccoon_Row_Development_Blueprint.md) govern role-free residents, Food/Scrap, visible gate travel, expressive direct interaction and character-matched solid-color art.
- **Approved acceptance scope:** [Current scope](CurrentScope.md) caps this first playable at three structure families, one Nest upgrade and one active trip.
- **Proposals:** Expanded quantities, additional destinations, automated dispatch rules, rotation, layered cosmetic implementation and future panel layouts need their respective milestone decisions. The [four approved style sheets](References/README.md) illustrate examples of these.
- **Runtime evidence:** Source and tracked assets establish the paths below. [November validation history](Archive/FirstPlayable-November2026.md) records earlier runtime checks. The December 1 signed IPA (1.0 build 0) and Play AAB (1.0 code 1) were verified locally from the current runtime commit. Signing evidence does not extend device gameplay acceptance.

## Raccoon Row implementation

| System | Source evidence and current limit |
| --- | --- |
| Entry and input | [EditorBuildSettings.asset](../ProjectSettings/EditorBuildSettings.asset) binds [Courtyard.unity](../Assets/DumpsterDynasty/Scenes/Courtyard.unity). [CourtyardView.cs](../Assets/DumpsterDynasty/Runtime/CourtyardView.cs) lines 124–156 drive the model and lifecycle; 198 onward draws the courtyard and HUD, 419–424 handles placement input, 620 onward draws residents. No resident pointer interaction handler, audio clips or playback controller found in the current game. |
| Residents and growth | [CourtyardModel.cs](../Assets/DumpsterDynasty/Runtime/CourtyardModel.cs) lines 8–17 define fixture costs, the hard-coded Pip label and Back Alley. Lines 158–180 gate the Nest upgrade and recruit. Lines 253–332 use fixed resident slots and activity state; no imported name catalog or persistent per-resident display name. Stash handoff/nearby eating and Sort animation are behavior, not role-dependent production. |
| Trips and discovery | `CourtyardModel.cs` lines 120–156 pick an eligible slot and lock a single pending haul; 434–488 progress departure, countdown and return, settle once and award first Blue Bottle Cap. Current Collection has this obtainable find and its unread marker, not the legacy catalog. |
| Placement and projection | `CourtyardModel.cs` lines 334–413 implement placement, cancel, clearance and free Stash relocation. [CourtyardProjection.cs](../Assets/DumpsterDynasty/Runtime/CourtyardProjection.cs) lines 8–56 share the forward/inverse ground basis and anchor picking. [CourtyardGrid.cs](../Assets/DumpsterDynasty/Runtime/CourtyardGrid.cs) owns the 8×4 layout. Fixed courtyard framing, no connected-area simulation. |
| Persistence and testing | `CourtyardModel.cs` lines 181–250 snapshot/restore the locked haul, cap away returns and keep the receipt. [CourtyardSaveStore.cs](../Assets/DumpsterDynasty/Runtime/CourtyardSaveStore.cs) lines 9–118 cover v2 data, v1 compatibility, primary/backup validation and replacement. [First-playable acceptance](FirstPlayableAcceptance.md) identifies the actual scene runner and separates model-driven checks from native touch and hardware. |

## Legacy names: reuse the ordered data

`raccoon_names.md` lines 1–39 match, entry for entry, `Assets/_Project/ScriptableObjects/Raccoons/raccoon_name_catalog.asset` lines 15–53:

```text
Milo
Pip
Bean
Mochi
Pebble
Pickles
Biscuit
Maple
Clover
Acorn
Hazel
Ash
Toby
Button
Fig
Noodle
Poppy
Moss
Fern
Juniper
Nori
Toast
Dumpling
Sprout
Chestnut
Sunny
Rain
Patch
Tinker
Sprocket
Zippy
Dash
Pockets
Crumb
Nibbles
Rusty
Scoot
Wiggles
Boop
```

`Assets/_Project/Scripts/Editor/RaccoonNameCatalogImporter.cs` lines 13–66 reads and trims each line in order, skipping blank lines/headings and removing leading bullets. `Assets/_Project/Scripts/Data/RaccoonNameCatalog.cs` lines 9–40 stores and looks up by index without shuffling or deduplication. `Assets/_Project/Scenes/MainGame.unity` line 399 leaves the direct catalog reference empty; `Assets/_Project/Scripts/Map/HomeBaseAssetLibrary.cs` lines 29 and 143–173 supply the asset through the loader. `Assets/_Project/Scripts/Map/HomeBaseMvpController.Queries.cs` lines 478–515 and 611–635 prefer the saved name, fill blanks by roster index and return empty with an error for missing/exhausted data. Display can fall back to style name or “Crew.” `Assets/_Project/Scripts/Map/HomeBaseCrewZoneWorkflow.cs` lines 130–155 and 201–204 use crew count as the next index on recruitment. There is no used-name search or wraparound. The list itself has 39 unique names. Sequential assignment would make Pip the second initial name, while Raccoon Row labels its third resident Pip today. Resolve how fresh and existing saves preserve identity before assigning the list. Verify exact data order, stable labels after reload and no duplicates on the approved flow.

## Legacy player interaction: adapt the experience

- **Input.** `Assets/_Project/Scripts/Map/HomeBaseMvpController.cs` lines 601–818 handle mouse/primary touch, ignore UI at gesture start, prioritize placement, and reserve short releases for tap/selection. `MainGame.unity` lines 378–379 serialize 24 px movement tolerance and a 0.35 s pickup threshold. `BeginHeldRaccoonAtScreenPosition` and `DropHeldRaccoonAtScreenPosition` at lines 877–898 lock and unlock map editing.
- **Tap.** `Assets/_Project/Scripts/Map/VisibleCrewController.cs` lines 409–417, 787–806 and 938–999 use a topmost eligible hit; `CanPlayTapReaction` excludes gate walkers, actors already performing a building animation and active temporary poses. At this commit `TapReactionPose` is fixed to `gasp`. The path plays an authored sequence once and resumes prior motion/idle. It does not sample an expression pool or limit the sequence to one frame. The enabled Scout test resolver (`Assets/_Project/Scripts/Map/RaccoonAnimationLibrary.cs` lines 23–50, 360–392, 639–665) uses the two-frame `Assets/_Project/Sprites/Atlases_test/raccoon_scout_gasp.json` at 1 fps.
- **Pickup and drag.** `VisibleCrewController.cs` lines 420–455, 798–843 and 844–909 choose the topmost sprite, clear in-flight activity state, lift via a legacy screen offset, change facing with horizontal motion and keep the actor above normal sorting. `PlayHeldRaccoonLoop` uses the four-frame `raccoon_scout_held` test atlas at 3 fps when present. `CanHoldRaccoon` checks sprites/view and gate walking, while building and temporary pose guards are stricter for tap than pickup. Carry over the interaction feel with explicit busy, placement and gate guards in the current model.
- **Drop.** `DropHeldRaccoon` at lines 457–495 tries a preferred cell, then the visual cell, then a nearby free cell, with a bounds-only final fallback. Lines 890–999 clear activity state and play Grumpy, then Sigh when available, at 1.2 fps, before returning to idle. Tracked `raccoon_scout_grumpy.json` has three frames; `raccoon_scout_sigh.json` has two. Code does not enforce exactly three total frames or explicitly set player-facing direction on release. Use the blueprint target and the art reference to select three frames after visual review. Keep grounded drop coordinates independent of lift offset, and use the current projection, clearance and receipt/mission invariants.
- **Asset dependencies.** The `gasp`, `held`, `grumpy` and `sigh` PNG/JSON pairs under `Assets/_Project/Sprites/Atlases_test/` are tracked, as are editable/exported Sturdy Scout references under `Assets/_Project/SourceArt/FlatPilot/SturdyScout/` and CardArt under `Assets/_Project/Art/Raccoons/CardArt/`. The separate migrated reference archive includes 464 paths absent from Git, including Krita interchange materials and some original idle frames. Runtime compatibility, crop/pivot continuity, visual approval of specific reaction frames and exact source-master provenance for all poses remain open. Select assets by pose and evidence rather than importing an atlas tree.

## Legacy audio: audition and clear sources before reuse

| Evidence | Reuse boundary |
| --- | --- |
| `Assets/_Project/Scripts/Audio/AudioManager.cs` lines 28–126, 128–260 own separate 2D music/SFX sources, home loop, pitch-varied one-shots, preload, mute and volumes. Lines 364–522 include mobile configuration/restart and an iOS native session call. `Assets/_Project/Scenes/MainGame.unity` lines 291–300 bind home music; `Assets/_Project/Scripts/Core/GameBootstrap.cs` lines 52–66 load saved settings. `Assets/_Project/Scripts/UI/ResourceHudController.cs` lines 645–667 apply user changes; 975–985 trigger resource feedback. | Adapt the source/settings pattern once needed. Treat the mobile reset/plugin as a device-specific candidate. `audio_debug.md` lines 3–24 records older iOS audio recovery with startup/exit static. Current native playback, mix and mute behavior remain unverified. |
| `Assets/_Project/Scripts/Map/HomeBaseAssetLibrary.cs` lines 121–126 map UI tap, scavenge start/complete, upgrade, spend and recruit to `sfx_ui_tap_10.wav`, `sfx_scavenge_start_11.wav`, `sfx_scavenge_complete_10.wav`, `sfx_building_upgrade_10.wav`, `sfx_spend_resource_11.wav` and `sfx_raccoon_happy_11.wav`. `Assets/_Project/Scripts/Map/HomeBaseMvpController.cs` lines 280–358, 1697, 2085, 3765–3794 and 3902–3973 bind or trigger those cues. No direct tap/pickup/drop cue was established by the traced interaction path. | Consider home music and quiet home/feedback cues. Scavenge-only music, encounter/hazard and third-currency SFX are historical. Gate, cookie, sort, reaction and ambience cues need individual audition and trigger verification. |
| Tracked `Assets/_Project/Audio/Music/` has two MP3s (`music_home_day.mp3`, `music_active_scavenge.mp3`); `Assets/_Project/Audio/SFX/` has 24 WAVs. All 26 match same-name copies in `assets-rn/audio/` byte-for-byte. The asset history includes `7fc5618` and `8388f47`. No clip-specific author, license or grant was located in the inspected repo notes and tracked filenames. | These copies establish repository lineage. Confirm rights and provenance per selected clip before copying or shipping. The existing signed Raccoon Row builds are neither listening evidence nor proof of legacy rights. |

## Other reuse candidates

| Area | Legacy source evidence | Decision and test |
| --- | --- | --- |
| Buildings/placement | `Assets/_Project/Scripts/Map/HomeBaseBuildingsPresenter.cs` lines 12–24 expose costs, levels and stage sprites; `Assets/_Project/Scripts/Map/HomeBaseGridData.cs` lines 20–121 define grid, interaction points, overrides and locked areas. | Adapt current/next benefit presentation and authored anchor patterns using the current projected grid. Keep one Nest upgrade and existing placements. Verify actual occupant contacts and a cancel/blocked/move sequence without charges or stranded actors. |
| Crew/recruit | `Assets/_Project/Scripts/Map/HomeBaseCrewZoneWorkflow.cs` lines 130–155 persist roster identity and style on recruit. `Assets/_Project/Scripts/Map/HomeBaseMvpController.Queries.cs` lines 478–495 resolve saved names and styles. | Reuse names and study stylistic separation. Defer Crew/profile/favorite storage and controls. Test two cosmetically distinct residents with identical mechanical eligibility. |
| Trips and Collection | `Assets/_Project/Scripts/Map/HomeBaseScavengeWorkflow.cs` lines 59–142 show auto/requested crew, mission and claim plumbing. `Assets/_Project/Scripts/Map/HomeBaseLootCatalog.cs` lines 234–259 and 288–343 include source hints and a combined catalog that can include sprite-derived entries. | Study stable roster IDs, assignment and source hints. Extend current locked-haul settlement only after a concurrency gate. Require every shown find to be obtainable and overlapping arrivals to settle once. Legacy role and active-run logic stays historical. |
| Camera and saves | `Assets/_Project/Scripts/Camera/MapCameraController.cs` lines 133–224 cover touch/mouse pan and bounds; `HomeBaseMvpController.cs` lines 848–870 describe edge-pan during placement. | Adapt input arbitration when pan is approved. Keep existing inverse projection, snapshot/backup and durable receipt. Test UI and world ownership separately at safe-area edges and after relaunch. |

## Recommended next gate: free-resident interaction proof

After owner approval, prototype one resident gesture path in the existing courtyard. Recovering the legacy clips and timings is lower-cost than redrawing or porting the old controller. The new projection and stricter busy rules make a direct controller transplant risky. A narrow proof can establish input ownership before camera pan and multi-trip work increase contention.

1. A deterministic picker test demonstrates variation across eligible one-frame expressions and no reactions for busy residents. A normal touch pass checks readable hold duration and the transition back to autonomy.
2. Long-press lifts a free resident, loops the held pose and tracks one pointer. Release on valid ground plays exactly three player-facing reaction frames, then resumes a valid route. Invalid drops, UI/placement ownership, a second pointer and pause/cancel safely return the resident. Busy residents and gate travelers stay protected.
3. Run the existing first-playable regression through snack, trip, Nest/Pip, optional Sort, relocation and disposable save/relaunch. Confirm no unintended spend, haul, duplicate resident or persisted held state.
4. Review actual portrait captures against the approved raccoons and style sheets. Record a real touch run separately from deterministic and Editor cases. Keep the three structures, one upgrade and one active trip throughout.

Owner input is needed to authorize this implementation milestone. Exact gesture timings and pose selections can be tested within it. Resolve the Pip naming collision before adopting catalog assignment, and confirm per-clip audio rights before audio reuse. Neither decision is required to complete the documentation audit.
