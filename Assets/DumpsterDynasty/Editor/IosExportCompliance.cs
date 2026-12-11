#if UNITY_IOS
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace DumpsterDynasty.Editor
{
    // Re-audit dependencies and crypto features before changing this declaration.
    // Evidence and release checks: Docs/IosExportCompliance.md.
    public static class IosExportCompliance
    {
        internal const string Key = "ITSAppUsesNonExemptEncryption";

        [PostProcessBuild(1000)]
        public static void OnPostprocessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string plistPath = Path.Combine(path, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            // Do not silently override a later explicit declaration or malformed value.
            if (plist.root.values.TryGetValue(Key, out var existing) &&
                (!(existing is PlistElementBoolean value) || value.value))
                throw new InvalidOperationException("Conflicting iOS encryption declaration; review Docs/IosExportCompliance.md.");
            plist.root.SetBoolean(Key, false);
            plist.WriteToFile(plistPath);
        }
    }
}
#endif
