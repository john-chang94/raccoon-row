# Apartment Backlot — approved bounded increment

December 12, 2026. John approved Apartment Backlot after the pitched quiet apartment courtyard with laundry lines, planters and a numbered wooden clothespin. Blueprint §5.3 is authoritative. The isolated candidate is `~/Developer/Raccoon Row Review/2026-12-12-apartment-backlot`, branch `codex/apartment-backlot-20261212`, based on published `99ae8be3573039ed25d9559048f2892a02e7704e` plus the independently verified local Sort/Nest and progression-contract checkpoints. All earlier worktrees and parked edits remain intact.

## Decisions versus prototype values

Approved: Backlot opens after Pip joins; select a destination and automatically reserve one available resident; two distinct destinations can run at once; preserve the same courtyard and shortest clear gate path; use compact home UI with independent timing/return attribution; collect an optional numbered clothespin. No new playable map, currency, shop, building upgrade, mid-trip choice or automatic/repeat dispatch. No gating existing progression on a rare roll. This is only the two-destination/concurrency portion of Milestone 2.

Reversible prototype values:

| Destination | Away duration | Locked Scrap odds | First discovery |
| --- | --- | --- | --- |
| Back Alley (unchanged) | 12 seconds | 2 at 80%; 4 at 20% | Blue Bottle Cap and 1 Food, once |
| Apartment Backlot | 24 seconds | 2 at 80%; 3 at 20% | Numbered Clothespin, guaranteed once; no Food |

Visible walking adds the existing gate travel time. Expected Scrap per away second is 0.20 for Alley and about 0.092 for Backlot; even Backlot's high result is below Alley's low result per away second. Current unique keepsakes have explicit Boolean ownership and unread flags, not infinite duplicate collectibles. Later catalog/duplicate policy stays unimplemented.

## Concurrent lifecycle

Each destination has at most one active mission and one reserved stable resident ID. IDs monotonically advance. Dispatch samples the reward before mutating reservations and never replaces a busy mission. Eligible residents are the same roaming/resting/walking-to-Nest residents used by the prior dispatch logic; gesture-held/reacting, snack/sort workers and other travelers remain ineligible. Selection rotates without cosmetic/stat differences. With Backlot unlocked at three residents, at most two leave and one remains home.

Both departures and returns use the existing navigation graph. Narrow gate crossing is serialized by mission ID while each away countdown remains independent. Draw/hit-test/placement/interaction eligibility checks cover every reserved resident, not just the legacy Alley traveler. Gate leaves stay open throughout each crossing. Busy residents do not duplicate at home or become draggable while a card is active.

Scavenge opens a compact picker showing route, time, resource range, one-resident requirement, available crew and accurate active count. Each active route has its own named resident/timer card. Returns are credited automatically and retained as named destination/resident rows behind Details; Done dismisses the receipt without paying it again. Collection → Finds shows only the two obtainable keepsakes and clears their unread markers when actually viewed. The crew outfit controls remain unchanged.

## Additive v3 format and exact legacy migration

Version 3 retains existing resource/layout/facing/outfit fields and adds `missions`, `nextMissionId`, explicit `hasBottleCap`/`hasClothespin`/`clothespinUnread`, and bounded `receipts`. Each mission persists ID, destination ID, stable resident ID, phase, locked Scrap, locked first-find ID, remaining away seconds, start timestamp and due forecast. The old scalar pending-trip fields mirror Back Alley and must agree in v3; they are not a second source of mission truth.

V1/v2 validation retains its historical 12-second maximum and 2/4 locked outcomes independent of current tables. Only v1/v2 infer the already earned Cap from historical completed Back Alley trips. V3 reads explicit ownership; Backlot completion cannot award a Cap or Food. Absent outfit fields keep original looks, while intentionally empty shared-body neck/backpack fields remain empty. Legacy pending traveler 0 still means the second resident. Legacy receipt fields never recorded a resident/mission ID; they migrate as an honestly unattributed Crew/Back Alley row rather than inventing attribution.

On each checkpoint, due is the saved timestamp plus remaining away seconds. It is a forecast, not an extra reward clock. As before, offline progress counts time against the saved remaining timer even if saved during departure; restoring an unfinished trip puts its reserved traveler outside the gate in Scavenging. No invisible offline travel animation is replayed. Zero remainder settles immediately. Backward clock movement contributes zero elapsed time, and the entry point preserves its monotonic saved timestamp. Only already dispatched trips settle while away; no automatic re-dispatch.

Settlement atomically removes the active mission, credits its locked reward, adds explicit ownership/unread state and aggregates an already-paid receipt. Absence settlement runs by remaining time then mission ID. Reopening cannot pay receipts or removed missions again. At most seven receipt rows exist: six resident/destination combinations plus one migrated unknown-resident Alley row. Each records latest settled mission ID, count, total Scrap and first find; acknowledgment clears rows, never the monotonically increasing ID. Validation rejects duplicate missions/destinations/reservations, mismatched mirrors, impossible rewards/timers/receipt totals and unsupported schemas. Historical and v3 wire bounds are frozen separately from live balance definitions.

Production still reads/writes at most 4,096 UTF-8 bytes. The current maximum intended target payload (two missions, seven receipt rows, three outfits, two owned finds, moved/mirrored buildings) is 2,024 bytes in the focused fixture. Serialization is size-checked before touching any file. The temporary checkpoint is read through the production validator and compared with canonical JSON before replacing the primary. Oversized attempts preserve primary/backup/temp bytes; newer schemas retain the prior protected-load behavior.

## Art scope and review

One new UI item asset: `Docs/Art/NumberedClothespin.svg` → `Assets/DumpsterDynasty/Resources/RaccoonRowNumberedClothespin.png` (128×128). Warm wood solids, irregular rounded dark contour, discrete side shadow, muted metal spring and teal painted seven match the approved icon family. Its isolated preview was compared with the actual December 2 UI/interaction reference and current UiIcons before integration. Existing cream/sage surfaces, portraits, gate, environment, buildings, resident animations and outfit attachments are retained. No destination scene illustration or art framework is introduced. Final phone-scale integration and second visual/runtime review are recorded with the private evidence report.

## Verification

`BacklotSmoke` exercises definitions/unlock, both dispatch orders, before/one/both due, repeated reopen, correct resident/route attribution, locked rewards, explicit ownership independent of total trips, unique discovery once, moved mirrored Stash/Sort, bare Pip, exact Nest boundary, traversed clear segments, canonical roundtrip, target payload size, corrupted reservations and future-version protection. Historical progression/save tests retain actual v1/v2 wire fixtures; their expected current write version advances to 3. Full regression and actual portrait/native evidence are recorded under `~/Library/Logs/RaccoonRow-apartment-backlot-20261212/` with the final report and explicit limits.

Final local checkpoint: 13 focused/regression suites passed. Graphical Courtyard Play Mode at 360×640 verified the picker, two named cards, attributed returns, both finds, bare Pip and a scene reload; its private fixture drove model/UI state and is not a native touch claim. An isolated iPhone 18 Pro / iOS 27.2 simulator QA app then exercised the actual picker/Send/Details/Collection/Done controls and Home relaunch through native simulator input. Its passive capture contains 447 frames across three launches, including 46 frames with both missions active. Three named returns raised Scrap from 10 to 18, stayed paid through cold relaunch, and remained cleared after acknowledgment and a second Home launch. Runtime/resources/packages match the final candidate (102-file parity check). The simulator-only QA product has a separate bundle/profile; no signed phone or distribution build was made.

Physical touch, performance and in-place phone updates are not verified by local model or simulator tests. This continuation authorizes no commit, push, distribution build, TestFlight action or physical-device test request.
