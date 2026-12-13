# Release startup gate

## Build 11 incident — December 13, 2026

The signed 0.1.0 (11) artifact from `9e05d424042262bd3d2862bcbc3758637de4495e` contains an unbound Courtyard MonoScript. Its Unity export log warned that the script attached to `Courtyard` was missing, but the build still succeeded. Its scene-type linker input omits `DumpsterDynasty.CourtyardView`; its packaged scene contains a 32-byte unbound behaviour instead of the normal 108-byte serialized controller. The referenced script has empty class/namespace/assembly metadata. The camera remains and clears the screen to the observed olive background.

A preserved copy of that export's project/Library reproduced the missing binding (`MonoScript.GetClass() == null`), the export warning, and the blank native simulator screen with missing-script runtime errors. A fresh import of the same unchanged runtime source/scene launches correctly with `BuildOptions.None` and Xcode Release. A targeted forced reimport of the script alone did not repair the retained faulty cache. This establishes the failed import/binding and missing release gate; it does not establish which earlier operation first poisoned Unity's cached metadata. Do not attribute it to a save or the Input System without new evidence.

`CourtyardBuildPreflight` rejects an unbound canonical script before player export and validates the actual processed scene: exactly one active enabled controller bound to the canonical script, no missing scripts, and an active camera. It applies to player builds, not disposable Editor Play Mode scenes. It never edits a scene, adds a replacement bootstrap or touches a save. `CourtyardStartupSmoke.Run` exercises the normal scene and absent/disabled/inactive/duplicate-controller and disabled-camera failures using an unsaved preview scene.

## Required release preparation

1. Export the exact reviewed source to a new isolated project directory. **Do not copy Library, Temp, Bee, a previous Xcode export or native player data into it.** Preserve failed artifacts/caches as evidence. Use pinned Unity `6000.3.15f1` and its matched iOS module.
2. Use only the enabled normal `Assets/DumpsterDynasty/Scenes/Courtyard.unity`, `BuildOptions.None`, the existing export-compliance hook, and explicit external version/bundle/signing/icon overrides. Keep QA runtime bootstraps out of the player.
3. Require `COURTYARD_BUILD_PREFLIGHT_PASS` in the export log. Treat missing-script/unbound-controller warnings, owned compile errors and startup exceptions as release failures regardless of Unity's overall success result. Do not sign/upload a failed export. StrictMode alone does not turn every warning into an error.
4. Confirm the generated scene-type input contains `Assembly-CSharp` / `DumpsterDynasty.CourtyardView`. Retain it with source hashes and logs. This supplements the supported callbacks; internal generated-file layout is not an API contract.
5. Run the normal entry in a clean release-equivalent simulator export: no Development build option, Xcode Release, IL2CPP. Simulator SDK, QA ID and unsigned signing are explicit differences. Observe past splash, actual courtyard/HUD, first native menu tap and relaunch. Unity's bundled simulator engine can still report a Development engine although owned player code has no `DEVELOPMENT_BUILD` define; this is not signed-device or hardware execution.
6. In disposable QA app data only, check cold/no-save startup, real v2 forward migration with a pending locked haul, retained v3 receipts/overlapping returns, and a future-version save showing the existing recovery screen. Verify credits once across launches and byte preservation for blocked saves. Never delete or downgrade a player's save to diagnose a blank screen.
7. For an authorized device release, export fresh Device SDK data from the same exact source, verify the scene/controller gate and signed contents, then archive/sign with existing credentials. Signing and source parity alone do not establish a playable launch. Upload is separately authorized.

Primary API references: [MonoScript/GetClass](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/monoscript), [IProcessSceneWithReport](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/build/iprocessscenewithreport/onprocessscene). Increment the scene callback version when its implementation changes so Unity invalidates cached scene processing.

## Local evidence

Disposable projects/evidence: `~/Library/Logs/RaccoonRow-release-startup-20261213`. See its `REPORT.md` for source hashes, screenshots, save fixtures, regression logs and limits. The uploaded archive/IPA and original logs are untouched. This fix changes no gameplay, save schema, assets, input timing or economy.
