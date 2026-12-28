using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using A=StreetSidearm;
internal sealed partial class WristRig {
    struct Gauge {public V p;public int a,b;public float w;}
    Gauge[] probes;
    void SurveyGeometry(Mesh surface){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetSidearm")<0)return;
        var v=surface.vertices;
        var links=new List<Vector4>();surface.GetUVs(1,links);
        var list=new List<Gauge>();
        for(int i=0;i<v.Length;i+=3){
            var b=links[i];
            if(b.w*255>2.5f)continue;
            list.Add(new Gauge{p=v[i],a=RoundToInt(b.x*255),b=RoundToInt(b.y*255),w=b.z});
        }
        probes=list.ToArray();
    }
    internal float maxResidual,maxShift,maxJointChange,maxLengthError;
    internal int probesTaken;
    static float Min3(V a)=>Min(a.x,Min(a.y,a.z));
    static V Gap(V v,V h)=>new V(h.x-Abs(v.x),h.y-Abs(v.y),h.z-Abs(v.z));
    // Same two-bone vertex positions, transforms and padding as WristGlass.
    // Separately check the settled glove against the contact surfaces.
    internal float Survey(string shot){
        if(probes==null||visibleParts==0)return 0;
        bool pistol=(visibleParts&1)!=0;
        bool mag=(visibleParts&(1<<A.Mag))!=0;
        int start=mag?-2:0,end=pistol?6:0;
        var frame=mount.inverse;
        float worst=0,raw=0;int culprit=0,socket=0,sink=-1,side=0;
        foreach(var sample in probes){
            if(sample.a%27<3)continue;
            var vertex=V.LerpUnclamped(skin[sample.a].MultiplyPoint3x4(sample.p),skin[sample.b].MultiplyPoint3x4(sample.p),sample.w);
            if(frame.MultiplyPoint3x4(vertex).sqrMagnitude>1024)continue;
            probesTaken++;
            if(sample.a%27<=18){
                for(int j=mag?-3:0;j<end;j++){
                    int i=j<0?(j==-2?7:6):j;
                    var m=skin[FitSlot+i];
                    var a=m.MultiplyPoint3x4(vertex);
                    V d=Gap(a,shells[i]);
                    if(i==6&&a.y< -4.5f&&d.y>0)d.y=6;
                    if(i==3&&a.y>.33f&&d.y>0)d.y=6;
                    float delta=Min3(d);if(delta<=0)continue;
                    if(raw<delta){raw=delta;culprit=sample.a;socket=i;}
                    float Shift(float c,float s)=>Sign(c)*delta*Clamp01(1+(delta-s)*3.25f);
                    var v=Pt(Shift(a.x,d.x),Shift(a.y,d.y),Shift(a.z,d.z));
                    if(i==3&&a.y<0&&a.z>5.46f)v.z-=.213f*v.y;
                    vertex+=Pt(m.m00*v.x+m.m10*v.y+m.m20*v.z,
                        m.m01*v.x+m.m11*v.y+m.m21*v.z,m.m02*v.x+m.m12*v.y+m.m22*v.z);
                }
            }
            for(int j=start;j<end;j++){
                int i=j<0?j+8:j;
                V d=Gap(skin[FitSlot+i].MultiplyPoint3x4(vertex),shells[i]);
                if(Min3(d)>worst){worst=Min3(d);sink=sample.a;side=i;}
            }
        }
        // Test the final rotations, not just the requested contact paths.
        for(int h=0;h<2;h++){
            if((h==0?support:grab)<.999f)continue;
            int r=h==0?0:right;
            float limit=Q.Angle(contactPose[r+3].rot,Q.identity)-42.1f;
            for(int d=0;d<5;d++){
                int k=r+4+d*3;
                V pivot=world[r+3].inverse.MultiplyPoint3x4(world[k].GetColumn(3));
                var bind=(V)nodes[r+3].bind.GetColumn(3)-(V)nodes[k].bind.GetColumn(3);
                maxLengthError=Max(maxLengthError,V.Distance(pivot,bind));
                limit=Max(limit,Q.Angle(Q.identity,contactPose[k].rot)-(d==4?72:90));
            }
            for(int d=0;d<5;d++)for(int j=1;j<3;j++){
                int k=r+4+d*3+j;
                float a=Q.Angle(Q.identity,contactPose[k].rot);
                float bound=d==4?(j==1?56:49):(j==1?95:64);
                if(d<4)limit=Max(limit,V.Angle(contactPose[k].rot*V.up,V.up));
                limit=Max(limit,a-bound);
                var prev=(V)world[k-1].GetColumn(3);
                var now=(V)world[k].GetColumn(3);
                float rest=V.Distance(nodes[k-1].bind.GetColumn(3),nodes[k].bind.GetColumn(3));
                maxLengthError=Max(maxLengthError,Abs(V.Distance(now,prev)-rest));
            }
            maxJointChange=Max(maxJointChange,limit);
        }
        maxResidual=Max(maxResidual,worst);maxShift=Max(maxShift,raw);
        if(!shot.StartsWith("motion")||raw>.66f||worst>.055f)
            Debug.Log($"GRIP {shot} cm={worst:F3} raw={raw:F3} bone={culprit} at={socket} sink={sink}/{side}");
        return worst;
    }
}
