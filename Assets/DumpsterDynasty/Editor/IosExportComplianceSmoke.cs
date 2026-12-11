#if UNITY_IOS
using System;
using System.IO;
using UnityEditor;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DumpsterDynasty.Editor
{
    public static class IosExportComplianceSmoke
    {
        public static void Run()
        {
            string directory = Path.Combine(Path.GetTempPath(), "rr-ios-plist-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                string path = Path.Combine(directory, "Info.plist");
                var plist = new PlistDocument();
                plist.root.SetString("CFBundleIdentifier", "com.johnchang.raccoonrow");
                plist.root.SetString("CFBundleVersion", "fixture");
                plist.WriteToFile(path);
                string original = File.ReadAllText(path);
                IosExportCompliance.OnPostprocessBuild(BuildTarget.Android, directory);
                Require(File.ReadAllText(path) == original, "Non-iOS export changed.");
                IosExportCompliance.OnPostprocessBuild(BuildTarget.iOS, directory);
                plist.ReadFromFile(path);
                Require(plist.root.values[IosExportCompliance.Key] is PlistElementBoolean flag && !flag.value,
                    "Declaration must be a Boolean false.");
                Require(plist.root["CFBundleIdentifier"].AsString() == "com.johnchang.raccoonrow" &&
                    plist.root["CFBundleVersion"].AsString() == "fixture", "Unrelated metadata changed.");
                string first = File.ReadAllText(path);
                IosExportCompliance.OnPostprocessBuild(BuildTarget.iOS, directory);
                Require(File.ReadAllText(path) == first, "Repeated export is not idempotent.");
                plist.root.SetBoolean(IosExportCompliance.Key, true);
                plist.WriteToFile(path);
                AssertConflict(directory, path);
                plist.root.SetString(IosExportCompliance.Key, "false");
                plist.WriteToFile(path);
                AssertConflict(directory, path);
                Debug.Log("RR_IOS_EXPORT_COMPLIANCE_PASS Boolean false, metadata preservation, iOS-only, idempotency and conflicting declarations");
            }
            finally { Directory.Delete(directory, true); }
        }

        private static void AssertConflict(string directory, string path)
        {
            string before = File.ReadAllText(path);
            bool rejected = false;
            try { IosExportCompliance.OnPostprocessBuild(BuildTarget.iOS, directory); }
            catch (InvalidOperationException) { rejected = true; }
            Require(rejected && File.ReadAllText(path) == before, "Conflicting declaration was overwritten.");
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }
    }
}
#endif
