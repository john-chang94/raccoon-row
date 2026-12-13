using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardModel
    {
        public const float GreetingSeconds = 1.9f;
        private int greetingFirst = -1, greetingSecond = -1, nextGreetingPair;
        private float greetingAge;
        private readonly float[] greetingWait = { 12f, 19f, 26f };
        public bool IsGreeting(int slot) => slot >= 0 && (slot == greetingFirst || slot == greetingSecond);
        public float GreetingAge(int slot) => IsGreeting(slot) ? greetingAge - (slot == greetingSecond ? .4f : 0f) : -1f;
        public bool GreetingFacesLeft(int slot) => IsGreeting(slot) &&
            CourtyardProjection.ToScreen(crew[slot == greetingFirst ? greetingSecond : greetingFirst].Position).x <
            CourtyardProjection.ToScreen(crew[slot].Position).x;

        // This is a brief overlay on free roaming/homeward travel, not a worker claim or saved activity.
        // Keep the route, routine age and eligibility intact; either participant cancels both.
        internal void CancelGreeting() { greetingFirst = greetingSecond = -1; greetingAge = 0; }
        private void StopGreeting(int slot) { if (IsGreeting(slot)) CancelGreeting(); }
        private bool GreetingFree(int slot) => slot >= 0 && slot < CrewCount && !IsTraveling(slot) &&
            slot != interactionSlot && (crew[slot].Activity == Activity.Roam || crew[slot].Activity == Activity.WalkToNest);
        private bool GreetingGround(Vector2 p) => p.y > CourtyardNavigation.GateMouth.y + 55 &&
            Navigation.OpenFloor(p) && Navigation.OpenFloor(p + new Vector2(4, 0)) &&
            Navigation.OpenFloor(p - new Vector2(4, 0)) && Navigation.OpenFloor(p + new Vector2(0, 4)) &&
            Navigation.OpenFloor(p - new Vector2(0, 4));
        private bool GreetingSpace(int a, int b)
        {
            Vector2 p = crew[a].Position, q = crew[b].Position;
            Vector2 screen = CourtyardProjection.ToScreen(q) - CourtyardProjection.ToScreen(p);
            if (!GreetingGround(p) || !GreetingGround(q) || !Navigation.Clear(p, q) ||
                Mathf.Abs(screen.x) < 30 || Mathf.Abs(screen.x) > 72 || Mathf.Abs(screen.y) > 24 ||
                (q - p).sqrMagnitude > 105 * 105) return false;
            for (int i = 0; i < CrewCount; i++)
                if (i != a && i != b && IsResidentVisible(i) &&
                    ((crew[i].Position - p).sqrMagnitude < 36 * 36 || (crew[i].Position - q).sqrMagnitude < 36 * 36)) return false;
            return true;
        }
        private void TickGreeting(float step)
        {
            for (int i = 0; i < CrewCount; i++) greetingWait[i] = Mathf.Max(0, greetingWait[i] - step);
            if (greetingFirst < 0) return;
            greetingAge += step;
            if (IsPlacing || greetingAge >= GreetingSeconds || !GreetingFree(greetingFirst) ||
                !GreetingFree(greetingSecond) || !GreetingSpace(greetingFirst, greetingSecond)) CancelGreeting();
        }
        private void NoticeGreeting()
        {
            if (IsPlacing || interactionSlot >= 0 || greetingFirst >= 0) return;
            // Alternate pair priority. No destination RNG consumption or fixed group schedule.
            for (int offset = 0; offset < CrewCount; offset++)
            {
                int a = (nextGreetingPair + offset) % CrewCount;
                if (!GreetingFree(a) || greetingWait[a] > 0 || crew[a].Age < .6f || crew[a].Activity == Activity.Roam && crew[a].Age > 5.5f ||
                    HasClothespin && keepsakeWait[a] <= 0) continue;
                for (int advance = 1; advance < CrewCount; advance++)
                {
                    int b = (a + advance) % CrewCount;
                    if (!GreetingFree(b) || greetingWait[b] > 0 || crew[b].Age < .6f || crew[b].Activity == Activity.Roam && crew[b].Age > 5.5f ||
                        HasClothespin && keepsakeWait[b] <= 0 || !GreetingSpace(a, b)) continue;
                    Vector2 gap = crew[b].Position - crew[a].Position;
                    if (Vector2.Dot(gap, crew[b].WalkVelocity - crew[a].WalkVelocity) >= -1f) continue;
                    greetingFirst = a; greetingSecond = b; greetingAge = 0;
                    // Apply cooldown at entry, including interruptions, so a tap cannot restart a greeting.
                    greetingWait[a] = 47 + a * 7; greetingWait[b] = 47 + b * 7;
                    nextGreetingPair = (a + 1) % CrewCount;
                    return;
                }
            }
        }
    }
}
