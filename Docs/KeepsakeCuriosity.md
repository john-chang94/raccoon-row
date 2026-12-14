# Numbered Clothespin curiosity — December 12, 2026

John approved this bounded first leisure beat after the activity-anchor checkpoint. It is implemented locally for independent review in `~/Developer/Raccoon Row Review/2026-12-12-keepsake-curiosity`, branch `codex/keepsake-curiosity-20261212`, on published `d920b2e6ae52ac3e0cba5d5140a7fb1f2d21a264` plus the exact accepted feedback/gate changes. All 253 accepted repository-visible files were verified and replayed before editing; predecessor and parked worktrees remain preserved.

## Behavior and lifecycle

After `HasClothespin` becomes true, an eligible roaming or homeward resident may pause on open ground for 3.2 seconds, lift a visual clothespin copy with a compact bent arm, gently tilt it and lower it. The routine returns to ordinary roaming. There is no new furnishing, assigned finder, item reservation/transfer, tap action, Collection change, resource, reward, save field, currency or dependency.

Cadence is a reversible visual prototype: initial session waits are 14/25/36 seconds for the three residents; subsequent waits are 36 seconds + 11 × resident slot + a cycling 7/14/0-second offset. Only one curiosity beat begins at a time to avoid synchronized performance. These transient waits neither consume the destination reward RNG nor become saved data. Existing work/rest/trip routines still operate. A resident must already be free and on ground with clearance around furniture and other residents; no path or new activity anchor is introduced. The pose yields if another resident approaches within 42 world units or placement begins. It never makes a building worker or traveler eligible for pickup.

The inspecting resident remains immediately eligible for normal automatic dispatch. Dispatch clears the pose before allocating its trip; pickup clears it before entering the existing gesture state. Landing/cancellation resumes ordinary state. Reload does not serialize a pose or cooldown. Existing gate ownership, shortest legal routing, locked rewards, timers, attributed receipts, explicit find ownership/unread state and outfit choices remain authoritative.

## Art and contact review

No new art import or static asset was required. The approved original green/orange/purple neutral Sort-base figures retain their original dimensions, feet and clothing. Shared residents use the same existing body → backpack/straps → arms → bandana → head attachment layers; the neutral Sort pose omits its near arm so it is drawn once. Both backpack silhouette and straps remain under the same wearable ID. The actual current compact `SortingLimbs.svg` source provides two rigid **8-unit** segments. Their short chest-level lift stays bent in both facings; no segment is scaled. The original `NumberedClothespin.svg` export is reused at 14 actor units, mirrored with the hand, and tilted around its lower palm contact. The wooden tip overlaps the palm while the numbered end remains visible. No new skin tone, gradient, body silhouette or work surface is introduced.

The first rendered candidate hid too much of the prop behind the paw and read as a hand beside the face. That evidence is retained separately as `*-initial-occluded`. The refined candidate lowers the contact and places the wooden copy visibly on the palm. Review both full portraits and enlarged crops; mathematical fixed-length assertions alone are not visual acceptance.

## Verification and review boundary

`KeepsakeSmoke` covers four 600-second normal/mirrored, found/not-found runs, all three residents, occasional unsynchronized activity, unchanged durable snapshot/revision, continuing snack/sort routines, clear movement segments, 15 natural-held interruption cases and 642 mirrored pose samples. The private actual-scene harness runs through Courtyard Play Mode from a disposable saved 36/8 layout, dispatches Backlot, observes the first discovery, then watches 95 seconds of normal hands-off activity. It also captures seven complete appearance/outfit variants × two facings × seven pose times and exercises existing pointer hold/cancel and immediate dispatch for each variant. Those injected pointer phases are fixture input, not native touch.

The exact final check results, unannotated before/at/after portraits, full sequences, source hashes, native evidence and explicit limitations are recorded in `~/Library/Logs/RaccoonRow-keepsake-20261212/REPORT.md` and its `review.html`. The separate [Unity deprecation investigation](UnityInputDeprecation.md) does not change input settings. Independent Dot review remains the acceptance checkpoint. Physical-device touch/performance acceptance is not asserted. No commit, push, distribution build, upload or store action is part of this pass.

## December 13 physical-feedback correction

The original checkpoint's local acceptance did not catch the scaled-parent GUI pivot failure reported on iPhone. [Stepped contacts and compact UI](SteppedInteractions.md) records the reproduced cause, explicit local transform correction, discrete pose holds, additional native continuous pickup proof and current verification limits. Its chronological evidence supersedes the earlier smooth pose implementation; ownership and activity eligibility are unchanged.
