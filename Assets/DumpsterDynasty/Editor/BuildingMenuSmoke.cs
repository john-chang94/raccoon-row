using System;
using System.IO;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildingMenuSmoke
{
    private const string Running = "RaccoonRow.BuildingMenuSmoke";
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static CourtyardView view;
    private static int savedStash, savedSort, savedScrap, oldInstance;
    private static double deadline;
    private static Type View => typeof(CourtyardView);
    private static object Call(string name, params object[] args) => View.GetMethod(name, Private).Invoke(view, args);
    private static T Field<T>(string name) => (T)View.GetField(name, Private).GetValue(view);
    private static object Selection(string name) => Enum.Parse(View.GetNestedType("BuildingSelection", BindingFlags.NonPublic), name);
    private static void Select(string name) => Call("SelectBuilding", Selection(name));
    private static string Selected => Field<object>("selectedBuilding").ToString();
    private static void Require(bool test, string message) { if (!test) throw new Exception(message); }
    private static void Pointer(int id, Vector2 p, TouchPhase phase) => Call("ProcessBuildingPointer", id, p, phase);

    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Use an isolated batch project.");
        EditorApplication.delayCall += () =>
        {
            EditorSceneManager.OpenScene("Assets/DumpsterDynasty/Scenes/Courtyard.unity");
            SessionState.SetBool(Running, true);
            EditorApplication.isPlaying = true;
        };
    }
    [InitializeOnLoadMethod]
    private static void Register()
    {
        if (SessionState.GetBool(Running, false)) EditorApplication.update += Verify;
    }
    private static int Target(CourtyardModel yard, int from = 0)
    {
        for (int i = from; i < CourtyardGrid.AnchorCount; i++) if (yard.CanTargetPlot(i)) return i;
        throw new Exception("No clear target for the fixture.");
    }
    private static void Verify()
    {
        if (!EditorApplication.isPlaying) return;
        view = UnityEngine.Object.FindFirstObjectByType<CourtyardView>();
        if (view?.Model == null) return;
        EditorApplication.update -= Verify;
        SessionState.EraseBool(Running);
        try
        {
            long now = DateTime.UtcNow.Ticks;
            var empty = new CourtyardModel();
            Require(!empty.BeginMoveSort(), "Missing furniture accepted a move.");
            Select("Sort"); Require(Selected == "None", "Absent building could be selected.");
            Select("Nest");
            Require(!(bool)Call("UpgradeSelectedBuilding"), "Nest upgraded before the existing progression gate.");
            Select("None");
            var snapshot = empty.Capture(now);
            snapshot.scrap = 12; snapshot.trips = 2; snapshot.nestUpgraded = true; snapshot.recruited = true;
            var yard = CourtyardModel.Restore(snapshot, now);
            Require(yard.BeginPlacement() && yard.TryTargetPlot(Target(yard)), "Stash fixture failed.");
            Require(yard.BeginBuildSort() && yard.TryTargetPlot(Target(yard)), "Sort fixture failed.");
            // Previously saved facing remains compatible, without an active flip action.
            snapshot = yard.Capture(now); snapshot.stashFlipped = snapshot.sortFlipped = true;
            yard = CourtyardModel.Restore(snapshot, now);
            View.GetProperty("Model").SetValue(view, yard);
            int money = yard.Scrap, stash = yard.StashPlot, sort = yard.SortPlot;
            var nav = yard.Navigation;
            var route = new float[yard.CrewCount];
            for (int i = 0; i < route.Length; i++) route[i] = nav.Route(yard.ResidentAt(i).Position, CourtyardNavigation.GateMouth, out _);

            Select("Stash");
            Require(Selected == "Stash" && !yard.IsPlacing && !Field<bool>("buildOpen"), "Selection began moving or left the catalog open.");
            Require(!(bool)Call("UpgradeSelectedBuilding"), "Stash placeholder changed progress.");
            Select("Sort"); Require(!(bool)Call("UpgradeSelectedBuilding"), "Sort placeholder changed progress.");
            Require(yard.Scrap == money && yard.StashPlot == stash && yard.SortPlot == sort && ReferenceEquals(nav, yard.Navigation),
                "Placeholder changed economy, placement or navigation layout.");
            for (int i = 0; i < route.Length; i++) Require(route[i] == yard.Navigation.Route(yard.ResidentAt(i).Position,
                CourtyardNavigation.GateMouth, out _), "Menu changed a shortest gate route.");
            VerifyArt(stash, sort);

            Select("Nest");
            Require(!(bool)Call("BeginSelectedMove") && !(bool)Call("UpgradeSelectedBuilding"), "Fixed/fully upgraded Nest accepted an unsupported action.");
            Select("None");
            Vector2 tap = (Vector2)Call("BuildingAnchor", Selection("Stash")) - new Vector2(0, 20);
            Require(Call("BuildingAtPointer", tap).ToString() == "Stash", "Stash hit target missed its visible body.");
            Pointer(7, tap, TouchPhase.Began); Pointer(8, tap, TouchPhase.Ended);
            Require(Selected == "None" && Field<bool>("buildingPointerActive"), "Second pointer stole selection.");
            Pointer(7, tap, TouchPhase.Ended); Require(Selected == "Stash", "Touch tap failed to select.");
            Vector2 blank = new Vector2(180, 480);
            Require(Call("BuildingAtPointer", blank).ToString() == "None", "Fixture blank ground occupied.");
            Pointer(7, blank, TouchPhase.Began); Pointer(7, blank + new Vector2(30, 0), TouchPhase.Moved);
            Pointer(7, blank, TouchPhase.Ended); Require(Selected == "Stash", "Drag was treated as deselection tap.");
            Pointer(7, blank, TouchPhase.Began); Pointer(7, blank, TouchPhase.Canceled);
            Require(Selected == "Stash" && !Field<bool>("buildingPointerActive"), "Canceled selection changed the menu.");
            Pointer(-1, blank, TouchPhase.Began); Pointer(-1, blank, TouchPhase.Ended);
            Require(Selected == "None", "Empty-ground tap did not exit selection.");
            VerifyOutsideTaps(yard);
            VerifyNestUpgrade(now, yard);


            foreach (string building in new[] { "Stash", "Sort" })
            {
                Select(building);
                Require((bool)Call("BeginSelectedMove"), "Selected move failed.");
                int original = building == "Stash" ? yard.StashPlot : yard.SortPlot;
                Require(Field<int>("selectedAnchor") == original && Field<bool>("placementPreviewActive"), "Move lacked immediate original-facing preview.");
                Pointer(22, new Vector2(180, 80), TouchPhase.Began);
                Pointer(22, new Vector2(180, 80), TouchPhase.Ended);
                Require(yard.IsPlacing && Selected == building, "Outside dismissal interrupted active placement.");
                int target = Target(yard);
                Vector2 point = CourtyardProjection.ToScreen(CourtyardModel.PlotCenter(target));
                Call("ProcessPlacementPointer", 3, point, TouchPhase.Began);
                Call("ProcessPlacementPointer", 3, point, TouchPhase.Ended);
                Call("CancelBuildingPlacement");
                Require((building == "Stash" ? yard.StashPlot : yard.SortPlot) == original && Selected == building && yard.Scrap == money,
                    "Move cancel lost original placement, balance or selection.");
                Require((bool)Call("BeginSelectedMove"), "Move after cancel failed.");
                Vector2 blocked = CourtyardProjection.ToScreen(CourtyardNavigation.Nest.center);
                Call("ProcessPlacementPointer", 3, blocked, TouchPhase.Began);
                Call("ProcessPlacementPointer", 3, blocked, TouchPhase.Ended);
                Require(!(bool)Call("ConfirmBuildingPlacement") && yard.Scrap == money, "Invalid move confirmed.");
                target = Target(yard); point = CourtyardProjection.ToScreen(CourtyardModel.PlotCenter(target));
                Call("ProcessPlacementPointer", 3, point, TouchPhase.Began);
                Call("ProcessPlacementPointer", 3, point, TouchPhase.Ended);
                Require((bool)Call("ConfirmBuildingPlacement"), "Valid explicit move failed.");
                Require((building == "Stash" ? yard.StashFlipped : yard.SortFlipped) &&
                    (building == "Stash" ? yard.StashPlot : yard.SortPlot) == target && Selected == building && yard.Scrap == money,
                    "Move lost orientation, charged or failed to restore the selected menu.");
            }
            snapshot = yard.Capture(now);
            string json = JsonUtility.ToJson(snapshot);
            var roundTrip = CourtyardModel.Restore(JsonUtility.FromJson<CourtyardSnapshot>(json), now);
            Require(roundTrip.StashFlipped && roundTrip.SortFlipped && roundTrip.StashPlot == yard.StashPlot && roundTrip.SortPlot == yard.SortPlot,
                "Saved facing did not survive serialization.");
            string legacy = json.Replace("\"stashFlipped\":true,", "").Replace("\"sortFlipped\":true,", "");
            var old = CourtyardModel.Restore(JsonUtility.FromJson<CourtyardSnapshot>(legacy), now);
            Require(!old.StashFlipped && !old.SortFlipped && old.StashPlot == yard.StashPlot && old.SortPlot == yard.SortPlot,
                "Old v2 save lost placement or changed facing.");
            var oldV1 = new CourtyardSnapshot { version = 1, savedUtcTicks = now, scrap = 0, stashPlot = 1 };
            old = CourtyardModel.Restore(oldV1, now);
            Require(old.StashPlot == CourtyardGrid.FromLegacyPlot(1) && !old.StashFlipped, "Legacy v1 migration changed.");
            int sortedBefore = yard.ItemsSorted;
            for (int i = 0; i < 5000 && yard.ItemsSorted == sortedBefore; i++) yard.Tick(.1f);
            Require(yard.ItemsSorted > sortedBefore && yard.SnacksTaken > 0, "Flipped/moved furniture stopped resident interactions.");
            Debug.Log("RR_BUILDING_MENU_PASS exclusive outside dismissal, safe-area/HUD taps, pointer ownership, disabled upgrade placeholders, real Nest growth, free move confirm/cancel, unchanged routes, legacy saves and working interactions");
            Require(Field<CourtyardSaveStore>("saveStore") != null, "Run with an isolated -rr-save-preview-directory for scene reload.");
            Call("Checkpoint", DateTime.UtcNow.Ticks);
            savedStash = yard.StashPlot; savedSort = yard.SortPlot; savedScrap = yard.Scrap;
            oldInstance = view.GetInstanceID(); deadline = EditorApplication.timeSinceStartup + 20;
            UnityEngine.SceneManagement.SceneManager.LoadScene("Courtyard");
            EditorApplication.update += VerifyReload;
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    private static void VerifyOutsideTaps(CourtyardModel yard)
    {
        Vector2 resident = CourtyardProjection.ToScreen(yard.ResidentAt(0).Position) - new Vector2(0, 20);
        Vector2 other = (Vector2)Call("BuildingAnchor", Selection("Sort"));
        Vector2[] points = { new Vector2(100, 30), new Vector2(320, 145), new Vector2(180, 520),
            new Vector2(8, 590), new Vector2(350, 590), new Vector2(180, 635), resident, other,
            new Vector2(-8, 300), new Vector2(180, -15), new Vector2(180, 660) };
        int money = yard.Scrap, revision = yard.ProgressRevision;
        foreach (int pointer in new[] { -1, 7 })
        foreach (Vector2 point in points)
        {
            Select("Stash");
            Pointer(pointer, point, TouchPhase.Began);
            Require(Field<bool>("buildingPointerActive") && Selected == "Stash", "Outside tap was not captured.");
            Pointer(pointer, point, TouchPhase.Ended);
            Require(Selected == "None" && !yard.IsPlacing && yard.ScavengeStage == CourtyardModel.TripStage.None &&
                !Field<bool>("buildOpen") && !Field<bool>("collectionOpen") && yard.Scrap == money && yard.ProgressRevision == revision,
                "Outside tap selected/activated something underneath.");
        }
        Select("Stash");
        Pointer(7, new Vector2(260, 590), TouchPhase.Began); Pointer(7, new Vector2(260, 590), TouchPhase.Ended);
        Require(Selected == "Stash" && !Field<bool>("buildingPointerActive"), "Inside menu tap dismissed it.");
        foreach (var layout in new[] { (new Vector2(1080, 2340), new Rect(0, 90, 1080, 2160)),
            (new Vector2(1170, 2532), new Rect(0, 102, 1170, 2290)), (new Vector2(640, 1136), new Rect(0, 0, 640, 1136)) })
        {
            Vector2 point = CourtyardView.ResidentCanvasPoint(new Vector2(layout.Item1.x / 2, layout.Item1.y - 2), layout.Item1, layout.Item2);
            Select("Stash"); Pointer(7, point, TouchPhase.Began); Pointer(7, point, TouchPhase.Ended);
            Require(Selected == "None", "Safe-area edge tap did not dismiss.");
        }
        Debug.Log("RR_OUTSIDE_TAP_PASS HUD, other building, resident, canvas margins and three safe-area layouts; no activation underneath");
    }

    private static void VerifyNestUpgrade(long now, CourtyardModel previous)
    {
        var data = new CourtyardModel().Capture(now); data.trips = 1; data.scrap = CourtyardModel.NestUpgradeCost; data.food = 1;
        var nest = CourtyardModel.Restore(data, now);
        View.GetProperty("Model").SetValue(view, nest); Select("Nest");
        Require((bool)Call("UpgradeSelectedBuilding") && nest.IsNestUpgraded && nest.NestCapacity == 3 && nest.Scrap == 0,
            "Existing Nest upgrade failed or charged incorrectly.");
        Require(!(bool)Call("UpgradeSelectedBuilding") && nest.TryRecruit() && nest.CrewCount == 3,
            "Nest repeated its upgrade or lost recruitment.");
        var restored = CourtyardModel.Restore(nest.Capture(now), now);
        Require(restored.IsNestUpgraded && restored.CrewCount == 3 && restored.Scrap == 0, "Nest growth did not persist.");
        View.GetProperty("Model").SetValue(view, previous); Select("None");
    }

    private static void VerifyArt(int stash, int sort)
    {
        Vector2 center = CourtyardModel.PlotCenter(stash), anchor = CourtyardProjection.ToScreen(center);
        Vector2 original = CourtyardView.CookieTrayPosition(center), flipped = CourtyardView.CookieTrayPosition(center, true);
        Require(Mathf.Abs(original.x + flipped.x - 2 * anchor.x) < .001f && original.y == flipped.y, "Cookie contact did not mirror with the crate.");
        var layers = CourtyardAttachments.Load();
        Rect host = new Rect(anchor.x - 64, anchor.y - 80, 128, 128);
        Require(layers.TryPlace(CourtyardAttachments.Plaque, "stash", host, false, out var a) &&
            layers.TryPlace(CourtyardAttachments.Plaque, "stash", host, true, out var b) &&
            Mathf.Abs(a.rect.center.x + b.rect.center.x - 2 * anchor.x) < .001f && a.rect.y == b.rect.y && b.flip,
            "Asymmetric plaque did not mirror around its building anchor.");
        center = CourtyardModel.PlotCenter(sort); anchor = CourtyardProjection.ToScreen(center);
        foreach (float age in new[] { 0f, .39f, .8f, 1.27f, 1.5f })
        {
            CourtyardView.EvaluateProjectedSortingPose(center, 0, age, out original, out bool held);
            CourtyardView.EvaluateProjectedSortingPose(center, 0, age, out flipped, out bool heldFlip, true);
            Vector2 stance = CourtyardProjection.ToScreen(CourtyardModel.SortApproach(sort)) / CourtyardProjection.ActorScale;
            Vector2 paw = CourtyardView.EvaluateSortingArm(stance, flipped / CourtyardProjection.ActorScale, age, heldFlip, out Vector2 shoulder, out _, true);
            Require(held == heldFlip && Vector2.Distance(paw, shoulder) < 16 && (!heldFlip || Vector2.Distance(paw * CourtyardProjection.ActorScale, flipped) < .001f),
                "Mirrored station lost its reachable near-edge contact or transfer timing.");
        }
        Debug.Log("RR_BUILDING_ART_PASS mirrored plaque, cookie contact and sorting prop at all interaction phases");
    }
    private static void VerifyReload()
    {
        var fresh = UnityEngine.Object.FindFirstObjectByType<CourtyardView>();
        if (fresh == null || fresh.GetInstanceID() == oldInstance)
        {
            if (EditorApplication.timeSinceStartup > deadline) { Debug.LogError("Reload timed out."); EditorApplication.Exit(1); }
            return;
        }
        EditorApplication.update -= VerifyReload;
        try
        {
            view = fresh;
            Require(view.Model.StashFlipped && view.Model.SortFlipped && view.Model.StashPlot == savedStash &&
                view.Model.SortPlot == savedSort && view.Model.Scrap == savedScrap && Selected == "None" && !view.Model.IsPlacing,
                "Actual scene reload lost orientation, placement or balance, or persisted the transient menu.");
            Debug.Log("RR_BUILDING_RELOAD_PASS actual Courtyard Awake restored both flipped/moved buildings and balance; transient menus cleared");
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
