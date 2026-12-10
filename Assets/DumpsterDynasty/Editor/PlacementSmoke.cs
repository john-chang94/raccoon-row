using System;
using System.IO;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Integration fixtures run in the saved Courtyard scene, in an isolated batch project.
public static class PlacementSmoke
{
    private const string Running = "RaccoonRow.PlacementSmoke";
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private static CourtyardView view;
    private static int reloadPlot, reloadScrap, previousInstance;
    private static double reloadDeadline;
    private static Type Type => typeof(CourtyardView);
    private static object Call(string name, params object[] args) => Type.GetMethod(name, Private).Invoke(view, args);
    private static T Field<T>(string name) => (T)Type.GetField(name, Private).GetValue(view);
    private static bool Valid => (bool)Type.GetProperty("PlacementIsValid", Private).GetValue(view);
    private static void Require(bool condition, string message) { if (!condition) throw new Exception(message); }
    private static void Pointer(int id, Vector2 p, TouchPhase phase) => Call("ProcessPlacementPointer", id, p, phase);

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

    private static void Verify()
    {
        if (!EditorApplication.isPlaying) return;
        view = UnityEngine.Object.FindFirstObjectByType<CourtyardView>();
        if (view?.Model == null) return;
        EditorApplication.update -= Verify;
        SessionState.EraseBool(Running);
        try
        {
            VerifyLayouts();
            var yard = view.Model;
            int balance = yard.Scrap;
            Require(yard.BeginPlacement(), "Purchase did not start.");
            Call("BeginPlacementPreview");
            Require(Field<bool>("placementPreviewActive") && Valid && Field<Texture2D>("projectedFurnishings") != null,
                "Selection did not immediately prepare the selected sprite and valid footprint.");
            Call("EnsurePlacementGrid", -1, -1);
            Texture2D grid = Field<Texture2D>("placementGridTexture");
            foreach (Vector2 ground in new[] { new Vector2(180, 480), new Vector2(320, 420), new Vector2(45, 420) })
                Require(grid.GetPixel((int)ground.x * 2, 1007 - (int)ground.y * 2).a > 0, "A visible ground region has no grid.");
            int initial = Field<int>("selectedAnchor");
            Pointer(12, new Vector2(180, 590), TouchPhase.Began);
            Require(!Field<bool>("placementDragging") && Field<int>("selectedAnchor") == initial, "HUD stole the ghost.");
            Vector2 start = CourtyardProjection.ToScreen(CourtyardModel.PlotCenter(initial));
            Pointer(12, start, TouchPhase.Began);
            int extended = FindExtended(yard);
            Vector2 target = CourtyardProjection.ToScreen(CourtyardModel.PlotCenter(extended));
            Pointer(12, target, TouchPhase.Moved);
            Require(Valid && Field<int>("selectedAnchor") == extended && yard.StashPlot < 0 && yard.Scrap == balance,
                "Valid drag teleported, charged, or confirmed before Place.");
            Pointer(13, start, TouchPhase.Ended);
            Require(Field<bool>("placementDragging") && Field<int>("selectedAnchor") == extended, "Second finger stole the drag.");
            Vector2[] invalid =
            {
                CourtyardProjection.ToScreen(CourtyardNavigation.GateExit),
                CourtyardProjection.ToScreen(new Vector2(-5, 450)),
                CourtyardProjection.ToScreen(CourtyardNavigation.Nest.center),
                new Vector2(8, 480), new Vector2(350, 450), new Vector2(180, 499), new Vector2(180, 590)
            };
            foreach (Vector2 point in invalid)
            {
                Pointer(12, point, TouchPhase.Moved);
                Require(!Valid && Field<Vector2Int>("previewCell") == CourtyardProjection.PickCell(point, CourtyardGrid.Building.Stash),
                    "Invalid ghost disappeared or snapped to valid ground at " + point);
                Require(!yard.TryTargetPlot(Field<int>("selectedAnchor")) && yard.Scrap == balance && yard.StashPlot < 0,
                    "Invalid confirmation changed progress.");
            }
            Pointer(12, target, TouchPhase.Ended);
            Require(Valid && !Field<bool>("placementDragging") && yard.StashPlot < 0, "Release did not retain an unconfirmed ghost.");
            yard.CancelPlacement(); Call("EndPlacementPreview");
            Require(yard.Scrap == balance && yard.StashPlot < 0 && !Field<bool>("placementPreviewActive"), "Cancel changed progress.");
            Require(yard.BeginPlacement(), "Reopening placement failed."); Call("BeginPlacementPreview");
            Pointer(-1, target, TouchPhase.Began); Pointer(-1, target, TouchPhase.Ended);
            Require(Valid, "Expected a valid unconfirmed candidate.");
            var resident = yard.ResidentAt(0);
            Vector2 previousPosition = resident.Position;
            typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(resident, CourtyardModel.PlotCenter(extended));
            Require(!Valid && !yard.TryTargetPlot(extended) && yard.Scrap == balance,
                "Confirmation reused stale validity after a resident entered the footprint.");
            typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(resident, previousPosition);
            Require(Valid && yard.TryTargetPlot(Field<int>("selectedAnchor")) && yard.Scrap == balance - CourtyardModel.SnackCost,
                "Explicit confirmation failed or charged incorrectly.");
            Require(yard.BeginMoveStash(), "Move failed."); Call("BeginPlacementPreview");
            Require(Field<int>("selectedAnchor") == extended && !Valid, "Move ghost did not begin at the original footprint.");
            Pointer(12, start, TouchPhase.Began); Pointer(12, start, TouchPhase.Canceled);
            Require(!Field<bool>("placementDragging") && yard.StashPlot == extended, "Canceled pointer moved the real building.");
            yard.CancelPlacement(); Call("EndPlacementPreview");
            VerifySave(yard, extended);
            Debug.Log("RR_PLACEMENT_PASS immediate sprite, valid/invalid touch and mouse-pointer phases, pointer ownership, boundaries, cancellation, explicit confirmation and disk reload");
            if (Field<CourtyardSaveStore>("saveStore") != null)
            {
                Call("Checkpoint", DateTime.UtcNow.Ticks);
                reloadPlot = yard.StashPlot; reloadScrap = yard.Scrap;
                previousInstance = view.GetInstanceID();
                reloadDeadline = EditorApplication.timeSinceStartup + 20;
                UnityEngine.SceneManagement.SceneManager.LoadScene("Courtyard");
                EditorApplication.update += VerifyReload;
            }
            else EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    private static void VerifyReload()
    {
        var fresh = UnityEngine.Object.FindFirstObjectByType<CourtyardView>();
        if (fresh == null || fresh.GetInstanceID() == previousInstance)
        {
            if (EditorApplication.timeSinceStartup > reloadDeadline)
            {
                Debug.LogError("Courtyard scene did not reload."); EditorApplication.Exit(1);
            }
            return;
        }
        EditorApplication.update -= VerifyReload;
        try
        {
            view = fresh;
            Require(view.Model.StashPlot == reloadPlot && view.Model.Scrap == reloadScrap &&
                !view.Model.IsPlacing && !Field<bool>("placementPreviewActive"),
                "Normal Courtyard Awake failed to restore placement or retained a transient ghost.");
            Debug.Log("RR_PLACEMENT_SCENE_RELOAD_PASS actual Courtyard reload through Awake, isolated opt-in save profile, placement and balance retained");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }

    private static int FindExtended(CourtyardModel yard)
    {
        for (int id = 40; id < CourtyardGrid.AnchorCount; id++)
            if (CourtyardGrid.Coordinate(id).y >= 5 && yard.CanTargetPlot(id)) return id;
        throw new Exception("No foreground ground became buildable.");
    }

    private static void VerifySave(CourtyardModel yard, int plot)
    {
        string directory = Path.Combine(Path.GetTempPath(), "rr-placement-save-" + Guid.NewGuid().ToString("N"));
        var store = new CourtyardSaveStore(directory);
        long now = DateTime.UtcNow.Ticks;
        try
        {
            store.Write(yard.Capture(now));
            var restored = CourtyardModel.Restore(store.Load(out bool backup), now);
            Require(!backup && restored.StashPlot == plot && restored.Scrap == yard.Scrap, "Extended placement failed disk reload.");
            for (int i = 0; i < restored.CrewCount; i++)
                Require(restored.Navigation.Accessible(restored.ResidentAt(i).Position), "Reload spawned a resident in an occupied footprint.");
        }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
    }

    private static void VerifyLayouts()
    {
        for (int id = 0; id < 40; id++)
        {
            int x = id < 32 ? id % 8 : 8 + (id - 32) % 2;
            int y = id < 32 ? id / 8 : (id - 32) / 2;
            Require(CourtyardGrid.Anchor(x, y) == id, "A legacy ID changed.");
            Rect footprint = CourtyardGrid.WorldFootprint(id, CourtyardGrid.Building.Stash);
            Require(footprint.min == new Vector2(52 + 32 * x, 274 + 32 * y), "A legacy world footprint moved.");
        }
        int accepted = 0, foreground = 0;
        for (int id = 0; id < CourtyardGrid.AnchorCount; id++)
        {
            var yard = new CourtyardModel(() => 0f);
            yard.BeginPlacement();
            if (!yard.CanTargetPlot(id)) continue;
            Require(yard.TryTargetPlot(id), "Preview and commit disagree.");
            accepted++;
            if (CourtyardGrid.Coordinate(id).y >= 4) foreground++;
            long now = DateTime.UtcNow.Ticks;
            var restored = CourtyardModel.Restore(yard.Capture(now), now);
            Require(restored.StashPlot == id, "Placement ID lost during restore.");
            var nav = restored.Navigation;
            Require(nav.Accessible(CourtyardModel.CookiePickup(id)) && nav.Accessible(CourtyardModel.CookieSeat(id)), "Building lost its contacts.");
            for (int slot = 0; slot < 3; slot++)
            {
                Vector2 point = CourtyardModel.NestSpot(slot);
                Require(nav.Accessible(point) && !float.IsInfinity(nav.Route(point, CourtyardNavigation.GateMouth, out Vector2 next)) && nav.Clear(point, next),
                    "A placement severed the Nest/gate route.");
            }
        }
        Require(accepted > 27 && foreground > 0, "The usable ground did not expand.");
        Debug.Log($"RR_GROUND_PASS {accepted} accepted fresh layouts, {foreground} foreground anchors, all 40 legacy IDs and routes");
    }
}
