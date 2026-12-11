using UnityEngine;

namespace DumpsterDynasty
{
    /// <summary>The small courtyard loop and durable progression. No reference to scene objects or input.</summary>
    public sealed class CourtyardModel
    {
        public const int SnackCost = 2;
        public const int NestUpgradeCost = 2;
        public const int SortCost = 2;
        public const int RecruitCost = 1;
        public const string RecruitName = "Pip";
        private ResidentOutfit[] outfits = CourtyardOutfits.LegacyRoster();
        public ResidentOutfit OutfitAt(int slot) => outfits[slot].Copy();
        public bool UsesSharedBody(int slot) => outfits[slot].style == CourtyardOutfits.Shared;
        public bool TrySetOutfit(int slot, string style, string neck, string backpack)
        {
            if (slot < 0 || slot >= CrewCount) return false;
            var candidate = CourtyardOutfits.Copy(outfits);
            var changed = candidate[slot];
            changed.style = style; changed.neck = neck; changed.backpack = backpack;
            if (!CourtyardOutfits.IsValid(candidate)) return false;
            var previous = outfits[slot];
            if (previous.style == style && previous.neck == neck && previous.backpack == backpack) return true;
            outfits = candidate; ProgressRevision++; return true;
        }
        public const float ScavengeSeconds = 12f;
        public const string ZoneName = "Back Alley";
        public const string FirstFindName = "Blue Bottle Cap";
        public const float EatSeconds = 2.1f;
        public const float SortSeconds = 1.8f;
        // Approach the inside sill, then cross its threshold on the gate axis.
        private const int GateApproach = 1, GateCrossing = 2;
        private readonly System.Collections.Generic.Dictionary<(int,int),CourtyardNavigation> layouts =
            new System.Collections.Generic.Dictionary<(int,int),CourtyardNavigation>();

        private CourtyardNavigation Layout(int stash, int sort)
        {
            if (!layouts.TryGetValue((stash,sort), out var nav))
                layouts[(stash,sort)] = nav = new CourtyardNavigation(stash,sort);
            return nav;
        }

        public CourtyardNavigation Navigation => Layout(StashPlot, SortPlot);
        private static Vector2 Home(int slot) => slot == 0 ? new Vector2(106,424) :
            slot == 1 ? new Vector2(249,442) : new Vector2(190,439);

        public enum TripStage { None, Departing, Scavenging, Returning }
        public TripStage ScavengeStage { get; private set; }
        public float ScavengeRemaining { get; private set; }
        public int LastTripScrap { get; private set; }
        public int CompletedTrips { get; private set; }
        public int ProgressRevision { get; private set; }
        public int AwayIncome { get; private set; }
        public bool TripCompletedWhileAway { get; private set; }
        public bool LastTripWasAway { get; private set; }
        // A receipt of gains already credited, retained until the player dismisses it.
        public int ReturnAwayScrap { get; private set; }
        public int ReturnTripScrap { get; private set; }
        public int ReturnTrips { get; private set; }
        public bool ReturnFoundBottleCap { get; private set; }
        public bool HasReturnSummary => ReturnAwayScrap > 0 || ReturnTrips > 0;
        public long ReturnScrap => (long)ReturnAwayScrap + ReturnTripScrap;

        public void AcknowledgeReturn()
        {
            if (!HasReturnSummary) return;
            ReturnAwayScrap = ReturnTripScrap = ReturnTrips = 0;
            ReturnFoundBottleCap = false;
            ProgressRevision++;
        }

        private static int AddCapped(int value, int amount) =>
            (int)System.Math.Min(int.MaxValue, (long)value + amount);
        public bool HasBottleCap { get; private set; }
        public bool IsBottleCapUnread { get; private set; }

        public void MarkBottleCapSeen()
        {
            if (!IsBottleCapUnread) return;
            IsBottleCapUnread = false;
            ProgressRevision++;
        }
        public bool LastTripFoundBottleCap { get; private set; }
        private const float GateApproachDistance = 27f;
        private const float GateSwingSeconds = 0.3f;
        private const float TripWalkSpeed = 90f;
        private float returnGateElapsed;
        private float departureGateCloseRemaining;

        // The indoor approach can be diagonal. Only the final crossing follows the fixed gate axis.
        // Ease from the raccoon's position so the door is already clear when its feet hit the threshold.
        public float GateOpening
        {
            get
            {
                const int cross = GateCrossing;
                float amount = 0;
                if (ScavengeStage == TripStage.Departing)
                {
                    if (routeIndex == cross) return 1;
                    if (routeIndex == cross - 1)
                        amount = 1 - Vector2.Distance(Traveler.Position, CourtyardNavigation.GateMouth) / GateApproachDistance;
                }
                else if (ScavengeStage == TripStage.Scavenging)
                {
                    // Shut after the Traveler disappears into the alley, not as it passes the sill.
                    amount = departureGateCloseRemaining / GateSwingSeconds;
                }
                else if (ScavengeStage == TripStage.Returning)
                {
                    if (routeIndex == cross) amount = returnGateElapsed / GateSwingSeconds;
                    else if (routeIndex == cross - 1)
                        amount = 1 - Vector2.Distance(Traveler.Position, CourtyardNavigation.GateMouth) / GateApproachDistance;
                }
                return Mathf.SmoothStep(0, 1, amount);
            }
        }

        public bool GateOpen => GateOpening >= 1f &&
            (ScavengeStage == TripStage.Departing || ScavengeStage == TripStage.Returning);

        // Keep the returning Traveler out of view until the leaves clear the doorway.
        public bool ShowTraveler => ScavengeStage != TripStage.Scavenging &&
            (ScavengeStage != TripStage.Returning || returnGateElapsed >= GateSwingSeconds);
        private int routeIndex;
        private int pendingScrap;
        private readonly System.Func<float> roll;

        public CourtyardModel(System.Func<float> roll = null) => this.roll = roll ?? (() => Random.value);

        private int travelSlot = -1;
        private int nextTravelSlot = 1;

        public bool CanStartScavenge => FindTraveler() >= 0;
        public int TravelSlot => travelSlot;
        public Raccoon Traveler => travelSlot < 0 ? null : crew[travelSlot];

        private int FindTraveler()
        {
            if (ScavengeStage != TripStage.None) return -1;
            for (int offset = 0; offset < CrewCount; offset++)
            {
                int slot = (nextTravelSlot + offset) % CrewCount;
                var activity = crew[slot].Activity;
                if (slot != interactionSlot &&
                    (activity == Activity.Roam || activity == Activity.Rest || activity == Activity.WalkToNest))
                    return slot;
            }
            return -1;
        }

        public bool TryStartScavenge()
        {
            int slot = FindTraveler();
            if (slot < 0) return false;
            travelSlot = slot;
            nextTravelSlot = (slot + 1) % CrewCount;
            ScavengeStage = TripStage.Departing;
            ScavengeRemaining = ScavengeSeconds;
            LastTripScrap = 0;
            LastTripWasAway = false;
            LastTripFoundBottleCap = false;
            TripCompletedWhileAway = false;
            // Lock the zone roll at departure so closing the game cannot reroll this trip.
            pendingScrap = roll() < 0.8f ? 2 : 4;
            routeIndex = GateApproach;
            returnGateElapsed = 0;
            departureGateCloseRemaining = 0;
            ProgressRevision++;
            return true;
        }

        public int Scrap { get; private set; } = SnackCost;
        public int Food { get; private set; }
        public bool IsNestUpgraded { get; private set; }
        public int NestCapacity => IsNestUpgraded ? 3 : 2;
        public int CrewCount => Recruit == null ? 2 : 3;
        public bool CanUpgradeNest => CompletedTrips > 0 && !IsNestUpgraded && Scrap >= NestUpgradeCost;
        public bool CanRecruit => CrewCount < NestCapacity && Food >= RecruitCost;

        public bool TryUpgradeNest()
        {
            if (!CanUpgradeNest) return false;
            Scrap -= NestUpgradeCost;
            IsNestUpgraded = true;
            ProgressRevision++;
            return true;
        }

        public bool TryRecruit()
        {
            if (!CanRecruit) return false;
            Food -= RecruitCost;
            outfits[2] = CourtyardOutfits.Starter(2);
            SpawnRecruit();
            ProgressRevision++;
            return true;
        }
        private void SpawnRecruit() =>
            crew[2] = new Raccoon { Position = new Vector2(204, 451), Activity = Activity.WalkToNest };

        public CourtyardSnapshot Capture(long utcTicks) => new CourtyardSnapshot
        {
            outfitVersion = 1, outfits = CourtyardOutfits.Copy(outfits),
            version = CourtyardSaveStore.CurrentVersion, savedUtcTicks = utcTicks, scrap = Scrap, food = Food, stashPlot = StashPlot,
            sortPlot = SortPlot, stashFlipped = StashFlipped, sortFlipped = SortFlipped, nestUpgraded = IsNestUpgraded, recruited = Recruit != null,
            trips = CompletedTrips, tripScrap = pendingScrap, tripSeconds = ScavengeRemaining, tripResident = travelSlot + 1,
            bottleCapUnread = IsBottleCapUnread,
            returnAwayScrap = ReturnAwayScrap, returnTripScrap = ReturnTripScrap,
            returnTrips = ReturnTrips, returnFoundBottleCap = ReturnFoundBottleCap
        };

        public static CourtyardModel Restore(CourtyardSnapshot state, long utcTicks, System.Func<float> roll = null)
        {
            var yard = new CourtyardModel(roll);
            if (!CourtyardSaveStore.IsValid(state)) return yard;
            yard.outfits = state.outfitVersion == 1 ? CourtyardOutfits.Copy(state.outfits) : CourtyardOutfits.LegacyRoster();
            yard.Scrap = state.scrap;
            yard.Food = state.food;
            yard.StashPlot = state.version == 1 ? CourtyardGrid.FromLegacyPlot(state.stashPlot) : state.stashPlot;
            yard.SortPlot = state.version == 1 ? CourtyardGrid.FromLegacyPlot(state.sortPlot) : state.sortPlot;
            yard.StashFlipped = yard.StashPlot >= 0 && state.stashFlipped;
            yard.SortFlipped = yard.SortPlot >= 0 && state.sortFlipped;
            yard.IsNestUpgraded = state.nestUpgraded;
            yard.CompletedTrips = state.trips;
            yard.HasBottleCap = state.trips > 0;
            yard.IsBottleCapUnread = yard.HasBottleCap && state.bottleCapUnread;
            if (state.recruited) yard.SpawnRecruit();
            yard.ReturnAwayScrap = state.returnAwayScrap;
            yard.ReturnTripScrap = state.returnTripScrap;
            yard.ReturnTrips = state.returnTrips;
            yard.ReturnFoundBottleCap = state.returnFoundBottleCap;
            yard.pendingScrap = state.tripScrap;
            yard.ScavengeRemaining = state.tripSeconds;
            yard.nextTravelSlot = (state.trips % yard.CrewCount + 1) % yard.CrewCount;
            if (state.tripScrap > 0)
            {
                // Old snapshots always dispatched the second resident and lack this field.
                yard.travelSlot = state.tripResident == 0 ? 1 : state.tripResident - 1;
                yard.nextTravelSlot = (yard.travelSlot + 1) % yard.CrewCount;
            }
            yard.ApplyAwayProgress(System.TimeSpan.FromTicks(System.Math.Max(0L, utcTicks - state.savedUtcTicks)).TotalSeconds);
            return yard;
        }

        public void ApplyAwayProgress(double seconds)
        {
            seconds = System.Math.Max(0, seconds);
            // This flag describes this absence, not an earlier trip in the same session.
            TripCompletedWhileAway = false;
            // Deliberately do not replay animation, bites, or sorted props while away.
            AwayIncome = (int)System.Math.Min(12, System.Math.Floor(seconds / 300));
            Scrap = AddCapped(Scrap, AwayIncome);
            ReturnAwayScrap = AddCapped(ReturnAwayScrap, AwayIncome);
            if (pendingScrap <= 0) return;
            if (seconds >= ScavengeRemaining)
            {
                TripCompletedWhileAway = true;
                Traveler.Position = Home(travelSlot);
                SettleTrip();
                LastTripWasAway = true;
                ReturnTripScrap = AddCapped(ReturnTripScrap, LastTripScrap);
                ReturnTrips = AddCapped(ReturnTrips, 1);
                ReturnFoundBottleCap |= LastTripFoundBottleCap;
            }
            else
            {
                ScavengeRemaining -= (float)seconds;
                ScavengeStage = TripStage.Scavenging;
                routeIndex = GateCrossing;
                departureGateCloseRemaining = 0;
                Traveler.Position = CourtyardNavigation.GateExit;
            }
        }

        public int SnacksTaken { get; private set; }
        public int StashPlot { get; private set; } = -1;
        public bool StashFlipped { get; private set; }
        public bool SortFlipped { get; private set; }
        public enum PlacementMode { None, BuildStash, MoveStash, BuildSort, MoveSort }
        public PlacementMode Placement { get; private set; }
        public bool IsPlacing => Placement != PlacementMode.None;
        public int SortPlot { get; private set; } = -1;
        public int ItemsSorted { get; private set; }
        public bool CanBuildSort => Recruit != null && SortPlot < 0 && Scrap >= SortCost;

        public sealed class Raccoon
        {
            public Vector2 Position { get; internal set; }
            public Activity Activity { get; internal set; }
            public float ActivityAge => Age;
            public Vector2 WalkVelocity { get; private set; }
            public float WalkAge { get; private set; }
            public bool FacesLeft { get; private set; }
            internal Vector2 PreviousStep;

            internal void UpdateWalk(float step)
            {
                Vector2 movement = Position - PreviousStep;
                // Snap-to-target movement may be tiny on arrival; don't flick to a walk
                // frame below the visual threshold, or reset facing at vertical turns.
                if (movement.sqrMagnitude < .0001f)
                {
                    WalkVelocity = Vector2.zero;
                    WalkAge = 0f;
                    return;
                }

                WalkVelocity = movement / step;
                WalkAge = (WalkAge + step) % 1f;
                if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y) * .35f)
                    FacesLeft = movement.x < 0;
            }
            public bool HasCookie => Activity == Activity.PickUpCookie ||
                Activity == Activity.CarryCookie || Activity == Activity.EatCookie;
            internal float Age;
            internal int CookiePlot;
            internal bool PreferSort;
            internal CourtyardNavigation WalkLayout;
            internal Vector2 WalkTarget, NextCorner;
        }
        public enum Activity { Roam, WalkToStash, PickUpCookie, CarryCookie, EatCookie, WalkToSort, Sort, WalkToNest, Rest }

        private readonly Raccoon[] crew =
        {
            new Raccoon { Position = new Vector2(112, 420) },
            new Raccoon { Position = NestSpot(1), Activity = Activity.Rest },
            null
        };
        public Raccoon ResidentAt(int slot) => crew[slot];

        public Raccoon SnackVisitor => FindByActivity(Activity.WalkToStash, Activity.PickUpCookie,
            Activity.CarryCookie, Activity.EatCookie);
        public Raccoon SortVisitor => FindByActivity(Activity.WalkToSort, Activity.Sort);

        private Raccoon FindByActivity(Activity first, Activity second, Activity? third = null, Activity? fourth = null)
        {
            for (int i = 0; i < CrewCount; i++)
            {
                if (i == travelSlot) continue;
                var activity = crew[i].Activity;
                if (activity == first || activity == second || activity == third || activity == fourth)
                    return crew[i];
            }
            return null;
        }
        public Raccoon Recruit => crew[2];

        public static Vector2 PlotCenter(int index, CourtyardGrid.Building building = CourtyardGrid.Building.Stash) =>
            CourtyardGrid.WorldFootprint(index, building).center;
        public static Vector2 NestSpot(int index) => CourtyardNavigation.NestMat(index);
        public static Vector2 CookiePickup(int plot) => CourtyardNavigation.CookiePickup(plot);
        public static Vector2 CookieSeat(int plot) => CourtyardNavigation.CookieSeat(plot);
        public static Vector2 SortApproach(int plot) => CourtyardNavigation.SortApproach(plot);

        public bool BeginPlacement()
        {
            if (IsPlacing || StashPlot >= 0 || Scrap < SnackCost) return false;
            Placement = PlacementMode.BuildStash;
            return true;
        }

        public bool BeginMoveStash()
        {
            if (IsPlacing || StashPlot < 0) return false;
            Placement = PlacementMode.MoveStash;
            return true;
        }

        public bool BeginMoveSort()
        {
            if (IsPlacing || SortPlot < 0) return false;
            Placement = PlacementMode.MoveSort;
            return true;
        }

        public bool BeginBuildSort()
        {
            if (IsPlacing || !CanBuildSort) return false;
            Placement = PlacementMode.BuildSort;
            return true;
        }

        public void CancelPlacement() => Placement = PlacementMode.None;

        public enum PlacementCheck { NotPlacing, Outside, Unchanged, TooClose, BlocksAccess, Valid }

        public PlacementCheck CheckPlacement(int plot)
        {
            if (!IsPlacing) return PlacementCheck.NotPlacing;
            bool isSort = Placement == PlacementMode.BuildSort || Placement == PlacementMode.MoveSort;
            var building = isSort ? CourtyardGrid.Building.Sort : CourtyardGrid.Building.Stash;
            if (!CourtyardGrid.Fits(plot, building)) return PlacementCheck.Outside;
            if (Placement == PlacementMode.MoveStash && plot == StashPlot ||
                Placement == PlacementMode.MoveSort && plot == SortPlot) return PlacementCheck.Unchanged;
            if (!CourtyardGrid.HasClearance(plot, building,
                isSort ? StashPlot : SortPlot, isSort ? CourtyardGrid.Building.Stash : CourtyardGrid.Building.Sort))
                return PlacementCheck.TooClose;
            int stash = isSort ? StashPlot : plot, sort = isSort ? plot : SortPlot;
            var nav = Layout(stash, sort);
            for (int i = 0; i < CrewCount; i++)
            {
                var r = crew[i];
                if (i != travelSlot || r.Position.y >= CourtyardNavigation.GateMouth.y)
                    if (!nav.Accessible(r.Position)) return PlacementCheck.BlocksAccess;
                if (r.HasCookie && !nav.Accessible(CookieSeat(r.CookiePlot))) return PlacementCheck.BlocksAccess;
            }
            for (int i = 0; i < 3; i++)
                if (!nav.Accessible(NestSpot(i)) || !nav.Accessible(Home(i))) return PlacementCheck.BlocksAccess;
            if (!nav.Accessible(new Vector2(112, 420)) || !nav.Accessible(new Vector2(204, 451)))
                return PlacementCheck.BlocksAccess;
            if (stash >= 0 && (!nav.Accessible(CookiePickup(stash)) || !nav.Accessible(CookieSeat(stash))) ||
                sort >= 0 && !nav.Accessible(SortApproach(sort))) return PlacementCheck.BlocksAccess;
            return PlacementCheck.Valid;
        }

        public bool CanTargetPlot(int plot) => CheckPlacement(plot) == PlacementCheck.Valid;

        public bool TryPlaceStash(int plot)
        {
            if ((Placement != PlacementMode.BuildStash && Placement != PlacementMode.MoveStash) ||
                !CanTargetPlot(plot)) return false;
            if (Placement == PlacementMode.BuildStash)
            {
                if (StashPlot >= 0 || Scrap < SnackCost) return false;
                Scrap -= SnackCost;
                // Let an available resident notice the newly placed furnishing.
                Raccoon visitor = null;
                float nearest = float.PositiveInfinity;
                for (int i = 0; i < CrewCount; i++)
                {
                    if (i == travelSlot) continue;
                    var activity = crew[i].Activity;
                    if (activity != Activity.Roam && activity != Activity.WalkToNest && activity != Activity.Rest) continue;
                    // Prefer an awake resident when available; a new build can also draw one from the nest.
                    float distance = (crew[i].Position - CookiePickup(plot)).sqrMagnitude +
                        (activity == Activity.Rest ? 360000f : 0f);
                    if (distance >= nearest) continue;
                    nearest = distance;
                    visitor = crew[i];
                }
                if (visitor != null) SetActivity(visitor, Activity.WalkToStash);
            }
            else
            {
                var visitor = SnackVisitor;
                // A handoff not yet complete restarts at the moved stash. A held cookie does not teleport.
                if (visitor?.Activity == Activity.PickUpCookie) SetActivity(visitor, Activity.WalkToStash);
            }
            StashPlot = plot;
            ProgressRevision++;
            CancelPlacement();
            return true;
        }

        public bool TryTargetPlot(int plot)
        {
            if (Placement != PlacementMode.BuildSort && Placement != PlacementMode.MoveSort) return TryPlaceStash(plot);
            if (!CanTargetPlot(plot)) return false;
            if (Placement == PlacementMode.BuildSort)
            {
                if (!CanBuildSort) return false;
                Scrap -= SortCost;
            }
            else if (SortVisitor is Raccoon visitor)
            {
                // Resume at the moved station; never sort at its old tabletop.
                SetActivity(visitor, Activity.WalkToSort);
            }
            SortPlot = plot;
            ProgressRevision++;
            CancelPlacement();
            return true;
        }

        private int interactionSlot = -1;

        internal bool CanInteractWithResident(int slot) =>
            interactionSlot < 0 && slot >= 0 && slot < CrewCount && slot != travelSlot &&
            !IsPlacing && crew[slot].Activity == Activity.Roam;

        internal bool TryBeginResidentInteraction(int slot)
        {
            if (!CanInteractWithResident(slot)) return false;
            interactionSlot = slot;
            return true;
        }

        internal bool CanLandResident(Vector2 ground)
        {
            if (interactionSlot < 0) return false;

            Vector2 projected = CourtyardProjection.ToScreen(ground);
            if (!Navigation.OpenFloor(ground) || ground.y < CourtyardGrid.Origin.y ||
                projected.x < 21 || projected.x > 339 || !Navigation.Accessible(ground)) return false;
            for (int slot = 0; slot < CrewCount; slot++)
            {
                if (slot != interactionSlot && (slot != travelSlot || ShowTraveler) && (ground - crew[slot].Position).sqrMagnitude < 24 * 24)
                    return false;
            }

            return true;
        }

        internal bool TryLandResident(Vector2 ground)
        {
            if (!CanLandResident(ground)) return false;
            Raccoon resident = crew[interactionSlot];
            resident.Position = resident.PreviousStep = ground;
            resident.WalkLayout = null;
            SetActivity(resident, Activity.Roam);
            return true;
        }

        internal void EndResidentInteraction() => interactionSlot = -1;

        public void Tick(float delta)
        {
            if (delta <= 0f || float.IsNaN(delta) || float.IsInfinity(delta)) return;
            // Keep movement stable in the editor after pauses.
            float step = Mathf.Min(delta, 0.1f);
            for (int i = 0; i < CrewCount; i++) crew[i].PreviousStep = crew[i].Position;
            // The resident at home always continues their routine.
            for (int i = 0; i < CrewCount; i++)
                if (i != travelSlot && i != interactionSlot) TickCrew(i, step);
            if (travelSlot >= 0) TickTrip(step);
            for (int i = 0; i < CrewCount; i++) crew[i].UpdateWalk(step);
        }

        private void TickTrip(float step)
        {
            switch (ScavengeStage)
            {
                case TripStage.Departing:
                    if (routeIndex == GateApproach)
                    {
                        if (!Walk(Traveler, CourtyardNavigation.GateMouth, TripWalkSpeed, step)) return;
                    }
                    else if (!CrossGate(CourtyardNavigation.GateExit, step)) return;
                    if (routeIndex < GateCrossing) routeIndex++;
                    else
                    {
                        departureGateCloseRemaining = GateSwingSeconds;
                        ScavengeStage = TripStage.Scavenging;
                    }
                    break;
                case TripStage.Scavenging:
                    ScavengeRemaining = Mathf.Max(0, ScavengeRemaining - step);
                    departureGateCloseRemaining = Mathf.Max(0, departureGateCloseRemaining - step);
                    if (ScavengeRemaining > 0) return;
                    returnGateElapsed = 0;
                    ScavengeStage = TripStage.Returning;
                    break;
                case TripStage.Returning:
                    if (returnGateElapsed < GateSwingSeconds)
                    {
                        returnGateElapsed = Mathf.Min(GateSwingSeconds, returnGateElapsed + step);
                        return;
                    }
                    // The departing resident ended on the last waypoint (outside the yard).
                    if (routeIndex == GateCrossing)
                    {
                        if (!CrossGate(CourtyardNavigation.GateMouth, step)) return;
                    }
                    else if (!Walk(Traveler, Home(travelSlot), TripWalkSpeed, step)) return;
                    routeIndex--;
                    if (routeIndex > 0) return;
                    SettleTrip();
                    break;
            }
        }

        private void SettleTrip()
        {
            Scrap = (int)System.Math.Min(int.MaxValue, (long)Scrap + pendingScrap);
            LastTripScrap = pendingScrap;
            pendingScrap = 0;
            ScavengeRemaining = 0;
            LastTripFoundBottleCap = !HasBottleCap;
            if (LastTripFoundBottleCap)
            {
                Food++;
                IsBottleCapUnread = true;
            }
            HasBottleCap = true;
            if (CompletedTrips < int.MaxValue) CompletedTrips++;
            SetActivity(Traveler, Activity.Roam);
            travelSlot = -1;
            ScavengeStage = TripStage.None;
            ProgressRevision++;
        }

        private bool CrossGate(Vector2 target, float step)
        {
            Traveler.Position = Vector2.MoveTowards(Traveler.Position, target, TripWalkSpeed * step);
            return Traveler.Position == target;
        }

        private void TickCrew(int i, float delta)
        {
            Raccoon raccoon = crew[i];
            raccoon.Age += delta;
            switch (raccoon.Activity)
            {
                case Activity.Roam:
                    Vector2 roam = Home(i) + new Vector2(Mathf.Cos(raccoon.Age * 1.1f) * 29, Mathf.Sin(raccoon.Age * 1.3f) * 17);
                    if (roam.x <= 204) roam.y = Mathf.Min(roam.y, 444);
                    Walk(raccoon, roam, 31, delta);
                    if (raccoon.Age > 6)
                    {
                        bool snack = StashPlot >= 0 && SnackVisitor == null;
                        bool sort = SortPlot >= 0 && SortVisitor == null;
                        if (sort && (raccoon.PreferSort || !snack))
                            SetActivity(raccoon, Activity.WalkToSort);
                        else if (snack)
                            SetActivity(raccoon, Activity.WalkToStash);
                        else
                            SetActivity(raccoon, Activity.WalkToNest);
                    }
                    break;
                case Activity.WalkToStash:
                    if (Walk(raccoon, CookiePickup(StashPlot), 52, delta))
                    {
                        raccoon.CookiePlot = StashPlot;
                        SetActivity(raccoon, Activity.PickUpCookie);
                    }
                    break;
                case Activity.PickUpCookie:
                    if (raccoon.Age >= 0.55f) SetActivity(raccoon, Activity.CarryCookie);
                    break;
                case Activity.CarryCookie:
                    if (Walk(raccoon, CookieSeat(raccoon.CookiePlot), 47, delta))
                        SetActivity(raccoon, Activity.EatCookie);
                    break;
                case Activity.EatCookie:
                    if (raccoon.Age >= EatSeconds)
                    {
                        SnacksTaken++;
                        raccoon.PreferSort = true;
                        SetActivity(raccoon, Activity.WalkToNest);
                    }
                    break;
                case Activity.WalkToSort:
                    if (Walk(raccoon, SortApproach(SortPlot), 47, delta))
                        SetActivity(raccoon, Activity.Sort);
                    break;
                case Activity.Sort:
                    if (raccoon.Age >= SortSeconds)
                    {
                        ItemsSorted++;
                        raccoon.PreferSort = false;
                        SetActivity(raccoon, Activity.WalkToNest);
                    }
                    break;
                case Activity.WalkToNest:
                    if (Walk(raccoon, NestSpot(i), 45, delta))
                        SetActivity(raccoon, Activity.Rest);
                    break;
                case Activity.Rest:
                    if (raccoon.Age > 2.5f) SetActivity(raccoon, Activity.Roam);
                    break;
            }
        }

        private bool Walk(Raccoon raccoon, Vector2 target, float speed, float delta)
        {
            var nav = Navigation;
            if (raccoon.WalkLayout != nav || raccoon.WalkTarget != target ||
                raccoon.Position == raccoon.NextCorner || !nav.Clear(raccoon.Position, raccoon.NextCorner))
            {
                nav.Route(raccoon.Position, target, out raccoon.NextCorner);
                raccoon.WalkTarget = target;
                raccoon.WalkLayout = nav;
            }
            raccoon.Position = Vector2.MoveTowards(raccoon.Position, raccoon.NextCorner, speed * delta);
            return raccoon.Position == target;
        }

        private static void SetActivity(Raccoon raccoon, Activity activity)
        {
            raccoon.Activity = activity;
            raccoon.Age = 0;
        }
    }
}
