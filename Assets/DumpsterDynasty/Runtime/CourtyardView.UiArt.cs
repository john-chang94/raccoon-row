using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        private Texture2D uiSurfaces, uiIcons, uiWordmark;
        private string scrapAmount = "", foodAmount = "";

        private void LoadUiArt()
        {
            uiSurfaces = Resources.Load<Texture2D>("RaccoonRowUiSurfaces");
            uiIcons = Resources.Load<Texture2D>("RaccoonRowUiIcons");
            uiWordmark = Resources.Load<Texture2D>("RaccoonRowUiWordmark");
        }

        private void DrawPanel(Rect rect) => DrawUiSurface(rect, 0);

        // Nine-slice the authored corners so compact cards and wide buttons keep the same
        // outline weight. Presentation never modifies the original input rectangles.
        private void DrawUiSurface(Rect rect, int cell)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (uiSurfaces == null) { Box(rect.x, rect.y, rect.width, rect.height, Cream); return; }
            const float sourceBorder = 14f;
            float border = Mathf.Min(9f, Mathf.Min(rect.width, rect.height) * .5f);
            for (int row = 0; row < 3; row++)
                for (int column = 0; column < 3; column++)
                {
                    float sx = column == 0 ? 0 : column == 1 ? sourceBorder : 64 - sourceBorder;
                    float sy = row == 0 ? 0 : row == 1 ? sourceBorder : 64 - sourceBorder;
                    float sw = column == 1 ? 64 - 2 * sourceBorder : sourceBorder;
                    float sh = row == 1 ? 64 - 2 * sourceBorder : sourceBorder;
                    float x = column == 0 ? rect.x : column == 1 ? rect.x + border : rect.xMax - border;
                    float y = row == 0 ? rect.y : row == 1 ? rect.y + border : rect.yMax - border;
                    float w = column == 1 ? rect.width - 2 * border : border;
                    float h = row == 1 ? rect.height - 2 * border : border;
                    Rect uv = new Rect((cell % 4 * 64 + sx) / 256f,
                        1 - (cell / 4 * 64 + sy + sh) / 128f, sw / 256f, sh / 128f);
                    GUI.DrawTextureWithTexCoords(new Rect(x, y, w, h), uiSurfaces, uv);
                }
        }

        private void DrawUiIcon(int cell, Rect rect)
        {
            if (uiIcons == null || Event.current.type != EventType.Repaint) return;
            GUI.DrawTextureWithTexCoords(rect, uiIcons,
                new Rect(cell % 4 / 4f, 1 - (cell / 4 + 1) / 2f, .25f, .5f));
        }
    }
}
