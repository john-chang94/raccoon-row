using UnityEngine;

namespace DumpsterDynasty
{
    /// <summary>One orthographic ground projection; gameplay and saves retain their original coordinates.</summary>
    public static class CourtyardProjection
    {
        public const float HalfWidth = 0.55f, HalfHeight = 0.40f;
        // Registered environment overscan, authored at 2x. Gameplay/HUD coordinates stay unchanged.
        public static readonly Rect SceneryBounds = new Rect(-140, -200, 640, 1024);
        public const float ActorScale = 0.88f;
        public static readonly Vector2 WorldOrigin = new Vector2(180, 360);
        public static readonly Vector2 ScreenOrigin = new Vector2(180, 345);

        public static Vector2 Direction(Vector2 world) =>
            new Vector2(HalfWidth * (world.x - world.y), HalfHeight * (world.x + world.y));

        public static Vector2 ToScreen(Vector2 world) => ScreenOrigin + Direction(world - WorldOrigin);

        public static Vector2 ToWorld(Vector2 screen)
        {
            Vector2 delta = screen - ScreenOrigin;
            return WorldOrigin + new Vector2((delta.x / HalfWidth + delta.y / HalfHeight) * 0.5f,
                (delta.y / HalfHeight - delta.x / HalfWidth) * 0.5f);
        }

        public static Vector2 TileToScreen(Vector2 tile) =>
            ToScreen(CourtyardGrid.Origin + tile * CourtyardGrid.CellSize);

        public static Vector2 ScreenToTile(Vector2 screen) =>
            (ToWorld(screen) - CourtyardGrid.Origin) / CourtyardGrid.CellSize;

        public static Matrix4x4 GroundMatrix
        {
            get
            {
                Matrix4x4 m = Matrix4x4.identity;
                m.m00 = HalfWidth; m.m01 = -HalfWidth;
                m.m10 = HalfHeight; m.m11 = HalfHeight;
                Vector2 offset = ScreenOrigin - Direction(WorldOrigin);
                m.m03 = offset.x; m.m13 = offset.y;
                return m;
            }
        }

        // Nonoverlapping projected tap cells around the existing 21 footprint centers.
        // Choosing a blocked point is allowed so the normal clearance explanation remains available.
        public static bool TryPickAnchor(Vector2 screen, CourtyardGrid.Building building, out int anchor)
        {
            Vector2 tile = ScreenToTile(screen);
            int x = Mathf.FloorToInt(tile.x - 0.5f), y = Mathf.FloorToInt(tile.y - 0.5f);
            anchor = -1;
            if (x < 0 || x >= CourtyardGrid.Columns || y < 0 || y >= CourtyardGrid.Rows) return false;
            int candidate = CourtyardGrid.Anchor(x, y);
            if (!CourtyardGrid.Fits(candidate, building)) return false;
            anchor = candidate;
            return true;
        }
    }
}
