using System;
using System.Collections.ObjectModel;

namespace DumpsterDynasty
{
    // Current first-playable fixtures, not proposed production tuning.
    // Historical save limits live in CourtyardSaveStore, never in this tunable table.
    // Back Alley preserves the first playable; Backlot values are reversible December 12 prototypes.
    public static class CourtyardBalance
    {
        public const int StartingScrap = 2;
        public const int SnackCost = 2, NestUpgradeCost = 2, SortCost = 2, RecruitCost = 1;
        public const int FirstTripFood = 1;
        public const int AwaySecondsPerScrap = 300, AwayScrapCap = 12;
        public const float BackAlleySeconds = 12f;
        public const string BackAlleyName = "Back Alley", FirstFindName = "Blue Bottle Cap";
        public const string FirstFindId = "blue_bottle_cap";
        public static readonly ScavengeDefinition BackAlley = new ScavengeDefinition(
            "back_alley", BackAlleyName, BackAlleySeconds,
            new ScavengeDefinition.Reward(2, 80), new ScavengeDefinition.Reward(4, 20));

        public const string BacklotId = "apartment_backlot", BacklotName = "Apartment Backlot";
        public const string ClothespinId = "numbered_clothespin", ClothespinName = "Numbered Clothespin";
        public static readonly ScavengeDefinition Backlot = new ScavengeDefinition(
            BacklotId, BacklotName, 24f,
            new ScavengeDefinition.Reward(2, 80), new ScavengeDefinition.Reward(3, 20));
        public static ScavengeDefinition Destination(string id) => id == BackAlley.Id ? BackAlley : id == Backlot.Id ? Backlot : null;

        public const int StartingCapacity = 2, UpgradedCapacity = 3, NestUnlockTrips = 1;
        public static bool CanUpgradeNest(int trips, bool upgraded, int scrap) =>
            trips >= NestUnlockTrips && !upgraded && scrap >= NestUpgradeCost;
        public static bool CanRecruit(int crew, int capacity, int food) => crew < capacity && food >= RecruitCost;
        public static bool CanBuildSort(bool recruited, int plot, int scrap) => recruited && plot < 0 && scrap >= SortCost;

        public static int AwayScrap(double seconds) =>
            (int)Math.Min(AwayScrapCap, Math.Floor(Math.Max(0, seconds) / AwaySecondsPerScrap));
    }

    // Immutable plain data, independent of Unity, saves, resident roles and presentation.
    // Manual destinations share data; no automatic repeat dispatch.
    public sealed class ScavengeDefinition
    {
        public readonly struct Reward
        {
            public int Scrap { get; }
            public int Weight { get; }
            public Reward(int scrap, int weight) { Scrap = scrap; Weight = weight; }
        }
        public string Id { get; }
        public string Name { get; }
        public float Seconds { get; }
        public ReadOnlyCollection<Reward> Rewards { get; }

        public ScavengeDefinition(string id, string name, float seconds, params Reward[] rewards)
        {
            if (!ValidId(id)) throw new ArgumentException("Destination ID must use lowercase ASCII letters, digits or underscores.", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Destination needs a display name.", nameof(name));
            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            if (rewards == null || rewards.Length == 0) throw new ArgumentException("Destination needs rewards.", nameof(rewards));
            long total = 0;
            foreach (Reward reward in rewards)
            {
                if (reward.Scrap <= 0 || reward.Weight <= 0) throw new ArgumentException("Reward and weight must be positive.", nameof(rewards));
                total += reward.Weight;
            }
            if (total != 100) throw new ArgumentException("Reward percentage weights must total 100.", nameof(rewards));
            Id = id; Name = name; Seconds = seconds;
            Rewards = Array.AsReadOnly((Reward[])rewards.Clone());
        }

        private static bool ValidId(string id)
        {
            if (string.IsNullOrEmpty(id) || id[0] < 'a' || id[0] > 'z') return false;
            foreach (char c in id)
                if (!(c >= 'a' && c <= 'z' || c >= '0' && c <= '9' || c == '_')) return false;
            return true;
        }

        // Unity Random.value includes 1. Preserve the existing 0.8 threshold exactly.
        public int RollScrap(float unitRoll)
        {
            if (float.IsNaN(unitRoll) || unitRoll < 0 || unitRoll > 1) throw new ArgumentOutOfRangeException(nameof(unitRoll));
            int cumulative = 0;
            foreach (Reward reward in Rewards)
            {
                cumulative += reward.Weight;
                if (unitRoll < cumulative / 100f) return reward.Scrap;
            }
            return Rewards[Rewards.Count - 1].Scrap;
        }
    }
}
