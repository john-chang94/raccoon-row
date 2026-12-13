using UnityEngine;

namespace DumpsterDynasty
{
    /// <summary>The small courtyard loop and durable progression. No reference to scene objects or input.</summary>
    public sealed partial class CourtyardModel
    {
        public const int SnackCost = CourtyardBalance.SnackCost;
        public const int NestUpgradeCost = CourtyardBalance.NestUpgradeCost;
        public const int SortCost = CourtyardBalance.SortCost;
        public const int RecruitCost = CourtyardBalance.RecruitCost;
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
        public const float ScavengeSeconds = CourtyardBalance.BackAlleySeconds;
        public const string ZoneName = CourtyardBalance.BackAlleyName;
        public const string FirstFindName = CourtyardBalance.FirstFindName;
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

        public int Scrap { get; private set; } = CourtyardBalance.StartingScrap;
        public int Food { get; private set; }
        public bool IsNestUpgraded { get; private set; }
        public int NestCapacity => IsNestUpgraded ? CourtyardBalance.UpgradedCapacity : CourtyardBalance.StartingCapacity;
        public int CrewCount => Recruit == null ? 2 : 3;
        public bool CanUpgradeNest => CourtyardBalance.CanUpgradeNest(CompletedTrips, IsNestUpgraded, Scrap);
        public bool CanRecruit => CourtyardBalance.CanRecruit(CrewCount, NestCapacity, Food);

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

        public int SnacksTaken { get; private set; }
        public int StashPlot { get; private set; } = -1;
        public bool StashFlipped { get; private set; }
        public bool SortFlipped { get; private set; }
        public enum PlacementMode { None, BuildStash, MoveStash, BuildSort, MoveSort }
        public PlacementMode Placement { get; private set; }
        public bool IsPlacing => Placement != PlacementMode.None;
        public int SortPlot { get; private set; } = -1;
        public int ItemsSorted { get; private set; }
        public bool CanBuildSort => CourtyardBalance.CanBuildSort(Recruit != null, SortPlot, Scrap);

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
        public enum Activity { Roam, WalkToStash, PickUpCookie, CarryCookie, EatCookie, WalkToSort, Sort, WalkToNest, Rest, InspectKeepsake }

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
                if (IsTraveling(i)) continue;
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
            CancelGreeting();
            Placement = PlacementMode.BuildStash;
            return true;
        }

        public bool BeginMoveStash()
        {
            if (IsPlacing || StashPlot < 0) return false;
            CancelGreeting();
            Placement = PlacementMode.MoveStash;
            return true;
        }

        public bool BeginMoveSort()
        {
            if (IsPlacing || SortPlot < 0) return false;
            CancelGreeting();
            Placement = PlacementMode.MoveSort;
            return true;
        }

        public bool BeginBuildSort()
        {
            if (IsPlacing || !CanBuildSort) return false;
            CancelGreeting();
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
                if (!IsTraveling(i) || r.Position.y >= CourtyardNavigation.GateMouth.y)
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
                    if (IsTraveling(i)) continue;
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
            interactionSlot < 0 && slot >= 0 && slot < CrewCount && !IsTraveling(slot) &&
            !IsPlacing && (IsGreeting(slot) || crew[slot].Activity == Activity.Roam || crew[slot].Activity == Activity.InspectKeepsake);

        internal bool TryBeginResidentInteraction(int slot)
        {
            if (!CanInteractWithResident(slot)) return false;
            StopGreeting(slot);
            StopKeepsake(slot);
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
                if (slot != interactionSlot && IsResidentVisible(slot) && (ground - crew[slot].Position).sqrMagnitude < 24 * 24)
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
            TickGreeting(step);
            // The resident at home always continues their routine.
            for (int i = 0; i < CrewCount; i++)
                if (!IsTraveling(i) && i != interactionSlot) TickCrew(i, step);
            TickTrips(step);
            for (int i = 0; i < CrewCount; i++) crew[i].UpdateWalk(step);
            NoticeGreeting();
        }

        private void TickCrew(int i, float delta)
        {
            Raccoon raccoon = crew[i];
            TickKeepsakeWait(i, delta);
            if (IsGreeting(i))
            {
                // Existing curiosity gets first choice when ready; its cooldown keeps running.
                if (HasClothespin && keepsakeWait[i] <= 0) CancelGreeting();
                else return;
            }
            raccoon.Age += delta;
            if ((raccoon.Activity == Activity.Roam || raccoon.Activity == Activity.WalkToNest) &&
                TryNoticeKeepsake(i)) return;
            switch (raccoon.Activity)
            {
                case Activity.InspectKeepsake:
                    if (raccoon.Age >= KeepsakeSeconds || IsPlacing || !KeepsakeRoom(i))
                        SetActivity(raccoon, Activity.Roam);
                    break;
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
            int slot = System.Array.IndexOf(crew, raccoon);
            var nav = Navigation.ForResident(slot, raccoon.Position, target);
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
