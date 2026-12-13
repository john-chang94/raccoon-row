using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        // One small bent-paw wave beside the cheek, followed by a staggered reply.
        // Reuse the approved neutral figure and rigid arm pieces; no new body or attire.
        public static void EvaluateGreetingPose(float age, bool left, out Vector2 shoulder,
            out Vector2 elbow, out Vector2 paw)
        {
            float lift = Mathf.SmoothStep(0, 1, age / .3f) * Mathf.SmoothStep(0, 1, (1.5f - age) / .35f);
            shoulder = new Vector2(-8, -23);
            Vector2 raised = new Vector2(-18 + Mathf.Sin(Mathf.Clamp01((age - .3f) / .8f) * Mathf.PI * 2) * 1.5f, -28);
            paw = Vector2.Lerp(new Vector2(-10, -15), raised, lift);
            elbow = SortingElbow(shoulder, paw);
            if (left) { shoulder.x *= -1; elbow.x *= -1; paw.x *= -1; }
        }
        private void DrawGreeting(CourtyardModel.Raccoon resident, int slot)
        {
            Vector2 stance = CourtyardProjection.ToScreen(resident.Position);
            bool left = Model.GreetingFacesLeft(slot);
            DrawResidentFigure(stance, ResidentFigureCell(slot, 0, true), left, slot, "sort0");
            EvaluateGreetingPose(Model.GreetingAge(slot), left, out var shoulder, out var elbow, out var paw);
            float scale = CourtyardProjection.ActorScale;
            DrawSortingSegment(stance + shoulder * scale, stance + elbow * scale, 0);
            DrawSortingSegment(stance + elbow * scale, stance + paw * scale, 1);
        }
    }
}
