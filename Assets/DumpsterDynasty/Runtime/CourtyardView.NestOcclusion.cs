using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        private Texture2D nestOccluders;

        // A long diagonal cannot share one depth number: the left lip starts 43
        // screen units behind the right end. Repaint only the Nest pixels that are
        // physically in front of this resident, clipped to that actor's silhouette area.
        // This preserves the original approved art, bedding and world registration.
        private void DrawNestOcclusion(Vector2 ground)
        {
            Rect nest = CourtyardNavigation.Nest;
            if (ground.x >= nest.xMax || ground.y >= nest.yMax) return;
            Vector2 foot = CourtyardProjection.ToScreen(ground);
            Rect clip = new Rect(foot.x - 32, foot.y - 60, 64, 66);
            Vector2 anchor = CourtyardProjection.ToScreen(nest.center);
            if (ground.x <= nest.xMin || ground.y <= nest.yMin)
            {
                DrawNestCell(2, anchor, clip);
                for (int slot = 0; slot < Model.NestCapacity; slot++)
                    DrawNestCell(4 + slot, CourtyardProjection.ToScreen(CourtyardModel.NestSpot(slot)), clip);
                if (Model.IsNestUpgraded) DrawNestCell(3, anchor, clip);
                DrawClippedNestLip(anchor, clip);
                return;
            }
            if (nestOccluders == null) nestOccluders = Resources.Load<Texture2D>("RaccoonRowNestOccluders");
            // Residents inside the Nest remain in front of its back/canopy, and
            // behind the foreground end/lip. The central entrance remains open.
            if (ground.y < 454) DrawNestCell(0, anchor, clip, true);
            if (ground.x < 33) DrawNestCell(1, anchor, clip, true);
            if (ground.x < 195) DrawNestCell(2, anchor, clip, true);
            if (ground.y < 504) DrawClippedNestLip(anchor, clip);
        }

        private void DrawClippedNestLip(Vector2 anchor, Rect clip)
        {
            float start = anchor.x - 64;
            float left = CourtyardProjection.ToScreen(CourtyardNavigation.NestEntranceLeft).x;
            float right = CourtyardProjection.ToScreen(CourtyardNavigation.NestEntranceRight).x;
            DrawNestCell(9, anchor, Intersect(clip, new Rect(start, anchor.y - 80, left - start, 128)));
            DrawNestCell(9, anchor, Intersect(clip, new Rect(right, anchor.y - 80, start + 128 - right, 128)));
        }

        private static Rect Intersect(Rect a, Rect b) => Rect.MinMaxRect(Mathf.Max(a.xMin,b.xMin),
            Mathf.Max(a.yMin,b.yMin),Mathf.Min(a.xMax,b.xMax),Mathf.Min(a.yMax,b.yMax));

        private void DrawNestCell(int cell, Vector2 anchor, Rect clip, bool edges = false)
        {
            var texture = edges ? nestOccluders : projectedFurnishings;
            if (texture == null || clip.width <= 0 || clip.height <= 0) return;
            Rect bounds = new Rect(anchor.x - 64, anchor.y - 80, 128, 128);
            Rect visible = Intersect(bounds, clip);
            if (visible.width <= 0 || visible.height <= 0) return;
            int rows = edges ? 1 : 3;
            Rect uv = new Rect((cell % 4 + (visible.x - bounds.x) / 128) / 4,
                (rows - 1 - cell / 4 + (bounds.yMax - visible.yMax) / 128) / rows,
                visible.width / 512, visible.height / (128 * rows));
            GUI.DrawTextureWithTexCoords(visible, texture, uv);
        }
    }
}
