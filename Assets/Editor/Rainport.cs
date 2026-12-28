using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    const int ceramic=30,cement=31,shutter=32,alloy=33,smoked=34,curtain=35,tubeLight=36,
        docks=37,portLight=38,canal=39,crt=40,zinc=41,marker=42,stripLight=43;
    const int oil=0x333d40,pipeRust=0x88503e,alloyGray=0x858a86,celadon=0x84e6d8;
    static void Rainport(Transform root){
        Random.InitState(33071);
        Folder("31   Walk-up flats",root);
        // A frontage is set out between the two actual party walls. The
        // shops below are re-fitted independently of the apartments above.
        Tenement(0,-1,-16,-.36f,3.71f,6,0x87938d,0);
        Tenement(1,-1,-.36f,9.36f,3.77f,4,0xb5b39a,1);
        Tenement(2,-1,9.36f,18.76f,4.37f,7,0x718888,0);
        Tenement(3,-1,18.76f,27.82f,3.85f,6,0x889a8d,3);
        Tenement(4,-1,27.82f,37.58f,4.59f,3,0xc1a385,0);
        Tenement(5,-1,37.58f,45.36f,3.56f,6,0x80898a,3);
        Tenement(6,-1,45.36f,52.31f,3.97f,4,0x919d96,0);
        Tenement(7,1,-16,-4.48f,3.99f,5,0xa5ab98,0);
        Tenement(8,1,-4.48f,6.92f,3.68f,7,0x95978b,3);
        Tenement(9,1,6.92f,17.15f,4.23f,4,0x829b8e,2);
        Tenement(10,1,17.15f,26.03f,3.77f,5,0xc6b28f,0);
        Tenement(11,1,26.03f,35.82f,3.61f,7,0x81978b,1);
        Tenement(12,1,35.82f,44.07f,4.61f,4,0x9d9391,0);
        Tenement(13,1,44.07f,52.32f,3.81f,5,0xb39c80,3);
        Folder("32   Under the eaves",root);
        AlleyFittings();
        HangingSigns();
        QuayNetwork();
        PortBasin(root);
        Downpour(root);
    }
    static void Tenement(int id,int s,float a,float b,float inset,int floors,int color,int fit){
        float mid=(a+b)*.5f,w=b-a,top=3.56f+floors*2.91f;
        int trim=Pick(0x576565,0x546666,0x6a5141,0x727b75);
        Begin("Harbour flats "+id,s*inset,G(mid),mid,-s*90);
        B(0,top*.5f-1.54f,-6.34f,w-.01f,top+3.08f,12.11f,color,cement);
        B(0,(top+3.48f)*.5f,-.19f,w-.012f,top-3.48f,.354f,color,id%3==0?cement:ceramic);
        for(int end=-1;end<=1;end+=2){
            float u=end*(w*.5f-.179f);
            B(u,top*.5f-.76f,.046f,.351f,top+1.6f,.28f,Tone(color,.81f),cement);
            int pipe=end==s?0x807869:0x575b58;
            Tube(new V(u,-.46f,.29f),new V(u,top+.43f,.29f),end==1?.076f:.111f,pipe,alloy,10);
            for(int f=0;f<=floors;f++){
                float y=f*2.91f+1.48f;
                B(u,y,.257f,.285f,.065f,.38f,oil,alloy);
            }
        }
        B(0,top+.16f,-4.03f,w+.19f,.354f,9.03f,trim,cement);
        B(0,top+.63f,-.18f,w,.79f,.289f,Tone(color,.74f),cement);
        if(id%3==1){
            Tube(new V(-1,top+.23f,-2.8f),new V(-1,top+3.58f,-2.8f),1.367f,0x676765,alloy,18,-1,true);
            for(int i=0;i<3;i++)Tube(new V(-1,top+.8f+1.19f*i,-2.8f),new V(-1,top+.92f+1.19f*i,-2.8f),1.41f,oil,alloy,18);
        }
        int bays=w>11?4:w<8.13f?2:3;
        float span=(w-.74f)/bays;
        for(int f=0;f<floors;f++){
            float y=3.59f+2.91f*f;
            if(id%3!=1)B(0,y,-.021f,w,.124f,.38f,Tone(color,.77f),cement);
            for(int j=0;j<bays;j++){
                float u=span*(j-(bays-1)*.5f);
                bool loggia=(id+j*3)%5<=1,lit=R()<.23f;
                float ww=span*(loggia?.936f:.714f),hh=loggia?2.147f:1.58f;
                float baseY=y+(loggia?.27f:.735f);
                int glassColor=lit?Pick(0xe8b579,0xb9c6ad,0xfcd594,0x7eaca3,0xd18953):Pick(0x284049,0x37444b,0x324842);
                Pane(u,baseY,.069f,ww,hh,glassColor,lit,trim,j+f+id);
                B(u,baseY-.064f,.19f,ww+.196f,.124f,.504f,Tone(color,.877f),cement);
                if(loggia){
                    float z=(j==1?.886f:.679f);
                    B(u,y+.132f,z*.5f,span,.18f,z+.118f,0x828a7b,cement);
                    B(u+span*.473f,y+1.52f,z*.5f,.109f,2.83f,z,Tone(color,.77f),cement);
                    int railing=(id+j+f/3)%4;
                    B(u,y+1.25f,z,span,.064f,.085f,trim,alloy);
                    if(railing==1){
                        B(u,y+.573f,z,span,.726f,.093f,Tone(color,.74f),ceramic);
                        B(u,y+.976f,z,span,.062f,.146f,trim,alloy);
                    }else{
                        int count=railing==2?7:12;
                        for(int k=0;k<=count;k++)B(u+span*(k/(float)count-.5f),y+.69f,z,.034f,1.09f,.043f,trim,alloy);
                        if(railing==2)for(int k=0;k<4;k++)B(u,y+.317f+k*.241f,z,span,.038f,.051f,trim,alloy);
                    }
                    if(R()<.38f){
                        B(u,y+2.59f,.49f,span,.096f,1.09f,Pick(0x7a4946,0x627e76,0x6b756e),zinc);
                        B(u,y+2.49f,1.013f,span,.224f,.053f,trim,alloy);
                    }
                }else if((j+id)%3==1||R()<.19f){
                    Condenser(u+ww*.249f,y+.409f,.248f,j+id+f);
                }else if(f<2&&R()<.57f){
                    for(int i=0;i<10;i++)B(u+ww*(i*.107f-.48f),baseY+.78f,.35f,.021f,1.728f,.029f,oil,alloy);
                    B(u,baseY+1.53f,.35f,ww+.12f,.034f,.05f,trim,alloy);
                }
                if(!loggia&&j==0&&f<4){
                    B(u-ww*.5f+.12f,baseY+hh+.054f,.277f,ww+.29f,.092f,.712f,Tone(color,.718f),cement);
                }
            }
        }
        PortShop(s,w,mid,fit,id,trim);
        PortFrontage(id,s,w,fit,trim);
        if(id==8)NumberFourteen();
        // The end gable turns towards the water. Return windows and risers
        // stay visible when standing flush against the parapet.
        if(b>52){
            for(int f=0;f<floors;f++){
                float y=5.16f+f*2.91f;
                for(int j=0;j<4;j++){
                    B(s*w*.5f,y,-1.48f-2.71f*j,.082f,1.54f,1.72f,0x364546,smoked);
                    B(s*w*.5f,y,-1.48f-2.71f*j,.119f,1.62f,.073f,trim,alloy);
                }
            }
        }
        Finish(false);
    }

    // The enamel plate is opposite the shared bicycle. The same house
    // number is on the Sovietwave porch, in a different lettering style.
    static void NumberFourteen(){
        const float u=2.796f;
        B(u,1.836f,.361f,.58f,.412f,.119f,0x344342,alloy);
        B(u,1.836f,.429f,.508f,.34f,.034f,0x1a3e46,crt);
        void Dash(float a,float b,float c,float d){
            Edge(new V(u-a,1.836f+b,.46f),new V(u-c,1.836f+d,.46f),.021f,0xe3ba77,stripLight);
        }
        Dash(-.166f,.063f,-.106f,.112f);Dash(-.106f,.114f,-.106f,-.117f);
        Dash(.117f,-.117f,.117f,.115f);Dash(.117f,.115f,-.003f,-.037f);Dash(-.003f,-.037f,.173f,-.037f);
        B(u,1.39f,.383f,.391f,.409f,.105f,0x74827b,alloy);
        for(int j=0;j<5;j++)B(u,1.433f+.025f*j,.444f,.256f,.014f,.022f,oil,alloy);
        B(u,1.29f,.455f,.11f,.055f,.041f,0x73b697,crt);
        B(3.243f,1.12f,.172f,.093f,2.65f,.178f,pipeRust,alloy);
        for(int j=0;j<4;j++){
            float x=1.866f-.46f*(j%2),y=.859f+.277f*(j/2);
            B(x,y,.385f,.442f,.261f,.188f,j==1?0x80634e:0x647266,alloy);
            B(x,y+.049f,.491f,.314f,.041f,.033f,oil,alloy);
            B(x+.062f,y-.051f,.486f,.152f,.049f,.02f,0xbfbe9c,alloy);
        }
    }

    static void Pane(float x,float bottom,float z,float w,float h,int c,bool on,int trim,int seed){
        float y=bottom+h*.5f;
        B(x,y,z,w+.105f,h+.101f,.123f,trim,alloy);
        int bars=w>2.07f?4:3;
        for(int i=0;i<bars;i++){
            float u=x+w*((i+.5f)/bars-.5f);
            bool drawn=on&&(i==0&&seed%3==0||i==bars-1&&seed%5==1);
            B(u,y,z+.072f,w/bars-.053f,h,.045f,drawn?0x615c4b:Tone(c,R(.817f,1.028f)),on?curtain:smoked);
        }
        B(x,bottom+h*.77f,z+.134f,w+.092f,.057f,.061f,trim,alloy);
        if(seed%4==0)B(x-w*.153f,y,z+.15f,.084f,h+.064f,.061f,trim,alloy);
    }

    static void Condenser(float x,float y,float z,int seed){
        int c=seed%3==0?0x8a9085:0xb3ae94;
        B(x,y,z,.89f,.513f,.425f,c,alloy);
        var p=new V(x-.141f,y,z+.223f);
        Tube(p,p+V.forward*.023f,.213f,0x293134,alloy,15,-1,true);
        Loop(p+V.forward*.043f,V.right*.171f,V.up*.171f,.013f,0x696e66,14);
        for(int i=-2;i<=2;i++)B(x-.14f,y+i*.073f,z+.269f,.43f,.016f,.02f,0x8f8e7d,alloy);
        for(int i=0;i<4;i++)B(x+.21f+i*.049f,y,z+.231f,.025f,.289f,.033f,0x605e55,alloy);
        for(int i=-1;i<=1;i+=2)B(x+.322f*i,y-.279f,z,.069f,.063f,.533f,pipeRust,alloy);
    }
    static void PortShop(int s,float w,float mid,int fit,int id,int trim){
        float grade(float u)=>-.072f*u*s;
        float door=(w*.5f-1.42f)*(id%2==0?1:-1);
        float floor=grade(door);
        float span=w-3.39f;
        float x=-Mathf.Sign(door)*1.089f;
        int jade=0x43746d;
        B(0,3.39f,.019f,w,.475f,.59f,trim,ceramic);
        B(door,floor+1.214f,-.118f,1.934f,2.86f,.219f,oil,alloy);
        B(door,floor+1.342f,.014f,1.54f,2.36f,.108f,id%2==0?jade:0x6c5445,alloy);
        for(int i=-1;i<=1;i+=2){
            B(door+i*.376f,floor+1.686f,.09f,.62f,1.38f,.045f,id%3==1?0xefba6f:0x33474b,id%3==1?curtain:smoked);
            B(door+i*.067f,floor+1.15f,.148f,.049f,.283f,.118f,alloyGray,alloy);
            B(door+i*.943f,1.33f,.096f,.144f,3.61f,.336f,trim,ceramic);
        }
        B(door,floor+.043f,.289f,1.824f,.223f,.701f,0x847b6e,cement);
        B(door,floor+2.657f,.39f,2.14f,.13f,1.031f,trim,alloy);
        B(door,floor+2.57f,.63f,.761f,.044f,.088f,id%2==0?0x90d4cb:0xf0ae63,stripLight);
        if(fit==0){
            B(x,1.196f,-.037f,span,3.991f,.218f,id%3==1?0x756251:0x71807b,shutter);
            for(int j=-1;j<=1;j++)B(x+j*span*.5f,1.287f,.102f,.11f,3.84f,.15f,oil,alloy);
            B(x,grade(x)+.193f,.141f,span,.077f,.12f,0x50493b,alloy);
        }else if(fit==3){
            B(x,1.22f,-.154f,span,4,.147f,0x8d958b,ceramic);
            for(int i=0;i<3;i++){
                float u=x+(i-1)*span*.297f;
                B(u,grade(u)+1.39f,.116f,span*.28f,1.83f,.42f,i==1?trim:0x69726f,alloy);
                for(int j=0;j<8;j++)B(u,grade(u)+1.743f+j*.043f,.336f,span*.22f,.022f,.03f,oil,alloy);
                B(u-.182f,grade(u)+1.33f,.34f,.151f,.078f,.06f,i!=1?0x6ac1a2:0xd4995d,crt);
                Tube(new V(u,-.48f,.25f),new V(u,.85f,.25f),.067f,oil,alloy);
            }
        }else{
            int frame=fit==1?0x705144:0x577e7a;
            B(x,1.152f,-.142f,span,3.98f,.291f,frame,ceramic);
            int panes=fit==1?4:5;
            for(int j=0;j<panes;j++){
                float u=x+span*((j+.5f)/panes-.5f),q=span/panes-.097f;
                if(fit==2){
                    B(u,1.39f,.073f,q,2.28f,.174f,0x8a9691,alloy);
                    V p=new V(u,1.27f,.175f);
                    Tube(p,p+V.forward*.053f,.479f,oil,alloy,24,-1,true);
                    Tube(p,p+V.forward*.081f,.37f,0x284049,smoked,24,-1,true);
                    Loop(p+V.forward*.092f,V.right*.403f,V.up*.403f,.026f,alloyGray,22);
                    B(u+.39f,1.27f,.291f,.113f,.229f,.089f,0xaaa79b,alloy);
                    for(int n=-2;n<=2;n++)B(u,.484f+n*.042f,.189f,q*.681f,.02f,.047f,oil,alloy);
                    Tube(new V(u-.27f,2.14f,.262f),new V(u-.27f,2.14f,.293f),.081f,0xa2ab99,alloy,9,-1,true);
                    B(u,2.14f,.19f,q-.098f,.285f,.105f,0x404d50,alloy);
                    B(u+.216f,2.14f,.263f,.228f,.107f,.06f,j==0?0x394646:celadon,crt);
                }else{
                    Pane(u,.846f,.123f,q,1.72f,j==0?0x684c3a:j==1?0xda8741:0xe9a861,j!=0,frame,j+7);
                    for(int n=0;n<5+(j==2?3:0);n++)
                        B(u,2.476f-n*.073f,.306f,q-.048f,.034f,.076f,0x674b40,alloy);
                    B(u,.785f,.268f,q+.124f,.084f,.387f,0x755043,alloy);
                    for(int t=0;t<4;t++){
                        float h=R(.102f,.32f);
                        int stain=Pick(oil,jade,pipeRust);
                        float xx=u+R(-q*.37f,q*.37f),r=R(.043f,.079f);
                        V pot=new V(xx,.834f,.301f);
                        Tube(pot,pot+V.up*h*.71f,r,stain,alloy,9,-1,true);
                        Tube(pot+V.up*h*.71f,pot+V.up*h*.84f,r,stain,alloy,9,r*.41f,true);
                        Tube(pot+V.up*h*.84f,pot+V.up*h,r*.41f,0x927558,alloy,8,-1,true);
                    }
                }
            }
            B(x,2.743f,.289f,span,.081f,.116f,fit==1?0xf3b365:celadon,stripLight);
        }
        if(id%3!=2||fit==2){
            float depth=fit==1?1.44f:fit==2?1.78f:.932f;
            Box(new V(x,3.04f,depth*.5f),V.right*(span*.5f+.08f),V.up*.052f,new V(0,-.201f,depth*.5f),
                fit==1?0x844e3e:0x476067,zinc);
            B(x,2.839f,depth,span+.2f,.162f,.071f,trim,alloy);
            for(int j=-1;j<=1;j++)
                Edge(new V(x+j*span*.474f,2.3f,.072f),new V(x+j*span*.474f,2.811f,depth-.067f),.044f,oil,alloy);
        }
    }
}
