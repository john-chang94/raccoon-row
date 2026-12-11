using UnityEngine;

namespace DumpsterDynasty
{
    /// <summary>Portrait courtyard. Projected world anchors share one transform; the HUD stays in screen space.</summary>
    public sealed partial class CourtyardView : MonoBehaviour
    {
        [SerializeField] private Texture2D greenPortrait;
        [SerializeField] private Texture2D orangePortrait;
        [SerializeField] private Texture2D pipPortrait;
        private const string GateAtlasResource = "RaccoonRowFlatGate";
        private const float LeftHinge = 138f, RightHinge = 222f, GateGround = 256f;
        private const float GateClosedLeaf = 42f, GateOpenLeaf = 8f;
        private static readonly Rect LeftLeafUv = GateAtlasUv(2, 24, 42, 90);
        private static readonly Rect RightLeafUv = GateAtlasUv(46, 24, 42, 90);
        private static readonly Rect PostUv = GateAtlasUv(90, 14, 24, 100);
        private Texture2D gateAtlas;
        [Header("Courtyard cosmetics")]
        [Tooltip("Catalog ID for the green resident. Clear to remove.")]
        [SerializeField] private string residentAccessory = CourtyardAttachments.Clip;
        [Tooltip("Catalog ID for the Snack Stash. Clear to remove.")]
        [SerializeField] private string stashOrnament = CourtyardAttachments.Plaque;
        private CourtyardAttachments attachments;
        private string ClipFor(int slot) => slot == 0 ? residentAccessory : null;

        private Texture2D furnishings, residentPoses, scenery, projectedFurnishings;
        private readonly bool[] projectedFacesLeft = new bool[3];
        private const float NestLeft = 32f, NestTop = 419f;
        private const float SortPickup = 0.38f, SortSetDown = 1.28f;
        private static readonly Rect NestDrawer = new Rect(2, 2, 164, 55);
        private static readonly Rect NestCanopy = new Rect(2, 59, 164, 20);
        private static readonly Rect[] NestMats =
        {
            new Rect(4, 85, 52, 27), new Rect(58, 85, 52, 27), new Rect(112, 85, 52, 27)
        };
        private static readonly Rect StashCrate = new Rect(170, 2, 76, 62);
        private static readonly Rect SortBench = new Rect(170, 66, 76, 60);
        private static readonly Rect WholeCookie = new Rect(8, 113, 12, 12);
        private static readonly Rect BittenCookie = new Rect(24, 113, 12, 12);
        private static readonly Rect Washer = new Rect(42, 113, 12, 12);
        private Texture2D sortingLimbs;
        public const float SortingUpperArmLength = 14f, SortingForearmLength = 14f;
        private readonly ActorDraw[] drawOrder = new ActorDraw[7];
        public const int MobileTargetFrameRate = 60;
        private static readonly string UpgradeAction = $"Upgrade Nest Pile  •  {CourtyardModel.NestUpgradeCost} scrap";
        private static readonly string RecruitAction = $"Welcome {CourtyardModel.RecruitName}  •  {CourtyardModel.RecruitCost} food";
        private static readonly string StashCostText = $"{CourtyardModel.SnackCost} scrap";
        private static readonly string SortCostText = $"{CourtyardModel.SortCost} scrap";
        private static readonly string RecruitedStatus = $"{CourtyardModel.RecruitName} joined the yard";
        private int hudScrap = -1, hudFood = -1, hudCrew = -1, hudCapacity = -1;
        private int hudSorted = -1, hudTripScrap = -1, hudSeconds = -1;
        private long hudReturnScrap = -1;
        private bool hudFoundCap, hudReturnFoundCap, repainting;
        private string crewText, sortedText, tripText, countdownText, awayIncomeText;

        private struct ActorDraw
        {
            public CourtyardModel.Raccoon Raccoon;
            public Texture2D Portrait;
            public bool Traveling;
            public int Slot;
            public int Kind;
            public float Depth;
        }
        public CourtyardModel Model { get; private set; }
        private GUIStyle heading, small, centered, lightCentered, detailCentered, lightDetailCentered, tileTitle, badgeText;
        private bool collectionOpen, buildOpen;
        private bool watchFirstSnack;
        private float recruitNoticeUntil;

        private bool AwaitingFirstSnack => watchFirstSnack && Model.StashPlot >= 0 &&
            Model.CompletedTrips == 0 && Model.SnacksTaken == 0;
        private bool SuggestFirstScavenge => Model.StashPlot >= 0 && Model.CompletedTrips == 0 &&
            !AwaitingFirstSnack && Model.ScavengeStage == CourtyardModel.TripStage.None;
        private int selectedAnchor = -1;
        private CourtyardSaveStore saveStore;
        private int savedRevision;
        private long lastSavedUtc, pausedUtc;
        private float nextHeartbeat;
        private bool paused, saveIssue, recoveredBackup;
        private CourtyardSaveStore.LoadStatus saveLoadStatus;
        private bool SaveLoadBlocked => saveLoadStatus == CourtyardSaveStore.LoadStatus.Unreadable ||
            saveLoadStatus == CourtyardSaveStore.LoadStatus.NewerVersion;
        private static readonly Color Cream = new Color32(255, 246, 215, 255);
        private static readonly Color Ink = new Color32(55, 57, 46, 255);
        private static readonly Color Leaf = new Color32(91, 114, 74, 255);
        private static readonly Color PaleLeaf = new Color32(200, 214, 153, 255);
        private static readonly Color Wood = new Color32(113, 81, 63, 255);
        private static readonly Color Soil = new Color32(211, 186, 139, 255);
        private static readonly Color Sky = new Color32(210, 224, 188, 255);
        private static readonly Color Shadow = new Color32(166, 147, 105, 255);
        private static readonly Color LightWood = new Color32(182, 143, 96, 255);
        private static readonly Color CapBlue = new Color32(88, 143, 174, 255);
        private static readonly Color DeepLeaf = new Color32(58, 80, 54, 255);
        private static readonly Color Muted = new Color32(221, 209, 177, 255);
        private static readonly Color GridLine = new Color32(113, 81, 63, 115);
        private static readonly Color GridOkay = new Color32(125, 159, 97, 142);
        private static readonly Color GridBlocked = new Color32(185, 99, 73, 155);
        private static readonly Color GridInvalidInk = new Color32(123, 63, 48, 255);
        private static readonly Color Cookie = new Color32(239, 181, 96, 255);

        private void Awake()
        {
#if UNITY_IOS || UNITY_ANDROID
            // Unity defaults to 30 fps on mobile; vSyncCount does not select the mobile rate.
            Application.targetFrameRate = MobileTargetFrameRate;
#endif
#if UNITY_EDITOR
            // Regular Play Mode stays a fresh preview. Only opt-in sessions write to a separate test folder.
            var args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-rr-save-preview") >= 0)
            {
                string directory = System.IO.Path.Combine(Application.persistentDataPath, "RaccoonRowEditorPreview");
                int overrideIndex = System.Array.IndexOf(args, "-rr-save-preview-directory");
                if (overrideIndex >= 0 && overrideIndex + 1 < args.Length)
                    directory = args[overrideIndex + 1];
                saveStore = new CourtyardSaveStore(directory);
            }
#else
            saveStore = new CourtyardSaveStore(System.IO.Path.Combine(Application.persistentDataPath, "RaccoonRow"));
#endif
            LoadUiArt();
            scenery = Resources.Load<Texture2D>("RaccoonRowProjectedScenery");
            gateAtlas = Resources.Load<Texture2D>(GateAtlasResource);
            furnishings = Resources.Load<Texture2D>("RaccoonRowFurnishings");
            attachments = CourtyardAttachments.Load();
            residentPoses = Resources.Load<Texture2D>("RaccoonRowResidentPoses");
            interactionPoses[0] = Resources.Load<Texture2D>("RaccoonRowResidentInteraction");
            interactionPoses[1] = Resources.Load<Texture2D>("RaccoonRowOrangeInteraction");
            interactionPoses[2] = Resources.Load<Texture2D>("RaccoonRowPipInteraction");
            sortingLimbs = Resources.Load<Texture2D>("RaccoonRowSortingLimbs");
            projectedFurnishings = Resources.Load<Texture2D>("RaccoonRowProjectedFurnishings");
            TryLoadSavedCourtyard();
        }

        private bool TryLoadSavedCourtyard()
        {
            var loaded = saveStore?.Load();
            saveLoadStatus = loaded?.Status ?? CourtyardSaveStore.LoadStatus.Empty;
            Model ??= new CourtyardModel(); // Hidden and frozen while loading is blocked.
            if (SaveLoadBlocked) return false;
            long now = System.DateTime.UtcNow.Ticks;
            var snapshot = loaded?.Snapshot;
            recoveredBackup = saveLoadStatus == CourtyardSaveStore.LoadStatus.Backup;
            lastSavedUtc = snapshot?.savedUtcTicks ?? 0;
            Model = CourtyardModel.Restore(snapshot, now);
            paused = false;
            // A restored Stash is already discovered; its session snack counter resets on load.
            watchFirstSnack = Model.StashPlot < 0;
            Checkpoint(now);
            return true;
        }

        private void Update()
        {
            if (paused || SaveLoadBlocked) return;
            UpdateBuildingPointer();
            UpdatePlacementPointer();
            UpdateResidentPointer();
            Model.Tick(Time.deltaTime);
            if (saveStore != null && Time.unscaledTime >= nextHeartbeat)
                Checkpoint(System.DateTime.UtcNow.Ticks);
            else SaveIfChanged();
        }

        private void SaveIfChanged()
        {
            if (saveStore != null && savedRevision != Model.ProgressRevision)
                Checkpoint(System.DateTime.UtcNow.Ticks);
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused) { CancelResidentGesture(); CancelPlacementPointer(); CancelBuildingPointer(); }
            if (SaveLoadBlocked || saveStore == null || Model == null || paused == isPaused) return;
            long now = System.DateTime.UtcNow.Ticks;
            paused = isPaused;
            if (paused)
            {
                pausedUtc = System.Math.Max(lastSavedUtc, now);
                Checkpoint(pausedUtc);
                return;
            }
            Model.ApplyAwayProgress(System.TimeSpan.FromTicks(System.Math.Max(0L, now - pausedUtc)).TotalSeconds);
            Checkpoint(now);
        }

        private void OnApplicationQuit()
        {
            if (saveStore != null && Model != null && !paused) Checkpoint(System.DateTime.UtcNow.Ticks);
        }

        private void Checkpoint(long now)
        {
            if (saveStore == null || SaveLoadBlocked) return;
            long savedAt = System.Math.Max(lastSavedUtc, now);
            // Avoid hammering storage on a failed write; retry at the next change or lifecycle checkpoint.
            savedRevision = Model.ProgressRevision;
            nextHeartbeat = Time.unscaledTime + 60f;
            try
            {
                saveStore.Write(Model.Capture(savedAt));
                lastSavedUtc = savedAt;
                saveIssue = false;
            }
            catch (System.IO.IOException) { saveIssue = true; }
            catch (System.UnauthorizedAccessException) { saveIssue = true; }
        }

        private void ConfigureStyles()
        {
            heading = TextStyle(22, TextAnchor.MiddleLeft, FontStyle.Bold);
            small = TextStyle(13, TextAnchor.MiddleLeft);
            centered = TextStyle(13, TextAnchor.MiddleCenter, FontStyle.Bold);
            lightCentered = TextStyle(13, TextAnchor.MiddleCenter, FontStyle.Bold);
            lightCentered.normal.textColor = Cream;
            detailCentered = TextStyle(12, TextAnchor.MiddleCenter);
            lightDetailCentered = TextStyle(12, TextAnchor.MiddleCenter);
            lightDetailCentered.normal.textColor = Cream;
            tileTitle = TextStyle(13, TextAnchor.MiddleLeft, FontStyle.Bold);
            badgeText = TextStyle(10, TextAnchor.MiddleCenter, FontStyle.Bold);
            badgeText.normal.textColor = Cream;
        }

        private static GUIStyle TextStyle(int size, TextAnchor alignment, FontStyle fontStyle = FontStyle.Normal)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = size, alignment = alignment, fontStyle = fontStyle };
            style.normal.textColor = Ink;
            return style;
        }

        private void OnGUI()
        {
            if (Model == null) return;
            if (heading == null) ConfigureStyles();
            Rect safe = Screen.safeArea;
            Rect viewport = CanvasViewport(new Vector2(Screen.width, Screen.height), safe,
                out float scale, out Vector2 offset);
            if (scale <= 0f) return;
            float left = offset.x, top = offset.y;
            // Capture the physical GUI point before applying the safe-area canvas transform.
            Vector2 buildingPoint = (Event.current.mousePosition - offset) / scale;
            if (!SaveLoadBlocked)
            {
                if (!Model.IsPlacing) HandleBuildingMouse(buildingPoint);
                HandleResidentMouse(buildingPoint);
            }
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(left, top, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            repainting = Event.current.type == EventType.Repaint;
            // The environment covers the physical display before the safe-area HUD clip begins.
            // Its UVs retain the same world registration and scale on every aspect ratio.
            if (repainting) DrawYard(viewport);
            GUI.BeginGroup(new Rect(0, 0, 360, 640));
            if (SaveLoadBlocked)
            {
                DrawSaveLoadProblem();
                GUI.EndGroup(); GUI.matrix = previous;
                return;
            }
            if (Model.IsPlacing) HandlePlacementMouse();
            // Keep interactive IMGUI controls on every event pass; decorative drawing needs only Repaint.
            if (repainting) DrawBuildingShadows();
            if (repainting && (Model.IsPlacing || buildOpen)) DrawPlacementGrid();
            if (repainting)
            {
                DrawBuildingSelection();
                DrawNest();
                DrawNestMats();
                DrawCrew(); // Structures and residents share this depth queue.
                if (Model.IsPlacing) DrawPlacementPreview();
                DrawTop();
                DrawScavenge();
            }
            if (repainting && residentGesture == ResidentGesture.Held) DrawHeldResident();
            if (repainting && Time.unscaledTime < blockedDropUntil) DrawBlockedLanding();
            DrawAwaySummary();
            DrawActions();
            if (collectionOpen) DrawCollection();
            GUI.EndGroup();
            GUI.matrix = previous;
            SaveIfChanged();
        }

        private void DrawSaveLoadProblem()
        {
            DrawPanel(new Rect(20, 244, 320, 166));
            if (repainting)
            {
                bool newer = saveLoadStatus == CourtyardSaveStore.LoadStatus.NewerVersion;
                GUI.Label(new Rect(32, 259, 296, 30), newer ? "A newer courtyard save" : "Couldn't open your courtyard", centered);
                GUI.Label(new Rect(32, 294, 296, 25), newer ? "Update Raccoon Row to open it." : "Your saved files are unchanged.", centered);
                GUI.Label(new Rect(32, 319, 296, 25), newer ? "Your saved files are unchanged." : "Retry to load your courtyard.", centered);
            }
            if (YardButton(new Rect(94, 354, 172, 44), "Retry", primary: true)) TryLoadSavedCourtyard();
        }

        private void DrawAwaySummary()
        {
            if (!Model.HasReturnSummary && !recoveredBackup && !saveIssue) return;
            DrawPanel(new Rect(14, 131, 332, 33));
            if (repainting)
            {
                if (hudReturnScrap != Model.ReturnScrap || hudReturnFoundCap != Model.ReturnFoundBottleCap)
                {
                    hudReturnScrap = Model.ReturnScrap;
                    hudReturnFoundCap = Model.ReturnFoundBottleCap;
                    awayIncomeText = $"While away  •  +{hudReturnScrap} scrap" + (hudReturnFoundCap ? "  •  +1 food" : "");
                }
                string message = saveIssue ? "Couldn't save your progress" : recoveredBackup ? "Recovered your last backup" :
                    awayIncomeText;
                GUI.Label(new Rect(23, 133, 271, 29), message, small);
            }
            if (!saveIssue && YardButton(new Rect(301, 132, 39, 31), "OK"))
            {
                // Recovery is a separate notice: acknowledging it must not hide the return receipt.
                if (recoveredBackup) recoveredBackup = false;
                else Model.AcknowledgeReturn();
            }
        }

        private void DrawCrew()
        {
            int count = 0;
            AddStructure(ref count, 1, new Vector2(180, GateGround));
            AddStructure(ref count, 2, CourtyardNavigation.Nest.max);
            if (Model.StashPlot >= 0) AddStructure(ref count, 3, CourtyardModel.PlotCenter(Model.StashPlot));
            if (Model.SortPlot >= 0) AddStructure(ref count, 4, CourtyardModel.PlotCenter(Model.SortPlot));
            for (int slot = 0; slot < Model.CrewCount; slot++)
            {
                var resident = Model.ResidentAt(slot);
                Vector2 velocity = CourtyardProjection.Direction(resident.WalkVelocity);
                if (Mathf.Abs(velocity.x) > 0.25f) projectedFacesLeft[slot] = velocity.x < 0;
                bool traveling = slot == Model.TravelSlot;
                if ((!traveling || Model.ShowTraveler) && (slot != gestureSlot || residentGesture != ResidentGesture.Held))
                    AddActor(ref count, resident, PortraitFor(slot), slot, traveling);
            }
            for (int i = 0; i < count; i++)
            {
                var item = drawOrder[i];
                switch (item.Kind)
                {
                    case 1: DrawGate(); break;
                    case 2: DrawNestLip(); break;
                    case 3: DrawStash(); break;
                    case 4: DrawSortStation(); break;
                    default: DrawRaccoon(item.Raccoon, item.Portrait, item.Slot, item.Traveling); break;
                }
            }
        }

        private void AddStructure(ref int count, int kind, Vector2 ground)
        {
            InsertDraw(ref count, new ActorDraw { Kind = kind, Depth = CourtyardProjection.ToScreen(ground).y });
        }

        private void InsertDraw(ref int count, ActorDraw item)
        {
            int i = count++;
            while (i > 0 && drawOrder[i - 1].Depth > item.Depth)
            {
                drawOrder[i] = drawOrder[i - 1];
                i--;
            }
            drawOrder[i] = item;
        }

        private Texture2D PortraitFor(int slot) =>
            slot == 0 ? greenPortrait : slot == 1 ? orangePortrait : pipPortrait;

        private void AddActor(ref int count, CourtyardModel.Raccoon raccoon, Texture2D portrait, int slot, bool traveling)
        {
            InsertDraw(ref count, new ActorDraw { Raccoon = raccoon, Portrait = portrait, Slot = slot,
                Traveling = traveling, Depth = CourtyardProjection.ToScreen(raccoon.Position).y });
        }

        private static void Box(float x, float y, float w, float h, Color color)
        {
            if (Event.current.type != EventType.Repaint) return;
            Color prior = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = prior;
        }

        // Logical canvas bounds seen by the entire physical display, including safe-area margins.
        public static Rect CanvasViewport(Vector2 screen, Rect safe, out float scale, out Vector2 offset)
        {
            scale = Mathf.Min(safe.width / 360f, safe.height / 640f);
            offset = new Vector2(safe.xMin + (safe.width - 360f * scale) * 0.5f,
                screen.y - safe.yMax + (safe.height - 640f * scale) * 0.5f);
            return scale > 0f ? new Rect(-offset / scale, screen / scale) : new Rect();
        }

        private void DrawYard(Rect viewport)
        {
            Box(viewport.x, viewport.y, viewport.width, viewport.height, Soil);
            if (scenery == null) return;
            Rect art = CourtyardProjection.SceneryBounds;
            Rect uv = new Rect((viewport.x - art.x) / art.width, 1f - (viewport.yMax - art.y) / art.height,
                viewport.width / art.width, viewport.height / art.height);
            GUI.DrawTextureWithTexCoords(viewport, scenery, uv);
        }

        private static Rect GateAtlasUv(float x, float y, float width, float height) =>
            new Rect(x / 128f, (128f - y - height) / 128f, width / 128f, height / 128f);

        public static float GateClearWidth(float opening) =>
            RightHinge - LeftHinge - 2f * GateClosedLeaf * Mathf.Cos(Mathf.Clamp01(opening) * Mathf.PI * .5f);

        private void DrawGate()
        {
            DrawGateLeaf(LeftHinge, 1, LeftLeafUv);
            DrawGateLeaf(RightHinge, -1, RightLeafUv);
            DrawProjected(8, CourtyardProjection.ToScreen(new Vector2(LeftHinge, GateGround)));
            DrawProjected(8, CourtyardProjection.ToScreen(new Vector2(RightHinge, GateGround)));
        }

        private void DrawGateLeaf(float hingeX, float direction, Rect uv)
        {
            if (gateAtlas == null) return;
            float angle = Model.GateOpening * Mathf.PI * 0.5f;
            Vector2 hinge = CourtyardProjection.ToScreen(new Vector2(hingeX, GateGround));
            Vector2 span = CourtyardProjection.Direction(new Vector2(direction * GateClosedLeaf * Mathf.Cos(angle),
                -GateClosedLeaf * Mathf.Sin(angle)));
            // The texture stays on a vertical plane; only its ground edge rotates around its hinge.
            Matrix4x4 saved = GUI.matrix, plane = Matrix4x4.identity;
            plane.m00 = span.x / GateClosedLeaf; plane.m10 = span.y / GateClosedLeaf;
            plane.m03 = hinge.x; plane.m13 = hinge.y - 48f;
            GUI.matrix = saved * plane;
            if (direction < 0) { uv.x += uv.width; uv.width = -uv.width; }
            GUI.DrawTextureWithTexCoords(new Rect(0, 0, GateClosedLeaf, 48), gateAtlas, uv);
            GUI.matrix = saved;
        }

        private void DrawTop()
        {
            DrawPanel(new Rect(14, 17, 332, 54));
            if (uiWordmark != null) GUI.DrawTexture(new Rect(24, 20, 157, 28), uiWordmark);
            else GUI.Label(new Rect(26, 21, 155, 29), "Raccoon Row", heading);
            GUI.Label(new Rect(26, 48, 200, 16), "Your courtyard", small);
            if (hudScrap != Model.Scrap || hudFood != Model.Food)
            {
                hudScrap = Model.Scrap;
                hudFood = Model.Food;
                scrapAmount = hudScrap.ToString();
                foodAmount = hudFood.ToString();
            }
            if (hudCrew != Model.CrewCount || hudCapacity != Model.NestCapacity)
            {
                hudCrew = Model.CrewCount;
                hudCapacity = Model.NestCapacity;
                crewText = $"{hudCrew}/{hudCapacity} crew";
            }
            DrawUiSurface(new Rect(185, 20, 71, 25), 7);
            DrawUiSurface(new Rect(262, 20, 71, 25), 7);
            DrawUiIcon(6, new Rect(189, 21, 22, 22));
            GUI.Label(new Rect(210, 23, 46, 18), scrapAmount, centered);
            DrawUiIcon(5, new Rect(265, 21, 22, 22));
            GUI.Label(new Rect(286, 23, 44, 18), foodAmount, centered);
            GUI.Label(new Rect(190, 44, 144, 18), crewText, centered);
        }

        private void DrawPlacementGrid()
        {
            int stash = Model.Placement == CourtyardModel.PlacementMode.MoveStash ? -1 : Model.StashPlot;
            EnsurePlacementGrid(stash, Model.Placement == CourtyardModel.PlacementMode.MoveSort ? -1 : Model.SortPlot);
            GUI.DrawTexture(new Rect(0, 0, 360, 504), placementGridTexture);
            if (!Model.IsPlacing || !placementPreviewActive) return;
            Rect footprint = CourtyardGrid.WorldFootprint(previewCell, PlacementBuilding);
            Vector2 center = CourtyardProjection.ToScreen(footprint.center);
            Color previous = GUI.color;
            GUI.color = PlacementIsValid ? new Color(.3f, .65f, .2f, .85f) : new Color(.85f, .18f, .12f, .85f);
            float width = footprint.width * CourtyardProjection.HalfWidth * 2;
            float height = footprint.height * CourtyardProjection.HalfHeight * 2;
            GUI.DrawTexture(new Rect(center.x - width / 2, center.y - height / 2, width, height), placementFootprintTexture);
            GUI.color = previous;
        }

        private void DrawFurnishing(Rect cell, Rect destination)
        {
            if (furnishings == null) return;
            GUI.DrawTextureWithTexCoords(destination, furnishings, AtlasUv(cell));
        }

        // The furnishings sheet is 256 × 128; the resident sheet is 256 × 512.
        private static Rect AtlasUv(Rect cell) =>
            new Rect(cell.x / 256f, (128f - cell.yMax) / 128f, cell.width / 256f, cell.height / 128f);

        private static Rect ResidentUv(Rect cell, bool flip = false) =>
            new Rect((flip ? cell.xMax : cell.x) / 256f, (512f - cell.yMax) / 512f,
                (flip ? -cell.width : cell.width) / 256f, cell.height / 512f);

        public static Rect ResidentPoseCell(int slot, bool sleeping)
        {
            float column = 84f * slot;
            return sleeping ? new Rect(column + 2, 1, 80, 49) : new Rect(column + 4, 54, 69, 69);
        }

        private static Rect CenteredArt(Vector2 center, float width, float height) =>
            new Rect(center.x - width * 0.5f, center.y - height * 0.5f, width, height);

        public static Vector2 MirrorBuildingPoint(Vector2 point, Vector2 center, bool flipped) =>
            flipped ? new Vector2(2 * center.x - point.x, point.y) : point;

        public static Vector2 CookieTrayPosition(Vector2 plot, bool flipped = false) =>
            MirrorBuildingPoint(CourtyardProjection.ToScreen(plot + new Vector2(-3, 22)) - new Vector2(0, 18),
                CourtyardProjection.ToScreen(plot), flipped);

        private void DrawCookie(Vector2 center, float size, bool bitten = false)
        {
            if (furnishings != null)
                DrawFurnishing(bitten ? BittenCookie : WholeCookie, CenteredArt(center, size, size));
            else
                Box(center.x - size / 2, center.y - size / 2, size, size, Cookie);
        }

        private void DrawProjected(int cell, Vector2 anchor, bool flipped = false)
        {
            if (projectedFurnishings == null) return;
            Rect uv = new Rect((cell % 4) * 0.25f, (2 - cell / 4) / 3f, 0.25f, 1f / 3f);
            if (flipped) { uv.x += uv.width; uv.width = -uv.width; }
            attachments.Draw(new Rect(anchor.x - 64, anchor.y - 80, 128, 128), projectedFurnishings, uv,
                cell == 0 ? stashOrnament : null, "stash", flipped);
        }

        private void DrawStash()
        {
            Vector2 center = CourtyardModel.PlotCenter(Model.StashPlot);
            DrawProjected(0, CourtyardProjection.ToScreen(center), Model.StashFlipped);
            if (Model.SnackVisitor?.HasCookie != true)
                DrawCookie(CookieTrayPosition(center, Model.StashFlipped), 12 * CourtyardProjection.ActorScale);
        }

        private void DrawSortStation()
        {
            Vector2 center = CourtyardModel.PlotCenter(Model.SortPlot);
            DrawProjected(1, CourtyardProjection.ToScreen(center), Model.SortFlipped);
            var visitor = Model.SortVisitor;
            float age = visitor?.Activity == CourtyardModel.Activity.Sort ? visitor.ActivityAge : 0f;
            EvaluateProjectedSortingPose(center, Model.ItemsSorted, age, out Vector2 washer, out bool held, Model.SortFlipped);
            if (!held) DrawFurnishing(Washer, CenteredArt(washer, 9, 6));
        }

        public static void EvaluateProjectedSortingPose(Vector2 center, int sorted, float age,
            out Vector2 washer, out bool held, bool flipped = false)
        {
            EvaluateSortingPose(Vector2.zero, sorted, age, out Vector2 local, out held);
            // The trays share the authored tabletop datum; the lift remains screen-vertical.
            washer = CourtyardProjection.ToScreen(center + new Vector2(local.x, 24))
                - new Vector2(0, 14 + 2 - local.y);
            washer = MirrorBuildingPoint(washer, CourtyardProjection.ToScreen(center), flipped);
        }

        private void DrawPlacementPreview()
        {
            if (!placementPreviewActive) return;
            Vector2 center = CourtyardGrid.WorldFootprint(previewCell, PlacementBuilding).center;
            Color saved = GUI.color;
            GUI.color = PlacementIsValid ? new Color(.48f, 1f, .38f, .88f) : new Color(1f, .26f, .22f, .88f);
            DrawProjected(PlacementBuilding == CourtyardGrid.Building.Sort ? 1 : 0, CourtyardProjection.ToScreen(center),
                PlacementBuilding == CourtyardGrid.Building.Sort ? Model.SortFlipped : Model.StashFlipped);
            GUI.color = saved;
        }

        public static void EvaluateSortingPose(Vector2 center, int itemsSorted, float age,
            out Vector2 washer, out bool held)
        {
            // Alternating trays prevents a discontinuity when the counter advances at the end.
            Vector2 source = center + new Vector2((itemsSorted & 1) == 0 ? -13 : 13, 2);
            Vector2 destination = center + new Vector2((itemsSorted & 1) == 0 ? 13 : -13, 2);
            held = age >= SortPickup && age < SortSetDown;
            if (!held)
            {
                washer = age < SortPickup ? source : destination;
                return;
            }

            float progress = Mathf.SmoothStep(0, 1, (age - SortPickup) / (SortSetDown - SortPickup));
            washer = Vector2.Lerp(source, destination, progress)
                - new Vector2(0, 7f * Mathf.Sin(Mathf.PI * progress));
        }

        public static Vector2 EvaluateSortingArm(Vector2 stance, Vector2 washer, float age, bool held,
            out Vector2 shoulder, out Vector2 lean, bool mirrored = false)
        {
            float reach = held ? 1f : age < SortPickup ? Mathf.SmoothStep(0, 1, age / SortPickup) :
                Mathf.SmoothStep(1, 0, (age - SortSetDown) / (CourtyardModel.SortSeconds - SortSetDown));
            // Three authored bends keep the paw contacts and tail root fixed.
            // Only the upper coat bends; the complete figure is never slid off its feet.
            float facing = mirrored ? -1f : 1f;
            float distance = Mathf.InverseLerp(20, 50, (stance.x - washer.x) * facing);
            float bend = Mathf.Round(Mathf.Lerp(3f, 9f, distance) * reach / 4.5f) * 4.5f;
            lean = new Vector2(-bend * facing, 0);
            shoulder = stance + lean + new Vector2(-8f * facing, -23f);
            Vector2 restPaw = stance + new Vector2(mirrored ? 0f : -15f, -14);
            return Vector2.Lerp(restPaw, washer, reach);
        }

        // Solve the bend between two rigid authored segments. Neither sprite changes length or width.
        public static Vector2 SortingElbow(Vector2 shoulder, Vector2 paw, bool mirrored = false)
        {
            Vector2 delta = paw - shoulder;
            float distance = Mathf.Max(.001f, delta.magnitude);
            Vector2 direction = delta / distance;
            float along = (SortingUpperArmLength * SortingUpperArmLength -
                SortingForearmLength * SortingForearmLength + distance * distance) / (2 * distance);
            float height = Mathf.Sqrt(Mathf.Max(0, SortingUpperArmLength * SortingUpperArmLength - along * along));
            // The saved mirror flips the furnishing, not the approach lane. Keep the elbow
            // below the shoulder-to-paw line so the reaching arm does not sweep across the face.
            Vector2 normal = new Vector2(direction.y, -direction.x);
            return shoulder + direction * along + normal * height;
        }

        private void DrawSortingSegment(Vector2 joint, Vector2 end, int cell)
        {
            if (sortingLimbs == null) return;
            float scale = CourtyardProjection.ActorScale;
            Vector2 direction = end - joint;
            Matrix4x4 matrix = GUI.matrix;
            var angle = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            GUI.matrix = matrix * Matrix4x4.TRS(new Vector3(joint.x, joint.y, 0), angle, Vector3.one);
            GUI.DrawTextureWithTexCoords(new Rect(-6 * scale, -16 * scale, 32 * scale, 32 * scale),
                sortingLimbs, new Rect(cell * .5f, 0, .5f, 1));
            GUI.matrix = matrix;
        }

        private void DrawSorter(CourtyardModel.Raccoon raccoon, int slot, Texture2D portrait)
        {
            Vector2 center = CourtyardModel.PlotCenter(Model.SortPlot);
            float age = raccoon.ActivityAge, scale = CourtyardProjection.ActorScale;
            bool mirrored = Model.SortFlipped;
            Vector2 stance = CourtyardProjection.ToScreen(raccoon.Position);
            EvaluateProjectedSortingPose(center, Model.ItemsSorted, age, out Vector2 washer, out bool held, mirrored);
            Vector2 paw = EvaluateSortingArm(stance / scale, washer / scale, age, held,
                out Vector2 shoulder, out Vector2 lean, mirrored);
            Vector2 elbow = SortingElbow(shoulder, paw, mirrored) * scale;
            paw *= scale;
            shoulder *= scale;
            if (residentPoses != null)
            {
                int bend = Mathf.RoundToInt(Mathf.Abs(lean.x) / 4.5f);
                DrawResidentFigure(stance, ResidentFigureCell(slot, bend, true), mirrored, slot, CourtyardAttachments.Sort[bend]);
            }
            DrawSortingSegment(shoulder, elbow, 0);
            DrawSortingSegment(elbow, paw, 1);
            if (held) DrawFurnishing(Washer, CenteredArt(washer, 9, 6));
        }

        private void DrawNest()
        {
            Vector2 anchor = CourtyardProjection.ToScreen(CourtyardNavigation.Nest.center);
            DrawProjected(2, anchor);
            if (Model.IsNestUpgraded) DrawProjected(3, anchor);
        }

        private void DrawNestLip()
        {
            if (projectedFurnishings == null) return;
            // Display the two solid spans from cell 9, leaving a visible entrance
            // aligned with the opening that the residents use to reach their mats.
            Vector2 anchor = CourtyardProjection.ToScreen(CourtyardNavigation.Nest.center);
            float start = anchor.x - 64;
            float left = CourtyardProjection.ToScreen(CourtyardNavigation.NestEntranceLeft).x;
            float right = CourtyardProjection.ToScreen(CourtyardNavigation.NestEntranceRight).x;
            void DrawSpan(float x, float width)
            {
                Rect uv = new Rect(.25f + (x - start) / 512f, 0, width / 512f, 1f / 3f);
                GUI.DrawTextureWithTexCoords(new Rect(x, anchor.y - 80, width, 128), projectedFurnishings, uv);
            }
            DrawSpan(start, left - start);
            DrawSpan(right, start + 128 - right);
        }

        private void DrawNestMats()
        {
            for (int slot = 0; slot < Model.NestCapacity; slot++)
                DrawProjected(4 + slot, CourtyardProjection.ToScreen(CourtyardModel.NestSpot(slot)));
        }

        public static int WalkFrame(float age) => Mathf.FloorToInt(Mathf.Repeat(age, 1f) * 4f);

        public static Rect ResidentFigureCell(int slot, int frame = -1, bool sorting = false)
        {
            int index = sorting ? 15 + slot * 3 + frame : frame < 0 ? slot : 3 + slot * 4 + frame;
            return new Rect((index % 4) * 64, 128 + (index / 4) * 64, 64, 64);
        }

        private void DrawWalker(Vector2 position, CourtyardModel.Raccoon raccoon, int slot, bool standing)
        {
            bool moving = !standing && raccoon.WalkVelocity.sqrMagnitude > 1;
            int frame = moving ? WalkFrame(raccoon.WalkAge) : -1;
            bool left = !standing && projectedFacesLeft[slot];
            // Four equal authored poses: continuous coat/hip/leg silhouettes, with
            // modest stride and rounded paws. Model speed, routes and phase are unchanged.
            DrawResidentFigure(position, ResidentFigureCell(slot, frame), left, slot,
                frame < 0 ? "idle" : CourtyardAttachments.Walk[frame]);
        }

        private void DrawResidentFigure(Vector2 position, Rect cell, bool left, int slot, string pose)
        {
            // Original full-body source pivot (200,388), uniform .135 scale.
            // Mirroring about source x=200 preserves the same yard/blanket datum.
            float scale = CourtyardProjection.ActorScale;
            Rect host = new Rect(position.x - 27 * scale, position.y - 52.38f * scale, 54 * scale, 54 * scale);
            if (Model.UsesSharedBody(slot)) attachments.DrawOutfit(host, Model.OutfitAt(slot), pose, left);
            else attachments.Draw(host, residentPoses, ResidentUv(cell, left), ClipFor(slot), pose, left);
        }

        private void DrawRaccoon(CourtyardModel.Raccoon raccoon, Texture2D portrait, int slot, bool traveling)
        {
            Vector2 pos = CourtyardProjection.ToScreen(raccoon.Position);
            if (slot == gestureSlot && DrawResidentInteraction(pos)) return;
            float actorScale = CourtyardProjection.ActorScale;
            bool sleeping = !traveling && raccoon.Activity == CourtyardModel.Activity.Rest;
            bool seated = !traveling && raccoon.Activity == CourtyardModel.Activity.EatCookie;
            bool pickingUp = !traveling && raccoon.Activity == CourtyardModel.Activity.PickUpCookie;
            bool usePose = residentPoses != null && (sleeping || seated);
            bool sorting = !traveling && raccoon.Activity == CourtyardModel.Activity.Sort;
            float bob = sleeping || seated || pickingUp || sorting ? 0f : Mathf.Sin(Time.time * 8) * 2f;

            if (!sleeping) DrawProjected(7, pos - new Vector2(0, 1));
            if (usePose)
            {
                // A soft breath grows up from the blanket rather than moving the paws on it.
                float breath = sleeping ? 0.9f * Mathf.Sin(raccoon.ActivityAge * 2.9f) : 0f;
                float height = (sleeping ? 33f + breath : 46f) * actorScale;
                float width = (sleeping ? 54f : 46f) * actorScale;
                var host = new Rect(pos.x - width / 2f, pos.y - height + 2, width, height);
                if (Model.UsesSharedBody(slot)) attachments.DrawOutfit(host, Model.OutfitAt(slot), sleeping ? "rest" : "eat", projectedFacesLeft[slot]);
                else attachments.Draw(host, residentPoses, ResidentUv(ResidentPoseCell(slot, sleeping)), ClipFor(slot), sleeping ? "rest" : "eat", false);
            }
            else if (sorting)
                DrawSorter(raccoon, slot, portrait);
            else if (residentPoses != null)
                DrawWalker(pos, raccoon, slot, pickingUp);
            else if (portrait != null)
            {
                float height = sleeping ? 36 : seated || pickingUp ? 45 : 54;
                GUI.DrawTexture(new Rect(pos.x - 25, pos.y - height + bob, 50, height),
                    portrait, ScaleMode.ScaleToFit, true);
            }
            if (sleeping)
            {
                var hint = new Rect(pos.x + 12, pos.y - 39, 22, 15);
                GUI.Label(hint, "z z", centered);
            }
            if (!traveling && raccoon.HasCookie)
            {
                Vector2 hand = usePose && seated
                    ? pos + new Vector2(-1, -16 - Mathf.Sin(raccoon.ActivityAge * 5) * 1.25f) * actorScale
                    : pos + new Vector2(!pickingUp && projectedFacesLeft[slot] && residentPoses != null ? -14 : 14,
                        -16 + (residentPoses == null ? bob : 0)) * actorScale;
                if (pickingUp)
                {
                    // Use the same art-space anchor as the stocked crate for a continuous handoff.
                    Vector2 tray = CookieTrayPosition(CourtyardModel.PlotCenter(Model.StashPlot), Model.StashFlipped);
                    hand = Vector2.Lerp(tray, hand, Mathf.SmoothStep(0, 1, raccoon.ActivityAge / 0.45f));
                }
                bool bitten = seated && raccoon.ActivityAge > 1.05f;
                DrawCookie(hand, (usePose && seated ? 13 : 12) * actorScale, bitten);
            }
        }

        private void DrawScavenge()
        {
            var stage = Model.ScavengeStage;
            if (stage == CourtyardModel.TripStage.None)
            {
                // A new live haul takes precedence even if an older return receipt is still open.
                bool liveHaul = Model.LastTripScrap > 0 && !Model.LastTripWasAway;
                int scrap = liveHaul ? Model.LastTripScrap : Model.ReturnTripScrap;
                if (scrap == 0) return;
                if (!liveHaul)
                {
                    // Away totals already have a durable receipt. Keep just its discovery here.
                    if (Model.ReturnFoundBottleCap && Model.IsBottleCapUnread && !collectionOpen)
                    {
                        DrawPanel(new Rect(159, 78, 187, 32));
                        DrawBottleCap(172, 88, 13);
                        GUI.Label(new Rect(193, 79, 145, 29), CourtyardModel.FirstFindName, small);
                    }
                    return;
                }
                bool withFind = liveHaul ? Model.LastTripFoundBottleCap : Model.ReturnFoundBottleCap;
                DrawPanel(new Rect(159, 78, 187, withFind ? 49 : 32));
                if (hudTripScrap != scrap || hudFoundCap != withFind)
                {
                    hudTripScrap = scrap;
                    hudFoundCap = withFind;
                    tripText = $"+{hudTripScrap} scrap" + (withFind ? "  •  +1 food" : " from Back Alley");
                }
                GUI.Label(new Rect(169, 79, 169, 25), tripText, small);
                if (withFind)
                {
                    DrawBottleCap(180, 105, 13);
                    GUI.Label(new Rect(199, 101, 138, 22), CourtyardModel.FirstFindName, small);
                }
                return;
            }

            int seconds = Mathf.CeilToInt(Model.ScavengeRemaining);
            if (stage == CourtyardModel.TripStage.Scavenging && hudSeconds != seconds)
            {
                hudSeconds = seconds;
                countdownText = $"0:{hudSeconds:00}";
            }
            string status = stage == CourtyardModel.TripStage.Departing ? "Heading out" :
                stage == CourtyardModel.TripStage.Returning ? "Coming home" : countdownText;
            DrawPanel(new Rect(208, 78, 138, 51));
            DrawOutfitPortrait(new Rect(213, 84, 29, 30), Model.TravelSlot, Model.OutfitAt(Model.TravelSlot));
            GUI.Label(new Rect(215, 111, 26, 15), "×1", centered);
            GUI.Label(new Rect(247, 80, 94, 23), "Scavenging", small);
            GUI.Label(new Rect(247, 103, 94, 20), status, small);
        }

        private void DrawBottleCap(float x, float y, float size) =>
            DrawUiIcon(2, new Rect(x, y, size, size));

        private enum YardIcon { None, Gate, Build, Find, Stash, Sort }

        // These fixed-rect controls do not rely on layout events. Keep the hit boxes and control
        // order on every event pass, and draw the icon and labels only when Unity repaints.
        private bool YardButton(Rect rect, string label, YardIcon icon = YardIcon.None,
            bool primary = false, bool enabled = true, string detail = null)
        {
            bool previous = GUI.enabled;
            GUI.enabled = previous && enabled;
            bool clicked = GUI.Button(rect, GUIContent.none, GUIStyle.none);
            GUI.enabled = previous;
            if (!repainting) return clicked;
            bool hovered = enabled && rect.Contains(Event.current.mousePosition);
            DrawUiSurface(rect, !enabled ? 3 : primary ? (hovered ? 5 : 2) : (hovered ? 4 : 1));

            if (detail != null && icon == YardIcon.None)
            {
                GUI.Label(new Rect(rect.x + 4, rect.y + 3, rect.width - 8, 22), label,
                    primary && enabled ? lightCentered : centered);
                GUI.Label(new Rect(rect.x + 4, rect.y + 25, rect.width - 8, 18), detail,
                    primary && enabled ? lightDetailCentered : detailCentered);
            }
            else if (detail != null)
            {
                DrawIcon(icon, rect.x + 9, rect.y + 13, 21, primary && enabled ? Cream : Ink);
                float textX = rect.x + 37;
                GUI.Label(new Rect(textX, rect.y + 5, rect.width - 41, 21), label, tileTitle);
                GUI.Label(new Rect(textX, rect.y + 26, rect.width - 41, 17), detail, small);
            }
            else if (icon != YardIcon.None)
            {
                DrawIcon(icon, rect.center.x - 11, rect.y + 3, 22, primary && enabled ? Cream : Ink);
                GUI.Label(new Rect(rect.x, rect.y + 25, rect.width, rect.height - 27),
                    label, primary && enabled ? lightCentered : centered);
            }
            else
            {
                GUI.Label(rect, label, primary && enabled ? lightCentered : centered);
            }
            return clicked;
        }

        private void DrawIcon(YardIcon icon, float x, float y, float w, Color ink)
        {
            int cell = icon == YardIcon.Gate ? 0 : icon == YardIcon.Build ? 1 : icon == YardIcon.Find ? 2 :
                icon == YardIcon.Stash ? 3 : 4;
            DrawUiIcon(cell, new Rect(x, y, w, w));
        }

        private void DrawActions()
        {
            if (Model.IsPlacing) { DrawPlacementActions(); return; }
            if (selectedBuilding != BuildingSelection.None) { DrawBuildingActions(); return; }
            DrawPanel(new Rect(14, 558, 332, 66));
            var scavenge = new Rect(23, 565, 101, 51);
            var build = new Rect(129, 565, 102, 51);
            var collection = new Rect(236, 565, 101, 51);

            bool tripActive = Model.ScavengeStage != CourtyardModel.TripStage.None;
            bool canScavenge = Model.CanStartScavenge;
            bool growthAvailable = Model.CanUpgradeNest || Model.CanRecruit;
            bool suggestBuild = (Model.StashPlot < 0 && Model.Scrap >= CourtyardModel.SnackCost) || Model.CanBuildSort;
            if (YardButton(scavenge, tripActive ? "Away" : canScavenge ? "Scavenge" : "Busy", YardIcon.Gate,
                primary: !buildOpen && !collectionOpen && !growthAvailable && SuggestFirstScavenge,
                enabled: canScavenge))
                Model.TryStartScavenge();

            if (YardButton(build, buildOpen ? "Close" : "Build", YardIcon.Build,
                primary: !collectionOpen && (buildOpen || (!growthAvailable && suggestBuild))))
            {
                buildOpen = !buildOpen;
                collectionOpen = false;
                return;
            }

            if (YardButton(collection, collectionOpen ? "Close" : "Collection", YardIcon.Find,
                primary: collectionOpen))
            {
                collectionOpen = !collectionOpen;
                if (collectionOpen) { Model.MarkBottleCapSeen(); OpenRosterResident(0); CancelResidentGesture(); }
                buildOpen = false;
                return;
            }

            if (repainting && !collectionOpen && Model.IsBottleCapUnread)
            {
                // Visually attached to the dock; no extra button, interruption or hit target.
                var badge = new Rect(collection.xMax - 32, collection.y + 3, 29, 15);
                DrawUiSurface(badge, 6);
                GUI.Label(badge, "New", badgeText);
            }

            if (buildOpen)
            {
                DrawBuildTray();
                return;
            }

            if (collectionOpen) return;
            var contextual = new Rect(23, 505, 314, 47);
            if (Model.CanUpgradeNest)
            {
                if (YardButton(contextual, UpgradeAction, primary: !collectionOpen,
                    detail: "Adds a third sleeping nook")) Model.TryUpgradeNest();
            }
            else if (Model.CanRecruit)
            {
                if (YardButton(contextual, RecruitAction, primary: !collectionOpen) && Model.TryRecruit())
                    recruitNoticeUntil = Time.unscaledTime + 6f;
            }
            else if (repainting)
            {
                string status = null;
                if (Model.SortPlot >= 0)
                {
                    if (hudSorted != Model.ItemsSorted)
                    {
                        hudSorted = Model.ItemsSorted;
                        sortedText = $"Items sorted: {hudSorted}";
                    }
                    status = sortedText;
                }
                else if (Model.Recruit != null)
                    status = Time.unscaledTime < recruitNoticeUntil ? RecruitedStatus :
                        Model.CanBuildSort ? "Build a Sort Station for your crew" : null;
                else if (SuggestFirstScavenge)
                    status = "Scavenge for scrap to grow your yard";
                else if (!tripActive && AwaitingFirstSnack)
                    status = "Watch your crew find the Snack Stash";
                else if (Model.StashPlot < 0 && Model.Scrap >= CourtyardModel.SnackCost)
                    status = "Build a Snack Stash for your crew";
                // Keep the available growth action above these hints; completed discoveries stay quiet.
                if (status != null)
                {
                    DrawPanel(new Rect(14, 507, 332, 40));
                    GUI.Label(new Rect(24, 508, 312, 38), status, centered);
                }
            }
        }

        private void DrawBuildTray()
        {
            // Keep the gate, raccoons, and interaction spots visible above the tray.
            DrawPanel(new Rect(14, 499, 332, 54));
            bool hasStash = Model.StashPlot >= 0;
            bool showSort = Model.Recruit != null;
            var stash = new Rect(21, 503, showSort ? 156 : 318, 46);
            if (YardButton(stash, "Snack Stash", YardIcon.Stash,
                enabled: hasStash || Model.Scrap >= CourtyardModel.SnackCost,
                detail: hasStash ? "Select" : StashCostText))
            {
                if (hasStash) { SelectBuilding(BuildingSelection.Stash); return; }
                if (Model.BeginPlacement())
                {
                    BeginPlacementPreview();
                    buildOpen = false;
                }
                return;
            }
            if (!showSort) return;
            if (YardButton(new Rect(183, 503, 156, 46), "Sort Station", YardIcon.Sort,
                enabled: Model.SortPlot >= 0 || Model.CanBuildSort, detail: Model.SortPlot >= 0 ? "Select" : SortCostText))
            {
                if (Model.SortPlot >= 0) { SelectBuilding(BuildingSelection.Sort); return; }
                if (Model.BeginBuildSort())
                {
                    BeginPlacementPreview();
                    buildOpen = false;
                }
            }
        }
    }
}
