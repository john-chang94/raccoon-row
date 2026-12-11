using System;
using System.IO;
using System.Linq;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

public static class OutfitSmoke
{
    private static void Require(bool value, string message) { if (!value) throw new Exception(message); }
    public static void Run()
    {
        try
        {
            long ticks = DateTime.UtcNow.Ticks;
            var seed = new CourtyardModel().Capture(ticks);
            seed.trips = 2; seed.nestUpgraded = true; seed.food = 1; seed.scrap = 12;
            var yard = CourtyardModel.Restore(seed, ticks);
            Require(yard.TryRecruit(), "Recruit fixture failed");
            var starter = yard.OutfitAt(2);
            Require(starter.name == "Pip" && starter.style == CourtyardOutfits.Shared && starter.neck == CourtyardOutfits.Bandana && starter.backpack == CourtyardOutfits.Backpack, "New recruit lacks starter outfit");
            Require(yard.OutfitAt(0).style == "legacy-green" && yard.OutfitAt(1).style == "legacy-orange", "Recruit backfilled existing residents");
            Require(Enumerable.Range(0, 3).Select(i => yard.OutfitAt(i).name).Distinct().Count() == 3, "Roster names collide");
            string directory = Path.Combine(Path.GetTempPath(), "RaccoonRowOutfitSmoke-" + Guid.NewGuid().ToString("N"));
            var store = new CourtyardSaveStore(directory);
            foreach (string neck in new[] { CourtyardOutfits.Bandana, "" }) foreach (string pack in new[] { CourtyardOutfits.Backpack, "" })
            {
                int money = yard.Scrap, revision = yard.ProgressRevision;
                Require(yard.TrySetOutfit(2, CourtyardOutfits.Shared, neck, pack), "Valid outfit rejected");
                Require(yard.Scrap == money && yard.ProgressRevision >= revision, "Cosmetic charged money");
                var state = yard.Capture(ticks); Require(CourtyardSaveStore.IsValid(state), "Captured outfit invalid");
                string json = JsonUtility.ToJson(state);
                Require(json.Length < 4096, "Save exceeds reader size limit");
                store.Write(state); var loaded = store.Load(out bool backup); Require(!backup, "Used unexpected backup");
                var restored = CourtyardModel.Restore(loaded, ticks); var outfit = restored.OutfitAt(2);
                Require(outfit.neck == neck && outfit.backpack == pack && outfit.style == CourtyardOutfits.Shared, "Empty slots changed on reload");
                Require(restored.CrewCount == 3 && restored.Food == yard.Food && restored.Scrap == yard.Scrap && restored.CompletedTrips == yard.CompletedTrips && restored.StashPlot == yard.StashPlot && restored.SortPlot == yard.SortPlot, "Outfit changed gameplay state");
                state.outfits[2].neck = "bad"; Require(yard.OutfitAt(2).neck == neck, "Snapshot aliased model");
                Debug.Log("RR_OUTFIT_SAVE_PASS bandana=" + (neck != "") + " backpack=" + (pack != ""));
            }
            foreach (int version in new[] { 1, 2 })
            {
                var old = yard.Capture(ticks); old.version = version; old.outfitVersion = 0; old.outfits = null;
                // Simulate JSON before outfit fields existed, rather than a modern empty object.
                string json = JsonUtility.ToJson(old).Replace("\"outfitVersion\":0,", "").Replace("\"outfits\":null,", "");
                var legacy = CourtyardModel.Restore(JsonUtility.FromJson<CourtyardSnapshot>(json), ticks);
                Require(legacy.OutfitAt(2).style == "legacy-purple" && legacy.OutfitAt(2).originalStyle == "legacy-purple", "Old Pip received new default");
                for (int slot = 0; slot < 3; slot++)
                {
                    string original = legacy.OutfitAt(slot).style;
                    Require(legacy.TrySetOutfit(slot, CourtyardOutfits.Shared, "", ""), "Opt-in base failed");
                    Require(legacy.TrySetOutfit(slot, original, "", ""), "Original look not restorable");
                }
                Require(legacy.Capture(ticks).outfitVersion == 1, "Legacy migration not explicit");
                Debug.Log("RR_OUTFIT_LEGACY_PASS v" + version + " green/orange/purple preserved and reversible");
            }
            Require(!yard.TrySetOutfit(2, "legacy-purple", "", ""), "New Pip silently acquired legacy identity");
            Require(!yard.TrySetOutfit(2, CourtyardOutfits.Shared, "unknown", ""), "Unknown wearable accepted");
            var invalid = yard.Capture(ticks); invalid.outfits[2].neck = null; Require(!CourtyardSaveStore.IsValid(invalid), "Null confused with intentionally empty slot");
            invalid = yard.Capture(ticks); invalid.outfitVersion = 2; Require(!CourtyardSaveStore.IsValid(invalid), "Unknown outfit schema accepted");
            foreach (string layer in new[] { "Body", "Arms", "Head", "Bandana", "Backpack" })
            {
                var texture = new Texture2D(2, 2);
                Require(texture.LoadImage(File.ReadAllBytes("Assets/DumpsterDynasty/Resources/RaccoonRowShared" + layer + ".png")), "Cannot decode layer");
                Require(texture.width == 1024 && texture.height == 1280, "Layer registration changed");
                var pixels = texture.GetPixels32();
                if (layer == "Body" || layer == "Arms" || layer == "Head")
                    Require(!pixels.Any(c => c.a > 220 && c.g > c.r * 1.08f && c.g > c.b * 1.08f), "Green clothing baked into " + layer);
                for (int frame = 0; frame < 20; frame++)
                {
                    int count = 0;
                    for (int y = 0; y < 256; y++) for (int x = 0; x < 256; x++)
                        if (pixels[(1279 - frame / 4 * 256 - y) * 1024 + frame % 4 * 256 + x].a > 127) count++;
                    bool hidden = layer == "Bandana" && frame == 8 || layer == "Arms" && (frame >= 5 && frame <= 8);
                    Require(hidden ? count == 0 : count > 50, "Missing/stray layer pose: " + layer + "/" + frame);
                }
                UnityEngine.Object.DestroyImmediate(texture);
            }
            Debug.Log("RR_OUTFIT_LAYER_PASS 100 layer cells; no green attire in body/arms/head; pack including straps present in all 20 poses; rest bandana explicitly occluded");
            var layers = CourtyardAttachments.Load();
            foreach (string pose in new[] { "idle", "rest", "eat" }.Concat(CourtyardAttachments.Walk).Concat(CourtyardAttachments.Sort).Concat(CourtyardAttachments.Gesture))
                Require(layers.HasOutfitPose(pose), "Missing shared attachment pose: " + pose);
            Require(!layers.HasOutfitPose("missing"), "Unknown pose accepted");
            Debug.Log("RR_OUTFIT_PASS new default, four combinations, disk/JSON reload, old saves, named identities, invalid data, 20 complete poses");
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
