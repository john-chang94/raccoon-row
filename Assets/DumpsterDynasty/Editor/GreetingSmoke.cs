using System;
using System.IO;
using System.Linq;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

public static class GreetingSmoke
{
    const BindingFlags P = BindingFlags.Instance | BindingFlags.NonPublic;
    static readonly long Now = new DateTime(2026,12,13,12,0,0,DateTimeKind.Utc).Ticks;
    static string root;
    static void Check(bool yes,string text) { if (!yes) throw new Exception(text); }
    static object Call(CourtyardModel m,string name,params object[] a) => typeof(CourtyardModel).GetMethod(name,P).Invoke(m,a);
    static void Field(CourtyardModel m,string name,object v) => typeof(CourtyardModel).GetField(name,P).SetValue(m,v);
    static bool Any(CourtyardModel m) => Enumerable.Range(0,m.CrewCount).Any(m.IsGreeting);
    static void Actor(CourtyardModel.Raccoon r,string name,object value) => typeof(CourtyardModel.Raccoon).GetProperty(name).SetValue(r,value);
    public static CourtyardModel Pair(int first,int second,bool mirror=false)
    {
        var m=KeepsakeSmoke.Seed(false);
        for(int i=0;i<3;i++) { Actor(m.ResidentAt(i),"Position",CourtyardModel.NestSpot(i));Actor(m.ResidentAt(i),"Activity",CourtyardModel.Activity.Rest); }
        Vector2 p=new Vector2(300,490),q=new Vector2(365,470);
        foreach(int i in new[]{first,second}) {
            var r=m.ResidentAt(i);bool near=(i==first)!=mirror;Vector2 v=near?p:q;
            Actor(r,"Position",v);Actor(r,"Activity",CourtyardModel.Activity.Roam);
            typeof(CourtyardModel.Raccoon).GetField("Age",P).SetValue(r,2f);
            typeof(CourtyardModel.Raccoon).GetField("PreviousStep",P).SetValue(r,v+(near?Vector2.left:Vector2.right));
            typeof(CourtyardModel.Raccoon).GetMethod("UpdateWalk",P).Invoke(r,new object[]{.025f});
        }
        Field(m,"greetingWait",new float[3]);Field(m,"nextGreetingPair",first);
        Call(m,"NoticeGreeting");Check(m.IsGreeting(first)&&m.IsGreeting(second),"Pair fixture did not meet real encounter rules");
        return m;
    }
    static void Natural()
    {
        foreach(bool found in new[]{false,true}) foreach(bool mirror in new[]{false,true}) {
            var m=KeepsakeSmoke.Seed(found,36,8,mirror);string before=JsonUtility.ToJson(m.Capture(Now));int rev=m.ProgressRevision;
            int[] counts=new int[3];bool[] was=new bool[3];int keepsakes=0;float last=-100;int starts=0;
            for(int n=0;n<24000;n++) {
                var old=Enumerable.Range(0,3).Select(i=>m.ResidentAt(i).Position).ToArray();m.Tick(.025f);
                int count=Enumerable.Range(0,3).Count(m.IsGreeting);Check(count==0||count==2,"Unpaired greeting");
                if(count>0&&!was.Any(x=>x)) {Check(n*.025f-last>40,"Repeated/synchronized greeting");last=n*.025f;starts++;File.AppendAllText(root+"/natural.csv",found+","+mirror+","+(n*.025f)+","+string.Join(";",Enumerable.Range(0,3).Where(m.IsGreeting))+"\n");}
                for(int i=0;i<3;i++) {
                    if(m.IsGreeting(i)&&!was[i])counts[i]++;
                    if(m.IsGreeting(i)) Check((m.ResidentAt(i).Activity==CourtyardModel.Activity.Roam||m.ResidentAt(i).Activity==CourtyardModel.Activity.WalkToNest)&&!m.IsTraveling(i)&&m.Navigation.OpenFloor(m.ResidentAt(i).Position),"Busy/blocked greeting");
                    Check(m.Navigation.ForResident(i,old[i],m.ResidentAt(i).Position).Clear(old[i],m.ResidentAt(i).Position),"Greeting changed route clearance");
                    if(m.ResidentAt(i).Activity==CourtyardModel.Activity.InspectKeepsake)keepsakes++;
                    was[i]=m.IsGreeting(i);
                }
            }
            Check(starts>0,"No natural encounters");Check(m.SnacksTaken>0&&m.ItemsSorted>0,"Work/rest starved");Check(!found||keepsakes>0,"Keepsake starved");
            Check(JsonUtility.ToJson(m.Capture(Now))==before&&rev==m.ProgressRevision,"Greeting changed durable progress");
            Debug.Log($"RR_GREETING_NATURAL_PASS found={found} mirror={mirror} 600s encounters={starts} residentCounts={string.Join(",",counts)} keepsakeFrames={keepsakes}");
        }
    }
    static void Lifecycle()
    {
        int cases=0;
        for(int first=0;first<3;first++)for(int second=0;second<3;second++)if(first!=second)
        foreach(bool mirror in new[]{false,true})foreach(bool homeward in new[]{false,true})foreach(int target in new[]{first,second})
        foreach(string action in new[]{"pickup","dispatch","placement","reload","traffic","completion","keepsake"}) {
            var m=Pair(first,second,mirror);if(homeward){Actor(m.ResidentAt(first),"Activity",CourtyardModel.Activity.WalkToNest);Actor(m.ResidentAt(second),"Activity",CourtyardModel.Activity.WalkToNest);}var a=m.ResidentAt(first);var b=m.ResidentAt(second);var pa=a.Position;var pb=b.Position;
            string saved=JsonUtility.ToJson(m.Capture(Now));float age=a.ActivityAge;for(int n=0;n<20;n++)m.Tick(.025f);
            Check(Any(m)&&a.Position==pa&&b.Position==pb&&a.ActivityAge==age,"Pause changed routine/feet");
            Check(m.GreetingFacesLeft(first)!=m.GreetingFacesLeft(second)&&Mathf.Abs(m.GreetingAge(first)-m.GreetingAge(second)-.4f)<.001f,"Not a staggered mutual reply");
            if(action=="pickup") {Check((bool)Call(m,"TryBeginResidentInteraction",target)&&!Any(m),"Pickup did not clear both immediately");Check((bool)Call(m,"TryLandResident",m.ResidentAt(target).Position),"Legal landing failed");Call(m,"EndResidentInteraction");}
            else if(action=="dispatch") {Field(m,"nextTravelSlot",target);Check(m.CanStartScavenge&&m.TryStartScavenge()&&m.TravelSlot==target&&!Any(m),"Dispatch delayed/failed to clear both");}
            else if(action=="placement") {Check(m.BeginMoveSort()&&!Any(m),"Placement not immediate");m.CancelPlacement();}
            else if(action=="reload") {var store=new CourtyardSaveStore(root+"/reload-"+(cases));store.Write(m.Capture(Now));m=CourtyardModel.Restore(store.Load().Snapshot,Now,()=>throw new Exception("Rerolled"));Check(!Any(m)&&JsonUtility.ToJson(m.Capture(Now))==saved,"Pose persisted/progress changed");}
            else if(action=="traffic") {int third=3-first-second;Actor(m.ResidentAt(third),"Position",pa+Vector2.right*20);m.Tick(.025f);Check(!Any(m),"Traffic did not yield");}
            else if(action=="keepsake") {var snap=m.Capture(Now);snap.hasClothespin=true;m=CourtyardModel.Restore(snap,Now,()=>1);Field(m,"greetingFirst",first);Field(m,"greetingSecond",second);Field(m,"keepsakeWait",new float[3]);m.Tick(.025f);Check(!Any(m),"Keepsake availability lost");}
            else {for(int n=0;n<58;n++)m.Tick(.025f);Check(!Any(m)&&a.ActivityAge>=age&&a.ActivityAge<age+.1f,"Routine restart/stuck completion");}
            Call(m,"NoticeGreeting");Check(!Any(m),"Immediately repeated interrupted greeting");cases++;
        }
        Debug.Log("RR_GREETING_LIFECYCLE_PASS cases="+cases+" ordered pairs, both facings/participants, immediate pickup/dispatch/placement, traffic, keepsake, reload and completion");
    }
    static void Unavailable()
    {
        foreach(CourtyardModel.Activity activity in Enum.GetValues(typeof(CourtyardModel.Activity)))if(activity!=CourtyardModel.Activity.Roam&&activity!=CourtyardModel.Activity.WalkToNest) {
            var m=Pair(0,2);Call(m,"CancelGreeting");Field(m,"greetingWait",new float[3]);Actor(m.ResidentAt(2),"Activity",activity);Call(m,"NoticeGreeting");Check(!Any(m),"Busy resident greeted: "+activity);
        }
        var solo=KeepsakeSmoke.Seed();Check(solo.TryStartScavenge()&&solo.TryStartDestination(CourtyardBalance.BacklotId),"Two dispatches failed");
        for(int n=0;n<100;n++){solo.Tick(.025f);Check(!Any(solo),"Greeted without second free resident");}
        var blocked=Pair(0,2);Call(blocked,"CancelGreeting");Field(blocked,"greetingWait",new float[3]);Actor(blocked.ResidentAt(0),"Position",CourtyardModel.NestSpot(0));Call(blocked,"NoticeGreeting");Check(!Any(blocked),"Greeted inside Nest");
        Debug.Log("RR_GREETING_UNAVAILABLE_PASS busy routines, absent partner, Nest ground");
    }
    static void Pose()
    {
        for(int n=-40;n<=190;n++) {
            CourtyardView.EvaluateGreetingPose(n*.01f,false,out var s,out var e,out var p);
            CourtyardView.EvaluateGreetingPose(n*.01f,true,out var ms,out var me,out var mp);
            Check(Mathf.Abs(Vector2.Distance(s,e)-8)<.001f&&Mathf.Abs(Vector2.Distance(e,p)-8)<.001f&&Vector2.Distance(s,p)<13,"Arm reach/length");
            Check((ms-new Vector2(-s.x,s.y)).sqrMagnitude<.001f&&(me-new Vector2(-e.x,e.y)).sqrMagnitude<.001f&&(mp-new Vector2(-p.x,p.y)).sqrMagnitude<.001f,"Mirror anatomy");
        }
        Debug.Log("RR_GREETING_POSE_PASS 231 times x 2 facings, rigid 8+8 bent arm; visual acceptance separate");
    }
    public static void Run()
    {
        try {var args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"-rr-greeting-evidence");Check(Application.isBatchMode&&at>=0,"Use explicit isolated evidence path");root=args[at+1];Check(!Directory.Exists(root),"Fresh evidence required");Directory.CreateDirectory(root);Pose();Lifecycle();Unavailable();Natural();Debug.Log("RR_GREETING_PASS");EditorApplication.Exit(0);}
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
