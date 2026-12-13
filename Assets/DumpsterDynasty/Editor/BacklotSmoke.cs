using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

public static class BacklotSmoke
{
    static readonly long Now=new DateTime(2026,12,12,12,0,0,DateTimeKind.Utc).Ticks;
    static string root;
    static void Check(bool b,string s) { if(!b)throw new Exception(s); }
    static void Until(CourtyardModel m,Func<bool> done,string s) { for(int i=0;i<7000&&!done();i++)m.Tick(.02f);Check(done(),"Timeout: "+s); }
    static void Wait(CourtyardModel m,float seconds) { for(int i=0;i<Mathf.RoundToInt(seconds/.02f);i++)m.Tick(.02f); }
    static CourtyardSnapshot Copy(CourtyardSnapshot s)=>JsonUtility.FromJson<CourtyardSnapshot>(JsonUtility.ToJson(s));
    static float NoRoll()=>throw new Exception("Restore rerolled a locked reward");
    static void Fixture(string name,CourtyardSnapshot s)=>File.WriteAllText(Path.Combine(root,name+".json"),JsonUtility.ToJson(s,true));
    static CourtyardModel Seed(bool cap=true)
    {
        var s=new CourtyardSnapshot { version=2,savedUtcTicks=Now,scrap=10,food=0,nestUpgraded=true,recruited=true,trips=1,stashPlot=36,sortPlot=11,stashFlipped=true,sortFlipped=true,outfitVersion=1,outfits=CourtyardOutfits.LegacyRoster() };
        s.outfits[2]=CourtyardOutfits.Starter(2);s.outfits[2].neck=s.outfits[2].backpack="";
        var m=CourtyardModel.Restore(s,Now,()=>1);
        if(!cap) { var c=m.Capture(Now);c.hasBottleCap=false;return CourtyardModel.Restore(c,Now,()=>1); }
        return m;
    }
    public static void Run()
    {
        try
        {
            string[] args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-rr-backlot-evidence");
            Check(Application.isBatchMode&&index>=0,"Provide isolated batch -rr-backlot-evidence");root=args[index+1];
            Check(!Directory.Exists(root)||Directory.GetFileSystemEntries(root).Length==0,"Fresh evidence directory required");Directory.CreateDirectory(root);
            Definitions();Concurrent();Simultaneous();LiveRoutes();Ownership();CorruptionAndSize();ReceiptPresentation();
            Debug.Log("RR_BACKLOT_PASS destinations, concurrent reservations, staggered/overlapping live and away settlements, v3 readback, legacy isolation, explicit finds, bare Pip, routes and bounded receipts");EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    static void ReceiptPresentation()
    {
        var method=typeof(CourtyardView).GetMethod("ReceiptReward",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static);
        foreach(var id in new[]{CourtyardBalance.FirstFindId,CourtyardBalance.ClothespinId,""})
        {
            var r=new TripReceipt{residentId="resident-3",destinationId=id==CourtyardBalance.ClothespinId?CourtyardBalance.BacklotId:"back_alley",scrap=4,count=2,findId=id,lastMissionId=5};
            string before=JsonUtility.ToJson(r),label=(string)method.Invoke(null,new object[]{r});
            Check(label.Contains("+4 Scrap")&&JsonUtility.ToJson(r)==before,"Receipt presentation changed paid data");
            Check(id==""?label.Contains("2 returns"):label.Contains(id==CourtyardBalance.ClothespinId?CourtyardBalance.ClothespinName:CourtyardBalance.FirstFindName),"Named discovery or count missing from receipt");
            Check(!label.Contains("new find"),"Receipt requires guessing which find returned");
        }
        Debug.Log("RR_RECEIPT_READABILITY_PASS named Cap/Clothespin and repeat-return amount/count, presentation never changes paid receipt");
    }
    static void Definitions()
    {
        var a=CourtyardBalance.BackAlley;var b=CourtyardBalance.Backlot;
        Check(a.Seconds==12&&a.RollScrap(0)==2&&a.RollScrap(.8f)==4,"Back Alley changed");
        Check(b.Seconds==24&&b.RollScrap(.79999f)==2&&b.RollScrap(.8f)==3&&b.RollScrap(1)==3,"Backlot prototype mismatch");
        Check(3f/24<2f/12,"Backlot can outfarm Alley");
        var fresh=new CourtyardModel();Check(!fresh.DestinationUnlocked(b.Id)&&!fresh.TryStartDestination(b.Id),"Backlot unlocked before Pip");
        Check(!fresh.TryStartDestination("pond")&&fresh.ActiveTripCount==0,"Unknown destination dispatched");
    }
    static void Concurrent()
    {
        foreach(bool reverse in new[]{false,true})
        {
            var m=Seed();string first=reverse?CourtyardBalance.BacklotId:"back_alley",second=reverse?"back_alley":CourtyardBalance.BacklotId;
            Check(m.TryStartDestination(first),"First dispatch failed");
            Until(m,()=>m.TripAt(reverse?1:0).Stage==CourtyardModel.TripStage.Scavenging,"first departure");Wait(m,4);
            Check(m.TryStartDestination(second),"Second concurrent dispatch failed");
            Check(m.ActiveTripCount==2&&m.TripAt(0).ResidentSlot!=m.TripAt(1).ResidentSlot,"Double-booked resident");
            foreach(var t in new[]{m.TripAt(0),m.TripAt(1)})
                Check(!(bool)typeof(CourtyardModel).GetMethod("CanInteractWithResident",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(m,new object[]{t.ResidentSlot}),"Traveler accepted a home gesture");
            long a=m.TripAt(0).Id,b=m.TripAt(1).Id;
            Check(!m.TryStartScavenge()&&!m.TryStartDestination(CourtyardBalance.BacklotId)&&m.TripAt(0).Id==a&&m.TripAt(1).Id==b,"Busy mission replaced");
            var s=m.Capture(Now);Check(CourtyardSaveStore.IsValid(s),"Invalid concurrent capture");Fixture("concurrent-"+reverse,s);
            float earliest=s.missions.Min(x=>x.remainingSeconds),latest=s.missions.Max(x=>x.remainingSeconds);
            foreach(double elapsed in new[]{2d,(double)earliest+.01,(double)latest+.01})
            {
                string label="order-"+reverse+"-elapsed-"+elapsed.ToString(System.Globalization.CultureInfo.InvariantCulture);
                var store=new CourtyardSaveStore(Path.Combine(root,label));store.Write(s);
                long time=Now+(long)(elapsed*TimeSpan.TicksPerSecond);var loaded=CourtyardModel.Restore(store.Load().Snapshot,time,NoRoll);
                int due=s.missions.Count(x=>x.remainingSeconds<=elapsed);int expected=s.missions.Where(x=>x.remainingSeconds<=elapsed).Sum(x=>x.lockedScrap);
                Check(loaded.ActiveTripCount==2-due&&loaded.Scrap==10+expected&&loaded.CompletedTrips==1+due,"Wrong staggered settlement "+label);
                Check(loaded.ReturnDetails.Count==due&&loaded.ReturnTripScrap==expected&&loaded.ReturnTrips==due,"Wrong receipt attribution");
                foreach(var r in loaded.ReturnDetails)Check(s.missions.Any(x=>x.id==r.lastMissionId&&x.destinationId==r.destinationId&&x.residentId==r.residentId&&x.lockedScrap==r.scrap),"Return associated with wrong trip");
                Check(loaded.StashPlot==36&&loaded.SortPlot==11&&loaded.StashFlipped&&loaded.SortFlipped&&loaded.OutfitAt(2).neck==""&&loaded.OutfitAt(2).backpack=="","Layout/bare Pip lost");
                store.Write(loaded.Capture(time));
                for(int n=0;n<4;n++){loaded=CourtyardModel.Restore(store.Load().Snapshot,time,NoRoll);store.Write(loaded.Capture(time));}
                Check(loaded.Scrap==10+expected&&loaded.ReturnTrips==due,"Repeated reopen credited twice");Fixture(label,loaded.Capture(time));
                loaded.ApplyAwayProgress(100);Check(loaded.Scrap==17&&loaded.CompletedTrips==3&&loaded.ActiveTripCount==0&&loaded.ReturnTrips==2,"Final locked hauls missing or doubled");
                Check(loaded.HasClothespin&&loaded.IsClothespinUnread&&!loaded.IsBottleCapUnread&&loaded.Food==0,"Discovery attributed to wrong route");
                loaded.MarkFindsSeen();loaded.AcknowledgeReturn();store.Write(loaded.Capture(time));loaded=CourtyardModel.Restore(store.Load().Snapshot,time,NoRoll);
                Check(!loaded.HasReturnSummary&&!loaded.HasUnreadFind&&loaded.HasClothespin,"Receipt/find ack did not persist");
            }
        }
        Debug.Log("RR_BACKLOT_STAGGER_PASS both dispatch orders; before/either/both due; repeated reopening; per-resident/destination attribution; bare Pip and moved mirrored furnishings");
    }
    static void Simultaneous()
    {
        var m=Seed();m.TryStartScavenge();m.TryStartDestination(CourtyardBalance.BacklotId);var s=m.Capture(Now);
        foreach(var t in s.missions){t.remainingSeconds=6;t.dueUtcTicks=Now+6*TimeSpan.TicksPerSecond;}
        s.tripSeconds=6;
        var reversed=Copy(s);Array.Reverse(reversed.missions);
        var a=CourtyardModel.Restore(s,Now+6*TimeSpan.TicksPerSecond,NoRoll);
        var b=CourtyardModel.Restore(reversed,Now+6*TimeSpan.TicksPerSecond,NoRoll);
        Check(a.Scrap==17&&b.Scrap==17&&a.ReturnDetails.Select(x=>x.lastMissionId).SequenceEqual(b.ReturnDetails.Select(x=>x.lastMissionId)),"Same-time settlements depend on array order");
        var backward=CourtyardModel.Restore(s,Now-TimeSpan.TicksPerHour,NoRoll);
        Check(backward.Scrap==10&&backward.ActiveTripCount==2&&backward.TripAt(0).Remaining==6,"Backward clock credited or advanced trips");
        Fixture("simultaneous-settled",a.Capture(Now+6*TimeSpan.TicksPerSecond));
    }
    static void LiveRoutes()
    {
        int checkedSegments=0;
        foreach(int stash in new[]{8,36})foreach(bool flip in new[]{false,true})
        {
            var state=Seed().Capture(Now);state.stashPlot=stash;state.sortFlipped=flip;
            var m=CourtyardModel.Restore(state,Now,()=>0);
            var r=m.ResidentAt(2);typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(r,new Vector2(203.0099f,472.041f));
            typeof(CourtyardModel).GetField("nextTravelSlot",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(m,2);
            Check(m.TryStartScavenge()&&m.TravelSlot==2&&m.TryStartDestination(CourtyardBalance.BacklotId),"Boundary concurrency dispatch failed");
            for(int tick=0;tick<5000&&m.ActiveTripCount>0;tick++)
            {
                var before=Enumerable.Range(0,3).Select(i=>m.ResidentAt(i).Position).ToArray();
                var visible=Enumerable.Range(0,3).Select(m.IsResidentVisible).ToArray();m.Tick(.01667f);
                for(int i=0;i<3;i++)
                {
                    Vector2 after=m.ResidentAt(i).Position;
                    if(!visible[i]||!m.IsResidentVisible(i)||before[i].y<CourtyardNavigation.GateMouth.y||after.y<CourtyardNavigation.GateMouth.y)continue;
                    Check(m.Navigation.ForResident(i,before[i],after).Clear(before[i],after),"Concurrent route crossed obstruction");checkedSegments++;
                }
            }
            Check(m.ActiveTripCount==0&&m.CompletedTrips==3&&m.Scrap==14&&m.ReturnDetails.Count==2,"Live concurrent returns stalled/miscredited");
            Check(m.ResidentAt(2)!=null&&m.OutfitAt(2).neck=="","Live state lost Pip");Fixture("live-layout-"+stash+"-"+flip,m.Capture(Now));
        }
        Debug.Log("RR_BACKLOT_ROUTE_PASS "+checkedSegments+" traversed segments; moved layouts, legacy Sort facings, exact Nest handoff boundary, independent live returns");
    }
    static void Ownership()
    {
        var m=Seed(false);Check(m.TryStartDestination(CourtyardBalance.BacklotId),"Backlot explicit-ownership fixture failed");m.ApplyAwayProgress(24);
        Check(m.HasClothespin&&!m.HasBottleCap&&m.Food==0,"Backlot inferred Cap/Food from total trips");
        var reload=CourtyardModel.Restore(m.Capture(Now),Now,()=>1);Check(!reload.HasBottleCap,"v3 inferred Cap on reload");
        reload.MarkFindsSeen();reload.AcknowledgeReturn();Check(reload.TryStartDestination(CourtyardBalance.BacklotId),"Repeat Backlot failed");reload.ApplyAwayProgress(24);
        Check(reload.HasClothespin&&!reload.HasUnreadFind&&reload.ReturnDetails.Single().findId==""&&reload.Food==0,"Duplicate unique find or progression grant");
        Fixture("explicit-clothespin-without-cap",reload.Capture(Now));
    }
    static void CorruptionAndSize()
    {
        var m=Seed();m.TryStartScavenge();m.TryStartDestination(CourtyardBalance.BacklotId);var good=m.Capture(Now);
        foreach(Action<CourtyardSnapshot> corrupt in new Action<CourtyardSnapshot>[] {
            s=>s.missions[1].residentId=s.missions[0].residentId,s=>s.missions[1].id=s.missions[0].id,
            s=>s.missions[1].destinationId=s.missions[0].destinationId,s=>s.missions[0].lockedScrap=99,
            s=>s.missions[1].remainingSeconds=25,s=>s.missions[1].dueUtcTicks=Now-1,s=>s.nextMissionId=1,
            s=>s.missions[1].findId="blue_bottle_cap",s=>s.tripScrap=0,s=>s.missions=null })
        {var bad=Copy(good);corrupt(bad);Check(!CourtyardSaveStore.IsValid(bad),"Invalid concurrent wire state accepted");}
        // Target maximum: six current resident/destination receipts plus one migrated legacy receipt,
        // two active trips, outfits, placements and both discoveries. Bounded aggregation never grows a journal.
        var target=Copy(good);target.hasClothespin=true;target.hasBottleCap=true;target.returnFoundBottleCap=true;target.nextMissionId=100;
        var rows=new System.Collections.Generic.List<TripReceipt>{new TripReceipt{destinationId="back_alley",residentId="",scrap=4,count=1,findId="blue_bottle_cap"}};
        long id=10;foreach(string d in new[]{"back_alley",CourtyardBalance.BacklotId})for(int slot=1;slot<=3;slot++)rows.Add(new TripReceipt{destinationId=d,residentId="resident-"+slot,scrap=2,count=1,lastMissionId=id++});
        foreach(var mission in target.missions)mission.findId="";
        target.receipts=rows.ToArray();target.returnTripScrap=16;target.returnTrips=7;target.trips=7;target.returnAwayScrap=12;
        Check(CourtyardSaveStore.IsValid(target),"Maximum intended payload invalid");int size=Encoding.UTF8.GetByteCount(JsonUtility.ToJson(target));Check(size<=CourtyardSaveStore.MaxSnapshotBytes,"Target payload too large: "+size);
        var store=new CourtyardSaveStore(Path.Combine(root,"max-payload"));store.Write(target);Check(JsonUtility.ToJson(store.Load().Snapshot)==JsonUtility.ToJson(target),"Canonical readback differed");Fixture("maximum-target-payload",target);
        var bytes=File.ReadAllBytes(Path.Combine(root,"max-payload/courtyard.json"));target.outfitVersion=0;target.outfits[0].name=new string('x',5000);
        try{store.Write(target);throw new Exception("Oversized write succeeded");}catch(IOException){}
        Check(bytes.SequenceEqual(File.ReadAllBytes(Path.Combine(root,"max-payload/courtyard.json"))),"Oversized write replaced prior primary");
        var future=Copy(good);future.version=4;string dir=Path.Combine(root,"future");Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"courtyard.json"),JsonUtility.ToJson(future));
        Check(new CourtyardSaveStore(dir).Load().Status==CourtyardSaveStore.LoadStatus.NewerVersion,"Future schema protection lost");
        Debug.Log("RR_BACKLOT_WIRE_PASS maximum current payload="+size+" bytes / 4096; canonical readback; oversized preservation; duplicates/corruption/future rejected");
    }
}
