using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void Blade(V p,V delta,float halfW,int col,float windScale=1){
        V x=V.Cross(delta,Vector3.up).normalized*halfW;
        V mid=p+delta*.48f+V.up*halfW*.82f;
        V n=V.Cross(x,delta).normalized;if(n.y<0)n=-n;
        Quad(p,mid-x,p+delta,mid+x,col,leaf,n,windScale);
    }
    static void Bush(V p,V radius,int col,int density,float size=1){
        if(solid&&density>=16&&radius.sqrMagnitude>.047f)
            Mass(local.MultiplyPoint3x4(p),V.right*radius.x,V.up*radius.y,V.forward*radius.z,leaf);
        for(int j=0;j<density;j++){
            V dir=Random.onUnitSphere;V offset=dir*R(.49f,1.06f);
            V basePoint=p+V.Scale(offset,radius);
            int tint=Tone(col,R(.79f,1.14f)*(.92f+dir.y*.24f));
            float t=R(0,6.28f);
            for(int a=0;a<3;a++){
                t+=2.36f;
                V vec=new V(Mathf.Cos(t),R(-.58f,.72f),Mathf.Sin(t));
                V end=basePoint+vec*R(.123f,.243f)*size;
                V x=new V(-vec.z,R(-.85f,.85f),vec.x);
                V m=(basePoint+end)*.5f;
                V width=x*R(.034f,.072f)*size;
                V n=(dir+V.up*.64f+vec*.4f).normalized;
                // Creased blades nearest the route, single quads further out.
                V world=local.MultiplyPoint3x4(m);
                if(Mathf.Abs(world.x)<5.15f&&world.y-G(world.z)<3.38f&&world.z<54&&world.z> -15){
                    V bend=m+V.up*width.magnitude*.42f;
                    int start=pts.Count;
                    V turn=width.normalized*.29f;
                    Pt(basePoint,n,Tone(tint,.68f),leaf,1);
                    Pt(m+width,n+turn,Tone(tint,.9f),leaf,1);
                    Pt(end,n,Tone(tint,1.09f),leaf,1);
                    Pt(m-width,n-turn,tint,leaf,1);
                    Pt(bend,n,Tone(tint,1.13f),leaf,1);
                    for(int f=0;f<4;f++)Tri(start+f,start+(f+1)%4,start+4);
                }else Quad(basePoint,m+width,end,m-width,tint,leaf,n,1);
            }
        }
    }
    static void Tree(int id,float x,float z,float height,float lean,int color,bool near=true){
        Begin("Canopy-"+id,x,near?G(z):BankHeight(x,z),z);
        int bark=Pick(0x675746,0x695e4f,0x524c40);
        float a=height/6.4f;
        V fork=new V(lean*.18f,height*.285f,.11f);
        Tube(new V(0,-.36f,0),fork,.176f*a,bark,0,10,.111f*a);
        V trunk=fork;
        for(int j=0;j<8;j++){
            float rot=j*2.4f+id*1.16f;
            V side=new V(Mathf.Cos(rot),R(-.08f,.36f),Mathf.Sin(rot));
            V next=trunk+new V(lean*.084f+.093f*Mathf.Sin(rot),height*.079f,.125f*Mathf.Cos(rot));
            float width=a*(.107f-j*.011f);
            Tube(trunk-V.up*.063f,next,width,bark,0,10,width-.01f);
            V elbow=trunk+V.up*R(.54f,.86f)*a+side*R(.52f,.98f)*a+V.right*lean*.153f;
            Tube(trunk-V.up*.04f,elbow,(.052f-.0038f*j)*a,bark,0,8,.030f*a);
            V top=new V(lean,(.53f+j*.048f+R(-.044f,.095f))*height,.16f)+side*a*R(1.04f,2.17f)*(1-j*.047f);
            V bend=V.Lerp(elbow,top,.53f)+new V(.18f*Mathf.Cos(rot),-.095f,-.203f*Mathf.Sin(rot));
            Tube(elbow,bend,.034f*a,bark,0,7,.025f*a);
            Tube(bend,top,.026f*a,bark,0,7,.014f*a);
            trunk=next;
            for(int b=0;b<4;b++){
                V off=new V(R(-1,1),R(-.4f,.85f),R(-1,1))*a;
                V baseP=V.Lerp(bend,top,R(.0f,1));
                V tip=top+off;
                Tube(baseP,tip,.019f*a,bark,0,5,.008f*a);
                Bush(tip,new V(R(.64f,1.02f),R(.48f,.83f),R(.69f,1.1f))*a,Tone(color,R(.8f,1.18f)),near?123:54,near?1.026f:1.31f);
                if(near){
                    for(int m=0;m<3;m++){
                        V bud=tip+new V(R(-1.18f,1.18f),R(-.64f,.88f),R(-1.08f,1.08f))*a;
                        Tube(tip,bud,.012f*a,bark,0,5,.003f);
                        Bush(bud,new V(.33f,.247f,.33f)*a,Tone(color,R(.87f,1.17f)),18,.8f);
                    }
                }
            }
        }
        if(near)Hit(0,.89f,0,.38f,2.8f,.38f);
        Finish();
    }
    static void Planters(int id,int side,float offset,float z,int count){
        Begin("Ceramic-"+id,side*offset,G(z),z,-side*90);
        for(int j=0;j<count;j++){
            float x=(j-(count-1)*.5f)*.497f;
            float y=-.072f*x*side, p=R(0,.105f);
            float h=R(.182f,.4f),w=R(.143f,.238f);
            int terracotta=Pick(0x9e5335,0xb76e49,0xacaf9a,0x84614a,0xcc8761);
            V foot=new V(x,y-.036f,p); V bowl=new V(x,y+h,p);
            Tube(foot,bowl,w*.72f,terracotta,0,16,w);
            Tube(bowl-V.up*.05f,bowl+V.up*.012f,w*1.06f,terracotta,0,16);
            Tube(bowl-V.up*.04f,bowl,w*.964f,0x45372a,0,16,-1,true);
            int c=Pick(0x4e874b,0x728f32,0x62803b,0x6a8f4d);
            if(j%3==0){
                float scale=R(.37f,.66f);
                for(int k=0;k<30;k++){
                    float t=R(0,6.283f),l=R(.18f,.74f);
                    V v=new V(Mathf.Sin(t)*l,R(.65f,1.6f)-l*.51f,Mathf.Cos(t)*l);
                    Blade(bowl,v*scale,R(.025f,.098f),Tone(c,R(.68f,1.34f)),.48f);
                }
            }else{
                Tube(bowl,bowl+V.up*.39f,.012f,0x4e5830,0,5);
                Bush(bowl+V.up*.28f,new V(.24f,.31f,.22f),c,64,.61f);
                if(j==1)for(int k=0;k<14;k++){
                    V pos=bowl+new V(R(-.23f,.23f),R(.43f,.62f),R(-.21f,.21f));
                    Tube(pos,pos+V.up*.033f,.039f,0xdc614a,0,6,.02f,true);
                }
            }
        }
        Hit(0,.25f,.05f,count*.51f,.74f,.55f);Finish();
    }
    static void Bike(float x,float z,int side){
        Begin("Bicycle",x,G(z),z,-side*90);
        Roadster.Build(side);
        Hit(0,.49f,0,1.79f,1.07f,.45f);
        Finish();
    }
    static void Pole(int id,int side,float x,float z,bool lamp){
        Begin("Pole-"+id,x,G(z),z,-side*90);
        Tube(new V(0,-.19f,0),new V(0,8.47f,0),.134f,0x99978f,0,14,.083f,true);
        for(int j=0;j<3;j++){
            float y=5.75f+j*1.16f;
            Tube(new V(0,y-.17f,0),new V(0,y+.045f,0),.133f,0x565d60,4,12);
            if(j!=1)B(0,y,0,.095f,.1f,j==0?.97f:1.55f,0x495555,metal);
            for(int a=-1;a<=1;a+=2)if(j!=1){
                float t=(j==0?.34f:.68f)*a;
                Tube(new V(0,y,t),new V(0,y+.16f,t),.058f,0x414b51,4,7);
                B(0,y+.139f,t,.13f,.056f,.13f,0xc6cdc2);
            }
        }
        Tube(new V(.132f,-.2f,0),new V(.132f,5.77f,0),.023f,0x4d585b,4,7);
        B(.149f,2.67f,0,.208f,.457f,.263f,0x626b6e);
        Tube(new V(0,1.263f,0),new V(0,1.694f,0),.136f,0x506478,0,14);
        B(0,1.471f,.138f,.094f,.211f,.009f,0xd8dfd5);
        if(lamp){
            Tube(new V(0,4.51f,0),new V(0,4.84f,.86f),.035f,0x536067);
            B(0,4.83f,.947f,.213f,.115f,.665f,0x57616c,metal);
            B(0,4.749f,.972f,.183f,.058f,.528f,0xf4eddd);
        }
        Hit(0,1,0,.28f,2.5f,.28f); Finish();
    }
}
