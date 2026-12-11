using System;
using System.Reflection;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class GroundPresentationSmoke
{
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private const string Running = "RaccoonRow.GroundPresentationSmoke";
    private static Type View => typeof(DumpsterDynasty.CourtyardView);
    private static void Require(bool condition, string message) { if (!condition) throw new Exception(message); }
    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Use an isolated batch project.");
        EditorApplication.delayCall += () =>
        {
            EditorSceneManager.OpenScene("Assets/DumpsterDynasty/Scenes/Courtyard.unity");
            SessionState.SetBool(Running, true);
            EditorApplication.isPlaying = true;
        };
    }
    [InitializeOnLoadMethod] private static void Register()
    {
        if (SessionState.GetBool(Running, false)) EditorApplication.update += Verify;
    }
    private static void Verify()
    {
        if (!EditorApplication.isPlaying) return;
        var view = UnityEngine.Object.FindFirstObjectByType<DumpsterDynasty.CourtyardView>();
        if (view?.Model == null) return;
        EditorApplication.update -= Verify;
        SessionState.EraseBool(Running);
        try
        {
            long now = DateTime.UtcNow.Ticks;
            var snapshot = view.Model.Capture(now);
            snapshot.scrap = 20; snapshot.trips = 2; snapshot.nestUpgraded = true; snapshot.recruited = true;
            var yard = DumpsterDynasty.CourtyardModel.Restore(snapshot, now);
            yard.BeginPlacement(); Place(yard);
            yard.BeginBuildSort(); Place(yard);
            View.GetProperty("Model").SetValue(view, yard);
            string before = JsonUtility.ToJson(yard.Capture(now));
            var select = View.GetMethod("SelectBuilding", Private);
            var selected = View.GetNestedType("BuildingSelection", BindingFlags.NonPublic);
            foreach (string name in new[] { "Stash", "Sort", "Nest", "None" })
            {
                select.Invoke(view, new[] { Enum.Parse(selected, name) });
                Rect rect = (Rect)View.GetMethod("SelectedGroundFootprint", Private).Invoke(view, null);
                Rect expected = name == "Nest" ? DumpsterDynasty.CourtyardNavigation.Nest : name == "None" ? new Rect() :
                    DumpsterDynasty.CourtyardGrid.WorldFootprint(name == "Stash" ? yard.StashPlot : yard.SortPlot,
                    name == "Stash" ? DumpsterDynasty.CourtyardGrid.Building.Stash : DumpsterDynasty.CourtyardGrid.Building.Sort);
                Require(rect == expected, "Selection does not use the actual occupied ground for " + name);
                if (name != "None")
                {
                    InspectPatch(rect, true);
                    InspectPatch(Rect.MinMaxRect(rect.xMin + 5, rect.yMin + 5, rect.xMax - 1, rect.yMax - 1), false);
                }
            }
            Require(JsonUtility.ToJson(yard.Capture(now)) == before, "Presentation changed the save snapshot.");
            Debug.Log("RR_GROUND_PRESENTATION_PASS actual scene; all three occupied bounds; clipped cream cell fill; hard uniform shadow; no save mutation");
            EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    private static void Place(DumpsterDynasty.CourtyardModel yard)
    {
        for (int i = 0; i < DumpsterDynasty.CourtyardGrid.AnchorCount; i++)
            if (yard.CanTargetPlot(i) && yard.TryTargetPlot(i)) return;
        throw new Exception("No valid fixture placement.");
    }
    private static void InspectPatch(Rect occupied, bool selection)
    {
        var patch = View.GetMethod("MakeGroundPatch", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { occupied, selection });
        var type = patch.GetType();
        var texture = (Texture2D)type.GetField("Texture").GetValue(patch);
        Rect screen = (Rect)type.GetField("Screen").GetValue(patch);
        int fill = 0, border = 0, outside = 0;
        Color32[] pixels = texture.GetPixels32();
        for (int y = 0; y < texture.height; y++)
            for (int x = 0; x < texture.width; x++)
            {
                Color32 color = pixels[(texture.height - 1 - y) * texture.width + x];
                if (color.a == 0) { outside++; continue; }
                Vector2 world = DumpsterDynasty.CourtyardProjection.ToWorld(screen.min + new Vector2((x + .5f) / 2, (y + .5f) / 2));
                Require(occupied.Contains(world), "Ground patch painted outside the occupied bounds.");
                if (selection)
                {
                    Require(color.r == 255 && color.g == 248 && color.b == 219, "Selection reused validation colors.");
                    Require(color.a == 73 || color.a == 195, "Selection contains a gradient.");
                    if (color.a == 195) border++; else fill++;
                }
                else
                {
                    Require(color.r == 105 && color.g == 78 && color.b == 46 && color.a == 48, "Shadow contains a gradient or wrong opacity.");
                    fill++;
                }
            }
        Require(fill > 0 && outside > 0 && (!selection || border > 0), "Ground patch is empty or loses cell boundaries.");
        // All four purchased cells must show their true interiors, not just a sprite-box outline.
        if (selection && occupied.width == 64 && occupied.height == 64)
            for (int y = 0; y < 2; y++)
                for (int x = 0; x < 2; x++)
                {
                    Vector2 p = DumpsterDynasty.CourtyardProjection.ToScreen(occupied.min + new Vector2(16 + x * 32, 16 + y * 32));
                    int px = Mathf.FloorToInt((p.x - screen.x) * 2), py = Mathf.FloorToInt((p.y - screen.y) * 2);
                    Require(pixels[(texture.height - 1 - py) * texture.width + px].a == 73, "Occupied cell center is missing from the footprint.");
                }
        var args = Environment.GetCommandLineArgs();
        int output = Array.IndexOf(args, "-rr-art-evidence");
        if (output >= 0 && output + 1 < args.Length)
        {
            Directory.CreateDirectory(args[output + 1]);
            string name = $"ground-{occupied.width:0}x{occupied.height:0}-{(selection ? "selection" : "shadow")}.png";
            File.WriteAllBytes(Path.Combine(args[output + 1], name), texture.EncodeToPNG());
        }
        UnityEngine.Object.DestroyImmediate(texture);
    }
}
