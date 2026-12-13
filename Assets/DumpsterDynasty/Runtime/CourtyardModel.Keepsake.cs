using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardModel
    {
        public const float KeepsakeSeconds = 3.2f;
        // Session-only cadence, independent of the reward RNG and saved progress.
        // Stagger residents, then vary successive intervals without a synchronized loop.
        private readonly float[] keepsakeWait = { 14f, 25f, 36f };
        private readonly int[] keepsakeVisits = new int[3];

        private void TickKeepsakeWait(int slot, float step)
        {
            if (HasClothespin && !IsPlacing)
                keepsakeWait[slot] = Mathf.Max(0, keepsakeWait[slot] - step);
        }

        private bool KeepsakeRoom(int slot)
        {
            Vector2 p = crew[slot].Position;
            // Keep the quiet pause away from solid furniture, nooks, the gate and
            // another resident. Give way immediately if ordinary traffic comes close.
            if (!Navigation.OpenFloor(p) || p.y < CourtyardNavigation.GateMouth.y + 55 ||
                !Navigation.OpenFloor(p + new Vector2(18, 0)) ||
                !Navigation.OpenFloor(p - new Vector2(18, 0)) ||
                !Navigation.OpenFloor(p + new Vector2(0, 14)) ||
                !Navigation.OpenFloor(p - new Vector2(0, 14))) return false;
            for (int i = 0; i < CrewCount; i++)
                if (i != slot && IsResidentVisible(i) && (crew[i].Position - p).sqrMagnitude < 42 * 42)
                    return false;
            return true;
        }

        private bool TryNoticeKeepsake(int slot)
        {
            if (!HasClothespin || IsPlacing || keepsakeWait[slot] > 0 ||
                crew[slot].Age < 1.2f || !KeepsakeRoom(slot)) return false;
            // Space the visual beats; this is not ownership or an item reservation.
            for (int i = 0; i < CrewCount; i++)
                if (crew[i].Activity == Activity.InspectKeepsake) return false;
            keepsakeWait[slot] = 36 + slot * 11 + (++keepsakeVisits[slot] % 3) * 7;
            SetActivity(crew[slot], Activity.InspectKeepsake);
            return true;
        }

        private void StopKeepsake(int slot)
        {
            if (crew[slot].Activity == Activity.InspectKeepsake)
                SetActivity(crew[slot], Activity.Roam);
        }
    }
}
