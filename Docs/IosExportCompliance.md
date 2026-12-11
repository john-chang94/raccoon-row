# iOS encryption declaration

`IosExportCompliance` runs only for iOS Xcode exports and writes the actual Boolean `ITSAppUsesNonExemptEncryption = false` to the application `Info.plist` before signing. It preserves other keys, is repeatable, and fails on an existing true or non-Boolean declaration instead of silently changing that decision. It does not alter certificates, provisioning profiles, runtime behavior or other platforms.

## Audited configuration — December 10, 2026

Base source: `2481ef29d6c8d6683b03f2b520e9ae5461268cdd`, Unity `6000.3.15f1` (`c1aa84e375f6`), plus this editor hook/check. The phone candidate excludes the local balance follow-up and unrelated Android setting edits.

- Manifest and lock contain only Unity built-in `imgui`, `imageconversion` and `jsonserialize`, each `1.0.0`, with no transitive packages.
- No project native plugins, managed DLL plugins, frameworks, libraries, JavaScript plugins or external SDKs. Runtime scripts contain no networking, crypto, native imports or remote-service calls. Saves use local JSON files. Unity Connect, Analytics, Ads, Purchasing, crash/performance reporting and engine diagnostics are disabled.
- The engine and its iOS platform support still contain Unity's own native dependencies; absence of app networking alone is not the basis for the declaration. [Unity's 6.3 encryption guidance](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/ios-encryption-export-regulations) states its base Apple platform configuration does not use non-exempt encryption. The three built-in modules above provide rendering/image/JSON functionality, not additional encryption.
- [Apple's key definition](https://developer.apple.com/documentation/bundleresources/information-property-list/itsappusesnonexemptencryption) allows Boolean false when the app and linked third-party libraries use no encryption or only exempt encryption. This does not claim that the executable contains no cryptographic symbols.

Reassess this declaration whenever packages, plugins, linked frameworks, networking, authentication, commerce, cloud saves, analytics or crypto features change. The hook is an explicit declaration for the audited configuration, not an automatic legal classifier. Leave the key unset or update the declaration if future dependencies cannot be verified.

## Release verification

Run `DumpsterDynasty.Editor.IosExportComplianceSmoke.Run` with the pinned Unity editor and active iOS target (batch mode, `-buildTarget iOS -quit`). It exercises an absent key, Boolean type, preserved metadata, repeated application, non-iOS no-op, and rejection without mutation of true/string conflicts.

Export fresh from the intended source, inspect the generated Xcode framework/library inventory for unexpected dependencies, then archive/sign/export. Verify the key is a Boolean false in both `Products/Applications/*.app/Info.plist` inside the archive and `Payload/*.app/Info.plist` inside the IPA, alongside signatures and device platform. Never patch signed artifacts in place. Archive-specific dependency, signature and source evidence lives beside each build in `BUILD.md` and verification files; no upload is implied.
