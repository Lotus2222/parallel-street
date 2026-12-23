using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        const int zinc=201, ashlar=203, soot=0x202022, milk=0xece9db, pewter=0x777775;
        // All facades look out along local +Z. A reader sees local -X on the right.
        static void Imprint(int tile,V p,V right,V up,int tint=0xffffff){
            float u=512*(tile%4),v=tile<28?128*(tile/4):896+576*((tile-28)/4);
            float l=(u+3)/2048f,r=(u+509)/2048f,t=1-(v+3)/2048f,b=1-(v+(tile<28?125:573))/2048f;
            int i=pts.Count;
            right*=.5f;up*=.5f;
            Quad(p-right+up,p+right+up,p+right-up,p-right-up,tint,200);
            ids[i]=new Vector2(200+.75f*l,t);ids[i+1]=new Vector2(200+.75f*r,t);
            ids[i+2]=new Vector2(200+.75f*r,b);ids[i+3]=new Vector2(200+.75f*l,b);
        }
        static void SignParis(int tile,float x,float y,float z,float w,float h,int tint=0xffffff)=>
            Imprint(tile,At(x,y,z),V.left*w,V.up*h,tint);
        static void Thin(float x,float y,float z,float w,float h,float d,int c,int k=rail)=>
            PlainBox(At(x,y,z),V.right*(w*.5f),V.up*(h*.5f),V.forward*(d*.5f),c,k);
        static void ParisStreet(string id){
            Platform(id,0x958d7d,ashlar,court,0xb7b3a8,path,true);
            StartKerbs();
            // The party walls meet at irregular plot boundaries. No shared storey line along the slope.
            void Block(int s,float from,float to,float setback,int floors,int bays,int shop,int plaster,int frame,int pattern){
                Lot(id+" facade "+s+" "+from,s,(from+to)*.5f,setback);
                float width=to-from;
                Maison(s,width,floors,bays,shop,plaster,frame,pattern);
                Finish();
            }
            Block(-1,-16,-4,3.93f,3,5,14,0xc4b99f,0x362f29,2);
            Block(-1,-4,7.6f,4.32f,3,4,0,0xe4e0d7,0x272926,1);
            Block(-1,7.6f,15,3.69f,5,3,-1,0xbfb7ac,0x655e5b,3);
            Block(-1,15,25,3.81f,2,4,12,0xece9dc,0x424746,0);
            Block(-1,25,33.6f,4.18f,4,3,-1,0xbdb6ac,0x3b3330,1);
            Block(-1,33.6f,41.8f,4.05f,2,3,20,0xa8a497,0x3f4645,2);
            Block(-1,41.8f,47.6f,3.81f,3,2,-1,0xe6dcca,0x252629,3);
            Block(1,-16,-6,3.93f,4,4,-1,0xe5dfcf,0x463936,1);
            Block(1,-6,0,3.75f,2,2,18,0xaea49a,0x302d27,0);
            Block(1,0,9.8f,3.64f,4,4,-14,0xdcd6c7,0x28221e,2);
            Block(1,9.8f,19.6f,4.26f,1,3,6,0xc4beb1,0x292425,0);
            Block(1,19.6f,27.1f,3.76f,4,3,10,0xe6e1d8,0x333b3d,1);
            Block(1,27.1f,35.6f,4.02f,3,3,4,0xb8afa5,0x524c43,3);
            Block(1,35.6f,42.8f,3.76f,2,3,-1,0xd9d2be,0x383a3d,0);
            Block(1,42.8f,48.2f,3.95f,1,2,16,0xb6b4ae,0x323635,2);
            Begin(id+" upper gate",0,G(-16.4f),-16.4f);
            Maison(0,15,3,5,-1,0xc9c3b3,0x373735,1);
            Finish();
            Begin(id+" cafe terrace");
            TerraceParis();
            Finish();
            Begin(id+" iron parapet");
            Balustrade();
            Finish();
            EndKerbs();
            Quartier(id);
        }
        static void Maison(int side,float w,int floors,int bays,int shop,int col,int paintwork,int pattern){
            float eave=3.74f+floors*2.93f;
            bool dressed=pattern==1||pattern==3;
            B(0,eave*.5f-.34f,-3.5f,w,eave+.68f,7,col,dressed?ashlar:wall);
            B(0,.015f,.052f,w-.01f,1.14f,.119f,Tone(col,.62f),stone);
            B(0,3.51f,.081f,w,.204f,.23f,Tone(col,1.04f),stone);
            B(0,3.67f,.075f,w,.091f,.34f,Tone(col,.89f),stone);
            float pitch=w/bays;
            for(int j=0;j<floors;j++){
                bool gallery=dressed&&(j==1&&floors>=3||j==floors-1&&floors==5);
                float y=3.74f+j*2.93f;
                if(gallery){
                    float width=w-.55f;
                    B(0,y+.068f,.5f,width,.17f,1.06f,col,stone);
                    GardeCorps(0,y+.144f,.963f,width-.14f,1,j<=1);
                    for(int t=0;t<bays;t++){
                        float a=pitch*(t-(bays-1)*.5f);
                        for(int k=-1;k<=1;k+=2){
                            float b=a+.62f*k;
                            Edge(At(b,y-.41f,.12f),At(b,y,.85f),.144f,col,stone);
                        }
                    }
                }
                for(int t=0;t<bays;t++){
                    float x=pitch*(t-(bays-1)*.5f);
                    float h=gallery?2.33f:j==0?2.06f:j==floors-1?1.68f:1.91f;
                    int trimColor=pattern==2?0xe2dbcf:pattern==3?0x61594e:0x393630;
                    int kind=pattern==0?2:pattern==2?1:0;
                    Croisee(x,y+2.53f-h*.5f,Min(pitch*.462f,1.26f),h,trimColor,col,kind,j,gallery);
                }
            }
            RoofParis(w,eave,bays,pattern,true);
            float pipe=side==-1?w*.5f-.17f:-w*.5f+.17f;
            Tube(At(pipe,-.48f,.283f),At(pipe,eave+.03f,.283f),.064f,pewter,zinc,12);
            Tube(At(pipe,-.46f,.283f),At(pipe,1.39f,.283f),.082f,0x373533,rail,12);
            for(float y=.365f;y<eave;y+=1.61f){
                Tube(At(pipe,y,.283f),At(pipe,y+.061f,.283f),.091f,0x393737,rail,10,-1,true);
                B(pipe,y,.146f,.15f,.063f,.292f,0x43403b,rail);
            }
            if(shop==16)GarageParis(w,paintwork);
            else if(shop>=0)Commerce(side,w,shop,paintwork);
            else{
                float door=shop==-14?-1.75f:0;
                ParisDoor(door,G(door*side),paintwork);
                if(shop==-14){
                    float no=door-1.691f;
                    B(no,2.063f,.056f,.348f,.296f,.124f,soot,rail);
                    SignParis(3,no,2.063f,.122f,.334f,.282f);
                    B(door,3.213f,.289f,1.543f,.314f,.584f,soot,rail);
                    SignParis(2,door,3.213f,.585f,1.521f,.303f);
                    B(no,1.49f,.094f,.188f,.328f,.198f,0x735f40,brass);
                    for(int n=-1;n<=1;n++){
                        Tube(At(no+.05f,1.48f+n*.084f,.192f),At(no+.05f,1.48f+n*.084f,.224f),.022f,soot,rail,12,-1,true);
                        B(no-.024f,1.48f+n*.084f,.201f,.084f,.038f,.02f,milk,wall);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    float x=door+s*2.43f;
                    for(;Abs(x)<w*.5f-1.06f;x+=s*2.07f){
                        float y=1.794f+G(x*side);
                        Croisee(x,y,1.08f,1.564f,paintwork,col,0,4,true);
                        for(int i=-3;i<=3;i++)B(x+i*.159f,y,.286f,.022f,1.59f,.029f,soot,rail);
                        for(int i=-1;i<=1;i+=2)B(x,y+i*.53f,.289f,1.139f,.039f,.031f,soot,rail);
                    }
                }
                if(shop==-14){
                    B(2.93f,1.325f,.16f,1.12f,1.47f,.125f,paintwork,oak);
                    SignParis(29,2.93f,1.325f,.226f,1.04f,1.39f);
                }
            }
            if(shop==14||shop==12||shop==4||shop==20||side==0)
                Bec(At((w*.5f-.46f)*(side==-1?-1:1),3.89f,.102f));
        }
        static void Croisee(float x,float y,float w,float h,int c,int col,int shutter,int j,bool gallery){
            int glass=Pick(0x27282a,0x5a5752,0x2b2726,0x737065,0x282523);
            B(x,y,.056f,w+.22f,h+.188f,.117f,Tone(col,.72f),stone);
            Pane(x,y,.122f,w,h,2,3,c,glass,pane,.042f);
            B(x,y-h*.5f-.033f,.154f,w+.323f,.105f,.35f,Tone(col,1.03f),stone);
            B(x,y+h*.5f+.094f,.1f,w+.272f,.117f,.206f,col,stone);
            if(!gallery&&shutter>0){
                int shutterTint=Pick(0x777573,0xbfbdb5,0x524f4b,0x363637);
                bool shut=R()<.24f;
                for(int s=-1;s<=1;s+=2){
                    float mid=x+s*(shut?w*.25f:w*.703f);
                    float width=shut?w*.492f:w*.337f;
                    Thin(mid,y,.244f,width,h,.061f,shutterTint,oak);
                    for(int i=-1;i<=1;i++)Thin(mid,y+i*h*.46f,.282f,width,.065f,.029f,Tone(shutterTint,.77f),oak);
                    for(int t=-8;t<=8;t++)if(t!=0)Thin(mid,y+t*h*.051f,.281f,width-.068f,.026f,.012f,Tone(shutterTint,.55f),rail);
                }
            }
            if(!gallery&&(j==0||shutter==0&&j<3)){
                GardeCorps(x,y-h*.5f,.355f,w+.135f,shutter,j==0);
                if(j==0&&R()<.29f){
                    V p=At(x,y-h*.5f+.1f,.405f);
                    B(p.x,p.y,p.z,.71f,.188f,.226f,0x665449,stone);
                    for(int f=-1;f<=1;f++)Bush(p+At(f*.226f,.153f,0),At(.135f,.121f,.154f),0x424539,31,.193f);
                }
            }
        }
        static void GardeCorps(float x,float y,float z,float w,int variant,bool curls){
            float h=z>.65f?.971f:.665f;
            for(int s=-1;s<=1;s+=2){
                float u=x+s*w*.5f;
                Thin(u,y+h*.5f,z,.046f,h,.044f,soot);
                Thin(u,y+h,z*.5f,.046f,.052f,z,soot);
                Thin(u,y+.06f,z*.5f,.036f,.035f,z,soot);
                if(z>.6f)for(float d=.175f;d<z;d+=.144f)Thin(u,y+h*.5f,d,.024f,h,.023f,soot);
            }
            Thin(x,y+h,z,w+.084f,.054f,.061f,soot);
            Thin(x,y+.061f,z,w,.032f,.036f,soot);
            Thin(x,y+h-.118f,z,w,.022f,.026f,soot);
            int n=RoundToInt(w/(variant==1?.177f:.143f));
            for(int i=0;i<n;i++){
                float u=x-w*.5f+w*i/n;
                if(i>0)Thin(u,y+h*.5f,z,.019f,h,.019f,soot);
                if(curls){
                    V center=At(u+w*.5f/n,y+(variant!=1?h-.058f:h*.49f),z);
                    Loop(center,V.right*(w*.5f/n),V.up*(variant!=1?.055f:h*.388f),.009f,soot,10);
                }
            }
        }
        static void RoofParis(float w,float y,int bays,int pattern,bool close){
            // Two pitches, closed gables, individual zinc folds and lead flashing at the dormers.
            float a=w*.5f,depth=3.5f;
            float lift=pattern==0?1.19f:2.12f, knee=pattern==0?1.95f:.821f;
            int c=Pick(0x565656,0x747576,0x616264,0x848583);
            B(0,y-.087f,-depth,w,.217f,7.37f,0xc1bfb4,stone);
            Thin(0,y+.054f,-depth,w,.092f,7.55f,0x505152,zinc);
            for(int s=-1;s<=1;s+=2){
                V lo=At(0,y+.07f,-depth+3.73f*s);
                V hi=At(0,y+lift,-depth+(3.73f-knee)*s),ridge=At(0,y+lift+.695f,-depth);
                V u=V.right*a;
                Quad(lo-u,lo+u,hi+u,hi-u,c,zinc);
                Quad(hi-u,hi+u,ridge+u,ridge-u,Tone(c,1.07f),zinc);
                Thin(0,hi.y,hi.z,w,.083f,.103f,0x585859,zinc);
                if(close)for(float x=-a+.269f;x<a;x+=.577f){
                    V t=V.right*x;
                    Tube(lo+t,hi+t,.024f,Tone(c,1.32f),zinc,5);
                    Tube(hi+t,ridge+t,.022f,Tone(c,1.32f),zinc,5);
                }
                if(s>0&&pattern!=0){
                    for(int b=0;b<bays;b++){
                        float x=w*((b+.5f)/bays-.5f);
                        Thin(x,y+1.049f,-.314f,1.095f,1.63f,.965f,0x949596,zinc);
                        Thin(x,y+1.89f,-.384f,1.249f,.132f,1.42f,c,zinc);
                        Thin(x,y+1.017f,.18f,.881f,1.325f,.065f,0x383838,pane);
                        Thin(x,y+1.017f,.224f,.05f,1.334f,.04f,0xc9c7c2);
                        Thin(x,y+1.017f,.224f,.878f,.053f,.046f,0xaaa9a3);
                    }
                }
                V A=At(s*a,y+.04f,.23f),B0=At(s*a,y+.04f,-7.23f),T=At(s*a,ridge.y,-depth);
                V C=At(s*a,hi.y,.23f-knee),D=At(s*a,hi.y,-7.23f+knee);
                Quad(A,B0,D,C,0xaaa9a3,wall);Face(C,D,T,0xaaa9a3,wall);
            }
            Thin(0,y+lift+.689f,-depth,w,.129f,.196f,0x686864,zinc);
            if(close)Tube(At(-a,y+.04f,.29f),At(a,y+.04f,.29f),.091f,pewter,zinc,12,-1,true);
            int flues=close?2:1;
            for(int t=0;t<flues;t++){
                float x=(a-.487f)*(t==0?-1:1),z=-2.04f-2.74f*t;
                float cap=y+lift+R(1.2f,2.36f);
                Thin(x,(cap+y)*.5f,z,.63f,cap-y,1.76f,0xc3b8aa,wall);
                Thin(x,cap,z,.79f,.157f,1.91f,0x74706c,stone);
                for(int f=-1;f<=1;f++){
                    float top=cap+R(.41f,.84f),k=z+.517f*f;
                    Tube(At(x,cap,k),At(x,top,k),.155f,0x78594a,stone,8,.122f);
                    Tube(At(x,top-.051f,k),At(x,top+.041f,k),.152f,0x473b34,stone,8,-1,true);
                }
            }
        }
        static void ParisDoor(float x,float y,int c){
            B(x,y+1.361f,.162f,2.062f,2.94f,.22f,0x6f685e,stone);
            B(x,y+1.36f,.28f,1.84f,2.796f,.092f,c,oak);
            Pane(x,y+2.504f,.339f,1.68f,.398f,5,1,c,0x726c5c);
            for(int s=-1;s<=1;s+=2){
                float u=x+s*.421f;
                B(x+s*.972f,y+1.32f,.236f,.22f,3.03f,.47f,0xbab6ad,ashlar);
                B(x+s*.974f,y+2.716f,.259f,.298f,.215f,.545f,0xd9d3cc,stone);
                B(u,y+1.197f,.336f,.827f,2.15f,.085f,Tone(c,1.265f),oak);
                B(u,y+.359f,.38f,.682f,.337f,.056f,c,oak);
                B(u,y+1.439f,.387f,.624f,1.515f,.04f,c,oak);
                B(u,y+1.573f,.412f,.473f,1.012f,.041f,0x49443a,pane);
                for(int j=-1;j<=1;j++){
                    Thin(u+j*.169f,y+1.57f,.455f,.021f,1.03f,.024f,soot);
                    Loop(At(u+j*.169f,y+1.57f,.455f),V.right*.082f,V.up*.332f,.009f,soot,14);
                }
                B(x+s*.085f,y+1.071f,.404f,.084f,.35f,.044f,0x9e845b,brass);
                Tube(At(x+s*.085f,y+1.081f,.404f),At(x+s*.085f,y+1.081f,.519f),.046f,0xceb678,brass,14,-1,true);
                B(u,y+.122f,.399f,.796f,.112f,.029f,0x746346,brass);
            }
            B(x,y+2.846f,.249f,2.37f,.186f,.627f,0xd3cfc3,stone);
            B(x,y-.09f,.374f,2.18f,.28f,.839f,0x938f85,stone);
        }
        static void Bec(V p){
            Edge(p,p+V.forward*1.31f,.057f,soot);
            Edge(p+V.up*.423f,p+V.forward*1.112f,.042f,soot);
            B(p.x,p.y+.216f,p.z,.175f,.658f,.26f,soot,rail);
            V a=p+V.forward*1.29f;
            Tube(a,a-V.up*.19f,.069f,soot,rail,12);
            Tube(a-V.up*.18f,a-V.up*.36f,.122f,soot,rail,18,.39f,true);
            Loop(a-V.up*.36f,V.right*.387f,V.forward*.387f,.025f,soot,22);
            Pod(a-V.up*.405f,.14f,.129f,.14f,0xcac6b8,glow,16);
        }
    }
}
