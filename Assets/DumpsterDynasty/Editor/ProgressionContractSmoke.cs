using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

// Disposable file/model checks. CourtyardLoopSmoke and portrait entry-point checks run separately.
public static class ProgressionContractSmoke
{
    private static string root;
    private static readonly long Now = new DateTime(2026, 12, 12, 12, 0, 0, DateTimeKind.Utc).Ticks;
    private static void Require(bool condition, string message) { if (!condition) throw new Exception(message); }
    private static void Close(float actual, float expected, string message) => Require(Mathf.Abs(actual - expected) < .0001f, message);
    private static float NoRoll() => throw new Exception("Restoring a locked trip called the live reward roll.");
    private static void SaveFixture(string name, CourtyardSnapshot state) => File.WriteAllText(Path.Combine(root, name + ".json"), JsonUtility.ToJson(state, true));
    private static void Finish(Action checks)
    {
        try
        {
            Require(Application.isBatchMode, "Use an isolated batch project.");
            string[] args = Environment.GetCommandLineArgs(); int i = Array.IndexOf(args, "-rr-progression-evidence");
            Require(i >= 0 && i + 1 < args.Length && Path.IsPathRooted(args[i + 1]), "Provide an absolute disposable -rr-progression-evidence directory.");
            root = args[i + 1];
            Require(!Directory.Exists(root) || Directory.GetFileSystemEntries(root).Length == 0, "Evidence directory must be new/empty; never erase a profile.");
            Directory.CreateDirectory(root); checks(); EditorApplication.Exit(0);
        }
        catch (Exception ex) { Debug.LogException(ex); EditorApplication.Exit(1); }
    }
    public static void Run() => Finish(() => { HistoricalSnapshots(); FirstPlayable(); BarePipLockedHaul(); AwayBoundaries(); SizeBoundary(); Debug.Log("RR_PROGRESSION_CONTRACT_PASS unchanged costs/unlocks, low/high returns, first find once, moved Stash, bare Pip, locked haul, receipts, v1/v2 and symmetric byte bound"); });
    public static void RunHistoricalOnly() => Finish(HistoricalSnapshots);

    private static void HistoricalSnapshots()
    {
        Require(CourtyardSaveStore.CurrentVersion == 3, "Backlot uses the additive v3 format; historical v1/v2 fixtures below stay exact.");
        int checkedCount = 0;
        foreach (int version in new[] { 1, 2 })
        foreach (int reward in new[] { 2, 4 })
        foreach (float seconds in new[] { 0f, .125f, 6.75f, 12f })
        {
            // Historical wire shape deliberately omits outfit/receipt/traveler fields.
            string json = "{\"version\":" + version + ",\"savedUtcTicks\":" + Now + ",\"scrap\":7,\"food\":0,\"stashPlot\":" + (version == 1 ? 0 : 8) + ",\"sortPlot\":" + (version == 1 ? 1 : 11) + ",\"nestUpgraded\":true,\"recruited\":true,\"trips\":3,\"tripScrap\":" + reward + ",\"tripSeconds\":" + seconds.ToString(CultureInfo.InvariantCulture) + "}";
            string id = "legacy-v" + version + "-reward" + reward + "-seconds" + seconds.ToString(CultureInfo.InvariantCulture);
            File.WriteAllText(Path.Combine(root, id + "-input.json"), json);
            var state = JsonUtility.FromJson<CourtyardSnapshot>(json);
            Require(CourtyardSaveStore.IsValid(state), "Historical duration/reward rejected: " + id);
            var store = new CourtyardSaveStore(Path.Combine(root, id)); store.Write(state);
            var model = CourtyardModel.Restore(store.Load(out _), Now, NoRoll);
            Require(model.StashPlot == 8 && model.SortPlot == 11 && model.OutfitAt(2).style == "legacy-purple", "Historical placement/appearance migration changed.");
            if (seconds > 0)
            {
                Close(model.ScavengeRemaining, seconds, "Historical remaining timer changed at restore.");
                Require(model.Capture(Now).tripScrap == reward && model.TravelSlot == 1, "Legacy locked haul/traveler changed.");
                model.ApplyAwayProgress(seconds / 2); Close(model.ScavengeRemaining, seconds / 2, "Short absence changed historical timer.");
                Require(model.Scrap == 7 && model.CompletedTrips == 3, "Short absence paid early.");
                model.ApplyAwayProgress(seconds / 2);
            }
            Require(model.Scrap == 7 + reward && model.CompletedTrips == 4 && model.ReturnTripScrap == reward && model.ReturnTrips == 1 && model.Food == 0 && !model.LastTripFoundBottleCap, "Historical settlement changed.");
            store.Write(model.Capture(Now));
            for (int n = 0; n < 3; n++) { model = CourtyardModel.Restore(store.Load(out _), Now, NoRoll); model.ApplyAwayProgress(0); store.Write(model.Capture(Now)); }
            Require(model.Scrap == 7 + reward && model.CompletedTrips == 4 && model.ReturnTripScrap == reward, "Repeated historical return credited twice.");
            SaveFixture(id + "-settled", model.Capture(Now)); checkedCount++;
        }
        Debug.Log("RR_HISTORICAL_CONTRACT_PASS " + checkedCount + " v1/v2 real-shape fixtures; 0/.125/6.75/12 seconds, locked 2/4 rewards, legacy traveler/Pip, migration and repeated receipt; live duration=" + CourtyardBalance.BackAlley.Seconds + " live low=" + CourtyardBalance.BackAlley.RollScrap(0));
    }

    private static void TickUntil(CourtyardModel model, Func<bool> done, string label)
    {
        for (int i = 0; i < 6000 && !done(); i++) model.Tick(.02f);
        Require(done(), "Timed out: " + label);
    }
    private static void Start(CourtyardModel model)
    {
        TickUntil(model, () => model.CanStartScavenge, "eligible traveler");
        Require(model.TryStartScavenge() && !model.TryStartScavenge(), "Trip did not dispatch exactly once.");
    }
    private static void FirstPlayable()
    {
        foreach (float roll in new[] { 0f, 1f })
        {
            int reward = roll == 0 ? 2 : 4; var model = new CourtyardModel(() => roll);
            Require(model.Scrap == 2 && model.Food == 0 && model.CrewCount == 2 && model.NestCapacity == 2 && !model.CanUpgradeNest && !model.CanRecruit && !model.CanBuildSort, "Fresh costs/capacity/unlocks changed.");
            Require(CourtyardModel.SnackCost == 2 && CourtyardModel.NestUpgradeCost == 2 && CourtyardModel.SortCost == 2 && CourtyardModel.RecruitCost == 1 && CourtyardModel.ScavengeSeconds == 12, "First-playable fixtures changed.");
            Require(model.BeginPlacement() && model.TryTargetPlot(8) && model.Scrap == 0, "Starting funds no longer buy Stash once.");
            Start(model); Require(model.Capture(Now).tripScrap == reward, "Live dispatch selected wrong outcome.");
            TickUntil(model, () => model.CompletedTrips == 1, "first physical gate return");
            Require(model.Scrap == reward && model.Food == 1 && model.HasBottleCap && model.IsBottleCapUnread && model.LastTripFoundBottleCap && model.CanUpgradeNest, "First Food/cap/affordability changed.");
            model.MarkBottleCapSeen();
            Require(model.TryUpgradeNest() && !model.TryUpgradeNest() && model.NestCapacity == 3 && model.TryRecruit() && !model.TryRecruit() && model.Food == 0, "Nest/Pip growth changed.");
            Require(model.Scrap == reward - 2 && model.CanBuildSort == (reward == 4), "Growth cost or immediate high-haul Sort affordability changed.");
            int before = model.Scrap; Start(model); TickUntil(model, () => model.CompletedTrips == 2, "repeat physical gate return");
            Require(model.Scrap == before + reward && model.Food == 0 && !model.LastTripFoundBottleCap && !model.IsBottleCapUnread && model.CanBuildSort, "Repeat trip repeated Food/cap or blocked Sort affordability.");
            Require(model.BeginBuildSort() && model.TryTargetPlot(11) && model.Scrap == before + reward - 2 && !model.CanBuildSort, "Sort cost/unlock changed.");
            before = model.Scrap;
            Require(model.BeginMoveStash() && model.TryTargetPlot(36) && model.Scrap == before, "Free moved Stash failed.");
            int foodBeforeSort = model.Food;
            TickUntil(model, () => model.ItemsSorted > 0, "one visible sorting cycle");
            Require(model.Scrap == before && model.Food == foodBeforeSort, "Ambient sorting created currency.");
            SaveFixture(roll == 0 ? "low-roll-first-playable" : "high-roll-first-playable", model.Capture(Now));
        }
        Debug.Log("RR_COST_UNLOCK_PASS low/high gate model loops; first Food/cap once; low growth leaves0 and needs another haul for Sort, high growth leaves2 and affords Sort immediately; free Stash move; ambient sorting grants no currency");
    }

    private static void BarePipLockedHaul()
    {
        var model = new CourtyardModel(() => 0);
        Require(model.BeginPlacement() && model.TryTargetPlot(8), "Fixture Stash failed."); Start(model); model.ApplyAwayProgress(12);
        model.AcknowledgeReturn(); model.MarkBottleCapSeen();
        Require(model.TryUpgradeNest() && model.TryRecruit() && model.TrySetOutfit(2, CourtyardOutfits.Shared, "", "") && model.BeginMoveStash() && model.TryTargetPlot(36), "Bare-Pip growth/move fixture failed.");
        var grown = model.Capture(Now); grown.stashFlipped = true; // A passive saved facing; no active Flip UI.
        model = CourtyardModel.Restore(grown, Now, () => 1);
        Require(model.TryStartScavenge() && model.TravelSlot == 2, "Expected automatic next traveler Pip.");
        var locked = model.Capture(Now); Require(locked.tripScrap == 4 && locked.tripSeconds == 12 && locked.tripResident == 3 && locked.version == 3 && locked.outfitVersion == 1, "Locked +4 wire state changed.");
        var store = new CourtyardSaveStore(Path.Combine(root, "bare-pip-profile")); store.Write(locked); SaveFixture("bare-pip-locked-four", locked);
        long shortTime = Now + TimeSpan.FromSeconds(3.25).Ticks;
        model = CourtyardModel.Restore(store.Load(out _), shortTime, NoRoll);
        Require(model.Scrap == 0 && model.CompletedTrips == 1 && model.StashPlot == 36 && model.StashFlipped && model.TravelSlot == 2 && model.OutfitAt(2).neck == "" && model.OutfitAt(2).backpack == "", "Short return lost bare outfit/layout or paid early.");
        Close(model.ScavengeRemaining, 8.75f, "Short absence did not preserve locked remainder.");
        store.Write(model.Capture(shortTime)); SaveFixture("bare-pip-short-absence", model.Capture(shortTime));
        long secondTime = shortTime + TimeSpan.FromSeconds(2).Ticks;
        model = CourtyardModel.Restore(store.Load(out _), secondTime, NoRoll); Close(model.ScavengeRemaining, 6.75f, "Second partial reload timer changed.");
        model.ApplyAwayProgress(6.75); var settled = model.Capture(secondTime); store.Write(settled); SaveFixture("bare-pip-durable-receipt", settled);
        for (int i = 0; i < 4; i++) { model = CourtyardModel.Restore(store.Load(out _), secondTime, NoRoll); model.ApplyAwayProgress(0); store.Write(model.Capture(secondTime)); }
        Require(model.Scrap == 4 && model.Food == 0 && model.CompletedTrips == 2 && model.ReturnTripScrap == 4 && model.ReturnTrips == 1 && !model.ReturnFoundBottleCap && !model.IsBottleCapUnread && model.StashPlot == 36 && model.StashFlipped && model.OutfitAt(2).neck == "" && model.OutfitAt(2).backpack == "", "Repeated return or bare outfit/facing changed.");
        model.AcknowledgeReturn(); store.Write(model.Capture(secondTime)); model = CourtyardModel.Restore(store.Load(out _), secondTime, NoRoll);
        Require(!model.HasReturnSummary && model.Scrap == 4 && model.CompletedTrips == 2 && model.OutfitAt(2).style == CourtyardOutfits.Shared, "Acknowledged receipt repeated or empty attire became a legacy outfit.");
        SaveFixture("bare-pip-acknowledged", model.Capture(secondTime));
        Debug.Log("RR_BARE_PIP_HAUL_PASS moved/flipped Stash36; deliberate empty neck/backpack; locked +4/12s Pip; 3.25s and 2s absences; durable receipt, 4 reloads and acknowledgment; no reroll/duplicate first find");
    }

    private static void AwayBoundaries()
    {
        var state = JsonUtility.FromJson<CourtyardSnapshot>(File.ReadAllText(Path.Combine(root, "bare-pip-locked-four.json")));
        foreach (int seconds in new[] {299, 300})
        {
            int idle = seconds == 300 ? 1 : 0;
            var model = CourtyardModel.Restore(state, Now + TimeSpan.FromSeconds(seconds).Ticks, NoRoll);
            Require(model.Scrap == 4 + idle && model.ReturnTripScrap == 4 && model.ReturnAwayScrap == idle && model.CompletedTrips == 2 && model.Food == 0, "Idle 299/300 boundary mixed with the locked haul.");
            SaveFixture("locked-four-plus-away-" + seconds, model.Capture(Now + TimeSpan.FromSeconds(seconds).Ticks));
        }
        Debug.Log("RR_AWAY_BOUNDARY_PASS locked +4 unchanged; 299 seconds adds0 idle Scrap, 300 adds1; separately itemized receipt");
    }

    private static CourtyardSnapshot Payload(int bytes)
    {
        var state = new CourtyardModel().Capture(Now); state.outfitVersion = 0;
        // Existing v1/v2 ignore outfit payload when outfitVersion=0. No catalog expansion is needed to exercise the real write boundary.
        state.outfits = new[] { new ResidentOutfit { name = "é" } };
        int overhead = Encoding.UTF8.GetByteCount(JsonUtility.ToJson(state));
        state.outfits[0].name += new string('x', bytes - overhead);
        Require(CourtyardSaveStore.IsValid(state) && Encoding.UTF8.GetByteCount(JsonUtility.ToJson(state)) == bytes, "Invalid byte-bound fixture."); return state;
    }
    private static void SizeBoundary()
    {
        Require(CourtyardSaveStore.MaxSnapshotBytes == 4096, "Existing 4 KiB read contract changed.");
        string directory = Path.Combine(root, "size-bound-profile"), primary = Path.Combine(directory, "courtyard.json");
        var store = new CourtyardSaveStore(directory); store.Write(new CourtyardModel().Capture(Now));
        store.Write(Payload(4096)); Require(new FileInfo(primary).Length == 4096 && store.Load().Status == CourtyardSaveStore.LoadStatus.Primary, "Exact-size write is not readable.");
        File.WriteAllText(primary + ".tmp", "previous interrupted temp must remain intact");
        string[] files = { primary, primary + ".bak", primary + ".tmp" }; var before = files.Select(File.ReadAllBytes).ToArray();
        var oversized = Payload(4097); Require(JsonUtility.ToJson(oversized).Length == 4096, "UTF-8 byte/character boundary fixture changed.");
        bool rejected = false; try { store.Write(oversized); } catch (IOException) { rejected = true; }
        Require(rejected && files.Select((f, i) => File.ReadAllBytes(f).SequenceEqual(before[i])).All(x => x), "Oversized write altered primary, backup or temp.");
        Require(store.Load().Status == CourtyardSaveStore.LoadStatus.Primary, "Oversized attempt blocked valid prior progress.");
        Debug.Log("RR_SIZE_BOUND_PASS shared 4096-byte read/write cap; 4096 accepted; 4097 UTF-8 bytes/4096 chars rejected before touching primary, backup or temp");
    }
}
