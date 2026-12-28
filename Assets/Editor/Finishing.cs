using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

// Work in metres. A chamfer connects the existing 24 vertices of a box, so
// there is no extra per-vertex payload for the roundover or separate draw call.
public static partial class BuildLane
{
    static Matrix4x4 local;
    static bool shaping, solid;
    // vertex table: Z+ --+,+-+,+++,-++ ; Z- +--,---,-+-,++-
    // X+ +-+, +--, ++-, +++ ; X- ---, --+, -++, -+-
    // Y+ -++, +++, ++-, -+- ; Y- ---, +--, +-+, --+
    static void Joint(int a,int b,int c,int d){
        Tri(a,b,c);Tri(a,c,d);
    }
    static void RoundBox(V p,V x,V y,V z,float r,int col,int kind){
        int s=pts.Count;
        V nx=x.normalized,ny=y.normalized,nz=z.normalized;
        V a=x-r*nx,b=y-r*ny,c=z-r*nz;
        Quad(p-a-b+z,p+a-b+z,p+a+b+z,p-a+b+z,col,kind,nz);
        Quad(p+a-b-z,p-a-b-z,p-a+b-z,p+a+b-z,col,kind,-nz);
        Quad(p+x-b+c,p+x-b-c,p+x+b-c,p+x+b+c,col,kind,nx);
        Quad(p-x-b-c,p-x-b+c,p-x+b+c,p-x+b-c,col,kind,-nx);
        Quad(p-a+y+c,p+a+y+c,p+a+y-c,p-a+y-c,col,kind,ny);
        Quad(p-a-y-c,p+a-y-c,p+a-y+c,p-a-y+c,col,kind,-ny);
        Joint(s+1,s,s+23,s+22);Joint(s+2,s+1,s+8,s+11);
        Joint(s+3,s+2,s+17,s+16);Joint(s,s+3,s+14,s+13);
        Joint(s+5,s+4,s+21,s+20);Joint(s+6,s+5,s+12,s+15);
        Joint(s+7,s+6,s+19,s+18);Joint(s+4,s+7,s+10,s+9);
        Joint(s+9,s+8,s+22,s+21);Joint(s+11,s+10,s+18,s+17);
        Joint(s+13,s+12,s+20,s+23);Joint(s+15,s+14,s+16,s+19);
        Tri(s,s+13,s+23);Tri(s+1,s+22,s+8);Tri(s+2,s+11,s+17);Tri(s+3,s+16,s+14);
        Tri(s+4,s+9,s+21);Tri(s+5,s+20,s+12);Tri(s+6,s+15,s+19);Tri(s+7,s+18,s+10);
    }
    static bool IsPane(int k)=>k==3||k==15||k==16||k==34||k==63||k==72||k==91||k==123||k==129||k==144||k==145||k==165;
    static bool IsRail(int k)=>k==4||k==33||k==58||k==60||k==71||k==124||k==143||k==146||k==153||k==170;
    static bool IsRemoteGlass(int k,int col){
        if(IsPane(k)||k==19||k==38)return true;
        if(k!=6&&k!=13&&k!=18&&k!=37&&k!=51&&k!=66&&k!=81&&k!=105)return false;
        Color32 t=ColorFor(col);
        return t.r<133&&t.b>=t.r&&t.b>41;
    }
    static void FinishBox(V p,V x,V y,V z,int col,int kind){
        if(!solid){PlainBox(p,x,y,z,col,kind);return;}
        float u=x.magnitude,v=y.magnitude,w=z.magnitude;
        float shortest=Min(Min(u,v),w),longest=Max(Max(u,v),w);
        V site=local.MultiplyPoint3x4(p);
        bool near=Abs(site.x)<8.3f && site.z> -16 && site.z<56 && site.y-G(site.z)<12.8f;
        if(!shaping&&longest>.086f&&u*v*w>.0003f)
            Mass(site,x,y,z,kind);
        bool pane=IsPane(kind);
        if(!shaping&&(pane||(!near&&IsRemoteGlass(kind,col)))&&
            w<.176f&&w>0&&u>.202f&&v>.21f&&v<1.75f&&u<6.4f&&Abs(y.y)>v*.995f&&Abs(z.z)>.996f*w){
            bool localPane=near&&pane&&w>.006f&&v>.28f;
            bool distant=!near&&site.z>55&&site.z<148&&Abs(site.x)<59&&v>.36f&&u<2.06f;
            if(localPane||distant){
                // Only the street-facing side receives new exterior detailing.
                V outward=local.MultiplyVector(V.forward);
                V street=(near?new V(0,site.y,site.z):new V(0,site.y,49))-site;
                float dot=V.Dot(outward,street.normalized);
                if(Abs(dot)>.44f){
                    shaping=true;
                    GlazingBars(p,u,v,w,Mathf.Sign(dot),col,kind,localPane);
                    shaping=false;
                }
            }
        }
        if(!shaping&&near&&IsRail(kind)&&u>=.011f&&u<=.072f&&w>=.011f&&w<=.075f&&v>.35f&&v<.782f&&
            Abs(y.y)>v*.999f&&site.y-G(site.z)<4.6f){
            shaping=true;
            FinishBox(p-V.up*(v-.021f),V.right*u*1.58f,V.up*.023f,V.forward*w*1.58f,Tone(col,.83f),kind);
            shaping=false;
        }
        bool ok=near&&shortest>.009f&&longest>.034f&&longest<9.6f&&!pane&&kind!=5&&kind!=8&&kind!=52&&kind!=122&&kind!=149&&kind!=150&&kind!=180&&kind!=183;
        if(ok&&Abs(V.Dot(x,y))<u*v*.01f&&Abs(V.Dot(y,z))<v*w*.01f&&Abs(V.Dot(x,z))<u*w*.01f){
            float radius=Min(shortest*.33f,IsRail(kind)?.0065f:kind==142||kind==62?.009f:.018f);
            RoundBox(p,x,y,z,radius,col,kind);
        }else{
            int s=pts.Count;
            PlainBox(p,x,y,z,col,kind);
            if(pane&&w<=.23f&&u>.2f&&v>.21f&&Abs(y.y)>.991f*v&&Abs(z.z)>.991f*w){
                // A stable room ID and pane u share the unused motion value.
                float room=3+(Abs(RoundToInt(site.x*19+site.y*37+site.z*71))%123)*2;
                for(int j=0;j<8;j++){
                    int corner=j%4;
                    ids[s+j]=new Vector2(kind,room+(corner==1||corner==2?1:0));
                    var c0=paint[s+j];c0.a=(byte)(corner>=2?255:0);paint[s+j]=c0;
                }
            }
        }
    }
    static void GlazingBars(V p,float a,float b,float c,float sign,int tint,int k,bool close){
        // Local coordinates face the lane, distant blocks face the valley.
        int frame=k==165?0x233c5e:k==63?0x46342a:k==123||k==129?0x485054:k==15||k==16?0x5b544e:0x293539;
        if(!close){
            int seed=Abs(RoundToInt(p.x*7+p.y*13+p.z));
            float z=p.z+sign*(c+.021f);
            if(a>.497f)PlainBox(new V(p.x+a*(seed%3-1)*.24f,p.y,z),V.right*.029f,V.up*b,V.forward*.037f,frame,4);
            if(seed%3!=0)PlainBox(new V(p.x,p.y+b*.43f,z),V.right*a,V.up*.026f,V.forward*.034f,frame,4);
            if(seed%4==0)PlainBox(new V(p.x,p.y-b-.041f,z),V.right*(a+.075f),V.up*.055f,V.forward*.153f,0xbdb5a8,0);
            return;
        }
        float surface=p.z+sign*(c+.013f);
        int seed2=Abs(RoundToInt(p.x*21+p.y*57+p.z*13));
        // Rubber seating strips, followed by a slightly projecting formed sill.
        // Extend the workshop gaskets past the cut edges of the glass.
        // Without this lip, the end faces share a plane in a grazing view.
        float lip=k==144?.012f:0;
        for(int side=-1;side<=1;side+=2){
            B(p.x+side*(a-.019f),p.y,surface,.034f,2*b+lip,.063f,frame,4);
            B(p.x,p.y+side*(b-.022f),surface,2*a+lip,.039f,.059f,frame,4);
        }
        if(k==165||k==145||k==123||a<.39f||b<.42f)return;
        B(p.x,p.y-b+.012f,surface+sign*.043f,a*2+.079f,.043f,.187f,Tone(frame,1.72f),4);
        B(p.x,p.y-b-.016f,surface+sign*.131f,a*2+.091f,.029f,.017f,frame,4);
        if(a>.71f&&seed2%4!=0){
            float l=p.x+(seed2%2==0?-1:1)*(a-.106f);
            B(l,p.y-.064f,surface+sign*.038f,.037f,.092f,.062f,frame,4);
            B(l,p.y-.109f,surface+sign*.074f,.024f,.157f,.029f,0xb4b2a1,4);
        }
    }
}
