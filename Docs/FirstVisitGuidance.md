# First-visit guidance — December 13, 2026

This bounded local checkpoint follows independent acceptance of the passing greeting. It starts from the exact accepted `2026-12-13-passing-wave` tree on published `fa4c600bb3c15d288e75a0a9befc4a094cfeba32`, in isolated branch `codex/first-visit-20261213`. It addresses Blueprint §8 first-playable readability; it does not complete a progression or release milestone.

## Observed normal flow

A separate native Simulator SDK app began with no save and no runtime fixture. Normal HUD taps led through the initial Build cue, Stash preview/cancel/place, natural snack, Back Alley dispatch, named return, Nest growth, Pip, both destination choices and Collection. The low first roll credited 2 Scrap and 1 Food; upgrading the Nest and welcoming Pip left 0 Scrap/0 Food. No Sort Station or second trip was needed for recruitment or Backlot access.

Three gaps were visible: the compact return strip did not say the amount was already credited (Details did); Collection's New badge initially opened Crew; and after the six-second welcome the low-haul courtyard had no cue for the newly unlocked Backlot. The initial goal, cancel/confirm, selected-building dismissal, destination durations/ready count, named Details, Nest and Pip actions were readable and retain their behavior.

## Presentation only

- The existing 33-pixel return strip uses two short lines: return count/while-away plus “added”, then Scrap and the first Food when present. New find and Details remain separate. Warning/recovery wording and precedence are unchanged. Details and Done still never award resources.
- Opening Collection with an unread find focuses its existing Finds tab. The existing viewed-find marking runs there. Opening without unread finds retains the current tab; Crew and outfit preview remain accessible. No ownership or reward is inferred from focus.
- The existing brief Pip welcome names the Backlot unlock. Afterwards, the existing calm status area says “Apartment Backlot is open in Scavenge” while that destination is available and its first find is undiscovered. It is absent while Backlot is active and after the Clothespin is owned. It requires no action and introduces no save flag. Build, Sort and both manual destinations remain optional choices under unchanged rules.

No modal tutorial, arrows, screens, art, resources, rewards, prices, timing, resident/input/path/animation logic, dependencies or save format changes.

## Repeatable acceptance

Use a new empty disposable profile, never a live phone save. From the actual Courtyard entry scene at 360×640 and 320×568, use only normal pointer actions: cancel the first placement and confirm funds stay 2; place the Stash for 2; observe a natural snack; manually send Back Alley; inspect paid strip and named Details; dismiss the receipt without another payment; upgrade Nest for 2 and welcome Pip for 1 Food. Inspect immediately and after the six-second welcome. A low first roll leaves zero Scrap, a high roll leaves two; neither requires Sort or a second haul to recruit.

Follow Collection New to Finds, verify Cap ownership and no new payment, switch to Crew, close/reopen without an unread find and retain Crew. Open Scavenge, dispatch Backlot and a distinct Back Alley trip; verify individual names/timers, overlapping return attribution and exactly-once totals. Follow the second New badge directly to Clothespin. Reload and confirm the same resources, placements, outfits and explicit find ownership. Verify new-route cue is absent during its trip and after discovery. Inspect the existing safe-area layout separately on native simulator; resized images are not independent device tests.

Run existing `ProgressionContractSmoke`, `BacklotSmoke`, `SaveContinuitySmoke`, `InputSystemSmoke`, `BuildingMenuSmoke`, `PlacementSmoke` and `GreetingSmoke` with their explicit fresh evidence/profile arguments. These cover exact low/high economy, old saves and protected future/oversized files, overlap/receipt order, input/menu/placement priorities and accepted greeting. Private actual-scene pointer walkthroughs provide rendered 320/360 assertions without model mutation or accelerated time; native taps/relaunch are reported separately. No new production telemetry or test harness is included.

Evidence and source manifests are private under `~/Library/Logs/RaccoonRow-first-visit-20261213`; `REPORT.md` records final results and limitations. No physical-device or Android acceptance is implied. No commit, distribution build or upload is authorized by this continuation.
