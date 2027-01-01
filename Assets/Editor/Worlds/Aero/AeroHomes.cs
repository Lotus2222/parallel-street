using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Aero
    {
        static void Window(float x,float y,float z,float w,float h,int n,bool blind){
            Panel(x,y,z+.042f,w+.206f,h+.195f,.201f,.086f,white);
            B(x,y,z+.153f,w,h,.127f,ink);
            float width=w/n;
            for(int j=0;j<n;j++){
                float u=x-w*.5f+(j+.5f)*width;
                B(u,y,z+.211f,width-.046f,h-.074f,.096f,j%3==0?0x1f839e:0x2067a4,pane);
                B(u-width*.5f,y,z+.269f,.04f,h+.02f,.067f,pearl,ceramic);
                if(blind){
                    int steps=3+(j+2)%4;
                    for(int k=0;k<steps;k++)B(u,y+h*.5f-.066f-.102f*k,z+.284f,width-.043f,.067f,.127f,white,ceramic);
                }else{
                    B(u,y+h*.25f,z+.277f,width,.038f,.058f,white,ceramic);
                }
            }
            B(x+w*.5f,y,z+.27f,.048f,h+.02f,.067f,white);
            Tray(x,y-h*.5f-.075f,z+.14f,w+.34f,.121f,.626f,.086f,pearl);
        }
        static void Door(float x,float y,float z,int accent,int id){
            Panel(x,y+1.237f,z,2.073f,2.665f,.176f,.176f,white);
            Panel(x,y+1.236f,z+.094f,1.851f,2.513f,.065f,.077f,ink);
            B(x,y+1.225f,z+.172f,1.788f,2.44f,.11f,id%2==0?accent:pearl,ceramic);
            if(id%3==0){
                for(int j=0;j<7;j++)B(x+.423f,y+.29f+.307f*j,z+.246f,.647f,.238f,.048f,0x22819d,pane);
                B(x+.011f,y+1.2f,z+.26f,.073f,2.415f,.058f,white);
            }else{
                int count=id%2==0?1:3;
                for(int i=0;i<count;i++)Panel(x+.079f+(i-.5f*(count-1))*.401f,y+1.388f,z+.237f,count==1?1.112f:.289f,1.669f,.064f,.141f,0x287a9f,pane);
                if(count==1)LeafMark(new V(x+.046f,y+1.374f,z+.281f),.193f,0xa9eb33);
            }
            Tube(new V(x-.712f,y+.93f,z+.334f),new V(x-.712f,y+1.42f,z+.334f),.027f,steel,metal,8,-1,true);
            for(int i=0;i<2;i++)B(x-.713f,y+1.012f+i*.346f,z+.267f,.05f,.049f,.133f,steel);
            Panel(x-1.174f,y+1.291f,z+.121f,.285f,.439f,.23f,.092f,white);
            Pod(new V(x-1.174f,y+1.231f,z+.241f),.071f,.086f,.04f,accent,gloss);
            Tray(x,y-.107f,z+.306f,2.489f,.212f,1.068f,.111f,pearl,tileWall);
            Tray(x,y-.347f,z+.373f,2.714f,.273f,1.185f,.11f,0x99b9b9,tileWall);
            Hit(x,y+.631f,z+.277f,2.549f,2.41f,1.233f);
        }
        static void Apartment(int side,float from,float to,int id){
            float z=(from+to)*.5f,span=to-from;
            float distance=new[]{4.773f,4.38f,5.316f,5.759f,4.562f,5.118f,6.18f}[id];
            Lot("terrace "+id,side,distance,z);
            int tone=new[]{0xedeaca,0xcfdfef,0xd6e7d2,0xbbe6f1,0xf4ede1,0xe4eae5,0xe1f1f1}[id];
            int accent=new[]{lime,sky,teal,0x659ccc,0x87bc16,deep,sky}[id];
            float h=3.32f+id%3*.137f;
            B(0,1.117f,-4.72f,span,4.53f+id%3*.311f,9.449f,tone,stucco);
            B(0,-.031f,.032f,span,1.241f,.089f,0x9aadae,tileWall);
            int s=(id%3==0||id==2)?1:-1;
            float x=(span*.5f-2.05f)*s,mid=-s*1.788f;
            float y=.261f-.072f*x*side;
            B(x,1.44f,.099f,3.184f,3.97f,.213f,accent,id%3==0?mosaic:tileWall);
            Door(x,y,.221f,accent,id);
            float width=span-4.559f;
            Window(mid,1.701f,.058f,width,1.893f,Mathf.Max(2,(int)width),id==3||id==4);
            if(id==3||id==6||id==1)WallGarden(mid,.425f,.413f,width+.12f,id==6?white:0x648fe5);
            if(id==5||id==2){
                for(int j=-1;j<=1;j++)Pot(new V(mid+j*.793f,-side*(mid+j*.793f)*.072f,.84f),j==0?1.369f:.723f,j==1?teal:white,j!=0);
            }
            if(id==4){
                for(int j=0;j<8;j++){
                    float u=mid+(j-3.5f)*width/8;
                    Box(new V(u,2.894f,.704f),V.right*width/16,V.up*.034f,new V(0,-.287f,.673f),j%2==0?white:0x3fc4c5,fabric);
                    Panel(u,2.521f,1.359f,width/8,.213f,.067f,.087f,j%2==0?white:0x3fc4c5,fabric);
                }
            }
            bool lean=id==4||id==0;
            int floors=id==3||id==6?0:id==1||lean?2:1;
            Upper(span,h,floors,id+2);
            if(id==2||id==5)Ivy(new V(mid,h+.162f,.899f),width*.81f,.597f);
            Done();
            if(floors==0){
                Lot("atrium "+id,side,distance,z);
                Shell(0,h+.362f,-2.46f,span-.187f,3.33f,1.462f,teal,false);
                for(int j=-2;j<=2;j++)Pot(new V(j*1.236f,h+.176f,-.45f),1.122f,j%2==0?teal:white,true);
                Done();
                Lot("atrium skin "+id,side,distance,z,true);
                Shell(0,h+.362f,-2.46f,span-.187f,3.33f,1.462f,teal,true);Done();
            }
        }
        static void Upper(float w,float h,int floors,int id){
            for(int i=0;i<=floors;i++){
                float f=h+i*2.897f,goal=(i==floors?.794f:1.153f);
                Tray(0,f,-3.766f,w+.116f,.268f,7.49f+goal*2,.364f,white);
                if(i==floors){
                    B(-w*.187f,f+.548f,-4.411f,3.681f,.882f,3.689f,pearl,stucco);
                    if(id%3==1)for(int m=0;m<6;m++)Box(new V(-w*.185f+(m-2.5f)*.69f,f+1.166f,-4.392f),V.right*.329f,V.up*.052f,new V(0,.291f,1.891f),0x265691,pane);
                    continue;
                }
                int design=(i+id)%4;
                float z=design==2?.064f:-1.083f;
                B(0,f+1.419f,z-3.48f,w-.352f,2.892f,6.951f,id%2==0?pearl:white,stucco);
                if(design==2){
                    Window(0,f+1.469f,z,w-.949f,1.962f,9,true);
                    continue;
                }
                for(int s=-1;s<=1;s+=2){
                    float u=s*w*.233f;
                    Window(u,f+1.49f,z,w*.429f,2.324f,4,design==3&&s>0);
                    B((w*.5f-.285f)*s,f+1.46f,-.487f,.197f,2.947f,2.142f,white);
                }
                int n=Mathf.RoundToInt(w*.77f);
                for(int j=0;j<=n;j++){
                    float x=(w-.449f)*(j/(float)n-.5f);
                    Tube(new V(x,f+.109f,.93f),new V(x,f+1.151f,.93f),.027f,steel);
                    if(j==n)continue;
                    float length=(w-.449f)/n;
                    if(design==0)Panel(x+length*.5f,f+.647f,.902f,length-.087f,.868f,.085f,.112f,j==2?0x78bb19:0x33a0c5,gloss);
                    if(design==1)for(int l=1;l<=6;l++)B(x+length*.5f,f+.176f+l*.144f,.938f,length,.029f,.056f,white,ceramic);
                    if(design==3)for(int l=1;l<7;l++)B(x+length*l/7,f+.634f,.933f,.029f,1.109f,.034f,0x347984,ceramic);
                }
                Tube(new V(.167f-w*.5f,f+1.187f,.929f),new V(w*.5f-.167f,f+1.187f,.929f),.054f,design==1?teal:white,ceramic,10,-1,true);
                if(design==1){
                    for(int j=-1;j<=1;j+=2)Tube(new V(j*1.911f,f,-.153f),new V(j*1.911f,f+2.241f,.186f),.028f,steel);
                    Wire(new V(-1.911f,f+2.237f,.186f),new V(1.911f,f+2.237f,.186f),.05f,.011f,steel);
                    for(int j=0;j<3;j++){
                        float x=.798f*j-.826f;
                        B(x,f+1.749f,.184f,.66f,.941f,.035f,j==0?white:j==1?0x98db5b:0x89b5e2,fabric);
                        B(x,f+1.392f,.159f,.667f,.063f,.069f,white,fabric);
                    }
                }else{
                    WallGarden(w*.232f,f+.812f,1.106f,2.82f,id%2==0?white:0x77adea);
                    Pot(new V(-w*.154f,f+.144f,.211f),1.341f,white,true);
                }
            }
        }
        static void BackGate(){
            Begin("AQ court beyond the slope",0,G(-14),-14);
            B(0,1.547f,-2.824f,23,4.697f,6.411f,white,stucco);
            B(.03f,1.412f,.452f,6.274f,3.311f,.241f,0xa8d9bf,mosaic);
            Window(0,1.54f,.619f,5.12f,2.391f,6,true);
            Tray(0,3.249f,-1.956f,23,.343f,6.642f,.364f,white);
            Tray(0,3.976f,-1.967f,23,.241f,6.642f,.394f,white);
            Ivy(new V(.28f,3.342f,1.308f),6.484f,.987f);
            WallGarden(1.76f,.128f,.963f,2.492f,white);Done();
        }
    }
}
