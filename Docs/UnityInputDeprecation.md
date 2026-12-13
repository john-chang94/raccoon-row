# Unity Input Manager notice — December 12, 2026

## Observed in John's active editor

The actual active window was `Courtyard - Raccoon Row - Windows, Mac, Linux - Unity 6.3 LTS (6000.3.15f1) <Metal>`, at `~/Desktop/projects/Raccoon Row/Assets/DumpsterDynasty/Scenes/Courtyard.unity`. The Console contained **one warning, zero errors**, timestamp **15:18:28**:

> This project uses Input Manager, which is marked for deprecation. To manage input in your project, use the Input System package instead.

There is no C# warning code, owned source location or stack trace. `~/Library/Logs/Unity/Editor.log:333` repeats the notice immediately after mode initialization and before `[Project] Loading completed`. The active project pins `6000.3.15f1 (c1aa84e375f6)`, has `activeInputHandler: 0`, and its manifest contains only built-in IMGUI, imageconversion and jsonserialize modules. No Input System package is installed. Scoped log inspection found no CS0618 or CS0672 warning. The Console was selected/read without clearing it, entering Play Mode, quitting the editor, changing settings or editing that checkout.

This is Unity's project-startup legacy-input notice, not a deprecated owned method that can be renamed locally. The isolated candidate retains the same input setup.

## Supported direction and safe next action

Unity's [6000.3 Legacy Input manual](https://docs.unity.com/en-us/engine/6000.3/manual/input/legacy) says the built-in Input Manager is deprecated, remains documented for legacy projects, and will be removed in future Unity versions. The supported replacement is the [Input System package](https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-inputsystem). The pinned project's Package Manager should resolve the compatible version when a migration is undertaken; do not blindly select a newer editor or package merely to silence the notice.

Current resident gestures, placement and selected-building handling read `Input.touchCount`, `Input.GetTouch` and `Input.GetMouseButton`; desktop mouse handling also uses IMGUI events. A real migration must adapt those three paths together, preserve pointer identity/cancel/multitouch suppression and mouse-versus-touch priorities, and retest tap/hold/drag/drop, safe areas, outside taps, placement/confirm/cancel and background/resume on native input. Changing Active Input Handling alone would disable APIs still used by production code. Adding Both would retain legacy input rather than complete its removal.

**Disposition:** leave the notice visible for this keepsake pass. Schedule a bounded input-backend migration with its own native gesture regression checkpoint. No warning suppression, generated Library edit, package installation, editor upgrade or project-setting change is part of this investigation. The investigation is separately reviewable from the keepsake implementation. Exact scoped log evidence is retained privately under `~/Library/Logs/RaccoonRow-keepsake-20261212/active-console-warning.txt`.

## Separate compiler warnings in the isolated newer checkpoint

A fresh candidate import/portrait compile also emitted three **CS0414** warnings, separate from the one notice visible in John's older active checkout: `CourtyardView.cs(51,56)` for `hudSeconds`, `(52,22)` for `hudReturnScrap`, and `(51,37)` for `hudTripScrap`: each field was assigned but never used. Their only references were the private declaration/initial value; the current named per-trip and receipt renderers no longer read them. The scoped cleanup removes only those three obsolete cache fields, retaining `hudSorted` and all used HUD values. No serialized field, model state, UI label or input code changes. Microsoft's [CS0414 reference](https://learn.microsoft.com/en-us/dotnet/csharp/misc/cs0414) identifies an assigned private field that is never read. Pinned Unity compile/regression evidence is in the private `warning-cleanup` directory. The legacy Input Manager startup notice is intentionally still present.

## Authorized follow-up

After independent acceptance of this investigation and the keepsake checkpoint, John authorized the separate [bounded Input System migration](InputSystemMigration.md). Its isolated candidate uses the supported package and new-only backend, replaces the actual gameplay and button sources, and checks the exact startup notice on fresh launches. The earlier observations above remain the historical baseline, not the migration's final disposition. John's original active checkout is preserved and can still show the notice until a separately reviewed publication/update.
