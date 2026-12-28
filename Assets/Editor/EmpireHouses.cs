using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        // All fronts are built facing +Z. A verge, a porch and the canal bank use the same joinery.
        static partial class Empire {
            const int ink=0x182222, chalk=0xd5c5a6, putty=0xb4ad9c, copper=0x627166, stoneBlue=0x696e6d;
            const int fir=0x294439, iron=0x272f30, bottleGreen=0x263c39, tileBlue=0x354450, russet=0x965746;
            const int mantle=241, wick=242, roadLamp=243;
            static void House(string tag,V ground,float bearing,float width,float depth,int levels,int bays,int id,bool rich=true,bool frontPeak=false){
                Begin("HL   "+tag,ground.x,ground.y,ground.z,bearing);
                float a=width*.5f, floor=id==29?3.855f:3.054f+.121f*(id%3), H=levels*floor+.384f;
                int body=id==29?0xe2d8c4:id%4==0?0xd2b897:id%4==1?0x925541:id%4==2?0xb9ad99:0x865442;
                int wallType=id==29||id%2==0?wall:brickwork;
                int paint=id%3==0?0x47392e:id%3==1?fir:bottleGreen;
                B(0,H/2-.42f,-depth/2,width,H+.84f,depth,body,wallType);
                B(0,.031f,-depth/2,width+.152f,1.162f,depth+.158f,0x686961,stone);
                B(0,.608f,-depth/2,width+.212f,.095f,depth+.226f,putty,stone);
                B(0,H-.17f,-depth/2,width+.217f,.24f,depth+.207f,putty,stone);
                B(0,H+.011f,-depth/2,width+.411f,.15f,depth+.442f,stoneBlue,slate);
                float pitch=width/bays;
                int entry=id==29||id==14||id==5||id==8||id==11?bays/2:id%2==0?bays-1:0;
                for(int j=0;j<bays;j++){
                    float u=(j-.5f*(bays-1))*pitch;
                    float y0=ground.z<54&&Abs(ground.x)>3?G(ground.z-Sin(bearing*Deg2Rad)*u)-ground.y:0;
                    for(int r=0;r<levels;r++){
                        if(r==0&&j==entry){Door(u,y0,id,paint,rich);continue;}
                        bool lit=id==29 ? r==1&&j!=1 :
                            id==14 ? r==1&&j==0 : ((id*11+r*7+j*3)%17==1||id==5&&r==0&&j==2);
                        float h=id==29?2.037f:r>0?1.564f:1.721f;
                        float y=floor*r+(r==0?1.95f:1.851f);
                        float w=Min(id==29?1.659f:id%3==1?1.139f:1.25f,pitch*.69f);
                        Window(u,y,w,h,paint,id*11+r*4+j,lit,rich,pitch>w*1.92f&&(id==29||id==14||id%3!=1));
                        if(r==0&&rich&&y0<.02f&&(id+j)%3!=1){
                            B(u,.318f,.099f,.791f,.293f,.081f,0x182329,metal);
                            for(int i=-3;i<=3;i++)B(u+i*.098f,.316f,.155f,.025f,.311f,.031f,0x494444,rail);
                        }
                    }
                }
                for(int side=-1;side<=1;side+=2){
                    float x=side*(a+.031f);
                    for(int f=0;f<levels;f++)for(int j=0;j<2;j++){
                        float z=-(.256f+j*.48f)*depth,y=1.964f+floor*f;
                        bool lit=(id+f*11+side*3+j*5)%21==0&&id!=29;
                        B(x,y,z,.147f,1.716f,1.243f,stoneBlue,stone);
                        B(x+side*.086f,y,z,.102f,1.564f,1.096f,lit?0xd09952:0x172433,lit?glow:pane);
                        B(x+side*.129f,y,z,.08f,1.642f,.049f,paint,oak);
                        B(x+side*.131f,y+.202f,z,.078f,.052f,1.138f,paint,oak);
                        B(x+side*.056f,y-.877f,z,.301f,.106f,1.464f,putty,stone);
                    }
                    if(rich){
                        for(int f=0;f<levels;f++)for(int k=0;k<7;k++){
                            float y=floor*f+.814f+k*.417f;
                            if(y>H-.32f)continue;
                            B(side*(a-.122f),y,.026f,k%2==0?.281f:.413f,.387f,.064f,Tone(body,1.105f),stone);
                        }
                    }
                }
                float pipe=(a-.197f)*(id%2==0?1:-1);
                Tube(new V(pipe,-.487f,.178f),new V(pipe,H-.136f,.178f),.067f,copper,metal,10);
                Tube(new V(pipe,H-.146f,.178f),new V(pipe,H+.033f,.432f),.066f,copper,metal,9,.095f);
                for(float y=.54f;y<H;y+=1.471f){
                    B(pipe,y,.093f,.189f,.073f,.22f,iron,metal);
                    Tube(new V(pipe,y-.053f,.178f),new V(pipe,y+.052f,.178f),.082f,copper,metal,10);
                }
                Roof(a,depth,H,frontPeak,id,body,wallType,rich);
                Finish(ground.z<64);
            }

            static void Window(float x,float y,float w,float h,int paint,int seed,bool lit,bool rich,bool shutter){
                B(x,y,.035f,w+.248f,h+.231f,.135f,stoneBlue,stone);
                B(x,y,.112f,w+.116f,h+.143f,.097f,ink,oak);
                int c=lit?(seed%3==0?0xffd991:seed%3==1?0xffd9a3:0xf8bd66):0x243447;
                Pane(x,y,.169f,w,h,2,seed%3==1?3:2,paint,c,lit?glow:pane,rich?.047f:.064f);
                B(x,y-h*.5f-.104f,.154f,w+.379f,.137f,.324f,putty,stone);
                B(x,y+h*.5f+.121f,.104f,w+.33f,.164f,.244f,Tone(putty,.878f),stone);
                if(rich){
                    B(x,y+h*.5f+.223f,.148f,w+.407f,.062f,.316f,putty,stone);
                    for(int k=-1;k<=1;k+=2)
                        B(x+k*w*.38f,y-h*.5f-.2f,.127f,.113f,.147f,.205f,stoneBlue,stone);
                }
                if(lit){
                    for(int q=-1;q<=1;q+=2){
                        float sw=w*(q<0?.174f:.116f);
                        B(x+q*(w-sw)*.5f,y,.216f,sw,h,.012f,0xb7793d,glow);
                    }
                    B(x,y+h*.448f,.21f,w,.103f*h,.017f,0x9b6d39,glow);
                }else if(seed%4==0){
                    for(int j=0;j<8;j++)
                        B(x,y+h*.458f-j*h*.073f,.216f,w-.019f,h*.065f,.013f,0x585951,oak);
                }
                if(!shutter)return;
                for(int q=-1;q<=1;q+=2){
                    float u=x+q*(.749f*w+.108f),sh=w*.474f;
                    B(u,y,.105f,sh,h+.113f,.113f,paint,oak);
                    for(int j=-1;j<=1;j+=2){
                        B(u+j*(sh*.5f-.031f),y,.169f,.061f,h+.134f,.052f,Tone(paint,1.121f),oak);
                        B(u,y+j*h*.491f,.163f,sh,.117f,.077f,paint,oak);
                        B(u-q*.111f,y+j*h*.339f,.218f,.236f,.031f,.031f,iron,metal);
                    }
                    B(u,y,.179f,sh,.078f,.078f,paint,oak);
                    int n=rich?16:11;
                    for(int j=0;j<n;j++)B(u,y+(j-(n-1)*.5f)*h*.902f/n,.17f,sh-.119f,.046f,.06f,Tone(paint,1.22f),oak);
                }
            }

            static void Door(float x,float baseY,int id,int paint,bool rich){
                float floor=baseY+.223f;
                for(int j=0;j<2;j++)
                    B(x,floor-.31f-.113f*j,.341f+j*.261f,1.71f+j*.22f,.622f,.726f,0x979287,stone);
                B(x,floor+1.287f,.141f,1.58f,2.669f,.272f,0x282823,oak);
                B(x,floor+1.139f,.261f,1.28f,2.282f,.103f,paint,oak);
                for(int s=-1;s<=1;s+=2){
                    B(x+.788f*s,floor+1.298f,.154f,.167f,2.656f,.341f,0xaeab9c,stone);
                    for(int f=0;f<2;f++){
                        float y=floor+(f==0?.473f:1.557f),h=f==0?.589f:1.204f;
                        B(x+.297f*s,y,.32f,.466f,h,.082f,Tone(paint,1.35f),oak);
                        B(x+.297f*s,y,.361f,.379f,h-.093f,.036f,Tone(paint,.757f),oak);
                    }
                }
                bool burn=id==14||id==29||id==7;
                Pane(x,floor+2.428f,.279f,1.352f,.327f,4,1,iron,burn?0xe7aa62:0x253444,burn?glow:pane);
                B(x,floor+2.7f,.203f,1.906f,.159f,.423f,putty,stone);
                B(x,floor+2.82f,.249f,2.041f,.088f,.552f,stoneBlue,stone);
                if(!rich)return;
                B(x,floor+1.083f,.389f,.386f,.107f,.068f,0xb3965a,brass);
                B(x,floor+1.082f,.429f,.319f,.057f,.016f,ink,metal);
                B(x+.473f,floor+1.184f,.386f,.093f,.318f,.079f,0x927549,brass);
                Disc(new V(x+.471f,floor+1.19f,.462f),.056f,.077f,0xcda863,brass,12);
                if(id==14){
                    B(x-1.105f,floor+1.745f,.081f,.406f,.306f,.101f,chalk,stone);
                    B(x-1.105f,floor+1.745f,.148f,.371f,.278f,.036f,0x243c48,metal);
                    Number14(x-1.105f,floor+1.745f,.173f,.184f,0xffeed1,stone);
                    B(x-1.073f,floor+1.19f,.119f,.138f,.232f,.069f,0x96734c,brass);
                    Tube(new V(x-1.073f,floor+1.222f,.153f),new V(x-1.073f,floor+1.222f,.173f),.039f,creamLight,stone,12,-1,true);
                    B(x,floor+.021f,.6f,.929f,.04f,.443f,0x5a4131,oak);
                    B(x,floor+2.881f,.556f,2.164f,.132f,1.338f,copper,metal);
                    for(int q=-1;q<=1;q+=2)Tube(new V(x+q*.942f,floor+2.934f,1.108f),new V(x+q*.942f,floor+3.454f,.034f),.026f,copper,metal);
                }
            }

            static void Roof(float a,float depth,float y,bool gable,int id,int body,int k,bool rich){
                float half=gable?a:depth*.5f,run=gable?depth*.5f:a;
                float rise=Min(3.876f,.741f*half);
                V ridge=new V(0,y+rise,-depth*.5f),along=gable?V.forward:V.right,across=gable?V.right:V.forward;
                for(int s=-1;s<=1;s+=2){
                    V apex=ridge+along*run*s,foot=apex-V.up*rise;
                    Face(foot-across*half,foot+across*half,apex,body,k);
                    V pitch=across*(half+.327f)*s-V.up*(rise+.084f);
                    V axis=along*(run+.254f);
                    V normal=(across*rise*s+V.up*half).normalized;
                    Box(ridge+.5f*pitch,axis,normal*.089f,pitch*.5f,tileBlue,slate);
                    Tube(ridge+pitch-axis,ridge+pitch+axis,.092f,0x53635f,metal,9,-1,true);
                    for(int q=-1;q<=1;q+=2){
                        V at=ridge+axis*q;
                        Tube(at,at+pitch,.109f,0x565959,slate,8,-1,true);
                    }
                    if(rich||id==29)for(int j=1;j<12;j++){
                        V p=ridge+pitch*(j/12f)+normal*.091f;
                        Tube(p-axis,p+axis,.019f,0x4c565b,slate,5);
                    }
                }
                Tube(ridge-along*(run+.283f),ridge+along*(run+.283f),.146f,0x51565a,slate,10,-1,true);
                V stack=ridge+along*(run*.655f*(id%2==0?1:-1))+across*.489f;
                B(stack.x,stack.y-.01f,stack.z,.839f,2.029f,.806f,0x855946,brickwork);
                B(stack.x,stack.y+1.031f,stack.z,1.019f,.145f,.995f,0x54514c,stone);
                for(int j=-1;j<=1;j+=2){
                    V p=stack+V.right*j*.194f+V.up*1.065f;
                    Tube(p,p+V.up*.391f,.122f,0x875940,tiles,10,.146f,true);
                    Tube(p+V.up*.308f,p+V.up*.404f,.164f,0x6a4f3f,tiles,10,-1,true);
                }
                if(gable||!rich||id%2==1)return;
                for(int j=-1;j<=1;j+=2){
                    float x=j*a*.519f,z=-depth*.155f;
                    B(x,y+1.424f,z-.758f,1.483f,1.946f,1.53f,0x566164,slate);
                    Pane(x,y+1.818f,z+.069f,.983f,1.019f,2,2,putty,0x293644,pane);
                    B(x,y+2.44f,z-.809f,1.772f,.183f,2.033f,0x374146,slate);
                }
            }
        }
    }
}
