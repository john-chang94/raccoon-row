using System;
using System.IO;
using System.Xml.Linq;
using UnityEditor;
using UnityEngine;

namespace DumpsterDynasty.Editor
{
    public static class IllustratedArtSmoke
    {
        private static void Require(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        public static void Run()
        {
            if (!Application.isBatchMode) throw new InvalidOperationException("Use the isolated test project.");
            try
            {
                foreach (string name in new[] { "ProjectedFurnishings", "ProjectedScenery", "UiSurfaces", "UiIcons", "FlatGateAtlas", "UiWordmark",
                    "ResidentPortraitGreen", "ResidentPortraitOrange", "ResidentPortraitPip",
                    "ResidentPoses", "GreenResidentGestures", "OrangeResidentGestures", "PipResidentGestures", "SortingLimbs", "NestOccluders" })
                {
                    var document = XDocument.Load("Docs/Art/" + name + ".svg");
                    foreach (var element in document.Descendants())
                    {
                        string kind = element.Name.LocalName;
                        Require(kind != "linearGradient" && kind != "radialGradient" && kind != "filter" && kind != "image",
                            name + " contains a gradient, raster embed or visual filter.");
                    }
                }
                CheckTexture("RaccoonRowProjectedFurnishings", 2048, 1536);
                CheckTexture("RaccoonRowProjectedScenery", 1280, 2048);
                CheckTexture("RaccoonRowUiSurfaces", 1024, 512);
                CheckTexture("RaccoonRowUiIcons", 512, 256);
                CheckTexture("RaccoonRowFlatGate", 512, 512, TextureWrapMode.Repeat, TextureImporterNPOTScale.ToNearest, true);
                CheckTexture("RaccoonRowUiWordmark", 640, 112);
                CheckTexture("RaccoonRowResidentPoses", 1024, 2048, TextureWrapMode.Clamp, TextureImporterNPOTScale.ToNearest);
                CheckTexture("RaccoonRowResidentInteraction", 1024, 768, TextureWrapMode.Clamp, TextureImporterNPOTScale.ToNearest);
                CheckTexture("RaccoonRowOrangeInteraction", 1024, 768, TextureWrapMode.Clamp, TextureImporterNPOTScale.ToNearest);
                CheckTexture("RaccoonRowPipInteraction", 1024, 768, TextureWrapMode.Clamp, TextureImporterNPOTScale.ToNearest);
                CheckTexture("RaccoonRowSortingLimbs", 512, 256);
                CheckTexture("RaccoonRowNestOccluders", 2048, 512);
                var icons = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                Require(icons.LoadImage(File.ReadAllBytes("Assets/DumpsterDynasty/Resources/RaccoonRowUiIcons.png")), "Cannot decode UI atlas.");
                var pixels = icons.GetPixels32();
                for (int cell = 0; cell < 8; cell++)
                {
                    int visible = 0;
                    for (int y = 0; y < 128; y++)
                        for (int x = 0; x < 128; x++)
                            if (pixels[(255 - cell / 4 * 128 - y) * 512 + cell % 4 * 128 + x].a > 127) visible++;
                    Require(cell == 7 ? visible == 0 : visible > 200, "Missing or spilled UI icon cell " + cell);
                }
                UnityEngine.Object.DestroyImmediate(icons);
                Debug.Log("RR_ILLUSTRATED_ART_PASS solid SVG sources, exact registered export dimensions, preserved per-atlas sRGB/wrap/mipmap/NPOT imports, seven occupied icon cells and empty padding");
                CourtyardSmoke.Run();
            }
            catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }

        private static void CheckTexture(string name, int width, int height,
            TextureWrapMode wrap = TextureWrapMode.Clamp, TextureImporterNPOTScale npot = TextureImporterNPOTScale.None, bool mipmaps = false)
        {
            string path = "Assets/DumpsterDynasty/Resources/" + name + ".png";
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            Require(texture != null, "Texture missing: " + name);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.GetSourceTextureWidthAndHeight(out int sourceWidth, out int sourceHeight);
            Require(sourceWidth == width && sourceHeight == height, "Export registration changed: " + name);
            // Legacy atlases retain their original import contract, including NPOT resampling.
            // Cell UVs are normalized; the source sheet dimensions remain the authoring authority.
            Require(importer.sRGBTexture && importer.mipmapEnabled == mipmaps && importer.wrapModeU == wrap &&
                importer.wrapModeV == wrap && importer.npotScale == npot,
                "Unexpected texture import: " + name);
        }
    }
}
