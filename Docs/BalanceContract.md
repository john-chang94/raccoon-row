# First-playable progression and balance contract

Historical checkpoint note: this records the unchanged v2 contract before the separately approved [Apartment Backlot increment](ApartmentBacklot.md). That continuation uses an additive v3 format while retaining the exact v1/v2 migration behavior and original Back Alley values below.

December 12, 2026 local candidate on `codex/progression-contract-20261212`, in `~/Developer/Raccoon Row Review/2026-12-12-progression-contract`. It starts at published `99ae8be3573039ed25d9559048f2892a02e7704e` plus the independently reviewed local Sort/Nest correction. The accepted patch and the older `~/Desktop/projects/Raccoon Row` balance/Android worktree remain untouched. This is the bounded static-data portion of Blueprint Milestone 1, preparing progression work; it does not implement Milestone 2's additional destinations, concurrency, residents or upgrades.

## Current behavior, unchanged

`Assets/DumpsterDynasty/Runtime/CourtyardBalance.cs` centralizes the existing fixture values and unlock predicates. Model constants remain compatibility aliases for presentation and existing callers. `ScavengeDefinition` is immutable plain data with a stable definition ID, duration and weighted Scrap outcomes. It validates positive finite duration, positive rewards/weights and total weight 100, and clones its input rewards. Sampling retains the exact `< 0.8` boundary and Unity's possible endpoint 1. One sample occurs before dispatch mutates state; invalid supplied random values cannot leave a partial trip.

| Current fixture | Value / rule |
| --- | --- |
| Starting resources | 2 Scrap, 0 Food |
| Snack Stash | 2 Scrap; free relocation |
| Nest growth | 2 Scrap after at least one completed trip; capacity 2 → 3; only once |
| Welcome Pip | 1 Food after a nook is available; only the existing third resident |
| Sort Station | 2 Scrap after recruitment; one station; free relocation |
| Stash / Sort Upgrade | Disabled placeholder; no authored next stage, benefit or price |
| Back Alley | Definition ID `back_alley`; 12 seconds away plus existing visible gate travel; one automatically selected eligible resident, one active trip |
| Scrap haul | 2 at 80%, 4 at 20%; locked at dispatch |
| First return | 1 Food and Blue Bottle Cap (`blue_bottle_cap`) once; durable independent New indicator |
| Away income | 1 Scrap per completed 300 seconds, maximum 12 per settled absence |
| Snack / sorting | Autonomous visible activities; no currency award |

The lowest first haul still buys Nest growth and Pip after the starting Stash purchase. The low first haul leaves 0 Scrap after growth, so a second low haul funds Sort. A high first haul leaves exactly 2 Scrap, making Sort immediately affordable; a second trip is not required. The extraction changes no cost, duration, rate, odds, eligibility, building footprint, gesture timing or visual asset. A separately documented [Nest route handoff correction](NestDispatchBoundary.md) fixes a reproduced inherited departure stall without moving the Nest footprint or changing collision policy. Animation timings remain in their existing animation/model contracts, not the economy table.

## Save compatibility is a separate contract

Version remains **2**, with the exact existing `CourtyardSnapshot` fields. Version 1 legacy plot migration and version 2 grid anchors/facings remain unchanged. Definition IDs are not new saved fields. An absent `outfitVersion` retains the original appearances; version 1 outfit data retains intentional empty equipment. A moved Stash and shared-body Pip wearing neither attachment survive a locked four-Scrap trip, partial absences, settlement and reload.

`CourtyardSaveStore` explicitly retains the historical v1/v2 maximum remaining timer of **12 seconds** and locked outcomes of **2 or 4 Scrap**, including their existing receipt bounds. These validation rules do not read the live balance table. Restore uses the persisted haul and remaining timer, never the live reward sampler. A pending zero-second historical trip still settles exactly once. Repeated returns retain/acknowledge the durable receipt without granting it again or repeating first Food/Blue Bottle Cap.

This extraction does **not** make arbitrary tuning safe to ship under v2. The format stores no destination/content version. Future destinations or different reward/duration ranges need an explicit migration/content plan before release, while old locked outcomes remain payable. Changes to first-find grants/ownership also need review; this pass preserves their exact current semantics.

## Symmetric file-size boundary

A disposable preflight reproduced the mismatch: a semantically accepted 5,456-byte write replaced a readable 737-byte primary, then the existing 4 KiB reader rejected the new primary. The fixture uses ignored outfit payload under `outfitVersion=0`, which the real current validator accepts; no speculative roster/catalog expansion was required.

Production now uses one `MaxSnapshotBytes = 4096` limit for reading and UTF-8 serialization before writing. An oversize attempt fails before creating a directory or touching primary, backup or temporary bytes. Exactly 4,096 bytes are readable/writable; 4,097 bytes are rejected, including a 4,096-character JSON string containing multibyte text. The size failure uses the existing I/O failure path so a normal checkpoint can show its unsaved-progress notice/retry. The existing future-version/unreadable-save protection and previous-valid backup logic remain in place.

## Selective reconciliation and verification

The parked `CourtyardBalance.cs` and `BalanceSmoke` are adapted from `codex/courtyard-balance-contract` at `2481ef29`. Only the balance aliases, once-per-dispatch sampling, away calculation, first Food grant and explicit historical timer concept are recovered. Its stale Model/SaveStore/outfit/documentation hunks are not copied over newer save protection, outfit semantics or Sort/Nest routing. No Android settings are adopted.

`BalanceSmoke.Run` covers immutable content, exact odds, boundary/invalid rolls and basic affordability. `ProgressionContractSmoke.Run` covers the complete low/high model loop, unchanged costs/unlocks, moved Stash, Pip's intentionally empty slots with locked +4, short absences and repeated receipt/reloads, real v1/v2 JSON shapes with historical 0/.125/6.75/12-second timers, and exact UTF-8 size boundaries. `RunHistoricalOnly` supports a separate unshipped test copy whose live table is intentionally changed to 3 seconds and 9/11 Scrap; all historical saves must still load and credit their stored 2/4 outcomes. This mutation is never copied into the candidate.

Focused regression, actual portrait entry-point evidence and native/physical limits are recorded in the private checkpoint report under `~/Library/Logs/RaccoonRow-progression-contract-20261212/`. Fixtures and test profiles are disposable; no owner save is used. No commit, push or distribution is authorized by this continuation.

The final candidate passes 12 Unity regression entry points, the live-table mutation compatibility check, and actual 360×640 Courtyard Play Mode through first discovery, Nest/Pip, Sort, move, aged return, reload and receipt acknowledgment. The final isolated iPhone 18 Pro / iOS 27.2 Simulator app was updated in place, completed a native-control gate trip (4→6 Scrap, trips 2→3), kept both Pip attachments off, and cold-reloaded with unchanged progress. Its 96 runtime/asset/package source files match the candidate. Simulator input is not physical-device testing; physical touch/performance and independent coordinating review remain pending. See the private `REPORT.md`, `regressions.json`, `review/first-playable.png`, `native/cases.json` and `task-only.patch` for exact evidence and separable changes.

## Next design dependencies

Define the representative second destination and a meaningful upgrade's benefit, price, duration and approved art before expanding the loop. Production economy values, more recruitment, concurrent missions, automatic dispatch, extra collectible/cosmetic catalog and area growth remain pending design. In the first roster/catalog milestone, separate missing cosmetic presentation from unrelated durable progress and define fallback behavior. No current missing-asset defect is reproduced here, so this pass does not broaden outfit validation or invent ownership/catalog semantics. Legacy audio still requires per-source licensing and cue review before reuse.
