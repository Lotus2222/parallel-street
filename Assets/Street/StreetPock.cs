using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using P=UnityEngine.Vector2;
using Obj=UnityEngine.Object;

// Scars belong to the street that received the shot. Both the old and new
// street can be live during a crossing, so let their roots handle visibility.
internal sealed class StreetPock : IDisposable {
    readonly Func<int,Transform> street;
    readonly MaterialPropertyBlock props=new MaterialPropertyBlock();
    readonly List<Piece> pieces=new List<Piece>();
    Material scar,glazing,chips;
    int serial;
    sealed class Piece {
        public Mesh mesh;
        public MeshRenderer renderer;
        public int slot;
        public float age,lifetime;
        public void Release(){
            if(renderer)Obj.Destroy(renderer.gameObject);
            if(mesh)Obj.Destroy(mesh);
        }
    }
    public StreetPock(Func<int,Transform> street){this.street=street;}
    public int Count(int slot){
        int count=0;
        foreach(var p in pieces)if(p.slot==slot&&p.lifetime==0)count++;
        return count;
    }
    public void Dispose(){
        foreach(var p in pieces)p.Release();
        pieces.Clear();
        if(scar)Obj.Destroy(scar);
        if(glazing)Obj.Destroy(glazing);
        if(chips)Obj.Destroy(chips);
    }
    public void Tick(int world,float delta){
        // Keep time on the CPU rather than using _Time. Opening settings
        // should not freeze the game and let a cloud of plaster drift away.
        for(int i=pieces.Count-1;i>=0;i--){
            var p=pieces[i];if(p.lifetime==0)continue;
            p.age+=delta;
            if(!p.renderer||p.age>=p.lifetime){p.Release();pieces.RemoveAt(i);continue;}
            p.renderer.GetPropertyBlock(props);
            props.SetFloat("_Age",p.age);
            p.renderer.SetPropertyBlock(props);
        }
    }
    void Attach(int slot,V centre,Quaternion frame,Mesh mesh,Material mat,float lifetime,Transform owner=null){
        var go=new GameObject(mesh.name);
        go.transform.SetPositionAndRotation(centre,frame);
        // Marks on passing trains follow the moving carriage. A shared road
        // (or bicycle) must not transport its mark into another street.
        var root=street(slot);
        go.transform.SetParent(owner&&owner.IsChildOf(root)?owner:root,true);
        go.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
        r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
        r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
        r.SetPropertyBlock(props);
        mesh.UploadMeshData(true);
        pieces.Add(new Piece{slot=slot,renderer=r,mesh=mesh,lifetime=lifetime});
    }
    public void Add(int world,SurfaceHit hit,V incoming){
        if(!scar)scar=new Material(Resources.Load<Shader>("StreetPock"));
        if(!chips)chips=new Material(Resources.Load<Shader>("StreetChips"));
        var rng=new System.Random(1061+world*397+(++serial)*673);
        float R()=>(float)rng.NextDouble();
        V n=hit.normal.normalized;
        if(V.Dot(n,incoming)>0)n=-n;
        V along=V.ProjectOnPlane(incoming.normalized,n);
        V across=V.Cross(Abs(n.y)>.94f?V.forward:V.up,n).normalized;
        bool wood=hit.kind==SurfaceKind.Wood,water=hit.kind==SurfaceKind.Water;
        // A shallow impact opens a longer groove in the direction of travel.
        // Wood instead splits along a vertical grain on doors and shutters.
        V x=wood||water?across:along.sqrMagnitude>.018f?along.normalized:Quaternion.AngleAxis(R()*360,n)*across;
        V y=V.Cross(n,x);
        var frame=Quaternion.LookRotation(n,y);
        float aspect=1+along.sqrMagnitude*.59f;
        float type=0,radius=.037f,extent=1.7f;
        switch(hit.kind){
            case SurfaceKind.Metal:type=1;radius=.022f;break;
            case SurfaceKind.Glass:type=2;radius=.023f;extent=7;aspect=1;break;
            case SurfaceKind.Wood:type=3;radius=.027f;extent=2.4f;aspect=.75f;break;
            case SurfaceKind.Dirt:type=4;radius=.049f;break;
            case SurfaceKind.Water:type=5;radius=.23f;extent=1.15f;aspect=1;break;
        }
        if(!water)radius*=.91f+R()*.18f;
        props.Clear();
        props.SetFloat("_Film",world==StreetIndex.Paris?1:0);
        props.SetFloat("_Kind",type);props.SetFloat("_Seed",R()*61);
        props.SetFloat("_Age",0);
        var patch=Patch(hit,x,y,radius*aspect,radius,extent);
        // Glazing and water render after opaque masonry, without writing depth.
        // Their own damage must be the last layer on the transparent surface.
        bool translucent=water||hit.kind==SurfaceKind.Glass;
        if(translucent&&!glazing)glazing=new Material(scar){renderQueue=(int)RenderQueue.Transparent+1};
        if(patch)Attach(world,hit.point,frame,patch,translucent?glazing:scar,water?.46f:0,hit.owner);
        Attach(world,hit.point,frame,Fragments(hit.kind,rng,Vector3.Dot(along,x)),chips,.49f);
    }

    // Intersect the mark with the actual façade polygon in tangent space.
    // In particular a mark on a post must not continue into the sky behind it.
    static Mesh Patch(SurfaceHit hit,V x,V y,float sx,float sy,float extent){
        P UV(V p)=>new P(V.Dot(p-hit.point,x)/sx,V.Dot(p-hit.point,y)/sy);
        var input=new P[10];var output=new P[10];int count=3;
        input[0]=UV(hit.a);input[1]=UV(hit.b);input[2]=UV(hit.c);
        if(hit.d!=hit.c)input[count++]=UV(hit.d);
        void Clip(P axis){
            int len=0;
            P a=input[count-1];float h=extent-P.Dot(a,axis);
            for(int j=0;j<count;j++){
                P b=input[j];float k=extent-P.Dot(b,axis);
                if((h<0)!=(k<0))output[len++]=P.LerpUnclamped(a,b,h/(h-k));
                if(k>=0)output[len++]=b;
                a=b;h=k;
            }
            var tmp=input;input=output;output=tmp;count=len;
        }
        Clip(P.left);if(count<3)return null;
        Clip(P.right);if(count<3)return null;
        Clip(P.up);if(count<3)return null;
        Clip(P.down);if(count<3)return null;
        var positions=new V[count];var faces=new int[(count-2)*3];
        for(int j=0;j<count;j++){
            positions[j]=new V(input[j].x*sx,input[j].y*sy,.00045f);
            if(j<2)continue;
            int k=(j-2)*3;faces[k]=0;faces[k+1]=j-1;faces[k+2]=j;
        }
        var mesh=new Mesh{name="Impact scar"};
        mesh.vertices=positions;mesh.SetUVs(0,input,0,count);mesh.triangles=faces;
        return mesh;
    }

    // One draw per burst, no rigid bodies or per-shard scene objects. The
    // vertex shader integrates the launch velocity and faces the small chips
    // to the current camera, including the reflected or outgoing street.
    static Mesh Fragments(SurfaceKind kind,System.Random rng,float drift){
        float R()=>(float)rng.NextDouble();
        bool metal=kind==SurfaceKind.Metal,glass=kind==SurfaceKind.Glass,water=kind==SurfaceKind.Water;
        int dust=glass||water?0:metal?2:7;
        int count=dust+(metal?13:glass||water?19:10);
        var points=new V[count*4];var trim=new P[count*4];var motion=new V[count*4];
        var data=new Vector4[count*4];var faces=new int[count*6];
        for(int i=0;i<count;i++){
            bool puff=i<dust;
            float flavor=puff?0:metal?2:glass?3:water?4:kind==SurfaceKind.Wood?5:1;
            float time=puff?.29f+.19f*R():metal?.06f+.096f*R():.135f+.145f*R();
            float width=puff?.053f+.058f*R():metal?.0024f+.0037f*R():.0026f+.0066f*R();
            float angle=(puff?(i+R())/dust:(i-dust+R())/(count-dust))*2*PI;
            V direction=new V(Cos(angle)+drift*.51f,Sin(angle),.36f+1.25f*R());
            float speed=puff?.19f+.49f*R():metal?2.5f+R()*4.15f:.89f+R()*2.2f;
            V velocity=direction.normalized*speed;
            V start=new V(.019f*Cos(angle),.019f*Sin(angle),.006f+.018f*R());
            var spec=new Vector4(time,width,flavor,R());
            int k=i*4;
            for(int j=0;j<4;j++){
                points[k+j]=start;motion[k+j]=velocity;data[k+j]=spec;
                trim[k+j]=new P(j==0||j==3?-1:1,j<2?-1:1);
            }
            int f=i*6;
            faces[f]=k;faces[f+1]=k+1;faces[f+2]=k+2;
            faces[f+3]=k;faces[f+4]=k+2;faces[f+5]=k+3;
        }
        var mesh=new Mesh{name="Impact chips",vertices=points,uv=trim};
        mesh.SetUVs(1,motion);mesh.SetUVs(2,data);mesh.triangles=faces;
        mesh.bounds=new Bounds(V.zero,V.one*3.6f);
        return mesh;
    }
}
