using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

// Editor-only reproducible evidence. No fixture or control is included in a player build.
public sealed class AnimationReviewCapture
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal),
        "Library/Logs/RaccoonRow-animation-20261211/captures");
    private CourtyardView view;
    private static AnimationInputObserver inputObserver;
    [Serializable] private sealed class Frame
    {
        public string file, kind; public int slot, facing, frame, transfer; public float age;
        public Vector2 foot, shoulder, elbow, paw, prop;
    }
    [Serializable] private sealed class Manifest { public string input = "Posed actual Courtyard renderer; not native input"; public List<Frame> frames = new List<Frame>(); }
    private object Call(string name, params object[] args) => typeof(CourtyardView).GetMethod(name,Private).Invoke(view,args);
    private void Set(string name,object value) => typeof(CourtyardView).GetField(name,Private).SetValue(view,value);
    private static void Activity(CourtyardModel.Raccoon resident,CourtyardModel.Activity value) => typeof(CourtyardModel.Raccoon).GetProperty("Activity").SetValue(resident,value);
    private static void Position(CourtyardModel.Raccoon resident,Vector2 value) => typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(resident,value);
    private static void Age(CourtyardModel.Raccoon resident,float value) => typeof(CourtyardModel.Raccoon).GetField("Age",Private).SetValue(resident,value);
    private static int Target(CourtyardModel yard,Vector2 desired)
    {
        int target=-1;float distance=float.PositiveInfinity;
        for(int plot=0;plot<CourtyardGrid.AnchorCount;plot++)if(yard.CanTargetPlot(plot))
        {float d=(CourtyardModel.PlotCenter(plot)-desired).sqrMagnitude;if(d<distance){distance=d;target=plot;}}
        if(target<0)throw new InvalidOperationException("No clear review placement.");return target;
    }
    private static CourtyardModel Fixture(bool furnished,bool mirrored=false)
    {
        long ticks=DateTime.UtcNow.Ticks;var state=new CourtyardModel().Capture(ticks);
        state.trips=2;state.scrap=12;state.nestUpgraded=state.recruited=true;
        var yard=CourtyardModel.Restore(state,ticks);
        if(furnished)
        {
            yard.BeginPlacement();yard.TryTargetPlot(Target(yard,new Vector2(90,290)));
            yard.BeginBuildSort();yard.TryTargetPlot(Target(yard,new Vector2(220,350)));
            state=yard.Capture(ticks);state.sortFlipped=mirrored;yard=CourtyardModel.Restore(state,ticks);
        }
        return yard;
    }
    [MenuItem("Window/Raccoon Row/Animation Review/Capture Sequences")]
    public static void CaptureSequences()
    {
        if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter normal Courtyard Play Mode first.");
        var go=new GameObject("Animation review sequence"){hideFlags=HideFlags.HideAndDontSave};
        go.AddComponent<DumpsterDynasty.Editor.ArtReviewCaptureRunner>().StartCoroutine(new AnimationReviewCapture().Capture(go));
    }
    [MenuItem("Window/Raccoon Row/Animation Review/Three Free Residents")]
    public static void FreeResidents()
    {
        if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Courtyard Play Mode first.");
        var view=UnityEngine.Object.FindFirstObjectByType<CourtyardView>();var yard=Fixture(false);
        typeof(CourtyardView).GetProperty("Model").SetValue(view,yard);
        typeof(CourtyardView).GetField("paused",Private).SetValue(view,false);
        var places=new[]{new Vector2(77,300),new Vector2(180,340),new Vector2(280,400)};
        for(int i=0;i<3;i++){Position(yard.ResidentAt(i),places[i]);Activity(yard.ResidentAt(i),CourtyardModel.Activity.Roam);Age(yard.ResidentAt(i),-120);}
        if(inputObserver!=null) UnityEngine.Object.Destroy(inputObserver.gameObject);
        var go=new GameObject("Animation input observer"){hideFlags=HideFlags.HideAndDontSave};inputObserver=go.AddComponent<AnimationInputObserver>();
        Debug.Log("RR_THREE_FREE_REVIEW normal Update/input, three roaming residents, menus closed; fixture only");
    }
    private IEnumerator Save(Frame frame,Manifest manifest)
    {
        yield return new WaitForEndOfFrame();
        var pixels=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        pixels.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);pixels.Apply();
        File.WriteAllBytes(Path.Combine(Root,frame.file),pixels.EncodeToPNG());UnityEngine.Object.Destroy(pixels);manifest.frames.Add(frame);
    }
    private IEnumerator Capture(GameObject host)
    {
        view=UnityEngine.Object.FindFirstObjectByType<CourtyardView>();Directory.CreateDirectory(Root);
        var original=view.Model;var manifest=new Manifest();Set("paused",true);Call("CancelResidentGesture");
        try
        {
            foreach(int facing in new[]{0,1})for(int slot=0;slot<3;slot++)
            {
                var yard=Fixture(true,facing==1);typeof(CourtyardView).GetProperty("Model").SetValue(view,yard);
                var actor=yard.ResidentAt(slot);Position(actor,CourtyardModel.SortApproach(yard.SortPlot));Activity(actor,CourtyardModel.Activity.Sort);
                float[] ages={0,.18f,.38f,.52f,.83f,1.08f,1.28f,1.52f,1.8f};
                for(int transfer=0;transfer<2;transfer++)for(int index=0;index<ages.Length;index++)
                {
                    float age=ages[index];Age(actor,age);typeof(CourtyardModel).GetProperty("ItemsSorted").SetValue(yard,transfer);
                    Vector2 foot=CourtyardProjection.ToScreen(actor.Position);
                    CourtyardView.EvaluateProjectedSortingPose(CourtyardModel.PlotCenter(yard.SortPlot),transfer,age,out Vector2 prop,out bool held,facing==1);
                    Vector2 paw=CourtyardView.EvaluateSortingArm(foot/CourtyardProjection.ActorScale,prop/CourtyardProjection.ActorScale,age,held,out Vector2 shoulder,out _,facing==1);
                    Vector2 elbow=CourtyardView.SortingElbow(shoulder,paw,facing==1);
                    var f=new Frame{file=$"sort-{slot}-{facing}-{transfer}-{index}.png",kind="sort",slot=slot,facing=facing,transfer=transfer,frame=index,age=age,foot=foot,prop=prop,
                        shoulder=shoulder*CourtyardProjection.ActorScale,elbow=elbow*CourtyardProjection.ActorScale,paw=paw*CourtyardProjection.ActorScale};
                    yield return Save(f,manifest);
                }
            }
            foreach(int facing in new[]{0,1})for(int slot=0;slot<3;slot++)
            {
                var yard=Fixture(false);typeof(CourtyardView).GetProperty("Model").SetValue(view,yard);
                Position(yard.ResidentAt(slot),new Vector2(225,350));Activity(yard.ResidentAt(slot),CourtyardModel.Activity.Roam);
                Vector2 foot=CourtyardProjection.ToScreen(yard.ResidentAt(slot).Position);
                typeof(CourtyardModel).GetMethod("TryBeginResidentInteraction",Private).Invoke(yard,new object[]{slot});
                for(int frame=0;frame<10;frame++)
                {
                    string state=frame<3?"Tap":frame<7?"Held":"Drop";
                    Set("residentGesture",Enum.Parse(typeof(CourtyardView).GetNestedType("ResidentGesture",BindingFlags.NonPublic),state));
                    Set("gestureSlot",slot);Set("residentFacesLeft",facing==1);Set("tapFrame",frame);Set("residentGround",foot);
                    Set("residentGestureStart",Time.unscaledTime-(frame<3?0:frame<7?(frame-3)/3f+.03f:(frame-7)*(float)typeof(CourtyardView).GetField("DropFrameSeconds", BindingFlags.NonPublic | BindingFlags.Static).GetRawConstantValue()+.03f));
                    yield return Save(new Frame{file=$"gesture-{slot}-{facing}-{frame}.png",kind=state,slot=slot,facing=facing,frame=frame,foot=foot},manifest);
                }
            }
            File.WriteAllText(Path.Combine(Root,"manifest.json"),JsonUtility.ToJson(manifest,true));
            Debug.Log("RR_ANIMATION_CAPTURE_PASS "+manifest.frames.Count+" actual portrait rendered frames at "+Screen.width+"x"+Screen.height+" "+Root);
        }
        finally { Call("CancelResidentGesture");typeof(CourtyardView).GetProperty("Model").SetValue(view,original);Set("paused",false);UnityEngine.Object.Destroy(host); }
    }
}

public sealed class AnimationInputObserver : MonoBehaviour
{
    private const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    private string previous="";private int count;
    private void LateUpdate()
    {
        var view=UnityEngine.Object.FindFirstObjectByType<CourtyardView>();if(view?.Model==null)return;
        string state=typeof(CourtyardView).GetField("residentGesture",Private).GetValue(view).ToString();
        int slot=(int)typeof(CourtyardView).GetField("gestureSlot",Private).GetValue(view);
        int frame=state=="Held"||state=="Drop"||state=="Tap"?(int)typeof(CourtyardView).GetMethod("ResidentFrame",Private).Invoke(view,new object[]{Time.unscaledTime}):-1;
        string current=slot+" "+state+" frame="+frame;if(current==previous)return;previous=current;
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal),"Library/Logs/RaccoonRow-animation-20261211/input");Directory.CreateDirectory(root);
        string entry=DateTime.UtcNow.ToString("o")+" "+current+" touches="+Input.touchCount+" mouse="+Input.GetMouseButton(0);
        File.AppendAllText(Path.Combine(root,"events.log"),entry+"\n");Debug.Log("RR_INPUT_REVIEW "+entry);
        if(frame>=0)StartCoroutine(Capture(Path.Combine(root,DateTime.UtcNow.Ticks+"-"+(count++).ToString("D3")+"-"+slot+"-"+state+"-"+frame+".png")));
    }
    private IEnumerator Capture(string path)
    {
        yield return new WaitForEndOfFrame();var image=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        image.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());Destroy(image);
    }
}
