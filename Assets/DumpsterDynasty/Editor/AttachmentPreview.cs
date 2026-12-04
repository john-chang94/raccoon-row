using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DumpsterDynasty.Editor
{
    public sealed class AttachmentPreview : EditorWindow
    {
        private static readonly string[] Poses = new[] { "idle" }.Concat(CourtyardAttachments.Walk)
            .Concat(new[] { "eat", "rest" }).Concat(CourtyardAttachments.Sort)
            .Concat(CourtyardAttachments.Gesture).Concat(new[] { "stash" }).ToArray();
        private int index;
        private bool left;
        private string clip = CourtyardAttachments.Clip, plaque = CourtyardAttachments.Plaque;
        private CourtyardAttachments layers;
        private Texture2D residents, gestures, furniture;

        [MenuItem("Window/Raccoon Row/Attachment Preview")]
        private static void Open() => GetWindow<AttachmentPreview>("Attachment Preview");

        private void OnEnable()
        {
            layers = CourtyardAttachments.Load();
            residents = Resources.Load<Texture2D>("RaccoonRowResidentPoses");
            gestures = Resources.Load<Texture2D>("RaccoonRowResidentInteraction");
            furniture = Resources.Load<Texture2D>("RaccoonRowProjectedFurnishings");
        }

        private void OnGUI()
        {
            index = EditorGUILayout.Popup("Pose", index, Poses);
            string pose = Poses[index];
            bool stash = pose == "stash";
            using (new EditorGUI.DisabledScope(stash)) left = EditorGUILayout.Toggle("Face left", left);
            if (stash) plaque = EditorGUILayout.TextField("Ornament ID", plaque);
            else clip = EditorGUILayout.TextField("Accessory ID", clip);
            bool flip = !stash && left;
            Texture2D sheet = residents;
            float figureSize = 54 * CourtyardProjection.ActorScale;
            var size = new Vector2(figureSize, figureSize);
            Rect cell = CourtyardView.ResidentFigureCell(0);
            var grid = new Vector2(256, 512);
            int gesture = Array.IndexOf(CourtyardAttachments.Gesture, pose);
            if (gesture >= 0)
            {
                sheet = gestures;
                grid = new Vector2(4, 3);
                cell = new Rect(gesture % 4, gesture / 4, 1, 1);
            }
            else if (stash)
            {
                sheet = furniture;
                size = new Vector2(128, 128);
                grid = new Vector2(4, 3);
                cell = new Rect(0, 0, 1, 1);
            }
            else if (pose == "rest" || pose == "eat")
            {
                bool rest = pose == "rest";
                cell = CourtyardView.ResidentPoseCell(0, rest);
                size = (rest ? new Vector2(54, 33) : new Vector2(46, 46)) * CourtyardProjection.ActorScale;
            }
            else if (pose != "idle")
            {
                int sort = Array.IndexOf(CourtyardAttachments.Sort, pose);
                cell = sort >= 0 ? CourtyardView.ResidentFigureCell(0, sort, true) :
                    CourtyardView.ResidentFigureCell(0, Array.IndexOf(CourtyardAttachments.Walk, pose));
            }
            var uv = new Rect((flip ? cell.xMax : cell.x) / grid.x, 1f - cell.yMax / grid.y,
                (flip ? -cell.width : cell.width) / grid.x, cell.height / grid.y);
            Rect area = GUILayoutUtility.GetRect(280, 162);
            if (Event.current.type != EventType.Repaint || sheet == null) return;
            for (int i = 0; i < 2; i++)
            {
                float x = area.x + area.width * (.25f + .5f * i);
                var dest = new Rect(x - size.x / 2, area.y + 134 - size.y, size.x, size.y);
                layers.Draw(dest, sheet, uv, i == 0 ? null : stash ? plaque : clip, pose, flip);
                GUI.Label(new Rect(x - 45, area.y + 137, 90, 22), i == 0 ? "Base" : "With leaf", EditorStyles.centeredGreyMiniLabel);
            }
        }
    }
}
