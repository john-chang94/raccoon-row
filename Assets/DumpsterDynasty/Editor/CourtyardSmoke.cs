using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DumpsterDynasty.Editor
{
    public static class CourtyardSmoke
    {
        private const string Running = "DumpsterDynasty.CourtyardSmoke.Running";
        private static readonly int Left = CourtyardGrid.FromLegacyPlot(0);
        private static readonly int Middle = CourtyardGrid.FromLegacyPlot(1);
        private static readonly int Right = CourtyardGrid.FromLegacyPlot(2);
        private static double started;
        private static Vector2 initialResident, initialTraveler;
        private static int phase;
        private static bool sawDepartureGate, sawReturnGate, sawSnackingDuringTrip;
        private static float lastRemaining;
        private static int reward;

        public static void Run()
        {
            // A blank project's first-launch index must finish its startup callback
            // before entering Play Mode, or Unity skips creating the default Search index.
            EditorApplication.delayCall += () =>
            {
                EditorApplication.delayCall += () =>
                {
                    try
                    {
                        var furnishings = Resources.Load<Texture2D>("RaccoonRowFurnishings");
                        Require(furnishings != null && furnishings.width == 1024 && furnishings.height == 512,
                            "Courtyard furnishings atlas is missing or invalid.");
                        var poses = Resources.Load<Texture2D>("RaccoonRowResidentPoses");
                        Require(poses != null && poses.width == 1024 && poses.height == 2048,
                            "Resident pose atlas is missing or invalid.");
                        VerifyPresetTable();
                        VerifyCollectionBadge();
                        VerifyGateChoreography();
                        VerifyGateDistance(-1);
                        VerifyGateDistance(2);
                        VerifyPlacementAccess();
                        VerifyWorkRoutes(false);
                        VerifyWorkRoutes(true);
                        VerifyWalkPresentation();
                        VerifyResidentConstruction();
                        VerifyAttachments();
                        VerifySharedResidentActions();
                        VerifyNestAndSnackSpots();
                        VerifyGrowthWithCommonLoot();
                        VerifyMovingStashAndSorting();
                        VerifySortingReach();
                        VerifyGridAndLegacyMigration();
                        VerifyProjectedCourtyard();
                        VerifyFullBleedViewport();
                        VerifySavesAndAwayReturn();
                        VerifyReturnReceipts();
                    }
                    catch (Exception error)
                    {
                        Debug.LogException(error);
                        Finish(1);
                        return;
                    }
                    EditorSceneManager.OpenScene(CourtyardSetup.ScenePath);
                    SessionState.SetBool(Running, true);
                    EditorApplication.isPlaying = true;
                };
            };
        }

        private static void VerifyAttachments()
        {
            var layers = CourtyardAttachments.Load();
            var host = new Rect(16, 64, 48, 45);
            void Check(string id, string pose)
            {
                Require(layers.TryPlace(id, pose, host, false, out var right), "Missing right attachment for " + pose);
                Require(layers.TryPlace(id, pose, host, true, out var left), "Missing left attachment for " + pose);
                Require(right.inFront && !right.flip && left.flip && left.angle == -right.angle &&
                    Mathf.Abs(right.rect.center.x + left.rect.center.x - host.center.x * 2) < .001f &&
                    left.rect.center.y == right.rect.center.y && right.rect.size == left.rect.size &&
                    host.Contains(right.rect.center), "Attachment registration failed for " + pose);
                var lifted = host;
                lifted.y -= 12;
                Require(layers.TryPlace(id, pose, lifted, false, out var moved) &&
                    Mathf.Abs(right.rect.center.y - moved.rect.center.y - 12) < .001f,
                    "Attachment lost its host datum for " + pose);
            }
            Check(CourtyardAttachments.Clip, "idle");
            Check(CourtyardAttachments.Clip, "eat");
            foreach (string pose in CourtyardAttachments.Walk) Check(CourtyardAttachments.Clip, pose);
            foreach (string pose in CourtyardAttachments.Sort) Check(CourtyardAttachments.Clip, pose);
            foreach (string pose in CourtyardAttachments.Gesture) Check(CourtyardAttachments.Clip, pose);
            Check(CourtyardAttachments.Plaque, "stash");
            Require(!layers.TryPlace(CourtyardAttachments.Clip, "rest", host, false, out _) &&
                !layers.TryPlace(CourtyardAttachments.Clip, "stash", host, false, out _) &&
                !layers.TryPlace(null, "idle", host, false, out _) &&
                !layers.TryPlace("absent", "idle", host, false, out _), "Missing or hidden parts must leave the base clear.");
            Debug.Log("RR_ATTACHMENTS_PASS 19 visible resident frames, both facings, lift, furnishing, off and hidden cases");
        }

        private static void VerifyProjectedCourtyard()
        {
            var atlas = Resources.Load<Texture2D>("RaccoonRowProjectedFurnishings");
            var scenery = Resources.Load<Texture2D>("RaccoonRowProjectedScenery");
            Require(atlas != null && atlas.width == 2048 && atlas.height == 1536 &&
                scenery != null && scenery.width == 1280 && scenery.height == 2048,
                "Projected art resources are missing or resized; authored anchor registration is required.");
            int count = 0;
            for (int anchor = 0; anchor < CourtyardGrid.AnchorCount; anchor++)
            {
                if (!CourtyardGrid.Fits(anchor, CourtyardGrid.Building.Stash)) continue;
                Rect footprint = CourtyardGrid.WorldFootprint(anchor, CourtyardGrid.Building.Stash);
                Vector2 screen = CourtyardProjection.ToScreen(footprint.center);
                Require(Vector2.Distance(CourtyardProjection.ToWorld(screen), footprint.center) < .001f,
                    "Projected footprint did not round-trip to its saved grid location.");
                Require(CourtyardProjection.TryPickAnchor(screen, CourtyardGrid.Building.Stash, out int picked) && picked == anchor,
                    "Projected center selected a different logical anchor.");
                foreach (Vector2 corner in new[] { footprint.min, footprint.max,
                    new Vector2(footprint.xMin, footprint.yMax), new Vector2(footprint.xMax, footprint.yMin) })
                {
                    Vector2 matrix = CourtyardProjection.GroundMatrix.MultiplyPoint3x4(corner);
                    Require(Vector2.Distance(matrix, CourtyardProjection.ToScreen(corner)) < .001f,
                        "Grid rendering and hit-test projection disagree.");
                }
                count++;
            }
            Require(count > 27, "Ground coverage did not expand beyond the legacy strip.");
            Require(!CourtyardProjection.TryPickAnchor(new Vector2(180, 590), CourtyardGrid.Building.Stash, out _),
                "HUD tap leaked into the placement grid.");
            Require(!CourtyardProjection.TryPickAnchor(CourtyardProjection.TileToScreen(new Vector2(20, 16)),
                CourtyardGrid.Building.Stash, out _), "Off-grid footprint was accepted.");
            var model = new CourtyardModel(() => 0f);
            model.BeginPlacement(); model.TryTargetPlot(Left);
            var state = model.Capture(DateTime.UtcNow.Ticks);
            var restored = CourtyardModel.Restore(state, state.savedUtcTicks);
            Require(restored.StashPlot == Left && restored.Scrap == model.Scrap,
                "Existing coordinates or progress changed on projected restore.");
            Vector2 center = CourtyardModel.PlotCenter(Middle);
            CourtyardView.EvaluateProjectedSortingPose(center, 0, 0, out Vector2 source, out bool held);
            Require(!held && Vector2.Distance(source, CourtyardProjection.ToScreen(center) + new Vector2(4, 0)) < .001f,
                "Washer source is not registered to the authored near-edge tray.");
            CourtyardView.EvaluateProjectedSortingPose(center, 0, 1.79f, out Vector2 end, out held);
            CourtyardView.EvaluateProjectedSortingPose(center, 1, 0, out Vector2 next, out _);
            Require(!held && Vector2.Distance(end, next) < .001f, "Projected sorting cycle jumps between trays.");
            Require(CourtyardProjection.Direction(Vector2.right).x > 0 && CourtyardProjection.Direction(Vector2.up).x < 0,
                "Walking on the second ground axis must face the opposite screen direction.");
            Debug.Log("RR_PROJECTION_PASS expanded anchors, footprint corners, HUD/outside rejection, unchanged saves, tabletop registration and facing");
        }

        private static void VerifyFullBleedViewport()
        {
            Vector2[] screens = { new Vector2(360,640), new Vector2(360,840),
                new Vector2(1080,2424), new Vector2(768,1024), new Vector2(375,812) };
            Rect[] safeAreas = { new Rect(0,0,360,640), new Rect(0,24,360,780),
                new Rect(0,0,1080,2282), new Rect(0,20,768,984), new Rect(0,34,375,728) };
            for(int i=0;i<screens.Length;i++)
            {
                Rect viewport = CourtyardView.CanvasViewport(screens[i], safeAreas[i], out float scale, out Vector2 offset);
                Require(Vector2.Distance(viewport.min * scale + offset, Vector2.zero) < .001f &&
                    Vector2.Distance(viewport.max * scale + offset, screens[i]) < .001f,
                    "Full-bleed backdrop leaves a physical display edge uncovered.");
                Rect art = CourtyardProjection.SceneryBounds;
                Require(viewport.xMin >= art.xMin && viewport.yMin >= art.yMin &&
                    viewport.xMax <= art.xMax && viewport.yMax <= art.yMax,
                    "Portrait display exceeds the authored environment overscan.");
                for(int anchor=0;anchor<CourtyardGrid.AnchorCount;anchor++)
                {
                    if(!CourtyardGrid.Fits(anchor,CourtyardGrid.Building.Stash))continue;
                    Vector2 canvas = CourtyardProjection.ToScreen(CourtyardModel.PlotCenter(anchor));
                    Require(canvas.y < 499 && canvas.x > 0 && canvas.x < 360, "Placement target obscured by tray or edge.");
                    Vector2 physical = canvas * scale + offset;
                    Require(CourtyardProjection.TryPickAnchor((physical-offset)/scale,CourtyardGrid.Building.Stash,out int picked) && picked==anchor,
                        "Full-bleed view changed a safe-area placement hit target.");
                }
            }
            Debug.Log("RR_FULL_BLEED_PASS five portrait/safe-area layouts cover all edges; all physical placement mappings preserve anchors");
        }

        [InitializeOnLoadMethod]
        private static void Register()
        {
            if (!SessionState.GetBool(Running, false)) return;
            EditorApplication.update += Verify;
        }

        private static void Verify()
        {
            if (!EditorApplication.isPlaying) return;
            try
            {
                var view = UnityEngine.Object.FindFirstObjectByType<CourtyardView>();
                Require(view != null && view.Model != null, "Saved scene did not start the runtime controller.");
                CourtyardModel model = view.Model;
                switch (phase)
                {
                    case 0:
#if UNITY_IOS || UNITY_ANDROID
                        Require(Application.targetFrameRate == 60, "The saved scene did not request 60 fps for mobile.");
#endif
                        Require(Camera.main != null && Camera.main.orthographic, "Saved courtyard camera missing.");
                        var bindings = new SerializedObject(view);
                        Require(bindings.FindProperty("greenPortrait").objectReferenceValue != null &&
                            bindings.FindProperty("orangePortrait").objectReferenceValue != null &&
                            bindings.FindProperty("pipPortrait").objectReferenceValue != null,
                            "Approved portraits were not linked.");
                        VerifyViewLifecycle();
                        started = EditorApplication.timeSinceStartup;
                        initialResident = model.ResidentAt(0).Position;
                        initialTraveler = model.ResidentAt(1).Position;
                        Require(model.BeginPlacement(), "Build cannot start.");
                        Require(!model.TryPlaceStash(-1), "Invalid plot was accepted.");
                        model.CancelPlacement();
                        Require(model.Scrap == CourtyardModel.SnackCost && model.StashPlot == -1, "Cancel changed the yard.");
                        Require(model.ResidentAt(1).Activity == CourtyardModel.Activity.Rest &&
                            model.ResidentAt(1).Position == CourtyardModel.NestSpot(1), "Courtyard did not start with the traveler resting in the Nest.");
                        Require(!model.HasBottleCap && model.CrewCount == 2 && model.NestCapacity == 2 &&
                            !model.TryUpgradeNest() && !model.TryRecruit(), "Growth unlocked or spent resources too early.");
                        Require(model.TryStartScavenge() && !model.TryStartScavenge(), "Trip did not start once.");
                        lastRemaining = model.ScavengeRemaining;
                        phase = 1;
                        break;
                    case 1:
                        double elapsed = EditorApplication.timeSinceStartup - started;
                        if (elapsed > 45) throw new Exception("Timed out waiting for the full scavenging trip.");
                        Require(!float.IsNaN(model.ScavengeRemaining) && model.ScavengeRemaining >= 0 &&
                            model.ScavengeRemaining <= lastRemaining, "Timer did not count down correctly.");
                        lastRemaining = model.ScavengeRemaining;
                        if (model.ScavengeStage == CourtyardModel.TripStage.Departing)
                            sawDepartureGate |= model.GateOpen;
                        if (model.ScavengeStage == CourtyardModel.TripStage.Scavenging)
                        {
                            Require(!model.GateOpen, "Gate stayed open after departure.");
                            if (model.StashPlot < 0)
                            {
                                Require(model.BeginPlacement() && model.TryPlaceStash(Middle), "Could not build during a trip.");
                                Require(model.Scrap == 0 && !model.BeginPlacement(), "Purchase was not applied once.");
                            }
                            sawSnackingDuringTrip |= model.SnacksTaken > 0;
                        }
                        if (model.ScavengeStage == CourtyardModel.TripStage.Returning)
                            sawReturnGate |= model.GateOpen;
                        if (model.CompletedTrips == 0)
                        {
                            Require(!model.HasBottleCap && !model.LastTripFoundBottleCap && model.Food == 0, "First-trip rewards arrived before return.");
                            if (model.StashPlot >= 0)
                                Require(model.Scrap == 0 && model.LastTripScrap == 0, "Loot awarded before return.");
                            break;
                        }
                        Require(sawDepartureGate && sawReturnGate && !model.GateOpen, "Gate did not open and close at both crossings.");
                        Require(sawSnackingDuringTrip && Vector2.Distance(initialResident, model.ResidentAt(0).Position) > 1,
                            "Resident did not carry on at home during the trip.");
                        Require(Vector2.Distance(initialTraveler, model.ResidentAt(1).Position) > 1, "traveler did not move.");
                        reward = model.LastTripScrap;
                        Require((reward == 2 || reward == 4) && model.Scrap == reward && model.CompletedTrips == 1,
                            "Trip loot did not land exactly once.");
                        Require(model.HasBottleCap && model.LastTripFoundBottleCap && model.Food == 1, "First return did not unlock the first find.");
                        started = EditorApplication.timeSinceStartup;
                        phase = 2;
                        break;
                    case 2:
                        if (EditorApplication.timeSinceStartup - started < 1) break;
                        Require(model.Scrap == reward && model.CompletedTrips == 1 && model.HasBottleCap,
                            "Trip award changed again after returning.");
                        Require(model.TryUpgradeNest() && model.NestCapacity == 3 && model.CrewCount == 2 &&
                            model.Scrap == reward - CourtyardModel.NestUpgradeCost && !model.TryUpgradeNest(),
                            "Nest upgrade did not spend once and add one spot.");
                        Require(model.TryRecruit() && model.CrewCount == 3 && model.Food == 0 && !model.TryRecruit(),
                            "Recruit did not spend food once and add one resident.");
                        started = EditorApplication.timeSinceStartup;
                        phase = 3;
                        break;
                    case 3:
                        if (EditorApplication.timeSinceStartup - started > 10) throw new Exception("Recruit did not reach the new nest spot.");
                        if (model.Recruit.Activity != CourtyardModel.Activity.Rest) break;
                        Require(model.Recruit.Position == CourtyardModel.NestSpot(2), "Recruit rested at the wrong nest spot.");
                        Debug.Log("DD_SMOKE_PASS Furnishing and resident pose atlases, first find badge, four-pose gait, courtyard grid and legacy migration, snack/relocation, gate and find, Nest/recruit, Sort Station reach and handoff, save recovery, durable return receipts and pause/resume checkpoints");
                        Finish(0);
                        break;
                }
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                Finish(1);
            }
        }

        private static void VerifyPresetTable()
        {
            foreach (var pair in new[] { (0f, 2), (0.799f, 2), (0.8f, 4), (1f, 4) })
            {
                int rolls = 0;
                var model = new CourtyardModel(() => { rolls++; return pair.Item1; });
                Require(model.TryStartScavenge(), "Model trip could not start.");
                for (int i = 0; i < 400; i++) model.Tick(0.1f);
                Require(rolls == 1 && model.LastTripScrap == pair.Item2 &&
                    model.Scrap == CourtyardModel.SnackCost + pair.Item2 && model.CompletedTrips == 1 &&
                    model.HasBottleCap && model.LastTripFoundBottleCap && model.Food == 1,
                    "Preset zone table selected or awarded the wrong loot.");
                Require(model.TryStartScavenge() && model.LastTripScrap == 0, "Next trip could not start cleanly.");
                for (int i = 0; i < 400; i++) model.Tick(0.1f);
                Require(rolls == 2 && model.CompletedTrips == 2 &&
                    model.Scrap == CourtyardModel.SnackCost + 2 * pair.Item2 &&
                    model.HasBottleCap && !model.LastTripFoundBottleCap && model.Food == 1, "Repeat trip awarded the wrong loot or rediscovered the first find.");
            }
        }

        private static void VerifyCollectionBadge()
        {
            long now = DateTime.UtcNow.Ticks;
            var model = new CourtyardModel(() => 0f);
            int revision = model.ProgressRevision;
            model.MarkBottleCapSeen();
            Require(!model.IsBottleCapUnread && model.ProgressRevision == revision,
                "A fresh yard changed when marking an absent collectible seen.");
            Require(model.TryStartScavenge(), "The first collection trip could not start.");
            model.ApplyAwayProgress(CourtyardModel.ScavengeSeconds + 10);
            int reward = model.Scrap;
            Require(model.HasBottleCap && model.IsBottleCapUnread && model.Food == 1,
                "An offline first find did not mark Collection new.");

            // Round-trip the JSON, not just the live snapshot object.
            var saved = JsonUtility.FromJson<CourtyardSnapshot>(JsonUtility.ToJson(model.Capture(now)));
            var reopened = CourtyardModel.Restore(saved, now);
            Require(reopened.IsBottleCapUnread && reopened.HasBottleCap && reopened.Scrap == reward,
                "Reload changed the first reward or lost its unread flag.");

            revision = reopened.ProgressRevision;
            reopened.MarkBottleCapSeen();
            reopened.MarkBottleCapSeen();
            Require(!reopened.IsBottleCapUnread && reopened.ProgressRevision == revision + 1,
                "Opening Collection did not clear the badge exactly once.");
            var seen = CourtyardModel.Restore(reopened.Capture(now), now);
            Require(seen.HasBottleCap && !seen.IsBottleCapUnread && seen.Scrap == reward,
                "Reopening the yard re-flagged a seen first find.");
            Require(seen.TryStartScavenge(), "The next collection trip could not start.");
            seen.ApplyAwayProgress(CourtyardModel.ScavengeSeconds + 10);
            Require(!seen.IsBottleCapUnread && seen.HasBottleCap && seen.CompletedTrips == 2,
                "A repeat scavenge re-flagged the first find.");

            var legacy = JsonUtility.FromJson<CourtyardSnapshot>(
                "{\"version\":2,\"savedUtcTicks\":" + now + ",\"stashPlot\":-1,\"sortPlot\":-1,\"trips\":1}");
            var migrated = CourtyardModel.Restore(legacy, now);
            Require(migrated.HasBottleCap && !migrated.IsBottleCapUnread,
                "An old save without the optional field should keep its find without showing a new badge.");
        }

        private static void VerifyNestAndSnackSpots()
        {
            Require(Vector2.Distance(CourtyardModel.NestSpot(0), CourtyardModel.NestSpot(1)) > 40,
                "Rest spots do not leave readable space.");
            for (int plot = 0; plot < CourtyardGrid.AnchorCount; plot++)
            {
                if (!CourtyardGrid.Fits(plot, CourtyardGrid.Building.Stash)) continue;
                var model = new CourtyardModel();
                Require(model.BeginPlacement(), "Placement did not begin.");
                if (!model.CanTargetPlot(plot)) continue;
                Require(model.TryPlaceStash(plot) && model.ResidentAt(0).Activity == CourtyardModel.Activity.WalkToStash,
                    "Resident did not respond to the first build.");
                bool pickedUp = false, carried = false, ate = false;
                for (int i = 0; i < 600 && model.SnacksTaken == 0; i++)
                {
                    model.Tick(.1f);
                    var resident = model.ResidentAt(0);
                    switch (resident.Activity)
                    {
                        case CourtyardModel.Activity.PickUpCookie:
                            pickedUp = true;
                            Require(resident.HasCookie && resident.Position == CourtyardModel.CookiePickup(plot), "Cookie did not transfer at the stash.");
                            break;
                        case CourtyardModel.Activity.CarryCookie:
                            carried = true;
                            Require(pickedUp && resident.HasCookie, "Resident carried a cookie before picking it up.");
                            break;
                        case CourtyardModel.Activity.EatCookie:
                            ate = true;
                            Require(carried && resident.HasCookie && resident.Position == CourtyardModel.CookieSeat(plot) &&
                                Vector2.Distance(resident.Position, CourtyardModel.CookiePickup(plot)) > 35, "Resident did not sit separately with the cookie.");
                            break;
                    }
                }
                Require(pickedUp && carried && ate && model.SnacksTaken == 1 && !model.ResidentAt(0).HasCookie,
                    "Snack must count once, after the seated bite.");
                for (int i = 0; i < 400 && model.ResidentAt(0).Activity != CourtyardModel.Activity.Rest; i++) model.Tick(.1f);
                Require(model.ResidentAt(0).Activity == CourtyardModel.Activity.Rest && model.ResidentAt(0).Position == CourtyardModel.NestSpot(0),
                    "Resident did not reach its own nesting spot.");
            }
        }

        private static void VerifyGrowthWithCommonLoot()
        {
            foreach (bool buildFirst in new[] { true, false })
            {
                var model = new CourtyardModel(() => 0f);
                if (buildFirst) Require(model.BeginPlacement() && model.TryPlaceStash(Left), "Early stash placement failed.");
                Require(model.TryStartScavenge(), "Could not start growth fixture trip.");
                for (int i = 0; i < 400; i++) model.Tick(.1f);
                Require(model.LastTripScrap == 2 && model.Food == 1 && !model.TryRecruit(),
                    "Ordinary first trip has the wrong rewards or recruited without room.");
                Require(model.TryUpgradeNest() && model.TryRecruit(), "Ordinary first trip could not fund growth.");
                if (!buildFirst) Require(model.BeginPlacement() && model.TryPlaceStash(Left), "Growth prevented the first stash.");
                Require(model.CrewCount == 3 && model.Scrap == 0 && model.Food == 0 &&
                    !model.TryUpgradeNest() && !model.TryRecruit(), "Growth balances or capacity are inconsistent.");
            }
        }

        private static void VerifySortingReach()
        {
            for (int plot = 0; plot < CourtyardGrid.AnchorCount; plot++)
            {
                if (!CourtyardGrid.Fits(plot, CourtyardGrid.Building.Sort)) continue;
                Vector2 center = CourtyardModel.PlotCenter(plot, CourtyardGrid.Building.Sort);
                Vector2 worldStance = CourtyardModel.SortApproach(plot);
                if (!CourtyardNavigation.OnGround(worldStance)) continue;
                Vector2 stance = CourtyardProjection.ToScreen(worldStance) / CourtyardProjection.ActorScale;
                Require(worldStance.x > center.x + 32 && CourtyardNavigation.Ground.Contains(worldStance) && worldStance.y > center.y,
                    "The side-on sorting stance blocks the approach lane.");
                for (int sorted = 0; sorted < 2; sorted++)
                {
                    CourtyardView.EvaluateSortingPose(center, sorted, 0, out Vector2 start, out bool resting);
                    CourtyardView.EvaluateSortingPose(center, sorted, .38f, out Vector2 pickup, out bool pickedUp);
                    CourtyardView.EvaluateSortingPose(center, sorted, .83f, out Vector2 mid, out bool held);
                    CourtyardView.EvaluateSortingPose(center, sorted, 1.28f, out Vector2 end, out bool released);
                    CourtyardView.EvaluateSortingPose(center, sorted + 1, 0, out Vector2 next, out _);
                    Require(!resting && pickedUp && start == pickup && held && mid.y < start.y - 6.9f &&
                        Mathf.Abs(mid.x - center.x) < .01f && !released && end == next &&
                        Mathf.Approximately(Mathf.Abs(start.x - end.x), 26),
                        "A washer duplicated, jumped at pickup/set-down, or reset after a completed sort.");
                    CourtyardView.EvaluateProjectedSortingPose(center, sorted, 0, out Vector2 projectedStart, out _);
                    CourtyardView.EvaluateProjectedSortingPose(center, sorted, CourtyardModel.SortSeconds, out Vector2 projectedEnd, out _);
                    var initialPaw = CourtyardView.EvaluateSortingArm(stance, projectedStart / CourtyardProjection.ActorScale, 0, false, out _, out Vector2 initialLean);
                    var returnedPaw = CourtyardView.EvaluateSortingArm(stance, projectedEnd / CourtyardProjection.ActorScale, CourtyardModel.SortSeconds, false,
                        out _, out Vector2 returnedLean);
                    Require(initialPaw == returnedPaw && initialLean == Vector2.zero && returnedLean == Vector2.zero,
                        "The sort pose did not recover to the standing baseline.");
                    Vector2 priorPaw = initialPaw;
                    int priorPose = CourtyardView.SortingPoseFrame(0);
                    for (int step = 1; step <= 180; step++)
                    {
                        float age = step / 180f * CourtyardModel.SortSeconds;
                        CourtyardView.EvaluateProjectedSortingPose(center, sorted, age, out Vector2 washer, out bool carrying);
                        washer /= CourtyardProjection.ActorScale;
                        Vector2 paw = CourtyardView.EvaluateSortingArm(stance, washer, age, carrying,
                            out Vector2 shoulder, out Vector2 lean);
                        int pose = CourtyardView.SortingPoseFrame(age);
                        Require((!carrying || paw == washer) && (pose != priorPose || paw == priorPaw) &&
                            Vector2.Distance(paw, priorPaw) < 12f && Vector2.Distance(shoulder, paw) < 12f && lean == Vector2.zero,
                            "Sorting lost contact, interpolated an authored hold, or exceeded its short bent reach: age=" + age + " phase=" + pose + "/" + priorPose + " step=" + Vector2.Distance(paw, priorPaw) + " span=" + Vector2.Distance(shoulder, paw) + " contact=" + Vector2.Distance(paw, washer));
                        priorPose = pose;
                        priorPaw = paw;
                    }
                }
            }
        }

        private static void VerifyMovingStashAndSorting()
        {
            var model = new CourtyardModel(() => 0f);
            Require(!model.BeginMoveStash() && !model.BeginBuildSort(), "Unavailable plot operations were accepted.");
            Require(model.BeginPlacement() && model.TryTargetPlot(Left), "Could not place first furnishing.");
            Require(model.BeginMoveStash() && !model.TryTargetPlot(Left) && !model.TryTargetPlot(CourtyardGrid.AnchorCount),
                "Move accepted current or invalid plot.");
            model.CancelPlacement();
            Require(model.StashPlot == Left && model.Scrap == 0, "Cancel changed a placed furnishing or charged scrap.");
            for (int i = 0; i < 300 && model.ResidentAt(0).Activity != CourtyardModel.Activity.PickUpCookie; i++) model.Tick(.1f);
            Require(model.ResidentAt(0).Activity == CourtyardModel.Activity.PickUpCookie, "Could not arrange mid-pickup test.");
            Require(model.BeginMoveStash() && model.TryTargetPlot(Middle) && model.Scrap == 0 &&
                model.ResidentAt(0).Activity == CourtyardModel.Activity.WalkToStash && !model.ResidentAt(0).HasCookie,
                "Moving while picking up must retarget without teleporting or paying.");
            for (int i = 0; i < 300 && model.ResidentAt(0).Activity != CourtyardModel.Activity.CarryCookie; i++) model.Tick(.1f);
            Require(model.ResidentAt(0).Activity == CourtyardModel.Activity.CarryCookie &&
                model.ResidentAt(0).Position == CourtyardModel.CookiePickup(Middle), "Resident did not use the moved furnishing.");
            Require(model.BeginMoveStash() && model.TryTargetPlot(Right) && model.ResidentAt(0).HasCookie,
                "Moving after the handoff should not delete the carried cookie.");
            for (int i = 0; i < 150 && model.ResidentAt(0).Activity != CourtyardModel.Activity.EatCookie; i++) model.Tick(.1f);
            Require(model.ResidentAt(0).Activity == CourtyardModel.Activity.EatCookie &&
                model.ResidentAt(0).Position == CourtyardModel.CookieSeat(Middle), "Moving sent the held cookie to the wrong seat.");
            for (int i = 0; i < 300 && model.SnackVisitor?.Activity != CourtyardModel.Activity.PickUpCookie; i++) model.Tick(.1f);
            Require(model.SnackVisitor?.Activity == CourtyardModel.Activity.PickUpCookie &&
                model.SnackVisitor.Position == CourtyardModel.CookiePickup(Right) && model.SnacksTaken == 1,
                "Next visit did not use the current furnishing or a snack was counted twice.");
            Require(model.TryStartScavenge(), "First fixture trip failed to start.");
            for (int i = 0; i < 400; i++) model.Tick(.1f);
            Require(model.TryUpgradeNest() && model.TryRecruit() && !model.BeginBuildSort(),
                "Growth could not be bought or Sort was offered without enough scrap.");
            Require(model.TryStartScavenge(), "Second fixture trip failed to start.");
            for (int i = 0; i < 400; i++) model.Tick(.1f);
            Require(model.BeginBuildSort() && !model.TryTargetPlot(Right) && model.Scrap == 2,
                "Sort could replace the stash or spent scrap on rejected placement.");
            model.CancelPlacement();
            Require(model.SortPlot == -1 && model.Scrap == 2, "Cancel bought a Sort Station.");
            Require(model.BeginBuildSort() && model.TryTargetPlot(Middle) && model.SortPlot == Middle &&
                model.Scrap == 0 && !model.BeginBuildSort(), "Sort must buy exactly one open plot.");
            Require(model.BeginMoveStash() && !model.TryTargetPlot(Middle) && model.TryTargetPlot(Left),
                "Relocation must reject the built Sort Station without trapping placement.");
            bool sawSort = false;
            for (int i = 0; i < 250 && model.ItemsSorted == 0; i++)
            {
                model.Tick(.1f);
                if (model.SortVisitor?.Activity != CourtyardModel.Activity.Sort) continue;
                Require(model.SortVisitor.Position == CourtyardModel.SortApproach(Middle), "Pip did not approach a usable edge.");
                sawSort = true;
            }
            Require(sawSort && model.ItemsSorted == 1 && model.Scrap == 0, "Sorting is a visible action, not passive income.");
        }

        private static void VerifyGridAndLegacyMigration()
        {
            var stash = CourtyardGrid.Building.Stash;
            var sort = CourtyardGrid.Building.Sort;
            int pointCount = 0;
            for (int anchor = 0; anchor < CourtyardGrid.AnchorCount; anchor++)
            {
                if (!CourtyardGrid.Fits(anchor, stash)) continue;
                pointCount++;
                bool roomForSort = false;
                for (int other = 0; other < CourtyardGrid.AnchorCount; other++)
                    roomForSort |= CourtyardGrid.Fits(other, sort) &&
                        CourtyardGrid.HasClearance(anchor, stash, other, sort);
                Require(roomForSort, "A valid first placement blocks all later Sort Station choices.");
            }
            Require(pointCount > 27 && !CourtyardGrid.Fits(CourtyardGrid.Anchor(-2, -1), stash) &&
                !CourtyardGrid.Fits(CourtyardGrid.Anchor(17, 15), stash), "Ground count or boundary fits were wrong.");
            Require(!CourtyardGrid.HasClearance(Left, stash, Left + 1, sort) &&
                !CourtyardGrid.HasClearance(Left, stash, Left + 2, sort) &&
                CourtyardGrid.HasClearance(Left, stash, Middle, sort), "One-cell buffer was not enforced.");

            const long now = 639000000000000000;
            var legacy = new CourtyardSnapshot
            {
                version = 1, savedUtcTicks = now, stashPlot = 2, sortPlot = 0,
                recruited = true, nestUpgraded = true, trips = 2, scrap = 12, tripScrap = 4, tripSeconds = 8
            };
            Require(CourtyardSaveStore.IsValid(legacy), "Previously valid v1 save was rejected.");
            var migrated = CourtyardModel.Restore(legacy, now, () => throw new InvalidOperationException("Trip was rerolled."));
            Require(migrated.StashPlot == Right && migrated.SortPlot == Left && migrated.CrewCount == 3 &&
                migrated.Scrap == 12 && migrated.ScavengeRemaining == 8 && migrated.CompletedTrips == 2 &&
                migrated.HasBottleCap, "Migration lost placement, progress, or the pending haul.");
            var saved = migrated.Capture(now);
            Require(saved.version == CourtyardSaveStore.CurrentVersion && CourtyardSaveStore.IsValid(saved),
                "Migration did not write a valid v2 snapshot.");
            saved.sortPlot = Right - 2;
            Require(!CourtyardSaveStore.IsValid(saved), "Persisted placements accepted a missing clearance cell.");
            Require(migrated.BeginMoveStash() &&
                migrated.CheckPlacement(Right) == CourtyardModel.PlacementCheck.Unchanged &&
                migrated.CheckPlacement(Left + 2) == CourtyardModel.PlacementCheck.TooClose &&
                !migrated.TryTargetPlot(Left + 2) && migrated.Scrap == 12 &&
                migrated.TryTargetPlot(Middle) && migrated.Scrap == 12,
                "Blocked relocation changed state, or a valid free relocation failed.");
        }

        private static void VerifyResidentConstruction()
        {
            // Decode a private texture: never change the asset's readability/import policy.
            var atlas = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                Require(ImageConversion.LoadImage(atlas, File.ReadAllBytes(
                    "Assets/DumpsterDynasty/Resources/RaccoonRowResidentPoses.png")), "Cannot decode resident art.");
                var pixels = atlas.GetPixels32();
                Func<int, int, Color32> pixel = (x, y) => pixels[(atlas.height - 1 - y) * atlas.width + x];
                for (int slot = 0; slot < 3; slot++)
                {
                    for (int frame = -1; frame < 4; frame++)
                    {
                        Rect cell = CourtyardView.ResidentFigureCell(slot, frame);
                        Require(cell.xMin >= 0 && cell.xMax <= 256 && cell.yMin >= 128 && cell.yMax <= 512,
                            "Full-body cell escaped the atlas.");
                        int x0 = (int)cell.x * 4, y0 = (int)cell.y * 4;
                        var seen = new bool[256 * 256];
                        int majorComponents = 0;
                        for (int seed = 0; seed < seen.Length; seed++)
                        {
                            if (seen[seed] || pixel(x0 + seed % 256, y0 + seed / 256).a < 64) continue;
                            var queue = new System.Collections.Generic.Queue<int>();
                            queue.Enqueue(seed); seen[seed] = true; int size = 0;
                            while (queue.Count > 0)
                            {
                                int at = queue.Dequeue(); size++;
                                int x = at % 256, y = at / 256;
                                foreach (int next in new[] { x > 0 ? at - 1 : -1, x < 255 ? at + 1 : -1,
                                    y > 0 ? at - 256 : -1, y < 255 ? at + 256 : -1 })
                                {
                                    if (next < 0 || seen[next] || pixel(x0 + next % 256, y0 + next / 256).a < 64) continue;
                                    seen[next] = true; queue.Enqueue(next);
                                }
                            }
                            if (size > 32) majorComponents++;
                        }
                        Require(majorComponents == 1, "Resident pose has a detached limb or tail silhouette.");
                    }
                    Rect rest = CourtyardView.ResidentFigureCell(slot, 0, true);
                    for (int bend = 1; bend < 3; bend++)
                    {
                        Rect pose = CourtyardView.ResidentFigureCell(slot, bend, true);
                        for (int y = 225; y < 256; y++)
                            for (int x = 0; x < 256; x++)
                                Require(pixel((int)rest.x * 4 + x, (int)rest.y * 4 + y).Equals(
                                    pixel((int)pose.x * 4 + x, (int)pose.y * 4 + y)),
                                    "Sorting bend moved the planted lower legs or paws.");
                    }
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(atlas); }
        }

        private static void VerifyWalkPresentation()
        {
            for (int frame = 0; frame < 4; frame++)
            {
                float start = frame * .25f;
                Require(CourtyardView.WalkFrame(start) == frame &&
                    CourtyardView.WalkFrame(start + .249f) == frame, "Walk poses need four equal holds.");
            }
            Require(CourtyardView.WalkFrame(1f) == 0, "Walk cycle dropped or repeated a frame at its seam.");

            var yard = new CourtyardModel(() => 0f);
            yard.Tick(.02f);
            var resident = yard.ResidentAt(0);
            Require(resident.WalkVelocity.magnitude > 25 && resident.WalkVelocity.magnitude < 33 &&
                yard.ResidentAt(1).WalkAge == 0 && yard.ResidentAt(1).WalkVelocity == Vector2.zero,
                "Roaming or stillness gave the wrong presentation state.");
            Require(yard.TryStartScavenge(), "Unable to dispatch walker from the courtyard.");
            var traveler = yard.Traveler;
            bool outward = false, inward = false, directionChecked = false, waited = false;
            for (int i = 0; i < 1200 && yard.ScavengeStage != CourtyardModel.TripStage.None; i++)
            {
                yard.Tick(.02f);
                float speed = traveler.WalkVelocity.magnitude;
                if (speed > 85)
                {
                    Require(speed < 91, "Walk presentation changed the gate speed.");
                    outward |= yard.ScavengeStage == CourtyardModel.TripStage.Departing;
                    inward |= yard.ScavengeStage == CourtyardModel.TripStage.Returning;
                    Vector2 velocity = traveler.WalkVelocity;
                    if (Mathf.Abs(velocity.x) > Mathf.Abs(velocity.y) * .35f)
                    {
                        Require(traveler.FacesLeft == (velocity.x < 0), "Facing disagrees with the walking direction.");
                        directionChecked = true;
                    }
                }
                waited |= yard.ScavengeStage == CourtyardModel.TripStage.Returning &&
                    !yard.ShowTraveler && speed == 0 && traveler.WalkAge == 0;
            }
            Require(outward && inward && directionChecked && waited && yard.CompletedTrips == 1,
                "Gate presentation missed a crossing, turn, or stationary hold.");
        }

        private static void VerifyGateChoreography()
        {
            var atlas = Resources.Load<Texture2D>("RaccoonRowFlatGate");
            Require(atlas != null && atlas.width == 512 && atlas.height == 512, "Flat gate atlas missing or resized.");
            float closed = CourtyardView.GateClearWidth(0);
            float partlyOpen = CourtyardView.GateClearWidth(.5f);
            float open = CourtyardView.GateClearWidth(1);
            Require(closed == 0 && partlyOpen > 0 && partlyOpen < open && open >= 60,
                "Gate leaf geometry does not give the 50-pixel resident enough clearance.");
            var yard = new CourtyardModel(() => 0);
            Require(yard.GateOpening == 0 && yard.ShowTraveler && yard.TryStartScavenge(),
                "The gate did not start shut with the traveler at home.");
            var traveler = yard.Traveler;
            var previousStage = yard.ScavengeStage;
            bool approachSwing = false, departureClose = false, awayClosed = false;
            bool returnSwing = false, returnClose = false, firstReturnFrame = true;
            bool crossedOut = false, crossedIn = false;
            for (int i = 0; i < 1500 && yard.ScavengeStage != CourtyardModel.TripStage.None; i++)
            {
                Vector2 position = traveler.Position;
                yard.Tick(.02f);
                var stage = yard.ScavengeStage;
                float opening = yard.GateOpening;
                Require(opening >= 0 && opening <= 1, "Gate swing escaped its normalized range.");
                bool partial = opening > 0 && opening < 1;
                if (stage == CourtyardModel.TripStage.Departing) approachSwing |= partial;
                if (stage == CourtyardModel.TripStage.Scavenging)
                {
                    Require(!yard.ShowTraveler, "traveler was visible during the alley timer.");
                    departureClose |= partial;
                    awayClosed |= opening == 0;
                }
                if (stage == CourtyardModel.TripStage.Returning)
                {
                    if (firstReturnFrame)
                    {
                        Require(opening == 0 && !yard.ShowTraveler, "traveler appeared before the return swing.");
                        firstReturnFrame = false;
                    }
                    if (partial && !yard.ShowTraveler)
                    {
                        returnSwing = true;
                        Require(position == traveler.Position, "traveler moved into a closed doorway.");
                    }
                    returnClose |= partial && yard.ShowTraveler;
                }
                if (position.x == 180 && position.y != traveler.Position.y &&
                    Mathf.Min(position.y, traveler.Position.y) < CourtyardNavigation.GateMouth.y && yard.ShowTraveler)
                {
                    Require(yard.GateOpen, "traveler crossed a partly shut gate.");
                    crossedOut |= previousStage == CourtyardModel.TripStage.Departing;
                    crossedIn |= stage == CourtyardModel.TripStage.Returning;
                }
                previousStage = stage;
            }
            Require(approachSwing && departureClose && awayClosed && returnSwing && returnClose &&
                crossedOut && crossedIn, "A gate animation phase was skipped.");
            Require(yard.GateOpening == 0 && yard.ShowTraveler && yard.CompletedTrips == 1 &&
                yard.Scrap == 4 && yard.Food == 1, "Gate sequence changed first-haul settlement.");
        }

        private static void VerifyGateDistance(int stash)
        {
            const long now = 639000000000000000;
            var state = new CourtyardSnapshot { version = 2, savedUtcTicks = now, trips = 1,
                stashPlot = stash, sortPlot = -1 };
            var yard = CourtyardModel.Restore(state, now);
            Require(yard.TryStartScavenge() && yard.TravelSlot == 0, "Expected roaming green to depart.");
            var traveler = yard.Traveler;
            Vector2 start = traveler.Position, mouth = CourtyardNavigation.GateMouth;
            Vector2 home = new Vector2(106, 424);
            float outward = 0, inward = 0;
            for (int i = 0; i < 1500 && yard.TravelSlot >= 0; i++)
            {
                var phase = yard.ScavengeStage;
                Vector2 a = traveler.Position;
                yard.Tick(.02f);
                Vector2 b = traveler.Position;
                if (a.y < mouth.y || b.y < mouth.y) continue;
                Require(yard.Navigation.Clear(a,b), "Gate step entered a solid.");
                if (phase == CourtyardModel.TripStage.Departing) outward += Vector2.Distance(a,b);
                if (phase == CourtyardModel.TripStage.Returning) inward += Vector2.Distance(a,b);
            }
            // Plot 2 plus the four-unit body margin spans (112,270)..(184,342).
            // Compare the two possible taut paths around this single rectangle.
            Vector2 left = new Vector2(112,270);
            Vector2 nearRight = new Vector2(184,342), farRight = new Vector2(184,270);
            float Expected(Vector2 point) => stash < 0 ? Vector2.Distance(point,mouth) :
                Mathf.Min(Vector2.Distance(point,left) + Vector2.Distance(left,mouth),
                    Vector2.Distance(point,nearRight) + 72 + Vector2.Distance(farRight,mouth));
            Require(yard.TravelSlot == -1 && Vector2.Distance(traveler.Position,home) < .01f &&
                Mathf.Abs(outward - Expected(start)) < .05f && Mathf.Abs(inward - Expected(home)) < .05f,
                $"Gate length mismatch at plot {stash}: {outward}/{Expected(start)}, {inward}/{Expected(home)}.");
            Debug.Log($"RR_GATE_DISTANCE_PASS stash={stash} depart={outward:F3} return={inward:F3}");
        }

        private static void VerifyWorkRoutes(bool upgraded)
        {
            const long now = 639000000000000000;
            var state = new CourtyardSnapshot { version = 2, savedUtcTicks = now, stashPlot = 8,
                sortPlot = upgraded ? 11 : -1, nestUpgraded = upgraded, recruited = upgraded, trips = upgraded ? 1 : 0 };
            var yard = CourtyardModel.Restore(state, now);
            var previous = new Vector2[yard.CrewCount];
            var rested = new bool[yard.CrewCount];
            for (int tick = 0; tick < 2400; tick++)
            {
                for (int i = 0; i < previous.Length; i++) previous[i] = yard.ResidentAt(i).Position;
                yard.Tick(.05f);
                for (int i = 0; i < previous.Length; i++)
                {
                    var r = yard.ResidentAt(i);
                    Require(yard.Navigation.ForResident(i, previous[i], r.Position).Clear(previous[i], r.Position), "Work or Nest route crossed a solid.");
                    rested[i] |= r.Activity == CourtyardModel.Activity.Rest && r.Position == CourtyardModel.NestSpot(i);
                }
            }
            Require(Array.TrueForAll(rested, r => r) && yard.SnacksTaken > 0 && (!upgraded || yard.ItemsSorted > 0),
                "Enabled mats or work contacts could not be reached.");
        }

        private static void VerifyPlacementAccess()
        {
            var yard = new CourtyardModel();
            Require(yard.BeginPlacement() && yard.TryPlaceStash(Middle), "Could not set up relocation.");
            for (int i = 0; i < 600 && yard.SnackVisitor?.Activity != CourtyardModel.Activity.PickUpCookie; i++)
                yard.Tick(.05f);
            Require(yard.SnackVisitor?.Activity == CourtyardModel.Activity.PickUpCookie && yard.BeginMoveStash(),
                "Did not reach occupied contact.");
            int cover = CourtyardGrid.Anchor(3,2);
            int scrap = yard.Scrap;
            Require(yard.CheckPlacement(cover) == CourtyardModel.PlacementCheck.BlocksAccess &&
                !yard.TryTargetPlot(cover) && yard.StashPlot == Middle && yard.Scrap == scrap,
                "Relocation preview and commit failed to protect occupied feet.");
            int extension = CourtyardGrid.Anchor(8,1);
            Require(yard.CanTargetPlot(extension) && yard.TryTargetPlot(extension), "Clear extension rejected.");
            var save = yard.Capture(DateTime.UtcNow.Ticks);
            var restored = CourtyardModel.Restore(save,save.savedUtcTicks);
            Require(restored.StashPlot == extension && CourtyardGrid.Cells(extension,CourtyardGrid.Building.Stash).x == 8,
                "Extension anchor did not survive reload.");
            for (int id = 0; id < 32; id++)
                Require(CourtyardGrid.Anchor(id % 8,id / 8) == id, "Original plot ID moved.");
        }

        private static void VerifySharedResidentActions()
        {
            var yard = new CourtyardModel(() => 0);
            Require(yard.TryStartScavenge(), "No resident could leave on the first trip.");
            int first = yard.TravelSlot;
            for (int i = 0; i < 350; i++) yard.Tick(.1f);
            Require(yard.TryUpgradeNest() && yard.TryRecruit() && yard.TryStartScavenge(),
                "Could not set up three-resident dispatch.");
            int second = yard.TravelSlot;
            Require(second != first, "Scavenging was pinned to one resident.");
            for (int i = 0; i < 350; i++) yard.Tick(.1f);
            Require(yard.TryStartScavenge() && yard.TravelSlot != second, "Rotation did not advance.");
            // The cursor was initialized with two residents; let it reach the new third slot.
            if (yard.TravelSlot == first)
            {
                for (int i = 0; i < 350; i++) yard.Tick(.1f);
                Require(yard.TryStartScavenge(), "Could not start the next rotation slot.");
            }
            Require(yard.TravelSlot == 2, "The third resident could not participate in the rotation.");
            long now = DateTime.UtcNow.Ticks;
            var state = yard.Capture(now);
            var restored = CourtyardModel.Restore(state, now,
                () => throw new InvalidOperationException("Pending shared trip was rerolled."));
            Require(restored.TravelSlot == yard.TravelSlot && state.tripResident == yard.TravelSlot + 1,
                "Restoring a trip switched resident cosmetics.");
            state.version = 2; // Exercise the actual legacy wire contract, not a malformed v3 mirror.
            state.tripResident = 0;
            Require(CourtyardModel.Restore(state, now).TravelSlot == 1, "Legacy pending traveler was lost.");
            state.tripResident = 4;
            Require(!CourtyardSaveStore.IsValid(state), "Save accepted a nonexistent traveler.");
            for (int i = 0; i < 350; i++) yard.Tick(.1f);
            Require(yard.BeginPlacement() && yard.TryTargetPlot(Left) &&
                yard.BeginBuildSort() && yard.TryTargetPlot(Right), "Could not place the shared facilities.");
            var ate = new bool[3];
            var sorted = new bool[3];
            for (int i = 0; i < 5000; i++)
            {
                yard.Tick(.1f);
                for (int slot = 0; slot < yard.CrewCount; slot++)
                {
                    var activity = yard.ResidentAt(slot).Activity;
                    ate[slot] |= activity == CourtyardModel.Activity.EatCookie;
                    sorted[slot] |= activity == CourtyardModel.Activity.Sort;
                }
            }
            for (int slot = 0; slot < yard.CrewCount; slot++)
                Require(ate[slot] && sorted[slot], $"Resident {slot} could not use both shared facilities.");
        }

        private static void VerifySavesAndAwayReturn()
        {
            string directory = Path.Combine(Path.GetTempPath(), "rr-save-test-" + Guid.NewGuid().ToString("N"));
            var store = new CourtyardSaveStore(directory);
            long now = new DateTime(2026, 11, 27, 4, 0, 0, DateTimeKind.Utc).Ticks;
            try
            {
                Require(store.Load(out _) == null, "A new profile already had data.");
                var yard = new CourtyardModel(() => 0f);
                Require(yard.BeginPlacement() && yard.TryTargetPlot(Left) && yard.TryStartScavenge(), "Cannot start saved-game fixture.");
                for (int i = 0; i < 90; i++) yard.Tick(.1f);
                var pending = yard.Capture(now);
                store.Write(pending);
                File.WriteAllText(Path.Combine(directory, "courtyard.json.tmp"), "{an interrupted write");
                var state = store.Load(out bool backupUsed);
                Require(!backupUsed && state.tripScrap == 2 && state.stashPlot == Left && state.tripSeconds > 4,
                    "An incomplete write displaced the valid primary.");
                var shortVisit = CourtyardModel.Restore(state, now + TimeSpan.FromSeconds(2).Ticks,
                    () => throw new InvalidOperationException("Trip was rerolled."));
                Require(shortVisit.ScavengeStage == CourtyardModel.TripStage.Scavenging &&
                    Mathf.Approximately(shortVisit.ScavengeRemaining, state.tripSeconds - 2) &&
                    !shortVisit.HasBottleCap && shortVisit.AwayIncome == 0, "Short absences did not preserve an active trip.");
                var reversed = CourtyardModel.Restore(state, now - TimeSpan.FromHours(2).Ticks);
                Require(reversed.AwayIncome == 0 && Mathf.Approximately(reversed.ScavengeRemaining, state.tripSeconds),
                    "Moving the clock backward progressed the game.");
                long tomorrow = now + TimeSpan.FromDays(1).Ticks;
                var returned = CourtyardModel.Restore(state, tomorrow,
                    () => throw new InvalidOperationException("Trip was rerolled offline."));
                Require(returned.Scrap == 14 && returned.Food == 1 && returned.HasBottleCap &&
                    returned.TripCompletedWhileAway && returned.CompletedTrips == 1 &&
                    returned.ScavengeStage == CourtyardModel.TripStage.None, "Offline reward or cap was wrong.");
                Require(returned.TryUpgradeNest() && returned.TryRecruit() && returned.BeginBuildSort() &&
                    returned.TryTargetPlot(Middle) && returned.BeginMoveStash() && returned.TryTargetPlot(Right),
                    "Could not spend away gains on visible progress.");
                store.Write(returned.Capture(tomorrow));
                var reopened = CourtyardModel.Restore(store.Load(out backupUsed), tomorrow);
                Require(!backupUsed && reopened.Scrap == 10 && reopened.CrewCount == 3 && reopened.NestCapacity == 3 &&
                    reopened.StashPlot == Right && reopened.SortPlot == Middle && reopened.HasBottleCap &&
                    !reopened.TripCompletedWhileAway && reopened.AwayIncome == 0 && reopened.CompletedTrips == 1,
                    "Reload lost progress or double-credited a saved offline return.");
                long later = tomorrow + TimeSpan.FromMinutes(6).Ticks;
                var briefReturn = CourtyardModel.Restore(reopened.Capture(tomorrow), later);
                Require(briefReturn.AwayIncome == 1 && briefReturn.Scrap == 11,
                    "A short absence did not provide a useful saved gain.");
                store.Write(briefReturn.Capture(later));
                var primaryPath = Path.Combine(directory, "courtyard.json");
                File.WriteAllText(primaryPath, "{broken");
                var fallback = store.Load(out backupUsed);
                Require(backupUsed && fallback != null && fallback.stashPlot == Right && fallback.scrap == 10,
                    "Corrupt primary did not recover the prior known-good save.");
                store.Write(fallback);
                Require(store.Load(out backupUsed)?.stashPlot == Right && !backupUsed,
                    "Recovery failed to repair the primary.");
                File.WriteAllText(primaryPath, "{broken again");
                Require(store.Load(out backupUsed)?.scrap == 10 && backupUsed,
                    "Repair overwrote the valid backup with a corrupt primary.");
            }
            finally
            {
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        private static void VerifyReturnReceipts()
        {
            long now = new DateTime(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc).Ticks;
            var yard = new CourtyardModel(() => 0f);
            Require(yard.BeginPlacement() && yard.TryTargetPlot(Left) && yard.TryStartScavenge(), "Cannot start return receipt fixture.");
            yard.ApplyAwayProgress(86400);
            Require(yard.ReturnAwayScrap == 12 && yard.ReturnTripScrap == 2 && yard.ReturnTrips == 1 &&
                yard.ReturnScrap == 14 && yard.ReturnFoundBottleCap && yard.Scrap == 14 && yard.Food == 1,
                "Receipt must describe the already credited, capped away income and locked trip reward.");
            var copy = JsonUtility.FromJson<CourtyardSnapshot>(JsonUtility.ToJson(yard.Capture(now)));
            var reopened = CourtyardModel.Restore(copy, now);
            Require(reopened.HasReturnSummary && reopened.ReturnScrap == 14 && reopened.ReturnFoundBottleCap &&
                reopened.Scrap == 14 && reopened.Food == 1 && reopened.CompletedTrips == 1 && reopened.AwayIncome == 0,
                "Reopening lost an unacknowledged receipt or credited it twice.");
            // More than one absence can occur before the player dismisses the notice.
            reopened.ApplyAwayProgress(300);
            Require(reopened.ReturnScrap == 15 && reopened.Scrap == 15 && !reopened.TripCompletedWhileAway,
                "A later absence repeated the prior trip or replaced its unacknowledged receipt.");
            reopened.AcknowledgeReturn();
            int revision = reopened.ProgressRevision;
            reopened.AcknowledgeReturn();
            Require(!reopened.HasReturnSummary && reopened.ProgressRevision == revision && reopened.Scrap == 15 &&
                reopened.Food == 1 && reopened.IsBottleCapUnread, "Dismiss changed rewards or marked Collection read.");
            reopened = CourtyardModel.Restore(reopened.Capture(now), now);
            Require(!reopened.HasReturnSummary && reopened.IsBottleCapUnread, "Dismiss did not survive relaunch.");
            yard.AcknowledgeReturn();
            yard.ApplyAwayProgress(1);
            Require(!yard.TripCompletedWhileAway && !yard.HasReturnSummary && yard.Scrap == 14 && yard.LastTripWasAway,
                "A short pause replayed an acknowledged return.");
            Require(yard.TryUpgradeNest() && yard.TryRecruit(), "Return gains cannot fund visible growth.");
            Require(yard.TryStartScavenge(), "Cannot dispatch a repeat trip after return.");
            yard.ApplyAwayProgress(30);
            Require(yard.ReturnTripScrap == 2 && yard.ReturnTrips == 1 && !yard.ReturnFoundBottleCap && yard.Food == 0,
                "A repeat trip advertised the first discovery or food again.");
            var malformed = yard.Capture(now);
            malformed.returnTrips = 0;
            Require(!CourtyardSaveStore.IsValid(malformed), "A receipt without its completed trip was accepted.");
            malformed = yard.Capture(now);
            malformed.returnAwayScrap = -1;
            Require(!CourtyardSaveStore.IsValid(malformed), "A negative receipt was accepted.");
            // Legacy v2 JSON has no receipt fields and must stay quiet, without inventing history.
            var legacy = JsonUtility.FromJson<CourtyardSnapshot>(
                "{\"version\":2,\"savedUtcTicks\":" + now + ",\"scrap\":2,\"food\":1,\"stashPlot\":-1,\"sortPlot\":-1,\"trips\":1}");
            Require(CourtyardSaveStore.IsValid(legacy) && !CourtyardModel.Restore(legacy, now).HasReturnSummary,
                "An existing v2 save was rejected or fabricated a return receipt.");
            Debug.Log("RR_RETURN_RECEIPTS_PASS persisted unseen / dismissed receipts, accumulated absences, single credit, repeat trips and old v2 saves");
        }

        private static void VerifyViewLifecycle()
        {
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var type = typeof(CourtyardView);
            string directory = Path.Combine(Path.GetTempPath(), "rr-lifecycle-" + Guid.NewGuid().ToString("N"));
            var host = new GameObject("Disposable courtyard lifecycle test");
            try
            {
                // Exercise the same callbacks used by the player, without touching their save folder.
                var view = host.AddComponent<CourtyardView>();
                var store = new CourtyardSaveStore(directory);
                type.GetField("saveStore", flags).SetValue(view, store);
                var yard = view.Model;
                Require(yard.BeginPlacement() && yard.TryTargetPlot(Left) && yard.TryStartScavenge(), "Cannot start lifecycle fixture.");
                int reward = yard.Capture(DateTime.UtcNow.Ticks).tripScrap;
                host.SendMessage("OnApplicationPause", true);
                Require(store.Load(out _)?.tripScrap == reward, "Pause failed to checkpoint the locked trip.");
                type.GetField("pausedUtc", flags).SetValue(view, DateTime.UtcNow.AddDays(-1).Ticks);
                host.SendMessage("OnApplicationPause", false);
                Require(yard.Scrap == 12 + reward && yard.Food == 1 && yard.HasReturnSummary &&
                    store.Load(out _)?.returnTripScrap == reward, "Resume did not checkpoint its reward and receipt together.");
                host.SendMessage("OnApplicationPause", false);
                Require(yard.Scrap == 12 + reward && yard.CompletedTrips == 1, "Duplicate resume callback credited twice.");
                yard.AcknowledgeReturn();
                type.GetMethod("SaveIfChanged", flags).Invoke(view, null);
                Require(store.Load(out _)?.returnTrips == 0, "Receipt dismissal did not checkpoint immediately.");
                host.SendMessage("OnApplicationPause", true);
                host.SendMessage("OnApplicationPause", false);
                Require(!yard.HasReturnSummary && !yard.TripCompletedWhileAway && yard.Scrap == 12 + reward,
                    "A later short pause resurrected the completed trip notice.");
                string blocked = Path.Combine(directory, "blocked");
                File.WriteAllText(blocked, "deliberately occupies a test directory");
                var retryStore = new CourtyardSaveStore(blocked);
                type.GetField("saveStore", flags).SetValue(view, retryStore);
                Require(yard.TryUpgradeNest(), "Cannot spend return scrap in lifecycle fixture.");
                host.SendMessage("OnApplicationPause", true);
                Require((bool)type.GetField("saveIssue", flags).GetValue(view), "A failed write was not surfaced.");
                File.Delete(blocked);
                host.SendMessage("OnApplicationPause", false);
                Require(!(bool)type.GetField("saveIssue", flags).GetValue(view) &&
                    retryStore.Load(out _)?.nestUpgraded == true && yard.Scrap == 10 + reward,
                    "A recovered write failed to save current progress or repeated away rewards.");
                host.SendMessage("OnApplicationQuit");
                Require(retryStore.Load(out _)?.scrap == 10 + reward, "Quit checkpoint changed the balance.");
                Debug.Log("RR_VIEW_LIFECYCLE_PASS real pause/resume/quit callbacks, immediate acknowledgment, duplicate callback and write-failure recovery");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(host);
                if (Directory.Exists(directory)) Directory.Delete(directory, true);
            }
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private static void Finish(int result)
        {
            SessionState.EraseBool(Running);
            EditorApplication.update -= Verify;
            EditorApplication.Exit(result);
        }
    }
}
