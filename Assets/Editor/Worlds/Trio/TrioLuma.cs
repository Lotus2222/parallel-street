using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Luma(Transform root){
            Folder("LU   The brass arcades",root);
            Platform("LU",basalt,marble,-9.47f,0x696169,path);
            for(int s=-1;s<=1;s+=2)for(int j=0;j<5;j++){
                int id=j+(s<0?5:0);
                float z=-8.75f+11.77f*j+(s==1?.8f:.19f);
                float face=id==6?3.991f:id==1?4.031f:R(3.694f,4.691f);
                Lot("LU   Apartment "+id,s,z,face);
                int floors=j==4?3:Random.Range(4,7),clad=Pick(0x9c846e,0xbfa481,0x924e3a,0x807260,0x796157);
                float height=4.024f+floors*3.06f;
                B(0,height*.5f-1.12f,-5.08f,11.52f,height+2.24f,9.93f,clad,wall);
                B(0,1.61f,-4.985f,11.755f,4.619f,10.06f,0x2c302f,marble);
                for(int a=0;a<3;a++)B(0,3.698f+.119f*a,.174f,11.756f,.074f,.405f,a==1?antique:0x645244,brass);
                if(id==6)LumaEntry();else{
                    SuiteDoor(id==1,id);
                    for(int k=-1;k<=1;k+=2){
                        float x=3.599f*k;
                        bool lit=(id+k)%4!=1;
                        Pane(x,1.963f,.222f,2.269f,2.18f,3,1,antique,lit?0x9a5732:0x454457,lit?glow:pane);
                        B(x,1.286f,.334f,2.354f,.043f,.081f,antique,brass);
                        B(x,2.663f,.334f,2.354f,.042f,.093f,antique,brass);
                        B(x,.741f,.419f,2.703f,.236f,.871f,0x171e20,marble);
                        if(id%2==1)Border(x,.866f,.506f,2.626f,.41f,.24f,0x3c623c);
                        if((id+k)%3==0)RayFan(new V(x,2.643f,.336f),.873f,10,honey);
                        for(int a=-2;a<=2;a++)Chevron(x+a*.441f,.381f,.161f,.516f);
                    }
                }
                for(int k=-1;k<=1;k+=2){
                    for(int a=0;a<3;a++){
                        float x=(5.137f+a*.19f)*k;
                        B(x,1.586f,.263f,.154f,4.342f,.687f,0x4d433b,marble);
                        B(x,1.472f,.622f,.039f,4.188f,.071f,antique,brass);
                    }
                    if(j==2||j==3)GlazePot(new V(k*4.521f,-.327f*s*k,.824f),1.384f,lacquer,false);
                }
                for(int i=-1;i<=1;i++){
                    float x=i*3.588f;
                    bool bay=i!=0&&(id+i)%3==0;
                    B(x,4+floors*1.505f,-.118f,2.877f,floors*3.077f,.276f,0x464045,facade);
                    for(int f=0;f<floors;f++){
                        float y=5.511f+f*3.06f;
                        bool lit=R()<.291f;
                        int tint=lit?Pick(0xf8b752,0xffcd89,0xca7c3e,0xfb9f51):Pick(0x262c3b,0x283347,0x423a46);
                        if(bay){
                            Tray(x,y,.166f,3,2.77f,1.51f,.723f,tint,lit?glow:pane,.025f);
                            for(int k=0;k<5;k++)B(x+(k-2)*.407f,y,.932f,.061f,2.57f,.083f,antique,brass);
                            for(int k=-1;k<=1;k+=2)Tray(x,y+1.333f*k,.24f,3.08f,.709f,1.639f,.769f,clad,wall);
                            Tray(x,y-.729f,.246f,3.121f,.079f,1.652f,.753f,antique,brass);
                        }else{
                            Pane(x,y,.089f,2.491f,1.942f,3,2,0x352e30,tint,lit?glow:pane);
                            if(i==0&&id!=6&&(f+id)%2==0){
                                B(x,y-1.104f,.597f,3.159f,.266f,1.229f,clad,stone);
                                B(x,y-.18f,1.109f,3.049f,.069f,.09f,antique,brass);
                                for(int j0=-3;j0<=3;j0++){
                                    B(x+j0*.485f,y-.587f,1.109f,.028f,.814f,.043f,basalt,rail);
                                    if(j0!=3)Chevron(x+.24f+j0*.485f,y-.586f,1.105f,.889f);
                                }
                                for(int t=-1;t<=1;t+=2)B(x+t*1.467f,y-.59f,.624f,.096f,.811f,.968f,lacquer,marble);
                            }
                        }
                    }
                }
                for(int j0=-2;j0<2;j0++){
                    float x=(j0+.5f)*3.58f;
                    for(int t=-1;t<=1;t++){
                        float d=t==0?.819f:.526f;
                        B(x+.164f*t,height*.5f+2.26f,.104f,.203f,height-3.36f,d,clad,wall);
                    }
                    if(id%2==0)B(x,5.875f,.547f,.071f,3.44f,.05f,honey,glow);
                }
                // Gable returns, including the exposed end of the last pair of blocks.
                for(int k=-1;k<=1;k+=2)for(int b=0;b<4;b++)for(int f=0;f<floors;f++){
                    bool on=R()<.318f;
                    B(k*5.789f,5.499f+3.06f*f,-1.493f-b*2.14f,.13f,1.98f,1.43f,on?0xedac69:0x34354a,on?glow:pane);
                    B(k*5.897f,5.499f+3.06f*f,-1.493f-b*2.14f,.096f,2.03f,.077f,lacquer,rail);
                }
                B(0,height+.392f,-4.711f,11.811f,.685f,10.947f,basalt,stone);
                B(0,height+.413f,-4.711f,11.842f,.086f,11.026f,antique,brass);
                Finish();
            }
            Begin("LU   Gilded rail");
            B(0,grade+.093f,52,98,.217f,.36f,lacquer,marble);
            B(0,grade+1,52,98,.075f,.088f,honey,brass);
            for(int s=-1;s<=1;s+=2){
                StreetSide(s,2.148f,-13.89f,51.907f,.072f,.255f,0x656372,stone);
                StreetSide(s,2.043f,-13.89f,51.907f,.081f,.028f,antique,brass);
                for(int i=0;i<55;i++){
                    float x=(i+.5f)*.482f*s;
                    if(i%5==2)Chevron(x,grade+.587f,52,.953f);
                    B(x,grade+.586f,52,.037f,.769f,.059f,basalt,rail);
                }
                for(int i=0;i<9;i++){
                    float x=(3.417f+3.297f*i)*s;
                    if(i==1)continue;
                    B(x,grade+.514f,52,.399f,1.102f,.441f,lacquer,marble);
                    Disc(new V(x,grade+1.098f,52),.285f,.109f,antique,brass,8);
                    Pod(new V(x,grade+1.372f,52),.222f,.263f,.225f,creamLight,opalGlass,16);
                }
            }
            Finish();
            Tree(1101,-3.96f,10.69f,5.785f,-.2f,0x4f6444);
            Tree(1102,3.21f,21.71f,5.771f,-.968f,0x6c7242);
            Tree(1103,-3.667f,32.21f,5.346f,.135f,0x426642);
            LumaSquare(root);
        }
    }
}
