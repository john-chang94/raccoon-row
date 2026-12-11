using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ResidentAnimationSmoke
{
    private const string Running = "RaccoonRow.ResidentAnimationSmoke";
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private static CourtyardView view;
    private static object Call(string name, params object[] args) => typeof(CourtyardView).GetMethod(name, Private).Invoke(view, args);
    private static T Field<T>(string name) => (T)typeof(CourtyardView).GetField(name, Private).GetValue(view);
    private static void Require(bool value, string message) { if (!value) throw new Exception(message); }
    private static void Point(int id, Vector2 p, TouchPhase phase, float now) => Call("ProcessResidentPointer", id, p, phase, now);
    private static string State => Field<object>("residentGesture").ToString();
    private static void Activity(CourtyardModel.Raccoon resident, CourtyardModel.Activity activity) =>
        typeof(CourtyardModel.Raccoon).GetProperty("Activity").SetValue(resident, activity);
    private static void Position(CourtyardModel.Raccoon resident, Vector2 position) =>
        typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(resident, position);

    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Use an isolated test checkout.");
        EditorApplication.delayCall += () => {
            EditorSceneManager.OpenScene("Assets/DumpsterDynasty/Scenes/Courtyard.unity");
            SessionState.SetBool(Running, true); EditorApplication.isPlaying = true;
        };
    }
    [InitializeOnLoadMethod] private static void Register()
    {
        if (SessionState.GetBool(Running, false)) EditorApplication.update += Verify;
    }
    private static void Verify()
    {
        if (!EditorApplication.isPlaying) return;
        view = UnityEngine.Object.FindFirstObjectByType<CourtyardView>();
        if (view?.Model == null) return;
        EditorApplication.update -= Verify; SessionState.EraseBool(Running);
        try { VerifyAtlases(); VerifyResidents(); VerifySort(); EditorApplication.Exit(0); }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    private static void VerifyAtlases()
    {
        var bound = Field<Texture2D[]>("interactionPoses");
        Require(bound.Length == 3 && Field<int[]>("previousTap").Length == 3, "Resident registration/history is incomplete.");
        var names = new[] { "RaccoonRowResidentInteraction", "RaccoonRowOrangeInteraction", "RaccoonRowPipInteraction" };
        for (int slot = 0; slot < 3; slot++)
        {
            Require(bound[slot] == Resources.Load<Texture2D>(names[slot]), "Wrong scene-bound gesture appearance: " + slot);
            var texture = new Texture2D(2, 2);
            Require(texture.LoadImage(File.ReadAllBytes("Assets/DumpsterDynasty/Resources/" + names[slot] + ".png")), "Cannot decode gesture sheet.");
            Require(texture.width == 1024 && texture.height == 768, "Gesture registration changed.");
            var pixels = texture.GetPixels32(); var hashes = new HashSet<ulong>();
            for (int frame = 0; frame < 12; frame++)
            {
                int occupied = 0; ulong hash = 1469598103934665603UL;
                for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
                {
                    var c = pixels[(767 - frame / 4 * 256 - y) * 1024 + frame % 4 * 256 + x];
                    if (c.a > 127) occupied++;
                    unchecked { hash = (hash ^ ((uint)c.r | (uint)c.g << 8 | (uint)c.b << 16 | (uint)c.a << 24)) * 1099511628211UL; }
                }
                Require(frame < 10 ? occupied > 8000 : occupied == 0, "Missing frame or cell spill: " + slot + "/" + frame);
                if (frame >= 7 && frame <= 9) hashes.Add(hash);
            }
            Require(hashes.Count == 3, "Drop expressions are not distinct: " + slot);
            UnityEngine.Object.DestroyImmediate(texture);
        }
        Debug.Log("RR_THREE_ATLASES_PASS scene-bound green/orange/Pip; 30 populated frames; six blank padding cells; distinct drop pixels");
    }
    private static void VerifyResidents()
    {
        long ticks = DateTime.UtcNow.Ticks;
        var snapshot = new CourtyardModel().Capture(ticks);
        snapshot.nestUpgraded = snapshot.recruited = true; snapshot.trips = 2;
        var yard = CourtyardModel.Restore(snapshot, ticks);
        typeof(CourtyardView).GetProperty("Model").SetValue(view, yard);
        var starts = new[] { new Vector2(77,300), new Vector2(180,340), new Vector2(280,400) };
        var targets = new[] { new Vector2(70,350), new Vector2(155,441), new Vector2(285,320), new Vector2(270,370) };
        float now = Time.unscaledTime;
        for (int slot = 0; slot < 3; slot++) for (int facing = 0; facing < 2; facing++)
        {
            for (int i = 0; i < 3; i++) { Position(yard.ResidentAt(i), starts[i]); Activity(yard.ResidentAt(i), CourtyardModel.Activity.Roam); }
            var resident = yard.ResidentAt(slot);
            Field<bool[]>("projectedFacesLeft")[slot] = facing == 1;
            Vector2 foot = CourtyardProjection.ToScreen(resident.Position), hit = foot - new Vector2(0,22);
            int pointer = facing == 0 ? -1 : 71;
            var selected = new HashSet<int>(); int last = -1;
            for (int tap = 0; tap < 30; tap++)
            {
                Point(pointer, hit, TouchPhase.Began, now); Point(pointer, hit, TouchPhase.Ended, now + .1f);
                Require(State == "Tap" && Field<int>("gestureSlot") == slot && Field<bool>("residentFacesLeft") == (facing == 1), "Tap picked wrong resident/facing.");
                int frame = (int)Call("ResidentFrame", now + .1f);
                Require(frame != last && frame == (int)Call("ResidentFrame", now + .3f), "Tap repeated immediately or animated instead of holding.");
                selected.Add(frame);last=frame;Call("CancelResidentGesture");
            }
            Require(selected.Count == 3, "Tap pool incomplete: " + slot);
            Point(pointer, hit, TouchPhase.Began, now);
            yard.Tick(.1f); Require(resident.Position == starts[slot], "Press failed to suspend owner autonomy.");
            Point(pointer, hit + new Vector2(4,1), TouchPhase.Stationary, now + .4f);
            Require(State == "Held", "Hold failed for resident " + slot);
            for (int frame = 0; frame < 4; frame++) Require((int)Call("ResidentFrame", now + .4f + frame / 3f + .02f) == frame + 3, "Held loop incomplete.");
            Vector2 land = Vector2.zero; bool found = false;
            foreach (var target in targets)
                if ((bool)typeof(CourtyardModel).GetMethod("CanLandResident", Private).Invoke(yard,new object[]{target})) { land=target;found=true;break; }
            Require(found, "No safe landing fixture.");
            Vector2 end = CourtyardProjection.ToScreen(land) - Field<Vector2>("residentGroundOffset");
            Point(pointer,end,TouchPhase.Moved,now+.5f);
            Require(resident.Position == starts[slot], "Drag mutated saved position before release.");
            Point(pointer+1,end,TouchPhase.Ended,now+.55f);Require(State=="Held","Second pointer stole hold.");
            Point(pointer,end,TouchPhase.Ended,now+.6f);
            Require(State=="Drop" && Vector2.Distance(resident.Position,land)<.01f,"Valid drop failed.");
            for(int f=0;f<3;f++)Require((int)Call("ResidentFrame",now+.62f+f*(5f/1.2f/3f))==7+f,"Drop sequence order failed.");
            Call("CancelResidentGesture");
            Position(resident,starts[slot]);hit=CourtyardProjection.ToScreen(starts[slot])-new Vector2(0,22);
            foreach(CourtyardModel.Activity busy in Enum.GetValues(typeof(CourtyardModel.Activity)))
            {
                if(busy==CourtyardModel.Activity.Roam)continue;
                Activity(resident,busy);Point(pointer,hit,TouchPhase.Began,now);
                Require(State=="None","Busy resident accepted gesture: "+slot+" "+busy);
            }
            Activity(resident,CourtyardModel.Activity.Roam);
            Point(pointer,hit,TouchPhase.Began,now);Point(pointer,hit,TouchPhase.Stationary,now+.4f);
            Point(pointer,new Vector2(180,220),TouchPhase.Ended,now+.5f);
            Require(State=="None" && resident.Position==starts[slot],"Blocked drop displaced resident.");
            Point(pointer,hit,TouchPhase.Began,now);Point(pointer,hit,TouchPhase.Stationary,now+.4f);
            var saved=yard.Capture(ticks);var reload=CourtyardModel.Restore(saved,ticks);
            Require(reload.CrewCount==3 && (int)typeof(CourtyardModel).GetField("interactionSlot",Private).GetValue(reload)==-1,"Save persisted held state or lost resident.");
            Point(pointer,hit,TouchPhase.Canceled,now+.5f);Require(State=="None","Cancel failed.");
            Debug.Log("RR_RESIDENT_PASS slot="+slot+" facing="+facing+" mouse/touch phase; taps, hold, drag, valid/blocked drop, busy, save/reset");
        }
        // Frontmost busy Pip must occlude free residents, preserving the established depth priority.
        for(int i=0;i<3;i++){Position(yard.ResidentAt(i),starts[0]);Activity(yard.ResidentAt(i),CourtyardModel.Activity.Roam);}
        Vector2 overlap=CourtyardProjection.ToScreen(starts[0])-new Vector2(0,22);
        Activity(yard.ResidentAt(2),CourtyardModel.Activity.Rest);Point(1,overlap,TouchPhase.Began,now);Require(State=="None","Tap passed through busy Pip.");
        Activity(yard.ResidentAt(2),CourtyardModel.Activity.Roam);Point(1,overlap,TouchPhase.Began,now);Require(Field<int>("gestureSlot")==2,"Equal-depth priority failed for Pip.");Call("CancelResidentGesture");
        // A stationary window-event press must progress without polling legacy cursor coordinates.
        for(int i=0;i<3;i++){Position(yard.ResidentAt(i),starts[i]);Activity(yard.ResidentAt(i),CourtyardModel.Activity.Roam);}
        Vector2 mouseHit=CourtyardProjection.ToScreen(starts[2])-new Vector2(0,22);
        Point(-1,mouseHit,TouchPhase.Began,Time.unscaledTime-.4f);
        typeof(CourtyardView).GetField("residentMouseControl",Private).SetValue(view,123);
        typeof(CourtyardView).GetField("residentMousePoint",Private).SetValue(view,mouseHit);
        Call("UpdateResidentPointer");Require(State=="Held","Stationary window mouse press did not mature into hold.");
        Call("OnApplicationFocus",false);
        Require(State=="None"&&Field<int>("residentMouseControl")==0,"Focus loss leaked window mouse ownership.");
        Debug.Log("RR_WINDOW_MOUSE_PASS stationary hold uses event point; focus loss releases ownership");
        Debug.Log("RR_THREE_RESIDENTS_PASS both facings, 180 taps, all held/drop frames, each busy activity, pointer ownership, blocked landings, transient-save reset, Pip occlusion");
    }
    private static void VerifySort()
    {
        int samples=0;
        for(int plot=0;plot<CourtyardGrid.AnchorCount;plot++)
        {
            if(!CourtyardGrid.Fits(plot,CourtyardGrid.Building.Sort))continue;
            Vector2 center=CourtyardModel.PlotCenter(plot,CourtyardGrid.Building.Sort);
            Vector2 stance=CourtyardProjection.ToScreen(CourtyardModel.SortApproach(plot))/CourtyardProjection.ActorScale;
            for(int flip=0;flip<2;flip++)for(int transfer=0;transfer<2;transfer++)
            for(int sample=0;sample<=180;sample++)
            {
                float age=sample/180f*CourtyardModel.SortSeconds;
                CourtyardView.EvaluateProjectedSortingPose(center,transfer,age,out Vector2 prop,out bool held,flip==1);
                Vector2 paw=CourtyardView.EvaluateSortingArm(stance,prop/CourtyardProjection.ActorScale,age,held,out Vector2 shoulder,out Vector2 lean,flip==1);
                Vector2 elbow=CourtyardView.SortingElbow(shoulder,paw,flip==1);
                Require(Mathf.Abs(Vector2.Distance(shoulder,elbow)-CourtyardView.SortingUpperArmLength)<.002f &&
                    Mathf.Abs(Vector2.Distance(elbow,paw)-CourtyardView.SortingForearmLength)<.002f,"Rigid Sort segment cannot reach authored contact: plot="+plot+" flip="+flip+" transfer="+transfer+" age="+age+" span="+Vector2.Distance(shoulder,paw)+" upper="+Vector2.Distance(shoulder,elbow)+" fore="+Vector2.Distance(elbow,paw));
                Require(!held || Vector2.Distance(paw*CourtyardProjection.ActorScale,prop)<.001f,"Sort paw/prop contact lost.");
                Require(Mathf.Abs(lean.y)<.001f && Mathf.Abs(lean.x)<=9.001f,"Sort moved planted pose datum."); samples++;
            }
        }
        Debug.Log("RR_RIGID_SORT_PASS "+samples+" contact samples; both near/far transfers and saved facings; fixed 14/14-unit limbs; planted datum");
    }
}
