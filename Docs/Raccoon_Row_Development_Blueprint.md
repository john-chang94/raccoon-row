# Raccoon Row — Development Roadmap & Production Blueprint

**Revision:** December 2, 2026 — consolidated design and development brief  
**Status:** Finalized discussion record and proposed production roadmap for repository reconciliation. The confirmed direction is authoritative; specific content quantities, balancing, implementation choices and milestone scope remain provisional.  
**Approved addendum:** December 11, 2026 — recruit appearance, replaceable outfit layers and named roster (§5.1.1); design approved; implemented checkpoint included in the authorized timing/publication pass.
**Platforms:** Portrait mobile, iOS and Android · Unity 2D  
**Baseline:** Existing Raccoon Row first playable; preserve the accepted courtyard, character art and three-quarter projection.

## 1. Purpose and source of truth

Raccoon Row is a low-pressure, cozy settlement-building and idle collection game about a growing raccoon community in a woodland hideout outside a city. **The player builds the world. The raccoons bring it to life.** The player shapes the settlement, while its residents independently inhabit it. Both pillars are equally important. A new structure should provide a reason to watch the raccoons as well as a reason to build; a new resident should make the community feel more alive, not merely increase a numerical multiplier.

This roadmap extends the November 18 game vision and first-playable brief rather than replacing the project or reviving obsolete systems. The original Dumpster Dynasty roadmap is a historical reference for functional breadth and production planning. The November 29 Decision Record establishes the last documented implementation checkpoint, not the current verified repository state. The December 2 design answers and subsequent art and interaction clarifications supersede conflicting earlier proposals. Screenshots of the original game are evidence of past functional exploration, not approval to copy its UI, art, prices, timers or implementation. The newer flat mockups are exploratory functional and visual references, not production art approval. The approved raccoon designs are the visual authority. The user explicitly supports the recommendations in the preceding discussion, but examples and numerical targets below are not locked content specifications.

Keep the authoritative vision, roadmap, current approved scope and decision record distinct. Use this document as the consolidated design/development reference while reconciling those files; do not maintain two competing roadmaps. Preserve dated decisions as history and identify what is superseded. Before major new implementation, audit the current checkout and agree the next bounded milestone; do not interpret every recommendation as authorization to implement. Routine decisions within an approved milestone do not need repeated owner approval.

**Reading guide for Dot and Codex:** Sections 1–2 and the explicitly confirmed art/interaction requirements set direction. Section 3 records the last supplied evidence, not live repository status. Sections 4–7 describe intended systems and suggested designs. Sections 8–10 are a milestone plan and acceptance gates. Sections 11–14 define workflow, near-term actions, unresolved choices and source provenance.

## 2. Confirmed direction and guardrails

| Topic | Direction |
| --- | --- |
| Camera and art | Cute, cozy, hand-drawn 2D illustration throughout. Match the approved raccoon art style across every visual category. No gradients or smooth color transitions; use discrete solid colors and hard-edged shading. Retain elevated three-quarter top-down projection, expressive readable raccoons, and the accepted full-bleed wooded city-edge setting as the current baseline. |
| Community | Start with two residents in the existing first-playable flow. Residents differ cosmetically, not by class, stats, specialist job or economic effectiveness. Reuse the original Dumpster Dynasty name list for initial names; inspect the actual list before importing. New recruits use the shared base with the approved green neck bandana and backpack; the roster shows individual names (§5.1.1). |
| Player agency | Build, move, upgrade and decorate the settlement; recruit residents; select scavenging destinations; enjoy discoveries and autonomous life. Retain direct playful interaction with free raccoons: randomized tap expressions, tap-and-hold pickup, dragging, animated held state and three-frame drop reaction. No routine individual work assignments. |
| Scavenging | Destination selection rather than mandatory specific-resident selection. Game chooses eligible residents automatically. Preserve walking to the gate, opening/closing it and visible returns. Support concurrent trips. No active scavenging screen, timed prompts or blocking encounters. Automatic scavenging is a desired direction to design and validate. |
| Economy | Food and Scrap only for now. Omit Shinies until a distinct use case is approved. No obligatory food consumption, deterioration, streak penalties or punishment for absence. |
| Buildings | Unique functional structures, plus decorations and recreational furnishings. Upgrades may yield economic benefits, visual improvement and/or new activities. |
| World | Multiple connected areas with local camera panning. No requirement for an in-game phone interface. Start with the accepted courtyard and test additional areas incrementally. |
| Long-term goals | A thriving community, personalized settlement, collection completion, new locations and discoveries; no single pillar dominates. |
| Monetization | Cosmetic purchases only. No paid gameplay advantages. Do not plan resource packs, paid speed-ups or forced ads as part of this direction. Treat rewarded ads as excluded unless the owner separately changes the monetization decision. |
| Experience | Quiet, uncluttered UI, gentle audio, visible progression, no mandatory check-ins. Original references inform functionality; Tsuki’s Odyssey informs feel and navigation; Raccoonmania informs relaxing audio, not UI density. |

### Explicit exclusions and deferred decisions

- No roles, individual stats, training bonuses, role bonuses, active-scavenge minigame or encounter gameplay. Legacy names such as Scout or Hauler are artwork references only; rename cosmetic presentation labels where useful.
- No third currency, consumable paid boosts, resource sales, subscription plan or randomized paid cosmetics in the proposed roadmap.
- No automatic return to old parchment panels, front-facing courtyard, or unapproved redraw of canonical raccoons. No generic flat-vector aesthetic, gradients, airbrushed shading or smooth color transitions in new artwork, UI or environmental assets. Flat color is a rendering constraint, not a requirement to strip away character or detail.
- No obligation to implement all historical buildings, every existing loot illustration, a phone interface, full cloud sync or live events.
- Remain open: exact mission durations, costs, capacity limits, automatic dispatch unlock/toggle/limits/offline behavior, exact area count, cosmetic ownership model, renaming, building upgrade counts, item rarity weights and navigation treatment. Resolve at the relevant milestone with evidence.

## 3. Baseline and gap assessment

The November 29 Decision Record documents two/three-resident activity, Nest Pile and one upgrade, Snack Stash, optional Sort Station, free relocation on a logical grid, a single gate trip with a locked haul, first collection discovery, compact UI, versioned local saves, durable away-reward receipts and backup handling. It also documents the projection and woodland scenery passes, isolated scene smoke tests and partial mobile acceptance. A previous TestFlight build was reported smooth on an iPhone; latest-build real-device touch, sustained performance, thermals and OS eviction remain open. Existing prototype costs, 80/20 haul roll and offline cap are fixtures, not production values.

The original screenshots additionally demonstrate past UI concepts for route cards, crew capacity and profiles, selectable appearances, land clearing, current/next-level building benefits, rarity-filtered collections, first-find reveal and offline rewards. The old roadmap/audit warns that not all historical catalog items were wired to actual rewards. The owner also confirms that Dumpster Dynasty already implements direct raccoon interaction (tap reactions, pickup/drag/held animation and drop reaction) and audio. Those systems are reuse candidates, not greenfield features. The current Raccoon Row implementation of them is not established by the supplied Decision Record. Reuse vetted assets, data and proven logic after compatibility checks; do not bulk-copy the original checkout into the clean project.

### 3.1 Selective legacy recovery inventory

Audit the original Dumpster Dynasty repository as an actual working reference before designing replacement systems. Preserve it unchanged. Locate real paths, prefabs, scripts, serialized configuration, source artwork, audio files and licenses; this document does not invent filenames or class names. Where possible run or inspect the original behavior and capture a short reference before reproducing it.

| Legacy reference | What to inspect and selectively recover | Adaptation boundary |
| --- | --- | --- |
| Initial resident name list | Actual list, ordering/selection and duplicate-name handling | Preserve the list; separate names from cosmetic identity and old roles. |
| Direct raccoon interaction (owner-confirmed implemented) | Free-resident hit test, tap expression selection, one-frame holds, hold threshold, pickup/drag, held animation and three-frame drop reaction; associated source sprites | Reproduce the experience with current projection, input arbitration, pathing and role-free residents. Do not force new gestures or behavior on residents using buildings. |
| Audio (owner-confirmed implemented) | Existing BGM/SFX, audio controller/mixer, volume/settings persistence, cue triggers and licensing | Reuse suitable sound assets and logic; verify quality, ownership/license and compatibility; fill only confirmed gaps. |
| Buildings and upgrade information | Current/next benefits, unlock prerequisites, footprints, stage and interaction references | Retain useful functionality, redesign art and effects around the new vision. |
| Crew screens | Capacity, names, portrait/appearance selectors, recruit flow and historical favorite control | Role-free cosmetics; evaluate favorite/stay-home and rename separately. |
| Scavenging | Destination data, gate dispatch, timers, reward/loot tables and mission completion | No active scene, encounter, role bonus, Shinies or risk penalties; test concurrency and new saves. |
| Collections | Existing item art, descriptions, rarity, actual obtainable IDs, first-find reveal | Match new art; only expose real wired items. |
| Map and placement | Panning, land clearing, grid/path/occupancy and placement feedback | Keep the current projection and clean architecture; extend to connected areas rather than importing old scene geometry. |
| Infrastructure | Relevant economy, time, save, UI/audio or test patterns | Prefer working Raccoon Row code; port only small separable modules after dependency and regression review. |

For each candidate, record source location, observed behavior, reuse decision (reuse/adapt/reimplement/defer), dependencies, license if applicable and an acceptance test. No legacy role data, obsolete economy, old front-on scene or outdated UI should enter production by accident.

| Priority | Gap beyond first playable | What closes it |
| --- | --- | --- |
| P0 | Approved production roadmap, technical/content audit | Reconciled current status, scoped milestones and scalable data contracts |
| P0 | Repeatable progression and economy | Tunable two-resource model, recruitment and meaningful upgrades past Pip |
| P0 | Autonomous daily life and direct engagement | Varied activities, occupancy safety, a social interaction and recovery of the legacy tap/pickup/drop experience |
| P0 | Multiple destination/mission lifecycle | Data-driven destinations, concurrency, visible gate trips, reliable rewards |
| P0 | Settlement scale and camera | Local pan and one prototype connection, projected placement and shared state |
| P1 | Collection depth | Real obtainable catalog, rarity, discovery moment and milestone |
| P1 | Personalization | Decorations, storage/move, crew customization and cosmetic source pipeline |
| P1 | Cohesive art, production UI and audio | Raccoon-matched building/UI studies, no-gradient art, safe-area touch, audit/reuse of legacy BGM/SFX and missing cues |
| P1 | Cosmetic commerce preparation | Catalog, ownership/equip model and shop concepts; no live payments required in slice |
| P1 | Device and release readiness | Hardware QA, saves, lifecycle, performance, repeatable platform builds |

## 4. Player experience and progression design

Core loop: **earn resources and discover items → build, upgrade or recruit → unlock new activities and spaces → watch a richer community → choose another trip or improvement.** Scavenging and passive income are complementary, not obligatory chores. A player can enjoy the game even when no purchases are available. The player should never need to wake a sleeping resident or keep all raccoons working to avoid losing progress.

| Horizon | Experience to demonstrate (targets, not session requirements) |
| --- | --- |
| First minute | See two residents living independently; place Snack Stash; observe a visible snack interaction. Minimal, contextual guidance. |
| First 5–10 minutes | Choose a trip, watch the gate departure/return, discover a collectible, upgrade the Nest and recruit another resident. |
| First 15–30 minutes | Make an actual choice between further construction, recruiting, another destination, a decoration or an upgrade. See new behaviors, not just larger resource numbers. |
| First return | Understand what accumulated away; rewards persist once; meaningful next improvement without pressure. |
| First day/week (MVP planning) | Open more routes, grow the population, unlock land/areas, gather collection sets and customize the home. |
| First month (future content) | Multiple inhabited areas, distinctive layouts, varied resident activities and collectable/earned cosmetics. Set pacing by playtesting, not arbitrary obligations or a fixed daily schedule. |

Guidance should stay contextual and dismissible. The historical Gramps character may be considered for a small optional guidance treatment later; do not reintroduce the modal tutorial without approval. No blocking tips, mandatory quests or daily streaks.

## 5. Game systems blueprint

### 5.1 Residents, recruitment and autonomy

- Keep residents role-free and mechanically equivalent; each has a stable instance ID, name, cosmetic selections, current activity and home/mission location. Transient poses are not saved. Initial names come from the archived name list; avoid duplicates where possible and define fallback behavior after auditing it. Optional player renaming is a proposal, not an approved requirement.
- Nest capacity gates recruitment; a new resident must visibly arrive and have access to usable rest/food/recreation spots. Capacity progression and the eventual maximum should be determined from crowding, activity variety and performance tests, not locked by old values. The provisional slice target is four or five residents.
- Use shared behavior definitions: availability checks, weighted selection, cooldowns, occupancy/reservation, approach path, facing, pose/prop events, clean exit and fallback. Support interactions with multiple simultaneous users when authored contact points and clearance allow it; avoid a universal quota that forces awkward poses. Respect building upgrades and relocation. Release reservations on dispatch, movement cancellation, area transition or object removal.
- Keep the existing walk, idle, sleep, snack and sorting clips; add a small set of distinctly readable leisure behaviors (e.g., sit/look around, stretch, inspect a trinket, play with a box) and one coordinated greeting/shared activity. Direct interaction with free residents is part of the intended experience; see the legacy behavior requirements below. Avoid hunger meters, happiness decay, personality stats or mood penalties.
- Plan animation timing, prop anchor alignment, mirroring, perspective and depth sorting; preserve approved poses and identity. Cosmetic visuals must not break silhouettes or interaction contact points.

#### Approved first leisure beat (December 12, 2026)

After discovering the Numbered Clothespin, any eligible free resident may occasionally pause on valid open ground, lift a visual copy with a short bent paw, gently tilt it and return to idle. It is quiet curiosity, distinct from sorting. The find is shared Collection ownership, not an assigned item or a transfer from its original finder. Dispatch remains immediately eligible; pickup, reload and normal activity cancellation clear the transient pose. No new furnishing, interaction-point framework, resource, reward, tap control, save field or Collection behavior accompanies this beat. Preserve current outfit layers, body proportions, routes, unread finds and attributed returns. See [the local keepsake checkpoint](KeepsakeCuriosity.md) for cadence, review evidence and limitations.

#### Approved passing greeting (December 13, 2026)

John approved a brief occasional wave between two nearby free residents passing on open ground. One gives a small bent-paw wave and the other replies after a short delay. Keep their current routes and routine progress; do not summon residents, seek a partner, reserve a furnishing or synchronize the whole crew. Working, sleeping, traveling and player-held residents do not join. Existing keepsake availability has priority. This lightweight acknowledgement is explicitly interruptible by pickup of either participant, placement and manual dispatch: clear both sides immediately, preserve the other resident's routine, and avoid an immediate repeated greeting. This is the exception to the proposed general coordinated-interaction pickup protection below; it must not make existing manual actions wait.

No relationship/stat system, reward, new building, item claim, save field, automatic dispatch or further social feature accompanies it. Preserve appearance layers, short natural anatomy, safe ground and existing save/route behavior. See [the bounded passing-wave checkpoint](PassingGreeting.md) for implementation, evidence and limitations. This adds one Living Community beat; it does not complete Milestone 3.

#### 5.1.1 Approved recruit appearance and named roster (December 11, 2026)

**Approved design; local implementation checkpoint in review.** John approved a shared base body and animation set for newly recruited residents. Their default starter outfit is the approved green neck bandana **and backpack**. Each is an independent removable, swappable cosmetic attachment; all accessories and attire must be replaceable rather than baked into the base body or animation frames.

Keep existing residents, saves, current appearances and saved outfit choices intact. This direction governs the follow-up recruitment/cosmetic implementation, including any necessary compatible migration; it does not authorize resetting existing residents to the default outfit or altering them in the current art pass. Population growth must not require a bespoke character sheet for every recruit. Expand visual variety through optional interchangeable accessories, attire and full-body styles over time, with no stats, roles, classes or gameplay advantages. Full-body styles must retain separately replaceable accessories and attire.

The roster must show each resident's individual name. Keep stable identity separate from cosmetic style IDs and historical artwork labels. Continue to use the verified original naming data; the approval does not make renaming a current requirement.

**Acceptance:** independently remove/swap the neck bandana with the backpack retained, independently remove/swap the backpack with the neck bandana retained, and test both together and absent. Verify saved outfit choices and existing looks through save/reload and migration, both facings, all supported poses/gestures and building/prop contacts. Do not give recruitment or an appearance its own behavior differences. The art and animation prerequisites were accepted before this bounded implementation. The current playable population limit is unchanged. See [the recruit-outfit checkpoint](Art/RecruitOutfits-December11.md) for implemented behavior, legacy compatibility and verification limits.

#### 5.1.2 Interaction design flexibility (approved December 11, 2026)

If a raccoon interaction animation is disproportionately difficult or time-consuming to author or maintain, simplify or change a building’s design or contact points, or redesign the interaction while preserving its player intent where practical. Apply the same flexibility to future raccoon-to-raccoon interactions. Evaluate the simpler design at portrait scale with relevant poses, attachments, prop contacts and routes before integration; keep the approved visual direction and mechanically equivalent residents. This is planning permission, not an instruction to redesign existing mechanics or the accepted Sort interaction now.

#### 5.1.3 Authored stepped animation (approved December 13, 2026)

Use intentional, discrete authored poses. Each frame holds its chosen pose, then advances to the next pose that completes the action; small position changes and larger deliberate moves are both valid. Do not smooth or interpolate between poses, or stretch, shrink or morph limbs, body parts or props. Keep body dimensions, feet, accessory registration and paw/prop contact coherent in every frame, including mirrored and unequipped appearances. A mathematically fixed-length rig does not pass if its silhouette still looks like a stretching reach.

Inspect the original Dumpster Dynasty `Atlases_test` stationary PNG sequences and their verified playback timing as animation references, without importing old mechanics or assuming filename timing. For building interactions, review a short mockup pose sheet at phone scale before final assets where useful. Prefer short bent movements and reachable contacts; apply §5.1.2 when a simpler interaction preserves intent. Verify chronological runtime frames, interruption/cleanup and the actual display transform, not only geometry assertions or a single screenshot. See [stepped interaction and phone UI review](SteppedInteractions.md) for this correction's source evidence and results.

#### Direct player interaction — recover the existing Dumpster Dynasty experience

The original Dumpster Dynasty implementation has been traced through its controller, animation library, active atlas data and sequence player. [Legacy interaction timing](LegacyInteractionTiming.md) records the exact source, previous values and current duration match: 2-second tap reaction, 0.35-second pickup threshold, 3 fps held loop and 25/6-second full release. Preserve the approved Raccoon Row one-pose tap and three release faces; the release duration is spread over those three faces. Keep input thresholds separate from animation cadence and tune later only with evidence for the new camera or feel.

1. **Tap a free raccoon:** A raccoon not currently interacting with a building reacts to the player's tap. Select randomly from its available expressive poses; display a simple one-frame hold, then return to normal behavior. This is playful feedback, not a mood/stat system or a reward-generating action.
2. **Tap and hold:** A free raccoon can be picked up. Show it lifted off the ground and play the held animation (see the approved held sprite reference). Let the player drag it around the area.
3. **Release:** Set the raccoon back down in a valid location, play the three-frame sequence of different facial expressions directed toward the player, then resume autonomous activity. Preserve the original reaction's personality and pacing instead of treating the drop as just a transform update.

Implementation safeguards (proposed): discriminate short taps, long press, drag, camera pan and UI gestures; once a valid pickup starts, capture that pointer and suppress camera motion until released. Determine the projected ground position separately from the lifted visual offset. Pickups should not steal a resident already at a building, committed to a trip, returning through a gate or in a coordinated interaction; audit the legacy eligibility rule and preserve the free-resident principle. Suspend behavior selection/route reservations only as necessary while held, release any stale reservations and resume from the actual valid landing tile. Reject or safely resolve blocked/out-of-bounds drops, collisions and area exits; define cancel/background/resume behavior, including if a mission becomes due or a panel opens mid-drag. Do not persist the transient held pose or let dragging duplicate residents, teleport through locked areas, earn resources, or interrupt mission settlement. Use a fallback safe position if the pointer is lost. Exact hold duration, reaction pool, drag limits and animation cadence are tuning decisions, not newly approved numbers.

**Acceptance:** Hands-off observation across multiple minutes shows varied activities, nonproductive leisure, natural transitions and no permanent contention. Two residents can engage in a social moment without becoming stuck. A free resident reacts to taps with randomized eligible single-frame expressions; long-press lifts it and shows held animation; drag and release show the three-frame player-facing reaction and autonomous recovery. Busy residents are protected from accidental pickup. Camera panning, placement, multi-touch, invalid drops, app pause and scene transitions do not leave a held or duplicated actor. Recruit, dispatch, relocate and restore without orphaned reservations. A busy resident is never simultaneously at home and on a trip.

### 5.2 Buildings, furniture and decorations

Functional structures are unique progression landmarks. Recreational furnishings provide things to do, while decorative objects express the player's taste. Smaller furnishings/decor may be repeatable where practical; approve inventory/quantity rules before expanding the catalog.

| Structure | Purpose | Development path |
| --- | --- | --- |
| Nest Pile | Community capacity and resting | Extend current upgrade into a coherent visible capacity path; sleeping spots reflect actual residents. |
| Snack Stash | Food progression and snack interactions | Add one meaningful upgrade and tunable passive Food generation; visuals and eating remain independent of resource drain. |
| Sort Station | Salvage activity and prospective Scrap progression | Keep current ambient sorting working; prototype Scrap generation/upgrade effects without job assignment. |
| Treasure Nook (candidate) | Display discovered treasures | Adapt the old Shiny Vault into a collectible-focused furnishing only if useful; no Shiny currency. |
| Play Corner (candidate) | Recreation | Repurpose the old Training Crate concept as leisure/play; no training stats or required exercise. |

Select at most one new functional family and one or two leisure furnishings for the slice; the examples above are options, not mandatory new content. Do not recreate every historical family or its three stages. A meaningful upgrade can change capacity, production, visual appearance, usable spots or available activities. Retain the legacy current/next-benefit concept in a smaller information sheet.

**Building art direction:** retain the found/salvaged → repaired → improved/lived-in philosophy, not the literal three-stage roof-and-shelf progression. The owner is hesitant about the flat building concepts; they are not final production designs. The three existing silhouettes should be studied and refined together at the approved camera angle, with an actual approved raccoon beside each. The goal is recognizable, cute, hand-drawn, resourceful furnishings that feel like the work of the same illustrator as the raccoons. Use distinct materials and irregular silhouettes with purposeful discrete-color details, no gradients. Do not sacrifice usability or character readability to decorate a building.

| Family | Keep | Recommended exploration (not approved final artwork) |
| --- | --- | --- |
| Nest Pile / Drawer Nest | Recognizable salvaged drawer, handle, rest function | More mismatched pillows, patched fabric and visible repair; a communal nest/hideout rather than identical patio furniture with a roof; extra sleeping nooks that fit actual poses. |
| Snack Stash | Repurposed crate, food props and cookie handoff | Retain strong recognizable silhouette; evolve toward a communal eating spot with seating/shared snacks instead of only increasing storage shelves. |
| Sort Station | Accessible work surface and actual prop contact | Make salvage/sorting readable: mismatched trays, washers, found containers and one or two tools; avoid a generic rectangular workbench. |
| Treasure Nook (candidate) | Collection identity without Shinies | Found box or repurposed display shelf where residents inspect a trinket. |
| Play Corner (candidate) | Recreation instead of training | Repurposed boxes, a toy or tire swing; introduce an actual leisure activity and usable contacts. |

Prototype the most important interaction pose with the building before finishing art. Define foot positions, hand/prop contact points, surface heights, shadow and depth layers, facing, clearance and stage/skin compatibility. Aim for multiple usable spots where useful (including social use), not a universal fixed count regardless of shape. Larger upgrades must not make all resident faces disappear behind scenery. Preserve current functioning art/anchors while studying alternatives; adopt replacement artwork only after a coherent in-context review.

Data definitions include stable ID, category, icon, costs, unlock prerequisites, stage visuals, footprint, collision clearance, rotation/flip support where valid, interaction slots/anchors, economy effects and permitted areas. Runtime instances hold placement, stage, ownership and cosmetic state. Show accurate ghost footprint and clear invalid-placement reasons. Require valid access before commit; cancel never charges; moving is free in the existing flow. Design storage/removal for furnishings without losing ownership or stranding actors; unique progression buildings need a safe rule if removal is ever allowed.

**Acceptance:** Players build and move structures; placed objects and upgrades survive reload. At least two meaningful upgrade paths are visible and understandable. Two differently decorated layouts both remain navigable. An invalid move/upgrade is rejected without currency loss or broken routes.

### 5.3 Scavenging and automatic dispatch

Manual flow: select a destination in a compact home-area panel → show duration, expected resource types, crew requirement and available residents → dispatch automatically chosen eligible residents → visible gate departure → timer in HUD → visible return and reward/discovery. No active mission scene. All reward odds are predetermined by destination and balancing data; no mid-trip decisions.

Start with Back Alley (existing, historical Alley Dumpster concept) and one additional destination such as Apartment Backlot. A third destination and later route themes are content expansion candidates. Routes may differ by duration, crew requirements, resource emphasis and obtainable loot. Do not restore risk meters or punitive failures simply because the old UI included them.

Use stable mission IDs, destination ID, resident IDs, departure/due timestamps, fixed pending haul or deterministic equivalent, lifecycle state and settled marker. Prevent duplicate resident assignment, race conditions, missed completion and double rewards. Persist active trips before completion; correctly settle simultaneous arrivals, partially finished trips, backgrounding, app relaunch and invalid clock changes. Preserve a clear home gate lane. HUD: thumbnail(s) or representative resident icon, count, “Scavenging,” compact countdown; expandable details only if needed. Discovery notifications must not obscure placement or frequently interrupt ordinary play.

#### Approved Apartment Backlot increment (December 12, 2026)

John approved Apartment Backlot: a quiet courtyard behind the apartments, laundry lines and planters, with a small wooden clothespin painted with a number as its signature find. It opens after Pip joins. This is a destination in the compact home picker, not a new playable map. Back Alley remains the quick Scrap run; Backlot offers a different keepsake. No new currency, building upgrade, shop, mid-trip choice, routine resident assignment or automatic dispatch is added. The pond remains reserved for future explorable-area design.

The local bounded implementation supports one automatically selected eligible resident per destination, up to two distinct concurrent trips, independent reservations/locked hauls, the same clear gate route, a named compact card per trip and durable attributed return details. It retains a resident at home at the current three-resident unlock. Backlot's **reversible prototype**, not production tuning, is **24 seconds away; 2 Scrap at 80%, 3 at 20%; guaranteed Numbered Clothespin on its first return only**. This is strictly slower Scrap generation than unchanged Back Alley (12 seconds; 2 at 80%, 4 at 20%). The clothespin is optional collection progress, never a requirement for existing growth. Current unique keepsakes do not accumulate duplicate counts; broader duplicate/catalog policy remains future scope.

The additive v3 local save records mission/destination/resident IDs, lifecycle/timing, locked outcomes, explicit collectible ownership and bounded per-resident/destination receipts. It migrates actual v1/v2 Back Alley state without rerolling or inferring Cap ownership from new-route completions. See [Apartment Backlot contract and acceptance](ApartmentBacklot.md) for exact wire semantics, prototype values, evidence and limits. Other Milestone 2 items remain pending rather than implicitly approved by this increment.

**Automatic scavenging proposal:** After the manual loop is understandable, allow an optional repeat/auto-dispatch mode for a chosen unlocked route. Player can stop/pause it and switch the next destination. A running trip completes normally. Initially prototype repeat dispatch while the game is open, preserving opportunities to watch residents at home; test a default that leaves at least one resident at home where practical. Decide whether a player can override that safeguard. An initial offline-safe policy settles only trips already dispatched; repeated offline auto-trips and caps need explicit balancing/approval before shipping. Auto-scavenging must not eliminate the value of a populated home or introduce paid speed-ups, chores or pressure to check in. Do not represent this proposal as finalized tuning.

**Acceptance:** Two destinations and at least two simultaneous trips function; selection is based on availability rather than role. The home remains interactive during missions. Live and offline arrivals credit exactly once. Test auto-repeat with an opt-in/stop control, no available residents, scene transitions and app close before deciding production rules.

### 5.4 Economy and progression

| Resource | Source candidates | Spending candidates |
| --- | --- | --- |
| Food | Passive Snack Stash income and scavenging | Recruitment and selected ordinary building/furnishing costs |
| Scrap | Scavenging and passive income/Sort Station after balance approval | Construction, upgrades, decoration, land expansion |

No Shinies, paid premium currency or purchasable resources in the planned slice. Collectibles are catalog items, not currency. Optional earned cosmetic unlocks may be tied to milestones without adding a new general-purpose resource. Passive generation should not depend on watching individual animation cycles or maintaining hunger/happiness. Rates and caps are configurable, documented and tested. Offline rewards calculated from elapsed time and saved economic state, not replayed animation. Select an offline rate/cap only after testing short, overnight and longer returns; do not use old fixture values as final balance.

Create a balance table for starting resources, every upgrade/recruit price, route duration/crew/yield, loot probabilities, generation rates, expansion unlock requirements and expected time-to-goal. Compare ordinary, idle-focused and frequent-scavenging players. Avoid progression deadlocks, compounding runaway income, trivializing discovery and periods with no meaningful achievable goal. Early rewards must reliably fund a real choice without rare-drop dependency. Do not use artificially slow progression as a monetization lever. Balance around free play, not purchases.

**Acceptance:** Progression past first recruit works on a fresh save; repeated trips and passive returns support meaningful choices; resources never go negative; no duplicated or unexplained reward. Simulate first visit, short absence, 24-hour fixture and multi-day progression. Distinguish simulated from real elapsed tests.

### 5.5 Collections and discoveries

The original collection panel and first-find reveal are useful functional references: rarity groups, progress, owned counts, origin hints and short humorous descriptions. Build a small real catalog instead of showing a large unavailable catalog. For the slice, provisionally 6–12 obtainable items across two destinations and one achievable collection milestone. Common/uncommon/rare grouping is a candidate retained from the old concept. Display rarity/description/known location without spoiling every discovery. An optional small reveal card on return may celebrate a first find; avoid forced full-screen interruptions for every repeated item. Keep a durable New indicator. Duplicate finds can accumulate; no selling or recycling from Collection until a distinct later system is approved. Selected finds can potentially unlock decorations or display in a Treasure Nook.

**Acceptance:** Every shown discoverable item is wired to an actual table, first-find events fire once, duplicates update counts, milestones credit once, and offline discoveries survive relaunch. No fake catalog completion targets or inaccessible entries presented as currently obtainable.

### 5.6 Connected settlement and camera

Long-term world is a graph of connected areas, each a bounded pannable scene or equivalent loaded zone. Start with the existing courtyard (woods, gate, city background). Incrementally add land inside that area and prototype a neighboring area (e.g., garden clearing). Future pond/creek or woodland spaces are examples, not approved content commitments. Retain a consistent projected ground basis, vertical uprights, coherent character scale, depth rules and inverse hit-testing. Do not change camera angle or redraw residents simply because the playable footprint grows.

Use one-finger pan with clamped bounds and drag/tap discrimination. Test controlled zoom only if readability benefits; avoid zooming out so far characters become unreadable. For connections, prototype an edge/path transition and a compact area overview/map button with current location, unlock conditions and direct selection of accessible areas. A plain map sheet is sufficient; the Tsuki phone screenshot is a navigation reference, not a phone UI requirement. Test a brief, calm transition rather than a large single world visible at once. Set default camera positions per area and preserve/recenter sensibly on return. Local panning should not accidentally dispatch trips or move furniture.

Maintain one authoritative world save with area IDs, unlocked land, placed objects, resident locations and mission state. Simulation outside the visible area should be logical/lightweight, not duplicate live actors. A resident can inhabit an area or transition according to a later approved scheduling rule; avoid teleporting visibly or having duplicate copies in two areas. Gate dispatch remains anchored to the courtyard in the initial implementation. Define how residents move between areas and what happens when the player changes areas mid-activity before expanding production. Area unlocks should be meaningful new places to live, not just resource thresholds or decorative backgrounds.

**Acceptance:** Pan within courtyard at native portrait sizes; transition to one small neighboring prototype and back; retain positions, world state, mission progress and appropriate UI; no duplicate actors or lost reward. Test placement at viewport edges and near transition points. Full second-area content is not required for the initial slice if the navigation/state prototype establishes the architecture.

### 5.7 Cosmetics and monetization

Cosmetic-first, free-to-progress model. The player may acquire new looks and decorative variants, not higher scavenging odds, faster travel or superior production. Proposed initial categories: raccoon accessories/complete looks, home decorations, building skins, themed bundles. Separate **Crew/Customize** (owned items and equip/preview) from **Shop** (browse and purchase). A building skin must preserve stage footprint, anchors and gameplay visibility. A purchased decoration must not become a superior income-producing item; equivalent gameplay access is available free. Exact pricing, bundles, real-money vs earned catalog mix and how ownership applies across residents are open decisions.

During the slice, build a small earnable/free cosmetic set and non-transactional shop concept with mock ownership. Use stable cosmetic IDs, asset references, unlock sources, owned/equipped state and a future entitlement-provider interface. The owner endorses reusable accessory layers and attachment points; §5.1.1 records the approved green-neck-bandana/backpack starter outfit and the requirement that all attire remain replaceable. Prototype them early, before a large cosmetic catalog or animation expansion. Author named attachment points per pose (head/hat, neck/scarf, back/backpack and other slots as needed), local offsets/rotation/scale, front/behind draw order, mirroring rules and pose-specific visibility/occlusion. Keep approved base body, face, proportions and accessories visually coherent. Check held, drop and tap reactions as well as walk, idle, rest, eat, sort, carry and any other actually used clips. A removable accessory may need a different view or hidden state during a pose; do not let it float, clip through paws or obscure expression. Test a small mix-and-match example and portrait preview, then evaluate authoring cost and quality. The December 11 approval in §5.1.1 requires accessories and attire to stay independently replaceable. Complete full-body styles or pose-specific body overrides may change the body appearance, but must not bake the neck bandana, backpack or other outfit pieces into body/animation frames. Preserve existing baked appearances through the explicit legacy compatibility path; changing to the shared outfit is a reversible player choice. The §5.1.1 implementation is included in the subsequently authorized timing/publication pass; its report records the verification limits. Avoid a costly full character re-rig without evidence. Preserve original editable sources. Do not bake per-cosmetic gameplay behavior or assume every accessory works with every pose.

At release stage, use platform-compatible purchase integration, durable entitlements/restore purchases, localized real price display, cancellation/failure/pending flows, duplicate prevention and reconciliation. Use platform sandbox/test environments before real purchase enablement. Decide cross-device/account/cloud strategy before selling durable items; local save alone should not be the sole proof of paid ownership. Plan appropriate disclosures/privacy controls, parental purchase considerations and store review checks. No advertising SDK or paid gameplay acceleration in this cosmetic-only plan. No live checkout or production SDK needed in the slice.

**Acceptance:** At least one free cosmetic can be previewed, equipped, changed, saved and restored; no stat difference; every affected animation/thumbnail remains readable. Shop mockup is coherent and clearly nonfunctional. Later production purchases restore reliably and do not affect economy balance.

## 6. UI, art and audio production direction

### 6.1 Authoritative visual identity (confirmed)

**Raccoon Row is a cute, cozy, hand-drawn 2D illustrated game. All artwork must match the approved raccoon art style. No gradients and no smooth color transitions.** This is a strict art-direction rule, not merely a performance suggestion. The approved raccoon sprite sheets and canonical CardArt thumbnail PNGs are the primary visual authority. Use their rounded shapes, expressive faces, organically drawn dark outlines, controlled detail, discrete fur colors and stylized shadow shapes as the benchmark for buildings, furnishings, terrain, vegetation, scenery, decorative objects, collectibles, icons, UI, and visual effects. Do not reinterpret the raccoons as generic vector characters or redesign them to suit a simpler world.

| Visual attribute | Rule |
| --- | --- |
| Medium | 2D hand-drawn illustrated appearance. Inkscape vectors and Krita rasters are both acceptable production methods if their exported art looks cohesive. |
| Color and shading | Solid fills, deliberately separated color regions, hard-edged/cel-like shadow and highlight shapes. No gradient fills, smooth blends, airbrush shading, gradient lighting, soft blended vignette or glossy gradient buttons. Use a small coordinated palette with warm muted tones and selective contrast. |
| Line work | Organic contours with line weight and detail comparable to the approved raccoons; avoid excessively thick UI borders, perfectly mechanical geometry or inconsistent strokes. |
| Shape and detail | Cute, recognizable silhouettes; slightly exaggerated proportions and meaningful illustrative details. Simple enough to read on a phone, not stripped down into sterile clip art. |
| Materials | Salvaged wood, fabric, cardboard, metal and everyday objects; visible repairs and individual personality with discrete-color details instead of heavy texture. |
| Environment | Cozy, lived-in, naturally framed spaces; foreground and border greenery, varied terrain, recognizable landmarks, open playable land, distinct area identities. Keep the main hideout's woodland buffer and city skyline; other areas need not show the city. |
| Camera | Approved elevated three-quarter top-down projection with matching ground diagonals, screen-vertical uprights and readable expressive raccoon billboards. Keep consistent scale, pivots, depth and contacts. |
| UI and icons | Illustrated UI as part of the same world; cream/sage palette is a promising reference, not mandatory exact swatches. Warm, compact, readable, distinct icons, friendly legible typography and restrained ornament. |
| Effects | Discrete shape-based sparkles, leaves, simple reaction symbols and hard-edged shadow shapes; no smooth color ramps. Normal edge antialiasing and transparent sprite edges are technical necessities, not gradient painting. Temporal UI transitions may remain gentle; the no-gradient rule applies to visual color rendering. |

The older highly rendered Dumpster Dynasty art is not the visual target; the later flat mockups are also not the target if they feel generic, overly geometric or simpler than the character art. Aim for the middle ground: character-matched illustrated detail, not an imposed flat-vector aesthetic and not heavy rendered textures. The no-gradient requirement supersedes prior suggestions of soft shading or smooth color transitions. Preserve the approved raster references; do not regenerate the canonical character just to enforce a new asset workflow.

### 6.2 UI hierarchy and density

Keep the home view the default. Use one small resource bar (Food/Scrap), one settings access point, a compact dock and a unobtrusive corner trip indicator. The player should see the community rather than a permanent dashboard. Icons should be recognizable without requiring role labels; use contextual text where ambiguity matters. Panels should dismiss easily, respect safe areas and leave the world visible when practical. Do not copy the old parchment-heavy layouts or the busy Raccoonmania HUD. Design reusable lightweight surfaces, typography, icon sizes, interaction states and feedback. Simplicity applies to navigation and information hierarchy, not artistic richness or missing functionality. The existing flat UI kit is a useful layout starting point but is not approved final styling. Reduce the visual weight of oversized permanent buttons and dark outlines without shrinking touch hitboxes. Consider illustrated custom navigation icons consistent with the stronger resource/find icons, restrained green for primary actions, selective panel outlines, negative space and clear text hierarchy. Keep clear current/next level benefit previews and unlock requirements from the original prototype. Use progressive disclosure: contextual sheets for small actions, larger deliberate management panels for a catalog, customization or shop. Avoid permanent progress bars, repeated badges and forced popups that compete with the world. Produce cohesive mockups before a major UI integration; no incidental redesign during unrelated code tasks.

| UI family | Required functional states |
| --- | --- |
| Home HUD | Normal, no resources, trip running/returning, new find, first-visit cues, expansion/area context |
| Build/Decor | Catalog categories, unlocked/locked, cost, preview, selected, valid/invalid placement, move, cancel, confirmation, storage if approved |
| Building sheet | Current and next stage, visible effect/activity, cost, upgrade unavailable/max, move/skin |
| Crew | Population/capacity, names, current activities/away status, recruitment available/unavailable, individual appearance/customize; distinguish simple tap reaction from deliberate profile access |
| Scavenge | Destination cards, route requirements, rewards, available residents, concurrent runs, opt-in automatic dispatch controls when approved |
| Collection | Discovered/undiscovered, rarity/category, count, origin, first-find reveal, milestone |
| Area navigation | Current area, available/locked connections, unlock condition, return to courtyard |
| Offline receipt | Credited amounts, completed trips/discoveries, dismissal, recovery/save error |
| Shop | Cosmetic previews, free/owned/locked/available, real purchase states only at release, restore purchases |
| Settings | Music/SFX levels, optional haptics, accessibility and privacy as applicable; reset/debug actions restricted to test builds |

### 6.3 Visual studies and production asset pipeline

Before expanding the art catalog, prepare a focused second-generation review set, in this order. These are visual studies, not permission to replace functioning assets or rebuild the current scene indiscriminately.

1. Revised building family sheet: Nest Pile, Snack Stash and Sort Station at the approved projection, plausible upgrades, same approved raccoon placed at actual interaction contacts. Compare against older found-to-fixed sheet; include side-by-side scale, occlusion and material/readability checks.
2. Early versus developed settlement study: early two/three-resident courtyard and a richer sample with roughly five to ten residents, upgraded buildings, recreational furnishings, decor and a visible connection to another area. This is a density/scale stress concept, not a population cap or slice scope. Maintain a quiet HUD and room for movement. Show the current-approved setting and a future-area concept; do not spend another milestone revising the frozen environment solely because a new mockup looks different.
3. Refined UI kit in context: resource icons, compact dock, corner scavenge status, buttons, typography, cards, selection, valid/invalid placement, unavailable states and overlays. Verify the same character-matched hand-drawn hard-color style and mobile readability.

After these are reviewed, extend the cohesive mockup set rather than making unrelated panels in different styles. Include: early/developed home and quiet observation; building selection and before/after upgrade; build/decor catalog, move and placement/cancel; destination selection and auto-repeat controls; concurrent trip indicators and in-home return; Collection catalog, item detail, first-find and milestone; Crew, individual profile, recruit and customization preview; held/drop gesture feedback; cosmetic-only shop and ownership states; connected-area overview and a secondary pannable environment; offline receipt and settings. No separate active scavenge scene or in-game phone required. Avoid previewing Shinies or obsolete classes in the HUD or menus.

Art pipeline: keep Inkscape/Krita editable masters and Unity-ready transparent exports with metadata, consistent dimensions, pivots, scale, palette, depth, prop/cosmetic attachments and sprite atlas conventions. Reuse canonical CardArt thumbnails and approved motion construction; evaluate older sources individually against the character-matched style. The approved courtyard and geometry remain the working baseline during new gameplay work. Maintain a content matrix of building stages, interaction clips, poses, contacts, accessory layers/overrides, loot icons and dependencies. Use visual comparisons at actual portrait size and developed-settlement density. Check source files and exports for gradients and smooth color blends (e.g., SVG gradient definitions or blended painted fills); ensure any flagged legacy art is reviewed rather than silently changing canonical assets. Use coherent art-direction reviews and approved samples before broad replacement; verify each integrated asset in context.

### 6.4 Audio and atmosphere

Dumpster Dynasty already has audio implemented, according to the owner. First inspect and play its existing BGM, sound effects, settings, trigger logic and audio source/license information. Do not assume the revised game requires a completely new audio pipeline. Reuse or adapt compatible audio assets and code, confirm what actually exists in Raccoon Row, and identify gaps. The Raccoonmania reference is for relaxing BGM/SFX, not its chaotic visual density; the Tsuki's Odyssey reference is for quiet atmosphere and comfortable navigation, not its ad offers. Do not copy audio or art from reference games.

Aim for a calm original or appropriately licensed music loop, subtle woods/city ambience, soft footsteps, cookie crunch, sorting clinks, gate opening/return, placement/upgrade, discovery, gentle tap/pickup/drop reactions if suitable, and UI confirmations. Avoid loud repetitive cues, simultaneous sound spam and notification-heavy systems. Music/SFX levels persist separately; respect mute and lifecycle behavior. Add ambience and modest visual feedback early in the slice so testing represents the intended feel. Optional weather/day-night atmosphere is later scope; no mandatory progression conditions or gradient-based lighting treatment. Validate source/license, looping, volume, variation, mix and native-device playback before release.

December 12 implementation audit: the [first-playable feedback checkpoint](FirstPlayableFeedback.md) identifies the actual legacy controller/cue bindings and 26 clip paths. Current evidence traces clips only to a backup, without a usable rights/source record; do not infer permission from prior playback. The bounded cue/settings plan is deferred pending provenance, while approved compact-UI readability and isolated reader compatibility verification proceed. This records an implementation prerequisite, not a new audio direction.

## 7. Technical production plan

Audit before refactor. Maintain clean boundaries for static data, saved state, simulation, presentation and platform services. Use ScriptableObjects or a similarly validated data catalog for definitions; plain versioned runtime data; focused services and prefab/panel components. Do not duplicate an existing working service merely to match historical class names. Inspect the actual scene and save paths before migrating.

- Centralize time, economy transactions, mission settlement, residency/behavior reservations, world/area state, building placement, cosmetics/entitlements, audio and persistence. Avoid tightly coupling HUD callbacks to authoritative progress mutations. Validate IDs, content references and loot weights in Editor tests.
- Preserve the existing projection transform and inverse selection with one shared coordinate convention; support bounded panning, depth order, occupancy and testable area transitions. Centralize gesture ownership among UI, placement, camera and resident pickup/drag so actions cannot conflict. Keep actual ground coordinates separate from the lifted sprite offset. Do not conflate static scenery extent with actual buildable land.
- Continue versioned local saves, atomic writes, previous-valid backup and durable away receipts. Define migrations from real existing builds, stable IDs, missing content handling, corrupted primary/backup, interrupted writes, repeated lifecycle callbacks and clock rollback/forward policy. Test on disposable profiles only. Paid ownership later reconciles with purchase entitlement services rather than trusting local balance state.
- Maintain deterministic/regression fixtures, separate debug fast timers/reset controls, source and export consistency, baseline screenshots and repeatable clean builds. Keep test helpers and evidence in appropriate locations; avoid committing secrets, signing keys or production player saves. Profile actual physical devices; emulator bottlenecks alone do not justify changing art or frame rate.
- Plan localization-ready dynamic strings, safe areas, text contrast, tap targets and screen sizes. Preserve iOS/Android package identifiers and signing choices until release decisions are approved. Check current platform requirements at release time, not historical SDK target values.
- Keep event logging/analytics minimal and privacy-conscious. Define events such as first placement, first trip/recruit/upgrade, area unlock, collection milestone, cosmetic preview/equip and return visit; opt-in/consent as appropriate and no SDK required before the product question is clear.

## 8. Milestone roadmap

Milestones are completion gates rather than calendar commitments. Work may overlap when dependencies are clear. Scope counts are provisional; test quality before increasing content. Do not claim the first playable is a completed release slice.

| Milestone | Deliverables | Completion gate / dependencies |
| --- | --- | --- |
| 0 — Preserve and verify baseline | Audit current branch/scene, last native builds, source art, existing docs, working first visit and saves. Inspect legacy name list, tap/hold/drag/drop, audio, assets and reusable systems. | Reproduce baseline in normal play; inventory actual legacy paths and behavior, identify uncommitted changes and true gaps. No new content needed. |
| 1 — Production planning and contracts | Reconcile authoritative docs, two-resource economy model, behavior/content definitions, mission/area data, cosmetic attachment prototype, UI inventory and balance sheet. Prepare focused building, developed-settlement and UI art studies using the approved raccoon style. | Approved scope and dependencies; audit distinguishes reuse, extension and replacement; coherent art samples and no-gradient rule established before bulk art work. Preserve current save/art compatibility. |
| 2 — Repeatable progression and multi-trip scavenging | Two destinations, concurrent mission state, more recruitment, Nest/Stash or Sort upgrade paths, passive income and configurable rewards. | Fresh save supports repeat visits and choices; two simultaneous trips and return/offline settlement pass; no roles or Shinies. Depends on 1. |
| 3 — Living community | Expanded leisure/activity vocabulary, reusable anchors/reservations, one social interaction, one recreational furnishing; recover legacy tap/held/drag/drop reactions. | Residents visibly inhabit the home without input; activity remains readable at four/five residents; tap and pickup/drop are reliable, expressive and role-free; moving/upgrading/dispatch cannot strand them. Can overlap 2. |
| 4 — Personalization and connected-area foundation | Decorations, placement/storage prototype, pan/clamp and one additional land/area connection; compact map/navigation mockup. | Two distinct layouts work; navigate out/back without losing resident, mission or build state. Depends on placement/area contracts from 1; coordinate with 3. |
| 5 — Collections and cosmetics | Real loot catalog, rarity/discovery and one milestone; crew profiles, reusable accessory layers/anchors validated across poses, free cosmetic preview/equip, non-live shop concept. | All visible items obtainable or honestly labeled; appearance survives saves and all poses including held/drop; no stat or paid advantage. Depends on 1–3. |
| 6 — Representative vertical slice | Cohesive character-matched art and compact production UI, onboarding, verified legacy/new audio, polish, first-visit/return balance and real iOS/Android QA. Integrate 2–5; revisit open design decisions using evidence. | External testers discover both gameplay pillars, understand controls and return to a living home. Visual consistency/no gradients, reliable interaction/rewards/save recovery and device responsiveness. No real purchases required. |
| 7 — MVP content and longevity | Expand approved buildings/upgrades, routes, residents, decor, collections, inhabited connected areas and progression; finalize optional auto-scavenging policy. | Multiple days of varied free play, meaningful unlocks and stable larger-settlement behavior. Depends on slice feedback. |
| 8 — Commercial preparation | Actual cosmetic shop, platform purchase/restore/entitlements, privacy, analytics if approved, support/settings, accessibility, store assets and build pipeline. | Sandbox purchase tests pass, free economy unaffected, store and privacy requirements verified for current release. |
| 9 — Beta, release and maintenance | TestFlight/Google Play testing, fresh/existing-save migration, performance, bug triage, release candidate, store submission and support plan. | Release checklist, feedback-driven balance and hardware evidence complete; owner authorizes distribution. |

Automatic scavenging should be prototyped after manual concurrency is reliable (Milestone 2), with the final unlock, limits and offline policy chosen from vertical-slice tests and finalized before release. Connected-area design must be represented early in data and camera contracts, even if the second area is only a small navigation prototype in the slice. Cosmetics must be represented early in the art/data model before producing a large number of animation variants.

**First-visit clarity continuation (December 13):** [First-visit guidance](FirstVisitGuidance.md) checks the current fresh-save flow through existing controls. Reproduced return-credit, new-find focus and post-Pip route-cue gaps are addressed with wording/focus only. Sort is optional; economy, manual dispatch and save contracts remain unchanged. This is bounded first-playable refinement, not completion of the vertical slice or hardware acceptance.

**Living Community foundation (December 12):** The [activity-anchor audit](ActivityAnchors.md) retains the working current activity claims and adds lifecycle regression coverage. A reproduced overlapping-return gate preemption is corrected without new content or schema. This is a bounded Milestone 3 foundation, not completion of its leisure/social/population deliverables.

**Current reliability continuation (December 11):** [Saved courtyard continuity](SaveContinuity.md) closes a reproduced unsupported/unreadable-save overwrite before expanding progression. This local checkpoint preserves current content and does not claim completion of Milestone 2 or hardware acceptance.

**Progression contract continuation (December 12):** [Current balance and historical save contract](BalanceContract.md) extracts the existing Back Alley rewards, first discovery, costs/duration and unlock rules without tuning or content expansion. Version 1/2 compatibility stays exact, with saved outcomes/timers validated separately from live definitions and symmetric read/write size protection. This is a local Milestone 1 candidate on the accepted Sort/Nest baseline, not completion of Milestone 2. The first roster/catalog milestone must define missing-cosmetic fallbacks without invalidating unrelated progress; no speculative catalog change is made here.


## 9. Expanded vertical slice scope proposal

| Feature | Representative slice target |
| --- | --- |
| Environment | Approved courtyard, expandable usable land, local pan, one test connection to a neighboring area |
| Population | Start at two, grow to approximately four/five; test a larger population separately for technical headroom |
| Buildings | Existing three families plus at most one new functional family; at least two meaningful upgrade paths |
| Furnishings | One/two recreational furnishings; four/six decoration assets as a small sample |
| Autonomy | Approximately eight to twelve readable distinct activities including existing ones, one/two social moments |
| Direct engagement | Legacy free-resident randomized tap expression, held animation, drag and three-frame drop reaction |
| Scavenging | Two destinations, two concurrent trips, automatic selection; optional repeat dispatch prototype |
| Economy | Food/Scrap, repeatable income/spending, tunable first 15–30 minutes and meaningful return |
| Collection | Six to twelve actually obtainable items, one achievable milestone |
| Cosmetics | Small free/earned sample and persistent equip; shop/ownership concept, no live transactions |
| UI/art/audio | Character-matched hand-drawn 2D art with no gradients; production-quality representative panels, safe areas, compact HUD, gentle BGM/ambience/core SFX with legacy audio reuse where suitable |
| Reliability | Local saves/backup/migration/lifecycle; iOS/Android builds; actual device profiling |

These are planning targets, not rigid counts or a promise of content. Reduce quantities if necessary to preserve polished functionality and both core pillars. A fully decorated second district, dozens of cosmetics/loot items, production payments, cloud sync, seasonal live ops and day/night/weather simulation are outside the first slice.

## 10. QA and release gates

| Test | Evidence needed |
| --- | --- |
| Fresh first visit | Normal touch controls, placement/cancel, first activity, dispatch, first discovery, upgrade/recruit and a meaningful next choice; no debug shortcuts |
| Watching | Several minutes hands-off with varied behaviors, leisure and a social moment; no permanent congestion or actors overlapping unreadably |
| Direct raccoon interaction | Tap free resident repeatedly; randomized one-frame expression holds; hold/pickup, drag and three-frame player-facing drop reaction; clean resume. Verify busy residents, blocked land, cancellation, pan/placement conflicts, pause and area transitions. |
| Art coherence | Approved raccoon comparison with each building stage, environment, collectible/icon and UI sample; no gradients/smooth color ramps, consistent outlines, perspective, contacts and silhouettes; early and dense layouts remain readable. |
| Build and navigation | Valid/invalid projected placement, move/cancel/upgrade, pan and area transition; viewport and touch at safe-area edges |
| Missions | Two overlapping trips, no duplicate resident assignments, gate travel, exactly-once arrival, no unavailable auto-dispatch, opt-in stop/resume |
| Persistence | Normal reload, OS background/foreground, force close, interrupted write, corrupt-primary recovery, legacy version migration, short and aged offline fixtures, durable receipts |
| Economy and collection | Nonnegative balances, fixed reward outcomes, all listed loot obtainable, milestones once, useful offline return and no progression deadlock |
| Customization | Ownership/equip persistence, consistent cosmetic visuals across every used pose and portrait (including tap, held and drop), correct anchor/layer order, zero mechanical effects |
| Device quality | iPhone 13 mini and physical Android where available; target 60 fps, profile representative and dense layouts, sustained frame pacing, memory, battery/thermals and OS eviction; do not call simulator performance hardware acceptance |
| Audio/accessibility | Verify legacy audio candidates and licensing; native music/SFX playback and settings persistence, no excessive repeated sounds, legible text/icons, usable tap targets |
| Commercial (later) | Sandbox purchase success/cancel/error/restore, entitlement reconciliation, real store product metadata, privacy and store readiness |

Run routine Editor/simulator/Play Mode tests as implementation evidence; do not request owner retests for every small change. Owner reviews major gameplay/scope/art changes, coherent mockups and milestone hardware builds. Record which build, device, save profile and test type actually passed. The 24-hour fixture is not a real 24-hour suspension. Do not manufacture changes when testing finds no confirmed defect.

## 11. Documentation and development-agent workflow

Keep docs small enough to maintain and broad enough to guide actual production. Suggested repo organization (adapt to existing paths rather than blindly creating duplicate files):

- Game Vision — enduring pillars, guardrails, visual direction; keep the finalized source document or explicitly migrate it once.
- Roadmap — this milestone sequence, dependencies and status.
- Current Scope — only approved next deliverables, exclusions and acceptance criteria.
- Game Systems / Economy — behaviors, buildings, missions, world, collection, balance tables and cosmetics; split only when useful.
- Art & UI — approved references, source hierarchy, projection, sprite/pose rules, component and audio direction.
- Architecture / Testing & Release — data/save contracts, platform and QA evidence.
- Decision Record — dated approvals and reasons; Backlog — unapproved/deferred ideas. Archive legacy Dumpster Dynasty docs and clearly mark superseded role/Shinies/active-scavenge references.

Dot acts as creative collaborator, critical design partner, roadmap owner and coordinator. Codex is primary technical implementation agent for small and large coding tasks, debugging, architecture, tests, hands-on asset operations and authorized Git operations. Create or resume actual project-specific Codex tasks rather than merely describing delegation; preserve context where practical, delegate full requirements and acceptance criteria, and report associated thread/task IDs or links when available. Verify the delegation occurred; the owner previously noted a lack of visible recent Codex threads, so do not assume tasks are routed correctly. Use MCP/native scripts/CLI for reliable repeatable operations; Computer Use for visual inspection, Krita/Inkscape/Unity interactions and manual play when beneficial. Verify real changes and visual/build/test evidence rather than completion claims alone. Continue through explicitly approved milestones; summarize after approximately three to five significant steps or when a true design approval/blocker is needed. Never silently treat a proposal as approved, publish a build, modify unrelated files or import legacy folders wholesale. If delegation is unavailable, report the limitation rather than silently substituting an unspecified workflow.

## 12. Recommended immediate sequence

1. Audit current Raccoon Row checkout and last delivered build against the Decision Record; verify what is already implemented and preserve work in progress. Inspect the original Dumpster Dynasty name list, tap/hold/drag/drop behavior, audio, and other relevant assets and logic. Record real source paths and reuse decisions. Check legacy art/roles/Shinies dependencies before porting anything.
2. Incorporate confirmed decisions into the vision/current scope, archive obsolete references and reconcile stale terminology. Adopt a single production roadmap, balance table and UI/asset inventory in the repository. Establish data contracts for repeatable recruitment, two-resource economy, concurrent missions, connected areas, input and cosmetics. Report the audit and recommended next milestone to the owner.
3. Produce three focused visual studies in parallel with planning: character-matched revised building sheet, early/developed courtyard at the approved angle, and a refined illustrated UI kit in actual gameplay context. Apply the strict no-gradient rule. Review before replacing major assets. Plan a free cosmetic preview, reusable accessory attachment prototype and non-live shop concept before large new asset work.
4. Expand the gameplay loop rather than repeatedly polish the existing scenery: implement and test a second destination, simultaneous trips, repeatable growth and meaningful building upgrades. Prototype auto-repeat only after manual dispatch is robust. Recover the existing direct raccoon interaction and suitable audio without reimplementing known working behavior unnecessarily; coordinate input handling with camera/placement.
5. Add one new leisure furnishing/social behavior and a handful of decorations. Test local panning and an area connection early enough to avoid a future grid rewrite. Integrate the approved art/UI improvements, collection and cosmetic sample, and audio. Validate the representative slice on native devices before expanding quantity.

## 13. Open decisions (resolve at design gates)

| Decision | Suggested initial experiment |
| --- | --- |
| Automatic scavenging | Unlock after manual understanding, chosen route, optional repeat, stop control, home-presence safeguard; assess offline repeating separately. |
| Raccoon identity | Import initial name list; evaluate player renaming and favorite/stay-home preference only if useful. |
| Direct interaction tuning | Recover actual legacy timings and reaction pool; test projected drag/drop, busy-resident eligibility, landing constraints and input conflicts without changing the intended experience. |
| World travel | Test direct edge transition and compact map/area list; determine resident movement and whether zoom adds value. |
| Economy | Validate two-resource sources/sinks, passive rates and offline cap using simulated timelines and real fresh saves. |
| Upgrades and building art | Compare capacity, activity and economic improvements; choose stage counts from actual progression rather than historical art count. Review character-matched salvaged furnishings in context before replacing current art. |
| Cosmetics | Prototype reusable layers and attachment points first; compare pose-specific overrides or complete appearance sets when needed. Determine shared ownership/equip rules, free unlock paths and commerce details. |
| UI and audio | Review compact illustrated UI hierarchy and developed-home density; audition existing BGM/SFX and establish reuse/licensing and any missing sound cues. |
| Collection | Decide milestone rewards and whether some finds become decorations; defer duplicate conversion. |
| Scope | Approve provisional slice counts after technical audit; prioritize distinct experiences over sheer content quantity. |

## 14. Reference inventory and limitations

- `Raccoon Row Game Vision and Vertical Slice.docx` — revised vision, guardrails and proposed first playable; pages 1–4.
- `Unity_Roadmap.md` — historical Dumpster Dynasty functional and technical blueprint; notably sections 8–16, 19–29 and the November 2 approval note. Superseded roles, active scavenging and Shinies are not requirements.
- `DecisionRecord.md` — documented current decisions and validation through November 29, notably the first gate trip, growth, save boundary, mobile acceptance, projected courtyard and first-playable integration.
- December 2 discussion — confirmed design answers and 20 supplied reference screenshots: first 16 original Dumpster Dynasty, next three Tsuki’s Odyssey (local pan, area map, dialogue/atmosphere), last Raccoonmania (audio inspiration, not busy layout). The screenshots are user-supplied references, not assets to copy into the game.
- Approved raccoon sprite sheets supplied in the art discussion: `raccoon_scout_blink.webp`, `raccoon_scout_carry_box.webp`, `raccoon_scout_celebrate.webp`, `raccoon_scout_eat_cookie.webp`, `raccoon_scout_gasp.webp`, `raccoon_scout_grumpy.webp`, `raccoon_scout_held.webp`. These show the approved base character appearance and expressive motion references. Canonical production files should be located in the actual repositories; “scout” in the filenames is historical, not a gameplay role.
- Newer exploratory art sheets: `Dumpster Dynasty - 01 UI.webp`, `Dumpster Dynasty - 02 Icons and Items.webp`, `Dumpster Dynasty - 03 Buildings.webp`, `Dumpster Dynasty - Courtyard Kit - Flat Gate.webp`. UI/flow mockups: `Dumpster Dynasty - 01 Courtyard and Building.webp`, `Dumpster Dynasty - 02 Build and Placement.webp`, `Dumpster Dynasty - 03 Collection.webp`, `Dumpster Dynasty - 04 Crew and Daily Life.webp`, `Dumpster Dynasty - 05 Gate and Scavenging.webp`, `Dumpster Dynasty - 06 Returning to the Game.webp`, `Dumpster Dynasty - 07 Active Scavenging.webp` (last filename is historical; image shows compact concurrent timers, not an active scene to implement). Ignore outdated Dumpster Dynasty branding; these are useful functional and exploratory style references, subordinate to the approved raccoons and current perspective. Earlier font, icon, art and UI designs are not all final.
- Later December 2 clarifications — all visuals match the approved raccoons: hand-drawn, cute, cozy 2D; absolutely no gradients or smooth color transitions. Owner confirms original tap/drag/held/drop interaction and existing audio implementation, and endorses reusable accessory layers/attachment points. These direct statements govern over conflicting earlier recommendations. The specific legacy implementation has not been inspected here.
- Earlier `Raccoon_Row_Roadmap.md` — foundation of this consolidated revision; superseded by this document after repository reconciliation. Preserve it in history rather than maintaining conflicting active copies.

This brief is based on the supplied documents, screenshots, approved character art and the owner's design clarifications. It is not a live repository inspection, independent gameplay test, store compliance audit or authorization to implement every proposed content item. The actual name list, legacy input/reaction code, audio files/licenses, asset paths, live branch and current hardware acceptance still require repository verification. The suggested scope counts, example buildings/areas, art treatments, timers, costs, tuning and purchase implementation details remain proposals. No repository or original source file has been modified by preparing this standalone Markdown brief.

**Bottom line for development:** preserve the two equal pillars, restore useful original functionality where it fits, build a sustainable repeatable loop and a genuinely living community, and ensure the entire illustrated world looks as though it was drawn by the same artist as the approved raccoons — without gradients or smooth color transitions. Do not confuse small UI with shallow gameplay, or a successful first playable with a completed vertical slice.
