using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    readonly List<Mesh> stainMeshes=new List<Mesh>();
    Material blackInk;
    struct Bead {public V at,v;public float size,age;}
    readonly Bead[] beads=new Bead[104];
    readonly V[] sprayPoints=new V[104*6];
    int cursorInk;
    Mesh spray;
    GameObject splash;
    int wetStreet;
    void DisposeInk(){
        puppet?.FreeTrace();
        if(blackInk)Destroy(blackInk);
        if(spray)Destroy(spray);
        foreach(var m in stainMeshes)if(m)Destroy(m);
    }
    GameObject InkMesh(Mesh m,int slot){
        if(!blackInk)blackInk=new Material(Resources.Load<Shader>("StreetStain"));
        var go=new GameObject(m.name);
        go.transform.SetParent(Street(slot).transform,true);
        go.AddComponent<MeshFilter>().sharedMesh=m;
        var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=blackInk;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }
    void PaintBlack(InkSpot s){
        var rng=new System.Random(s.seed);
        float U()=>(float)rng.NextDouble();
        var v=new List<V>();var faces=new List<int>();var norm=new List<V>();
        var m=new Mesh{name="Black residue"};
        V n=s.normal.normalized;
        V across=V.Cross(n,Abs(n.y)>.89f?V.forward:V.up).normalized;
        V down=V.Cross(n,across);
        void Disc(V p,float r,float aspect,int count,float rotation){
            int k=v.Count;
            v.Add(p+n*.0021f);norm.Add(n);
            for(int j=0;j<count;j++){
                float a=2*PI*j/count;
                V d=Q.AngleAxis(rotation,n)*(across*(r*Cos(a))+down*(aspect*r*Sin(a)));
                v.Add(p+d*(.78f+.28f*U()+.11f*Cos(5*a+s.seed)));norm.Add((n+d.normalized*.23f).normalized);
                faces.Add(k);faces.Add(k+1+j);faces.Add(k+1+(j+1)%count);
            }
        }
        V origin=s.point+n*.003f;
        Disc(origin,s.size,Abs(n.y)>.7f?.77f:1.16f,55,U()*21);
        for(int j=0;j<43;j++){
            float angle=U()*2*PI;
            float dist=j<11?.79f:1.06f+U()*2.36f;
            V c=origin+s.size*dist*(across*Cos(angle)+down*Sin(angle)*.83f);
            float r=s.size*(j<11?.24f:.033f+U()*.064f);
            Disc(c,r,1+U()*.7f,10,U()*90);
        }
        if(n.y<.5f)for(int i=0;i<5;i++){
            float len=s.size*(.51f+U()*1.39f);
            V p=origin+across*(s.size*(U()-.5f)*1.11f)+down*s.size*.38f;
            Disc(p+down*len,s.size*.046f,len/(s.size*.046f),20,0);
            Disc(p+down*(1.89f*len),s.size*.069f,1.38f,11,0);
        }
        m.SetVertices(v);m.SetNormals(norm);m.SetTriangles(faces,0);m.RecalculateBounds();
        InkMesh(m,s.street);stainMeshes.Add(m);m.UploadMeshData(true);
    }
    void Spill(V p,V dir,bool burst){
        void SaveSpot(V pt,V n,float size){
            var s=new InkSpot{street=World,point=pt,normal=n,seed=1827+cargo.stains.Count*431,size=size};
            cargo.stains.Add(s);PaintBlack(s);
        }
        void FloorSpill(V source){
            float best=60;RaycastHit pick=default;
            foreach(var hit in Physics.RaycastAll(source+V.up*.21f,V.down,58,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){
                if(hit.transform==tenant||hit.transform==bicycle||hit.transform==transform||hit.normal.y<.51f||hit.distance>=best)continue;
                pick=hit;best=hit.distance;
            }
            if(best<60)SaveSpot(pick.point,pick.normal,burst?.34f:.098f);
            else if(!visitor.window&&!visitor.overhead&&!airborne)SaveSpot(visitor.foot,new V(0,1,.072f).normalized,burst?.28f:.094f);
        }
        if(visitor.window){
            V n=visitor.normal;
            float d=V.Dot(visitor.foot-eye.transform.position,n)/V.Dot(dir,n);
            SaveSpot(eye.transform.position+dir*d+n*.025f,n,burst?.23f:.092f);
        }else{
            FloorSpill(p+Flat(dir)*.215f);
            if(Physics.Raycast(p,dir,out var hit,2.55f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&
               hit.transform!=tenant&&hit.transform!=transform&&hit.normal.y<.45f)SaveSpot(hit.point,hit.normal,burst?.17f:.065f);
        }
        if(!spray){
            spray=new Mesh{name="Ink spray"};spray.MarkDynamic();
            var tris=new List<int>();
            for(int j=0;j<beads.Length;j++)for(int i=0;i<4;i++){
                int a=j*6,b=a+2+i,c=a+2+(i+1)%4;
                tris.Add(a);tris.Add(b);tris.Add(c);tris.Add(a+1);tris.Add(c);tris.Add(b);
            }
            spray.vertices=sprayPoints;spray.SetTriangles(tris,0);
            splash=InkMesh(spray,World);
        }
        wetStreet=World;splash.transform.SetParent(Street(World).transform,true);splash.SetActive(true);
        var random=new System.Random(cargo.stains.Count*9283+63);
        float R()=>(float)random.NextDouble();
        for(int j=0;j<(burst?88:22);j++){
            V scatter=new V(R()-.5f,R()-.19f,R()-.5f);
            beads[cursorInk++%beads.Length]=new Bead{at=p,v=scatter*(burst?4.07f:2.15f)+dir*(.62f+R()),size=.005f+R()*(burst?.043f:.019f),age=.32f+R()*.31f};
        }
    }
    void SpatterStep(float dt){
        if(!splash||!splash.activeSelf)return;
        int left=0;
        for(int j=0;j<beads.Length;j++){
            var a=beads[j];if(a.age<=0)continue;
            a.v+=V.down*(dt*11);a.at+=a.v*dt;a.age-=dt;
            if(World!=wetStreet||a.at.y<visitor.foot.y)a.age=0;
            beads[j]=a;if(a.age>0)left++;
            int k=6*j;float r=a.size*Clamp01(a.age*7);
            V d=a.v.normalized,u=V.Cross(d,V.right).normalized,v=V.Cross(d,u);
            sprayPoints[k]=a.at+d*(1.4f*r);sprayPoints[k+1]=a.at-d*(3.5f*r);
            sprayPoints[k+2]=a.at+u*r;sprayPoints[k+3]=a.at+v*r;
            sprayPoints[k+4]=a.at-u*r;sprayPoints[k+5]=a.at-v*r;
        }
        if(left==0){splash.SetActive(false);return;}
        spray.vertices=sprayPoints;spray.RecalculateNormals();spray.RecalculateBounds();
    }
}
