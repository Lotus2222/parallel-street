using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

// Rigid parts use the unused matrices in the existing glove palette. The same
// meshes also render as street props, at 1/100 scale in metres.
internal sealed class StreetSidearm {
    internal const int Frame=0,Slide=1,Mag=2,Round=3,Trigger=4,Hammer=5,Flash=6,Case=7,Count=8,Slot=46;
    internal readonly Mesh[] parts=new Mesh[Count];
    readonly List<V> xyz=new List<V>(),norm=new List<V>();
    readonly List<Color32> tint=new List<Color32>();
    readonly List<Vector4> bone=new List<Vector4>();
    readonly List<Vector2> uv=new List<Vector2>();
    readonly List<int> ids=new List<int>();
    const int steel=0x45494e,ox=0x24272b,ink=0x111216,rail=0x60666d,silver=0x8d9091,brass=0xbd8b46;
    int group;
    // Keep the broad, rounded faces for rain contact. Use the same dimensions
    // as the visible parts, including the opening between the two slide blocks.
    internal struct RainBox {
        public int part;
        public V centre,half;
        public Q rotation;
        public float bevel;
    }
    internal readonly List<RainBox> rainBoxes=new List<RainBox>();
    static V P(float x,float y,float z)=>new V(x,y,z);
    static readonly V X=V.right,Y=V.up,Z=V.forward;
    void Vertex(V p,V n,int col,float spec){
        float bind=(Slot+group)/255f;
        xyz.Add(p);norm.Add(n);uv.Add(new Vector2(p.z,p.y));
        tint.Add(new Color32((byte)(col>>16),(byte)(col>>8),(byte)col,(byte)(255*spec)));
        bone.Add(new Vector4(bind,bind,0,(group==Flash?5:4)/255f));
    }
    void Face(V a,V b,V c,V d,int col,float spec=.79f){
        V n=V.Cross(b-a,c-a).normalized;
        if(n.sqrMagnitude<.1f)return;
        int k=xyz.Count;
        Vertex(a,n,col,spec);Vertex(b,n,col,spec);Vertex(c,n,col,spec);Vertex(d,n,col,spec);
        ids.Add(k);ids.Add(k+1);ids.Add(k+2);
        if((c-d).sqrMagnitude>1e-10f){ids.Add(k);ids.Add(k+2);ids.Add(k+3);}
    }
    // Machined radii with a small light-catching bevel on all twelve edges.
    void Box(V center,V size,int col,float r=.035f,float pitch=0,float spec=.78f,float yaw=0){
        Q q=Q.Euler(pitch,yaw,0);
        V h=size*.5f;
        r=Min(r,.86f*Min(h.x,Min(h.z,h.y)));
        if(group<=Mag && size.x*size.y*size.z>3f)
            rainBoxes.Add(new RainBox{part=group,centre=center,half=h,rotation=q,bevel=r});
        V b=h-V.one*r;
        V At(int x,int y,int z,int axis)=>center+q*P(x*(b.x+(axis==0?r:0)),y*(b.y+(axis==1?r:0)),z*(b.z+(axis==2?r:0)));
        // Ordered faces, then two bands per axis and a triangular corner.
        for(int i=0;i<3;i++){
            int j=(i+1)%3,k=(i+2)%3;
            V F(int s,int u,int v,int a){
                V t=new V();t[i]=s;t[j]=u;t[k]=v;return At((int)t.x,(int)t.y,(int)t.z,a);
            }
            for(int s=-1;s<=1;s+=2){
                Face(F(s,-1,-s,i),F(s,1,-s,i),F(s,1,s,i),F(s,-1,s,i),col,spec);
                for(int t=-1;t<=1;t+=2){
                    int w=s*t;
                    Face(F(s,t,-w,i),F(s,t,-w,j),F(s,t,w,j),F(s,t,w,i),col,spec);
                }
            }
        }
        for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2){
            bool f=x*y*z>0;
            V a=At(x,y,z,0),t=At(x,y,z,f?1:2),c=At(x,y,z,f?2:1);
            Face(a,t,c,c,col,spec);
        }
    }
    void Tube(V a,V b,float r,int col,float r2=-1,int sides=18,float spec=.88f){
        V dir=(b-a).normalized,u=V.Cross(dir,Abs(dir.y)>.91f?X:Y).normalized,v=V.Cross(dir,u);
        if(r2<0)r2=r;
        V D(int i){float t=i*2*PI/sides;return Cos(t)*u+Sin(t)*v;}
        for(int i=0;i<sides;i++){
            V p=D(i),q=D(i+1);
            Face(a+p*r,a+q*r,b+q*r2,b+p*r2,col,spec);
            Face(a,a+q*r,a+p*r,a+p*r,col,spec);
            Face(b,b+p*r2,b+q*r2,b+q*r2,col,spec);
        }
    }
    // Sweep a rounded rectangular section along the side profile. Adjacent
    // spans share their end ring so the edge reflection follows the bend.
    void TriggerProfile(bool blade){
        const int ring=16;
        int previous=-1;
        int finish=blade?0x838587:steel;
        float gloss=blade?.91f:.8f;
        void Section(V center,V tangent,float width,float thickness,float cap=0){
            V across=V.Cross(tangent,X);
            float radius=Min(blade?.091f:.085f,thickness*.8f);
            int first=xyz.Count;
            for(int i=0;i<ring;i++){
                int corner=i/4;
                float angle=(corner+(i%4)/3f)*PI*.5f;
                V radial=X*Cos(angle)+across*Sin(angle);
                V point=center+X*((corner==0||corner==3?1:-1)*(width-radius))
                    +across*((corner<2?1:-1)*(thickness-radius))+radial*radius;
                Vertex(point,radial*Cos(cap)+tangent*Sin(cap),finish,gloss);
                if(previous<0)continue;
                int j=(i+1)%ring;
                ids.Add(previous+i);ids.Add(previous+j);ids.Add(first+j);
                ids.Add(previous+i);ids.Add(first+j);ids.Add(first+i);
            }
            previous=first;
        }
        V origin=blade?P(0,-1.92f,-3.47f):P(0,-1.99f,-6.33f);
        float halfWidth=blade?.418f:.76f,halfDepth=blade?.362f:.33f;
        void Bend(V a,V b,V end,float width,float depth,int steps){
            for(int i=previous<0?0:1;i<=steps;i++){
                float t=(float)i/steps,s=1-t;
                V center=origin*(s*s*s)+a*(3*s*s*t)+b*(3*s*t*t)+end*(t*t*t);
                V tangent=((a-origin)*(s*s)+(b-a)*(2*s*t)+(end-b)*(t*t)).normalized;
                Section(center,tangent,SmoothStep(halfWidth,width,t),SmoothStep(halfDepth,depth,t));
            }
            origin=end;halfWidth=width;halfDepth=depth;
        }
        if(!blade){
            Bend(P(0,-2.51f,-6.49f),P(0,-3.05f,-6.56f),P(0,-3.53f,-6.56f),.62f,.176f,10);
            Bend(P(0,-4.71f,-6.56f),P(0,-5.20f,-5.98f),P(0,-5.20f,-4.72f),.596f,.152f,16);
            Bend(P(0,-5.20f,-3.61f),P(0,-4.96f,-2.85f),P(0,-4.96f,-2.15f),.641f,.166f,10);
            Bend(P(0,-4.96f,-1.61f),P(0,-5.07f,-1.47f),P(0,-5.37f,-1.14f),.79f,.358f,8);
            return; // Both ends run inside the frame.
        }
        Bend(P(0,-2.37f,-3.19f),P(0,-2.89f,-3.03f),P(0,-3.31f,-3.03f),.376f,.216f,12);
        V control=P(0,-4.254f,-3.534f);
        Bend(P(0,-3.91f,-3.03f),control,P(0,-4.424f,-3.898f),.323f,.15f,14);
        // Round the free tip onto a small flat, keeping the entire blade
        // in the moving trigger mesh and the guard in the stationary frame.
        V axis=(origin-control).normalized;
        for(int j=1;j<=5;j++){
            float a=j*PI/10,cut=.109f*(1-Cos(a));
            Section(origin+axis*(.109f*Sin(a)),axis,halfWidth-cut,halfDepth-cut,a);
        }
        int middle=xyz.Count;
        Vertex(origin+axis*.109f,axis,finish,gloss);
        for(int j=0;j<ring;j++){
            ids.Add(middle);ids.Add(previous+j);ids.Add(previous+(j+1)%ring);
        }
    }
    void Finish(string name){
        var mesh=parts[group]=new Mesh{name="Street pistol · "+name};
        mesh.SetVertices(xyz);mesh.SetNormals(norm);mesh.SetColors(tint);
        mesh.SetUVs(0,uv);mesh.SetUVs(1,bone);mesh.SetTriangles(ids,0);
        mesh.bounds=new Bounds(V.zero,V.one*48);mesh.UploadMeshData(true);
        xyz.Clear();norm.Clear();tint.Clear();uv.Clear();bone.Clear();ids.Clear();group++;
    }
    void Shell(V p,bool full){
        Tube(p+Z*.79f,p-Z*1.19f,.464f,brass,.448f);
        Tube(p+Z*.79f,p+Z*.93f,.399f,ox);
        Tube(p+Z*.93f,p+Z*1.09f,.472f,brass);
        Tube(p+Z*1.09f,p+Z*1.108f,.191f,silver);
        if(full){
            Tube(p-Z*1.19f,p-Z*1.7f,.437f,0xbd7350,.294f);
            Tube(p-Z*1.7f,p-Z*1.94f,.294f,0xb96c46,.099f);
        }else Tube(p-Z*1.191f,p-Z*1.204f,.385f,ink);
    }
    internal static void ApplyFinish(Material material){
        material.SetTexture("_FieldPistol",Resources.Load<Texture2D>("FieldPistol"));
        material.SetTexture("_FieldMagazine",Resources.Load<Texture2D>("FieldMagazine"));
    }

    // The offline fit writes the lower, the carriage and the loose magazine
    // in the existing contact frames. All three use local centimetres.
    void ReadSurface(System.IO.BinaryReader r){
        int nv=r.ReadInt32(),ni=r.ReadInt32();
        if(nv<3||nv>65535||ni<3||ni%3!=0||ni>600000)
            throw new System.IO.InvalidDataException("Invalid FieldMetal part "+group);
        V ReadVector()=>P(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        float tile=group==Mag?10:8;
        for(int i=0;i<nv;i++){
            V p=ReadVector(),n=ReadVector();
            var st=new Vector2(tile+r.ReadSingle(),r.ReadSingle());
            Vertex(p,n,0xffffff,r.ReadSingle());
            uv[i]=st;
        }
        for(int j=0;j<ni;j++)ids.Add(r.ReadInt32());
    }

    // Rain uses smooth contact surfaces. Fine grooves and stitching belong
    // to the material, so small droplets can travel across them continuously.
    void RainSurface(V centre,V size,float radius,float pitch=0){
        rainBoxes.Add(new RainBox{part=group,centre=centre,half=size*.5f,
            rotation=Q.Euler(pitch,0,0),bevel=radius});
    }
    internal StreetSidearm(){
        var asset=Resources.Load<TextAsset>("FieldMetal");
        if(!asset)throw new System.IO.InvalidDataException("Missing FieldMetal");
        using(var reader=new System.IO.BinaryReader(new System.IO.MemoryStream(asset.bytes,false))){
            ReadSurface(reader);
            RainSurface(P(0,-1.57f,-4.66f),P(2.64f,1.37f,16.73f),.19f);
            RainSurface(P(0,-1.7f,-10.7f),P(2.51f,1.75f,6.46f),.28f);
            RainSurface(P(0,-6.92f,1.50f),P(3.44f,8.1f,4.09f),.21f,-12);
            V Grip(float x,float y,float z)=>Well+Cant*P(x,y,z);
            for(int side=-1;side<=1;side+=2){
                Box(Grip(side*1.23f,-10.86f,0),P(.53f,.42f,4.99f),steel,.111f,-12);
                Box(Grip(0,-10.86f,side*2.19f),P(2.48f,.42f,.57f),steel,.105f,-12);
                Box(Grip(side*1.075f,-6.4f,0),P(.12f,9f,4.05f),ink,.04f,-12);
                Box(Grip(0,-6.4f,side*1.96f),P(2.22f,9f,.12f),ink,.04f,-12);
            }
            Box(Grip(0,-.98f,0),P(2.43f,.34f,4.65f),ink,.13f,-12);
            TriggerProfile(false);
            Box(P(0,-2.236f,-3.25f),P(1.04f,.122f,1.29f),ink,.048f);
            Tube(P(0,.23f,-15.04f),P(0,.23f,-3.4f),.88f,rail,.93f,30);
            Tube(P(0,.23f,-15.09f),P(0,.23f,-15.02f),.64f,silver);
            Tube(P(0,.23f,-15.11f),P(0,.23f,-15.09f),.51f,ink);
            Finish("lower");

            ReadSurface(reader);
            RainSurface(P(0,.265f,-5.46f),P(2.90f,2.33f,18.94f),.27f);
            // Mechanical sights stay aligned with the wrist's sight line.
            for(int s=-1;s<=1;s+=2){
                Box(P(s*.58f,1.69f,2.95f),P(.728f,.69f,1.08f),ink,.11f,-9);
                Tube(P(s*.535f,1.785f,3.44f),P(s*.535f,1.785f,3.56f),.122f,0xdcdcc6,-1,14,.07f);
            }
            Box(P(0,1.432f,2.92f),P(2.37f,.213f,1.13f),ox,.043f);
            Box(P(0,1.72f,-13.89f),P(.293f,.606f,1.42f),ink,.067f);
            Tube(P(0,1.823f,-13.22f),P(0,1.823f,-13.151f),.118f,0xffdeb0,-1,14,.11f);
            Finish("upper");

            ReadSurface(reader);
            RainSurface(P(0,-5.91f,0),P(1.83f,10.65f,3.55f),.154f);
            RainSurface(P(0,-11.37f,0),P(2.74f,.578f,4.26f),.17f);
            Finish("magazine");
            if(reader.BaseStream.Position!=reader.BaseStream.Length)
                throw new System.IO.InvalidDataException("Unexpected FieldMetal layout");
        }
        Resources.UnloadAsset(asset);
        Shell(P(0,-.304f,.29f),true);Finish("follower");
        TriggerProfile(true);
        Finish("trigger");
        Box(P(0,-.15f,4.451f),P(.78f,2.11f,.71f),steel,.177f,-27);
        Tube(P(-.49f,.714f,4.96f),P(.49f,.714f,4.96f),.464f,ox);
        Tube(P(-.51f,.714f,4.96f),P(.51f,.714f,4.96f),.22f,rail);
        for(int i=0;i<4;i++)Box(P(0,1.17f,4.67f+i*.17f),P(.85f,.083f,.075f),rail,.02f);
        Finish("spur");
        group=Case; // Flash uses a procedural, depth-tested volume.
        Shell(V.zero,false);Finish("spent");
    }
    internal static readonly V Well=P(0,-.62f,-.05f);
    internal static readonly Q Cant=Q.Euler(-12,0,0);
    public void Release(){foreach(var m in parts)if(m)Object.Destroy(m);}
}
