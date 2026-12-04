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
        private static readonly Rect SortingPaw = new Rect(59, 113, 30, 14);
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
        private string resourcesText, crewText, sortedText, tripText, countdownText, awayIncomeText;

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
            scenery = Resources.Load<Texture2D>("RaccoonRowProjectedScenery");
            gateAtlas = Resources.Load<Texture2D>(GateAtlasResource);
            furnishings = Resources.Load<Texture2D>("RaccoonRowFurnishings");
            attachments = CourtyardAttachments.Load();
            residentPoses = Resources.Load<Texture2D>("RaccoonRowResidentPoses");
            interactionPoses[0] = Resources.Load<Texture2D>("RaccoonRowResidentInteraction");
            interactionPoses[1] = Resources.Load<Texture2D>("RaccoonRowOrangeInteraction");
            long now = System.DateTime.UtcNow.Ticks;
            var snapshot = saveStore?.Load(out recoveredBackup);
            if (snapshot != null) lastSavedUtc = snapshot.savedUtcTicks;
            projectedFurnishings = Resources.Load<Texture2D>("RaccoonRowProjectedFurnishings");
            Model = CourtyardModel.Restore(snapshot, now);
            // A restored Stash is already discovered; its session snack counter resets on load.
            watchFirstSnack = Model.StashPlot < 0;
            Checkpoint(now);
        }

        private void Update()
        {
            if (paused) return;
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
            if (isPaused) CancelResidentGesture();
            if (saveStore == null || Model == null || paused == isPaused) return;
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
            if (saveStore == null) return;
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
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(new Vector3(left, top, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            repainting = Event.current.type == EventType.Repaint;
            // The environment covers the physical display before the safe-area HUD clip begins.
            // Its UVs retain the same world registration and scale on every aspect ratio.
            if (repainting) DrawYard(viewport);
            GUI.BeginGroup(new Rect(0, 0, 360, 640));
            // Keep interactive IMGUI controls on every event pass; decorative drawing needs only Repaint.
            if (Model.IsPlacing) DrawPlacementGrid();
            if (repainting)
            {
                DrawNest();
                DrawNestMats();
                DrawCrew(); // Structures and residents share this depth queue.
                if (Model.IsPlacing) { DrawPlacementPreview(); DrawSnapPoints(); }
                DrawTop();
                DrawScavenge();
            }
            if (repainting && residentGesture == ResidentGesture.Held) DrawHeldResident();
            DrawAwaySummary();
            DrawActions();
            if (repainting && collectionOpen) DrawCollection();
            GUI.EndGroup();
            GUI.matrix = previous;
            SaveIfChanged();
        }

        private void DrawAwaySummary()
        {
            if (!Model.HasReturnSummary && !recoveredBackup && !saveIssue) return;
            Box(14, 131, 332, 33, Cream);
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
            AddStructure(ref count, 2, new Vector2(199, 508));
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
                    case 2: DrawProjected(9, CourtyardProjection.ToScreen(new Vector2(114, 479))); break;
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
            Box(14, 17, 332, 54, Cream);
            GUI.Label(new Rect(26, 21, 208, 29), "Raccoon Row", heading);
            GUI.Label(new Rect(26, 48, 200, 16), "Your courtyard", small);
            if (hudScrap != Model.Scrap || hudFood != Model.Food)
            {
                hudScrap = Model.Scrap;
                hudFood = Model.Food;
                resourcesText = $"{hudScrap} scrap  •  {hudFood} food";
            }
            if (hudCrew != Model.CrewCount || hudCapacity != Model.NestCapacity)
            {
                hudCrew = Model.CrewCount;
                hudCapacity = Model.NestCapacity;
                crewText = $"{hudCrew}/{hudCapacity} crew";
            }
            GUI.Label(new Rect(190, 23, 144, 18), resourcesText, centered);
            GUI.Label(new Rect(190, 44, 144, 18), crewText, centered);
        }

        private void DrawPlacementGrid()
        {
            Vector2 origin = CourtyardGrid.Origin;
            int cell = CourtyardGrid.CellSize;
            var kind = Model.Placement == CourtyardModel.PlacementMode.BuildSort
                ? CourtyardGrid.Building.Sort : CourtyardGrid.Building.Stash;
            if (repainting)
            {
                Matrix4x4 saved = GUI.matrix;
                GUI.matrix = saved * CourtyardProjection.GroundMatrix;
                for (int x = 0; x <= CourtyardGrid.Columns; x++)
                    Box(origin.x + x * cell, origin.y, 1.2f, CourtyardGrid.Rows * cell, GridLine);
                for (int y = 0; y <= CourtyardGrid.Rows; y++)
                    Box(origin.x, origin.y + y * cell, CourtyardGrid.Columns * cell, 1.2f, GridLine);
                if (selectedAnchor >= 0)
                {
                    Rect preview = CourtyardGrid.WorldFootprint(selectedAnchor, kind);
                    bool valid = Model.CanTargetPlot(selectedAnchor);
                    Color edge = valid ? DeepLeaf : GridInvalidInk;
                    Box(preview.x, preview.y, preview.width, preview.height, valid ? GridOkay : GridBlocked);
                    Box(preview.x, preview.y, preview.width, 2, edge);
                    Box(preview.x, preview.yMax - 2, preview.width, 2, edge);
                    Box(preview.x, preview.y, 2, preview.height, edge);
                    Box(preview.xMax - 2, preview.y, 2, preview.height, edge);
                }
                GUI.matrix = saved;
            }
            if (Event.current.type == EventType.MouseUp && Event.current.button == 0 &&
                CourtyardProjection.TryPickAnchor(Event.current.mousePosition, kind, out int anchor))
            {
                selectedAnchor = anchor;
                Event.current.Use();
            }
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

        private static Vector2 CookieTrayPosition(Vector2 plot) =>
            CourtyardProjection.ToScreen(plot + new Vector2(-3, 22)) - new Vector2(0, 18);

        private void DrawCookie(Vector2 center, float size, bool bitten = false)
        {
            if (furnishings != null)
                DrawFurnishing(bitten ? BittenCookie : WholeCookie, CenteredArt(center, size, size));
            else
                Box(center.x - size / 2, center.y - size / 2, size, size, Cookie);
        }

        private void DrawProjected(int cell, Vector2 anchor)
        {
            if (projectedFurnishings == null) return;
            Rect uv = new Rect((cell % 4) * 0.25f, (2 - cell / 4) / 3f, 0.25f, 1f / 3f);
            attachments.Draw(new Rect(anchor.x - 64, anchor.y - 80, 128, 128), projectedFurnishings, uv,
                cell == 0 ? stashOrnament : null, "stash", false);
        }

        private void DrawStash()
        {
            Vector2 center = CourtyardModel.PlotCenter(Model.StashPlot);
            DrawProjected(0, CourtyardProjection.ToScreen(center));
            if (Model.SnackVisitor?.HasCookie != true)
                DrawCookie(CookieTrayPosition(center), 12 * CourtyardProjection.ActorScale);
        }

        private void DrawSortStation()
        {
            Vector2 center = CourtyardModel.PlotCenter(Model.SortPlot);
            DrawProjected(1, CourtyardProjection.ToScreen(center));
            var visitor = Model.SortVisitor;
            float age = visitor?.Activity == CourtyardModel.Activity.Sort ? visitor.ActivityAge : 0f;
            EvaluateProjectedSortingPose(center, Model.ItemsSorted, age, out Vector2 washer, out bool held);
            if (!held) DrawFurnishing(Washer, CenteredArt(washer, 9, 6));
        }

        public static void EvaluateProjectedSortingPose(Vector2 center, int sorted, float age,
            out Vector2 washer, out bool held)
        {
            EvaluateSortingPose(Vector2.zero, sorted, age, out Vector2 local, out held);
            // The trays share the authored tabletop datum; the lift remains screen-vertical.
            washer = CourtyardProjection.ToScreen(center + new Vector2(local.x, 24))
                - new Vector2(0, 14 + 2 - local.y);
        }

        private void DrawPlacementPreview()
        {
            var kind = Model.Placement == CourtyardModel.PlacementMode.BuildSort
                ? CourtyardGrid.Building.Sort : CourtyardGrid.Building.Stash;
            if (!CourtyardGrid.Fits(selectedAnchor, kind)) return;
            Vector2 center = CourtyardGrid.WorldFootprint(selectedAnchor, kind).center;
            Color saved = GUI.color;
            GUI.color = new Color(1, 1, 1, 0.6f);
            DrawProjected(kind == CourtyardGrid.Building.Sort ? 1 : 0, CourtyardProjection.ToScreen(center));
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
            out Vector2 shoulder, out Vector2 lean)
        {
            float reach = held ? 1f : age < SortPickup ? Mathf.SmoothStep(0, 1, age / SortPickup) :
                Mathf.SmoothStep(1, 0, (age - SortSetDown) / (CourtyardModel.SortSeconds - SortSetDown));
            // Three authored bends keep the paw contacts and tail root fixed.
            // Only the upper coat bends; the complete figure is never slid off its feet.
            float distance = Mathf.InverseLerp(20, 50, stance.x - washer.x);
            float bend = Mathf.Round(Mathf.Lerp(3f, 9f, distance) * reach / 4.5f) * 4.5f;
            lean = new Vector2(-bend, 0);
            shoulder = stance + lean + new Vector2(-8f, -23f);
            Vector2 restPaw = stance + new Vector2(-15f, -14);
            return Vector2.Lerp(restPaw, washer, reach);
        }

        private void DrawSorter(CourtyardModel.Raccoon raccoon, int slot, Texture2D portrait)
        {
            Vector2 center = CourtyardModel.PlotCenter(Model.SortPlot);
            float age = raccoon.ActivityAge, scale = CourtyardProjection.ActorScale;
            Vector2 stance = CourtyardProjection.ToScreen(raccoon.Position);
            EvaluateProjectedSortingPose(center, Model.ItemsSorted, age, out Vector2 washer, out bool held);
            Vector2 paw = EvaluateSortingArm(stance / scale, washer / scale, age, held,
                out Vector2 shoulder, out Vector2 lean) * scale;
            shoulder *= scale;
            if (residentPoses != null)
            {
                int bend = Mathf.RoundToInt(-lean.x / 4.5f);
                DrawResidentFigure(stance, ResidentFigureCell(slot, bend, true), false, slot, CourtyardAttachments.Sort[bend]);
            }
            Vector2 direction = paw - shoulder;
            float units = direction.magnitude / 20f;
            if (units > 0.01f)
            {
                Matrix4x4 matrix = GUI.matrix;
                var angle = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
                GUI.matrix = matrix * Matrix4x4.TRS(new Vector3(shoulder.x, shoulder.y, 0), angle, Vector3.one);
                DrawFurnishing(SortingPaw, new Rect(-3 * units, -7 * scale, 30 * units, 14 * scale));
                GUI.matrix = matrix;
            }
            if (held) DrawFurnishing(Washer, CenteredArt(washer, 9, 6));
        }

        private void DrawSnapPoints()
        {
            var kind = Model.Placement == CourtyardModel.PlacementMode.BuildSort
                ? CourtyardGrid.Building.Sort : CourtyardGrid.Building.Stash;
            for (int anchor = 0; anchor < CourtyardGrid.AnchorCount; anchor++)
            {
                if (!CourtyardGrid.Fits(anchor, kind)) continue;
                // Keep invalid choices tappable for an explanation, but do not clutter the buildings.
                bool valid = Model.CanTargetPlot(anchor);
                if (!valid && anchor != selectedAnchor) continue;
                Vector2 point = CourtyardProjection.ToScreen(CourtyardGrid.WorldFootprint(anchor, kind).center);
                int size = anchor == selectedAnchor ? 9 : 5;
                Box(point.x - size / 2f, point.y - size / 2f, size, size, valid ? DeepLeaf : GridInvalidInk);
            }
        }

        private void DrawNest()
        {
            Vector2 anchor = CourtyardProjection.ToScreen(new Vector2(114, 479));
            DrawProjected(2, anchor);
            if (Model.IsNestUpgraded) DrawProjected(3, anchor);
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
            attachments.Draw(new Rect(position.x - 27 * scale, position.y - 52.38f * scale, 54 * scale, 54 * scale),
                residentPoses, ResidentUv(cell, left), ClipFor(slot), pose, left);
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
                attachments.Draw(new Rect(pos.x - width / 2f, pos.y - height + 2, width, height),
                    residentPoses, ResidentUv(ResidentPoseCell(slot, sleeping)), ClipFor(slot), sleeping ? "rest" : "eat", false);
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
                    Vector2 tray = CookieTrayPosition(CourtyardModel.PlotCenter(Model.StashPlot));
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
                        Box(159, 78, 187, 32, Cream);
                        DrawBottleCap(172, 88, 13);
                        GUI.Label(new Rect(193, 79, 145, 29), CourtyardModel.FirstFindName, small);
                    }
                    return;
                }
                bool withFind = liveHaul ? Model.LastTripFoundBottleCap : Model.ReturnFoundBottleCap;
                Box(159, 78, 187, withFind ? 49 : 32, Cream);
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
            Box(208, 78, 138, 51, Cream);
            var portrait = PortraitFor(Model.TravelSlot);
            if (portrait != null)
                GUI.DrawTexture(new Rect(213, 84, 29, 30), portrait, ScaleMode.ScaleToFit, true);
            GUI.Label(new Rect(215, 111, 26, 15), "×1", centered);
            GUI.Label(new Rect(247, 80, 94, 23), "Scavenging", small);
            GUI.Label(new Rect(247, 103, 94, 20), status, small);
        }

        private static void DrawBottleCap(float x, float y, float size)
        {
            Box(x + 2, y, size - 4, size, Wood);
            Box(x, y + 2, size, size - 4, Wood);
            Box(x + 2, y + 2, size - 4, size - 4, CapBlue);
            Box(x + size * 0.4f, y + size * 0.3f, size * 0.22f, size * 0.22f, Sky);
        }

        private void DrawCollection()
        {
            // The build panel sits below this compact card and the gate remains visible.
            Box(174, 415, 172, 79, Cream);
            GUI.Label(new Rect(186, 420, 150, 24), "FOUND IN BACK ALLEY", small);
            DrawBottleCap(188, 452, 23);
            GUI.Label(new Rect(222, 446, 119, 34), CourtyardModel.FirstFindName, small);
        }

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
            Box(rect.x, rect.y, rect.width, rect.height, primary && enabled ? DeepLeaf : Wood);
            Color fill = !enabled ? Muted : primary ? Leaf : Cream;
            if (enabled && rect.Contains(Event.current.mousePosition))
                fill = Color.Lerp(fill, primary ? DeepLeaf : PaleLeaf, 0.35f);
            Box(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4, fill);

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
                DrawIcon(icon, rect.center.x - 9, rect.y + 6, 18, primary && enabled ? Cream : Ink);
                GUI.Label(new Rect(rect.x, rect.y + 25, rect.width, rect.height - 27),
                    label, primary && enabled ? lightCentered : centered);
            }
            else
            {
                GUI.Label(rect, label, primary && enabled ? lightCentered : centered);
            }
            return clicked;
        }

        private static void DrawIcon(YardIcon icon, float x, float y, float w, Color ink)
        {
            float u = w / 10f;
            switch (icon)
            {
                case YardIcon.Gate:
                    Box(x + u, y + 2 * u, 8 * u, u, ink);
                    Box(x + u, y + 2 * u, u, 7 * u, ink);
                    Box(x + 8 * u, y + 2 * u, u, 7 * u, ink);
                    Box(x + 4.5f * u, y + 4 * u, u, 5 * u, ink);
                    Box(x + 2 * u, y + 7 * u, 6 * u, u, ink);
                    break;
                case YardIcon.Build:
                    Box(x + 3 * u, y + 2 * u, 6 * u, 2.5f * u, ink);
                    Box(x + 4 * u, y + 4 * u, 2 * u, 5 * u, ink);
                    Box(x + 2 * u, y + 1.5f * u, 1.5f * u, 3.5f * u, ink);
                    break;
                case YardIcon.Find:
                    DrawBottleCap(x + u, y + u, 8 * u);
                    break;
                case YardIcon.Stash:
                    Box(x + u, y + 4 * u, 8 * u, 5 * u, ink);
                    Box(x + 2 * u, y + 5 * u, 6 * u, 2 * u, LightWood);
                    Box(x + 3 * u, y + u, 4 * u, 4 * u, Cookie);
                    break;
                case YardIcon.Sort:
                    Box(x + u, y + 4 * u, 8 * u, 2 * u, ink);
                    Box(x + 2 * u, y + 6 * u, u, 3 * u, ink);
                    Box(x + 7 * u, y + 6 * u, u, 3 * u, ink);
                    Box(x + 2 * u, y + 2 * u, 2 * u, 2 * u, Leaf);
                    Box(x + 6 * u, y + 2 * u, 2 * u, 2 * u, CapBlue);
                    break;
            }
        }

        private void DrawActions()
        {
            Box(14, 558, 332, 66, Cream);
            var scavenge = new Rect(23, 565, 101, 51);
            var build = new Rect(129, 565, 102, 51);
            var collection = new Rect(236, 565, 101, 51);

            bool tripActive = Model.ScavengeStage != CourtyardModel.TripStage.None;
            bool canScavenge = Model.CanStartScavenge;
            bool placing = Model.IsPlacing;
            bool growthAvailable = Model.CanUpgradeNest || Model.CanRecruit;
            bool suggestBuild = (Model.StashPlot < 0 && Model.Scrap >= CourtyardModel.SnackCost) || Model.CanBuildSort;
            if (YardButton(scavenge, tripActive ? "Away" : canScavenge ? "Scavenge" : "Busy", YardIcon.Gate,
                primary: !placing && !buildOpen && !collectionOpen && !growthAvailable && SuggestFirstScavenge,
                enabled: canScavenge))
                Model.TryStartScavenge();

            if (YardButton(build, placing ? "Cancel" : buildOpen ? "Close" : "Build",
                placing ? YardIcon.None : YardIcon.Build,
                primary: !placing && !collectionOpen && (buildOpen || (!growthAvailable && suggestBuild))))
            {
                if (placing)
                {
                    Model.CancelPlacement();
                    selectedAnchor = -1;
                }
                else
                {
                    buildOpen = !buildOpen;
                    collectionOpen = false;
                }
                return;
            }

            if (YardButton(collection, collectionOpen ? "Close" : "Collection", YardIcon.Find,
                primary: collectionOpen, enabled: !placing && Model.HasBottleCap))
            {
                collectionOpen = !collectionOpen;
                if (collectionOpen) Model.MarkBottleCapSeen();
                buildOpen = false;
                return;
            }

            if (repainting && !collectionOpen && !placing && Model.IsBottleCapUnread)
            {
                // Visually attached to the dock; no extra button, interruption or hit target.
                var badge = new Rect(collection.xMax - 32, collection.y + 3, 29, 15);
                Box(badge.x, badge.y, badge.width, badge.height, DeepLeaf);
                GUI.Label(badge, "New", badgeText);
            }

            if (placing)
            {
                var mode = Model.Placement;
                bool moving = mode == CourtyardModel.PlacementMode.MoveStash;
                string action = moving ? "Moving the Snack Stash" :
                    mode == CourtyardModel.PlacementMode.BuildSort ? "Place your Sort Station" : "Place your Snack Stash";
                var check = Model.CheckPlacement(selectedAnchor);
                bool valid = check == CourtyardModel.PlacementCheck.Valid;
                Box(14, 504, 332, 49, Cream);
                if (repainting)
                {
                    string hint = check == CourtyardModel.PlacementCheck.TooClose ? "Leave one cell between buildings" :
                        check == CourtyardModel.PlacementCheck.Unchanged ? "Choose a different spot" :
                        valid ? "Ready to confirm" : "Tap a green snap point";
                    GUI.Label(new Rect(23, 508, 219, 20), action, tileTitle);
                    GUI.Label(new Rect(23, 528, 219, 18), hint, small);
                }
                if (YardButton(new Rect(248, 507, 92, 44), moving ? "Move" : "Place",
                    primary: true, enabled: valid) && Model.TryTargetPlot(selectedAnchor))
                    selectedAnchor = -1;
                return;
            }

            if (buildOpen)
            {
                DrawBuildTray();
                return;
            }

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
                    Box(14, 507, 332, 40, Cream);
                    GUI.Label(new Rect(24, 508, 312, 38), status, centered);
                }
            }
        }

        private void DrawBuildTray()
        {
            // Keep the gate, raccoons, and interaction spots visible above the tray.
            Box(14, 499, 332, 54, Cream);
            bool hasStash = Model.StashPlot >= 0;
            bool showSort = Model.Recruit != null;
            var stash = new Rect(21, 503, showSort ? 156 : 318, 46);
            if (YardButton(stash, "Snack Stash", YardIcon.Stash,
                enabled: hasStash || Model.Scrap >= CourtyardModel.SnackCost,
                detail: hasStash ? "Move for free" : StashCostText))
            {
                if (hasStash ? Model.BeginMoveStash() : Model.BeginPlacement())
                {
                    selectedAnchor = -1;
                    buildOpen = false;
                }
                return;
            }
            if (!showSort) return;
            if (YardButton(new Rect(183, 503, 156, 46), "Sort Station", YardIcon.Sort,
                enabled: Model.CanBuildSort, detail: Model.SortPlot >= 0 ? "Placed" : SortCostText) &&
                Model.BeginBuildSort())
            {
                selectedAnchor = -1;
                buildOpen = false;
            }
        }
    }
}
