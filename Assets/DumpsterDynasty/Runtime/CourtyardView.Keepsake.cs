using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        // Same approved neutral body, fixed 8-unit limb pieces and original clothespin.
        // The paw lifts three units across the lower chest; no work surface or reach.
        public static void EvaluateKeepsakePose(float age, bool left, out Vector2 shoulder,
            out Vector2 elbow, out Vector2 paw, out float tilt)
        {
            float lift = Mathf.SmoothStep(0, 1, age / .55f) *
                Mathf.SmoothStep(0, 1, (CourtyardModel.KeepsakeSeconds - age) / .55f);
            shoulder = new Vector2(-8, -23);
            paw = Vector2.Lerp(new Vector2(-10, -15), new Vector2(0, -18), lift);
            elbow = SortingElbow(shoulder, paw);
            tilt = lift * Mathf.Sin(Mathf.Clamp01((age - .55f) / 2.1f) * Mathf.PI * 2) * 12;
            if (left) { shoulder.x *= -1; elbow.x *= -1; paw.x *= -1; tilt *= -1; }
        }

        private void DrawKeepsake(CourtyardModel.Raccoon resident, int slot)
        {
            Vector2 stance = CourtyardProjection.ToScreen(resident.Position);
            bool left = projectedFacesLeft[slot];
            float scale = CourtyardProjection.ActorScale;
            DrawResidentFigure(stance, ResidentFigureCell(slot, 0, true), left, slot, "sort0");
            EvaluateKeepsakePose(resident.ActivityAge, left, out var shoulder, out var elbow, out var paw, out var tilt);
            shoulder = stance + shoulder * scale; elbow = stance + elbow * scale; paw = stance + paw * scale;
            DrawSortingSegment(shoulder, elbow, 0);
            DrawSortingSegment(elbow, paw, 1);
            // The wooden tip rests on the palm; show the numbered end below the
            // muzzle rather than hiding it behind the forearm. Mirror the grip too.
            Vector2 prop = paw + new Vector2(left ? -2f : 2f, -5.7f) * scale;
            var previous = GUI.matrix;
            try
            {
                GUIUtility.RotateAroundPivot(tilt, paw);
                if (clothespin == null) clothespin = Resources.Load<Texture2D>("RaccoonRowNumberedClothespin");
                if (clothespin != null)
                    GUI.DrawTextureWithTexCoords(new Rect(prop.x - 7 * scale, prop.y - 7 * scale, 14 * scale, 14 * scale),
                        clothespin, left ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1));
            }
            finally { GUI.matrix = previous; }
        }
    }
}
