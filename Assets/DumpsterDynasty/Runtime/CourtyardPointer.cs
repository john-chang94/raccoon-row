using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using InputPhase = UnityEngine.InputSystem.TouchPhase;

namespace DumpsterDynasty
{
    // One per view. EnhancedTouch retains short contacts across input updates; never poll
    // Touchscreen's raw slots. This adapter stores only the current game pointer, not a log.
    public sealed class CourtyardPointer
    {
        public int Count { get; private set; }
        public int Id { get; private set; }
        public Vector2 Position { get; private set; }
        public UnityEngine.TouchPhase Phase { get; private set; }
        private bool enabled, waitForRelease, mouseDown, deferredMouseUp;

        public void Enable()
        {
            if (enabled) return;
            EnhancedTouchSupport.Enable(); enabled = true;
        }
        public void Disable()
        {
            if (!enabled) return;
            EnhancedTouchSupport.Disable(); enabled = false;
        }
        public void Cancel()
        {
            Count = 0; mouseDown = deferredMouseUp = false; waitForRelease = true;
        }
        public void Sample()
        {
            Count = 0;
            if (!enabled) return;
            var touches = EnhancedTouch.activeTouches;
            var mouse = Mouse.current;
            bool pressed = mouse != null && mouse.leftButton.isPressed;
            if (waitForRelease)
            {
                if (touches.Count == 0 && !pressed) waitForRelease = false;
                return;
            }
            if (touches.Count > 1)
            {
                Count = touches.Count;
                mouseDown = deferredMouseUp = false;
                waitForRelease = true;
                return;
            }
            if (touches.Count == 1)
            {
                var touch = touches[0];
                Count = 1; Id = touch.touchId; Position = touch.screenPosition;
                Phase = Convert(touch.phase);
                // Never synthesize a second mouse action after the primary touch.
                mouseDown = deferredMouseUp = false;
                if (Phase == UnityEngine.TouchPhase.Ended || Phase == UnityEngine.TouchPhase.Canceled)
                    waitForRelease = true;
                return;
            }
            if (mouse == null) return;
            Position = mouse.position.ReadValue(); Id = -1;
            if (deferredMouseUp)
            {
                Count = 1; Phase = UnityEngine.TouchPhase.Ended;
                mouseDown = deferredMouseUp = false; return;
            }
            if (!mouseDown && (pressed || mouse.leftButton.wasPressedThisFrame))
            {
                Count = 1; Phase = UnityEngine.TouchPhase.Began; mouseDown = true;
                deferredMouseUp = !pressed;
            }
            else if (mouseDown)
            {
                Count = 1;
                Phase = pressed ? UnityEngine.TouchPhase.Moved : UnityEngine.TouchPhase.Ended;
                mouseDown = pressed;
            }
        }
        private static UnityEngine.TouchPhase Convert(InputPhase phase)
        {
            switch (phase)
            {
                case InputPhase.Began: return UnityEngine.TouchPhase.Began;
                case InputPhase.Moved: return UnityEngine.TouchPhase.Moved;
                case InputPhase.Stationary: return UnityEngine.TouchPhase.Stationary;
                case InputPhase.Ended: return UnityEngine.TouchPhase.Ended;
                default: return UnityEngine.TouchPhase.Canceled;
            }
        }
    }
}
