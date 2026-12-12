using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DumpsterDynasty.Editor
{
    /// <summary>One continuous normal-scene visit, followed by real save/scene reloads.
    /// Run in an isolated batch project with an explicit empty editor-preview directory.
    /// Model actions are the same actions used by the HUD; pointer/render acceptance stays manual.</summary>
    public static class CourtyardLoopSmoke
    {
        private const string Running = "RaccoonRow.CourtyardLoopSmoke";
        private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
        private static readonly int Left = CourtyardGrid.FromLegacyPlot(0);
        private static readonly int Middle = CourtyardGrid.FromLegacyPlot(1);
        private static readonly int Right = CourtyardGrid.FromLegacyPlot(2);
        private static int phase, reward, balance, snackCount, oldView;
        private static bool departure, returning;
        private static double phaseStart;
        private static Vector2 firstPosition;
        private static CourtyardSaveStore store;

        public static void Run()
        {
            try
            {
                var args = Environment.GetCommandLineArgs();
                int index = Array.IndexOf(args, "-rr-save-preview-directory");
                Require(Application.isBatchMode && Array.IndexOf(args, "-rr-save-preview") >= 0 &&
                    index >= 0 && index + 1 < args.Length && Path.IsPathRooted(args[index + 1]),
                    "Use an isolated batch project with -rr-save-preview and an explicit absolute preview directory.");
                string directory = args[index + 1];
                Require(!Directory.Exists(directory) || Directory.GetFileSystemEntries(directory).Length == 0,
                    "The test needs a new empty disposable directory; it never clears an existing profile.");
                SessionState.SetString(Running + ".Directory", directory);
                EditorApplication.delayCall += () => EditorApplication.delayCall += () =>
                {
                    EditorSceneManager.OpenScene(CourtyardSetup.ScenePath);
                    SessionState.SetBool(Running, true);
                    EditorApplication.isPlaying = true;
                };
            }
            catch (Exception error) { Debug.LogException(error); Finish(1); }
        }

        [InitializeOnLoadMethod]
        private static void Register()
        {
            if (!SessionState.GetBool(Running, false)) return;
            store = new CourtyardSaveStore(SessionState.GetString(Running + ".Directory", ""));
            phaseStart = EditorApplication.timeSinceStartup;
            EditorApplication.update += Verify;
        }

        private static void Verify()
        {
            if (!EditorApplication.isPlaying) return;
            try
            {
                Require(EditorApplication.timeSinceStartup - phaseStart < 55, "First-playable phase timed out: " + phase);
                var view = UnityEngine.Object.FindFirstObjectByType<CourtyardView>();
                if (view == null || view.Model == null) return;
                var model = view.Model;
                switch (phase)
                {
                    case 0:
                        Require(view.gameObject.scene.path == CourtyardSetup.ScenePath && Camera.main != null,
                            "Normal Courtyard entry scene was not loaded.");
                        Require(model.Scrap == CourtyardModel.SnackCost && model.CrewCount == 2 &&
                            model.StashPlot < 0 && model.CompletedTrips == 0 && model.SortPlot < 0,
                            "Fresh preview did not start from ordinary player state.");
                        Require(model.ResidentAt(1).Activity == CourtyardModel.Activity.Rest,
                            "Fresh entry lost its staggered sleeping resident.");
                        var texture = Resources.Load<Texture2D>("RaccoonRowProjectedScenery");
                        Require(texture != null && texture.width == 1280 && texture.height == 2048 && !texture.isReadable,
                            "Approved scenery Resources import changed dimensions/readability.");
                        Debug.Log($"RR_LOOP_TEXTURE {texture.width}x{texture.height} {texture.format} readable={texture.isReadable}");
                        Require(store.Load(out _) != null, "Scene Awake did not checkpoint the disposable profile.");
                        firstPosition = model.ResidentAt(0).Position;
                        Next("normal entry and registered non-readable scenery");
                        break;
                    case 1:
                        if (EditorApplication.timeSinceStartup - phaseStart < 1.5) return;
                        Require(Vector2.Distance(firstPosition, model.ResidentAt(0).Position) > 1,
                            "The awake resident did not move autonomously.");
                        Require(model.BeginPlacement() && !model.TryTargetPlot(-1), "Invalid placement was accepted.");
                        model.CancelPlacement();
                        Require(model.StashPlot < 0 && model.Scrap == CourtyardModel.SnackCost,
                            "Cancel changed the home or spent scrap.");
                        Require(model.BeginPlacement() && model.TryTargetPlot(Left) && model.Scrap == 0,
                            "Stash purchase did not complete once.");
                        Require(Flag(view, "AwaitingFirstSnack"), "Fresh placement did not expose the snack payoff cue.");
                        Next("autonomy, invalid/cancel and confirmed Stash");
                        break;
                    case 2:
                        if (model.SnacksTaken == 0 || !AnyActivity(model, CourtyardModel.Activity.EatCookie)) return;
                        Require(!Flag(view, "AwaitingFirstSnack") && Flag(view, "SuggestFirstScavenge"),
                            "Snack completion did not hand off to the first-trip cue.");
                        StartTrip(model);
                        Next("autonomous pickup/seated snack and first-trip cue");
                        break;
                    case 3:
                        ObserveGate(model);
                        if (model.CompletedTrips == 0) return;
                        Require(departure && returning && !model.GateOpen && model.Scrap == reward && model.Food == 1 &&
                            model.IsBottleCapUnread && model.CanUpgradeNest, "First haul/gate/discovery did not land once.");
                        Require(model.ReturnTrips == 1 && model.ReturnTripScrap == reward, "Live first return has no durable receipt.");
                        model.AcknowledgeReturn();
                        model.MarkBottleCapSeen();
                        Require(!model.IsBottleCapUnread && model.HasBottleCap, "Collection lost the find or retained New.");
                        Require(model.TryUpgradeNest() && !model.TryUpgradeNest() && model.NestCapacity == 3 &&
                            model.TryRecruit() && !model.TryRecruit() && model.CrewCount == 3 && model.Food == 0,
                            "Common first haul did not buy exactly one nook and Pip.");
                        Next("gate return, Collection and affordable Nest/Pip growth");
                        break;
                    case 4:
                        if (model.Recruit.Activity != CourtyardModel.Activity.Rest) return;
                        Require(model.Recruit.Position == CourtyardModel.NestSpot(2), "Pip missed the added sleeping nook.");
                        balance = model.Scrap;
                        StartTrip(model);
                        Next("Pip reaches the third nook; second ordinary trip");
                        break;
                    case 5:
                        ObserveGate(model);
                        if (model.CompletedTrips < 2) return;
                        Require(departure && returning && model.Scrap == balance + reward && model.Food == 0,
                            "Repeat trip changed the locked reward or repeated first-find food.");
                        balance = model.Scrap;
                        Require(model.BeginBuildSort() && !model.TryTargetPlot(Left) && model.Scrap == balance &&
                            model.TryTargetPlot(Middle) && model.Scrap == balance - CourtyardModel.SortCost,
                            "Optional Sort placement ignored occupancy or spent incorrectly.");
                        balance = model.Scrap;
                        Require(model.BeginMoveStash() && !model.TryTargetPlot(Middle), "Move accepted an occupied target.");
                        model.CancelPlacement();
                        Require(model.StashPlot == Left && model.Scrap == balance && model.BeginMoveStash() &&
                            model.TryTargetPlot(Right) && model.Scrap == balance, "Cancel/free relocation changed cost or failed.");
                        Require(model.ReturnTrips == 1 && model.ReturnTripScrap == reward, "Repeat live receipt lost its attribution.");
                        model.AcknowledgeReturn();
                        snackCount = model.SnacksTaken;
                        Next("optional Sort, blocked/cancel and free Stash relocation");
                        break;
                    case 6:
                        if (model.ItemsSorted == 0 || model.SnacksTaken <= snackCount) return;
                        Call(view, "SaveIfChanged");
                        var saved = store.Load(out bool backup);
                        Require(!backup && saved.stashPlot == Right && saved.sortPlot == Middle && saved.recruited,
                            "Scene Update did not persist the integrated home.");
                        StartTrip(model);
                        Call(view, "OnApplicationPause", true);
                        // Age only this explicit disposable profile, then exercise normal scene Awake/Restore.
                        var pending = model.Capture(DateTime.UtcNow.AddDays(-1).Ticks);
                        store.Write(pending);
                        balance = model.Scrap + 12 + reward;
                        Reload(view, "autonomous Sort/moved snack; saved pending trip aged 24 hours");
                        break;
                    case 7:
                        if (view.GetInstanceID() == oldView) return;
                        Require(model.CompletedTrips == 3 && model.Scrap == balance && model.ReturnAwayScrap == 12 &&
                            model.ReturnTripScrap == reward && model.ReturnTrips == 1 && model.HasReturnSummary &&
                            model.CrewCount == 3 && model.StashPlot == Right && model.SortPlot == Middle,
                            "Actual scene restore lost progress or miscredited the away trip.");
                        Require(!Flag(view, "AwaitingFirstSnack") && !Flag(view, "SuggestFirstScavenge") &&
                            (float)typeof(CourtyardView).GetField("recruitNoticeUntil", Private).GetValue(view) == 0f,
                            "Returning scene replayed first-visit cues.");
                        Call(view, "OnApplicationPause", true); Call(view, "OnApplicationPause", true);
                        Call(view, "OnApplicationPause", false); Call(view, "OnApplicationPause", false);
                        Require(model.Scrap == balance && model.CompletedTrips == 3, "Duplicate lifecycle callbacks repeated rewards.");
                        Reload(view, "24-hour return receipt and duplicate pause/resume callbacks");
                        break;
                    case 8:
                        if (view.GetInstanceID() == oldView) return;
                        Require(model.Scrap == balance && model.CompletedTrips == 3 && model.HasReturnSummary &&
                            model.ReturnTrips == 1, "Immediate relaunch repeated rewards or lost the receipt.");
                        model.AcknowledgeReturn();
                        Call(view, "SaveIfChanged"); Call(view, "OnApplicationQuit");
                        Reload(view, "durable receipt retained, then acknowledged and checkpointed");
                        break;
                    case 9:
                        if (view.GetInstanceID() == oldView) return;
                        Require(model.Scrap == balance && model.CompletedTrips == 3 && !model.HasReturnSummary &&
                            model.CrewCount == 3 && model.StashPlot == Right && model.SortPlot == Middle,
                            "Acknowledged receipt or integrated home regressed after reload.");
                        Debug.Log("RR_FIRST_PLAYABLE_PASS normal scene autonomy -> Stash/snack -> gate/find -> Nest/Pip -> Sort/move -> 24h restore -> receipt/relaunch; no duplicate rewards");
                        Finish(0);
                        break;
                }
            }
            catch (Exception error) { Debug.LogException(error); Finish(1); }
        }

        private static void StartTrip(CourtyardModel model)
        {
            Require(model.TryStartScavenge() && !model.TryStartScavenge(), "Dispatch did not start exactly once.");
            reward = model.Capture(DateTime.UtcNow.Ticks).tripScrap;
            Require(reward == 2 || reward == 4, "Preset trip reward changed.");
            departure = returning = false;
        }
        private static void ObserveGate(CourtyardModel model)
        {
            departure |= model.ScavengeStage == CourtyardModel.TripStage.Departing && model.GateOpen;
            returning |= model.ScavengeStage == CourtyardModel.TripStage.Returning && model.GateOpen;
        }
        private static bool AnyActivity(CourtyardModel model, CourtyardModel.Activity activity)
        {
            for (int i = 0; i < model.CrewCount; i++) if (model.ResidentAt(i).Activity == activity) return true;
            return false;
        }
        private static bool Flag(CourtyardView view, string name) =>
            (bool)typeof(CourtyardView).GetProperty(name, Private).GetValue(view);
        private static void Call(CourtyardView view, string name, params object[] args) =>
            typeof(CourtyardView).GetMethod(name, Private).Invoke(view, args);
        private static void Next(string message)
        {
            Debug.Log("RR_LOOP_STEP_PASS " + phase + " " + message);
            phase++; phaseStart = EditorApplication.timeSinceStartup;
        }
        private static void Reload(CourtyardView view, string message)
        {
            oldView = view.GetInstanceID(); Next(message);
            EditorSceneManager.LoadSceneInPlayMode(CourtyardSetup.ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
        }
        private static void Require(bool condition, string message) { if (!condition) throw new Exception(message); }
        private static void Finish(int result)
        {
            SessionState.EraseBool(Running); SessionState.EraseString(Running + ".Directory");
            EditorApplication.update -= Verify;
            EditorApplication.Exit(result);
        }
    }
}
