using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    // Frames and alterations belong to a particular flat. Repeated dimensions
    // are the building kit, the glazing, curtains and balcony infill are not.
    static void Kitchen(float x,float y,float z,float w,float h,int habit,bool door){
        bool lit=habit==1||habit==3||habit==6||habit==10;
        int wood=habit==3||habit==8?0xe8ded3:habit==5?0x78574b:0xaaa39a;
        int window=lit?(habit==3?0xfde9bb:habit==6?0xf79556:0xffcb77):0x28374f;
        int k=habit==10?supper:lit?indoor:reflecting;
        B(x,y,z+.016f,w+.208f,h+.181f,.047f,0x615955);
        B(x,y,z+.057f,w+.099f,h+.076f,.07f,wood);
        B(x,y,z+.115f,w,h,.044f,window,k);
        float mullion=x+(habit==3?0:w*.127f);
        if(habit%4!=2){
            for(int q=-1;q<=1;q+=2){
                float curtainWidth=w*(q==1?.153f:.245f)*(habit==7?1.92f:1);
                int folds=6;
                for(int j=0;j<folds;j++){
                    float at=x+q*(w*.5f-curtainWidth*(j+.5f)/folds);
                    B(at,y,z+.144f,curtainWidth/folds+.001f,h,.011f,
                        Tone(lit?(habit==6?0xc87747:0xecba89):0x69728b,.719f+j%2*.119f),k);
                }
            }
        }else if(habit==2){
            for(int j=0;j<12;j++)
                B(x,y+h*.47f-j*.072f,z+.144f,w,.045f,.018f,0x827674);
        }
        B(mullion,y,z+.169f,.065f,h+.047f,.077f,wood);
        if(habit!=3){
            float span=x+w*.5f-mullion;
            B(mullion+span*.5f,y+h*.213f,z+.172f,span,.063f,.072f,wood);
            if(habit==4||habit==10){
                V acc=new V(mullion+.027f,y+h*.218f,z+.201f);
                V dx=new V(span*.758f,0,.33f),dy=V.up*(h*.265f);
                Box(acc+(dx+dy)*.5f,dx*.5f,dy*.5f,new V(-.013f,0,.009f),0x4a5361,reflecting);
                Edge(acc,acc+dx,.046f,wood);Edge(acc+dy,acc+dx+dy,.046f,wood);Edge(acc+dx,acc+dx+dy,.049f,wood);
            }
        }
        if(door)B(x-w*.18f,y-.39f,z+.182f,w*.6f,.068f,.073f,wood);
        B(x,y-h*.5f-.068f,z+.116f,w+.261f,.088f,.358f,0xb2a99a);
        if(!door&&(habit==10||habit==5)){
            // One silhouette behind the net curtain, another in the open.
            float sill=y-h*.5f;
            float a=x-.167f*w;
            Tube(new V(a,sill,z+.164f),new V(a,sill+.203f,z+.164f),.093f,0x654643,0,9,.124f);
            for(int j=-2;j<=2;j++)Blade(new V(a,sill+.189f,z+.201f),
                new V(.115f*j,.39f-.055f*Mathf.Abs(j),.032f),.053f,0x35412f,.012f);
        }
        if(habit==10){
            B(x-.032f,y+h*.375f,z+.159f,.011f,h*.257f,.013f,0x5f453a);
            Tube(new V(x-.032f,y+h*.221f,z+.152f),new V(x-.032f,y+h*.305f,z+.152f),.142f,0xaa643c,metal,10,.059f);
        }
    }
    static void Loggia(float x,float y,int j,int floor,int block,int habit){
        float w=2.64f;
        int variant=(block+3*j+floor*7+j*floor)%6;
        if(block==2&&j==7)variant=floor==1?2:floor==2?4:floor==3?0:1;
        int frame=variant==3?0xc6bbaa:variant==0?0x506061:0x71838a;
        B(x,y-.063f,.691f,w+.152f,.199f,1.294f,0x989793,panel);
        for(int s=-1;s<=1;s+=2){
            float edge=x+w*.5f*s;
            if(variant==0||variant==5){
                for(int b=0;b<8;b++)
                    B(edge,y+.557f,.193f+b*.153f,.035f,.951f,.026f,frame,worn);
                B(edge,y+.146f,.734f,.038f,.04f,1.183f,frame,worn);
            }else if(variant==4||variant==1){
                for(int b=0;b<9;b++)
                    B(edge,y+.537f,.181f+b*.132f,.054f,.921f,.123f,variant==1?0x94785f:0x668484,worn);
            }else{
                B(edge,y+.542f,.712f,.069f,.932f,1.191f,variant==2?0x79a29d:0x9e907c);
                B(edge+s*.043f,y+.536f,.734f,.035f,.941f,.051f,frame);
            }
            B(edge,y+1.039f,.731f,.067f,.061f,1.221f,frame,worn);
            B(edge,y+.523f,1.299f,.057f,1.048f,.071f,frame,worn);
        }
        if(variant==0||variant==5){
            for(int k=-8;k<=8;k++)B(x+k*.15f,y+.53f,1.277f,.021f,.943f,.029f,frame,worn);
            B(x,y+.152f,1.282f,w,.043f,.039f,frame,worn);
            if(variant==5)B(x+.697f,y+.557f,1.319f,1.142f,.817f,.061f,0x835d43);
        }else if(variant==1||variant==4){
            int col=variant==1?0xb49678:0x709090;
            B(x,y+.55f,1.265f,w-.046f,.93f,.058f,col,worn);
            for(int t=-14;t<=14;t++)B(x+t*.088f,y+.55f,1.297f,.027f,.922f,.046f,Tone(col,.846f),worn);
            if(variant==4){
                B(x-.86f,y+.98f,1.366f,.632f,.207f,.282f,0xae6347);
                Bush(new V(x-.894f,y+1.155f,1.37f),new V(.342f,.149f,.247f),0x758344,28,.56f);
            }
        }else{
            for(int i=-1;i<=1;i++){
                B(x+i*.863f,y+.533f,1.306f,.819f,.941f,.062f,
                    i==-1&&variant==2?0x9eb2ac:0x668389);
                B(x+i*.863f,y+1.839f,1.269f,.838f,1.583f,.039f,i==1?0x626779:0x2f3d52,reflecting);
            }
            for(int k=-3;k<=3;k+=2)B(x+k*.432f,y+1.853f,1.343f,.055f,1.737f,.067f,frame);
            for(int q=-1;q<=1;q+=2){
                B(x+q*1.309f,y+1.828f,.679f,.049f,1.708f,1.264f,0x384052,reflecting);
                B(x+q*1.344f,y+1.828f,.846f,.059f,1.708f,.055f,frame);
                if(variant==2)B(x+q*1.344f,y+2.227f,.698f,.064f,.047f,1.19f,frame);
            }
            B(x,y+2.678f,.71f,w+.125f,.162f,1.34f,0xa09e90);
            if(variant==2)B(x,y+2.227f,1.337f,w,.054f,.062f,frame);
        }
        B(x,y+1.032f,1.304f,w+.032f,.064f,.088f,frame,worn);
        if((variant==0||variant==1)&&habit%3==1){
            Wire(new V(x-1.26f,y+2.239f,.974f),new V(x+1.26f,y+2.239f,.974f),.11f,.009f);
            Cloth(x-.37f,y+2.139f,.974f,.78f,1.024f,0xebe6d9);
            Cloth(x+.362f,y+2.139f,.974f,.454f,.841f,0xbb837c);
        }
    }
    static void FrontDoor(int id,int bay,float x,float y){
        int door=id==2?0x416565:id==3?0x68423a:id==4?0x455c68:id==6?0x70453b:0x62706a;
        float step=y+.373f;
        B(x,y+1.23f,.122f,1.912f,2.65f,.131f,0x403d45);
        B(x,step+1.05f,.235f,1.648f,2.092f,.124f,door,worn);
        B(x+.296f,step+1.042f,.323f,.049f,2.044f,.051f,0x303b3e);
        if(id==3||id==5){
            for(int m=0;m<2;m++){
                float a=x-.618f+m*.213f;
                B(a,step+1.374f,.311f,.174f,1.081f,.074f,0x372d35);
                B(a,step+1.374f,.359f,.121f,.996f,.028f,id==3?0xf5974e:0x73707b,id==3?indoor:reflecting);
            }
            for(int m=0;m<3;m++)B(x+.562f,step+.314f+m*.061f,.34f,.289f,.023f,.065f,0x292933);
        }else{
            B(x-.235f,step+1.52f,.327f,.799f,.638f,.077f,0x2b3341);
            B(x-.236f,step+1.52f,.378f,.69f,.544f,.031f,id==2?0xecbe84:0x63727c,id==2?indoor:reflecting);
            for(int j=-1;j<=1;j++)B(x-.24f+j*.18f,step+1.528f,.401f,.021f,.58f,.021f,door);
        }
        B(x+.114f,step+.992f,.379f,.049f,.349f,.121f,0xb5b6ac,metal);
        B(x-.224f,step+.168f,.311f,.97f,.302f,.04f,0x565854,worn);
        B(x,step+2.222f,.758f,2.814f,.188f,1.724f,0x9f9a94,panel);
        B(x,step+2.328f,.762f,2.87f,.057f,1.776f,0x5e6161,worn);
        if(id%2==0)B(x,step+2.094f,.779f,.617f,.092f,.263f,0xffd096,luminous);
        else{
            Tube(new V(x,step+1.978f,.843f),new V(x,step+2.11f,.843f),.125f,0xf5a04e,luminous,14,.177f,true);
            Tube(new V(x,step+2.094f,.843f),new V(x,step+2.185f,.843f),.199f,dark,metal,14,.108f,true);
        }
        for(int i=0;i<3;i++)B(x,step-.664f-i*.145f,.531f+i*.32f,2.276f,1.32f,1.036f,0xa9a69b,panel);
        Hit(x,step-.438f,.978f,2.28f,1.13f,1.46f);
        for(int s=-1;s<=1;s+=2){
            float w=x+s*1.065f;
            V a=new V(w,step+.927f,.552f),b=new V(w,step+.554f,1.638f);
            Tube(a,b,.032f,door,worn);
            Tube(a,a-V.up*1.04f,.026f,door,worn);
            Tube(b,b-V.up*1.066f,.026f,door,worn);
            Tube(a-V.up*.42f,b-V.up*.42f,.019f,door,worn);
        }
        // A small noticeboard. Old notices overlap under the lip.
        B(x-.997f,step+1.519f,.166f,.239f,.683f,.107f,0x53574f);
        for(int j=0;j<4;j++)B(x-1.02f,step+1.338f+j*.102f,.223f,.132f,.067f,.048f,0xaaa095);
        NumberPlate(x+1.227f,step+1.679f,.226f,id==1?11:id==2?bay==1?12:14:id==3?13:id==4?16:id==5?15:18);
        if(id==5||id==1)return;
        B(x+1.445f,step+1.095f,.256f,.826f,.712f,.099f,0x5b5148,worn);
        for(int i=0;i<6;i++){
            if((i+id)%5==0)continue;
            float left=x+1.202f+(i%3)*.235f,bottom=step+.937f+.31f*(i/3)+R(-.021f,.021f);
            B(left,bottom,.311f+i*.002f,.206f,.265f,.009f,Pick(0xcac6ba,0xdbba8e,0x9eadb4));
            for(int t=0;t<4;t++)B(left,bottom+.079f-t*.042f,.334f,t==0?.135f:R(.091f,.157f),t==0?.017f:.006f,.007f,0x6c6162);
            if(i==2)for(int q=0;q<5;q++)B(left+q*.036f-.06f,bottom-.138f,.336f,.029f,.064f,.007f,0xcabfa8);
        }
    }
    static void NumberPlate(float x,float y,float z,int number){
        B(x,y,z,.569f,.335f,.069f,0x1e4471);
        B(x,y,z+.036f,.515f,.292f,.008f,0xcbcfbe);
        B(x,y,z+.045f,.491f,.275f,.011f,0x1d4670);
        for(int i=0;i<2;i++){
            int val=number/(i==0?10:1)%10;
            for(int j=0;j<7;j++){
                if((numeral[val]&(1<<j))==0)continue;
                bool bar=j==0||j==3||j==6;
                float a=bar?0:j<3?.056f:-.056f;
                float b=bar?(j==0?.098f:j==3?-.098f:0):j==1||j==5?.049f:-.049f;
                B(x+(i==0?.088f:-.088f)-a,y+b,z+.056f,bar?.137f:.026f,bar?.025f:.115f,.012f,0xf4f1da,indoor);
            }
        }
    }
}
