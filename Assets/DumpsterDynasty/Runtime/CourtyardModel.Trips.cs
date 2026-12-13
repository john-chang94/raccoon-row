using System;
using System.Collections.Generic;
using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardModel
    {
        public enum TripStage { None, Departing, Scavenging, Returning }
        public sealed class Trip
        {
            public long Id { get; internal set; }
            public string DestinationId { get; internal set; }
            public int ResidentSlot { get; internal set; }
            public TripStage Stage { get; internal set; }
            public float Remaining { get; internal set; }
            public int Scrap { get; internal set; }
            internal int routeIndex;
            internal float returnGateElapsed, closeRemaining;
            internal long startedUtcTicks;
            internal string findId;
        }
        private readonly Trip[] trips = new Trip[2];
        private readonly List<TripReceipt> receipts = new List<TripReceipt>();
        private readonly Func<float> roll;
        private int nextTravelSlot = 1;
        private long nextMissionId = 1;
        public CourtyardModel(Func<float> roll = null) => this.roll = roll ?? (() => UnityEngine.Random.value);
        public Trip TripAt(int destination) => trips[destination];
        public int ActiveTripCount => (trips[0] != null ? 1 : 0) + (trips[1] != null ? 1 : 0);
        public int AvailableResidents { get { int n = 0; for (int i=0;i<CrewCount;i++) if (Eligible(i)) n++; return n; } }
        public IReadOnlyList<TripReceipt> ReturnDetails => receipts.AsReadOnly();
        public int CompletedTrips { get; private set; }
        public int ProgressRevision { get; private set; }
        public int LastTripScrap { get; private set; }
        public string LastTripDestinationId { get; private set; }
        public bool LastTripFoundBottleCap { get; private set; }
        public bool LastTripWasAway { get; private set; }
        public bool TripCompletedWhileAway { get; private set; }
        public int AwayIncome { get; private set; }
        public int ReturnAwayScrap { get; private set; }
        public int ReturnTripScrap { get; private set; }
        public int ReturnTrips { get; private set; }
        public bool ReturnFoundBottleCap { get; private set; }
        public bool HasReturnSummary => ReturnAwayScrap > 0 || ReturnTrips > 0;
        public long ReturnScrap => (long)ReturnAwayScrap + ReturnTripScrap;
        public bool HasBottleCap { get; private set; }
        public bool IsBottleCapUnread { get; private set; }
        public bool HasClothespin { get; private set; }
        public bool IsClothespinUnread { get; private set; }
        public bool HasUnreadFind => IsBottleCapUnread || IsClothespinUnread;
        public void MarkBottleCapSeen() { if (IsBottleCapUnread) { IsBottleCapUnread = false; ProgressRevision++; } }
        public void MarkFindsSeen() { MarkBottleCapSeen(); if (IsClothespinUnread) { IsClothespinUnread=false; ProgressRevision++; } }
        public void AcknowledgeReturn()
        {
            if (!HasReturnSummary) return;
            ReturnAwayScrap=ReturnTripScrap=ReturnTrips=0; ReturnFoundBottleCap=false;
            receipts.Clear(); ProgressRevision++;
        }
        private static int AddCapped(int a,int b) => (int)Math.Min(int.MaxValue,(long)a+b);
        // Compatibility accessors describe Back Alley, not an arbitrary active destination.
        public TripStage ScavengeStage => trips[0]?.Stage ?? TripStage.None;
        public float ScavengeRemaining => trips[0]?.Remaining ?? 0;
        public int TravelSlot => trips[0]?.ResidentSlot ?? -1;
        public Raccoon Traveler => TravelSlot < 0 ? null : crew[TravelSlot];
        public bool ShowTraveler => TravelSlot < 0 || IsResidentVisible(TravelSlot);
        public bool CanStartScavenge => CanStartDestination(CourtyardBalance.BackAlley.Id);
        public bool TryStartScavenge() => TryStartDestination(CourtyardBalance.BackAlley.Id);
        private static int DestinationIndex(string id) => id == CourtyardBalance.BackAlley.Id ? 0 : id == CourtyardBalance.BacklotId ? 1 : -1;
        public bool IsTraveling(int slot) => trips[0]?.ResidentSlot == slot || trips[1]?.ResidentSlot == slot;
        public bool IsResidentVisible(int slot)
        {
            foreach (var trip in trips) if (trip != null && trip.ResidentSlot == slot)
                return trip.Stage != TripStage.Scavenging && (trip.Stage != TripStage.Returning || trip.returnGateElapsed >= GateSwingSeconds);
            return true;
        }
        private bool Eligible(int slot) => !IsTraveling(slot) && slot != interactionSlot &&
            (crew[slot].Activity == Activity.Roam || crew[slot].Activity == Activity.InspectKeepsake || crew[slot].Activity == Activity.Rest || crew[slot].Activity == Activity.WalkToNest);
        private int FindTraveler()
        {
            for(int offset=0;offset<CrewCount;offset++) { int slot=(nextTravelSlot+offset)%CrewCount; if(Eligible(slot)) return slot; }
            return -1;
        }
        public bool DestinationUnlocked(string id) => id == CourtyardBalance.BackAlley.Id || id == CourtyardBalance.BacklotId && Recruit != null;
        public bool CanStartDestination(string id)
        {
            int index=DestinationIndex(id);
            return index>=0 && DestinationUnlocked(id) && trips[index]==null && nextMissionId<long.MaxValue && FindTraveler()>=0;
        }
        public bool TryStartDestination(string id)
        {
            if(!CanStartDestination(id)) return false;
            var definition=CourtyardBalance.Destination(id); int slot=FindTraveler();
            int reward=definition.RollScrap(roll()); // Lock before changing reservations/state.
            StopGreeting(slot);
            StopKeepsake(slot);
            trips[DestinationIndex(id)] = new Trip { Id=nextMissionId++, DestinationId=id, ResidentSlot=slot,
                Stage=TripStage.Departing, Remaining=definition.Seconds, Scrap=reward, routeIndex=GateApproach,
                startedUtcTicks=DateTime.UtcNow.Ticks, findId=id==CourtyardBalance.BackAlley.Id ?
                    (HasBottleCap ? "" : CourtyardBalance.FirstFindId) : (HasClothespin ? "" : CourtyardBalance.ClothespinId) };
            nextTravelSlot=(slot+1)%CrewCount; LastTripScrap=0; LastTripWasAway=LastTripFoundBottleCap=TripCompletedWhileAway=false;
            ProgressRevision++; return true;
        }
        private const float GateApproachDistance=27f, GateSwingSeconds=.3f, TripWalkSpeed=90f;
        // Keep the active passage until its traveler clears the inside approach.
        // An older mission becoming due must not preempt somebody already crossing.
        // This is transient movement state; trip timers/rewards remain independent.
        private Trip gateReservation;
        private bool NeedsGate(Trip trip) => trip != null && trip.Stage != TripStage.Scavenging &&
            (trip.routeIndex == GateCrossing ||
             Vector2.Distance(crew[trip.ResidentSlot].Position, CourtyardNavigation.GateMouth) < GateApproachDistance + 2);
        private Trip GateOwner()
        {
            if (NeedsGate(gateReservation) && Array.IndexOf(trips, gateReservation) >= 0)
                return gateReservation;
            Trip owner=null;
            foreach(var t in trips)
                if(NeedsGate(t) && (owner==null || t.Id<owner.Id)) owner=t;
            return owner;
        }
        public float GateOpening
        {
            get
            {
                float amount=0; var owner=GateOwner();
                foreach(var t in trips)
                {
                    if(t==null) continue;
                    if(t.Stage==TripStage.Scavenging) { amount=Mathf.Max(amount,t.closeRemaining/GateSwingSeconds); continue; }
                    if(owner!=t) continue;
                    float value=t.Stage==TripStage.Returning && t.routeIndex==GateCrossing ? t.returnGateElapsed/GateSwingSeconds :
                        t.Stage==TripStage.Departing && t.routeIndex==GateCrossing ? 1 :
                        1-Vector2.Distance(crew[t.ResidentSlot].Position,CourtyardNavigation.GateMouth)/GateApproachDistance;
                    amount=Mathf.Max(amount,value);
                }
                return Mathf.SmoothStep(0,1,amount);
            }
        }
        public bool GateOpen => GateOpening >= 1f && GateOwner()!=null;
        private void TickTrips(float step)
        {
            foreach(var trip in trips) if(trip!=null)
            {
                gateReservation = GateOwner();
                TickTrip(trip,step);
            }
            gateReservation = GateOwner();
        }
        private void TickTrip(Trip t,float step)
        {
            var resident=crew[t.ResidentSlot];
            switch(t.Stage)
            {
                case TripStage.Departing:
                    if(GateOwner() is Trip other && other!=t && Vector2.Distance(resident.Position,CourtyardNavigation.GateMouth)<GateApproachDistance+2) return;
                    if(t.routeIndex==GateApproach)
                    { if(!Walk(resident,CourtyardNavigation.GateMouth,TripWalkSpeed,step)) return; }
                    else if(!CrossGate(resident,CourtyardNavigation.GateExit,step)) return;
                    if(t.routeIndex<GateCrossing) t.routeIndex++;
                    else { t.closeRemaining=GateSwingSeconds; t.Stage=TripStage.Scavenging; ProgressRevision++; }
                    break;
                case TripStage.Scavenging:
                    t.Remaining=Mathf.Max(0,t.Remaining-step); t.closeRemaining=Mathf.Max(0,t.closeRemaining-step);
                    if(t.Remaining>0) return;
                    t.returnGateElapsed=0; t.Stage=TripStage.Returning; ProgressRevision++; break;
                case TripStage.Returning:
                    if(t.routeIndex==GateCrossing && GateOwner()!=t) return;
                    if(t.returnGateElapsed<GateSwingSeconds) { t.returnGateElapsed=Mathf.Min(GateSwingSeconds,t.returnGateElapsed+step); return; }
                    if(t.routeIndex==GateCrossing) { if(!CrossGate(resident,CourtyardNavigation.GateMouth,step)) return; }
                    else if(!Walk(resident,Home(t.ResidentSlot),TripWalkSpeed,step)) return;
                    t.routeIndex--; if(t.routeIndex>0) return;
                    SettleTrip(t,false); break;
            }
        }
        private static bool CrossGate(Raccoon resident,Vector2 target,float step)
        { resident.Position=Vector2.MoveTowards(resident.Position,target,TripWalkSpeed*step); return resident.Position==target; }
        private void SettleTrip(Trip t,bool away)
        {
            Scrap=AddCapped(Scrap,t.Scrap); LastTripScrap=t.Scrap; LastTripDestinationId=t.DestinationId;
            LastTripWasAway=away; LastTripFoundBottleCap=false; string find="";
            if(t.DestinationId==CourtyardBalance.BackAlley.Id && t.findId==CourtyardBalance.FirstFindId && !HasBottleCap)
            { HasBottleCap=IsBottleCapUnread=LastTripFoundBottleCap=true; Food=AddCapped(Food,CourtyardBalance.FirstTripFood); find=t.findId; }
            if(t.DestinationId==CourtyardBalance.BacklotId && t.findId==CourtyardBalance.ClothespinId && !HasClothespin)
            { HasClothespin=IsClothespinUnread=true; find=t.findId; }
            CompletedTrips=AddCapped(CompletedTrips,1);
            ReturnTripScrap=AddCapped(ReturnTripScrap,t.Scrap); ReturnTrips=AddCapped(ReturnTrips,1); ReturnFoundBottleCap|=LastTripFoundBottleCap;
            string residentId=outfits[t.ResidentSlot].residentId;
            var receipt=receipts.Find(r=>r.destinationId==t.DestinationId && r.residentId==residentId);
            if(receipt==null) { receipt=new TripReceipt { destinationId=t.DestinationId,residentId=residentId }; receipts.Add(receipt); }
            receipt.scrap=AddCapped(receipt.scrap,t.Scrap); receipt.count=AddCapped(receipt.count,1); receipt.lastMissionId=t.Id;
            if(find!="") receipt.findId=find;
            SetActivity(crew[t.ResidentSlot],Activity.Roam); trips[DestinationIndex(t.DestinationId)]=null;
            if (gateReservation == t) gateReservation = null;
            ProgressRevision++;
        }
        public void ApplyAwayProgress(double seconds)
        {
            if(double.IsNaN(seconds)) seconds=0;
            seconds=Math.Max(0,seconds); TripCompletedWhileAway=false;
            AwayIncome=CourtyardBalance.AwayScrap(seconds); Scrap=AddCapped(Scrap,AwayIncome); ReturnAwayScrap=AddCapped(ReturnAwayScrap,AwayIncome);
            // Stable due order makes overlapping return attribution independent of array order.
            var pending=new List<Trip>(); foreach(var t in trips) if(t!=null) pending.Add(t);
            pending.Sort((a,b)=>a.Remaining!=b.Remaining ? a.Remaining.CompareTo(b.Remaining) : a.Id.CompareTo(b.Id));
            foreach(var t in pending)
            {
                if(seconds>=t.Remaining) { TripCompletedWhileAway=true; crew[t.ResidentSlot].Position=Home(t.ResidentSlot); SettleTrip(t,true); }
                else { t.Remaining-=(float)seconds; t.Stage=TripStage.Scavenging; t.routeIndex=GateCrossing; t.closeRemaining=0; crew[t.ResidentSlot].Position=CourtyardNavigation.GateExit; }
            }
        }
        public CourtyardSnapshot Capture(long utcTicks)
        {
            var active=new List<MissionSnapshot>();
            foreach(var t in trips) if(t!=null) active.Add(new MissionSnapshot { id=t.Id,destinationId=t.DestinationId,
                residentId=outfits[t.ResidentSlot].residentId,phase=(int)t.Stage,remainingSeconds=t.Remaining,lockedScrap=t.Scrap,
                startedUtcTicks=Math.Min(t.startedUtcTicks,utcTicks),dueUtcTicks=SafeDue(utcTicks,t.Remaining),findId=t.findId });
            return new CourtyardSnapshot { version=CourtyardSaveStore.CurrentVersion,outfitVersion=1,outfits=CourtyardOutfits.Copy(outfits),
                savedUtcTicks=utcTicks,scrap=Scrap,food=Food,stashPlot=StashPlot,sortPlot=SortPlot,stashFlipped=StashFlipped,sortFlipped=SortFlipped,
                nestUpgraded=IsNestUpgraded,recruited=Recruit!=null,trips=CompletedTrips,
                tripScrap=trips[0]?.Scrap??0,tripSeconds=ScavengeRemaining,tripResident=TravelSlot+1,
                bottleCapUnread=IsBottleCapUnread,hasBottleCap=HasBottleCap,hasClothespin=HasClothespin,clothespinUnread=IsClothespinUnread,
                nextMissionId=nextMissionId,missions=active.ToArray(),receipts=receipts.ConvertAll(r=>r.Copy()).ToArray(),
                returnAwayScrap=ReturnAwayScrap,returnTripScrap=ReturnTripScrap,returnTrips=ReturnTrips,returnFoundBottleCap=ReturnFoundBottleCap };
        }
        private static long SafeDue(long now,float seconds) => now+Math.Min(DateTime.MaxValue.Ticks-now,(long)(seconds*TimeSpan.TicksPerSecond));
        public static CourtyardModel Restore(CourtyardSnapshot s,long utcTicks,Func<float> roll=null)
        {
            var y=new CourtyardModel(roll); if(!CourtyardSaveStore.IsValid(s)) return y;
            y.outfits=s.outfitVersion==1?CourtyardOutfits.Copy(s.outfits):CourtyardOutfits.LegacyRoster();
            y.Scrap=s.scrap;y.Food=s.food;y.StashPlot=s.version==1?CourtyardGrid.FromLegacyPlot(s.stashPlot):s.stashPlot;
            y.SortPlot=s.version==1?CourtyardGrid.FromLegacyPlot(s.sortPlot):s.sortPlot;
            y.StashFlipped=y.StashPlot>=0&&s.stashFlipped;y.SortFlipped=y.SortPlot>=0&&s.sortFlipped;
            y.IsNestUpgraded=s.nestUpgraded;y.CompletedTrips=s.trips;if(s.recruited)y.SpawnRecruit();
            y.HasBottleCap=s.version<3?s.trips>0:s.hasBottleCap;y.IsBottleCapUnread=y.HasBottleCap&&s.bottleCapUnread;
            y.HasClothespin=s.version>=3&&s.hasClothespin;y.IsClothespinUnread=y.HasClothespin&&s.clothespinUnread;
            y.ReturnAwayScrap=s.returnAwayScrap;y.ReturnTripScrap=s.returnTripScrap;y.ReturnTrips=s.returnTrips;y.ReturnFoundBottleCap=s.returnFoundBottleCap;
            y.nextTravelSlot=(s.trips%y.CrewCount+1)%y.CrewCount;
            if(s.version>=3)
            {
                y.nextMissionId=s.nextMissionId;
                foreach(var m in s.missions)
                {
                    int slot=ResidentSlot(m.residentId);
                    y.trips[DestinationIndex(m.destinationId)]=new Trip { Id=m.id,DestinationId=m.destinationId,ResidentSlot=slot,Stage=(TripStage)m.phase,
                        Remaining=m.remainingSeconds,Scrap=m.lockedScrap,findId=m.findId,startedUtcTicks=m.startedUtcTicks,routeIndex=GateCrossing };
                    y.nextTravelSlot=(slot+1)%y.CrewCount;
                }
                foreach(var receipt in s.receipts)y.receipts.Add(receipt.Copy());
            }
            else
            {
                if(s.returnTrips>0)y.receipts.Add(new TripReceipt { destinationId=CourtyardBalance.BackAlley.Id,residentId="",count=s.returnTrips,scrap=s.returnTripScrap,findId=s.returnFoundBottleCap?CourtyardBalance.FirstFindId:"" });
                if(s.tripScrap>0)
                {
                    int slot=s.tripResident==0?1:s.tripResident-1;
                    y.trips[0]=new Trip { Id=y.nextMissionId++,DestinationId=CourtyardBalance.BackAlley.Id,ResidentSlot=slot,Stage=TripStage.Scavenging,
                        Remaining=s.tripSeconds,Scrap=s.tripScrap,startedUtcTicks=s.savedUtcTicks,findId=y.HasBottleCap?"":CourtyardBalance.FirstFindId,routeIndex=GateCrossing };
                    y.nextTravelSlot=(slot+1)%y.CrewCount;
                }
            }
            y.ApplyAwayProgress(TimeSpan.FromTicks(Math.Max(0L,utcTicks-s.savedUtcTicks)).TotalSeconds);return y;
        }
        internal static int ResidentSlot(string id) => id=="resident-1"?0:id=="resident-2"?1:id=="resident-3"?2:-1;
    }
}
