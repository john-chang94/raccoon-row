using System.Collections.Generic;
using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        private readonly CourtyardPointer pointer = new CourtyardPointer();
        private struct InputButton { public Rect Rect; public string Key; public bool Enabled; }
        private readonly List<InputButton> inputButtons = new List<InputButton>(24);
        private string pressedButton, clickedButton;
        private int uiPointer;
        private bool uiPointerOwned, uiButtonEnabledOnPress;

        private void OnEnable() { pointer.Enable(); }

        private void CancelAllPointers()
        {
            CancelResidentGesture(); CancelPlacementPointer(); CancelBuildingPointer();
            pointer.Cancel();
            Model?.CancelGreeting();
            pressedButton = clickedButton = null; uiPointerOwned = false;
        }

        private void UpdateCourtyardPointer()
        {
            // Buttons are rendered by IMGUI but consume only this adapter's events. The
            // Input System does not feed runtime IMGUI; no GUI.Button / EventSystem / mouse
            // emulation runs alongside it. Repaint/Layout passes cannot repeat a click.
            clickedButton = null;
            pointer.Sample();
            if (pointer.Count != 1)
            { pressedButton = null; uiPointerOwned = false; return; }
            Vector2 point = ScreenToResidentCanvas(pointer.Position);
            if (pointer.Phase == TouchPhase.Began)
            {
                uiPointerOwned = false; pressedButton = null;
                // A selected building owns outside taps, even over another UI action.
                if (!SaveLoadBlocked && !Model.IsPlacing && selectedBuilding != BuildingSelection.None &&
                    !BuildingMenuRect.Contains(point)) return;
                for (int i = inputButtons.Count - 1; i >= 0; i--)
                {
                    var button = inputButtons[i];
                    if (!button.Rect.Contains(point)) continue;
                    uiPointerOwned = true; uiPointer = pointer.Id;
                    uiButtonEnabledOnPress = button.Enabled; pressedButton = button.Key;
                    return;
                }
            }
            if (!uiPointerOwned || pointer.Id != uiPointer) return;
            if (pointer.Phase == TouchPhase.Canceled)
            { pressedButton = null; return; }
            // Preserve GUI.Button capture: press and release inside the same enabled
            // control, allowing an excursion outside and back before release.
            if (pointer.Phase != TouchPhase.Ended) return;
            foreach (var button in inputButtons)
                if (uiButtonEnabledOnPress && button.Enabled && button.Key == pressedButton && button.Rect.Contains(point))
                { clickedButton = button.Key; break; }
            pressedButton = null;
            // Keep ownership through this release frame; no click-through into the yard.
        }

        private bool PointerButton(Rect rect, string label, bool enabled)
        {
            string key = label + "@" + rect.ToString();
            inputButtons.Add(new InputButton { Rect = rect, Key = key, Enabled = enabled });
            if (!enabled || key != clickedButton) return false;
            clickedButton = null;
            return true;
        }
    }
}
