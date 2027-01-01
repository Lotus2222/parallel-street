using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        const int pnIron=0x394044, pnChrome=0xbac0bc, pnJoint=0x262d31, pnWhite=0xf1eee1,
            pnShale=0x868887, pnCream=0xe2d9c1, pnBrick=0xac6551, pnRed=0xa12726, pnTeal=0x27555b;
        static void Town(){
            PnBank();
            PnHardware();
            PnSchool();
            PnFlats(-7.60f,5.35f,12.38f,3,0xc1b9a3,false);
            // Preserve the original Summer break door, plaque and bicycle coordinates.
            PnFlats(4.57f,4.034435f,11.56f,4,pnBrick,true);
            PnFlats(15.56f,5.92f,10.34f,2,0xd4c6ae,false);
            PnCourt();
            PnCart();
        }
        static void PnLoop(V p,V u,V v,float radius,int c,int seg=24){
            V a=p+u;
            for(int k=1;k<=seg;k++){
                float t=2*PI*k/seg;
                V b=p+u*Cos(t)+v*Sin(t);
                Tube(a,b,radius,c,Steel,5);
                a=b;
            }
        }
        static void PnCable(V a,V b,float sag,float radius,int c=pnJoint){
            V last=a;
            for(int k=1;k<=12;k++){
                float t=k/12f;
                V p=V.Lerp(a,b,t)-Y*(4*t*(1-t)*sag);
                Tube(last,p,radius,c,Steel,5);
                last=p;
            }
        }
        // Only continuous front-facing glass is sampled by WindowSurvey.
        static void PnWindow(float x,float y,float z,float w,float h,int split,int trim,bool lit=false,bool grille=false){
            V o=new V(x,y,z),u=X*(w*.5f),v=Y*(h*.5f);
            B(x,y,z-.046f,w+.105f,h+.107f,.085f,pnJoint,Steel);
            Quad(o-u-v,o+u-v,o+u+v,o-u+v,lit?0x3f4037:0x2b363d,3,Z);
            B(x,y+h*.5f,z+.022f,w+.083f,.063f,.092f,trim,Steel);
            B(x,y+h*.5f-.428f,z+.018f,w,.052f,.072f,trim,Steel);
            B(x,y-h*.5f,z+.032f,w+.083f,.078f,.097f,trim,Steel);
            for(int k=0;k<=split;k++){
                float at=x+w*((float)k/split-.5f);
                bool edge=k==0||k==split;
                B(at,y,z+.017f,edge?.065f:.044f,h,.071f,trim,Steel);
                if(!edge)B(at+.042f,y-.167f,z+.061f,.014f,.11f,.024f,pnChrome,Steel);
            }
            if(!grille)return;
            int count=CeilToInt(w/.138f);
            for(int j=0;j<=count;j++)B(x+w*((float)j/count-.5f),y,z+.212f,.016f,h+.092f,.021f,0x6e7466,Steel);
            for(int j=-1;j<=1;j++){
                float cy=y+j*(h*.5f+.034f);
                B(x,cy,z+.218f,w+.041f,.031f,.032f,pnIron,Steel);
                for(int s=-1;s<=1;s+=2)B(x+s*w*.5f,cy,z+.09f,.034f,.039f,.26f,pnIron,Steel);
            }
        }
        static void PnStairs(float x,float top,float w,float depth,int steps,float riser){
            for(int i=0;i<steps;i++){
                float d=depth*(1f-i/(float)steps);
                float hi=top-(steps-i-1)*riser;
                B(x,hi-.475f,d*.5f,w,.95f,d,0x888985,Mason);
                B(x,hi-.028f,d*.5f+.013f,w+.033f,.067f,d+.019f,0xb4b6b0,Mason);
                B(x,hi-.009f,d-.034f,w-.043f,.026f,.034f,pnShale,Steel);
            }
        }
        static void PnCart(){
            const int paintBody=0x4283a2,rail=0x285165,rubber=0x232727;
            Begin("PN Three wheeler",4.036f,G(15.23f)+.08f,15.23f);
            V D=new V(0,-.072f,1).normalized,U=new V(0,1,.072f).normalized;
            V A(float x,float y,float z)=>X*x+U*y+D*z;
            void Part(float x,float y,float z,float w,float h,float d,int c){
                PlainBox(A(x,y,z),X*(w*.5f),U*(h*.5f),D*(d*.5f),c,Steel);
            }
            for(int i=-1;i<=1;i++){
                V hub=A(i*.5f,.286f,i==0?-1.076f:.643f);
                PnLoop(hub,U*.224f,D*.224f,.062f,rubber,32);
                Tube(hub-X*.057f,hub+X*.057f,.179f,pnChrome,Steel,20,-1,true);
                for(int s=-1;s<=1;s+=2){
                    Tube(hub+X*.059f*s,hub+X*.072f*s,.131f,pnShale,Steel,16,-1,true);
                    Tube(hub+X*.074f*s,hub+X*.089f*s,.061f,pnIron,Steel,8,-1,true);
                    if(i==0)Edge(hub+X*.095f*s,A(s*.104f,1.034f,-.852f),.053f,pnChrome,Steel);
                }
            }
            Part(0,.337f,.268f,.736f,.184f,1.838f,pnIron);
            Part(0,.512f,-.283f,.723f,.252f,.453f,paintBody);
            Part(0,.699f,-.247f,.749f,.142f,.383f,rubber);
            Part(0,.906f,-.053f,.795f,.377f,.119f,rubber);
            Part(0,.595f,.683f,1.123f,.114f,1.397f,paintBody);
            for(int s=-1;s<=1;s+=2){
                Part(s*.544f,.812f,.681f,.064f,.376f,1.395f,paintBody);
                Part(s*.561f,1.012f,.681f,.067f,.057f,1.423f,rail);
                Part(0,.82f,.686f+.669f*s,1.078f,.386f,.056f,paintBody);
                Part(s*.472f,.566f,1.414f,.133f,.103f,.043f,pnRed);
                for(int n=0;n<5;n++)Part(s*.584f,.823f,.038f+.326f*n,.036f,.376f,.045f,rail);
                Tube(A(0,1.048f,-.84f),A(s*.373f,1.099f,-.724f),.027f,pnChrome,Steel,8);
                Tube(A(s*.259f,1.087f,-.756f),A(s*.411f,1.103f,-.709f),.033f,rubber,Steel,8,-1,true);
                Tube(A(s*.278f,1.08f,-.751f),A(s*.413f,1.292f,-.822f),.011f,pnChrome,Steel,6);
                Tube(A(s*.413f,1.292f,-.823f),A(s*.413f,1.292f,-.78f),.074f,pnIron,Steel,12,-1,true);
            }
            Tube(A(0,.921f,-.811f),A(0,.921f,-1.041f),.112f,paintBody,Steel,14,-1,true);
            Tube(A(0,.921f,-1.044f),A(0,.921f,-1.059f),.086f,pnChrome,Glass,14,-1,true);
            Finish();
        }
    }
}