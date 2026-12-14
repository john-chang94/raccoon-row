# Current scope

The [December 2 blueprint](Raccoon_Row_Development_Blueprint.md) is the consolidated design and roadmap. Its confirmed direction governs design. The first-playable limits below govern current acceptance. See the [repository audit](RepositoryAudit.md) for implementation evidence, open gaps and the proposed next gate.

## Approved first playable

- One full-bleed courtyard at the accepted elevated three-quarter angle, with a wooded buffer between the yard and city. Preserve the scenery, approved raccoons, grid and working interaction anchors. Follow the [geometry guide](Art/ProjectedCourtyard.md) and [art reference hierarchy](References/README.md).
- Two autonomous, mechanically equivalent starting residents. Start with the fixed Nest Pile, place and freely relocate the Snack Stash, and unlock the optional Sort Station after recruiting Pip. Three structure families, one Nest upgrade and a maximum of three residents in this flow.
- The original gate has one repeatable Back Alley destination. The approved December 12 local continuation below adds Apartment Backlot and two distinct concurrent trips, with no separate active scavenging screen, role bonuses or Shinies.
- Food and Scrap. The first haul makes Nest/Pip growth possible through ordinary play. Build costs, the 12-second timer, the 80/20 haul and away rate/cap are prototype fixtures.
- Versioned local saves, previous-valid backup, a durable away receipt and one-time settlement of already dispatched trips; ordinary Play Mode remains disposable.

## Confirmed direction beyond this gate

Keep settlement growth and autonomous life equally important. Recover the original naming data and the intended playful tap, pickup, drag and drop experience for free residents. The December 12 continuation implements destination selection with automatic resident assignment and concurrent visible gate trips. Connected pannable areas and cosmetic-only purchases remain later design directions. Automatic repeat dispatch policy, extra building and collection counts, cosmetics ownership, navigation and economy tuning are open. The four style references do not lock their illustrated controls, building stages or quantities.

## Acceptance and remaining evidence

Use the [continuous first-playable checklist](FirstPlayableAcceptance.md) for normal controls, scene integration, persistence and hardware checks. [November validation history](Archive/FirstPlayable-November2026.md) and the [decision record](DecisionRecord.md) contain dated Play Mode, emulator, simulator and TestFlight results. The December 1 local IPA/AAB attest to build/export and signing, while the latest structured physical-device touch, sustained frame pacing, thermals and OS eviction remain open. The original scope reconciliation was a static inspection. Later dated acceptance entries record the subsequent implementation and testing.

## December 11 recruit-outfit checkpoint

After independent acceptance of the playable art and local animation checkpoints, the authorized §5.1.1 increment adds a shared body/animation set for newly recruited Pip, with removable green **neck bandana** and backpack (including its front straps). Collection → Crew provides named resident selection, a preview, independent toggles, Save and Cancel. Existing complete looks remain intact; switching an existing resident to the shared starter outfit is explicit and reversible via Original look. Old saves retain green/orange/purple appearances rather than receiving the new default. No shop, class/stat effects or new population limit. [Recruit-outfit verification](Art/RecruitOutfits-December11.md) distinguishes desktop, simulator and physical coverage. This was the local review checkpoint; the subsequent timing/publication authorization below includes its scope. The parked balance work is preserved separately.


## December 11 timing and publication pass

The accepted art, animation and outfit work is included in the authorized publication scope. [Legacy interaction timing](LegacyInteractionTiming.md) recovers the original defaults and records the timing-only adaptation, tests and native/physical distinctions. Blueprint §5.1.2 records approved design flexibility for costly building/social interactions; no existing mechanics are redesigned. The parked balance contract and unrelated Android settings remain outside this publication.

## December 11 saved-courtyard continuity continuation

The verified local checkpoint closes a reproduced startup overwrite of unsupported/unreadable saves, adds non-destructive Retry, and verifies legacy save/return continuity through the normal entry point. See [Save continuity](SaveContinuity.md) for classification, evidence and limits. No new gameplay content, balance tuning, gesture timing, commit/push or distribution is part of this continuation.

## December 12 progression-contract continuation

The independently reviewed local Sort/Nest correction is preserved as the baseline in a separate candidate, `~/Developer/Raccoon Row Review/2026-12-12-progression-contract` on `codex/progression-contract-20261212`. The [balance contract](BalanceContract.md) selectively reconciles the parked Back Alley data extraction into current save/outfit code: unchanged fixture values and unlocks, explicit historical v1/v2 rewards/timers, and one shared 4 KiB read/write bound after a reproduced oversized-write defect. No snapshot fields or version change, additional content, economy tuning, roster expansion or publication. The older parked worktree and the accepted Sort/Nest worktree remain unchanged. Current behavior versus future design dependencies is documented in that contract.

The actual portrait progression run also exposed an inherited Nest route handoff stall at a clear outer corner. Its [small, separately reviewable correction](NestDispatchBoundary.md) keeps nook-only bedding clearance inside the unchanged outer Nest boundary. The exact accepted baseline reproduces the failure; no art, save-layout or input change accompanies the correction.

## December 12 Apartment Backlot continuation

John approved the [bounded second-destination increment](ApartmentBacklot.md). It starts from the independently verified progression-contract candidate in a separately restorable worktree, `~/Developer/Raccoon Row Review/2026-12-12-apartment-backlot`, branch `codex/apartment-backlot-20261212`. Apartment Backlot unlocks after Pip, uses the same courtyard gate, and adds one optional first-return numbered clothespin. Two different destinations may run concurrently with distinct automatically chosen residents, compact per-trip status and durable attributed returns. The original Back Alley/growth costs and rewards remain unchanged. Backlot's 24-second, 80/20 two/three-Scrap table is a reversible prototype. Explicit v3 mission/find state migrates historical v1/v2 saves and retains the shared 4 KiB read/write bound with canonical readback before primary replacement. No new area, building upgrade, shop, currency, auto-repeat or distribution. Original review and parked worktrees remain unchanged; physical acceptance remains separate.

## December 12 first-playable feedback continuation

The local [readability and feedback checkpoint](FirstPlayableFeedback.md) names each keepsake in its attributed return row, distinguishes settled returns from active trip cards, and aligns existing panel slices at compact portrait scales. The original audio implementation and all 26 clips were inventoried read-only; clip rights remain unestablished, so integration is deferred with a specific small cue/settings plan. An isolated actual v2-reader → v3 → protected old-reader → v3 fixture verifies that continuing in the new version cannot be silently overwritten by the old reader. No gameplay, balance, save schema, artwork, accessory dimensions or input timing changes.

## December 12 activity-anchor continuation

After independent acceptance of the feedback checkpoint, the bounded [activity-anchor lifecycle audit](ActivityAnchors.md) preserves working Nest, Snack Stash and Sort reservations and adds reproducible move/upgrade/dispatch/drop/reload coverage. A reproduced gate preemption during overlapping returns is corrected with a transient passage reservation; existing route geometry, timers, rewards and v3 saves remain unchanged. No new leisure activity, furnishing, resident or upgrade is implemented. The next content recommendation is recorded separately from approval.

## December 12 keepsake curiosity continuation

John approved the bounded [Numbered Clothespin leisure beat](KeepsakeCuriosity.md) after the activity-anchor checkpoint. It uses existing approved artwork and transient session state, leaves the resident available for immediate dispatch/pickup, and adds no furnishing, progression, ownership or save schema. The separately reviewed [Unity deprecation investigation](UnityInputDeprecation.md) identifies the actual active editor's Input Manager startup notice; input-backend migration is deferred to a dedicated native-input checkpoint rather than changing settings during leisure work.

## December 12 Input System reliability continuation

After acceptance of the keepsake/CS0414 checkpoint, the authorized [Input System migration](InputSystemMigration.md) replaces the shipped pointer sources and existing button input together in a separate candidate. Unity 6000.3.15f1 is unchanged; Input System 1.20.2 is pinned and the new backend is exclusive. No artwork, mechanics, timings, save schema or progression changes. John's active editor and earlier accepted worktrees remain unchanged; native/synthetic/physical evidence is distinguished in the checkpoint report.

## December 13 passing-wave continuation

From published `fa4c600bb3c15d288e75a0a9befc4a094cfeba32`, the isolated [passing-greeting checkpoint](PassingGreeting.md) implements John's approved occasional acknowledgement between nearby free roaming/homeward residents. It preserves routine age and navigation, gives keepsake and existing manual actions priority, and uses the accepted body/outfit/rigid-arm assets. No durable state, reward, relationship system, new furnishing, dependency or additional social mechanic is introduced. This is one bounded Living Community increment, not milestone completion or physical-device acceptance. No commit/push or distribution is part of this continuation.

## December 13 first-visit clarity continuation

Following acceptance of the passing greeting, [first-visit guidance](FirstVisitGuidance.md) addresses three observed gaps using the existing HUD: explicit already-added return amounts, unread-find focus in Collection, and a quiet Backlot-unlocked cue after Pip. The first goal, Stash preview/cancel, named returns and Nest/Pip actions retain their flow. No economy, save, art, input or progression rule changes; Sort remains optional. Fresh actual-scene 320/360 and isolated native simulator evidence are distinguished from fixture regression and pending hardware acceptance.

## December 13 stepped-contact and compact-UI correction

John's physical feedback prompted the isolated [stepped interaction and UI checkpoint](SteppedInteractions.md), based on published build 12 `08285b5f`. Blueprint §5.1.3 now requires authored discrete pose holds with fixed body/limb/prop dimensions. This candidate corrects the reproduced scaled-canvas clothespin pivot, replaces Sort’s articulated arm with four compact authored silhouettes per facing, maintaining bench-side contact on the original station artwork, and refines the existing HUD, route/return and Collection panels. Art references govern style; John permits layout/UX improvements. No save, economy, footprint, routing, input-timing or gameplay expansion accompanies the changes. Native simulator input, editor fixture evidence and outstanding physical acceptance remain explicitly separate. No commit, push or distribution is included.
