using System;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using DumpsterDynasty;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ResidentGestureSmoke
{
    private const string Running = "RaccoonRow.ResidentGestureSmoke";
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private static CourtyardView view;
    private static Type Type => typeof(CourtyardView);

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

    private static object Call(string name, params object[] args) => Type.GetMethod(name, Private).Invoke(view, args);
    private static void Press(int id, Vector2 p, TouchPhase phase, float now) =>
        Call("ProcessResidentPointer", id, p, phase, now);
    private static string State => Type.GetField("residentGesture", Private).GetValue(view).ToString();
    private static void Require(bool pass, string message) { if (!pass) throw new Exception(message); }
    private static void Hold(Vector2 hit, float now)
    {
        Press(12, hit, TouchPhase.Began, now);
        Press(12, hit, TouchPhase.Stationary, now + .4f);
        Require(State == "Held", "Hold did not lift.");
    }

    private static void SetActivity(CourtyardModel.Raccoon resident, CourtyardModel.Activity activity) =>
        typeof(CourtyardModel.Raccoon).GetProperty("Activity").SetValue(resident, activity);

    private static void Verify()
    {
        if (!EditorApplication.isPlaying) return;
        view = UnityEngine.Object.FindFirstObjectByType<CourtyardView>();
        if (view == null || view.Model == null) return;
        EditorApplication.update -= Verify;
        SessionState.EraseBool(Running);
        try
        {
            var yard = view.Model;
            var resident = yard.ResidentAt(0);
            Vector2 original = resident.Position;
            Vector2 foot = CourtyardProjection.ToScreen(original);
            Vector2 hit = foot - new Vector2(0, 22);
            float now = Time.unscaledTime;
            VerifyCompactTouch();
            VerifyOrange(yard, now);
            VerifyTapFrames(hit, now);
            Hold(hit, now);
            Require((int)Call("ResidentFrame", now + .45f) == 3 &&
                (int)Call("ResidentFrame", now + 1.50f) == 6 &&
                (int)Call("ResidentFrame", now + 1.8f) == 3, "Four held frames did not loop.");
            Press(13, hit, TouchPhase.Ended, now + .5f);
            Require(State == "Held" && (bool)Call("ResidentGestureInterrupted", 2), "Second pointer stole release.");
            Press(12, hit, TouchPhase.Canceled, now + .5f);
            Require(State == "None" && resident.Position == original, "Cancellation landed or reacted.");

            Hold(hit, now);
            var other = yard.ResidentAt(1);
            var priorActivity = other.Activity;
            SetActivity(other, CourtyardModel.Activity.Sort);
            Require(!yard.TryStartScavenge(), "Dispatch selected the held resident when its neighbor was busy.");
            SetActivity(other, priorActivity);
            Require(yard.TryStartScavenge() && yard.TravelSlot == 1, "Dispatch must leave the held resident at home.");
            Press(12, hit, TouchPhase.Ended, now + .5f);
            Require(State == "Drop", "Releasing over original free footing should react.");
            Call("CancelResidentGesture");
            Hold(hit, now);
            Require(yard.BeginPlacement(), "Could not open placement during a resident hold.");
            Call("UpdateResidentPointer");
            Require(State == "None", "Placement did not cancel the active hold.");
            yard.CancelPlacement();
            Hold(hit, now);
            Vector2 target = new Vector2(155, 441); // Walking apron, beyond the build cells.
            Vector2 end = hit + CourtyardProjection.ToScreen(target) - foot;
            Press(12, end, TouchPhase.Moved, now + .5f);
            Require(resident.Position == original, "Visual drag mutated the real ground position.");
            Press(12, end, TouchPhase.Ended, now + .6f);
            Require(State == "Drop" && Vector2.Distance(target, resident.Position) < .01f, "Valid projected landing failed.");
            for (int i = 0; i < 3; i++)
                Require((int)Call("ResidentFrame", now + .65f + i * (5f / 1.2f / 3f)) == 7 + i, "Drop is missing a distinct frame.");
            Call("CancelResidentGesture");

            hit = CourtyardProjection.ToScreen(resident.Position) - new Vector2(0, 22);
            Hold(hit, now);
            Press(12, new Vector2(180, 220), TouchPhase.Ended, now + .5f);
            Require(State == "None" && Vector2.Distance(target, resident.Position) < .01f, "Blocked ground displaced or reacted.");
            Hold(hit, now);
            var rearRail = CourtyardProjection.ToScreen(new Vector2(155, 452)) - new Vector2(0, 22);
            Press(12, rearRail, TouchPhase.Ended, now + .6f);
            Require(State == "None" && Vector2.Distance(target, resident.Position) < .01f, "Landed on the Nest rail.");
            Hold(hit, now);
            VerifyHeldSave(yard);
            Call("OnApplicationPause", true);
            Press(12, hit, TouchPhase.Ended, now + .5f);
            Require(State == "None" && Vector2.Distance(target, resident.Position) < .01f, "Pause gave release reaction.");
            yard.Tick(.1f);
            Require(Vector2.Distance(target, resident.Position) > .01f, "Resident did not resume autonomy.");
            VerifyEligibility(yard, hit, now);
            Debug.Log("RR_GESTURE_PASS Scene-bound 30 taps/3 fixed-frame alternatives, held loop, pointer ownership/cancel, distinct grounded drop, blocked landing, pause and save reset, autonomy, busy/gate and dock");
            EditorApplication.Exit(0);
        }
        catch (Exception ex) { Debug.LogException(ex); EditorApplication.Exit(1); }
    }

    private static void VerifyCompactTouch()
    {
        // Compact notched portrait in logical points, with unequal top/bottom insets.
        var display = new Vector2(375, 812);
        var safe = new Rect(0, 34, 375, 728);
        CourtyardView.CanvasViewport(display, safe, out float scale, out Vector2 origin);
        foreach (Vector2 ground in new[] { new Vector2(70, 451), new Vector2(285, 320),
            new Vector2(77, 300), new Vector2(282, 453) })
        {
            Vector2 foot = CourtyardProjection.ToScreen(ground);
            Vector2 grab = new Vector2(3, 22);
            Vector2 topLeft = origin + (foot - grab) * scale;
            Vector2 physical = new Vector2(topLeft.x, display.y - topLeft.y);
            Vector2 recovered = CourtyardView.ResidentCanvasPoint(physical, display, safe);
            Require(Vector2.Distance(CourtyardProjection.ToWorld(recovered + grab), ground) < .001f,
                "Compact safe-area touch missed its rendered ground shadow.");
        }
    }

    private static void VerifyOrange(CourtyardModel yard, float now)
    {
        var orange = yard.ResidentAt(1);
        var green = yard.ResidentAt(0);
        var position = typeof(CourtyardModel.Raccoon).GetProperty("Position");
        var original = orange.Position;
        var activity = orange.Activity;
        try
        {
            position.SetValue(orange, green.Position);
            var overlap = CourtyardProjection.ToScreen(green.Position) - new Vector2(0, 22);
            SetActivity(orange, CourtyardModel.Activity.Rest);
            Press(12, overlap, TouchPhase.Began, now);
            Require(State == "None", "Press went through a resting foreground resident.");
            SetActivity(orange, CourtyardModel.Activity.Roam);
            VerifyTapFrames(overlap, now);
            var pickupOrigin = orange.Position;
            Press(12, overlap, TouchPhase.Began, now);
            yard.Tick(.1f);
            Require(orange.Position == pickupOrigin, "Autonomy moved the resident during the press");
            var jitter = overlap + new Vector2(11, 3);
            Press(12, jitter, TouchPhase.Moved, now + .1f);
            Press(12, jitter, TouchPhase.Stationary, now + .4f);
            Require(State == "Held", "Finger jitter lost the captured resident.");
            Call("CancelResidentGesture");
            position.SetValue(green, orange.Position);
            Hold(overlap, now);
            Require((int)Type.GetField("gestureSlot", Private).GetValue(view) == 1,
                "Equal-depth pickup did not choose the last-drawn resident.");
            var landing = new Vector2(278, 310);
            var target = CourtyardProjection.ToScreen(landing) - new Vector2(0, 22);
            var greenOrigin = green.Position;
            Press(13, target, TouchPhase.Ended, now + .5f);
            Require(State == "Held", "A second pointer released orange.");
            Press(12, target, TouchPhase.Ended, now + .6f);
            Require(State == "Drop" && Vector2.Distance(orange.Position, landing) < .01f &&
                green.Position == greenOrigin, "Orange landing moved the wrong body.");
            for (int i = 0; i < 3; i++)
                Require((int)Call("ResidentFrame", now + .65f + i * (5f / 1.2f / 3f)) == 7 + i, "Orange drop order failed.");
            Call("CancelResidentGesture");
            Hold(target, now);
            Press(12, new Vector2(180, 220), TouchPhase.Ended, now + .6f);
            Require(State == "None" && Vector2.Distance(orange.Position, landing) < .01f,
                "Blocked orange drop displaced the resident.");
            Hold(target, now);
            try
            {
                Type.GetField("buildOpen", Private).SetValue(view, true);
                Call("UpdateResidentPointer");
                Require(State == "None", "Build overlay did not cancel orange pickup.");
            }
            finally { Type.GetField("buildOpen", Private).SetValue(view, false); }
            Hold(target, now);
            Call("OnApplicationPause", true);
            Require(State == "None", "Orange remained held after pause.");
            Debug.Log("RR_ORANGE_PASS fixed-frame taps, overlapping residents, owner, landing, drop order and pause");
        }
        finally
        {
            Call("CancelResidentGesture");
            position.SetValue(orange, original);
            SetActivity(orange, activity);
        }
    }

    private static void VerifyHeldSave(CourtyardModel yard)
    {
        long ticks = DateTime.UtcNow.Ticks;
        string directory = Path.Combine(Path.GetTempPath(), "rr-held-" + Guid.NewGuid().ToString("N"));
        var store = new CourtyardSaveStore(directory);
        try
        {
            store.Write(yard.Capture(ticks));
            var snapshot = store.Load(out bool backup);
            Require(snapshot != null && !backup, "Could not reload primary save written during hold.");
            var reload = CourtyardModel.Restore(snapshot, ticks);
            Require(reload.TravelSlot == 1 && (bool)typeof(CourtyardModel)
                .GetMethod("CanInteractWithResident", Private).Invoke(reload, new object[] { 0 }),
                "Reload lost the trip or preserved the transient hold.");
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    private static void VerifyTapFrames(Vector2 hit, float now)
    {
        UnityEngine.Random.InitState(2073);
        var frames = new HashSet<int>();
        Require(Resources.Load<Texture2D>("RaccoonRowResidentInteraction") != null, "Missing imported atlas");
        for (int i = 0; i < 30; i++)
        {
            Press(12, hit, TouchPhase.Began, now);
            Press(12, hit, TouchPhase.Ended, now + .1f);
            Require(State == "Tap", "Tap did not start.");
            int frame = (int)Call("ResidentFrame", now + .1f);
            Require(frame == (int)Call("ResidentFrame", now + .5f), "Tap did not hold one frame.");
            frames.Add(frame);
            Call("CancelResidentGesture");
        }
        Require(frames.Count == 3, "Tap did not choose all three frames.");
    }

    private static void VerifyEligibility(CourtyardModel yard, Vector2 hit, float now)
    {
        var resident = yard.ResidentAt(0);
        SetActivity(resident, CourtyardModel.Activity.Sort);
        Press(12, hit, TouchPhase.Began, now);
        Require(State == "None", "Busy resident accepted input.");
        SetActivity(resident, CourtyardModel.Activity.Roam);
        SetActivity(yard.ResidentAt(1), CourtyardModel.Activity.Sort);
        for (int i = 0; i < 500 && yard.TravelSlot >= 0; i++) yard.Tick(.1f);
        SetActivity(resident, CourtyardModel.Activity.Roam);
        hit = CourtyardProjection.ToScreen(resident.Position) - new Vector2(0, 22);
        Require(yard.TryStartScavenge() && yard.TravelSlot == 0, "Fixture did not dispatch resident.");
        Press(12, hit, TouchPhase.Began, now);
        Require(State == "None", "Departing resident accepted input.");
        for (int i = 0; i < 500 && yard.ScavengeStage != CourtyardModel.TripStage.Returning; i++) yard.Tick(.1f);
        Require(yard.ScavengeStage == CourtyardModel.TripStage.Returning, "Expected returning traveler.");
        Press(12, CourtyardProjection.ToScreen(resident.Position) - new Vector2(0,22), TouchPhase.Began, now);
        Require(State == "None", "Returning resident accepted input.");
        Require((bool)Call("ResidentInputBlocked", new Vector2(150,580)), "Dock not excluded.");
    }
}
