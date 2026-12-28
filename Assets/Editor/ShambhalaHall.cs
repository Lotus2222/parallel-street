using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Shambhala {
            static void Ovoid(V p,V size,int c,int k,int n=16,int rows=8){
                int first=pts.Count;
                for(int r=0;r<=rows;r++){
                    float b=PI*(r/(float)rows-.5f);
                    for(int j=0;j<n;j++){
                        V u=Polar(j*tau/n)*Cos(b)+Y*Sin(b);
                        Pt(p+V.Scale(size,u),new V(u.x/size.x,u.y/size.y,u.z/size.z).normalized,c,k);
                        if(r==0)continue;
                        int a=first+r*n+j,e=first+r*n+(j+1)%n;
                        Joint(a-n,a,e,e-n);
                    }
                }
            }
            static void Pendant(V p,float s){
                V A(float h)=>p-Y*(s*h);
                Tube(p,A(.33f),.011f*s,0x48331e,copper,7);
                Tube(A(.31f),A(.46f),.056f*s,gold,brass,16,.134f*s,true);
                Tube(A(.46f),A(.559f),.134f*s,0xe3a536,brass,18,.196f*s,true);
                Tube(A(.56f),A(.604f),.205f*s,gold,brass,20,-1,true);
                Tube(A(.599f),A(.781f),.019f*s,oak,copper,7);
                Ovoid(A(.711f),At(.05f,.064f,.05f)*s,0xca7f26,brass,10,5);
                Quad(A(.78f),A(.9f)-X*.089f*s,A(1.04f),A(.9f)+X*.089f*s,0xcc6827,copper,Z);
            }
            static void Dharma(V p,float r){
                Loop(p,X*r,Y*r,.073f*r,0xffbd39,32);
                Loop(p,X*r*.891f,Y*r*.891f,.035f*r,0xa35a1e,32);
                Tube(p-Z*.08f*r,p+Z*.091f*r,r*.237f,gold,brass,24,-1,true);
                Tube(p+Z*.094f*r,p+Z*.119f*r,r*.151f,turquoise,painted,16,-1,true);
                for(int j=0;j<8;j++){
                    V v=X*Cos(PI*j/4)+Y*Sin(PI*j/4);
                    Tube(p,p+v*r*.92f,r*.048f,gold,brass,8,r*.067f);
                    Tube(p+v*r*.394f,p+v*r*.558f,r*.092f,gold,brass,9,.049f*r,true);
                    Tube(p+v*r,p+v*1.19f*r,r*.078f,gold,brass,9,.009f,true);
                }
            }
            static void Drum(V p,float r,float h){
                V Q(float f)=>p+Y*f*h;
                Tube(Q(-.86f),Q(.86f),r*.095f,0x473123,copper,10);
                Tube(Q(-.49f),Q(.49f),r,0xc87a36,copper,36,-1,true);
                foreach(float u in new[]{-.497f,-.447f,-.305f,.305f,.447f,.497f}){
                    Tube(Q(u-.014f),Q(u+.014f),r*1.043f,gold,brass,36,-1,true);
                }
                Tube(Q(.511f),Q(.623f),.94f*r,0xb56b2a,copper,32,r*.291f,true);
                for(int j=0;j<12;j++){
                    V d=Polar(j*PI/6),t=V.Cross(Y,d);
                    for(int side=-1;side<=1;side+=2)
                        Tube(Q(.376f*side)+d*r*.994f,Q(.376f*side)+d*r*1.055f,r*.061f,gold,brass,8,r*.041f,true);
                    Panel(p+d*r*1.014f,t*r*.255f,Y*r*.427f,11);
                }
            }
            static void PrayerGallery(){
                Lot("Shambhala - copper wheels",1,12.55f,4.127f);
                for(int j=0;j<2;j++)Block(At(0,.177f+j*2.16f,.01f),7.521f,.377f,1.253f,madder,painted,.02f);
                Block(At(0,1.17f,-.483f),7.451f,1.834f,.12f,0x40201c,bark);
                for(int j=-4;j<=4;j++){
                    V a=At(j*.799f,1.254f,.157f);
                    Drum(a,.326f,1.092f);
                    Panel(a+Y*1.11f+Z*.489f,X*.11f,Y*.112f,10);
                }
                for(int j=-1;j<=1;j+=2){
                    V p=At(j*3.619f,0,.425f);
                    Block(p+Y*1.363f,.152f,2.741f,.233f,cinnabar);
                    for(int i=0;i<4;i++)Block(p+Y*(2.009f+i*.06f),.225f+.078f*i,.082f,.27f+.12f*i,i==1?turquoise:gold);
                }
                Block(At(0,2.578f,0),7.791f,.158f,1.482f,0x513328,bark);
                Block(At(0,2.702f,0),8.132f,.115f,1.764f,0xc48739,copper);
                for(int j=-19;j<=19;j++)Block(At(j*.197f,2.57f,.711f),.136f,.13f,.23f,j%2==0?turquoise:milk);
                Finish();
            }
            static void GoldRoof(V p,float w,float d,float h,bool small=false){
                int count=small?10:22;
                for(int j=0;j<4;j++){
                    V u=Polar(-j*PI/2),v=V.Cross(u,Y);
                    float a=j%2==0?w:d,b=j%2==0?d:w;
                    V Pos(float t,float f)=>p+u*(a*t*(1-.62f*f))+v*(b*(1-.62f*f))+Y*h*(.33f*Pow(Abs(t),4)*(1-.8f*f)+f*(.49f+.51f*f));
                    for(int i=0;i<count;i++){
                        float t=i*2f/count-1,g=(i+1)*2f/count-1;
                        for(int k=0;k<4;k++){
                            float f=k/4f,e=f+.25f;
                            Quad(Pos(t,f),Pos(g,f),Pos(g,e),Pos(t,e),0xf3b23b,roof);
                            if(!small)Tube(Pos(t,f),Pos(t,e),.027f,0xffd174,brass,6);
                        }
                        Edge(Pos(t,0),Pos(g,0),h*.122f,0xb36517,brass);
                        Edge(Pos(t,0)-Y*h*.113f,Pos(g,0)-Y*h*.113f,h*.127f,madder,painted);
                    }
                    V corner=Pos(-1,0);
                    Tube(corner,corner+Y*.432f*h,.11f*h,gold,brass,10,h*.017f,true);
                    if(!small)Pendant(corner-Y*.124f*h,.677f);
                }
                Block(p+Y*h,w*.79f,h*.143f,d*.79f,gold,brass);
                for(int i=0;i<4;i++)Tube(p+Y*h*(1+i*.187f),p+Y*h*(1.14f+i*.187f),h*(.43f-i*.087f),gold,brass,12,h*(.26f-i*.063f),true);
                Tube(p+Y*h*1.614f,p+Y*h*2.16f,h*.099f,gold,brass,9,.007f);
            }
            static void Assembly(){
                Lot("Shambhala - assembly hall",1,23.6f,5.16f);
                Block(At(0,.087f,-2.68f),11.42f,1.12f,6.82f,0xa49a84,masonry);
                Block(At(0,.638f,-2.64f),11.47f,.129f,6.96f,0x613823,bark);
                for(int j=0;j<5;j++)Block(At(0,.08f+j*.139f,2.128f-j*.302f),5.046f-.092f*j,.147f,.4f,0xb4a188,masonry,.019f);
                Block(At(0,2.572f,-4.82f),11.081f,4.237f,.35f,0x551b22,painted);
                for(int s=-1;s<=1;s+=2){
                    Block(At(s*4.135f,2.582f,-2.222f),3.016f,4.02f,4.843f,cinnabar,painted);
                    Window(At(s*4.12f,2.27f,.237f),1.674f,turquoise);
                    for(int i=0;i<2;i++){
                        V p=At(s*(2.596f+2.66f*i),.641f,1.431f);
                        Block(p- Y*.339f,.718f,.686f,.727f,0x94745a,masonry,.043f);
                        Tube(p,p+Y*3.63f,.183f,cinnabar,painted,20);
                        for(float y=.061f;y<.51f;y+=.124f)Tube(p+Y*y,p+Y*(y+.138f),.334f-y*.281f,y>.32f?gold:0x948370,y>.32f?brass:masonry,16,-1,true);
                        for(int j=0;j<5;j++)Block(p+Y*(3.098f+j*.119f),.445f+j*.232f,.129f,.569f+j*.145f,j%2==0?turquoise:j==3?saffron:madder);
                        for(int j=0;j<3;j++)Tube(p+Y*(.567f+j*1.201f),p+Y*(.648f+j*1.201f),.195f,gold,brass,18);
                    }
                    Block(At(4.05f*s,.296f,1.194f),2.255f,.743f,1.18f,0x8e7255,masonry);
                    Drum(At(4.05f*s,1.727f,1.23f),.572f,1.377f);
                    Panel(At(2.586f*s,2.47f,-2.202f),Z*s*1.536f,Y*1.605f,9);
                    Panel(At(s*1.944f,2.476f,-3.756f),X*.704f,Y*1.663f,9);
                    for(int j=0;j<2;j++)Block(At(s*2.555f,.844f+j*3.251f,-2.202f),.108f,.094f,3.246f,gold,brass);
                    for(int j=0;j<9;j++){
                        int col=j%3==0?gold:j%3==1?turquoise:madder;
                        V a=At(2.18f*s,4.21f-j*.289f,.248f);
                        Block(a,.278f,.306f,.117f,col,cloth);
                        Block(a-Y*.119f,.297f,.041f,.135f,saffron);
                        if(j%2==0)Panel(a+Z*.063f,X*.107f,Y*.117f,10);
                    }
                    for(int j=-3;j<=3;j++)Tube(At(s*2.18f+j*.036f,1.768f,.243f),At(s*2.18f+j*.036f,1.527f+.028f*Abs(j),.242f),.017f,gold,brass,6);
                }
                Block(At(0,4.523f,-1.731f),11.362f,.396f,7.697f,wine,bark);
                Block(At(0,4.319f,1.921f),11.642f,.463f,.411f,blue);
                for(int i=0;i<24;i++)Panel(At((i-11.5f)*.478f,4.319f,2.138f),X*.202f,Y*.206f,i%8);
                Block(At(0,4.646f,-1.704f),11.857f,.176f,8.468f,saffron);
                Trim(At(0,4.908f,-1.704f),11.88f,8.523f);
                Block(At(0,5.89f,-1.842f),7.951f,1.717f,5.452f,madder,painted);
                GoldRoof(At(0,6.71f,-1.841f),4.806f,3.576f,1.59f);
                Dharma(At(0,5.861f,1.893f),.692f);
                Pendant(At(-1.801f,4.077f,1.784f),.95f);
                Pendant(At(1.801f,4.077f,1.784f),.95f);
                Altar();
                Finish();
            }
            static void Altar(){
                Seated(At(0,1.641f,-1.586f));
                Block(At(0,.916f,-.042f),3.739f,.482f,.989f,0x71221d,painted);
                Block(At(0,1.19f,-.051f),3.909f,.106f,1.006f,0xcf7f2e,brass);
                for(int i=-5;i<=5;i++)Panel(At(i*.317f,.932f,.46f),X*.152f,Y*.148f,i%2==0?10:5);
                for(int j=0;j<4;j++)for(int i=0;i<27;i++){
                    if(i==0&&j>0)Block(At(0,1.231f+.022f*j,.314f-j*.213f),3.714f,.044f*j+.041f,.209f,0x7b4226,bark);
                    V b=At((i-13)*.134f,1.245f+.044f*j,.314f-j*.213f);
                    Tube(b,b+Y*.085f,.035f,0xe5a445,brass,8,.027f);
                    Tube(b+Y*.083f,b+Y*.131f,.027f,gold,brass,12,.062f,true);
                    Tube(b+Y*.129f,b+Y*.144f,.006f,0x3d1b11,burnt,5);
                    int start=pts.Count;
                    float height=.057f+.009f*Sin(i*3.17f+j*6.43f);
                    Skin(7,5,(u,v)=>b+Y*(.14f+height*v)+Polar(u*tau)*(.015f*Pow(1-v,.633f)*(.21f+Sin(PI*Pow(v,.618f)))),0xffe49a,flame);
                    for(int t=start;t<pts.Count;t++)ids[t]=new Vector2(flame,Clamp01((pts[t].y-b.y-.14f)/height));
                }
                Block(At(0,.779f,-1.568f),2.376f,.254f,1.673f,0x632019,bark,.021f);
                for(int s=-1;s<=1;s+=2){
                    V a=At(1.504f*s,.695f,-1.481f);
                    Tube(a,a+Y*.139f,.187f,agedGold,bronze,18,.106f,true);
                    Tube(a+Y*.123f,a+Y*.584f,.069f,leafGold,brass,18,.053f);
                    Tube(a+Y*.552f,a+Y*.711f,.082f,0xc58e52,bronze,22,.228f,true);
                    for(int j=-1;j<=1;j++){
                        V v=a+Y*.711f+X*j*.039f,t=v+Y*(.297f-j*.039f)+X*.083f*j;
                        Tube(v,t,.005f,0x772917,burnt,5);
                        Tube(t,t+Y*.011f,.006f,0xe85c16,flame,6);
                    }
                }
            }
        }
    }
}
