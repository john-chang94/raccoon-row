using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        private enum ResidentGesture { None, Pressed, Tap, Held, Drop }

        private const int MousePointer = -1;
        private const float HoldSeconds = .35f;
        private const float TapSlop = 14f;
        // Original Scout: two gasp frames at 1 fps; release is three grumpy + two sigh
        // frames at 1.2 fps. Preserve our approved one-pose tap / three-face drop,
        // matching those full reaction durations. See Docs/LegacyInteractionTiming.md.
        private const float TapPoseSeconds = 2f;
        private const float HeldFramesPerSecond = 3f;
        private const float DropFrameSeconds = (5f / 1.2f) / 3f;
        private const float LiftPixels = 12f;
        private readonly Texture2D[] interactionPoses = new Texture2D[3];
        private int gestureSlot = -1;
        private readonly int[] previousTap = { -1, -1, -1 };
        private ResidentGesture residentGesture;
        private int residentPointer, residentMouseControl;
        private Vector2 residentMousePoint;
        private int tapFrame = -1;
        private bool residentFacesLeft, ignoreMouseUntilUp;
        private float residentGestureStart, blockedDropUntil;
        private Vector2 residentPress, residentGroundOffset, residentGround;

        private void UpdateResidentPointer()
        {
            float now = Time.unscaledTime;
            AdvanceResidentReaction(now);

            if (ResidentGestureInterrupted(Input.touchCount))
            {
                CancelResidentGesture();
                ignoreMouseUntilUp |= Input.touchCount > 0;
                return;
            }

            if (Input.touchCount == 1)
            {
                ignoreMouseUntilUp = true;
                Touch touch = Input.GetTouch(0);
                ProcessResidentPointer(touch.fingerId, ScreenToResidentCanvas(touch.position), touch.phase, now);
                return;
            }

            if (ignoreMouseUntilUp)
            {
                // Touch-to-mouse emulation remains enabled for the existing IMGUI buttons.
                if (residentPointer != MousePointer &&
                    (residentGesture == ResidentGesture.Pressed || residentGesture == ResidentGesture.Held))
                    CancelResidentGesture();
                if (!Input.GetMouseButton(0)) ignoreMouseUntilUp = false;
                return;
            }

            // Window events use the same canvas coordinates as buildings/placement. Legacy
            // Input.mousePosition can disagree in a scaled or remote editor Game view.
            if (residentMouseControl != 0)
                ProcessResidentPointer(MousePointer, residentMousePoint, TouchPhase.Stationary, now);
        }

        private void AdvanceResidentReaction(float now)
        {
            if ((residentGesture == ResidentGesture.Tap && now >= residentGestureStart + TapPoseSeconds) ||
                (residentGesture == ResidentGesture.Drop && now >= residentGestureStart + 3 * DropFrameSeconds))
                CancelResidentGesture();
        }

        private void ReleaseResidentMouse()
        {
            if (residentMouseControl != 0 && GUIUtility.hotControl == residentMouseControl) GUIUtility.hotControl = 0;
            residentMouseControl = 0;
        }

        private void HandleResidentMouse(Vector2 point)
        {
            Event e = Event.current;
            int control = GUIUtility.GetControlID(FocusType.Passive);
            if (Input.touchCount > 0 || ignoreMouseUntilUp || ResidentGestureInterrupted(Input.touchCount)) return;
            if (e.type == EventType.MouseDown && e.button == 0)
            {
                ProcessResidentPointer(MousePointer, point, TouchPhase.Began, Time.unscaledTime);
                if (residentGesture != ResidentGesture.Pressed) return;
                residentMousePoint = point;
                residentMouseControl = control;
                GUIUtility.hotControl = control;
                e.Use();
            }
            else if (residentMouseControl != 0 && GUIUtility.hotControl == residentMouseControl &&
                (e.type == EventType.MouseDrag || e.type == EventType.MouseUp))
            {
                residentMousePoint = point;
                bool released = e.type == EventType.MouseUp;
                ProcessResidentPointer(MousePointer, point, released ? TouchPhase.Ended : TouchPhase.Moved, Time.unscaledTime);
                if (released) ReleaseResidentMouse();
                e.Use();
            }
        }

        private bool ResidentGestureInterrupted(int touchCount) =>
            buildOpen || collectionOpen || destinationsOpen || returnsOpen || Model.IsPlacing || selectedBuilding != BuildingSelection.None || buildingPointerActive || touchCount > 1;

        private static Vector2 ScreenToResidentCanvas(Vector2 point) =>
            ResidentCanvasPoint(point, new Vector2(Screen.width, Screen.height), Screen.safeArea);

        public static Vector2 ResidentCanvasPoint(Vector2 point, Vector2 screen, Rect safeArea)
        {
            CanvasViewport(screen, safeArea, out float scale, out Vector2 offset);
            return (new Vector2(point.x, screen.y - point.y) - offset) / Mathf.Max(.001f, scale);
        }

        private bool ResidentInputBlocked(Vector2 point) =>
            !new Rect(0, 0, 360, 499).Contains(point) ||
            ((Model.HasReturnSummary || recoveredBackup || saveIssue) && new Rect(14, 131, 332, 33).Contains(point));

        // Match DrawCrew depth, including the later slot drawn on top at equal depth.
        // An ineligible foreground resident still occludes the one behind it.
        private int ResidentAtPointer(Vector2 point)
        {
            int nearest = -1;
            float depth = float.NegativeInfinity;
            for (int slot = 0; slot < Model.CrewCount; slot++)
            {
                if (!Model.IsResidentVisible(slot)) continue;
                Vector2 foot = CourtyardProjection.ToScreen(Model.ResidentAt(slot).Position);
                if (foot.y >= depth && new Rect(foot.x - 22, foot.y - 45, 44, 46).Contains(point))
                {
                    depth = foot.y;
                    nearest = slot;
                }
            }
            return nearest;
        }

        private void ProcessResidentPointer(int id, Vector2 point, TouchPhase phase, float now)
        {
            if (phase == TouchPhase.Began)
            {
                if (residentGesture != ResidentGesture.None || ResidentInputBlocked(point)) return;
                int slot = ResidentAtPointer(point);
                if (slot < 0 || slot >= interactionPoses.Length || interactionPoses[slot] == null ||
                    !Model.TryBeginResidentInteraction(slot)) return;

                blockedDropUntil = 0f;
                gestureSlot = slot;
                residentPointer = id;
                residentPress = point;
                residentGestureStart = now;
                residentGesture = ResidentGesture.Pressed;
                return;
            }

            if (id != residentPointer ||
                (residentGesture != ResidentGesture.Pressed && residentGesture != ResidentGesture.Held)) return;
            if (phase == TouchPhase.Canceled)
            {
                CancelResidentGesture();
                return;
            }

            if (residentGesture == ResidentGesture.Pressed)
            {
                if ((point - residentPress).sqrMagnitude > TapSlop * TapSlop || ResidentInputBlocked(point))
                {
                    CancelResidentGesture();
                    return;
                }

                if (phase != TouchPhase.Ended && now < residentGestureStart + HoldSeconds) return;
                residentFacesLeft = projectedFacesLeft[gestureSlot];
                residentGestureStart = now;
                if (phase == TouchPhase.Ended)
                {
                    // Sample among all three on the first tap, then vary without immediate repeats.
                    int last = previousTap[gestureSlot];
                    tapFrame = last < 0 ? Random.Range(0, 3) : (last + Random.Range(1, 3)) % 3;
                    previousTap[gestureSlot] = tapFrame;
                    residentGesture = ResidentGesture.Tap;
                    return;
                }

                residentGround = CourtyardProjection.ToScreen(Model.ResidentAt(gestureSlot).Position);
                residentGroundOffset = residentGround - point;
                residentGesture = ResidentGesture.Held;
            }

            Vector2 nextGround = point + residentGroundOffset;
            if (Mathf.Abs(nextGround.x - residentGround.x) > .5f)
                residentFacesLeft = nextGround.x < residentGround.x;
            residentGround = nextGround;
            if (phase != TouchPhase.Ended) return;

            if (ResidentInputBlocked(point) || !Model.TryLandResident(CourtyardProjection.ToWorld(residentGround)))
            {
                CancelResidentGesture();
                if (!ResidentInputBlocked(point)) blockedDropUntil = now + 1.2f;
                return;
            }
            residentGesture = ResidentGesture.Drop;
            residentGestureStart = now;
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) { CancelResidentGesture(); CancelPlacementPointer(); CancelBuildingPointer(); }
        }

        private void OnDisable() { CancelResidentGesture(); CancelPlacementPointer(); CancelBuildingPointer(); }

        private void CancelResidentGesture()
        {
            ReleaseResidentMouse();
            blockedDropUntil = 0f;
            Model?.EndResidentInteraction();
            residentGesture = ResidentGesture.None;
            gestureSlot = -1;
        }

        private bool DrawResidentInteraction(Vector2 foot)
        {
            if (residentGesture != ResidentGesture.Tap && residentGesture != ResidentGesture.Drop) return false;
            int frame = ResidentFrame(Time.unscaledTime);
            DrawProjected(7, foot - new Vector2(0, 1));
            DrawInteractionFrame(foot, frame);
            return true;
        }

        private void DrawHeldResident()
        {
            DrawProjected(7, residentGround - new Vector2(0, 1));
            if (!Model.CanLandResident(CourtyardProjection.ToWorld(residentGround)))
                DrawBlockedLanding();
            int frame = ResidentFrame(Time.unscaledTime);
            DrawInteractionFrame(residentGround - new Vector2(0, LiftPixels), frame);
        }

        private void DrawBlockedLanding()
        {
            var label = new Rect(residentGround.x - 8, residentGround.y - 6, 16, 16);
            Box(label.x, label.y, label.width, label.height, GridInvalidInk);
            GUI.Label(label, "×", lightCentered);
        }

        private int ResidentFrame(float now)
        {
            float elapsed = Mathf.Max(0, now - residentGestureStart);
            if (residentGesture == ResidentGesture.Tap) return tapFrame;
            if (residentGesture == ResidentGesture.Held) return 3 + (int)(elapsed * HeldFramesPerSecond) % 4;
            return 7 + Mathf.Min(2, (int)(elapsed / DropFrameSeconds));
        }

        private void DrawInteractionFrame(Vector2 foot, int frame)
        {
            float scale = CourtyardProjection.ActorScale;
            float x = (frame % 4) * .25f;
            float y = 1f - (frame / 4 + 1) / 3f;
            var uv = residentFacesLeft ? new Rect(x + .25f, y, -.25f, 1f / 3f) :
                new Rect(x, y, .25f, 1f / 3f);
            var host = new Rect(foot.x - 27 * scale, foot.y - 52.38f * scale, 54 * scale, 54 * scale);
            if (Model.UsesSharedBody(gestureSlot))
                attachments.DrawOutfit(host, Model.OutfitAt(gestureSlot), CourtyardAttachments.Gesture[frame], residentFacesLeft);
            else attachments.Draw(host, interactionPoses[gestureSlot], uv, ClipFor(gestureSlot), CourtyardAttachments.Gesture[frame], residentFacesLeft);
        }
    }
}
