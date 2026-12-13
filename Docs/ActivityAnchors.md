# Activity anchors and reservation lifecycle — December 12, 2026

Bounded Living Community foundation under Blueprint §§5.1 and 8 Milestone 3. Starts from the independently accepted local first-playable feedback checkpoint on published `d920b2e6ae52ac3e0cba5d5140a7fb1f2d21a264`. That checkpoint and older worktrees are preserved. No new activity, furnishing, resident, upgrade, audio, economy or save schema is introduced.

## Existing contracts retained

| Interaction | Reservation and approach authority | Lifecycle behavior |
| --- | --- | --- |
| Nest | Stable resident slot selects its own `NestSpot`; `ForResident`/`ForNook` supplies the entrance-only path | Rest and walking-to-nook remain eligible for manual dispatch. The current upgrade retains the existing nook geometry. No shared free-list can assign somebody else's mat. |
| Snack Stash | `SnackVisitor` derives the one current claim from WalkToStash/PickUpCookie/CarryCookie/EatCookie, excluding travelers | A moved unfinished pickup restarts at the new contact. A carried cookie retains its old `CookiePlot`/seat; placement validates access to that seat. The claim ends when eating transitions to WalkToNest. |
| Sort Station | `SortVisitor` derives the one claim from WalkToSort/Sort, excluding travelers | Confirming a move redirects the same worker to the new approach. Cancel does not change the activity. Sorting only resumes after arrival at the new contact. |
| Player pickup/drop | Existing global `interactionSlot` reserves a free roaming resident only | Busy workers/travelers are excluded. A legal drop resets the cached walk layout and starts roaming from the actual landing; ending the reaction releases the slot. Approved durations remain unchanged. |
| Trips | Each destination's live Trip reserves its distinct resident; eligible home residents are automatically selected | Dispatch cannot steal the current snack/sort worker. Settlement releases the mission and starts roaming; durable reward/receipt state remains authoritative. |
| Narrow gate | A transient `gateReservation` retains the currently granted passage until the traveler clears it | The next free acquisition retains the existing oldest-eligible-trip priority. A newly due older trip cannot preempt a resident already crossing. Presentation queries do not acquire or change reservations. |

The activity-derived Stash/Sort claims, dedicated nooks and cached layout/target routes passed the targeted lifecycle audit. They were retained rather than duplicated with another generic reservation ledger. Future approved interactions should use these availability/approach/exit contracts and the regression fixtures; expand the abstraction only when a real additional interaction requires it.

## Reproduced gate exception and minimal correction

The previous `GateOwner()` recomputed the oldest eligible mission on every call. When a younger trip was already crossing and an older mission became due about half a second later, the older mission could seize ownership. The first resident stopped mid-passage; the second became visible and walked through it. A valid v3 snapshot with two distinct locked missions reproduces the issue. The exact screenshot-aligned 36/8 courtyard, upgraded Nest and original green/orange/purple residents reproduced it in actual 360×640 Play Mode: 34 of 388 captured frames contained two visible travelers inside the narrow passage.

`CourtyardModel.Trips` now retains the selected Trip reference during model ticks while that trip is active and still needs the gate. It releases when departure becomes scavenging, return clears the existing inside approach, or settlement removes the trip. Selection remains separate from `GateOpening` rendering. The reservation is transient and absent from saved data; a restored mission derives fresh movement ownership, and existing away-settlement behavior still applies. No collision bounds, paths, speeds, loot, away duration, route IDs or placement IDs changed.

The same portrait fixture after the correction recorded 364 frames with zero simultaneous visible passage occupants. Both hauls still settled once (20→24 Scrap, completed trips 1→3). This is a sequencing correction, not dynamic crowd collision avoidance throughout the yard.

## Reproducible checks

Pinned Unity 6000.3.15f1:

- `ActivityAnchorSmoke.Run -rr-anchor-evidence <fresh-absolute-directory>`: 48 natural-phase relocation/cancellation cases across 15/8, exact screenshot 36/8 and moved 36/11 layouts, both saved facings; each resumes routines and reloads. Occupied Nest upgrade/recruit, both route orders, busy-worker protection, moves during overlap, a legal front-Nest drop and recovery add four cases. Every step checks exclusive activity claims, correct contacts and finite approaches; movement is checked against the actual current layout.
- `GateReservationSmoke.Run -rr-gate-evidence <fresh-absolute-directory>`: both mission orders, six relative due gaps, three frame steps (0.01667, 0.025 and 0.1 seconds), explicit non-mutating presentation reads, 36 saved waiting-return/reopen cases, live simultaneous departures and repeated reuse. Rewards remain exact and settled claims are released.
- Existing Backlot, SaveContinuity, NestDispatchBoundary, BuildingMenu, OutfitInteraction and Courtyard smoke checks cover their unchanged contracts alongside the new fixtures.

The portrait relocation run enters the normal saved Courtyard scene, waits for natural Sort, exercises the existing selected-building and placement handlers (invalid/red, Cancel, valid/green, Confirm), and observes the same resident walk from Sort 8 to Sort 12 and resume before two manual destinations return. It records 108 sequence frames plus eight checkpoints. Inputs in this fixture are scripted handler/model calls; they are not physical or native-simulator taps. The separate gate capture is passive after loading its valid disposable trip snapshot and does not force positions, poses or simulation speed.

Private fixtures, source hashes, no-change baseline, complete frame sequences and logs: `~/Library/Logs/RaccoonRow-activity-reservations-20261212/REPORT.md`. Native touch was not rerun for this model-only correction; physical-device and sustained performance acceptance remain separate. No distribution build, commit, staging, push or store action is part of this milestone.

## Next decision

Recommendation for the next approved Living Community content increment: one brief **inspect-a-found-trinket leisure activity for the existing three residents**, before raising population or introducing another upgrade. It would add readable nonproductive life and connect the current finds to the courtyard without new prices, rewards or a fourth sleeping spot. This is a recommendation awaiting the owner's direction, not implemented functionality or approval of new art.
