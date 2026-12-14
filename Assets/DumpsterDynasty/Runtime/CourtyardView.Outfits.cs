using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        private bool collectionCrew = true;
        private int rosterSlot;
        private ResidentOutfit outfitDraft;

        private void OpenCollection()
        {
            // A New badge leads to its find. Seen finds and the player's current tab
            // remain ordinary Collection navigation; opening never claims a reward.
            if (Model.HasUnreadFind) collectionCrew = false;
            OpenRosterResident(0);
        }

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

        private bool OutfitChanged => outfitDraft != null &&
            (outfitDraft.style != Model.OutfitAt(rosterSlot).style || outfitDraft.neck != Model.OutfitAt(rosterSlot).neck ||
             outfitDraft.backpack != Model.OutfitAt(rosterSlot).backpack);

        private void DrawCollection()
        {
            DrawPanel(new Rect(14, 224, 332, 400));
            if (repainting) GUI.Label(new Rect(25, 232, 248, 32), "Collection", heading);
            if (YardButton(new Rect(282, 232, 54, 44), "Close")) { collectionOpen = false; return; }
            if (YardButton(new Rect(24, 282, 152, 44), "Crew", primary: collectionCrew)) collectionCrew = true;
            if (YardButton(new Rect(184, 282, 152, 44), "Finds", primary: !collectionCrew)) { collectionCrew = false; Model.MarkFindsSeen(); }
            if (!collectionCrew)
            {
                Model.MarkFindsSeen();
                if (repainting)
                {
                    DrawFindRow(new Rect(24, 338, 312, 112), false);
                    DrawFindRow(new Rect(24, 460, 312, 112), true);
                }
                return;
            }
            if (outfitDraft == null || rosterSlot >= Model.CrewCount) OpenRosterResident(0);
            for (int slot = 0; slot < Model.CrewCount; slot++)
            {
                float x = 24 + slot * 106;
                var outfit = Model.OutfitAt(slot);
                var card = new Rect(x, 338, 100, 80);
                if (PointerButton(card, "resident-" + slot, true)) OpenRosterResident(slot);
                if (repainting) {
                    DrawUiSurface(card, rosterSlot == slot ? 2 : 1);
                    DrawOutfitPortrait(new Rect(x + 25, 340, 50, 53), slot, outfit);
                    GUI.Label(new Rect(x, 392, 100, 24), outfit.name, rosterSlot == slot ? lightCentered : centered);
                }
            }
            DrawOutfitPortrait(new Rect(29, 436, 86, 86), rosterSlot, outfitDraft);
            bool shared = outfitDraft.style == CourtyardOutfits.Shared;
            if (repainting) GUI.Label(new Rect(128, 429, 202, 24), outfitDraft.name + "’s outfit", tileTitle);
            if (shared)
            {
                if (YardButton(new Rect(128, 458, 208, 44), outfitDraft.neck == "" ? "Bandana: off" : "Bandana: on"))
                    outfitDraft.neck = outfitDraft.neck == "" ? CourtyardOutfits.Bandana : "";
                if (YardButton(new Rect(128, 510, 208, 44), outfitDraft.backpack == "" ? "Backpack: off" : "Backpack: on"))
                    outfitDraft.backpack = outfitDraft.backpack == "" ? CourtyardOutfits.Backpack : "";
            }
            else
            {
                if (repainting) GUI.Label(new Rect(128, 457, 208, 40), "Original look\nAlways available", small);
                if (YardButton(new Rect(128, 510, 208, 44), "Try starter outfit"))
                { outfitDraft.style = CourtyardOutfits.Shared; outfitDraft.neck = CourtyardOutfits.Bandana; outfitDraft.backpack = CourtyardOutfits.Backpack; }
            }
            if (shared && outfitDraft.originalStyle != CourtyardOutfits.Shared &&
                YardButton(new Rect(24, 516, 96, 40), "Original look"))
            { outfitDraft.style = outfitDraft.originalStyle; outfitDraft.neck = outfitDraft.backpack = ""; }
            if (YardButton(new Rect(24, 570, 104, 44), "Reset", enabled: OutfitChanged)) OpenRosterResident(rosterSlot);
            if (YardButton(new Rect(136, 570, 200, 44), OutfitChanged ? "Save outfit" : "Outfit saved", primary: true,
                enabled: OutfitChanged) && ApplyRosterOutfit()) OpenRosterResident(rosterSlot);
        }
    }
}
