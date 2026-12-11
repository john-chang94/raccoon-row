using System;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Boundary checks go through the actual pointer/expiry paths, not a duplicate timing function.
public static class ResidentTimingSmoke
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    const string Running = "RaccoonRow.ResidentTimingSmoke";
    // Float clocks are sampled per render frame; probe 0.1 ms either side of a deadline.
    const float Epsilon = .0001f, TapDuration = 2f, DropDuration = 5f / 1.2f;
    static CourtyardView view;
    static object Call(string name, params object[] args) => typeof(CourtyardView).GetMethod(name, Private).Invoke(view, args);
    static T Field<T>(string name) => (T)typeof(CourtyardView).GetField(name, Private).GetValue(view);
    static void Set(string name, object value) => typeof(CourtyardView).GetField(name, Private).SetValue(view, value);
    static void Require(bool value, string message) { if (!value) throw new Exception(message); }
    static string State => Field<object>("residentGesture").ToString();
    static void Pointer(Vector2 point, TouchPhase phase, float time) => Call("ProcessResidentPointer", 71, point, phase, time);
    static void Advance(float time) => Call("AdvanceResidentReaction", time);
    static void Cancel() => Call("CancelResidentGesture");
    public static void Run()
    {
        if (!Application.isBatchMode) throw new Exception("Use an isolated test checkout.");
        EditorApplication.delayCall += () => {
            EditorSceneManager.OpenScene("Assets/DumpsterDynasty/Scenes/Courtyard.unity");
            SessionState.SetBool(Running, true); EditorApplication.isPlaying = true;
        };
    }
    [InitializeOnLoadMethod] static void Register() { if (SessionState.GetBool(Running, false)) EditorApplication.update += Verify; }
    static void Verify()
    {
        if (!EditorApplication.isPlaying) return;
        view = UnityEngine.Object.FindFirstObjectByType<CourtyardView>();
        if (view?.Model == null) return;
        EditorApplication.update -= Verify; SessionState.EraseBool(Running);
        try
        {
            for (int slot = 0; slot < 3; slot++) for (int facing = 0; facing < 2; facing++) for (int outfit = -1; outfit < 4; outfit++)
                Check(slot, facing == 1, outfit);
            Debug.Log("RR_TIMING_PASS 30 resident/facing/outfit cases; threshold/slop; held boundaries/wrap; tap/drop full duration; ownership, landing, save and UI cancellation");
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    static void Check(int slot, bool left, int outfit)
    {
        long ticks = DateTime.UtcNow.Ticks;
        var seed = new CourtyardModel().Capture(ticks); seed.nestUpgraded = seed.recruited = true; seed.trips = 2;
        var yard = CourtyardModel.Restore(seed, ticks);
        if (outfit >= 0) Require(yard.TrySetOutfit(slot, CourtyardOutfits.Shared,
            outfit < 2 ? CourtyardOutfits.Bandana : "", outfit % 2 == 0 ? CourtyardOutfits.Backpack : ""), "Outfit fixture failed");
        typeof(CourtyardView).GetProperty("Model").SetValue(view, yard);
        var spots = new[] { new Vector2(77,300), new Vector2(180,340), new Vector2(280,400) };
        for (int i = 0; i < 3; i++) {
            typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(yard.ResidentAt(i), spots[i]);
            typeof(CourtyardModel.Raccoon).GetProperty("Activity").SetValue(yard.ResidentAt(i), CourtyardModel.Activity.Roam);
        }
        Field<bool[]>("projectedFacesLeft")[slot] = left;
        Vector2 hit = CourtyardProjection.ToScreen(spots[slot]) - new Vector2(0,22);
        Pointer(hit, TouchPhase.Began, 0);
        Pointer(hit, TouchPhase.Stationary, .35f - Epsilon); Require(State == "Pressed", "Pickup began early");
        Pointer(hit, TouchPhase.Stationary, .35f); Require(State == "Held", "Pickup missed exact threshold");
        for (int beat = 1; beat <= 12; beat++) {
            float boundary = .35f + beat / 3f;
            Require((int)Call("ResidentFrame", boundary - Epsilon) == 3 + (beat - 1) % 4, "Held frame advanced early");
            Require((int)Call("ResidentFrame", boundary + Epsilon) == 3 + beat % 4, "Held frame advanced late/wrap failed");
        }
        Advance(100); Require(State == "Held", "Held loop expired"); Cancel();
        Pointer(hit, TouchPhase.Began, 0);
        Pointer(hit + new Vector2(14,0), TouchPhase.Moved, .2f); Require(State == "Pressed", "Touch slop shrank");
        Pointer(hit + new Vector2(14.01f,0), TouchPhase.Moved, .21f); Require(State == "None", "Pre-hold drag was not cancelled");
        Pointer(hit, TouchPhase.Began, 0); Pointer(hit, TouchPhase.Ended, .1f);
        Require(State == "Tap", "Short tap failed"); int tap = (int)Call("ResidentFrame", .1f);
        Vector2 otherHit = CourtyardProjection.ToScreen(spots[(slot + 1) % 3]) - new Vector2(0,22);
        Pointer(otherHit, TouchPhase.Began, .2f); Pointer(otherHit, TouchPhase.Ended, .3f);
        Require(State == "Tap" && Field<int>("gestureSlot") == slot, "Second resident interrupted the intentional global tap reaction gate");
        Advance(.1f + TapDuration - Epsilon);
        Require(State == "Tap" && (int)Call("ResidentFrame", .1f + TapDuration - Epsilon) == tap, "Tap pose did not hold for original total duration");
        yard.Tick(.01f); Require(yard.ResidentAt(slot).Position == spots[slot], "Tap released behavior ownership early");
        Advance(.1f + TapDuration + Epsilon); Require(State == "None", "Tap missed deadline: state=" + State + " start=" + Field<float>("residentGestureStart").ToString("R") + " input=" + (.1f + TapDuration).ToString("R") + " duration=" + typeof(CourtyardView).GetField("TapPoseSeconds", BindingFlags.NonPublic | BindingFlags.Static).GetRawConstantValue());
        Pointer(otherHit, TouchPhase.Began, 2.2f); Require(State == "Pressed" && Field<int>("gestureSlot") == (slot + 1) % 3, "Second resident stayed blocked after tap expiry"); Cancel();
        Pointer(hit, TouchPhase.Began, 0); Pointer(hit, TouchPhase.Stationary, .35f);
        Vector2 land = new Vector2(270,440);
        Vector2 end = CourtyardProjection.ToScreen(land) - Field<Vector2>("residentGroundOffset");
        Pointer(end, TouchPhase.Moved, .4f); Pointer(end, TouchPhase.Ended, .5f);
        Require(State == "Drop" && Vector2.Distance(yard.ResidentAt(slot).Position, land) < .01f, "Valid landing changed");
        for (int beat = 1; beat < 3; beat++) {
            float boundary = .5f + beat * (DropDuration / 3f);
            Require((int)Call("ResidentFrame", boundary - Epsilon) == 6 + beat, "Drop frame advanced early");
            Require((int)Call("ResidentFrame", boundary + Epsilon) == 7 + beat, "Drop frame advanced late");
        }
        Pointer(otherHit, TouchPhase.Began, 1f); Pointer(otherHit, TouchPhase.Ended, 1.1f);
        Require(State == "Drop" && Field<int>("gestureSlot") == slot, "Second resident interrupted the intentional global release gate");
        Advance(.5f + DropDuration - Epsilon); Require(State == "Drop", "Drop ended early");
        var restored = CourtyardModel.Restore(yard.Capture(ticks), ticks);
        Require(restored.OutfitAt(slot).neck == yard.OutfitAt(slot).neck && restored.OutfitAt(slot).backpack == yard.OutfitAt(slot).backpack,
            "Reaction affected saved outfit");
        Advance(.5f + DropDuration + Epsilon); Require(State == "None", "Drop missed full-duration deadline");
        Require((int)typeof(CourtyardModel).GetField("interactionSlot", Private).GetValue(yard) == -1, "Reaction retained behavior ownership");
        Pointer(otherHit, TouchPhase.Began, 5f); Require(State == "Pressed" && Field<int>("gestureSlot") == (slot + 1) % 3, "Second resident stayed blocked after release expiry"); Cancel();
        hit = CourtyardProjection.ToScreen(land) - new Vector2(0,22);
        Pointer(hit, TouchPhase.Began, 0); Pointer(hit, TouchPhase.Ended, .1f);
        Set("residentGestureStart", Time.unscaledTime); Set("buildOpen", true); Call("UpdateResidentPointer");
        Require(State == "None", "Longer reaction blocked build menu cancellation"); Set("buildOpen", false);
        Debug.Log("RR_TIMING_CASE slot=" + slot + " left=" + left + " outfit=" + outfit);
    }
}
