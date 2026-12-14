using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using DumpsterDynasty;
using UnityEditor;
using UnityEngine;

public static class SteppedPoseSmoke
{
    static void Check(bool pass, string message) { if (!pass) throw new Exception(message); }
    static void Close(Vector2 a, Vector2 b, string message) => Check(Vector2.Distance(a,b)<.002f,message);
    public static void Run()
    {
        try
        {
            // Pixel-space pivot stays fixed for the same authored pose regardless of DPI,
            // safe-area translation, world position or facing. This failed in the old GUI path.
            foreach(float dpi in new[]{.8888889f,1f,2.083333f,3f})
            foreach(Vector2 offset in new[]{Vector2.zero,new Vector2(12,173),new Vector2(0,249)})
            foreach(Vector2 foot in new[]{new Vector2(45,310),new Vector2(180,450),new Vector2(310,280)})
            foreach(bool left in new[]{false,true})
            for(int i=0;i<320;i++)
            {
                float age=i*.01f;
                CourtyardView.EvaluateKeepsakePose(age,left,out var s,out var e,out var p,out float tilt);
                Check(Mathf.Abs(Vector2.Distance(s,e)-8)<.002f&&Mathf.Abs(Vector2.Distance(e,p)-8)<.002f,"Changed keepsake limb dimensions");
                Check(Vector2.Distance(s,p)<10,"Straight keepsake reach");
                Vector2 paw=foot+p*CourtyardProjection.ActorScale;
                Matrix4x4 canvas=Matrix4x4.TRS(offset,Quaternion.identity,new Vector3(dpi,dpi,1));
                Matrix4x4 prop=CourtyardView.KeepsakePropMatrix(canvas,paw,tilt);
                Close(prop.MultiplyPoint3x4(paw),canvas.MultiplyPoint3x4(paw),"Prop orbited around wrong coordinate space");
                Check(Mathf.Abs(((Vector2)prop.MultiplyVector(Vector3.right)).magnitude-dpi)<.002f,"Prop changed size");
                if(i<319&&CourtyardView.KeepsakePoseFrame(age)==CourtyardView.KeepsakePoseFrame(age+.009f))
                {
                    CourtyardView.EvaluateKeepsakePose(age+.009f,left,out var ns,out var ne,out var np,out float nt);
                    Close(s,ns,"Shoulder drift");Close(e,ne,"Interpolated elbow");Close(p,np,"Interpolated paw");Check(tilt==nt,"Interpolated prop");
                }
            }
            var art=XDocument.Load(Path.Combine(Application.dataPath,"../Docs/Art/SortContacts.svg"));
            var texture=Resources.Load<Texture2D>("RaccoonRowSortContacts");
            Check(texture!=null&&texture.width==1024&&texture.height==1024,"Missing registered contact atlas");
            foreach(bool flipped in new[]{false,true})for(int transfer=0;transfer<2;transfer++)
            {
                var center=CourtyardModel.PlotCenter(8);var foot=CourtyardProjection.ToScreen(CourtyardModel.SortApproach(8));
                var poses=new HashSet<int>();
                for(int i=0;i<1800;i++)
                {
                    float age=i*.001f;int pose=CourtyardView.SortContactPose(age,transfer);poses.Add(pose);
                    Check(pose>=0&&pose<4,"Unknown authored arm cell");
                    var uv=CourtyardView.SortContactUv(pose,flipped?3:2);
                    Check(uv.width==.25f&&uv.height==.25f&&uv.x>=0&&uv.xMax<=1&&uv.y>=0&&uv.yMax<=1,"Arm cell stretched or double mirrored");
                    CourtyardView.EvaluateProjectedSortingPose(center,transfer,age,out var prop,out bool held,flipped);
                    var paw=CourtyardView.EvaluateSortingArm(foot/CourtyardProjection.ActorScale,prop/CourtyardProjection.ActorScale,age,held,out var shoulder,out var lean,flipped);
                    Check(Vector2.Distance(shoulder,paw)<12,"Authored contact exceeds compact shoulder/paw envelope");
                    Check(lean==Vector2.zero,"Torso slid toward contact");
                    if(pose!=0)
                    {
                        var cell=art.Descendants().Single(x=>(string)x.Attribute("id")=="arms-"+(flipped?1:0)+"-"+pose);
                        var registered=new Vector2(float.Parse((string)cell.Attribute("data-paw-x"),CultureInfo.InvariantCulture),float.Parse((string)cell.Attribute("data-paw-y"),CultureInfo.InvariantCulture));
                        var rendered=foot+(registered-new Vector2(200,388))*.135f*CourtyardProjection.ActorScale;
                        Close(rendered,prop,"Authored raster paw does not meet washer");
                        Check(prop.x<foot.x,"Mirrored work hand moved outside bench side");
                    }
                    if(held)Close(paw*CourtyardProjection.ActorScale,prop,"Paw lost washer contact");
                    if(i<1799&&CourtyardView.SortingPoseFrame(age)==CourtyardView.SortingPoseFrame(age+.0009f))
                    {
                        CourtyardView.EvaluateProjectedSortingPose(center,transfer,age+.0009f,out var next,out _,flipped);
                        Close(prop,next,"Sort prop interpolated between chosen poses");
                        Check(pose==CourtyardView.SortContactPose(age+.0009f,transfer),"Sort arm drifted within authored hold");
                    }
                }
                Check(poses.SetEquals(new[]{0,1,2,3}),"Sort did not use exactly four authored silhouettes");
            }
            Check(CourtyardModel.SortSeconds==1.8f&&CourtyardModel.KeepsakeSeconds==3.2f,"Activity timing changed");
            Debug.Log("RR_STEPPED_POSE_PASS four whole-arm cells, SVG/raster paw registration, bench-side contacts both facings/transfers, finite holds, keepsake DPI/safe-area pivot invariance");
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
