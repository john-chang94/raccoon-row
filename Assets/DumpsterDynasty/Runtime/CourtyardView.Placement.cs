using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        private Vector2Int previewCell;
        private bool placementPreviewActive, placementDragging, placementIgnoreMouse, placementOverUi;
        private int placementPointer;
        private Texture2D placementGridTexture, placementFootprintTexture;
        private int gridStash = int.MinValue, gridSort = int.MinValue;
        private int placementMouseControl;

        // Cache the overlay in canvas space. Transforming GUI.matrix inside a clip group
        // clips world coordinates before projection and silently cuts off the foreground.
        private void EnsurePlacementGrid(int stash, int sort)
        {
            if (placementGridTexture != null && gridStash == stash && gridSort == sort) return;
            gridStash = stash; gridSort = sort;
            if (placementGridTexture == null)
            {
                placementGridTexture = new Texture2D(720, 1008, TextureFormat.RGBA32, false)
                    { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                placementFootprintTexture = new Texture2D(128, 96, TextureFormat.RGBA32, false)
                    { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                var diamond = new Color32[128 * 96];
                for (int y = 0; y < 96; y++)
                    for (int x = 0; x < 128; x++)
                    {
                        float edge = Mathf.Abs((x + .5f) / 64 - 1) + Mathf.Abs((y + .5f) / 48 - 1);
                        diamond[y * 128 + x] = new Color32(255, 255, 255, edge > 1 ? (byte)0 : edge > .92f ? (byte)255 : (byte)90);
                    }
                placementFootprintTexture.SetPixels32(diamond);
                placementFootprintTexture.Apply(false, true);
            }
            var uses = new CourtyardGrid.CellUse[CourtyardGrid.AnchorCount];
            for (int id = 0; id < uses.Length; id++)
                uses[id] = CourtyardGrid.Use(new Rect(CourtyardGrid.Origin + (Vector2)CourtyardGrid.Coordinate(id) * 32,
                    new Vector2(32, 32)), stash, sort);
            var pixels = new Color32[720 * 1008];
            for (int y = 0; y < 1008; y++)
                for (int x = 0; x < 720; x++)
                {
                    Vector2 world = CourtyardProjection.ToWorld(new Vector2((x + .5f) / 2, (y + .5f) / 2));
                    if (world.x < CourtyardNavigation.Ground.xMin || world.y < CourtyardNavigation.Ground.yMin) continue;
                    Vector2 tile = (world - CourtyardGrid.Origin) / CourtyardGrid.CellSize;
                    int column = Mathf.FloorToInt(tile.x), row = Mathf.FloorToInt(tile.y);
                    int id = CourtyardGrid.Anchor(column, row);
                    if (id < 0) continue;
                    var use = uses[id];
                    bool line = tile.x - column < .025f || tile.y - row < .025f;
                    pixels[(1007 - y) * 720 + x] = line ? new Color32(100, 80, 54, 110) :
                        use == CourtyardGrid.CellUse.Buildable ? new Color32(133, 163, 100, 30) :
                        use == CourtyardGrid.CellUse.WalkOnly ? new Color32(218, 179, 89, 86) : new Color32(166, 91, 73, 78);
                }
            placementGridTexture.SetPixels32(pixels);
            placementGridTexture.Apply(false);
        }

        private void OnDestroy()
        {
            DisposeGroundPresentation();
            if (placementGridTexture != null) Destroy(placementGridTexture);
            if (placementFootprintTexture != null) Destroy(placementFootprintTexture);
        }

        private void HandlePlacementMouse()
        {
            Event current = Event.current;
            int control = GUIUtility.GetControlID(FocusType.Passive);
            if (Input.touchCount > 0 || placementIgnoreMouse) return;
            if (current.type == EventType.MouseDown && current.button == 0 && !PlacementInputBlocked(current.mousePosition))
            {
                placementMouseControl = control;
                GUIUtility.hotControl = control;
                ProcessPlacementPointer(MousePointer, current.mousePosition, TouchPhase.Began);
                current.Use();
            }
            else if (GUIUtility.hotControl == placementMouseControl && placementDragging &&
                (current.type == EventType.MouseDrag || current.type == EventType.MouseUp))
            {
                bool released = current.type == EventType.MouseUp;
                ProcessPlacementPointer(MousePointer, current.mousePosition, released ? TouchPhase.Ended : TouchPhase.Moved);
                if (released) GUIUtility.hotControl = 0;
                current.Use();
            }
        }
        private bool MovingBuilding => Model.Placement == CourtyardModel.PlacementMode.MoveStash ||
            Model.Placement == CourtyardModel.PlacementMode.MoveSort;
        private CourtyardGrid.Building PlacementBuilding => Model.Placement == CourtyardModel.PlacementMode.BuildSort ||
            Model.Placement == CourtyardModel.PlacementMode.MoveSort
            ? CourtyardGrid.Building.Sort : CourtyardGrid.Building.Stash;
        private bool PlacementIsValid => placementPreviewActive && !placementOverUi && Model.CanTargetPlot(selectedAnchor);

        private void BeginPlacementPreview()
        {
            CancelResidentGesture();
            placementDragging = false;
            placementOverUi = false;
            placementPreviewActive = true;
            // Relocation starts at its real saved position. A purchase gets a central initial ghost.
            selectedAnchor = MovingBuilding ? (PlacementBuilding == CourtyardGrid.Building.Sort ? Model.SortPlot : Model.StashPlot) :
                CourtyardGrid.FromLegacyPlot(1);
            if (!MovingBuilding && !Model.CanTargetPlot(selectedAnchor))
                for (int id = 0; id < CourtyardGrid.AnchorCount; id++)
                    if (Model.CanTargetPlot(id)) { selectedAnchor = id; break; }
            previewCell = CourtyardGrid.Coordinate(selectedAnchor);
        }

        private void EndPlacementPreview()
        {
            selectedAnchor = -1;
            placementPreviewActive = false;
            CancelPlacementPointer();
        }

        private void CancelPlacementPointer()
        {
            placementDragging = false;
            if (placementMouseControl != 0 && GUIUtility.hotControl == placementMouseControl) GUIUtility.hotControl = 0;
            placementMouseControl = 0;
        }

        private bool PlacementInputBlocked(Vector2 point) => !new Rect(0, 164, 360, 340).Contains(point);

        private void UpdatePlacementPointer()
        {
            if (!Model.IsPlacing) { EndPlacementPreview(); return; }
            if (!placementPreviewActive) BeginPlacementPreview();
            if (Input.touchCount > 1)
            {
                CancelPlacementPointer();
                placementIgnoreMouse = true;
                return;
            }
            if (Input.touchCount == 1)
            {
                placementIgnoreMouse = true;
                Touch touch = Input.GetTouch(0);
                ProcessPlacementPointer(touch.fingerId, ScreenToResidentCanvas(touch.position), touch.phase);
                return;
            }
            if (placementIgnoreMouse)
            {
                if (placementPointer != MousePointer) CancelPlacementPointer();
                if (!Input.GetMouseButton(0)) placementIgnoreMouse = false;
                return;
            }
        }

        private void ProcessPlacementPointer(int id, Vector2 point, TouchPhase phase)
        {
            if (!Model.IsPlacing || !placementPreviewActive) return;
            if (phase == TouchPhase.Began)
            {
                if (placementDragging || PlacementInputBlocked(point)) return;
                placementPointer = id;
                placementDragging = true;
            }
            if (!placementDragging || id != placementPointer) return;
            if (phase == TouchPhase.Canceled) { CancelPlacementPointer(); return; }
            // Never replace an invalid cell with a valid one while dragging or releasing.
            previewCell = CourtyardProjection.PickCell(point, PlacementBuilding);
            selectedAnchor = CourtyardGrid.Anchor(previewCell.x, previewCell.y);
            placementOverUi = PlacementInputBlocked(point);
            if (phase == TouchPhase.Ended) CancelPlacementPointer();
        }
    }
}
