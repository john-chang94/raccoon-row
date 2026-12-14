using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        // Row 0: original armless bodies; row 1: original legacy neck/head foreground;
        // rows 2/3: four whole-arm silhouettes, already authored for each body facing.
        // Same (200,388) source pivot and .135 body scale. No pose interpolation/rig.
        public static Rect SortContactUv(int column, int row, bool mirror = false) =>
            new Rect((column + (mirror ? 1 : 0)) / 4f, (3 - row) / 4f, mirror ? -.25f : .25f, .25f);

        public static int SortContactPose(float age, int sorted)
        {
            int phase = SortingPoseFrame(age);
            if (phase == 0 || phase == 7) return 0;
            if (phase == 3 || phase == 4) return 2;
            bool source = phase <= 2;
            return source == ((sorted & 1) == 0) ? 1 : 3;
        }

        public static Vector2 SortContactPoint(int pose) => pose == 1 ? new Vector2(4, 0) :
            pose == 2 ? new Vector2(6, -2.2f) : new Vector2(8, -1);

        public static Vector2 SortShoulderOffset(bool mirror) =>
            (new Vector2(mirror ? 118 : 154, mirror ? 215 : 218) - new Vector2(200, 388)) * .135f;
        public static Vector2 SortRestPawOffset(bool mirror) =>
            (new Vector2(mirror ? 90 : 144, mirror ? 294 : 300) - new Vector2(200, 388)) * .135f;

        private void DrawSortContact(CourtyardModel.Raccoon resident, int slot)
        {
            Vector2 stance = CourtyardProjection.ToScreen(resident.Position);
            bool mirror = Model.SortFlipped;
            float scale = CourtyardProjection.ActorScale;
            var host = new Rect(stance.x - 27 * scale, stance.y - 52.38f * scale, 54 * scale, 54 * scale);
            if (sortContacts == null)
            {
                DrawResidentFigure(stance, ResidentFigureCell(slot), mirror, slot, "idle");
                return;
            }
            int pose = SortContactPose(resident.ActivityAge, Model.ItemsSorted);
            Rect arms = SortContactUv(pose, mirror ? 3 : 2);
            if (Model.UsesSharedBody(slot))
                attachments.DrawSortOutfit(host, Model.OutfitAt(slot), mirror, sortContacts, SortContactUv(3, 0, mirror), arms);
            else
            {
                GUI.DrawTextureWithTexCoords(host, sortContacts, SortContactUv(slot, 0, mirror));
                GUI.DrawTextureWithTexCoords(host, sortContacts, arms);
                attachments.Draw(host, sortContacts, SortContactUv(slot, 1, mirror), ClipFor(slot), "sort0", mirror);
            }
            var center = CourtyardModel.PlotCenter(Model.SortPlot);
            EvaluateProjectedSortingPose(center, Model.ItemsSorted, resident.ActivityAge, out var washer, out bool held, mirror);
            if (held) DrawFurnishing(Washer, CenteredArt(washer, 9, 6));
        }
    }
}
