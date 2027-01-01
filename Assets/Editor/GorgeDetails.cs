using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            // One texture contains only the type. Letter shapes follow the local face
            // even for the projecting four-character sign and its reverse.
            static void Letters(V p,V across,V up,int line,int c,int part=-1){
                V n=V.Cross(up,across).normalized;
                float a=part<0?.006f:.25f*part+.003f,b=part<0?.994f:a+.244f;
                int start=pts.Count;
                void Corner(float x,float y,float u,float v){
                    Pt(p+across*x+up*y,n,c,write+line);
                    ids[ids.Count-1]=new Vector2(write+line+u*.25f,v);
                }
                Corner(-.5f,-.5f,a,.012f);Corner(-.5f,.5f,a,.988f);
                Corner(.5f,.5f,b,.988f);Corner(.5f,-.5f,b,.012f);
                Tri(start,start+1,start+2);Tri(start,start+2,start+3);
            }
            static void Board(V p,float w,float h,int line,int bg,int c,float size=.92f){
                Slab(p,w,h,.085f,bg,paint,.012f);
                for(int s=-1;s<=1;s+=2){
                    Slab(p+Y*(h*.5f-.044f)*s+Z*.045f,w-.073f,.012f,.01f,c,paint);
                    Slab(p+X*(w*.5f-.044f)*s+Z*.045f,.012f,h-.075f,.01f,c,paint);
                    for(int t=-1;t<=1;t+=2){
                        V v=p+X*(w*.5f-.1f)*s+Y*(h*.5f-.09f)*t;
                        Tube(v+Z*.042f,v+Z*.052f,.016f,pipe,steel,7,-1,true);
                    }
                }
                Letters(p+Z*.052f,-X*w*size,Y*h*size,line,c);
            }
            static void BladeSign(V p){
                for(int s=-1;s<=1;s+=2){
                    Slab(p+Y*(1.27f*s)-Z*.49f,.094f,.084f,1.51f,pipe,steel);
                    Beam(p-Z*1.08f+Y*s*.83f,p-Z*.53f+Y*s*1.26f,.05f,pipe);
                }
                // Two translucent acrylic faces in a narrow oxidised angle-iron frame.
                Slab(p,.256f,3.36f,.918f,0x633c32,steel,.016f);
                Slab(p+Z*.46f,.202f,3.206f,.02f,0xf4dfb3,1043);
                for(int s=-1;s<=1;s+=2){
                    V f=p+X*.135f*s;
                    Slab(f,.02f,3.247f,.83f,0xffefd0,1043);
                    for(int j=0;j<4;j++)Letters(f+X*.018f*s+Y*(1.143f-j*.763f),Z*.754f*s,Y*.76f,1,0xbf3624,j);
                    Slab(f+Z*.438f,.046f,3.338f,.043f,rust,steel);
                    Slab(p+Y*1.664f*s,.303f,.074f,.975f,0x51392e,steel);
                    for(int j=0;j<6;j++){
                        V a=f+Z*.437f+Y*(1.489f-.59f*j);
                        Tube(a,a+X*.033f*s,.012f,old,steel,6,-1,true);
                    }
                }
                Wire(p+Y*1.64f-Z*.348f,p+Y*1.79f-Z*2.21f,.62f,.014f,ink,12);
            }
            static void PaneFrame(V p,float w,float h,int c,int count=3,bool bars=false,bool close=true,bool explicitSash=false){
                int glass=Pick(0x304643,0x293534,0x182423,0x1d2b28,0x222c2c);
                Slab(p,w+.086f,h+.085f,.071f,0x35302a,wood);
                Slab(p+Z*.056f,w,h,.04f,glass,paneGlass);
                for(int j=0;j<=count;j++)
                    Slab(p+Z*.091f+X*((j/(float)count-.5f)*w),.046f,h+.076f,.069f,c,paint);
                for(int j=0;j<3;j++)
                    Slab(p+Z*.093f+Y*(h*(j==0?-.5f:j==1?.24f:.5f)),w+.071f,.043f,.06f,c,paint);
                Slab(p-Y*(h*.5f+.063f)+Z*.114f,w+.234f,.086f,.288f,old,rough);
                if(!close)return;
                for(int j=0;j<count;j++){
                    V t=p+X*(((j+.5f)/count-.5f)*w)+Z*.082f;
                    if(R()<.45f)Slab(t+Y*.367f*h,.02f,.244f*h,.04f,c,steel);
                    Slab(t-X*(w/count*.44f)-Y*.185f,.032f,.096f,.061f,old,steel);
                }
                for(int s=-1;s<=1;s+=2){
                    Slab(p+X*(w*.5f+.065f)*s,.074f,h+.13f,.126f,dirty,rough);
                    Slab(p+Y*(h*.5f+.053f)*s,w+.136f,.069f,.132f,dirty,rough);
                }
                if(!bars){
                    if(h>1.1f&&h<1.78f&&w>1.5f&&R()<.48f&&!explicitSash)
                        OpenCasement(p,w,h,c,count);
                    return;
                }
                bool box=R()<.56f;
                float outZ=box?.52f:.203f;
                int m=Pick(pipe,0x766651,blueGrey);
                V f=p+Z*outZ;
                for(int j=0;j<4;j++)
                    Slab(f+Y*((j/3f-.5f)*h),w+.18f,.028f,.029f,m,steel);
                int n=CeilToInt(w/.136f);
                for(int j=0;j<=n;j++)
                    Slab(f+X*((j/(float)n-.5f)*(w+.075f)),.018f,h+.076f,.019f,m,steel);
                if(box){
                    for(int s=-1;s<=1;s+=2){
                        Slab(p+Z*.28f+Y*s*(h*.5f+.03f),w+.198f,.046f,.61f,m,steel);
                        for(int t=0;t<5;t++)
                            Slab(p+Z*(.114f+t*.088f)+X*s*(w*.5f+.037f),.018f,h+.076f,.018f,m,steel);
                    }
                }
            }
            static void PipeDrop(float x,float top,float ground,int c,float outZ=.127f){
                V p=new V(x,ground,outZ);
                Tube(p+Y*.14f,p+Y*(top-ground),.062f,c,paint,12,-1,true);
                for(float j=.47f;j<top-ground;j+=1.93f){
                    Tube(p+Y*j,p+Y*(j+.076f),.073f,pipe,steel,12,-1,true);
                    Slab(p+Y*j-Z*.068f,.044f,.039f,.165f,pipe,steel);
                }
                Tube(p+Y*.19f,p+Y*.107f+Z*.126f,.065f,c,paint,12);
                Tube(p+Y*.108f+Z*.124f,p+Y*.106f+Z*.131f,.056f,ink,steel,12,-1,true);
            }
            static void Cooler(V p,bool detail=true){
                for(int s=-1;s<=1;s+=2){
                    V f=p+X*.34f*s-Y*.33f;
                    Slab(f-Z*.08f,.047f,.044f,.71f,pipe,steel);
                    Beam(f-Z*.426f-Y*.243f,f+Z*.138f,.037f);
                }
                Slab(p,.91f,.622f,.399f,0xd3cdbb,paint,.026f);
                V hub=p-X*.123f+Z*.21f;
                Tube(hub-Z*.032f,hub,.248f,0x292b27,steel,26,-1,true);
                if(detail){
                    Tube(hub,hub+Z*.024f,.066f,pipe,steel,14,-1,true);
                    for(int i=0;i<5;i++){
                        float a=tau*i/5;
                        V v=X*Cos(a)+Y*Sin(a);
                        V r=V.Cross(Z,v);
                        Quad(hub+v*.04f+Z*.007f,hub+v*.12f+r*.066f+Z*.006f,hub+v*.209f+r*.036f+Z*.01f,hub+v*.196f-r*.071f+Z*.012f,0x6d7067,steel);
                    }
                    for(int j=1;j<9;j++)Ring(hub+Z*.025f,X*(j*.029f),Y*(j*.029f),.0044f,dirty,steel,20);
                    for(int j=-1;j<=1;j++)Slab(hub+X*j*.155f+Z*.031f,.012f,j==0?.48f:.387f,.012f,old,steel);
                }else for(int j=-4;j<=4;j++)Slab(hub+Y*j*.052f+Z*.014f,.43f-Abs(j)*.034f,.016f,.012f,old,steel);
                for(int i=0;i<7;i++)Slab(p+new V(.302f,-.19f+i*.039f,.204f),.154f,.013f,.013f,pipe,steel);
                Slab(p+new V(.302f,.134f,.204f),.161f,.066f,.014f,0x507a80,paint);
                Wire(p+X*.432f,p+X*.849f-Z*.445f+Y*.41f,.423f,.026f,dirty,12);
            }
            static void Canopy(V p,float w,float depth,int c){
                V slope=Z*depth-Y*.318f;
                V n=V.Cross(slope,X).normalized;
                int count=CeilToInt(w/.063f);
                for(int j=0;j<count;j++){
                    V a=p+X*((j/(float)count-.5f)*w)+Y*(j%2*.029f);
                    V b=p+X*(((j+1f)/count-.5f)*w)+Y*((1-j%2)*.029f);
                    V tip=slope;
                    Quad(a,b,b+tip,a+tip,Tone(c,R(.93f,1.036f)),paint,n);
                    V baseY=p+slope-Y*.094f;
                    Quad(a+tip,b+tip,baseY+X*(b.x-p.x),baseY+X*(a.x-p.x),c,steel);
                }
                Slab(p+slope-Y*.091f-Z*.032f,w+.027f,.033f,.056f,pipe,steel);
                for(int s=-1;s<=1;s+=2){
                    V f=p+X*s*w*.418f;
                    Beam(f,f+slope-Y*.046f,.048f);
                    Beam(f+Y*.56f,f+slope*.934f,.022f);
                }
            }
            static void Shutter(V p,float w,float h,int c){
                Slab(p,w,h,.111f,c,roller);
                for(int s=-1;s<=1;s+=2)Slab(p+X*s*w*.5f+Z*.069f,.09f,h+.1f,.143f,pipe,steel);
                Slab(p+Y*(h*.5f+.063f)+Z*.04f,w+.24f,.218f,.35f,blueGrey,paint,.05f);
                Slab(p-Y*(h*.5f-.042f)+Z*.052f,w,.078f,.079f,pipe,steel);
                Slab(p-Y*(h*.5f-.19f)+Z*.079f,.23f,.028f,.064f,old,steel);
            }
            static void GateFold(V p,float width,float height,int c){
                int n=RoundToInt(width/.172f);
                for(int j=0;j<=n;j++){
                    V a=p+X*((j/(float)n-.5f)*width);
                    Slab(a,.025f,height,.049f,c,steel);
                    if(j==n)continue;
                    for(int i=0;i<4;i++){
                        V b=a+Y*(height*(i/4f-.49f))+Z*.03f;
                        Beam(b,b+X*(width/n)+Y*(height*.23f),.016f,c);
                        Beam(b+Y*(height*.23f),b+X*(width/n),.016f,c);
                    }
                }
                for(int s=-1;s<=1;s+=2)Slab(p+Y*height*s*.5f,width+.087f,.048f,.101f,c,steel);
            }
            static void Notice(V p){
                Slab(p,.457f,.62f,.009f,0xc9b99a,limeCoat);
                Letters(p+Z*.006f+Y*.216f,-X*.401f,Y*.083f,12,0x883728);
                for(int j=0;j<10;j++){
                    float w=j==9?.19f:R(.286f,.371f);
                    Slab(p+Y*(.132f-j*.034f)+Z*.006f+X*(.18f-w*.5f),w,.005f,.004f,0x726751,wood);
                }
                Ring(p-X*.107f-Y*.21f+Z*.01f,X*.055f,Y*.055f,.0043f,0x9d4a38,paint,16);
            }
        }
    }
}
