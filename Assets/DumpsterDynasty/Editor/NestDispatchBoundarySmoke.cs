using System;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;
public static class NestDispatchBoundarySmoke {
 static void Require(bool value,string message){if(!value)throw new Exception(message);}
 public static void Run(){try{
  int segments=0,cases=0;
  foreach(bool upgraded in new[]{false,true})foreach(Vector2 point in new[]{new Vector2(203.0099f,472.041f),new Vector2(203.0099f,500),new Vector2(116,512.0099f),new Vector2(24.9901f,487)})
  for(int slot=0;slot<(upgraded?3:2);slot++){
   var state=new CourtyardModel().Capture(DateTime.UtcNow.Ticks);state.stashPlot=8;state.nestUpgraded=upgraded;state.recruited=upgraded;state.trips=upgraded?2:0;
   var m=CourtyardModel.Restore(state,state.savedUtcTicks,()=>0);var r=m.ResidentAt(slot);
   typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(r,point);
   typeof(CourtyardModel).GetField("nextTravelSlot",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(m,slot);
   var n=m.Navigation.ForResident(slot,point,CourtyardNavigation.GateMouth);
   Require(m.Navigation.Walkable(point)&&n.Walkable(point)&&!float.IsInfinity(n.Route(point,CourtyardNavigation.GateMouth,out _)),"Graph handoff blocks a valid exterior point: "+point);
   Require(m.TryStartScavenge()&&m.TravelSlot==slot,"Boundary fixture did not dispatch the chosen resident");int trips=m.CompletedTrips;
   for(int i=0;i<4000&&m.CompletedTrips==trips;i++){
    Vector2 before=r.Position;var stage=m.ScavengeStage;m.Tick(.01667f);
    if(stage==CourtyardModel.TripStage.Departing&&before.y>=CourtyardNavigation.GateMouth.y&&r.Position.y>=CourtyardNavigation.GateMouth.y){Require(m.Navigation.ForResident(slot,before,r.Position).Clear(before,r.Position),"Gate route crossed a solid");segments++;}
   }
   Require(m.CompletedTrips==trips+1&&m.Scrap==state.scrap+2,"Boundary dispatch did not return exactly once");cases++;
  }
  Debug.Log("RR_NEST_DISPATCH_BOUNDARY_PASS "+cases+" exact/adjacent boundary starts, both tiers/all residents; "+segments+" clear departure segments; outer Nest footprint unchanged");EditorApplication.Exit(0);
 }catch(Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);}}
}
