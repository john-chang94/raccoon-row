using System;
using System.IO;
using System.Linq;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

public static class KeepsakeSmoke
{
    const BindingFlags P = BindingFlags.Instance | BindingFlags.NonPublic;
    static readonly long Now = new DateTime(2026,12,12,12,0,0,DateTimeKind.Utc).Ticks;
    static string root;
    static void Check(bool b, string text) { if (!b) throw new Exception(text); }
    static bool Inspect(CourtyardModel m,int i) => m.ResidentAt(i).Activity == CourtyardModel.Activity.InspectKeepsake;
    static object Call(CourtyardModel m,string name,params object[] args) => typeof(CourtyardModel).GetMethod(name,P).Invoke(m,args);
    public static CourtyardModel Seed(bool found=true,int stash=36,int sort=8,bool flip=false)
    {
        var s = new CourtyardSnapshot { version=2,savedUtcTicks=Now,scrap=20,stashPlot=stash,sortPlot=sort,
            sortFlipped=flip,stashFlipped=flip,nestUpgraded=true,recruited=true,trips=2,outfitVersion=1,outfits=CourtyardOutfits.LegacyRoster() };
        var m=CourtyardModel.Restore(s,Now,()=>1);s=m.Capture(Now);s.hasClothespin=s.clothespinUnread=found;
        Check(CourtyardSaveStore.IsValid(s),"Invalid keepsake seed");return CourtyardModel.Restore(s,Now,()=>1);
    }
    static void Until(CourtyardModel m,Func<bool> done,string message)
    { for(int i=0;i<30000&&!done();i++)m.Tick(.025f);Check(done(),"Timeout: "+message); }
    static void Natural()
    {
        foreach(bool found in new[]{false,true})foreach(bool flip in new[]{false,true})
        {
            var m=Seed(found,36,8,flip);string before=JsonUtility.ToJson(m.Capture(Now));int revision=m.ProgressRevision;
            int[] visits=new int[3];bool[] was=new bool[3];float[] last={-100,-100,-100};int activeFrames=0;
            for(int step=0;step<24000;step++)
            {
                var pos=Enumerable.Range(0,3).Select(i=>m.ResidentAt(i).Position).ToArray();m.Tick(.025f);int simultaneous=0;
                for(int i=0;i<3;i++)
                {
                    bool inspecting=Inspect(m,i);if(inspecting){simultaneous++;activeFrames++;Check(found,"Before-discovery activity");Check(m.Navigation.OpenFloor(m.ResidentAt(i).Position),"Kept prop inside furniture");Check(pos[i]==m.ResidentAt(i).Position,"Inspecting feet moved");}
                    if(inspecting&&!was[i]){float time=step*.025f;Check(time-last[i]>=35,"Not occasional");last[i]=time;visits[i]++;File.AppendAllText(root+"/natural.csv",found+","+flip+","+time+","+i+","+m.ResidentAt(i).Position+"\n");}
                    Check(m.Navigation.ForResident(i,pos[i],m.ResidentAt(i).Position).Clear(pos[i],m.ResidentAt(i).Position),"Crossed furniture");was[i]=inspecting;
                }
                Check(simultaneous<=1,"Synchronized curiosity");
            }
            Check(found?visits.All(x=>x>=2):visits.All(x=>x==0),"Missing natural resident coverage: "+string.Join(",",visits));
            Check(JsonUtility.ToJson(m.Capture(Now))==before&&m.ProgressRevision==revision,"Leisure mutated durable state");
            Check(m.ItemsSorted>0&&m.SnacksTaken>0,"Leisure starved routines");
            Debug.Log($"RR_KEEPSAKE_NATURAL_PASS found={found} mirror={flip} 600s visits={string.Join(",",visits)} activeFrames={activeFrames} no progress/receipt/unread changes");
        }
    }
    static void Interruptions()
    {
        for(int slot=0;slot<3;slot++)foreach(string action in new[]{"dispatch","pickup","reload","placement","traffic"})
        {
            var m=Seed();Until(m,()=>Inspect(m,slot)&&m.ResidentAt(slot).ActivityAge>.8f,"natural hold "+slot);
            var resident=m.ResidentAt(slot);var position=resident.Position;var before=m.Capture(Now);string json=JsonUtility.ToJson(before);
            if(action=="dispatch")
            {
                typeof(CourtyardModel).GetField("nextTravelSlot",P).SetValue(m,slot);
                Check(m.CanStartScavenge&&m.TryStartScavenge()&&m.TravelSlot==slot&&!Inspect(m,slot),"Dispatch delayed/retained prop");
                Check(resident.Position==position,"Dispatch teleported");
                Until(m,()=>m.ScavengeStage==CourtyardModel.TripStage.None,"return after interruption");
                Check(m.Scrap==before.scrap+4&&m.CompletedTrips==before.trips+1&&m.HasClothespin&&m.IsClothespinUnread,"Interrupted trip settlement changed");
            }
            else if(action=="pickup")
            {
                Check((bool)Call(m,"CanInteractWithResident",slot)&&(bool)Call(m,"TryBeginResidentInteraction",slot)&&!Inspect(m,slot),"Pickup blocked/kept prop");
                Check((bool)Call(m,"TryLandResident",resident.Position),"Original landing invalid");Call(m,"EndResidentInteraction");
                Check(JsonUtility.ToJson(m.Capture(Now))==json,"Pickup changed progress");
            }
            else if(action=="reload")
            {
                var store=new CourtyardSaveStore(root+"/reload-"+slot);store.Write(before);var loaded=store.Load();
                Check(loaded.Status==CourtyardSaveStore.LoadStatus.Primary,"Save not readable");m=CourtyardModel.Restore(loaded.Snapshot,Now,()=>throw new Exception("Rerolled"));
                Check(Enumerable.Range(0,3).All(i=>!Inspect(m,i))&&JsonUtility.ToJson(m.Capture(Now))==json,"Pose persisted/ownership changed");
            }
            else if(action=="placement") { Check(m.BeginMoveSort(),"Move failed");m.Tick(.025f);Check(!Inspect(m,slot),"Placement retained pose");m.CancelPlacement(); }
            else {var other=m.ResidentAt((slot+1)%3);typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(other,resident.Position+new Vector2(30,0));m.Tick(.025f);Check(!Inspect(m,slot),"Did not yield to nearby traffic");}
            Debug.Log("RR_KEEPSAKE_INTERRUPT_PASS resident="+slot+" action="+action);
        }
    }
    static void Pose()
    {
        for(int frame=0;frame<=320;frame++)
        {
            float t=frame*.01f;
            CourtyardView.EvaluateKeepsakePose(t,false,out var s,out var e,out var p,out float angle);
            CourtyardView.EvaluateKeepsakePose(t,true,out var ms,out var me,out var mp,out float ma);
            Check(Mathf.Abs(Vector2.Distance(s,e)-8)<.001f&&Mathf.Abs(Vector2.Distance(e,p)-8)<.001f,"Stretched limb");
            Check(Vector2.Distance(s,p)<10,"Straight reach silhouette");
            Check((ms-new Vector2(-s.x,s.y)).sqrMagnitude<.001f&&(me-new Vector2(-e.x,e.y)).sqrMagnitude<.001f&&(mp-new Vector2(-p.x,p.y)).sqrMagnitude<.001f&&Mathf.Abs(ma+angle)<.001f,"Facing changed anatomy");
        }
        Debug.Log("RR_KEEPSAKE_POSE_PASS 321 samples x 2 facings; fixed 8+8 segments, shoulder-paw below 10; visual review still required");
    }
    public static void Run()
    {
        try {string[] a=Environment.GetCommandLineArgs();int at=Array.IndexOf(a,"-rr-keepsake-evidence");Check(Application.isBatchMode&&at>=0,"Fresh isolated batch evidence required");root=a[at+1];Check(!Directory.Exists(root),"Evidence already exists");Directory.CreateDirectory(root);Pose();Natural();Interruptions();Debug.Log("RR_KEEPSAKE_PASS");EditorApplication.Exit(0);}
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
