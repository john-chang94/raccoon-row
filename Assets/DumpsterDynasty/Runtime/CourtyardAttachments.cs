using System;
using System.Collections.Generic;
using UnityEngine;

namespace DumpsterDynasty
{
    // Art-space transforms use the unmirrored host cell, including its transparent padding.
    public sealed class CourtyardAttachments
    {
        [Serializable] private sealed class Catalog { public int version; public Mount[] mounts; public Part[] parts; public string[] outfitPoses; public OutfitLayer[] outfitLayers; }
        [Serializable] private sealed class OutfitLayer { public string texture, wearable; }
        [Serializable] private sealed class Mount { public string id; public Pose[] poses; }
        [Serializable] private sealed class Pose { public string pose; public float x, y, angle; public bool hidden; }
        [Serializable] private sealed class Part
        {
            public string id, mount, texture;
            public float width, offsetX, offsetY, rotation;
            public bool inFront, mirror;
        }

        public const string Clip = "sage-leaf-clip", Plaque = "sage-leaf-plaque";
        public static readonly string[] Walk = { "walk0", "walk1", "walk2", "walk3" };
        public static readonly string[] Sort = { "sort0", "sort1", "sort2" };
        public static readonly string[] Gesture =
            { "tap0", "tap1", "tap2", "held0", "held1", "held2", "held3", "drop0", "drop1", "drop2" };

        public struct Placement
        {
            public Rect rect;
            public float angle;
            public bool flip, inFront;
            public Texture2D texture;
        }

        private OutfitLayer[] outfitLayers;
        private readonly Dictionary<string, int> outfitFrames = new();
        private readonly Dictionary<string, Dictionary<string, Pose>> mounts = new();
        private readonly Dictionary<string, Part> parts = new();
        private readonly Dictionary<string, Texture2D> textures = new();

        public static CourtyardAttachments Load()
        {
            var layers = new CourtyardAttachments();
            var file = Resources.Load<TextAsset>("CourtyardAttachments");
            var data = file == null ? null : JsonUtility.FromJson<Catalog>(file.text);
            if (data == null || data.version != 1) return layers;
            foreach (var mount in data.mounts)
            {
                var poses = new Dictionary<string, Pose>();
                foreach (var pose in mount.poses) poses.Add(pose.pose, pose);
                layers.mounts.Add(mount.id, poses);
            }
            foreach (var part in data.parts)
            {
                layers.parts.Add(part.id, part);
                if (!layers.textures.ContainsKey(part.texture))
                    layers.textures.Add(part.texture, Resources.Load<Texture2D>(part.texture));
            }
            if (data.outfitPoses != null && data.outfitLayers != null)
            {
                layers.outfitLayers = data.outfitLayers;
                for (int i = 0; i < data.outfitPoses.Length; i++) layers.outfitFrames.Add(data.outfitPoses[i], i);
                foreach (var layer in data.outfitLayers)
                    layers.textures[layer.texture] = Resources.Load<Texture2D>(layer.texture);
            }
            return layers;
        }

        public bool TryPlace(string id, string pose, Rect host, bool left, out Placement placement)
        {
            placement = default;
            if (id == null || pose == null || !parts.TryGetValue(id, out var part) ||
                !mounts.TryGetValue(part.mount, out var anchors) || !anchors.TryGetValue(pose, out var a) ||
                a.hidden || textures[part.texture] == null) return false;
            var texture = textures[part.texture];
            float x = a.x + part.offsetX, y = a.y + part.offsetY;
            float width = host.width * part.width, height = width * texture.height / texture.width;
            var center = host.position + new Vector2(left ? 1f - x : x, y) * host.size;
            placement = new Placement {
                rect = new Rect(center.x - width / 2, center.y - height / 2, width, height),
                angle = (left ? -1 : 1) * (a.angle + part.rotation),
                flip = left && part.mirror, inFront = part.inFront, texture = texture
            };
            return true;
        }

        public void Draw(Rect host, Texture2D body, Rect uv, string id, string pose, bool left)
        {
            bool visible = TryPlace(id, pose, host, left, out var part);
            if (visible && !part.inFront) DrawPart(part);
            GUI.DrawTextureWithTexCoords(host, body, uv);
            if (visible && part.inFront) DrawPart(part);
        }

        // Pose-aligned layers extend the same attachment catalog. A wearable may include
        // several disconnected shapes (backpack and front straps), removed as one ID.
        public bool HasOutfitPose(string pose) => outfitFrames.ContainsKey(pose) && outfitLayers != null &&
            Array.TrueForAll(outfitLayers, layer => textures[layer.texture] != null);

        public void DrawOutfit(Rect host, ResidentOutfit outfit, string pose, bool left, bool portrait = false)
        {
            if (!HasOutfitPose(pose)) return;
            int frame = outfitFrames[pose];
            float cropX = portrait ? .1125f : 0, cropY = 0, crop = portrait ? .775f : 1;
            float x = (frame % 4 + cropX) / 4f, y = 1 - (frame / 4 + cropY + crop) / 5f;
            var uv = new Rect(left ? x + crop / 4f : x, y, (left ? -1 : 1) * crop / 4f, crop / 5f);
            foreach (var layer in outfitLayers)
                if (string.IsNullOrEmpty(layer.wearable) || layer.wearable == outfit.neck || layer.wearable == outfit.backpack)
                    GUI.DrawTextureWithTexCoords(host, textures[layer.texture], uv);
        }

        // Sort-specific body/arms keep wearables in their original ordered layers. The
        // old pose atlases remain untouched for approved gestures, keepsake and greeting.
        public void DrawSortOutfit(Rect host, ResidentOutfit outfit, bool left, Texture2D contacts,
            Rect bodyUv, Rect armUv)
        {
            if (!HasOutfitPose("sort0")) return;
            int frame = outfitFrames["sort0"];
            float x = (frame % 4) / 4f, y = 1 - (frame / 4 + 1) / 5f;
            var uv = new Rect(left ? x + .25f : x, y, left ? -.25f : .25f, .2f);
            foreach (var layer in outfitLayers)
            {
                if (!string.IsNullOrEmpty(layer.wearable) && layer.wearable != outfit.neck && layer.wearable != outfit.backpack) continue;
                if (layer.texture == "RaccoonRowSharedBody") GUI.DrawTextureWithTexCoords(host, contacts, bodyUv);
                else if (layer.texture == "RaccoonRowSharedArms") GUI.DrawTextureWithTexCoords(host, contacts, armUv);
                else GUI.DrawTextureWithTexCoords(host, textures[layer.texture], uv);
            }
        }

        private static void DrawPart(Placement part)
        {
            var previous = GUI.matrix;
            try
            {
                if (part.angle != 0)
                {
                    Vector3 pivot = part.rect.center;
                    GUI.matrix = previous * Matrix4x4.TRS(pivot, Quaternion.Euler(0, 0, part.angle), Vector3.one)
                        * Matrix4x4.Translate(-pivot);
                }
                GUI.DrawTextureWithTexCoords(part.rect, part.texture,
                    part.flip ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1));
            }
            finally { GUI.matrix = previous; }
        }
    }
}
