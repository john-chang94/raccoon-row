using System;
using System.IO;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// File fixtures and the normal Courtyard Awake/retry/lifecycle path. Never use a player profile.
public static class SaveContinuitySmoke
{
    const string Running = "RaccoonRow.SaveContinuitySmoke";
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static string root, originalFuture;
    static double started;
    static void Require(bool value, string message) { if (!value) throw new Exception(message); }
    static string Primary(string folder) => Path.Combine(folder, "courtyard.json");
    static string Legacy(int version, long ticks) => "{\"version\":" + version + ",\"savedUtcTicks\":" + ticks +
        ",\"scrap\":7,\"food\":0,\"stashPlot\":" + (version == 1 ? 0 : 8) +
        ",\"sortPlot\":" + (version == 1 ? 1 : 11) +
        ",\"stashFlipped\":true,\"sortFlipped\":true,\"nestUpgraded\":true,\"recruited\":true,\"trips\":2," +
        "\"tripScrap\":4,\"tripSeconds\":12,\"tripResident\":0}";
    static string Future(long ticks) => "{\"version\":3,\"savedUtcTicks\":" + ticks + ",\"futureProgress\":\"preserve me\"}";
    static object Call(CourtyardView view, string name, params object[] args) => typeof(CourtyardView).GetMethod(name, Private).Invoke(view, args);
    static T Field<T>(CourtyardView view, string name) => (T)typeof(CourtyardView).GetField(name, Private).GetValue(view);
    static string Case(string name) { string path = Path.Combine(root, name); Directory.CreateDirectory(path); return path; }

    public static void Run()
    {
        try
        {
            var args = Environment.GetCommandLineArgs(); int index = Array.IndexOf(args, "-rr-save-preview-directory");
            Require(Application.isBatchMode && Array.IndexOf(args, "-rr-save-preview") >= 0 && index >= 0 && index + 1 < args.Length,
                "Use an isolated batch project with an explicit fresh preview profile.");
            root = args[index + 1]; Require(Path.IsPathRooted(root), "Profile must be absolute.");
            Require(!Directory.Exists(root) || Directory.GetFileSystemEntries(root).Length == 0, "Never reuse a nonempty profile.");
            Directory.CreateDirectory(root);
            VerifyFiles();
            originalFuture = Future(DateTime.UtcNow.Ticks); File.WriteAllText(Primary(root), originalFuture);
            SessionState.SetString(Running + ".Root", root);
            EditorApplication.delayCall += () => {
                EditorSceneManager.OpenScene("Assets/DumpsterDynasty/Scenes/Courtyard.unity");
                SessionState.SetBool(Running, true); EditorApplication.isPlaying = true;
            };
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    [InitializeOnLoadMethod] static void Register()
    {
        if (!SessionState.GetBool(Running, false)) return;
        root = SessionState.GetString(Running + ".Root", ""); originalFuture = File.ReadAllText(Primary(root));
        started = EditorApplication.timeSinceStartup; EditorApplication.update += VerifyScene;
    }
    static void VerifyScene()
    {
        if (!EditorApplication.isPlaying) return;
        var view = UnityEngine.Object.FindFirstObjectByType<CourtyardView>(); if (view?.Model == null) return;
        if (EditorApplication.timeSinceStartup - started < 1) return;
        EditorApplication.update -= VerifyScene; SessionState.EraseBool(Running);
        try
        {
            Require(Field<CourtyardSaveStore.LoadStatus>(view, "saveLoadStatus") == CourtyardSaveStore.LoadStatus.NewerVersion,
                "Awake did not expose protected load state.");
            var position = view.Model.ResidentAt(0).Position;
            Call(view, "Update"); Call(view, "OnApplicationPause", true); Call(view, "OnApplicationPause", false); Call(view, "OnApplicationQuit");
            Require(view.Model.ResidentAt(0).Position == position && File.ReadAllText(Primary(root)) == originalFuture,
                "Blocked entry simulated or wrote a new courtyard.");
            Require(!(bool)Call(view, "TryLoadSavedCourtyard") && File.ReadAllText(Primary(root)) == originalFuture,
                "Retry overwrote a still-incompatible save.");
            File.WriteAllText(Primary(root), Legacy(2, DateTime.UtcNow.Ticks));
            Require((bool)Call(view, "TryLoadSavedCourtyard"), "Retry could not load a readable save.");
            Require(view.Model.CrewCount == 3 && view.Model.StashPlot == 8 && view.Model.SortPlot == 11 &&
                view.Model.OutfitAt(2).style == "legacy-purple" && view.Model.StashFlipped && view.Model.SortFlipped,
                "Retry lost saved identity/layout/facing.");
            var store = new CourtyardSaveStore(root); var saved = store.Load().Snapshot;
            Require(saved.outfitVersion == 1 && saved.tripScrap == 4 && saved.tripResident == 2, "Retry failed to checkpoint migrated pending trip.");
            Call(view, "OnApplicationPause", true);
            typeof(CourtyardView).GetField("pausedUtc", Private).SetValue(view, DateTime.UtcNow.AddSeconds(-30).Ticks);
            Call(view, "OnApplicationPause", false); Call(view, "OnApplicationPause", false);
            Require(view.Model.Scrap == 11 && view.Model.CompletedTrips == 3 && view.Model.ReturnTripScrap == 4,
                "Retry/resume lost or duplicated the locked haul.");
            Call(view, "OnApplicationQuit"); saved = store.Load().Snapshot;
            Require(saved.scrap == 11 && saved.returnTrips == 1 && saved.tripScrap == 0, "Settlement not durable.");
            Debug.Log("RR_SAVE_CONTINUITY_PASS file protection, future schemas, legacy forward migration, backup recovery, scene Awake/retry, frozen blocked entry and one-time lifecycle settlement");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    static void VerifyFiles()
    {
        long ticks = DateTime.UtcNow.Ticks;
        var fresh = new CourtyardModel().Capture(ticks);
        string directory = Case("empty"); var store = new CourtyardSaveStore(directory);
        Require(store.Load().Status == CourtyardSaveStore.LoadStatus.Empty, "Missing files were not a new visit.");
        store.Write(fresh); Require(store.Load().Status == CourtyardSaveStore.LoadStatus.Primary, "Fresh visit cannot save.");

        foreach (string scenario in new[] { "future-primary", "future-backup", "future-outfit", "both-corrupt", "truncated-only", "oversized", "unavailable" })
        {
            directory = Case(scenario); string path = Primary(directory);
            if (scenario == "future-primary") { File.WriteAllText(path, Future(ticks)); File.WriteAllText(path + ".bak", Legacy(2, ticks)); }
            if (scenario == "future-backup") { File.WriteAllText(path, Legacy(2, ticks)); File.WriteAllText(path + ".bak", Future(ticks)); }
            if (scenario == "future-outfit") File.WriteAllText(path, JsonUtility.ToJson(fresh).Replace("\"outfitVersion\":1", "\"outfitVersion\":2"));
            if (scenario == "both-corrupt") { File.WriteAllText(path, "{broken"); File.WriteAllText(path + ".bak", "{broken backup"); }
            if (scenario == "truncated-only") File.WriteAllText(path, "{\"version\":2,");
            if (scenario == "oversized") File.WriteAllText(path, new string('x', 4097));
            if (scenario == "unavailable") Directory.CreateDirectory(path);
            File.WriteAllText(path + ".tmp", "interrupted write is not a load candidate");
            string before = File.Exists(path) ? File.ReadAllText(path) : null;
            string backup = File.Exists(path + ".bak") ? File.ReadAllText(path + ".bak") : null;
            string temp = File.ReadAllText(path + ".tmp");
            // Write protection must hold even without a prior Load call.
            store = new CourtyardSaveStore(directory); bool rejected = false;
            try { store.Write(fresh); } catch (IOException) { rejected = true; }
            Require(rejected && !store.Load().CanContinue, "Unsafe write accepted: " + scenario);
            Require((before == null ? Directory.Exists(path) : File.ReadAllText(path) == before) &&
                (backup == null ? !File.Exists(path + ".bak") : File.ReadAllText(path + ".bak") == backup) &&
                File.ReadAllText(path + ".tmp") == temp, "Protected bytes changed: " + scenario);
            Require(store.Load().Status == (scenario.StartsWith("future") ? CourtyardSaveStore.LoadStatus.NewerVersion : CourtyardSaveStore.LoadStatus.Unreadable),
                "Wrong player-facing recovery state: " + scenario);
            Debug.Log("RR_SAVE_PROTECTED " + scenario);
        }
        foreach (int version in new[] { 1, 2 })
        {
            directory = Case("legacy-v" + version); string path = Primary(directory); File.WriteAllText(path, Legacy(version, ticks));
            store = new CourtyardSaveStore(directory);
            var yard = CourtyardModel.Restore(store.Load().Snapshot, ticks, () => throw new Exception("Rerolled legacy reward"));
            Require(yard.StashPlot == 8 && yard.SortPlot == 11 && yard.CrewCount == 3 && yard.OutfitAt(2).style == "legacy-purple" &&
                yard.TravelSlot == 1 && yard.StashFlipped && yard.SortFlipped, "Legacy migration changed layout/identity/traveler.");
            yard.ApplyAwayProgress(12); store.Write(yard.Capture(ticks));
            var loaded = store.Load().Snapshot; var replay = CourtyardModel.Restore(loaded, ticks);
            Require(replay.Scrap == 11 && replay.CompletedTrips == 3 && replay.ReturnTripScrap == 4 && loaded.outfitVersion == 1,
                "Legacy locked reward/receipt not durable.");
            Require(replay.TrySetOutfit(2, CourtyardOutfits.Shared, "", ""), "Bare outfit fixture failed");
            store.Write(replay.Capture(ticks));
            File.WriteAllText(path, "{corrupt primary");
            var result = store.Load(); Require(result.Status == CourtyardSaveStore.LoadStatus.Backup && result.Snapshot.outfits[2].style == "legacy-purple",
                "Corrupt primary did not recover previous valid state.");
            string priorBackup = File.ReadAllText(path + ".bak"); store.Write(result.Snapshot);
            Require(store.Load().Status == CourtyardSaveStore.LoadStatus.Primary && File.ReadAllText(path + ".bak") == priorBackup,
                "Repair damaged valid backup.");
            File.WriteAllText(path + ".tmp", "{incomplete");
            Require(store.Load().Status == CourtyardSaveStore.LoadStatus.Primary, "Temp replaced primary.");
            Debug.Log("RR_SAVE_FORWARD v" + version + " placements=8,11; mirrored; old-purple; locked4; receipt once; backup preserved");
        }
    }
}
