using System.Collections.Generic;
using UnityEngine;

namespace DumpsterDynasty
{
    // Geometry is in unprojected foot coordinates. Visibility edges may touch the
    // clearance boundary. Their interiors must never enter an inflated solid.
    public sealed class CourtyardNavigation
    {
        public static readonly Vector2 GateMouth = new Vector2(180, 265);
        public static readonly Vector2 GateExit = new Vector2(180, 230);
        // Fence interior, clipped to the visible courtyard above the placement tray.
        public static readonly Rect Ground = Rect.MinMaxRect(17, 265, 660, 800);
        public static readonly Rect[] Scenery =
        {
            // Footprints registered to the approved foreground shrub groups.
            Rect.MinMaxRect(145, 645, 210, 710), Rect.MinMaxRect(440, 300, 505, 365)
        };
        public static readonly Rect[] WalkOnly =
        {
            Rect.MinMaxRect(138, 256, 222, 274), // gate sill and leaf clearance
            Rect.MinMaxRect(70, 402, 140, 445), // resident home/roaming and reload space
            Rect.MinMaxRect(213, 420, 285, 463),
            Rect.MinMaxRect(157, 417, 218, 458), // third resident / recruitment
            Rect.MinMaxRect(86, 500, 146, 527) // Nest entrance
        };

        public static bool OnGround(Vector2 point)
        {
            Vector2 screen = CourtyardProjection.ToScreen(point);
            return point.x >= Ground.xMin && point.y >= Ground.yMin &&
                point.x <= Ground.xMax && point.y <= Ground.yMax &&
                screen.x >= 4 && screen.x <= 356 && screen.y <= 500;
        }

        public static bool GroundContains(Rect rect) => OnGround(rect.min) && OnGround(rect.max) &&
            OnGround(new Vector2(rect.xMin, rect.yMax)) && OnGround(new Vector2(rect.xMax, rect.yMin));

        public static bool Buildable(Rect rect)
        {
            if (!GroundContains(rect) || rect.Overlaps(CourtyardGrid.Expand(Nest, 8))) return false;
            foreach (Rect obstacle in Scenery)
                if (rect.Overlaps(CourtyardGrid.Expand(obstacle, 8))) return false;
            foreach (Rect lane in WalkOnly) if (rect.Overlaps(lane)) return false;
            return true;
        }
        public static readonly Rect Nest = Rect.MinMaxRect(29, 450, 199, 508);
        private static readonly Vector2[] NestSpots =
        {
            new Vector2(67, 488), new Vector2(116, 467), new Vector2(170, 489)
        };
        public static Vector2 NestMat(int index) => NestSpots[index];
        public static Vector2 CookiePickup(int plot) => CourtyardGrid.WorldFootprint(plot, CourtyardGrid.Building.Stash).center + new Vector2(0, 46);
        public static Vector2 CookieSeat(int plot)
        {
            Vector2 center = CourtyardGrid.WorldFootprint(plot, CourtyardGrid.Building.Stash).center;
            // Preserve the existing contacts exactly for every legacy anchor.
            if (plot < 40)
                return new Vector2(center.x + (center.x > 210 ? -36 : 36), Mathf.Clamp(center.y + 77, 414f, 444f));
            Vector2 side = center + new Vector2(center.x > 300 ? -60 : 60, 20);
            return OnGround(side) ? side : center - new Vector2(side.x - center.x, -20);
        }

        public static Vector2 SortApproach(int plot) =>
            // Stand beside the projected bench, beyond its right footprint edge.
            CourtyardGrid.WorldFootprint(plot, CourtyardGrid.Building.Sort).center + new Vector2(37, 4);

        public static readonly Vector2 NestEntranceLeft = new Vector2(94, 506);
        public static readonly Vector2 NestEntranceRight = new Vector2(138, 506);
        private const float Clearance = 4f;
        private const float Epsilon = .0001f;
        private readonly List<Rect> solids = new List<Rect>();
        private readonly List<Vector2> corners = new List<Vector2>();
        private readonly float[,] distances;
        private readonly float[] goalCosts;
        private readonly bool[] reachesGate;

        private readonly int stashPlot, sortPlot, nook;
        private readonly CourtyardNavigation[] nookRoutes = new CourtyardNavigation[3];

        // The outdoor graph treats the complete drawn Nest as a solid. A resident's
        // private nook graph opens only their bedding and the authored front entrance.
        public CourtyardNavigation ForNook(int slot) => nook >= 0 ? this :
            nookRoutes[slot] ?? (nookRoutes[slot] = new CourtyardNavigation(stashPlot, sortPlot, slot));
        public CourtyardNavigation ForResident(int slot, Vector2 start, Vector2 goal) =>
            CourtyardGrid.Expand(Nest, Clearance + .01f).Contains(start) ||
            CourtyardGrid.Expand(Nest, Clearance + .01f).Contains(goal) ? ForNook(slot) : this;
        private static int NearestNook(Vector2 point)
        {
            int slot = 0;
            for (int i = 1; i < NestSpots.Length; i++)
                if ((point - NestSpots[i]).sqrMagnitude < (point - NestSpots[slot]).sqrMagnitude) slot = i;
            return slot;
        }
        // Nook-only bedding must stay inside the same outer solid used by the
        // outdoor graph. Otherwise its clearance can block an outdoor corner when
        // a resident switches route graphs at the Nest edge (e.g. x=203.0099).
        public static Rect Bedding(int slot)
        {
            Vector2 mat = NestMat(slot);
            return Rect.MinMaxRect(Mathf.Max(Nest.xMin, mat.x - 30), Mathf.Max(Nest.yMin, mat.y - 14),
                Mathf.Min(Nest.xMax, mat.x + 30), Mathf.Min(Nest.yMax, mat.y + 14));
        }

        public CourtyardNavigation(int stash, int sort) : this(stash, sort, -1) { }
        private CourtyardNavigation(int stash, int sort, int allowedNook)
        {
            stashPlot = stash; sortPlot = sort; nook = allowedNook;
            if (nook < 0) AddSolid(Nest);
            else
            {
                for (int slot = 0; slot < 3; slot++) if (slot != nook) AddSolid(Bedding(slot));
            // Rear board, two end boards, and the low front lip with its mat entrance.
            AddSolid(Rect.MinMaxRect(Nest.xMin, Nest.yMin, Nest.xMax, 454));
            AddSolid(Rect.MinMaxRect(Nest.xMin, 454, 33, Nest.yMax));
            AddSolid(Rect.MinMaxRect(195, 454, Nest.xMax, Nest.yMax));
            AddSolid(Rect.MinMaxRect(33, 504, NestEntranceLeft.x, Nest.yMax));
            AddSolid(Rect.MinMaxRect(NestEntranceRight.x, 504, 195, Nest.yMax));
            }
            foreach (Rect scenery in Scenery) AddSolid(scenery);
            if (stash >= 0) AddSolid(CourtyardGrid.WorldFootprint(stash, CourtyardGrid.Building.Stash));
            if (sort >= 0) AddSolid(CourtyardGrid.WorldFootprint(sort, CourtyardGrid.Building.Sort));
            foreach (Rect rect in solids)
            {
                AddCorner(rect.min);
                AddCorner(rect.max);
                AddCorner(new Vector2(rect.xMin, rect.yMax));
                AddCorner(new Vector2(rect.xMax, rect.yMin));
            }

            // With polygonal obstacles the shortest Euclidean route turns only at
            // visible corners. Precompute corner-to-corner distances per layout.
            int n = corners.Count;
            distances = new float[n,n];
            goalCosts = new float[n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    distances[i,j] = Clear(corners[i], corners[j])
                        ? Vector2.Distance(corners[i], corners[j]) : float.PositiveInfinity;
            for (int k = 0; k < n; k++)
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        distances[i,j] = Mathf.Min(distances[i,j], distances[i,k] + distances[k,j]);
            reachesGate = new bool[n];
            for (int j = 0; j < n; j++)
                if (Clear(corners[j], GateMouth))
                    for (int i = 0; i < n; i++)
                        reachesGate[i] |= !float.IsInfinity(distances[i,j]);
        }

        private void AddSolid(Rect rect) => solids.Add(Rect.MinMaxRect(rect.xMin - Clearance,
            rect.yMin - Clearance, rect.xMax + Clearance, rect.yMax + Clearance));

        private void AddCorner(Vector2 point)
        {
            if (Walkable(point) && !corners.Contains(point)) corners.Add(point);
        }

        public bool Walkable(Vector2 p)
        {
            if (nook < 0 && Nest.Contains(p)) return ForNook(NearestNook(p)).Walkable(p);
            if (!OnGround(p)) return false;
            foreach (Rect r in solids)
                if (p.x > r.xMin + Epsilon && p.x < r.xMax - Epsilon &&
                    p.y > r.yMin + Epsilon && p.y < r.yMax - Epsilon) return false;
            return true;
        }

        public bool OpenFloor(Vector2 p) => Walkable(p) && !Nest.Contains(p);

        private static bool ClipAxis(float start, float delta, float min, float max, ref float enter, ref float exit)
        {
            if (Mathf.Abs(delta) < Epsilon) return start > min && start < max;
            float a = (min - start) / delta, b = (max - start) / delta;
            enter = Mathf.Max(enter, Mathf.Min(a,b));
            exit = Mathf.Min(exit, Mathf.Max(a,b));
            return enter < exit;
        }

        public bool Clear(Vector2 a, Vector2 b)
        {
            if (nook < 0 && (Nest.Contains(a) || Nest.Contains(b)))
            {
                // A geometry-only caller has no resident identity. Accept a segment if
                // an intended nook permits it; live movement always uses ForResident.
                for (int slot = 0; slot < 3; slot++) if (ForNook(slot).Clear(a, b)) return true;
                return false;
            }
            if (!Walkable(a) || !Walkable(b)) return false;
            foreach (Rect r in solids)
            {
                float enter = 0f, exit = 1f;
                if (ClipAxis(a.x, b.x-a.x, r.xMin+Epsilon, r.xMax-Epsilon, ref enter, ref exit) &&
                    ClipAxis(a.y, b.y-a.y, r.yMin+Epsilon, r.yMax-Epsilon, ref enter, ref exit)) return false;
            }
            return true;
        }

        public bool Accessible(Vector2 point)
        {
            if (nook < 0 && Nest.Contains(point)) return ForNook(NearestNook(point)).Accessible(point);
            if (Clear(point, GateMouth)) return true;
            if (!Walkable(point)) return false;
            for (int i = 0; i < corners.Count; i++)
                if (reachesGate[i] && Clear(point, corners[i])) return true;
            return false;
        }

        public float Route(Vector2 start, Vector2 goal, out Vector2 next)
        {
            if (nook < 0 && (Nest.Contains(start) || Nest.Contains(goal)))
                return ForNook(NearestNook(Nest.Contains(goal) ? goal : start)).Route(start, goal, out next);
            next = goal;
            if (Clear(start, goal)) return Vector2.Distance(start, goal);
            next = start;
            if (!Walkable(start) || !Walkable(goal)) return float.PositiveInfinity;
            for (int j = 0; j < corners.Count; j++)
                goalCosts[j] = Clear(corners[j], goal) ? Vector2.Distance(corners[j],goal) : float.PositiveInfinity;
            float best = float.PositiveInfinity;
            for (int i = 0; i < corners.Count; i++)
            {
                float first = Vector2.Distance(start, corners[i]);
                if (first < Epsilon || !Clear(start,corners[i])) continue;
                for (int j = 0; j < corners.Count; j++)
                {
                    float length = first + distances[i,j] + goalCosts[j];
                    if (length >= best) continue;
                    best = length;
                    next = corners[i];
                }
            }
            return best;
        }
    }
}
