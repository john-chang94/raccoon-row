using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace DumpsterDynasty
{
    [Serializable]
    public sealed class MissionSnapshot
    {
        public long id, startedUtcTicks, dueUtcTicks;
        public string destinationId, residentId, findId;
        public int phase, lockedScrap;
        public float remainingSeconds;
    }
    [Serializable]
    public sealed class TripReceipt
    {
        public string destinationId, residentId, findId = "";
        public long lastMissionId;
        public int scrap, count;
        public TripReceipt Copy() => (TripReceipt)MemberwiseClone();
    }
    [Serializable]
    public sealed class CourtyardSnapshot
    {
        public int version;
        // v3 additions. Legacy scalar trip fields mirror Back Alley for diagnostics only.
        public bool hasBottleCap, hasClothespin, clothespinUnread;
        public long nextMissionId;
        public MissionSnapshot[] missions;
        public TripReceipt[] receipts;
        // Absent (0) means legacy appearance; 1 means explicit slots, including intentionally empty strings.
        public int outfitVersion;
        public ResidentOutfit[] outfits;
        public long savedUtcTicks;
        public int scrap;
        public int food;
        public int stashPlot = -1;
        public int sortPlot = -1;
        public bool stashFlipped, sortFlipped; // Optional v2 appearance; old saves retain the original facing.
        public bool nestUpgraded;
        public bool recruited;
        public int trips;
        public bool bottleCapUnread; // Optional: older saves already own the cap but have no unread marker.
        public int tripScrap;
        public int tripResident; // Optional: 0 is legacy; 1–3 encode resident slots.
        public float tripSeconds;
        // Optional v2 receipt fields. These rewards are already in scrap/food/trips.
        public int returnAwayScrap;
        public int returnTripScrap;
        public int returnTrips;
        public bool returnFoundBottleCap;
    }

    public sealed class CourtyardSaveStore
    {
        public const int CurrentVersion = 3;
        public const int MaxSnapshotBytes = 4096;
        // v1/v2 have no destination ID. Their locked outcomes and remaining timer
        // are a historical format contract, independent of current balance definitions.
        private const float HistoricalMaxTripSeconds = 12f;
        private const int HistoricalLowScrap = 2, HistoricalHighScrap = 4;
        private readonly string primary, backup, temp;

        public CourtyardSaveStore(string directory)
        {
            primary = Path.Combine(directory, "courtyard.json");
            backup = primary + ".bak";
            temp = primary + ".tmp";
        }

        public enum LoadStatus { Empty, Primary, Backup, Unreadable, NewerVersion }
        public sealed class LoadResult
        {
            public CourtyardSnapshot Snapshot { get; }
            public LoadStatus Status { get; }
            public bool CanContinue => Status == LoadStatus.Empty || Status == LoadStatus.Primary || Status == LoadStatus.Backup;
            internal LoadResult(CourtyardSnapshot snapshot, LoadStatus status) { Snapshot = snapshot; Status = status; }
        }
        private enum FileStatus { Missing, Valid, Corrupt, Unavailable, NewerVersion }

        // Missing is a fresh visit. Existing but unreadable/unsupported data is never a fresh visit.
        public LoadResult Load()
        {
            var state = Read(primary, out var primaryStatus);
            var previous = Read(backup, out var backupStatus);
            if (primaryStatus == FileStatus.NewerVersion || backupStatus == FileStatus.NewerVersion)
                return new LoadResult(null, LoadStatus.NewerVersion);
            if (primaryStatus == FileStatus.Unavailable || backupStatus == FileStatus.Unavailable)
                return new LoadResult(null, LoadStatus.Unreadable);
            if (state != null) return new LoadResult(state, LoadStatus.Primary);
            if (previous != null) return new LoadResult(previous, LoadStatus.Backup);
            return new LoadResult(null, primaryStatus == FileStatus.Missing && backupStatus == FileStatus.Missing
                ? LoadStatus.Empty : LoadStatus.Unreadable);
        }

        public CourtyardSnapshot Load(out bool recoveredBackup)
        {
            var result = Load();
            recoveredBackup = result.Status == LoadStatus.Backup;
            return result.Snapshot;
        }

        public void Write(CourtyardSnapshot state)
        {
            if (!IsValid(state)) throw new ArgumentException("Invalid courtyard snapshot.");
            byte[] bytes = Encoding.UTF8.GetBytes(JsonUtility.ToJson(state));
            if (bytes.Length > MaxSnapshotBytes)
                throw new IOException("Courtyard snapshot exceeds the supported byte limit.");
            // Recheck at the write boundary, including callers that never called Load.
            // Do not replace a newer save/backup or turn failed reads into a reset.
            if (!Load().CanContinue) throw new IOException("Saved courtyard cannot be safely replaced.");
            Directory.CreateDirectory(Path.GetDirectoryName(primary));
            // The temp file is never a load candidate. A failed write leaves the old save available.
            using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }
            // Verify canonical serialization through the production reader before replacing a good primary.
            var verified = Read(temp, out var verifiedStatus);
            if (verifiedStatus != FileStatus.Valid || JsonUtility.ToJson(verified) != Encoding.UTF8.GetString(bytes))
                throw new IOException("Courtyard checkpoint did not read back identically.");
            if (File.Exists(primary))
                File.Replace(temp, primary, Read(primary, out _) != null ? backup : null);
            else File.Move(temp, primary);
        }

        private static CourtyardSnapshot Read(string path, out FileStatus status)
        {
            status = FileStatus.Unavailable;
            try
            {
                if ((File.GetAttributes(path) & FileAttributes.Directory) != 0 || new FileInfo(path).Length > MaxSnapshotBytes)
                    return null;
                var state = JsonUtility.FromJson<CourtyardSnapshot>(File.ReadAllText(path));
                if (state != null && (state.version > CurrentVersion || state.outfitVersion > 1))
                { status = FileStatus.NewerVersion; return null; }
                status = IsValid(state) ? FileStatus.Valid : FileStatus.Corrupt;
                return status == FileStatus.Valid ? state : null;
            }
            catch (FileNotFoundException) { status = FileStatus.Missing; return null; }
            catch (DirectoryNotFoundException) { status = FileStatus.Missing; return null; }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
            catch (ArgumentException) { status = FileStatus.Corrupt; return null; }
        }

        public static bool IsValid(CourtyardSnapshot state)
        {
            if (state == null || (state.version < 1 || state.version > CurrentVersion) ||
                state.savedUtcTicks <= 0 || state.savedUtcTicks > DateTime.MaxValue.Ticks ||
                state.scrap < 0 || state.food < 0 || state.food > 1 || state.trips < 0 ||
                state.returnAwayScrap < 0 || state.returnTripScrap < 0 || state.returnTrips < 0 ||
                state.returnTrips > state.trips ||
                (state.returnTrips == 0 && (state.returnTripScrap != 0 || state.returnFoundBottleCap)) ||
                (state.returnTrips > 0 && (state.returnTripScrap < Math.Min(int.MaxValue, (long)HistoricalLowScrap * state.returnTrips) ||
                    state.returnTripScrap > (long)HistoricalHighScrap * state.returnTrips)) ||
                state.stashPlot < -1 || state.sortPlot < -1 || (state.bottleCapUnread && state.trips == 0) ||
                (state.sortPlot >= 0 && !state.recruited) ||
                (state.recruited && (!state.nestUpgraded || state.version < 3 && state.food != 0)) ||
                (state.nestUpgraded && state.trips == 0) || (state.food > 0 && state.trips == 0) ||
                float.IsNaN(state.tripSeconds) || state.tripSeconds < 0 ||
                state.tripSeconds > HistoricalMaxTripSeconds)
                return false;
            if (state.outfitVersion < 0 || state.outfitVersion > 1 ||
                (state.outfitVersion == 1 && !CourtyardOutfits.IsValid(state.outfits))) return false;
            if (state.version == 1 &&
                (state.stashPlot >= CourtyardGrid.LegacyPlotCount || state.sortPlot >= CourtyardGrid.LegacyPlotCount))
                return false;

            int stash = state.version == 1 ? CourtyardGrid.FromLegacyPlot(state.stashPlot) : state.stashPlot;
            int sort = state.version == 1 ? CourtyardGrid.FromLegacyPlot(state.sortPlot) : state.sortPlot;
            if ((stash >= 0 && !CourtyardGrid.Fits(stash, CourtyardGrid.Building.Stash)) ||
                (sort >= 0 && !CourtyardGrid.Fits(sort, CourtyardGrid.Building.Sort)) ||
                (stash >= 0 && !CourtyardGrid.HasClearance(stash, CourtyardGrid.Building.Stash, sort, CourtyardGrid.Building.Sort)))
                return false;

            if (state.version >= 3 && !ValidMissions(state)) return false;

            return state.tripScrap == 0
                ? state.tripSeconds == 0 && state.tripResident == 0
                : (state.tripScrap == HistoricalLowScrap || state.tripScrap == HistoricalHighScrap) &&
                  state.tripResident >= 0 && state.tripResident <= (state.recruited ? 3 : 2);
        }
        // Frozen v3 wire contract, independent of current prototype balance tables.
        private static bool ValidDestination(string id) => id == "back_alley" || id == "apartment_backlot";
        private static bool ValidFind(string destination, string find) => find == "" ||
            destination == "back_alley" && find == "blue_bottle_cap" || destination == "apartment_backlot" && find == "numbered_clothespin";
        private static bool ValidMissions(CourtyardSnapshot s)
        {
            if (s.nextMissionId < 1 || s.missions == null || s.missions.Length > 2 || s.receipts == null || s.receipts.Length > 7 ||
                (s.bottleCapUnread && !s.hasBottleCap) || (s.clothespinUnread && !s.hasClothespin) ||
                (s.returnFoundBottleCap && !s.hasBottleCap) ||
                ((s.hasBottleCap || s.hasClothespin) && s.trips == 0) || (s.hasClothespin && !s.recruited)) return false;
            var ids = new System.Collections.Generic.HashSet<long>();
            var destinations = new System.Collections.Generic.HashSet<string>();
            var residents = new System.Collections.Generic.HashSet<string>();
            MissionSnapshot alley = null;
            foreach (var m in s.missions)
            {
                if (m == null || !ValidDestination(m.destinationId) || !ValidFind(m.destinationId,m.findId) ||
                    m.id < 1 || m.id >= s.nextMissionId || !ids.Add(m.id) || !destinations.Add(m.destinationId) || !residents.Add(m.residentId) ||
                    CourtyardModel.ResidentSlot(m.residentId) < 0 || CourtyardModel.ResidentSlot(m.residentId) >= (s.recruited ? 3 : 2) ||
                    m.phase < 1 || m.phase > 3 || float.IsNaN(m.remainingSeconds) || m.remainingSeconds < 0 ||
                    m.remainingSeconds > (m.destinationId == "back_alley" ? 12 : 24) ||
                    (m.lockedScrap != 2 && m.lockedScrap != (m.destinationId == "back_alley" ? 4 : 3)) ||
                    m.findId != (m.destinationId == "back_alley" ? (s.hasBottleCap ? "" : "blue_bottle_cap") : (s.hasClothespin ? "" : "numbered_clothespin")) ||
                    m.startedUtcTicks <= 0 || m.startedUtcTicks > s.savedUtcTicks || m.dueUtcTicks < s.savedUtcTicks ||
                    m.dueUtcTicks > DateTime.MaxValue.Ticks ||
                    Math.Abs((m.dueUtcTicks-s.savedUtcTicks)/(double)TimeSpan.TicksPerSecond-m.remainingSeconds) > .001 ||
                    (m.destinationId == "apartment_backlot" && !s.recruited)) return false;
                if (m.destinationId == "back_alley") alley=m;
            }
            if (alley == null ? s.tripScrap != 0 || s.tripSeconds != 0 || s.tripResident != 0 :
                s.tripScrap != alley.lockedScrap || s.tripSeconds != alley.remainingSeconds || s.tripResident != CourtyardModel.ResidentSlot(alley.residentId)+1) return false;
            long scrap=0,count=0; bool cap=false;
            var keys = new System.Collections.Generic.HashSet<string>();
            foreach (var r in s.receipts)
            {
                if (r == null || !ValidDestination(r.destinationId) || !ValidFind(r.destinationId,r.findId) ||
                    !keys.Add(r.destinationId+":"+r.residentId) || r.count <= 0 || r.scrap < Math.Min(int.MaxValue,2L*r.count) ||
                    r.scrap > (r.destinationId == "back_alley" ? 4L : 3L)*r.count ||
                    r.lastMissionId < 0 || r.lastMissionId >= s.nextMissionId) return false;
                // Pre-v3 receipts never recorded the resident or a mission ID. Preserve that uncertainty.
                if (r.residentId == "") { if (r.destinationId != "back_alley" || r.lastMissionId != 0) return false; }
                else if (CourtyardModel.ResidentSlot(r.residentId) < 0 || CourtyardModel.ResidentSlot(r.residentId) >= (s.recruited ? 3 : 2) || r.lastMissionId == 0 || !ids.Add(r.lastMissionId)) return false;
                if (r.findId == "blue_bottle_cap" && !s.hasBottleCap || r.findId == "numbered_clothespin" && !s.hasClothespin) return false;
                scrap+=r.scrap; count+=r.count; cap|=r.findId=="blue_bottle_cap";
            }
            return Math.Min(int.MaxValue,scrap)==s.returnTripScrap && Math.Min(int.MaxValue,count)==s.returnTrips && cap==s.returnFoundBottleCap;
        }

    }
}
