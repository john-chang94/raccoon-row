using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        private enum BuildingSelection { None, Nest, Stash, Sort }
        private BuildingSelection selectedBuilding, pressedBuilding;
        private bool buildingPointerActive, buildingIgnoreMouse, buildingDismissPointer, buildingTapEligible, buildingConsumeMouse;
        private static readonly Rect BuildingMenuRect = new Rect(14, 540, 332, 84);
        private int buildingPointer, buildingMouseControl;
        private Vector2 buildingPress;

        private static string BuildingName(BuildingSelection building) => building == BuildingSelection.Stash ? "Snack Stash" :
            building == BuildingSelection.Sort ? "Sort Station" : "Nest Pile";

        private void SelectBuilding(BuildingSelection building)
        {
            if (Model.IsPlacing || building == BuildingSelection.Stash && Model.StashPlot < 0 ||
                building == BuildingSelection.Sort && Model.SortPlot < 0) return;
            selectedBuilding = building;
            buildOpen = collectionOpen = destinationsOpen = returnsOpen = false;
            CancelResidentGesture();
        }

        private bool BeginSelectedMove()
        {
            bool started = selectedBuilding == BuildingSelection.Stash ? Model.BeginMoveStash() :
                selectedBuilding == BuildingSelection.Sort && Model.BeginMoveSort();
            if (started) BeginPlacementPreview();
            return started;
        }

        private bool UpgradeSelectedBuilding() => selectedBuilding == BuildingSelection.Nest && Model.TryUpgradeNest();

        private void CancelBuildingPlacement()
        {
            Model.CancelPlacement();
            EndPlacementPreview();
        }

        private bool ConfirmBuildingPlacement()
        {
            if (!PlacementIsValid) return false;
            var building = PlacementBuilding == CourtyardGrid.Building.Sort ? BuildingSelection.Sort : BuildingSelection.Stash;
            if (!Model.TryTargetPlot(selectedAnchor)) return false;
            EndPlacementPreview();
            SelectBuilding(building);
            return true;
        }

        private void DrawBuildingActions()
        {
            DrawPanel(new Rect(BuildingMenuRect.x, BuildingMenuRect.y, BuildingMenuRect.width, BuildingMenuRect.height));
            if (repainting)
            {
                GUI.Label(new Rect(25, 541, 160, 25), BuildingName(selectedBuilding), tileTitle);
                GUI.Label(new Rect(190, 541, 147, 25), "Tap outside to close", small);
            }
            if (selectedBuilding == BuildingSelection.Nest)
            {
                bool showRecruit = Model.IsNestUpgraded && Model.Recruit == null;
                string detail = Model.IsNestUpgraded ? "Fully upgraded" : Model.CompletedTrips == 0 ?
                    "After your first scavenge" : $"{CourtyardModel.NestUpgradeCost} scrap • adds a sleeping nook";
                if (YardButton(new Rect(23, 568, showRecruit ? 153 : 314, 48), "Upgrade",
                    primary: Model.CanUpgradeNest, enabled: Model.CanUpgradeNest, detail: detail)) UpgradeSelectedBuilding();
                if (showRecruit && YardButton(new Rect(183, 568, 154, 48), "Welcome " + CourtyardModel.RecruitName,
                    primary: true, enabled: Model.CanRecruit, detail: $"{CourtyardModel.RecruitCost} food") && Model.TryRecruit())
                    recruitNoticeUntil = Time.unscaledTime + 6f;
                return;
            }
            if (YardButton(new Rect(23, 568, 153, 48), "Move", primary: true)) BeginSelectedMove();
            // No approved next-stage art, costs or benefit exists for these furnishings yet.
            YardButton(new Rect(183, 568, 154, 48), "Upgrade", enabled: false, detail: "Not available yet");
        }

        private void DrawPlacementActions()
        {
            string name = PlacementBuilding == CourtyardGrid.Building.Sort ? "Sort Station" : "Snack Stash";
            var check = Model.CheckPlacement(selectedAnchor);
            bool valid = PlacementIsValid;
            DrawPanel(new Rect(14, 504, 332, 49));
            if (repainting)
            {
                string hint = check == CourtyardModel.PlacementCheck.TooClose ? "Leave one cell between buildings" :
                    check == CourtyardModel.PlacementCheck.BlocksAccess ? "Keep feet and approaches clear" :
                    check == CourtyardModel.PlacementCheck.Unchanged ? "Drag to choose a different spot" :
                    valid ? "Drag to position • confirm when ready" : "Keep the footprint on clear ground";
                GUI.Label(new Rect(25, 506, 310, 22), (MovingBuilding ? "Move " : "Place ") + name, tileTitle);
                GUI.Label(new Rect(25, 529, 310, 18), hint, small);
            }
            DrawPanel(new Rect(14, 558, 332, 66));
            if (YardButton(new Rect(23, 565, 101, 51), "Cancel")) { CancelBuildingPlacement(); return; }
            if (YardButton(new Rect(131, 565, 206, 51), MovingBuilding ? "Confirm move" : "Place",
                primary: true, enabled: valid)) ConfirmBuildingPlacement();
        }

        private Vector2 BuildingAnchor(BuildingSelection building) => CourtyardProjection.ToScreen(
            building == BuildingSelection.Nest ? CourtyardNavigation.Nest.center :
            CourtyardModel.PlotCenter(building == BuildingSelection.Stash ? Model.StashPlot : Model.SortPlot));

        private Rect BuildingBounds(BuildingSelection building)
        {
            Vector2 anchor = BuildingAnchor(building);
            return building == BuildingSelection.Nest ? new Rect(anchor.x - 64, anchor.y - 60, 128, 80) :
                new Rect(anchor.x - 34, anchor.y - 52, 68, 72);
        }

        private BuildingSelection BuildingAtPointer(Vector2 point)
        {
            var result = BuildingSelection.None;
            float depth = float.NegativeInfinity;
            foreach (var building in new[] { BuildingSelection.Nest, BuildingSelection.Stash, BuildingSelection.Sort })
            {
                if (building == BuildingSelection.Stash && Model.StashPlot < 0 ||
                    building == BuildingSelection.Sort && Model.SortPlot < 0) continue;
                float y = BuildingAnchor(building).y;
                if (BuildingBounds(building).Contains(point) && y > depth) { result = building; depth = y; }
            }
            // Resident gestures retain priority over a furnishing beneath the resident.
            int resident = ResidentAtPointer(point);
            if (resident >= 0 && (result == BuildingSelection.Nest ||
                CourtyardProjection.ToScreen(Model.ResidentAt(resident).Position).y >= depth)) return BuildingSelection.None;
            return result;
        }

        private void DrawBuildingSelection()
        {
            if (selectedBuilding == BuildingSelection.None || Model.IsPlacing) return;
            Rect occupied = SelectedGroundFootprint();
            if (occupied.width > 0 && occupied.height > 0) DrawGroundPatch(ref selectedGround, occupied, true);
        }

        private bool BuildingInputBlocked(Vector2 point) => Model.IsPlacing || collectionOpen || destinationsOpen || returnsOpen ||
            !new Rect(0, 164, 360, 335).Contains(point);

        private void ProcessBuildingPointer(int id, Vector2 point, TouchPhase phase)
        {
            if (Model.IsPlacing) return;
            if (phase == TouchPhase.Began)
            {
                if (buildingPointerActive) return;
                buildingDismissPointer = selectedBuilding != BuildingSelection.None;
                if (buildingDismissPointer)
                {
                    // Own the entire outside gesture, even over HUD, residents, another building,
                    // or beyond the safe-area canvas. Dismiss only; never pass it through.
                    if (BuildingMenuRect.Contains(point)) return;
                    if (id != MousePointer) buildingConsumeMouse = true;
                    pressedBuilding = BuildingSelection.None;
                }
                else
                {
                    if (BuildingInputBlocked(point)) return;
                    pressedBuilding = BuildingAtPointer(point);
                    if (pressedBuilding == BuildingSelection.None) return;
                }
                buildingPointerActive = buildingTapEligible = true;
                buildingPointer = id;
                buildingPress = point;
            }
            if (!buildingPointerActive || id != buildingPointer) return;
            if (phase == TouchPhase.Canceled) { CancelBuildingPointer(); return; }
            if ((point - buildingPress).sqrMagnitude > TapSlop * TapSlop) buildingTapEligible = false;
            if (!buildingDismissPointer && BuildingInputBlocked(point)) buildingTapEligible = false;
            if (phase != TouchPhase.Ended) return;
            bool dismiss = buildingDismissPointer;
            bool tap = buildingTapEligible;
            var selection = pressedBuilding;
            CancelBuildingPointer();
            if (!tap) return;
            if (dismiss)
            {
                if (!BuildingMenuRect.Contains(point)) SelectBuilding(BuildingSelection.None);
            }
            else if (BuildingAtPointer(point) == selection) SelectBuilding(selection);
        }

        private void CancelBuildingPointer()
        {
            buildingPointerActive = false;
            if (buildingMouseControl != 0 && GUIUtility.hotControl == buildingMouseControl) GUIUtility.hotControl = 0;
            buildingMouseControl = 0;
        }

        private void UpdateBuildingPointer()
        {
            if (Model.IsPlacing || collectionOpen || destinationsOpen || returnsOpen || Input.touchCount > 1)
            {
                CancelBuildingPointer();
                buildingIgnoreMouse |= Input.touchCount > 0;
                return;
            }
            if (Input.touchCount == 1)
            {
                buildingIgnoreMouse = true;
                Touch t = Input.GetTouch(0);
                ProcessBuildingPointer(t.fingerId, ScreenToResidentCanvas(t.position), t.phase);
            }
            else if (buildingIgnoreMouse)
            {
                if (buildingPointer != MousePointer) CancelBuildingPointer();
                if (!Input.GetMouseButton(0)) { buildingIgnoreMouse = false; buildingConsumeMouse = false; }
            }
        }

        private void HandleBuildingMouse(Vector2 point)
        {
            Event e = Event.current;
            int control = GUIUtility.GetControlID(FocusType.Passive);
            if (buildingConsumeMouse)
            {
                if (e.isMouse) e.Use();
                return;
            }
            if (Input.touchCount > 0 || buildingIgnoreMouse) return;
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                ProcessBuildingPointer(MousePointer, point, TouchPhase.Began);
                if (!buildingPointerActive) return;
                buildingMouseControl = control;
                GUIUtility.hotControl = control;
                e.Use();
            }
            else if (buildingMouseControl != 0 && GUIUtility.hotControl == buildingMouseControl &&
                (e.type == EventType.MouseDrag || e.type == EventType.MouseUp))
            {
                ProcessBuildingPointer(MousePointer, point,
                    e.type == EventType.MouseUp ? TouchPhase.Ended : TouchPhase.Moved);
                e.Use();
            }
        }
    }
}
