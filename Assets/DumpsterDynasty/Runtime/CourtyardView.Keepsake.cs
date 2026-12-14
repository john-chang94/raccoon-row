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
            // Hold authored poses, then cut to the next one. The base body and feet
            // remain identical; no smoothing, scaling or pursuit of a moving prop.
            int frame = KeepsakePoseFrame(age);
            shoulder = new Vector2(-8, -23);
            paw = frame == 0 || frame == 7 ? new Vector2(-10, -15) :
                frame == 1 || frame == 6 ? new Vector2(-5, -17) : new Vector2(0, -18);
            elbow = SortingElbow(shoulder, paw);
            tilt = frame == 2 ? -8 : frame == 3 ? 7 : frame == 4 ? -4 : frame == 5 ? 4 : 0;
            if (left) { shoulder.x *= -1; elbow.x *= -1; paw.x *= -1; tilt *= -1; }
        }

        public static int KeepsakePoseFrame(float age) => age < .3f ? 0 : age < .6f ? 1 :
            age < 1.1f ? 2 : age < 1.7f ? 3 : age < 2.3f ? 4 : age < 2.8f ? 5 : age < 3f ? 6 : 7;

        public static Matrix4x4 KeepsakePropMatrix(Matrix4x4 canvas, Vector2 paw, float tilt)
        {
            // Post-multiply in the resident's canvas space. RotateAroundPivot first
            // clears GUI.matrix and rotates in unclipped screen space: at phone DPI
            // its pivot drifts away from the paw and sends the prop around an orbit.
            Vector3 pivot = paw;
            return canvas * Matrix4x4.TRS(pivot, Quaternion.Euler(0, 0, tilt), Vector3.one)
                * Matrix4x4.Translate(-pivot);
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
                GUI.matrix = KeepsakePropMatrix(previous, paw, tilt);
                if (clothespin == null) clothespin = Resources.Load<Texture2D>("RaccoonRowNumberedClothespin");
                if (clothespin != null)
                    GUI.DrawTextureWithTexCoords(new Rect(prop.x - 7 * scale, prop.y - 7 * scale, 14 * scale, 14 * scale),
                        clothespin, left ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1));
            }
            finally { GUI.matrix = previous; }
        }
    }
}
