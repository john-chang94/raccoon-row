using System;
using System.Collections;
using System.IO;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

// Disposable fixtures only, excluded from every player build.
public sealed class OutfitReviewCapture
{
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private static string Root => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Library/Logs/RaccoonRow-outfits-20261211/captures");
    private CourtyardView view;
    private void Set(string name, object value) => typeof(CourtyardView).GetField(name, Private).SetValue(view, value);
    private object Call(string name, params object[] values) => typeof(CourtyardView).GetMethod(name, Private).Invoke(view, values);
    private static void Prop(object owner, string name, object value) => owner.GetType().GetProperty(name).SetValue(owner, value);
    private static void Age(CourtyardModel.Raccoon actor, float age) => actor.GetType().GetField("Age",Private).SetValue(actor,age);
    private static CourtyardModel Fixture(bool legacy = false)
    {
        long ticks=DateTime.UtcNow.Ticks;var seed=new CourtyardModel().Capture(ticks);
        seed.trips=2;seed.food=1;seed.scrap=12;seed.nestUpgraded=true;
        var yard=CourtyardModel.Restore(seed,ticks);yard.TryRecruit();
        yard.BeginPlacement();Place(yard,new Vector2(90,290));yard.BeginBuildSort();Place(yard,new Vector2(220,350));
        if (legacy) { seed=yard.Capture(ticks);seed.outfitVersion=0;seed.outfits=null;yard=CourtyardModel.Restore(seed,ticks); }
        return yard;
    }
    private static void Place(CourtyardModel yard, Vector2 desired)
    {
        int best=-1;float distance=float.MaxValue;
        for(int p=0;p<CourtyardGrid.AnchorCount;p++)if(yard.CanTargetPlot(p))
        {float d=(CourtyardModel.PlotCenter(p)-desired).sqrMagnitude;if(d<distance){best=p;distance=d;}}
        if(best<0||!yard.TryTargetPlot(best))throw new Exception("No valid fixture placement");
    }
    [MenuItem("Window/Raccoon Row/Outfit Review/Playable New Recruit")]
    public static void Playable()
    {
        var view=UnityEngine.Object.FindFirstObjectByType<CourtyardView>();if(!EditorApplication.isPlaying||view==null)throw new Exception("Enter Courtyard Play Mode first");
        Prop(view,"Model",Fixture());typeof(CourtyardView).GetField("paused",Private).SetValue(view,false);
        for(int i=0;i<3;i++){var actor=view.Model.ResidentAt(i);Prop(actor,"Position",new Vector2(80+i*100,340+i*25));Prop(actor,"Activity",CourtyardModel.Activity.Roam);Age(actor,-120);}
        Debug.Log("RR_OUTFIT_PLAYABLE disposable new recruit, normal update/input");
    }
    [MenuItem("Window/Raccoon Row/Outfit Review/Capture Outfit Sequences")]
    public static void Capture()
    {
        if(!EditorApplication.isPlaying)throw new Exception("Enter Courtyard Play Mode first");
        var go=new GameObject("Outfit review") {hideFlags=HideFlags.HideAndDontSave};
        go.AddComponent<DumpsterDynasty.Editor.ArtReviewCaptureRunner>().StartCoroutine(new OutfitReviewCapture().Run(go));
    }
    private IEnumerator Save(string name)
    {
        yield return new WaitForEndOfFrame();var t=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        t.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);t.Apply();File.WriteAllBytes(Path.Combine(Root,name+".png"),t.EncodeToPNG());UnityEngine.Object.Destroy(t);
    }
    private IEnumerator Run(GameObject host)
    {
        Directory.CreateDirectory(Root);view=UnityEngine.Object.FindFirstObjectByType<CourtyardView>();var original=view.Model;
        Set("paused",true);Call("CancelResidentGesture");Set("buildOpen",false);Set("selectedBuilding",Enum.ToObject(typeof(CourtyardView).GetNestedType("BuildingSelection",BindingFlags.NonPublic),0));
        try
        {
            var legacy=Fixture(true);Prop(view,"Model",legacy);Set("collectionOpen",true);Set("collectionCrew",true);Call("OpenRosterResident",2);yield return Save("legacy-purple-roster");
            for(int combo=0;combo<4;combo++)
            {
                var yard=Fixture();Prop(view,"Model",yard);yard.TrySetOutfit(2,CourtyardOutfits.Shared,combo==2||combo==3?"":CourtyardOutfits.Bandana,combo==1||combo==3?"":CourtyardOutfits.Backpack);
                Set("collectionOpen",true);Call("OpenRosterResident",2);yield return Save("roster-"+combo);Set("collectionOpen",false);
                var actor=yard.ResidentAt(2);
                for(int face=0;face<2;face++)for(int pose=0;pose<20;pose++)
                {
                    Call("CancelResidentGesture");Prop(actor,"Position",new Vector2(275,440));Prop(actor,"Activity",CourtyardModel.Activity.Roam);Age(actor,0);Prop(actor,"WalkVelocity",Vector2.zero);
                    ((bool[])typeof(CourtyardView).GetField("projectedFacesLeft",Private).GetValue(view))[2]=face==1;
                    if(pose>=1&&pose<=4){Prop(actor,"WalkVelocity",new Vector2(face==1?-20:20,0));Prop(actor,"WalkAge",(pose-1)/4f+.02f);}
                    if(pose>=5&&pose<=7){Prop(actor,"Position",CourtyardModel.SortApproach(yard.SortPlot));Prop(actor,"Activity",CourtyardModel.Activity.Sort);Prop(yard,"SortFlipped",face==1);Age(actor,new[]{0f,.52f,1.08f}[pose-5]);}
                    if(pose==8){Prop(actor,"Position",CourtyardModel.NestSpot(2));Prop(actor,"Activity",CourtyardModel.Activity.Rest);}
                    if(pose==9){Prop(actor,"Activity",CourtyardModel.Activity.EatCookie);}
                    if(pose>=10)
                    {
                        typeof(CourtyardModel).GetMethod("TryBeginResidentInteraction",Private).Invoke(yard,new object[]{2});
                        int f=pose-10;string state=f<3?"Tap":f<7?"Held":"Drop";
                        Set("residentGesture",Enum.Parse(typeof(CourtyardView).GetNestedType("ResidentGesture",BindingFlags.NonPublic),state));Set("gestureSlot",2);Set("residentFacesLeft",face==1);Set("tapFrame",f);Set("residentGround",CourtyardProjection.ToScreen(actor.Position));
                        Set("residentGestureStart",Time.unscaledTime-(f<3?0:f<7?(f-3)/3f+.03f:(f-7)*(float)typeof(CourtyardView).GetField("DropFrameSeconds", BindingFlags.NonPublic | BindingFlags.Static).GetRawConstantValue()+.03f));
                    }
                    yield return Save($"outfit-{combo}-{face}-{pose:D2}");
                }
            }
            Debug.Log("RR_OUTFIT_CAPTURE_PASS 165 actual 360x640 portrait frames; posed renderer, not native touch; "+Root);
        }
        finally{Call("CancelResidentGesture");Prop(view,"Model",original);Set("collectionOpen",false);Set("paused",false);UnityEngine.Object.Destroy(host);}
    }
}
