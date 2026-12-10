using System.Collections.Generic;
using UnityEngine;

namespace DumpsterDynasty
{
    /// <summary>Stable saved anchors over the courtyard's registered ground plane.</summary>
    public static class CourtyardGrid
    {
        public enum Building { Stash, Sort }
        public enum CellUse { Buildable, WalkOnly, Blocked }
        public const int CellSize = 32, MinColumn = -2, MinRow = -1, Columns = 20, Rows = 17;
        public const int AnchorCount = Columns * Rows;
        public const int ClearanceCells = 1, LegacyPlotCount = 3;
        public const float ApproachLaneY = 425f;
        public static readonly Vector2 Origin = new Vector2(52f, 274f);
        private static readonly Vector2Int[] coordinates = CreateCoordinates();
        private static readonly Dictionary<Vector2Int, int> anchors = CreateAnchors();

        private static Vector2Int[] CreateCoordinates()
        {
            var result = new List<Vector2Int>(AnchorCount);
            // Never renumber the original 8x4 IDs, or the later two-column extension.
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < 8; x++) result.Add(new Vector2Int(x, y));
            for (int y = 0; y < 4; y++)
                for (int x = 8; x < 10; x++) result.Add(new Vector2Int(x, y));
            for (int y = MinRow; y < MinRow + Rows; y++)
                for (int x = MinColumn; x < MinColumn + Columns; x++)
                    if (x < 0 || x >= 10 || y < 0 || y >= 4) result.Add(new Vector2Int(x, y));
            return result.ToArray();
        }

        private static Dictionary<Vector2Int, int> CreateAnchors()
        {
            var result = new Dictionary<Vector2Int, int>();
            for (int i = 0; i < coordinates.Length; i++) result.Add(coordinates[i], i);
            return result;
        }

        public static int Anchor(int column, int row) =>
            anchors.TryGetValue(new Vector2Int(column, row), out int id) ? id : -1;
        public static int FromLegacyPlot(int index) => index < 0 ? -1 : Anchor(index * 3, 1);
        public static Vector2Int Coordinate(int anchor) => coordinates[anchor];
        public static Vector2Int Footprint(Building building) => new Vector2Int(2, 2);
        public static RectInt Cells(int anchor, Building building) => new RectInt(Coordinate(anchor), Footprint(building));
        public static Rect WorldFootprint(int anchor, Building building) => WorldFootprint(Coordinate(anchor), building);
        public static Rect WorldFootprint(Vector2Int cell, Building building) =>
            new Rect(Origin + (Vector2)cell * CellSize, (Vector2)Footprint(building) * CellSize);

        public static bool Fits(int anchor, Building building) => anchor >= 0 && anchor < AnchorCount &&
            CourtyardNavigation.Buildable(WorldFootprint(anchor, building));

        public static bool HasClearance(int anchor, Building building, int other, Building otherBuilding)
        {
            if (other < 0) return true;
            RectInt a = Cells(anchor, building), b = Cells(other, otherBuilding);
            return a.xMax + ClearanceCells <= b.xMin || b.xMax + ClearanceCells <= a.xMin ||
                a.yMax + ClearanceCells <= b.yMin || b.yMax + ClearanceCells <= a.yMin;
        }

        public static CellUse Use(Rect cell, int stash, int sort)
        {
            if (!CourtyardNavigation.OnGround(cell.center) || cell.Overlaps(CourtyardNavigation.Nest)) return CellUse.Blocked;
            foreach (Rect scenery in CourtyardNavigation.Scenery)
                if (cell.Overlaps(scenery)) return CellUse.Blocked;
            foreach (int plot in new[] { stash, sort })
            {
                if (plot < 0) continue;
                Rect occupied = WorldFootprint(plot, Building.Stash);
                if (cell.Overlaps(occupied)) return CellUse.Blocked;
                if (cell.Overlaps(Expand(occupied, CellSize))) return CellUse.WalkOnly;
            }
            return CourtyardNavigation.Buildable(cell) ? CellUse.Buildable : CellUse.WalkOnly;
        }

        public static Rect Expand(Rect rect, float margin) => Rect.MinMaxRect(rect.xMin - margin,
            rect.yMin - margin, rect.xMax + margin, rect.yMax + margin);
    }
}
