using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    // Refitted tenements. Straps and junctions sit on the building's own
    // coordinate frame; the old shopfront remains visible under the new work.
    static void PortFrontage(int id,int s,float w,int fit,int trim){
        float x=id%2==0?-1.089f:1.089f;
        if(id==1||id==9){
            float reach=id==1?1.44f:1.78f;
            float span=w-3.39f;
            int frame=id==1?0x714034:0x475958;
            B(x,2.781f,reach+.052f,span+.24f,.291f,.074f,frame,alloy);
            for(int t=-1;t<=1;t+=2){
                B(x,2.781f+.132f*t,reach+.1f,span+.28f,.027f,.055f,0x977960,alloy);
                V a=new V(x+t*(span*.5f-.18f),2.932f,reach-.036f);
                Tube(a,a+new V(0,.672f,-reach+.034f),.019f,oil,alloy);
            }
            float dx=x+(id==1?.685f:-.64f);
            B(dx,2.72f,reach+.111f,2.55f,.546f,.09f,oil,alloy);
            PrintFace(new V(dx,2.72f,reach+.163f),V.forward,2.49f,.49f,id==1?0:4,true);
            // Small printed notices, a clock and a lacquer-backed menu inside the light.
            if(id==1){
                B(-1.006f,1.436f,.337f,.791f,1.034f,.092f,0x422e23,alloy);
                PrintFace(new V(-1.006f,1.436f,.391f),V.forward,.74f,.978f,3);
                V c=new V(2.712f,2.127f,.41f);
                Tube(c+V.up*.181f,c+V.up*.893f,.024f,oil,alloy);
                B(c.x,2.933f,c.z,.22f,.131f,.27f,oil,alloy);
                Tube(c,c+V.forward*.098f,.238f,oil,alloy,36,-1,true);
                c+=V.forward*.11f;
                Tube(c-V.forward*.023f,c,.208f,0xe2bb7a,curtain,36,-1,true);
                c+=V.forward*.009f;
                for(int i=0;i<12;i++){
                    V v=new V(Sin(i*PI/6),Cos(i*PI/6),0);
                    Edge(c+v*.156f,c+v*.19f,.011f,oil,alloy);
                }
                Edge(c,c+new V(-.096f,.062f,0),.018f,oil,alloy);
                Edge(c,c+new V(.137f,-.079f,0),.013f,oil,alloy);
            }
        }
        if(fit==3){
            PrintFace(new V(x+.62f,.907f,.343f),V.forward,.45f,.184f,7);
            for(int j=0;j<3;j++){
                float u=x+(j-1)*(w-3.39f)*.297f;
                V p=new V(u+.262f,1.33f-.072f*s*u,.336f);
                for(int n=0;n<3;n++){
                    V q=p+V.right*(.07f*n);
                    Tube(q,q+V.forward*.021f,.021f,n==0?0x98dda9:0x9c714b,n==0?crt:alloy,9,-1,true);
                }
            }
        }
        if(id==2||id==4||id==10||id==13){
            // Pigment on a steel notice frame, not a second emissive sign.
            V c=new V(x-.711f,1.564f,.191f);
            B(c.x,c.y,c.z,1.038f,1.33f,.103f,oil,alloy);
            PrintFace(c+V.forward*.059f,V.forward,.985f,1.281f,id==4||id==13?3:6);
        }
        // Trunking immediately below the first window heads and patched return pipes.
        float unit=w*.5f-.36f;
        for(int j=0;j<(id%3)+2;j++){
            float y=3.293f+.087f*j;
            V end=new V(unit,y,.36f);
            Tube(end-V.right*2*unit,end,.023f,j==1?trim:oil,alloy);
            for(int k=-2;k<=2;k++)
                B(.402f*k*unit,y,.324f,.052f,.078f,.152f,0x736e5a,alloy);
        }
        float edge=(w*.5f-.647f)*s;
        B(edge,3.387f,.421f,.432f,.459f,.293f,0x575a4d,alloy);
        B(edge,3.382f,.584f,.384f,.337f,.036f,0x374740,alloy);
        for(int j=0;j<3;j++)B(edge,3.393f+.064f*j,.613f,.301f,.017f,.032f,oil,alloy);
        Wire(new V(edge,3.238f,.48f),new V(edge-s*.42f,3.31f,.37f),.199f,.019f,oil);
        if(id%3==0){
            Tube(new V(edge,-.52f,.347f),new V(edge,3.32f,.347f),.061f,pipeRust,alloy,12);
            for(int j=0;j<3;j++)
                B(edge,.61f+j*.92f,.221f,.202f,.054f,.36f,trim,alloy);
        }
    }

    static void QuayNetwork(){
        Begin("Radio repair and service loop");
        V p=P(-2.32f,20.64f,4.51f);
        B(p.x,p.y,p.z,.884f,3.202f,.293f,oil,alloy);
        for(int i=-1;i<=1;i+=2){
            PrintFace(p+V.forward*(i*.153f),V.forward*i,.793f,3.074f,1,true);
            V a=p+V.up*(i*1.32f);
            Edge(a,a-V.right*1.633f,.096f,0x55584e,alloy);
            Edge(a-V.right*.567f,a+new V(-1.671f,.613f,0),.055f,pipeRust,alloy);
            B(a.x-1.504f,a.y+.223f,a.z,.12f,.836f,.205f,oil,alloy);
        }
        Wire(p+new V(-.32f,-1.57f,0),p+new V(-1.44f,-1.141f,0),.334f,.019f,oil);

        // Coax loops on ceramic insulators. Each drop runs between a pair of wall anchors.
        for(int n=0;n<3;n++){
            float z=new[]{8.74f,28.41f,44.83f}[n];
            V a=P(-2.85f,z,7.53f+n*.31f),b=P(2.911f,z+2.71f,6.69f+n*.464f);
            foreach(V q in new[]{a,b}){
                Vector3 arm=V.right*Sign(q.x);
                Edge(q-arm*.22f,q+arm*1.821f,.1f,oil,alloy);
                Edge(q+arm*.34f,q+arm*1.773f-V.up*.822f,.06f,oil,alloy);
                for(int t=0;t<4;t++){
                    V c=q+V.right*(t*.179f*Sign(q.x));
                    Tube(c,c+V.up*.18f,.04f,0x949c87,ceramic,8);
                    Tube(c+V.up*.103f,c+V.up*.144f,.065f,0x949c87,ceramic,8);
                }
            }
            for(int t=0;t<4;t++){
                V d=V.right*(t*.179f);
                Wire(a-d+V.up*.139f,b+d+V.up*.139f,1.41f+t*.193f,t==0?.029f:.014f,0x202321,30);
            }
            V loop=b+new V(.03f,-.33f,.02f);
            for(int j=0;j<3;j++)Loop(loop-V.forward*(j*.049f),V.right*.275f,V.up*.336f,.021f,oil,22);
        }
        Finish(false);
    }

    static void HarbourWindows(float width,float height,float front,float x,int type){
        // Mismatched external cages and water tanks silhouette the inhabited bank.
        float sign=x<0?1:-1, u=width*sign*.21f;
        for(int j=0;j<5;j++){
            float y=height-1.99f-j*2.84f;
            if(y< -5)break;
            float start=u+(j%2)*.57f;
            B(start,y-.81f,front-.776f,3.44f,.138f,.933f,0x455355,docks);
            for(int i=-3;i<=3;i++)
                B(start+i*.537f,y-.264f,front-1.18f,.047f,1.062f,.057f,0x80908a,docks);
            B(start,y+.213f,front-1.18f,3.31f,.07f,.08f,0x80908a,docks);
            if((j+type)%2==0){
                B(start+.37f,y-.331f,front-.878f,.926f,.673f,.543f,0xb4ab95,docks);
                B(start+.37f,y-.331f,front-1.166f,.754f,.451f,.032f,0x273d3c,docks);
            }
        }
        if(type%2==0){
            V top=new V(-u,height,front*.48f);
            Tube(top,top+V.up*3.19f,1.311f,0x616f68,docks,20,-1,true);
            for(int i=0;i<4;i++)Tube(top+V.up*(.46f+i*.833f),top+V.up*(.56f+i*.833f),1.395f,oil,docks,20);
            Edge(top+V.up*2.922f,top+new V(0,2.922f,front*.54f-.49f),.178f,pipeRust,alloy);
            B(top.x,height*.5f,front-.484f,.171f,height+6,.176f,pipeRust,alloy);
        }
    }

    static void WharfMarket(){
        // A canopy at water level, below and in front of the moving railway.
        for(int s=-1;s<=1;s+=2){
            float x=s<0?-16.8f:26.2f;
            B(x,-6.986f,89.178f,11.93f,2.41f,1.166f,0x415455,docks);
            for(int i=-3;i<=3;i++){
                float u=x+1.643f*i;
                B(u,-6.866f,88.561f,1.499f,1.718f,.095f,i==-1||i==2?0x527076:s>0?0x987551:0x69a090,i==-1||i==2?shutter:portLight);
                for(int j=0;j<4;j++)B(u,-6.369f+j*.088f,88.471f,1.585f,.044f,.062f,oil,docks);
                B(u,-7.529f,88.404f,1.597f,.123f,.421f,0x81765b,docks);
            }
            B(x,-5.614f,88.818f,12.56f,.268f,2.009f,0x3b4744,docks);
            if(s<0){
                B(x,-5.653f,87.751f,6.132f,1.237f,.139f,oil,docks);
                PrintFace(new V(x,-5.645f,87.668f),V.back,6.017f,1.108f,5,true);
            }
        }
    }

    static void RelayExchange(){
        // A tram-facing switching centre. The ad sits on a separate gantry
        // with daylight between the legs and the older roofs below.
        Begin("South Harbour relay",6,0,202,-9);
        B(0,29,1,25,83,20,0x415a61,docks);
        B(-8,40,-1,6.7f,78,21,0x6c7b78,docks);
        for(int j=0;j<22;j++){
            float y=2.71f+j*3.083f;
            B(3.29f,y,-9.22f,17.38f,1.94f,.52f,0x233441,docks);
            B(3.29f,y-1.025f,-9.43f,17.55f,.21f,.81f,0x758381,docks);
            for(int k=0;k<9;k++){
                float x=-4.12f+1.846f*k;
                if((j*73+k*7)%13<3||j%7==1)
                    B(x,y,-9.54f,1.58f,1.343f,.147f,k%3==0?0x7eabab:0x96b1a7,portLight);
                B(12.512f,y,-8.04f+2.06f*k,.183f,1.51f,1.63f,((k+j)%4==0)?0x70a094:0x283841,k%4==2?portLight:docks);
            }
        }
        B(-8,44,-11.66f,1.16f,64,.43f,0x779591,portLight);
        for(int t=-1;t<=1;t+=2){
            B(3+t*7.61f,68.411f,-6.46f,.506f,8.036f,4.48f,0x2e4244,docks);
            Edge(new V(3+t*7.61f,70,-6),new V(3+t*7.61f,80,-12),.485f,oil,docks);
            B(3+t*7.61f,74,-10.46f,.498f,11.76f,.598f,oil,docks);
        }
        B(3,76.08f,-12.13f,23.4f,6.64f,1.417f,0x222e35,docks);
        PrintFace(new V(3,76.08f,-12.892f),V.back,22.93f,6.124f,2,true);
        for(int k=0;k<3;k++){
            float x=-10+1.88f*k,h=8+(k==0?7:k==2?3:0);
            Tube(new V(x,78,1),new V(x,78+h,1),.292f,0x4a5555,docks,9,.114f);
            B(x,78+h,1,.471f,.54f,.47f,0xfd5532,marker);
        }
        Finish(false);
    }
}
