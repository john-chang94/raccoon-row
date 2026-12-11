using System;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class OutfitInteractionSmoke {
 const BindingFlags P=BindingFlags.Instance|BindingFlags.NonPublic;
 const string Running="RaccoonRow.OutfitInteractionSmoke";
 static CourtyardView view;
 static object Call(string name,params object[] values)=>typeof(CourtyardView).GetMethod(name,P).Invoke(view,values);
 static void Set(string name,object value)=>typeof(CourtyardView).GetField(name,P).SetValue(view,value);
 static T Get<T>(string name)=>(T)typeof(CourtyardView).GetField(name,P).GetValue(view);
 static void Require(bool b,string m){if(!b)throw new Exception(m);}
 static void Pointer(Vector2 p,TouchPhase phase,float now)=>Call("ProcessResidentPointer",71,p,phase,now);
 public static void Run(){if(!Application.isBatchMode)throw new Exception("Use isolated tests");EditorApplication.delayCall+=()=>{EditorSceneManager.OpenScene("Assets/DumpsterDynasty/Scenes/Courtyard.unity");SessionState.SetBool(Running,true);EditorApplication.isPlaying=true;};}
 [InitializeOnLoadMethod]static void Register(){if(SessionState.GetBool(Running,false))EditorApplication.update+=Verify;}
 static void Verify(){
  if(!EditorApplication.isPlaying)return;view=UnityEngine.Object.FindFirstObjectByType<CourtyardView>();if(view?.Model==null)return;
  EditorApplication.update-=Verify;SessionState.EraseBool(Running);
  try{
   for(int combo=0;combo<4;combo++)for(int facing=0;facing<2;facing++){
    long ticks=DateTime.UtcNow.Ticks;var seed=new CourtyardModel().Capture(ticks);seed.trips=2;seed.nestUpgraded=true;seed.food=1;var yard=CourtyardModel.Restore(seed,ticks);yard.TryRecruit();
    yard.TrySetOutfit(2,CourtyardOutfits.Shared,combo<2?CourtyardOutfits.Bandana:"",combo%2==0?CourtyardOutfits.Backpack:"");
    typeof(CourtyardView).GetProperty("Model").SetValue(view,yard);var actor=yard.ResidentAt(2);
    typeof(CourtyardModel.Raccoon).GetProperty("Activity").SetValue(actor,CourtyardModel.Activity.Roam);
    typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(actor,new Vector2(280,400));
    Get<bool[]>("projectedFacesLeft")[2]=facing==1;
    Vector2 hit=CourtyardProjection.ToScreen(actor.Position)-new Vector2(0,22);float now=Time.unscaledTime;
    Pointer(hit,TouchPhase.Began,now);Pointer(hit,TouchPhase.Ended,now+.1f);Require(Get<object>("residentGesture").ToString()=="Tap","Shared tap failed");Call("CancelResidentGesture");
    Pointer(hit,TouchPhase.Began,now);Pointer(hit,TouchPhase.Stationary,now+.4f);Require(Get<object>("residentGesture").ToString()=="Held","Shared hold failed");
    Vector2 ground=new Vector2(270,440);Vector2 end=CourtyardProjection.ToScreen(ground)-Get<Vector2>("residentGroundOffset");
    Pointer(end,TouchPhase.Moved,now+.5f);Require(Get<bool>("residentFacesLeft")== (end.x<hit.x),"Shared drag facing failed");
    Pointer(end,TouchPhase.Ended,now+.6f);Require(Get<object>("residentGesture").ToString()=="Drop"&&Vector2.Distance(actor.Position,ground)<.01f,"Shared valid drop failed");Call("CancelResidentGesture");
    var saved=yard.Capture(ticks);var reloaded=CourtyardModel.Restore(saved,ticks);Require(reloaded.OutfitAt(2).neck==yard.OutfitAt(2).neck&&reloaded.OutfitAt(2).backpack==yard.OutfitAt(2).backpack,"Gesture lost outfit");
    hit=CourtyardProjection.ToScreen(actor.Position)-new Vector2(0,22);Pointer(hit,TouchPhase.Began,now);Pointer(hit,TouchPhase.Stationary,now+.4f);Pointer(new Vector2(180,200),TouchPhase.Ended,now+.5f);Require(Get<object>("residentGesture").ToString()=="None","Invalid drop was accepted");
    typeof(CourtyardModel.Raccoon).GetProperty("Activity").SetValue(actor,CourtyardModel.Activity.Sort);Pointer(hit,TouchPhase.Began,now);Require(Get<object>("residentGesture").ToString()=="None","Busy shared resident accepted tap");
    Set("collectionOpen",true);Require((bool)Call("ResidentGestureInterrupted",1),"Roster did not gate resident input");Set("collectionOpen",false);
    Debug.Log("RR_OUTFIT_INPUT_PASS combo="+combo+" facing="+facing+" synthetic touch phases: tap hold drag valid/invalid drop busy roster gating save");
   }
   EditorApplication.Exit(0);
  }catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
 }
}
