using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        private bool collectionCrew = true;
        private int rosterSlot;
        private ResidentOutfit outfitDraft;

        private void OpenRosterResident(int slot)
        {
            rosterSlot = slot;
            outfitDraft = Model.OutfitAt(slot);
        }
        private bool ApplyRosterOutfit() => outfitDraft != null &&
            Model.TrySetOutfit(rosterSlot, outfitDraft.style, outfitDraft.neck, outfitDraft.backpack);

        private void DrawOutfitPortrait(Rect rect, int slot, ResidentOutfit outfit)
        {
            if (!repainting) return;
            if (outfit.style == CourtyardOutfits.Shared) attachments.DrawOutfit(rect, outfit, "idle", false, true);
            else GUI.DrawTexture(rect, PortraitFor(slot), ScaleMode.ScaleToFit, true);
        }

        private void DrawCollection()
        {
            DrawPanel(new Rect(14, 224, 332, 324));
            if (YardButton(new Rect(23, 233, 153, 36), "Crew", primary: collectionCrew)) collectionCrew = true;
            if (YardButton(new Rect(183, 233, 154, 36), "Finds", primary: !collectionCrew)) collectionCrew = false;
            if (!collectionCrew)
            {
                if (repainting)
                {
                    GUI.Label(new Rect(28, 290, 304, 26), Model.HasBottleCap ? "FOUND IN BACK ALLEY" : "A place for your finds", centered);
                    if (Model.HasBottleCap) { DrawBottleCap(158, 335, 44); GUI.Label(new Rect(28, 386, 304, 30), CourtyardModel.FirstFindName, centered); }
                    else GUI.Label(new Rect(28, 335, 304, 50), "Scavenge to discover your first keepsake", centered);
                }
                return;
            }
            if (outfitDraft == null || rosterSlot >= Model.CrewCount) OpenRosterResident(0);
            for (int slot = 0; slot < Model.CrewCount; slot++)
            {
                float x = 24 + slot * 106;
                var outfit = Model.OutfitAt(slot);
                var card = new Rect(x, 275, 100, 93);
                if (GUI.Button(card, GUIContent.none, GUIStyle.none)) OpenRosterResident(slot);
                if (repainting) {
                    DrawUiSurface(card, rosterSlot == slot ? 4 : 1);
                    DrawOutfitPortrait(new Rect(x + 22, 278, 54, 58), slot, outfit);
                    GUI.Label(new Rect(x, 337, 100, 28), outfit.name, centered);
                }
            }
            DrawOutfitPortrait(new Rect(37, 382, 76, 76), rosterSlot, outfitDraft);
            bool shared = outfitDraft.style == CourtyardOutfits.Shared;
            if (repainting) GUI.Label(new Rect(133, 376, 198, 26), shared ? "Outfit • " + outfitDraft.name : "Original look • " + outfitDraft.name, tileTitle);
            if (shared)
            {
                if (YardButton(new Rect(132, 406, 198, 38), outfitDraft.neck == "" ? "Bandana: off" : "Bandana: on"))
                    outfitDraft.neck = outfitDraft.neck == "" ? CourtyardOutfits.Bandana : "";
                if (YardButton(new Rect(132, 449, 198, 38), outfitDraft.backpack == "" ? "Backpack: off" : "Backpack: on"))
                    outfitDraft.backpack = outfitDraft.backpack == "" ? CourtyardOutfits.Backpack : "";
            }
            else
            {
                if (repainting) GUI.Label(new Rect(132, 405, 198, 37), "Your original look stays available", small);
                if (YardButton(new Rect(132, 449, 198, 38), "Try starter outfit"))
                { outfitDraft.style = CourtyardOutfits.Shared; outfitDraft.neck = CourtyardOutfits.Bandana; outfitDraft.backpack = CourtyardOutfits.Backpack; }
            }
            if (shared && outfitDraft.originalStyle != CourtyardOutfits.Shared &&
                YardButton(new Rect(23, 458, 100, 42), "Original look"))
            { outfitDraft.style = outfitDraft.originalStyle; outfitDraft.neck = outfitDraft.backpack = ""; }
            if (YardButton(new Rect(23, 502, 100, 42), "Cancel")) OpenRosterResident(rosterSlot);
            if (YardButton(new Rect(132, 502, 198, 42), "Save outfit", primary: true) && ApplyRosterOutfit()) OpenRosterResident(rosterSlot);
        }
    }
}
