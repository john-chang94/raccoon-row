# Nest route handoff boundary — December 12, 2026

A separate compatibility correction discovered during the progression candidate's actual 360×640 first-playable run. The accepted Sort/Nest worktree is unchanged. This correction is isolated in `CourtyardNavigation.Bedding` plus `NestDispatchBoundarySmoke`, so it can be reviewed separately from the balance extraction and file-size guard.

## Reproduction and cause

The normal scene could dispatch Milo while he was resting or returning to his nook. During departure his feet reached **(203.0099, 472.041)**, then the trip remained “Heading out.” The exact accepted Sort/Nest source, restored from the private baseline archive without the balance extraction, reproduced the same stall in graphical Play Mode. Runtime diagnostics reported an infinite route and an unwalkable start in the selected nook graph. A fixed-timestep model sweep had not reproduced the exact corner; that sweep is not treated as evidence that the live failure was harmless.

The outdoor graph blocks the established Nest rectangle (right edge x=199) plus four units of clearance. Its right-side route corner is x=203.0099. The right mattress's approximate rectangle extended to x=200; its extra clearance therefore reached x=204 in the individual nook graphs. A resident crossing the handoff band could enter that additional one-unit obstruction even though the point was clear in the outdoor graph. The intended no-straight-line-fallback rule then correctly stopped movement, but left the trip stranded.

## Correction

Constrain each nook's bedding obstruction to the existing Nest rectangle before adding clearance. The outer Nest footprint, entrance, mats/nook positions, art, draw order, placement IDs and saved layout do not move. Nook graphs still block the other residents' bedding and the same boards; their external obstruction now agrees with the outdoor graph. This retains the intended access through the front opening and shortest clear gate routing without teleporting a resident or bypassing collision.

`NestDispatchBoundarySmoke.Run` uses the captured failure coordinate and adjacent right/front/left boundary starts, both Nest tiers and every resident. It checks graph agreement, finite gate access, every relevant traversed departure segment, and exactly one completed trip. The original baseline fails the exact-position negative control; the candidate passes 20 cases and 3,573 checked clear departure segments. The existing Sort/Nest movement, placement, interaction and continuous-loop regressions run alongside it.

Private baseline/candidate logs and the diagnostic position are under `~/Library/Logs/RaccoonRow-progression-contract-20261212/`: `gate-baseline-portrait.log`, `gate-stall-position.txt`, `gate-boundary-negative-control.log`, `NestDispatchBoundarySmoke.log`, and final portrait/native evidence. This is a local compatibility fix, not new gameplay or a change to approved art. Physical-device verification is not claimed.
