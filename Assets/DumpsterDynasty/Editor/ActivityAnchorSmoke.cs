using System;
using System.IO;
using System.Linq;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

// Existing activity states are the reservations. Exercise their lifecycle before
// introducing another ledger that could disagree with them.
public static class ActivityAnchorSmoke
{
    const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
    static readonly long Now=new DateTime(2026,12,12,12,0,0,DateTimeKind.Utc).Ticks;
    static string root; static int segments,cases;
    static void Check(bool value,string message){if(!value)throw new Exception(message);}
    static object Call(CourtyardModel m,string name,params object[] args)=>typeof(CourtyardModel).GetMethod(name,Private).Invoke(m,args);
    static int Slot(CourtyardModel m,CourtyardModel.Raccoon r)=>Enumerable.Range(0,m.CrewCount).First(i=>m.ResidentAt(i)==r);
    static void Save(string name,CourtyardModel m)=>File.WriteAllText(Path.Combine(root,name+".json"),JsonUtility.ToJson(m.Capture(Now),true));
    static CourtyardModel Seed(int stash,int sort,bool flip,bool upgraded=true)
    {
        var s=new CourtyardSnapshot{version=2,savedUtcTicks=Now,scrap=20,food=upgraded?0:1,trips=1,stashPlot=stash,sortPlot=sort,
            nestUpgraded=upgraded,recruited=upgraded,stashFlipped=flip,sortFlipped=flip,outfitVersion=1,outfits=CourtyardOutfits.LegacyRoster()};
        s.outfits[2]=CourtyardOutfits.Starter(2);s.outfits[2].neck=s.outfits[2].backpack="";
        Check(CourtyardSaveStore.IsValid(s),"Invalid seed");return CourtyardModel.Restore(s,Now,()=>0);
    }
    static bool Snack(CourtyardModel.Activity a)=>a==CourtyardModel.Activity.WalkToStash||a==CourtyardModel.Activity.PickUpCookie||a==CourtyardModel.Activity.CarryCookie||a==CourtyardModel.Activity.EatCookie;
    static bool Sort(CourtyardModel.Activity a)=>a==CourtyardModel.Activity.WalkToSort||a==CourtyardModel.Activity.Sort;
    static void Invariants(CourtyardModel m)
    {
        int snacks=0,sorts=0;
        for(int i=0;i<m.CrewCount;i++)
        {
            var r=m.ResidentAt(i);
            if(m.IsTraveling(i)){Check(m.SnackVisitor!=r&&m.SortVisitor!=r,"Traveler retained a furnishing claim");continue;}
            if(Snack(r.Activity))snacks++;if(Sort(r.Activity))sorts++;
            if(r.Activity==CourtyardModel.Activity.Sort)Check(r.Position==CourtyardModel.SortApproach(m.SortPlot),"Worker stayed at an old contact");
            if(r.Activity==CourtyardModel.Activity.PickUpCookie)Check(r.Position==CourtyardModel.CookiePickup(m.StashPlot),"Pickup stayed at an old contact");
            if(r.Activity==CourtyardModel.Activity.Rest)Check(r.Position==CourtyardModel.NestSpot(i),"Rest lost its resident-specific nook");
            Vector2? goal=null;
            if(r.Activity==CourtyardModel.Activity.WalkToStash)goal=CourtyardModel.CookiePickup(m.StashPlot);
            if(r.Activity==CourtyardModel.Activity.WalkToSort)goal=CourtyardModel.SortApproach(m.SortPlot);
            if(r.Activity==CourtyardModel.Activity.WalkToNest)goal=CourtyardModel.NestSpot(i);
            if(r.Activity==CourtyardModel.Activity.CarryCookie)goal=CourtyardModel.CookieSeat((int)typeof(CourtyardModel.Raccoon).GetField("CookiePlot",Private).GetValue(r));
            if(goal.HasValue)Check(!float.IsInfinity(m.Navigation.ForResident(i,r.Position,goal.Value).Route(r.Position,goal.Value,out _)),"Stranded approach: "+i+" "+r.Activity+" "+r.Position+" -> "+goal);
        }
        Check(snacks<=1&&sorts<=1,"Two residents claimed the same exclusive contact");
        Check(m.TripAt(0)==null||m.TripAt(1)==null||m.TripAt(0).ResidentSlot!=m.TripAt(1).ResidentSlot,"Double-booked traveler");
    }
    static void Tick(CourtyardModel m)
    {
        var pos=Enumerable.Range(0,m.CrewCount).Select(i=>m.ResidentAt(i).Position).ToArray();
        m.Tick(.025f);Invariants(m);
        for(int i=0;i<m.CrewCount;i++)
        {
            var next=m.ResidentAt(i).Position;
            if(m.IsTraveling(i)&&(pos[i].y<CourtyardNavigation.GateMouth.y||next.y<CourtyardNavigation.GateMouth.y))continue;
            Check(m.Navigation.ForResident(i,pos[i],next).Clear(pos[i],next),"Movement crossed current furniture: "+i+" "+pos[i]+" -> "+next);segments++;
        }
    }
    static void Until(CourtyardModel m,Func<bool> done,string label,int ticks=8000)
    {for(int i=0;i<ticks&&!done();i++)Tick(m);Check(done(),"Timeout: "+label);}
    static void Observe(CourtyardModel m,float seconds){for(int i=0;i<seconds/.025f;i++)Tick(m);}
    static int Target(CourtyardModel m,bool sort)
    {
        var current=CourtyardModel.PlotCenter(sort?m.SortPlot:m.StashPlot);
        return Enumerable.Range(0,CourtyardGrid.AnchorCount).OrderByDescending(p=>(CourtyardModel.PlotCenter(p)-current).sqrMagnitude).First(m.CanTargetPlot);
    }
    static void Moves()
    {
        foreach(var layout in new[]{new[]{15,8},new[]{36,8},new[]{36,11}})foreach(bool flip in new[]{false,true})
        foreach(var phase in new[]{CourtyardModel.Activity.WalkToStash,CourtyardModel.Activity.PickUpCookie,CourtyardModel.Activity.CarryCookie,CourtyardModel.Activity.EatCookie,CourtyardModel.Activity.WalkToSort,CourtyardModel.Activity.Sort,CourtyardModel.Activity.WalkToNest,CourtyardModel.Activity.Rest})
        {
            var m=Seed(layout[0],layout[1],flip);int actor=-1;
            Until(m,()=>{actor=Enumerable.Range(0,3).Where(i=>m.ResidentAt(i).Activity==phase).DefaultIfEmpty(-1).First();return actor>=0;},"natural "+phase);
            var resident=m.ResidentAt(actor);var position=resident.Position;bool sort=Sort(phase);int old=sort?m.SortPlot:m.StashPlot,money=m.Scrap;
            Check(sort?m.BeginMoveSort():m.BeginMoveStash(),"Begin move");var nav=m.Navigation;
            m.CancelPlacement();Check(m.Navigation==nav&&resident.Position==position&&resident.Activity==phase,"Cancel mutated routine");
            Check(sort?m.BeginMoveSort():m.BeginMoveStash(),"Begin again");int target=Target(m,sort);
            Check(m.TryTargetPlot(target)&&m.Scrap==money&&resident.Position==position,"Move charged or teleported resident");
            Check(!m.IsPlacing&&old!=target,"Move did not finish");Invariants(m);
            if(phase==CourtyardModel.Activity.PickUpCookie)Check(resident.Activity==CourtyardModel.Activity.WalkToStash,"Incomplete pickup retained old contact");
            if(sort)Check(resident.Activity==CourtyardModel.Activity.WalkToSort,"Sort move retained old pose");
            if(phase==CourtyardModel.Activity.CarryCookie||phase==CourtyardModel.Activity.EatCookie)
                Check((int)typeof(CourtyardModel.Raccoon).GetField("CookiePlot",Private).GetValue(resident)==old,"Carried cookie changed seats with moved Stash");
            string id=$"move-{layout[0]}-{flip}-{phase}";Save(id,m);int snacks=m.SnacksTaken,sorted=m.ItemsSorted;
            Observe(m,100);Check(m.SnacksTaken>snacks&&m.ItemsSorted>sorted,"Routine claim never released after "+id);
            var reload=CourtyardModel.Restore(m.Capture(Now),Now,()=>0);Invariants(reload);Observe(reload,60);
            Check(reload.StashPlot==m.StashPlot&&reload.SortPlot==m.SortPlot&&reload.SortFlipped==flip&&reload.OutfitAt(2).neck==""&&reload.OutfitAt(2).backpack=="","Reload changed layout/outfit");cases++;
        }
        Debug.Log("RR_ANCHOR_MOVES_PASS 48 natural-phase moves/cancels; carried cookie keeps old seat; no stale worker; reload/routine recovery");
    }
    static void UpgradeDispatchDrop()
    {
        var m=Seed(15,-1,false,false);int money=m.Scrap;var resting=m.ResidentAt(1);var pos=resting.Position;
        Check(m.TryUpgradeNest()&&m.Scrap==money-CourtyardModel.NestUpgradeCost&&resting.Position==pos&&resting.Activity==CourtyardModel.Activity.Rest,"Upgrade disturbed occupied nook");
        Check(m.TryRecruit(),"Recruit after existing upgrade");Observe(m,30);Check(m.CrewCount==3,"Capacity changed");
        foreach(bool reverse in new[]{false,true})foreach(bool flip in new[]{false,true})
        {
            m=Seed(15,8,flip);
            Until(m,()=>m.SortVisitor?.Activity==CourtyardModel.Activity.Sort,"natural busy Sort");
            var worker=m.SortVisitor;int slot=Slot(m,worker);float age=worker.ActivityAge;
            Check(!(bool)Call(m,"TryBeginResidentInteraction",slot),"Busy worker picked up");
            string first=reverse?CourtyardBalance.BacklotId:"back_alley",second=reverse?"back_alley":CourtyardBalance.BacklotId;
            Check(m.TryStartDestination(first)&&!m.IsTraveling(slot)&&m.SortVisitor==worker&&worker.ActivityAge==age,"Dispatch stole worker");
            Until(m,()=>m.CanStartDestination(second),"second eligible resident");Check(m.TryStartDestination(second),"second dispatch");
            long a=m.TripAt(0).Id,b=m.TripAt(1).Id;Check(!m.TryStartDestination(first)&&m.TripAt(0).Id==a&&m.TripAt(1).Id==b,"Busy trip replaced");
            Check(m.BeginMoveSort()&&m.TryTargetPlot(Target(m,true)),"Move with overlapping trips");
            Check(m.BeginMoveStash()&&m.TryTargetPlot(Target(m,false)),"Stash move with overlapping trips");
            Save("overlap-"+reverse+"-"+flip,m);Until(m,()=>m.ActiveTripCount==0,"both trips return");
            Check(m.CompletedTrips==3&&m.ReturnTrips==2&&m.ReturnDetails.Count==2,"Wrong overlap settlement");
            Until(m,()=>Enumerable.Range(0,3).Any(i=>(bool)Call(m,"CanInteractWithResident",i)),"free returned resident");
            int free=Enumerable.Range(0,3).First(i=>(bool)Call(m,"CanInteractWithResident",i));Check((bool)Call(m,"TryBeginResidentInteraction",free),"Pickup free returned resident");
            Vector2 landing=new Vector2(114,540);Check((bool)Call(m,"TryLandResident",landing),"Legal front-Nest drop rejected");Call(m,"EndResidentInteraction");
            int snacks=m.SnacksTaken,sorted=m.ItemsSorted;Observe(m,100);Check(m.SnacksTaken>snacks&&m.ItemsSorted>sorted,"Drop/return retained claim");cases++;
        }
        Debug.Log("RR_ANCHOR_DISPATCH_PASS occupied Nest upgrade/recruit; busy worker protection; both route orders/facings; move during overlap; legal drop and autonomous recovery");
    }
    public static void Run()
    {
        try
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-rr-anchor-evidence");Check(Application.isBatchMode&&index>=0,"Use explicit isolated evidence path");root=args[index+1];Check(!Directory.Exists(root),"Fresh evidence path required");Directory.CreateDirectory(root);
            Moves();UpgradeDispatchDrop();Debug.Log($"RR_ANCHOR_LIFECYCLE_PASS cases={cases} clearSegments={segments}");EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
