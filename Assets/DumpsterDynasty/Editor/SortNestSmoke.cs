using System;
using System.Reflection;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

public static class SortNestSmoke
{
    private static void Require(bool value,string message){if(!value)throw new Exception(message);}
    public static void Run()
    {
        try { VerifyRoutes(); VerifyLoop(); VerifyReach(); Debug.Log("RR_SORT_NEST_PASS"); EditorApplication.Exit(0); }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    private static void VerifyRoutes()
    {
        var nav=new CourtyardNavigation(15,8);
        Vector2[] outside={new Vector2(114,540),new Vector2(114,425),new Vector2(20,475),new Vector2(220,475)};
        int segments=0;
        foreach(var start in outside)foreach(var goal in outside)
        {
            if(start==goal)continue;
            float expected=nav.Route(start,goal,out _),distance=0;Vector2 pos=start;
            for(int step=0;step<32&&pos!=goal;step++)
            {
                float cost=nav.Route(pos,goal,out Vector2 next);
                Require(!float.IsInfinity(cost)&&next!=pos,"Outdoor route failed or used a stationary fallback.");
                for(int sample=1;sample<100;sample++)Require(!CourtyardNavigation.Nest.Contains(Vector2.Lerp(pos,next,sample/100f)),"Outdoor shortcut crossed the Nest.");
                distance+=Vector2.Distance(pos,next);pos=next;segments++;
            }
            Require(pos==goal&&Mathf.Abs(distance-expected)<.02f,"Outdoor route is not its shortest visible-corner route.");
        }
        for(int slot=0;slot<3;slot++)foreach(var start in outside)
        {
            var approach=nav.ForNook(slot);Vector2 goal=CourtyardModel.NestSpot(slot);
            foreach(bool leaving in new[]{false,true})
            {
                Vector2 pos=leaving?goal:start,end=leaving?CourtyardNavigation.GateMouth:goal;
                for(int step=0;step<32&&pos!=end;step++)
                {
                    float cost=approach.Route(pos,end,out Vector2 next);
                    Require(!float.IsInfinity(cost)&&next!=pos,"Nook approach/exit cannot finish: "+slot+" "+pos+" -> "+end);
                    for(int sample=1;sample<100;sample++)
                    {
                        Vector2 point=Vector2.Lerp(pos,next,sample/100f);
                        for(int other=0;other<3;other++)if(other!=slot)Require(!CourtyardNavigation.Bedding(other).Contains(point),"Nook route walks through another mat.");
                    }
                    if(CourtyardNavigation.Nest.Contains(pos)!=CourtyardNavigation.Nest.Contains(next))
                    {
                        float t=(CourtyardNavigation.Nest.yMax-pos.y)/(next.y-pos.y);
                        float x=Mathf.Lerp(pos.x,next.x,t);
                        Require(t>=0&&t<=1&&x>=98-.01f&&x<=134+.01f,"Nook route crossed a solid side instead of the entrance.");
                    }
                    pos=next;segments++;
                }
                Require(pos==end,"Nook route did not terminate.");
            }
        }
        Vector2 blocked=new Vector2(50,451);Require(float.IsInfinity(nav.Route(blocked,CourtyardNavigation.GateMouth,out Vector2 stationary))&&stationary==blocked,"Blocked point got a straight-line fallback.");
        Debug.Log("RR_NEST_ROUTE_PASS "+segments+" routed segments; front/rear/both ends; each nook; entrance-only crossing; other mats blocked; shortest outdoor paths; no blocked fallback");
    }
    private static void VerifyLoop()
    {
        int segments=0;
        foreach(int stash in new[]{15,36})foreach(bool upgraded in new[]{false,true})foreach(bool flip in new[]{false,true})
        {
            long now=639000000000000000;
            var state=new CourtyardModel().Capture(now);state.stashPlot=stash;state.sortPlot=upgraded?8:-1;state.trips=2;state.nestUpgraded=state.recruited=upgraded;state.sortFlipped=upgraded&&flip;
            var yard=CourtyardModel.Restore(state,now);bool[] rested=new bool[yard.CrewCount];bool[] exited=new bool[yard.CrewCount];
            for(int tick=0;tick<4800;tick++)
            {
                var previous=new Vector2[yard.CrewCount];for(int i=0;i<previous.Length;i++)previous[i]=yard.ResidentAt(i).Position;
                yard.Tick(.025f);
                for(int i=0;i<previous.Length;i++)
                {
                    var r=yard.ResidentAt(i);var graph=yard.Navigation.ForResident(i,previous[i],r.Position);
                    Require(graph.Clear(previous[i],r.Position),"Actual walk segment crossed a rail/mat: "+i+" "+r.Activity+" "+previous[i]+" -> "+r.Position);
                    rested[i]|=r.Activity==CourtyardModel.Activity.Rest&&r.Position==CourtyardModel.NestSpot(i);
                    exited[i]|=rested[i]&&!CourtyardNavigation.Nest.Contains(r.Position);
                    segments++;
                }
            }
            Debug.Log($"RR_LOOP_STATE tier={upgraded} flip={flip} rested={string.Join(",",rested)} exited={string.Join(",",exited)} sorted={yard.ItemsSorted} snacks={yard.SnacksTaken}");
            for(int i=0;i<yard.CrewCount;i++) Debug.Log($"RR_LOOP_ACTOR {i} {yard.ResidentAt(i).Activity} {yard.ResidentAt(i).Position}");
            Require(Array.TrueForAll(rested,v=>v)&&Array.TrueForAll(exited,v=>v)&&(!upgraded||yard.ItemsSorted>0)&&yard.SnacksTaken>0,"Live loop stuck at a mat, work contact, or entrance.");
            var reload=CourtyardModel.Restore(yard.Capture(now),now);
            Require(reload.StashPlot==stash&&reload.SortPlot==(upgraded?8:-1)&&reload.SortFlipped==(upgraded&&flip)&&reload.CrewCount==yard.CrewCount,"Layout/facing/save compatibility changed.");
            typeof(CourtyardModel).GetField("interactionSlot",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(yard,0);
            var canLand=typeof(CourtyardModel).GetMethod("CanLandResident",BindingFlags.Instance|BindingFlags.NonPublic);
            Require((bool)canLand.Invoke(yard,new object[]{new Vector2(114,540)}),"Clear front approach rejected a valid drop.");
            for(int i=0;i<3;i++)Require(!(bool)canLand.Invoke(yard,new object[]{CourtyardModel.NestSpot(i)}),"Drop accepted a Nest mat.");
            Require(!(bool)canLand.Invoke(yard,new object[]{new Vector2(114,449)}),"Drop accepted the rear rail.");
        }
        Debug.Log("RR_NEST_LOOP_PASS "+segments+" actual Tick segments; both tiers/facings; all sleepers enter and leave; work/cookies continue; layout reload and blocked Nest drops");
    }
    private static void VerifyReach()
    {
        Vector2 center=CourtyardModel.PlotCenter(8),foot=CourtyardProjection.ToScreen(CourtyardModel.SortApproach(8));float maximum=0;
        foreach(bool flip in new[]{false,true})for(int transfer=0;transfer<2;transfer++)for(int frame=0;frame<=180;frame++)
        {
            float age=frame*.01f;CourtyardView.EvaluateProjectedSortingPose(center,transfer,age,out Vector2 prop,out bool held,flip);
            Vector2 paw=CourtyardView.EvaluateSortingArm(foot/CourtyardProjection.ActorScale,prop/CourtyardProjection.ActorScale,age,held,out Vector2 shoulder,out Vector2 lean,flip);
            float span=Vector2.Distance(paw,shoulder);maximum=Mathf.Max(maximum,span);
            Require(span<12f&&lean==Vector2.zero,"Compact pose approaches a straight arm or shifts planted body.");
            Require(!held||Vector2.Distance(paw*CourtyardProjection.ActorScale,prop)<.001f,"Shortened prop lost contact.");
        }
        Debug.Log("RR_COMPACT_SORT_PASS both near-edge transfers/facings; max shoulder/paw span="+maximum+"; authored whole-arm cells; zero body translation; full phase contact");
    }
}
