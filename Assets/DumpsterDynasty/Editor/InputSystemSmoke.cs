using System;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Phase = UnityEngine.InputSystem.TouchPhase;

public static class InputSystemSmoke
{
    const BindingFlags P = BindingFlags.Instance | BindingFlags.NonPublic;
    const string Running = "RR.InputSystemSmoke";
    static CourtyardView view;
    static Touchscreen screen;
    static Mouse mouse;
    static CourtyardPointer pointer;
    static object Call(string n, params object[] a) => typeof(CourtyardView).GetMethod(n, P).Invoke(view, a);
    static T Field<T>(string n) => (T)typeof(CourtyardView).GetField(n, P).GetValue(view);
    static void Set(string n, object v) => typeof(CourtyardView).GetField(n,P).SetValue(view,v);
    static string State => Field<object>("residentGesture").ToString();
    static void Check(bool yes, string message) { if (!yes) throw new Exception(message); }
    public static void Run()
    {
        if (!Application.isBatchMode) throw new Exception("Use isolated batch project");
        EditorApplication.delayCall += () => {
            EditorSceneManager.OpenScene("Assets/DumpsterDynasty/Scenes/Courtyard.unity");
            SessionState.SetBool(Running,true); EditorApplication.isPlaying=true;
        };
    }
    [InitializeOnLoadMethod] static void Register()
    { if(SessionState.GetBool(Running,false)) EditorApplication.update+=Verify; }
    static Vector2 Physical(Vector2 p)
    {
        CourtyardView.CanvasViewport(new Vector2(Screen.width,Screen.height),Screen.safeArea,out float scale,out Vector2 offset);
        Vector2 q=p*scale+offset;return new Vector2(q.x,Screen.height-q.y);
    }
    static void Touch(int id, Vector2 p, Phase phase) => InputSystem.QueueStateEvent(screen,
        new TouchState {touchId=id,position=Physical(p),phase=phase});
    static void Step()
    {
        InputSystem.Update();
        Call("UpdateCourtyardPointer"); Call("UpdateBuildingPointer");
        Call("UpdatePlacementPointer"); Call("UpdateResidentPointer");
    }
    static void Reset()
    {
        InputSystem.ResetDevice(screen);InputSystem.ResetDevice(mouse);
        Call("CancelAllPointers"); Step(); Step();
    }
    static void Verify()
    {
        if(!EditorApplication.isPlaying)return;
        view=UnityEngine.Object.FindFirstObjectByType<CourtyardView>();if(view?.Model==null)return;
        EditorApplication.update-=Verify;SessionState.EraseBool(Running);
        try {
#if !ENABLE_INPUT_SYSTEM || ENABLE_LEGACY_INPUT_MANAGER
            throw new Exception("Must compile with new input only");
#endif
            view.enabled=false;pointer=Field<CourtyardPointer>("pointer");pointer.Enable();
            screen=InputSystem.AddDevice<Touchscreen>();mouse=InputSystem.AddDevice<Mouse>();
            var model=KeepsakeSmoke.Seed();typeof(CourtyardView).GetProperty("Model").SetValue(view,model);
            var starts=new[]{new Vector2(70,405),new Vector2(180,405),new Vector2(280,405)};
            for(int i=0;i<3;i++) {
                var resident=model.ResidentAt(i);typeof(CourtyardModel.Raccoon).GetProperty("Position").SetValue(resident,starts[i]);
                typeof(CourtyardModel.Raccoon).GetProperty("Activity").SetValue(resident,CourtyardModel.Activity.Roam);
            }
            long ticks=DateTime.UtcNow.Ticks;string saved=JsonUtility.ToJson(model.Capture(ticks));
            for(int slot=0;slot<3;slot++) {
                Reset();Vector2 hit=CourtyardProjection.ToScreen(starts[slot])-new Vector2(0,22);
                Touch(71,hit,Phase.Began);Step();Check(State=="Pressed"&&Field<int>("gestureSlot")==slot&&pointer.Id==71,"Touch identity/slot");
                Touch(71,hit,Phase.Ended);Step();Check(State=="Tap","Tap missing");
                Reset();Touch(71,hit,Phase.Began);Step();Set("residentGestureStart",Time.unscaledTime-.349f);Step();Check(State=="Pressed","Hold too early");
                Set("residentGestureStart",Time.unscaledTime-.351f);Step();Check(State=="Held","Stationary hold missing");
                Touch(71,hit,Phase.Ended);Step();Check(State=="Drop","Valid drop missing");
                Reset();Touch(71,hit,Phase.Began);Step();Touch(99,hit+Vector2.right*8,Phase.Began);Step();Check(State=="None","Second finger did not cancel");
                Touch(71,hit,Phase.Ended);Step();Check(State=="None","Remaining finger stole gesture");Touch(99,hit,Phase.Ended);Step();Step();
                Reset();Touch(71,hit,Phase.Began);Step();Call("OnApplicationFocus",false);Step();Check(State=="None","Focus cancel");Touch(71,hit,Phase.Ended);Step();Check(State=="None","Focus release reacted");
                Reset();Touch(71,hit,Phase.Began);Step();Touch(71,hit,Phase.Canceled);Step();Check(State=="None","OS touch cancel");
            }
            Reset();Check(JsonUtility.ToJson(model.Capture(ticks))==saved,"Input changed save/outfits/resources");
            Vector2 pip=CourtyardProjection.ToScreen(starts[2])-new Vector2(0,22);
            Touch(123,pip,Phase.Began);Touch(123,pip,Phase.Ended);Step();Check(State=="Pressed","Sub-frame contact lost begin");Step();Check(State=="Tap","Sub-frame contact lost end");
            Reset();InputSystem.QueueStateEvent(mouse,new MouseState{position=Physical(pip),buttons=1});Step();Check(State=="Pressed","Mouse begin state="+State+" count="+pointer.Count+" phase="+pointer.Phase+" id="+pointer.Id+" pressed="+mouse.leftButton.isPressed+" edge="+mouse.leftButton.wasPressedThisFrame+" touches="+UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches.Count);
            Set("residentGestureStart",Time.unscaledTime-.36f);Step();Check(State=="Held","Stationary mouse hold");
            InputSystem.QueueStateEvent(mouse,new MouseState{position=Physical(pip)});Step();Check(State=="Drop","Mouse release");
            Reset();var rect=new Rect(20,560,100,50);Call("PointerButton",rect,"test",true);
            Touch(7,rect.center,Phase.Began);Step();Touch(7,rect.center,Phase.Ended);Step();
            Check((bool)Call("PointerButton",rect,"test",true),"UI release missing");Check(!(bool)Call("PointerButton",rect,"test",true),"UI click repeated on another GUI pass");Check(State=="None","UI clicked through");
            Reset();Touch(7,rect.center,Phase.Began);Step();Touch(7,rect.center+Vector2.right*20,Phase.Moved);Step();Touch(7,rect.center+Vector2.right*100,Phase.Ended);Step();Check(!(bool)Call("PointerButton",rect,"test",true),"UI release outside clicked");
            Reset();Touch(7,rect.center,Phase.Began);Step();Touch(7,rect.center+Vector2.right*100,Phase.Moved);Step();Touch(7,rect.center,Phase.Ended);Step();Check((bool)Call("PointerButton",rect,"test",true),"Button lost original press/return capture semantics");
            Reset();var selection=Enum.Parse(typeof(CourtyardView).GetNestedType("BuildingSelection",BindingFlags.NonPublic),"Nest");Call("SelectBuilding",selection);
            Touch(7,rect.center+new Vector2(0,-400),Phase.Began);Step();Touch(7,rect.center+new Vector2(0,-400),Phase.Ended);Step();Check(Field<object>("selectedBuilding").ToString()=="None","Outside dismissal");
            Debug.Log("RR_INPUT_SYSTEM_PASS new-only, real queued device events: three residents, stable touch IDs, short tap, .349/.351 hold, stationary mouse, drop, second finger, OS cancel, focus, UI one-shot/capture/ownership, save parity");
            pointer.Disable();InputSystem.RemoveDevice(screen);InputSystem.RemoveDevice(mouse);EditorApplication.Exit(0);
        } catch(Exception e) { Debug.LogException(e);EditorApplication.Exit(1); }
    }
}
