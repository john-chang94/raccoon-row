using System;

namespace DumpsterDynasty
{
    [Serializable]
    public sealed class ResidentOutfit
    {
        public string residentId, name, originalStyle, style, neck, backpack;
        public ResidentOutfit Copy() => (ResidentOutfit)MemberwiseClone();
    }

    // Cosmetic identity only: never queried by movement, jobs, rewards or interaction eligibility.
    public static class CourtyardOutfits
    {
        public const string Shared = "shared-base", Bandana = "green-neck-bandana", Backpack = "green-backpack";
        private static readonly string[] Names = { "Milo", "Bean", "Pip" };
        private static readonly string[] LegacyStyles = { "legacy-green", "legacy-orange", "legacy-purple" };
        public static ResidentOutfit Legacy(int slot) => new ResidentOutfit {
            residentId = "resident-" + (slot + 1), name = Names[slot], originalStyle = LegacyStyles[slot],
            style = LegacyStyles[slot], neck = "", backpack = ""
        };
        public static ResidentOutfit Starter(int slot) => new ResidentOutfit {
            residentId = "resident-" + (slot + 1), name = Names[slot], originalStyle = Shared,
            style = Shared, neck = Bandana, backpack = Backpack
        };
        public static ResidentOutfit[] LegacyRoster() => new[] { Legacy(0), Legacy(1), Legacy(2) };
        public static ResidentOutfit[] Copy(ResidentOutfit[] outfits) =>
            Array.ConvertAll(outfits, outfit => outfit.Copy());
        public static bool IsValid(ResidentOutfit[] outfits)
        {
            if (outfits == null || outfits.Length != 3) return false;
            for (int i = 0; i < 3; i++)
            {
                var o = outfits[i];
                if (o == null || o.residentId != "resident-" + (i + 1) || o.name != Names[i] ||
                    (o.originalStyle != LegacyStyles[i] && o.originalStyle != Shared) ||
                    (o.style != o.originalStyle && o.style != Shared) ||
                    (o.neck != "" && o.neck != Bandana) || (o.backpack != "" && o.backpack != Backpack) ||
                    (o.style != Shared && (o.neck != "" || o.backpack != ""))) return false;
            }
            return true;
        }
    }
}
