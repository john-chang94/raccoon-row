# Input System migration — December 12, 2026

## Scope and dependency

This local candidate starts from the independently accepted keepsake/CS0414 checkpoint, preserving its gameplay, artwork and v3 saves. Pinned Unity remains **6000.3.15f1**. Unity lists **Input System 1.20.2** as released for 6000.3; its registry package declares Unity 6000.0 minimum. The exact manifest pin and generated lockfile resolve through `https://packages.unity.com`. Required transitive built-ins are UIElements (1.0.0) and its UI, hierarchycore and physics modules; existing IMGUI/jsonserialize/imageconversion remain unchanged. No samples, action assets, editor upgrade or unrelated dependency updates.

Primary sources: [Unity 6000.3 package compatibility](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-inputsystem), [package installation and backend selection](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/Installation.html), [touch polling](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/touch-polling.html), [known limitations](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/KnownLimitations.html). Resolved package documentation/source was also inspected in PackageCache, without editing it.

## Runtime contract

`activeInputHandler: 1` enables only the new backend. `CourtyardPointer` balances EnhancedTouch enable/disable with the view lifecycle, samples `activeTouches` (rather than raw Touchscreen slots), preserves each contact's touch ID, and maps phases into the existing gesture handlers. Mouse uses the same frame/ownership pipeline. A second finger cancels the active contact and requires all contacts/buttons to release before rearming. Focus loss, pause and disable cancel transient input. A new press cannot inherit a canceled hold.

The Input System cannot feed runtime IMGUI. Existing surfaces still render with IMGUI, but buttons—including roster cards—register their current logical rectangles and consume one release through the shared pointer. There is no parallel GUI.Button, EventSystem, touch-to-mouse simulation or synthesized GUI click. Button capture retains the original press-inside/release-inside semantics, including an excursion outside and back. Disabled buttons consume their press without acting; UI presses cannot reach residents or placement; a selected building owns outside dismissal. Repaint/Layout cannot repeat an action. Hit regions are rebuilt by the current visible menu, keeping current enabled state and safe-area projection. The adapter retains no input history or telemetry. The existing private editor animation preview no longer reads/logs legacy touch or mouse state.

Gesture timings remain 0.35 s hold threshold, 14 logical-pixel slop, 2 s tap reaction, 3 fps held loop and 25/6 s total release. Ground/drop checks, explicit placement confirmation, button labels/layout, outfits, keepsake interruption, routes, rewards and save format are unchanged. No keyboard/gamepad navigation is introduced; current shipped controls are pointer-based.

## Verification and rollback

`InputSystemSmoke` opens the actual Courtyard scene and injects test Mouse/Touchscreen device events through the supported Input System API. It asserts new-only compilation, retained touch identity, all three resident slots, sub-frame tap delivery, .349/.351 s hold boundaries, stationary mouse hold/drop, second-finger cancellation, OS cancel, focus loss, one-shot UI/capture/ownership and save parity. Existing timing, gesture, outfit, building/placement, save, Backlot, gate, Sort/Nest and keepsake regressions remain required. The older animation smoke busy-state enumeration now correctly excludes the already-approved interruptible InspectKeepsake activity.

The original accepted worktree and John's live Desktop checkout remain untouched. Private harnesses, disposable profiles, simulator exports, recordings and hash ledgers live outside the repository under `~/Library/Logs/RaccoonRow-input-system-20261212`. This migration must be reverted as a unit (adapter/view changes plus package and backend setting); switching only the setting is not a rollback. No commit, push, production device build or distribution is part of this checkpoint.

Final runtime/portrait/native results and exact limitations are recorded in that evidence folder's REPORT.md. Physical touch and OS eviction acceptance remain separate from simulator and injected-device tests.
