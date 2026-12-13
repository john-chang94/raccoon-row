using System;
using System.IO;
using System.Linq;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

public static class GateReservationSmoke
{
    static readonly long Now=new DateTime(2026,12,12,12,0,0,DateTimeKind.Utc).Ticks;
    static readonly FieldInfo Reservation=typeof(CourtyardModel).GetField("gateReservation",BindingFlags.NonPublic|BindingFlags.Instance);
    static string root;static int cases,frames,reloads;
    static void Check(bool value,string message){if(!value)throw new Exception(message);}
    static CourtyardModel Seed(bool reverse)
    {
        var s=new CourtyardSnapshot{version=2,savedUtcTicks=Now,scrap=20,stashPlot=36,sortPlot=8,sortFlipped=reverse,nestUpgraded=true,recruited=true,trips=1};
        var m=CourtyardModel.Restore(s,Now,()=>0);
        Check(m.TryStartDestination(reverse?"back_alley":CourtyardBalance.BacklotId)&&m.TryStartDestination(reverse?CourtyardBalance.BacklotId:"back_alley"),"Dispatch seed failed");return m;
    }
    static void Exclusive(CourtyardModel m)
    {
        int inPassage=Enumerable.Range(0,m.CrewCount).Count(i=>m.IsTraveling(i)&&m.IsResidentVisible(i)&&m.ResidentAt(i).Position.y<CourtyardNavigation.GateMouth.y);
        Check(inPassage<=1,"Two visible residents occupy the exclusive gate passage");
        var claim=Reservation.GetValue(m);for(int i=0;i<5;i++){float opening=m.GateOpening;Check(opening>=0&&opening<=1,"Gate angle invalid");}
        Check(ReferenceEquals(claim,Reservation.GetValue(m)),"Rendering changed gate ownership");frames++;
    }
    static void Finish(CourtyardModel m,float step)
    {
        for(int n=0;n<6000&&m.ActiveTripCount>0;n++){m.Tick(step);Exclusive(m);}
        Check(m.ActiveTripCount==0&&m.CompletedTrips==3&&m.Scrap==24&&m.ReturnTrips==2,"Queue did not settle each locked reward once");
        Check(Reservation.GetValue(m)==null,"Settled trip kept the gate claim");
    }
    public static void Run()
    {
        try
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-rr-gate-evidence");Check(Application.isBatchMode&&index>=0,"Explicit isolated evidence path required");root=args[index+1];Check(!Directory.Exists(root),"Fresh evidence path required");Directory.CreateDirectory(root);
            foreach(bool reverse in new[]{false,true})foreach(float gap in new[]{0f,.1f,.35f,.525f,.8f,1.2f})foreach(float step in new[]{.01667f,.025f,.1f})
            {
                var s=Seed(reverse).Capture(Now);foreach(var t in s.missions){t.phase=2;t.remainingSeconds=.025f+(t.id==1?gap:0);t.dueUtcTicks=Now+(long)(t.remainingSeconds*TimeSpan.TicksPerSecond);}s.tripSeconds=s.missions.First(t=>t.destinationId=="back_alley").remainingSeconds;
                Check(CourtyardSaveStore.IsValid(s),"Invalid wire fixture");var m=CourtyardModel.Restore(s,Now,()=>0);
                string name=$"order-{reverse}-gap-{gap.ToString(System.Globalization.CultureInfo.InvariantCulture)}-step-{step.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
                File.WriteAllText(Path.Combine(root,name+"-input.json"),JsonUtility.ToJson(s,true));bool reloaded=false;
                for(int n=0;n<6000&&m.ActiveTripCount>0;n++)
                {
                    m.Tick(step);Exclusive(m);
                    if(!reloaded&&m.TripAt(0)!=null&&m.TripAt(1)!=null&&m.TripAt(0).Remaining==0&&m.TripAt(1).Remaining==0)
                    {
                        var store=new CourtyardSaveStore(Path.Combine(root,name));store.Write(m.Capture(Now));
                        var restored=CourtyardModel.Restore(store.Load().Snapshot,Now,()=>throw new Exception("Rerolled locked haul"));
                        Check(restored.ActiveTripCount==0&&restored.CompletedTrips==3&&restored.Scrap==24&&restored.ReturnTrips==2&&Reservation.GetValue(restored)==null,"Reload retained transient gate claim or doubled reward");
                        store.Write(restored.Capture(Now));for(int i=0;i<3;i++)restored=CourtyardModel.Restore(store.Load().Snapshot,Now,()=>0);
                        Check(restored.Scrap==24&&restored.ReturnTrips==2,"Repeated reopen credited twice");
                        Check(restored.TryStartScavenge(),"Reload left gate/actor unavailable");
                        for(int i=0;i<5000&&restored.ActiveTripCount>0;i++){restored.Tick(step);Exclusive(restored);}
                        Check(restored.CompletedTrips==4&&restored.Scrap==26,"Reused gate did not complete next trip");reloaded=true;reloads++;
                    }
                }
                Finish(m,step);Check(reloaded,"Missing waiting-return reload checkpoint");cases++;
            }
            foreach(bool reverse in new[]{false,true})
            {
                var m=Seed(reverse);Finish(m,.025f);
                Check(m.TryStartScavenge(),"First repeat departure unavailable");
                // A previous return may already be working again. Respect the normal
                // busy rule rather than treating an occupied activity as a stale claim.
                for(int n=0;n<6000&&!m.CanStartDestination(CourtyardBalance.BacklotId);n++){m.Tick(.025f);Exclusive(m);}
                Check(m.TryStartDestination(CourtyardBalance.BacklotId),"Second repeat departure never became available");
                for(int n=0;n<6000&&m.ActiveTripCount>0;n++){m.Tick(.025f);Exclusive(m);}
                Check(m.ActiveTripCount==0&&m.CompletedTrips==5&&m.Scrap==28&&Reservation.GetValue(m)==null,"Repeated live trip left stale claim");cases++;
            }
            Debug.Log($"RR_GATE_RESERVATION_PASS cases={cases} observedFrames={frames} protectedReloads={reloads}; both due orders, equal/staggered returns, three frame steps, live departures/reuse, no render mutation, exact payouts");EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
