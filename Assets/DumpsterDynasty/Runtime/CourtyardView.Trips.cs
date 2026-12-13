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
            DrawPanel(new Rect(14,282,332,266));
            if(repainting)
            {
                GUI.Label(new Rect(25,289,310,26),"Choose a scavenge",centered);
                GUI.Label(new Rect(25,315,310,22),$"{Model.AvailableResidents} ready • {Model.ActiveTripCount}/2 trips active",detailCentered);
            }
            for(int i=0;i<2;i++)
            {
                var d=i==0?CourtyardBalance.BackAlley:CourtyardBalance.Backlot;
                var trip=Model.TripAt(i);bool unlocked=Model.DestinationUnlocked(d.Id);float y=343+i*98;
                DrawPanel(new Rect(23,y,314,92));
                if(repainting)
                {
                    if(i==0)DrawBottleCap(34,y+13,28);else DrawClothespin(new Rect(32,y+11,32,32));
                    GUI.Label(new Rect(73,y+5,251,22),d.Name,tileTitle);
                    GUI.Label(new Rect(73,y+26,251,20),i==0?"12s • 1 resident • 2–4 Scrap":"24s • 1 resident • 2–3 Scrap",small);
                    GUI.Label(new Rect(34,y+65,193,19),i==0?"The quick Scrap run":"Laundry lines & planters",small);
                }
                string label=!unlocked?"After Pip joins":trip!=null?"On this trip":Model.CanStartDestination(d.Id)?"Send":"Crew busy";
                if(YardButton(new Rect(228,y+51,100,34),label,primary:true,enabled:Model.CanStartDestination(d.Id)) && Model.TryStartDestination(d.Id))
                    destinationsOpen=false;
            }
        }
        private void DrawAwaySummary()
        {
            if(!Model.HasReturnSummary && !recoveredBackup && !saveIssue)return;
            DrawPanel(new Rect(14,131,332,33));
            if(repainting)
            {
                if(saveIssue || recoveredBackup)
                    GUI.Label(new Rect(23,133,249,29),saveIssue?"Couldn't save your progress":"Recovered your last backup",small);
                else
                {
                    string title=Model.ReturnTrips>0 ? $"{Model.ReturnTrips} return{(Model.ReturnTrips==1?"":"s")} • added" : "While away • added";
                    string amount=$"+{Model.ReturnScrap} Scrap"+(Model.ReturnFoundBottleCap?" • 1 Food":"");
                    // Stay inside the existing strip, clear of its find cue and Details button.
                    GUI.Label(new Rect(23,132,161,15),title,small);
                    GUI.Label(new Rect(23,147,161,15),amount,small);
                    if(Model.HasUnreadFind)GUI.Label(new Rect(185,133,84,29),"New find!",detailCentered);
                }
            }
            if(!saveIssue && YardButton(new Rect(278,133,62,29),recoveredBackup?"OK":"Details"))
            {
                if(recoveredBackup)recoveredBackup=false;
                else { returnsOpen=!returnsOpen;destinationsOpen=collectionOpen=buildOpen=false;CancelResidentGesture(); }
            }
        }
        private void DrawTripReturns()
        {
            DrawPanel(new Rect(14,224,332,324));
            if(repainting)
            {
                GUI.Label(new Rect(25,230,220,25),"Back at the courtyard",tileTitle);
                GUI.Label(new Rect(25,256,310,22),$"Already added: {Model.ReturnScrap} Scrap"+(Model.ReturnFoundBottleCap?" • 1 Food":""),small);
                float y=286;
                foreach(var r in Model.ReturnDetails)
                {
                    GUI.Label(new Rect(25,y,310,18),$"{ResidentName(r.residentId)} • {RouteName(r.destinationId)}",small);
                    GUI.Label(new Rect(25,y+17,310,18),ReceiptReward(r),detailCentered);
                    y+=32;
                }
                if(Model.ReturnAwayScrap>0)GUI.Label(new Rect(25,517,310,22),$"While away: +{Model.ReturnAwayScrap} Scrap",small);
            }
            if(YardButton(new Rect(268,231,68,31),"Done",primary:true)) { Model.AcknowledgeReturn();returnsOpen=false; }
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
            GUI.Label(new Rect(rect.x+72,rect.y+10,230,23),backlot?"Apartment Backlot":"Back Alley",tileTitle);
            GUI.Label(new Rect(rect.x+72,rect.y+35,230,23),owned?(backlot?CourtyardBalance.ClothespinName:CourtyardModel.FirstFindName):"An undiscovered keepsake",small);
            GUI.Label(new Rect(rect.x+72,rect.y+64,230,36),owned?(backlot?"A painted seven. A lucky laundry day.":"A tiny piece of the big city."):
                backlot?(Model.Recruit==null?"Opens when Pip joins":"Found on your first Backlot return"):"Found on your first Alley return",detailCentered);
        }
    }
}
