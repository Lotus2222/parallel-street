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
    const int steel=0x45494e,ox=0x24272b,ink=0x111216,rail=0x60666d,silver=0x8d9091,brass=0xbd8b46,walnut=0x58372b;
    int group;
    static V P(float x,float y,float z)=>new V(x,y,z);
    static readonly V X=V.right,Y=V.up,Z=V.forward;
    void Face(V a,V b,V c,V d,int col,float spec=.79f){
        V n=V.Cross(b-a,c-a).normalized;
        if(n.sqrMagnitude<.1f)return;
        int k=xyz.Count;
        var paint=new Color32((byte)(col>>16),(byte)(col>>8),(byte)col,(byte)(255*spec));
        float bind=(Slot+group)/255f;
        void Put(V p){
            xyz.Add(p);norm.Add(n);tint.Add(paint);uv.Add(new Vector2(p.z,p.y));
            bone.Add(new Vector4(bind,bind,0,(group==Flash?5:4)/255f));
        }
        Put(a);Put(b);Put(c);Put(d);
        ids.Add(k);ids.Add(k+1);ids.Add(k+2);
        if((c-d).sqrMagnitude>1e-10f){ids.Add(k);ids.Add(k+2);ids.Add(k+3);}
    }
    // Machined radii with a small light-catching bevel on all twelve edges.
    void Box(V center,V size,int col,float r=.035f,float pitch=0,float spec=.78f,float yaw=0){
        Q q=Q.Euler(pitch,yaw,0);
        V h=size*.5f;
        r=Min(r,.86f*Min(h.x,Min(h.z,h.y)));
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
    // Small seven-segment issue stamp shared with the traveller's E1-0427 suit.
    void IssueMark(int side){
        int[] marks={0x79,0x06,0x40,0x3f,0x66,0x5b,0x07};
        for(int k=0;k<marks.Length;k++){
            V home=P(side*1.443f,.406f,-9.13f+side*(3-k)*.428f);
            for(int b=0;b<7;b++){
                if((marks[k]&(1<<b))==0)continue;
                bool h=b==0||b==3||b==6;
                float x=h?0:b<=2?1:-1;
                float y=h?(b==6?0:b==0?2:-2):(b==1||b==5?1:-1);
                V p=home+P(0,y*.116f,-side*x*.122f);
                V a=Y*(h?.026f:.098f),c=Z*side*(h?.122f:.026f);
                Face(p-a-c,p+a-c,p+a+c,p-a+c,0x181a1d,.42f);
            }
        }
    }
    internal StreetSidearm(){
        Box(P(0,-1.57f,-4.66f),P(2.64f,1.37f,16.73f),steel,.19f);
        Box(P(0,-1.7f,-10.7f),P(2.51f,1.75f,6.46f),ox,.28f);
        Box(P(0,-1.07f,-5.4f),P(2.86f,.24f,18.34f),ink,.06f);
        Box(P(0,-1.68f,3.86f),P(2.1f,.65f,2.47f),steel,.22f,-13);
        // A dark, open well rather than a solid surface across the
        // animation path. Its collar shares the magazine's local axes.
        V Grip(float x,float y,float z)=>Well+Cant*P(x,y,z);
        for(int side=-1;side<=1;side+=2){
            Box(Grip(side*1.223f,-6,0),P(.444f,10.06f,4.89f),ox,.152f,-12);
            Box(Grip(0,-6,side*2.168f),P(2.48f,10.05f,.548f),ox,.175f,-12);
            Box(Grip(side*1.26f,-10.862f,0),P(.49f,.416f,4.84f),steel,.111f,-12);
            Box(Grip(0,-10.862f,side*2.178f),P(2.38f,.416f,.48f),steel,.105f,-12);
        }
        Box(Grip(0,-.98f,0),P(2.43f,.34f,4.65f),ink,.13f,-12);
        // Trigger bow with a radiused front and a small undercut.
        Box(P(0,-5.14f,-3.48f),P(1.23f,.34f,4.72f),steel,.13f,-4);
        Box(P(0,-4.73f,-6),P(1.22f,.36f,1.32f),steel,.13f,46);
        Box(P(0,-3.11f,-6.44f),P(1.27f,2.42f,.36f),steel,.12f,-4);
        Box(P(0,-4.91f,-1.26f),P(1.49f,.75f,1.06f),ox,.16f,26);
        Tube(P(0,.23f,-15.04f),P(0,.23f,-3.4f),.88f,rail,.93f,30);
        Tube(P(0,.23f,-15.09f),P(0,.23f,-15.02f),.64f,silver);
        Tube(P(0,.23f,-15.11f),P(0,.23f,-15.09f),.51f,ink);
        Box(P(0,.37f,-4.05f),P(2.07f,2.07f,3.81f),rail,.14f);
        Tube(P(0,-1.31f,-14.34f),P(0,-1.31f,-13.57f),.55f,rail);
        Tube(P(0,-1.31f,-14.37f),P(0,-1.31f,-14.34f),.39f,ox);
        for(int s=-1;s<=1;s+=2){
            // Checkered walnut scales, inset screw collars and blued controls.
            Box(P(1.48f*s,-6.92f,1.5f),P(.46f,8.1f,4.05f),walnut,.21f,-12,.13f);
            for(int j=0;j<22;j++){
                float y=-3.57f-j*.315f;
                Box(P(s*1.716f,y,1.39f-(y+6.8f)*.212f),P(.051f,.082f,3.39f),j%3==0?0x3c221c:0x412921,.019f,-12,.14f);
            }
            for(int j=0;j<2;j++){
                V t=P(s*1.73f,j==0?-4.1f:-9.73f,j==0?.84f:2.12f);
                Tube(t,t+s*.065f*X,.345f,ink);Tube(t+s*.064f*X,t+s*.1f*X,.255f,rail);
                Box(t+s*.105f*X,P(.02f,.062f,.43f),ink,.006f,32);
            }
            Tube(P(s*1.29f,-1.64f,-5.34f),P(s*1.39f,-1.64f,-5.34f),.219f,ink);
            Tube(P(s*1.36f,-2.85f,-.99f),P(s*1.59f,-2.85f,-.99f),.318f,rail);
            Box(P(s*1.43f,-1.57f,.79f),P(.29f,.39f,3.37f),rail,.086f);
            for(int j=0;j<6;j++)Box(P(s*1.58f,-1.57f,.59f+j*.26f),P(.075f,.31f,.095f),ox,.027f);
        }
        for(int j=0;j<7;j++)
            Box(P((j-3)*.224f,-7.15f,3.976f),P(.091f,7.87f,.115f),0x34363b,.032f,-12);
        Finish("lower");
        Box(P(0,.265f,-10.41f),P(2.88f,2.33f,9.03f),steel,.273f);
        Box(P(0,.265f,.876f),P(2.91f,2.33f,6.24f),steel,.272f);
        Box(P(-1.218f,.236f,-4.18f),P(.427f,2.24f,4.1f),steel,.12f);
        Box(P(1.2f,-.604f,-4.18f),P(.43f,.58f,4.19f),steel,.09f);
        Box(P(0,1.472f,-10.38f),P(.84f,.095f,8.48f),ox,.022f);
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<6;j++){
                Box(P(s*1.445f,.18f,-13.75f+j*.32f),P(.068f,1.61f,.109f),ox,.014f,-14);
                Box(P(s*1.469f,.19f,-13.712f+j*.32f),P(.041f,1.61f,.03f),rail,.01f,-14);
            }
            Box(P(s*1.444f,.864f,-9.29f),P(.025f,.043f,4.55f),rail,.01f);
            Box(P(s*1.444f,-.062f,-9.29f),P(.029f,.042f,4.55f),ox,.01f);
            Box(P(s*1.445f,.409f,-11.02f),P(.028f,.339f,.343f),ox,.01f,45);
            IssueMark(s);
            Box(P(s*1.426f,-.65f,-10.36f),P(.062f,.074f,8.64f),rail,.021f);
            for(int j=0;j<11;j++){
                Box(P(s*1.451f,.21f,.44f+j*.289f),P(.071f,1.86f,.132f),ox,.031f,-14);
                Box(P(s*1.469f,.225f,.481f+j*.289f),P(.052f,1.84f,.03f),rail,.011f,-14);
            }
            Box(P(s*.58f,1.69f,2.95f),P(.728f,.69f,1.08f),ink,.11f,-9);
            Tube(P(s*.535f,1.785f,3.44f),P(s*.535f,1.785f,3.56f),.122f,0xdcdcc6,-1,14,.07f);
            Box(P(s*.988f,.07f,3.983f),P(.178f,1.73f,.092f),rail,.044f);
        }
        Box(P(0,1.432f,2.92f),P(2.37f,.213f,1.13f),ox,.043f);
        for(int j=0;j<5;j++)Box(P(0,1.159f-j*.103f,3.996f),P(2.31f,.043f,.042f),0x272b30,.012f);
        Box(P(0,1.72f,-13.89f),P(.293f,.606f,1.42f),ink,.067f);
        Tube(P(0,1.823f,-13.22f),P(0,1.823f,-13.151f),.118f,0xffdeb0,-1,14,.11f);
        Box(P(0,.15f,4.013f),P(1.57f,1.69f,.17f),ox,.08f);
        Tube(P(0,.18f,4.05f),P(0,.18f,4.145f),.284f,rail);
        Tube(P(0,.18f,4.14f),P(0,.18f,4.165f),.143f,ink);
        Finish("upper");
        // Magazine origin at the catch. Feed lips, witness holes and baseplate.
        Box(P(0,-5.91f,0),P(1.83f,10.65f,3.55f),rail,.154f);
        Box(P(0,-11.37f,0),P(2.74f,.578f,4.26f),ox,.17f);
        Box(P(0,-11.69f,0),P(2.36f,.14f,3.87f),steel,.062f);
        for(int s=-1;s<=1;s+=2){
            Box(P(s*.67f,-.48f,.68f),P(.29f,.844f,2.01f),ox,.089f);
            Box(P(s*.918f,-5.78f,-.78f),P(.1f,9.16f,.263f),steel,.04f);
            for(int j=0;j<8;j++)Tube(P(s*.91f,-1.9f-j*1.19f,.71f),P(s*.931f,-1.9f-j*1.19f,.71f),.179f,ink,-1,12);
        }
        Finish("magazine");Shell(P(0,-.304f,.29f),true);Finish("follower");
        Box(P(0,-2.99f,-3.286f),P(.72f,1.86f,.353f),rail,.136f,-18);
        Box(P(0,-4.052f,-3.32f),P(.676f,.34f,1.16f),rail,.107f,32);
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
