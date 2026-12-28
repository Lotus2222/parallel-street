using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using V = UnityEngine.Vector3;

// One group per frontage or prop. Coordinates of house groups are in metres,
// with +z facing the lane. Unscaled groups remain movable in the saved scene.
public static partial class BuildLane
{
    const string cache="Assets/Street/Geometry/";
    const int plaster=0, asphalt=1, brick=2, glass=3, metal=4, leaf=5, far=6, tile=7, fabric=8;
    static readonly List<V> pts=new List<V>(), normals=new List<V>();
    static readonly List<Vector2> ids=new List<Vector2>();
    static readonly List<Color32> paint=new List<Color32>();
    static readonly List<int> idx=new List<int>();
    static Transform parent, group;
    static Material mat;
    static int triangles;
    static float R(float a=0,float b=1)=>Random.Range(a,b);
    static int Pick(params int[] array)=>array[Random.Range(0,array.Length)];
    static float G(float z)=>-.072f*z;
    static Color32 ColorFor(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
    static int Tone(int c,float l){
        var t=ColorFor(c);
        return ((int)Mathf.Min(t.r*l,255)<<16)+((int)Mathf.Min(t.g*l,255)<<8)+(int)Mathf.Min(t.b*l,255);
    }
    static void Folder(string label,Transform root=null){
        parent=new GameObject(label).transform;
        if(root)parent.SetParent(root,false);
    }
    static void Begin(string name, float x=0,float y=0,float z=0,float rot=0){
        group=new GameObject(name).transform;group.SetParent(parent);
        group.position=new V(x,y,z);group.rotation=Quaternion.Euler(0,rot,0);
        local=group.localToWorldMatrix;solid=mat&&mat.name=="Summer";
    }
    static void Finish(bool shadow=true){
        Trio.CollectKerbs();
        Mesh data=new Mesh{name=group.name, indexFormat=pts.Count<65000?IndexFormat.UInt16:IndexFormat.UInt32};
        data.SetVertices(pts);data.SetNormals(normals);data.SetUVs(0,ids);data.SetColors(paint);
        data.SetTriangles(idx,0);data.RecalculateBounds();
        string path=cache+group.name+".asset";
        if(!studyOnly){
            var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(old){EditorUtility.CopySerialized(data,old);Object.DestroyImmediate(data);data=old;}
            else AssetDatabase.CreateAsset(data,path);
        }
        group.gameObject.AddComponent<MeshFilter>().sharedMesh=data;
        var mr=group.gameObject.AddComponent<MeshRenderer>();
        mr.sharedMaterial=mat; mr.shadowCastingMode=shadow?ShadowCastingMode.TwoSided:ShadowCastingMode.Off;
        mr.receiveShadows=shadow; mr.lightProbeUsage=LightProbeUsage.Off;
        triangles+=idx.Count/3;
        pts.Clear();normals.Clear();ids.Clear();paint.Clear();idx.Clear();
    }
    static void Hit(float x,float y,float z,float w,float h,float d,float slope=0){
        var t=group;
        if(slope!=0){
            t=new GameObject("Grade").transform;t.SetParent(group,false);
            t.localPosition=new V(x,y,z); t.localRotation=Quaternion.Euler(slope,0,0);x=y=z=0;
        }
        var bc=t.gameObject.AddComponent<BoxCollider>();bc.center=new V(x,y,z);bc.size=new V(w,h,d);
    }
    static void Pt(V a,V normal,int c,int k,float motion=0){
        pts.Add(a);normals.Add(normal);paint.Add(ColorFor(c));ids.Add(new Vector2(k,motion));
    }
    static void Tri(int a,int b,int c){idx.Add(a);idx.Add(b);idx.Add(c);}
    static void Quad(V a,V b,V c,V d,int color,int k=0,V n=default,float move=0){
        int s=pts.Count;
        if(n==V.zero)n=V.Cross(b-a,d-a).normalized;
        Pt(a,n,color,k,move);Pt(b,n,color,k,move);Pt(c,n,color,k,move);Pt(d,n,color,k,move);
        Tri(s,s+1,s+2);Tri(s,s+2,s+3);
    }
    static void Face(V a,V b,V c,int color,int k=0){
        int s=pts.Count; V n=V.Cross(b-a,c-a).normalized;
        Pt(a,n,color,k);Pt(b,n,color,k);Pt(c,n,color,k);Tri(s,s+1,s+2);
    }
    static void Box(V p,V x,V y,V z,int c,int k=0)=>FinishBox(p,x,y,z,c,k);
    static void PlainBox(V p,V x,V y,V z,int c,int k=0){
        Quad(p-x-y+z,p+x-y+z,p+x+y+z,p-x+y+z,c,k);
        Quad(p+x-y-z,p-x-y-z,p-x+y-z,p+x+y-z,c,k);
        Quad(p+x-y+z,p+x-y-z,p+x+y-z,p+x+y+z,c,k);
        Quad(p-x-y-z,p-x-y+z,p-x+y+z,p-x+y-z,c,k);
        Quad(p-x+y+z,p+x+y+z,p+x+y-z,p-x+y-z,c,k);
        Quad(p-x-y-z,p+x-y-z,p+x-y+z,p-x-y+z,c,k);
    }
    static void B(float x,float y,float z,float w,float height,float depth,int color,int k=0){
        Box(new V(x,y,z),V.right*(w*.5f),V.up*(height*.5f),V.forward*(depth*.5f),color,k);
    }
    static void Edge(V a,V b,float w,int color,int k=4,float thickness=0){
        V dy=(b-a)*.5f,dx=V.Cross(dy,Mathf.Abs(dy.normalized.z)>.88f?V.right:V.forward).normalized*(w*.5f);
        V dz=V.Cross(dx,dy).normalized*((thickness>0?thickness:w)*.5f);
        Box((a+b)*.5f,dx,dy,dz,color,k);
    }
    static void Tube(V a,V b,float r,int c,int k=4,int seg=8,float end=-1,bool caps=false){
        if(end<0)end=r;
        float length=(b-a).magnitude;
        if(solid&&r>.068f&&length>.14f&&!shaping){
            V axis=(b-a)*.5f;
            V u=V.Cross(axis.normalized,Mathf.Abs(axis.normalized.y)> .91f?V.right:V.up).normalized;
            Mass(local.MultiplyPoint3x4((a+b)*.5f),axis,u*((r+end)*.433f),V.Cross(axis.normalized,u)*((r+end)*.433f),k);
        }
        if(solid&&r>.029f&&seg>=7&&seg<20){
            V wp=local.MultiplyPoint3x4(a);
            if(Mathf.Abs(wp.x)<7&&wp.z<55&&wp.z> -17&&wp.y<10)
                seg=Mathf.Max(seg,r>.257f?24:r>.086f?16:10);
        }
        V up=(b-a).normalized, right=V.Cross(up,Mathf.Abs(up.z)>.9f?V.right:V.forward).normalized,forward=V.Cross(up,right);
        int s=pts.Count;
        for(int j=0;j<=seg;j++){
            float t=j*2*Mathf.PI/seg;
            V n=right*Mathf.Cos(t)+forward*Mathf.Sin(t);
            V slope=(n*length+up*(r-end)).normalized;
            Pt(a+n*r,slope,c,k);Pt(b+n*end,slope,c,k);
            if(j==0)continue;
            int e=s+2*j;
            Tri(e-2,e,e+1); Tri(e-2,e+1,e-1);
        }
        if(caps){
            for(int j=0;j<seg;j++){Face(a,pts[s+2*j+2],pts[s+2*j],c,k);Face(b,pts[s+2*j+1],pts[s+2*j+3],c,k);}
        }
    }
    static void Loop(V p,V x,V y,float r,int c,int parts=24){
        V a=p+x;
        for(int i=1;i<=parts;i++){
            float t=2*Mathf.PI*i/parts;V b=p+Mathf.Cos(t)*x+Mathf.Sin(t)*y;
            Tube(a,b,r,c,4,6);a=b;
        }
    }
    static void Wire(V a,V b,float sag,float r,int color=0x2c3339,int steps=24){
        V last=a;
        for(int i=1;i<=steps;i++){
            float t=(float)i/steps;
            V p=V.Lerp(a,b,t)-V.up*(4*t*(1-t)*sag);
            Tube(last,p,r,color,0,5);
            last=p;
        }
    }
}
