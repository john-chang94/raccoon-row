using System;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

public static class BalanceSmoke
{
    private static void Require(bool value, string message) { if (!value) throw new Exception(message); }
    private static void Reject(Action action)
    {
        try { action(); } catch (ArgumentException) { return; }
        throw new Exception("Invalid content was accepted.");
    }
    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Use an isolated batch project.");
        try
        {
            var zone = CourtyardBalance.BackAlley;
            Require(zone.Id == "back_alley" && zone.Seconds == 12f && zone.Name == "Back Alley", "Existing destination changed.");
            foreach (var pair in new[] { (0f, 2), (.79999f, 2), (.8f, 4), (1f, 4) })
                Require(zone.RollScrap(pair.Item1) == pair.Item2, "Reward threshold changed.");
            int low = 0, high = 0;
            for (int i = 0; i < 1000; i++)
                if (zone.RollScrap((i + .5f) / 1000) == 2) low++; else high++;
            Require(low == 800 && high == 200, "Reward percentage changed.");
            foreach (float invalid in new[] { -1f, 1.1f, float.NaN, float.PositiveInfinity }) Reject(() => zone.RollScrap(invalid));
            var valid = new[] { new ScavengeDefinition.Reward(2, 100) };
            var copied = new ScavengeDefinition("test_zone", "Test", 1, valid);
            valid[0] = new ScavengeDefinition.Reward(99, 100);
            Require(copied.RollScrap(0) == 2, "Caller mutated immutable content.");
            Reject(() => new ScavengeDefinition("Bad ID", "Test", 1, valid));
            Reject(() => new ScavengeDefinition("test", " ", 1, valid));
            foreach (float seconds in new[] { 0f, -1f, float.NaN, float.PositiveInfinity })
                Reject(() => new ScavengeDefinition("test", "Test", seconds, valid));
            Reject(() => new ScavengeDefinition("test", "Test", 1));
            Reject(() => new ScavengeDefinition("test", "Test", 1, new ScavengeDefinition.Reward(0, 100)));
            Reject(() => new ScavengeDefinition("test", "Test", 1, new ScavengeDefinition.Reward(2, 0)));
            Reject(() => new ScavengeDefinition("test", "Test", 1, new ScavengeDefinition.Reward(2, 80)));
            Require(CourtyardBalance.AwayScrap(-1) == 0 && CourtyardBalance.AwayScrap(299.99) == 0 &&
                CourtyardBalance.AwayScrap(300) == 1 && CourtyardBalance.AwayScrap(3600) == 12 &&
                CourtyardBalance.AwayScrap(86400) == 12, "Away boundary or cap changed.");
            Require(CourtyardBalance.StartingScrap >= CourtyardBalance.SnackCost &&
                zone.RollScrap(0) >= CourtyardBalance.NestUpgradeCost &&
                CourtyardBalance.FirstTripFood >= CourtyardBalance.RecruitCost,
                "The first visit can no longer afford its existing growth.");
            var invalidRoll = new CourtyardModel(() => float.NaN);
            Reject(() => invalidRoll.TryStartScavenge());
            Require(invalidRoll.TravelSlot == -1 && invalidRoll.ScavengeStage == CourtyardModel.TripStage.None &&
                invalidRoll.ProgressRevision == 0, "Invalid roll partially dispatched a resident.");
            long now = DateTime.UtcNow.Ticks;
            foreach (int version in new[] { 1, 2 })
            foreach (int reward in new[] { 2, 4 })
            {
                var saved = new CourtyardSnapshot { version = version, savedUtcTicks = now,
                    scrap = 2, tripScrap = reward, tripSeconds = 12 };
                Require(CourtyardSaveStore.IsValid(saved), "Legacy pending reward rejected.");
                var loaded = CourtyardModel.Restore(saved, now, () => throw new Exception("Rerolled a saved trip."));
                loaded.ApplyAwayProgress(12);
                Require(loaded.LastTripScrap == reward && loaded.Scrap == 2 + reward && loaded.CompletedTrips == 1,
                    "Legacy locked reward changed during content refactor.");
            }
            Debug.Log("RR_BALANCE_PASS immutable validated destination, exact 80/20 boundaries, affordability, away cap, atomic dispatch rejection and v1/v2 locked rewards");
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
}
