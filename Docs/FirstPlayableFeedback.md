# First-playable readability and feedback checkpoint

December 12, 2026. Local continuation from published `d920b2e6ae52ac3e0cba5d5140a7fb1f2d21a264` in `~/Developer/Raccoon Row Review/2026-12-12-courtyard-feedback`, branch `codex/courtyard-feedback-20261212`. Blueprint §§5.3, 6.2 and 6.4 remain authoritative. No new gameplay or economy decision is introduced.

## Trip readability

A disposable progressed courtyard with a customized resident ran staggered Back Alley and Apartment Backlot trips through the normal scene. Game-only captures at 360×640 and compact 320×568 deliberately contain no answer annotations or narrated identities. Names/route/timer identify the remaining traveler after the first return. The previous Details row said only “new find,” so identifying the numbered clothespin required a separate Collection inference.

Details now names Blue Bottle Cap or Numbered Clothespin beside its existing resident/destination row. The top receipt calls settled trips “returns,” distinguishing them from active trip cards. For a row carrying a discovery, the second line prioritizes credited Scrap and the named keepsake; the aggregate receipt header retains the full return count. Repeated no-find rows retain their per-row count. This changes presentation only: no second collect action, new screen, manual assignment, dispatch rule, save field or ownership mutation.

The compact-width run also exposed seams between separately rasterized panel slices. Their shared edges now align to physical pixels under the existing canvas transform. Source artwork, colors, icon dimensions, panel hierarchy and all input rectangles remain unchanged. Before/after captures, Editor viewport/safe-area rectangles and native evidence are retained with the private report. The Editor captures use full-rectangle safe areas; the native notched device is checked separately. Synthetic viewport checks are distinguished from physical devices.

## Legacy audio audit and bounded plan

Original source was inspected read-only at `~/Desktop/projects/Dumpster Dynasty`. Its 24 WAV effects and two MP3 music clips live in `Assets/_Project/Audio/`; `Docs/setup.md` and the original `7fc5618` commit say they came from a backup. No inspected audio license, creator/source attribution, purchase/license grant or embedded rights metadata establishes reuse permission. Fonts/resolver licenses do not cover these clips. Current Raccoon Row contains no authorized audio clips to substitute. Original implementation is evidence of functionality, not sufficient clip provenance.

Implementation evidence: `Assets/_Project/Scripts/Audio/AudioManager.cs` owns separate music/SFX sources, volume/mute import/export, optional pitch variation, preload and focus/resume handling. `HomeBaseMvpController.cs` calls the start cue only after successful dispatch and the complete cue after successful old-style claim. Scene and RuntimeAssetCatalog GUIDs bind the relevant WAVs. `ResourceHudController.cs` and `SettingsModalView.cs` connect saved settings. These small patterns can be adapted after compatibility review; the legacy services, active-scavenge claims, role/economy dependencies and entire controller are not suitable for wholesale import.

The old iOS plugin chooses Playback and disables stop-on-mute, and old diagnostics force sample rate/DSP configuration. That does not satisfy the current blueprint's mute/lifecycle requirement without fresh native validation; do not copy it unchanged. Source volume and PlayOneShot gain also both use the SFX level, so a new adapter should apply one intended gain. No clip, audio controller, native plugin or empty settings UI is integrated in this checkpoint.

Four existing cue files decoded/played through macOS `afplay` without modifying system volume/mute. Computer-audio capture was unavailable to this model, so listening quality and audible output are **not** verified. No original project was opened or run, avoiding its existing local changes and saves. The complete path/hash/GUID/duration inventory and playback command results are in the private evidence folder.

After provenance is documented, the smallest cue pass is:

| Existing candidate | Current-loop trigger | Guard and acceptance |
| --- | --- | --- |
| `sfx_ui_tap_10.wav` / `sfx_ui_confirm_11.wav` | A successful existing button/placement confirmation | One cue per accepted action; none from repaint, canceled or disabled controls; audition/select one subdued cue rather than stacking both |
| `sfx_scavenge_start_11.wav` | Successful manual dispatch reservation | Never on a busy/duplicate Send; no continuous away loop |
| `sfx_scavenge_complete_10.wav` | A live trip arriving home | Coalesce overlapping arrivals; no replay on receipt reopening, offline restore or repeated lifecycle callbacks |
| `sfx_raccoon_happy_11.wav` | A permitted interaction reaction, if its timbre fits | Never repeat every held-animation frame; preserve all three equal cosmetic residents and the approved reaction timings |

Start with just the accepted action and live return cues, with a persisted SFX level/mute under the blueprint's single settings access point. Reuse the separation of settings and authoritative progress; do not grow the courtyard save merely to store audio preferences. Verify mute before play, stop/pause on background, no stale cue queue on resume, overlap limiting and zero feedback-driven resource changes. Music, ambience, repeated footsteps/work loops, sound synthesis and new audio dependencies remain outside this bounded pass. The concrete prerequisite is a rights/source record for the selected clip(s), or separately approved original replacement assets; no arbitrary provenance assumption is made.

## Persistence fidelity

An isolated test compiles the actual v2 reader/writer from `99ae8be` under a separate namespace (reader/write/protection logic unchanged). A synthetic real-shape v2 save contains moved/mirrored furnishings, Pip with both accessory slots intentionally off and a locked +4/12-second haul. V3 preserves it and adds a separate Backlot trip. At four checkpoints—before due, first due, both due and acknowledged—the old reader reports NewerVersion and its attempted write is rejected, leaving primary/backup bytes intact and no temporary write. V3 resumes, pays each locked haul once, preserves explicit finds/outfits/layout and survives repeated reopen. This is a reader-boundary fixture, not a phone downgrade or a real-save test.

Detailed source ledger, test results, before/after raw captures, private harnesses and remaining limits are in `~/Library/Logs/RaccoonRow-feedback-20261212/REPORT.md`. Physical-device input/performance/lifecycle acceptance remains separate. No commit, push, production phone build or store action is part of this checkpoint.

## Verification checkpoint

Pinned Unity 6000.3.15f1 passed BacklotSmoke (including named receipt presentation), SaveContinuitySmoke, BuildingMenuSmoke, PlacementSmoke, OutfitInteractionSmoke, SortNestSmoke and CourtyardSmoke. Separate portrait scene runs captured eight states at both widths before and after. This is scripted scene setup/dispatch evidence, not proof of native input.

An isolated Simulator SDK app with unchanged runtime/resources/packages plus a private passive observer ran on the existing iPhone 18 Pro / iOS 27.2 simulator. Computer Use sent native UI taps: one Send for each distinct route, disabled busy Send, first return while the other remained active, attributed Details, Collection/outfit inspection, and a cold relaunch from Spotlight. The two-trip run retained 14 Scrap, the named clothespin and backpack-only Pip; Done cleared the already-paid receipt without another reward. The observer never dispatched or changed the model. Its 202-frame trip run and 34-frame cold-relaunch sequence remain private. Native captures are 1206×2622; precise native safe-area coordinates were not instrumented. Physical phone input, performance and audio acceptance remain unverified.
