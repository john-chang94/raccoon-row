using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        // Presentation only: the model remains the authority for occupied ground and routes.
        // Patches are small, cached, hard-edged flat fills in the same projected ground plane.
        private sealed class GroundPatch
        {
            public Rect World, Screen;
            public Texture2D Texture;
        }
        private readonly GroundPatch[] buildingShadows = new GroundPatch[3];
        private GroundPatch selectedGround;

        private Rect SelectedGroundFootprint()
        {
            switch (selectedBuilding)
            {
                case BuildingSelection.Nest: return CourtyardNavigation.Nest;
                case BuildingSelection.Stash:
                    return Model.StashPlot < 0 ? new Rect() : CourtyardGrid.WorldFootprint(Model.StashPlot, CourtyardGrid.Building.Stash);
                case BuildingSelection.Sort:
                    return Model.SortPlot < 0 ? new Rect() : CourtyardGrid.WorldFootprint(Model.SortPlot, CourtyardGrid.Building.Sort);
                default: return new Rect();
            }
        }

        private static GroundPatch MakeGroundPatch(Rect world, bool selection)
        {
            Vector2 a = CourtyardProjection.ToScreen(world.min);
            Vector2 b = CourtyardProjection.ToScreen(world.max);
            Vector2 c = CourtyardProjection.ToScreen(new Vector2(world.xMax, world.yMin));
            Vector2 d = CourtyardProjection.ToScreen(new Vector2(world.xMin, world.yMax));
            var screen = Rect.MinMaxRect(Mathf.Floor(d.x) - 1, Mathf.Floor(a.y) - 1,
                Mathf.Ceil(c.x) + 1, Mathf.Ceil(b.y) + 1);
            int width = Mathf.CeilToInt(screen.width * 2), height = Mathf.CeilToInt(screen.height * 2);
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    Vector2 p = CourtyardProjection.ToWorld(screen.min + new Vector2((x + .5f) / 2, (y + .5f) / 2));
                    if (!world.Contains(p)) continue;
                    if (selection)
                    {
                        Vector2 tile = (p - CourtyardGrid.Origin) / CourtyardGrid.CellSize;
                        float edge = Mathf.Min(Mathf.Min(p.x - world.xMin, world.xMax - p.x), Mathf.Min(p.y - world.yMin, world.yMax - p.y));
                        bool line = edge < 1.2f || Mathf.Repeat(tile.x, 1f) < .035f || Mathf.Repeat(tile.y, 1f) < .035f;
                        // Cream denotes selection, never green/red placement validity.
                        pixels[(height - 1 - y) * width + x] = new Color32(255, 248, 219, line ? (byte)195 : (byte)73);
                    }
                    else
                    {
                        // A short rounded contact patch: one uniform color, no blur/falloff.
                        const float radius = 6f;
                        Vector2 nearest = new Vector2(Mathf.Clamp(p.x, world.xMin + radius, world.xMax - radius),
                            Mathf.Clamp(p.y, world.yMin + radius, world.yMax - radius));
                        if ((p - nearest).sqrMagnitude <= radius * radius)
                            pixels[(height - 1 - y) * width + x] = new Color32(105, 78, 46, 48);
                    }
                }
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
                { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            texture.SetPixels32(pixels);
            texture.Apply(false);
            return new GroundPatch { World = world, Screen = screen, Texture = texture };
        }

        private static void ReleaseGroundPatch(ref GroundPatch patch)
        {
            if (patch != null && patch.Texture != null) Destroy(patch.Texture);
            patch = null;
        }

        private static void DrawGroundPatch(ref GroundPatch patch, Rect world, bool selection)
        {
            if (patch == null || patch.World != world)
            {
                ReleaseGroundPatch(ref patch);
                patch = MakeGroundPatch(world, selection);
            }
            GUI.DrawTexture(patch.Screen, patch.Texture);
        }

        private void DrawBuildingShadows()
        {
            for (int i = 0; i < buildingShadows.Length; i++)
            {
                int anchor = i == 1 ? Model.StashPlot : Model.SortPlot;
                if (i > 0 && anchor < 0) continue;
                Rect occupied = i == 0 ? CourtyardNavigation.Nest : CourtyardGrid.WorldFootprint(anchor,
                    i == 1 ? CourtyardGrid.Building.Stash : CourtyardGrid.Building.Sort);
                // Inset the patch to stay close to the illustrated base. A two-unit ground offset
                // leaves a small contact edge visible without implying more occupied space.
                Rect contact = Rect.MinMaxRect(occupied.xMin + 3, occupied.yMin + 3,
                    occupied.xMax - 3, occupied.yMax - 3);
                contact.position += new Vector2(2, 2);
                DrawGroundPatch(ref buildingShadows[i], contact, false);
            }
        }

        private void DisposeGroundPresentation()
        {
            ReleaseGroundPatch(ref selectedGround);
            for (int i = 0; i < buildingShadows.Length; i++) ReleaseGroundPatch(ref buildingShadows[i]);
        }
    }
}
