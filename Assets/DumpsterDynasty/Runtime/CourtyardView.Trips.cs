using UnityEngine;

namespace DumpsterDynasty
{
    public sealed partial class CourtyardView
    {
        private bool destinationsOpen, returnsOpen;
        private Texture2D clothespin;
        private static string RouteName(string id) => CourtyardBalance.Destination(id)?.Name ?? "Earlier trip";
        private string ResidentName(string id)
        {
            int slot=CourtyardModel.ResidentSlot(id);
            return slot<0 ? "Crew" : Model.OutfitAt(slot).name;
        }
        private static string ReceiptFindName(string id) => id == CourtyardBalance.ClothespinId ? CourtyardBalance.ClothespinName :
            id == CourtyardBalance.FirstFindId ? CourtyardBalance.FirstFindName : "";
        private static string ReceiptReward(TripReceipt receipt)
        {
            string reward = $"+{receipt.scrap} Scrap";
            string find = ReceiptFindName(receipt.findId);
            // Name the keepsake beside its actual traveler. Ownership remains in Collection;
            // this is an already-paid receipt, never another collect action.
            return find != "" ? reward + " • " + find :
                reward + $" • {receipt.count} return{(receipt.count == 1 ? "" : "s")}";
        }
        private static string TripStatus(CourtyardModel.Trip t) => t.Stage==CourtyardModel.TripStage.Departing ? "Heading out" :
            t.Stage==CourtyardModel.TripStage.Returning ? "Coming home" : $"0:{Mathf.CeilToInt(t.Remaining):00}";
        private void DrawScavenge()
        {
            if(Model.ActiveTripCount==0) return;
            for(int i=0;i<2;i++)
            {
                var trip=Model.TripAt(i);if(trip==null)continue;
                float x=i==0?14:183;
                DrawPanel(new Rect(x,78,163,49));
                DrawOutfitPortrait(new Rect(x+7,87,26,29),trip.ResidentSlot,Model.OutfitAt(trip.ResidentSlot));
                GUI.Label(new Rect(x+39,80,119,21),RouteName(trip.DestinationId),detailCentered);
                GUI.Label(new Rect(x+36,102,122,20),Model.OutfitAt(trip.ResidentSlot).name+" • "+TripStatus(trip),detailCentered);
            }
        }
        private void DrawDestinations()
        {
            DrawPanel(new Rect(14, 282, 332, 342));
            if (repainting)
            {
                GUI.Label(new Rect(25, 292, 250, 28), "Choose a scavenge", tileTitle);
                GUI.Label(new Rect(25, 320, 250, 20), $"{Model.AvailableResidents} ready • {Model.ActiveTripCount}/2 trips active", small);
            }
            if (YardButton(new Rect(282, 292, 54, 44), "Close")) { destinationsOpen = false; return; }
            for (int i = 0; i < 2; i++)
            {
                var d = i == 0 ? CourtyardBalance.BackAlley : CourtyardBalance.Backlot;
                var trip = Model.TripAt(i); bool unlocked = Model.DestinationUnlocked(d.Id); float y = 351 + i * 126;
                DrawUiSurface(new Rect(24, y, 312, 116), 1);
                if (repainting)
                {
                    if (i == 0) DrawBottleCap(34, y + 11, 30); else DrawClothespin(new Rect(33, y + 9, 32, 34));
                    GUI.Label(new Rect(74, y + 7, 251, 22), d.Name, tileTitle);
                    GUI.Label(new Rect(74, y + 30, 251, 20), i == 0 ? "12s • 2–4 Scrap" : "24s • 2–3 Scrap", small);
                    GUI.Label(new Rect(34, y + 64, 180, 40), i == 0 ? "The quick Scrap run" : "Laundry lines\n& planters", small);
                }
                string label = !unlocked ? "After Pip" : trip != null ? "On this trip" : Model.CanStartDestination(d.Id) ? "Send" : "Crew busy";
                if (YardButton(new Rect(225, y + 62, 101, 44), label, primary: true, enabled: Model.CanStartDestination(d.Id)) && Model.TryStartDestination(d.Id))
                    destinationsOpen = false;
            }
        }
        private void DrawAwaySummary()
        {
            // The detailed receipt replaces its compact summary, so paid rewards are shown once.
            if (returnsOpen || (!Model.HasReturnSummary && !recoveredBackup && !saveIssue)) return;
            float y = ReturnSummaryRect.y;
            DrawPanel(ReturnSummaryRect);
            if (repainting)
            {
                if (saveIssue || recoveredBackup)
                    GUI.Label(new Rect(24, y + 4, 247, 40), saveIssue ? "Couldn't save your progress" : "Recovered your last backup", small);
                else
                {
                    string title = Model.ReturnDetails.Count == 1 ? ResidentName(Model.ReturnDetails[0].residentId) + " returned" :
                        Model.ReturnTrips > 0 ? $"{Model.ReturnTrips} returns" : "While you were away";
                    string amount = $"{Model.ReturnScrap} Scrap added" + (Model.ReturnFoundBottleCap ? " • 1 Food" : "") +
                        (Model.HasUnreadFind ? " • New find" : "");
                    GUI.Label(new Rect(24, y + 4, 247, 21), title, tileTitle);
                    GUI.Label(new Rect(24, y + 25, 247, 20), amount, small);
                }
            }
            if (!saveIssue && YardButton(new Rect(278, y + 4, 58, 44), recoveredBackup ? "OK" : "Details"))
            {
                if (recoveredBackup) recoveredBackup = false;
                else { returnsOpen = true; destinationsOpen = collectionOpen = buildOpen = false; CancelResidentGesture(); }
            }
        }
        private void DrawTripReturns()
        {
            float height = 126 + Model.ReturnDetails.Count * 40 + (Model.ReturnAwayScrap > 0 ? 24 : 0);
            float top = 624 - height;
            DrawPanel(new Rect(14, top, 332, height));
            if (repainting)
            {
                GUI.Label(new Rect(25, top + 10, 310, 27), "Back at the courtyard", tileTitle);
                GUI.Label(new Rect(25, top + 38, 310, 23), "Rewards already added" +
                    (Model.ReturnFoundBottleCap ? " • 1 Food" : ""), small);
                float y = top + 68;
                foreach (var r in Model.ReturnDetails)
                {
                    GUI.Label(new Rect(25, y, 310, 18), $"{ResidentName(r.residentId)} • {RouteName(r.destinationId)}", tileTitle);
                    GUI.Label(new Rect(25, y + 18, 310, 18), ReceiptReward(r), small);
                    y += 40;
                }
                if (Model.ReturnAwayScrap > 0) GUI.Label(new Rect(25, y, 310, 22), $"While away: +{Model.ReturnAwayScrap} Scrap", small);
            }
            if (YardButton(new Rect(24, 570, 312, 44), "Done", primary: true)) { Model.AcknowledgeReturn(); returnsOpen = false; }
        }
        private void DrawClothespin(Rect rect)
        {
            if(!repainting)return;
            if(clothespin==null)clothespin=Resources.Load<Texture2D>("RaccoonRowNumberedClothespin");
            if(clothespin!=null)GUI.DrawTexture(rect,clothespin,ScaleMode.ScaleToFit,true);
        }
        private void DrawFindRow(Rect rect,bool backlot)
        {
            bool owned=backlot?Model.HasClothespin:Model.HasBottleCap;
            DrawUiSurface(rect,1);
            if(owned) { if(backlot)DrawClothespin(new Rect(rect.x+12,rect.y+25,48,48));else DrawBottleCap(rect.x+14,rect.y+30,43); }
            else GUI.Label(new Rect(rect.x+12,rect.y+29,48,48),"?",heading);
            GUI.Label(new Rect(rect.x+72,rect.y+10,230,23),owned?(backlot?CourtyardBalance.ClothespinName:CourtyardModel.FirstFindName):"Undiscovered find",tileTitle);
            GUI.Label(new Rect(rect.x+72,rect.y+35,230,23),backlot?"Apartment Backlot":"Back Alley",small);
            GUI.Label(new Rect(rect.x+72,rect.y+64,230,36),owned?(backlot?"A painted seven.\nA lucky laundry day.":"A tiny piece of the big city."):
                backlot?(Model.Recruit==null?"Opens when Pip joins":"Your first Backlot return"):"Your first Alley return",small);
        }
    }
}
