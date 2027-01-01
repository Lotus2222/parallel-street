using System.Runtime.InteropServices;
using UnityEngine;
using V=UnityEngine.Vector3;

internal sealed partial class WristRig {
    struct ClothSite {
        public V p,n;
        public int a,b;
        public float w;
    }
    ClothSite[] rainCloth;
    float clothArea;

    // The 40-byte WR03 stream, before the renderer discards its CPU copy.
    [StructLayout(LayoutKind.Sequential)]
    struct ClothVertex {
        public V p,n;
        public Color32 tint;
        public Vector2 uv;
        public byte a,b,weight,kind;
        public float Influence(byte joint)=>joint==a?255-weight:joint==b?weight:0;
    }
    void PrepareRainCloth(Mesh surface){
        using var data=Mesh.AcquireReadOnlyMeshData(surface);
        var vertices=data[0].GetVertexData<ClothVertex>(0).AsReadOnlySpan();
        var ids=data[0].GetIndexData<int>().AsReadOnlySpan();
        const int count=12000;
        rainCloth=new ClothSite[count];
        var random=new System.Random(73021);
        // Measure once, then take one jittered sample per equal-area interval.
        // This keeps dense fingertip tessellation from attracting extra rain.
        double step=0;
        for(int pass=0;pass<2;pass++){
            double area=0,next=pass==0?double.PositiveInfinity:step*random.NextDouble();
            int i=0;
            for(int t=0;t<ids.Length;t+=3){
                ref readonly var u=ref vertices[ids[t]];
                if(u.kind!=1)continue;
                // Only the jacket and base fabric sweeps. Trim overlays both
                // and the underglove continues inside the jacket past each cuff.
                Color32 c=u.tint;
                bool jacket=c.r==0x39&&c.g==0x3b&&c.b==0x48;
                if(!jacket&&(c.r!=0x34||c.g!=0x34||c.b!=0x43))continue;
                ref readonly var v=ref vertices[ids[t+1]];
                ref readonly var w=ref vertices[ids[t+2]];
                if(!jacket&&(u.p.x+v.p.x+w.p.x)/3<(u.a<right?-14.27f:-6.54f))continue;
                area+=.5*V.Cross(v.p-u.p,w.p-u.p).magnitude;
                while(next<area&&i<count){
                    float y=(float)random.NextDouble(),z=(float)random.NextDouble();
                    if(y+z>1){y=1-y;z=1-z;}
                    float x=1-y-z;
                    // Across a hinge neighbouring triangles may list the same
                    // joint in opposite slots. Interpolate by joint identity.
                    var near=x>=y&&x>=z?u:y>=z?v:w;
                    byte a=near.a,b=near.b;
                    float wa=x*u.Influence(a)+y*v.Influence(a)+z*w.Influence(a);
                    float wb=x*u.Influence(b)+y*v.Influence(b)+z*w.Influence(b);
                    rainCloth[i++]=new ClothSite{
                        p=x*u.p+y*v.p+z*w.p,n=(x*u.n+y*v.n+z*w.n).normalized,
                        a=a,b=b,w=wb/(wa+wb)
                    };
                    next=(i+random.NextDouble())*step;
                }
            }
            clothArea=(float)area;
            step=area/count;
        }
    }
}
