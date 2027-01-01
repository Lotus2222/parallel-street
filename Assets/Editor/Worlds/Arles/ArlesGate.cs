using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Arles {
        const int gateBlack=0x0c1741, gateLapis=0x204589, gateStone=0xdbac55,
                  gateLight=0xffdd74, gateRed=0xb95127, gateOak=0x632f29;
        static void GateBlock(V p,V n,float w,float h,float d,int color,int material){
            PlainBox(p,V.Cross(Y,n)*(w*.5f),Y*(h*.5f),n*(d*.5f),color,material);
        }

        static void GateWindow(V p,V n,int shutters,bool lit,bool balcony){
            V u=V.Cross(Y,n);
            void Part(float a,float b,float c,float w,float h,float d,int col,int tag){
                GateBlock(p+u*a+Y*b+n*c,n,w,h,d,col,tag);
            }
            Part(0,0,.038f,1.34f,1.98f,.121f,gateBlack,Ink);
            Part(0,.012f,.108f,1.048f,1.698f,.051f,lit?Pick(0xffb833,0xffdb58,0xffed89):Pick(0x13245e,0x112347,0x1b4281),lit?Glow:Pane);
            Part(0,0,.141f,.079f,1.84f,.06f,gateBlack,Wood);
            Part(0,.274f,.146f,1.154f,.074f,.057f,gateBlack,Wood);
            Part(0,-.944f,.112f,1.552f,.141f,.263f,gateStone,Trim);
            Part(0,1.027f,.064f,1.51f,.145f,.208f,0xffc761,Trim);
            for(int s=-1;s<=1;s+=2){
                Part(s*.568f,0,.124f,.089f,1.83f,.066f,0x623832,Wood);
                Part(s*.895f,0,.126f,.486f,1.878f,.108f,shutters,Shutter);
                Part(s*1.119f,0,.174f,.057f,1.866f,.089f,gateBlack,Ink);
                for(int k=0;k<9;k++)
                    Part(s*.895f,-.77f+k*.188f,.199f,.392f,.071f,.069f,Tone(shutters,k%2==0?1.34f:1.09f),Shutter);
            }
            if(!balcony)return;
            Part(0,-1.046f,.375f,1.984f,.149f,.811f,0xf7be5c,Trim);
            Part(0,-.169f,.745f,1.941f,.061f,.072f,gateBlack,Metal);
            Part(0,-.783f,.745f,1.914f,.046f,.058f,gateBlack,Metal);
            for(int i=-5;i<=5;i++)Part(i*.179f,-.591f,.745f,.028f,.866f,.03f,gateBlack,Metal);
            for(int s=-1;s<=1;s+=2){
                Part(s*.899f,-.169f,.414f,.059f,.061f,.69f,gateBlack,Metal);
                Part(s*.899f,-.56f,.382f,.041f,.854f,.038f,gateBlack,Metal);
                V a=p+u*(s*.77f)-Y*1.12f;
                Tube(a-Y*.482f+n*.018f,a+n*.58f,.056f,gateBlack,Metal,5);
            }
        }
        static void GateHome(V p,V n,float w,float h,int paintColor,int shutters,int seed){
            V u=V.Cross(Y,n);
            const float depth=4.78f;
            void Part(float x,float y,float z,float width,float height,float length,int c,int k){
                GateBlock(p+u*x+Y*y+n*z,n,width,height,length,c,k);
            }
            Part(0,h*.5f,-depth*.5f,w,h,depth,paintColor,Wall);
            Part(0,.268f,.063f,w,.536f,.172f,Tone(paintColor,.64f),Trim);
            Part(0,3.07f,.086f,w+.062f,.123f,.202f,Tone(paintColor,1.16f),Trim);
            Part(0,h-.143f,.085f,w+.174f,.21f,.262f,gateStone,Trim);
            Part(0,h-.039f,.165f,w+.203f,.106f,.323f,gateBlack,Ink);
            int nBays=w>6.5f?3:2,door=seed%nBays;
            for(int i=0;i<nBays;i++){
                float offset=((i+.5f)/nBays-.5f)*w;
                if(i==door){
                    Part(offset,1.285f,.126f,1.614f,2.57f,.265f,gateStone,Trim);
                    Part(offset,1.19f,.268f,1.315f,2.38f,.056f,gateBlack,Ink);
                    Part(offset,1.078f,.309f,1.136f,2.15f,.055f,gateOak,Door);
                    Part(offset,2.263f,.324f,1.142f,.218f,.052f,0xb39660,Wood);
                    for(int s=-1;s<=1;s+=2)for(int panel=0;panel<2;panel++)
                        Part(offset+.275f*s,.58f+panel,.341f,.453f,.833f,.05f,shutters,Wood);
                    Part(offset,.065f,.407f,1.67f,.13f,.49f,0xd69945,Trim);
                }else GateWindow(p+u*offset+Y*1.586f,n,shutters,(i+seed)%4==1,false);
                int stories=h>8?2:1;
                for(int level=0;level<stories;level++){
                    float y=3.13f+(h-3.13f)*(level+.5f)/stories;
                    GateWindow(p+u*offset+Y*y,n,shutters,(level*3+seed+i*2)%5==1,level==0&&i==door);
                }
            }
            V center=p+Y*(h+.063f)-n*(depth*.5f),side=u*(w*.5f+.141f);
            V cornice=n*(depth*.5f+.331f),peak=Y*(1.077f+seed%3*.175f);
            V a=center+cornice,b=center+peak,c=center-cornice;
            Quad(a-side,a+side,b+side,b-side,gateRed,Roof);
            Quad(b-side,b+side,c+side,c-side,0x593166,Roof);
            Face(c-side,a-side,b-side,paintColor,Wall);
            Face(a+side,c+side,b+side,paintColor,Wall);
            Tube(b-side,b+side,.113f,0xec7630,Roof,7,-1,true);
            int ribs=CeilToInt(w/.314f);
            for(int i=0;i<=ribs;i++){
                V q=side*(2f*i/ribs-1);
                Tube(a+q,b+q,.046f,i%2==0?0xe67530:0x803649,Roof,5);
            }
            float chimney=w*.254f*(seed%2==0?1:-1);
            Part(chimney,h+1.23f,-1.886f,.691f,2.36f,.59f,0xa75039,Wall);
            Part(chimney,h+2.396f,-1.886f,.851f,.182f,.771f,0x593046,Roof);
        }

        static void GateDistance(){
            // The last small roofs climb the flanks and leave the pass open.
            for(int i=-9;i<=9;i++){
                float x=(i<0?-1:1)*(19.7f+Abs(i)*5.29f),h=R(3.4f,6.5f);
                V p=new V(x,5,-52+R(-3,1));
                int color=Pick(0x142668,0x153179,0x0f2963,0x233f86);
                Block(p+Y*h*.5f,5.28f,h,5.36f,color,Far);
                V roof=p+Y*h+Z*2.689f;
                Face(roof-X*2.679f,roof+X*2.679f,roof+Y*R(1,2),0x101e52,Far);
                for(int j=-1;j<=1;j++){
                    for(int l=0;l<3;l++)if(R()<.22f){
                        V point=roof+Z*.038f+X*j*1.298f-Y*(1.012f+l*1.986f);
                        Block(point,.366f,.672f,.063f,Pick(0xf4b743,0xffdc78,0x6987be),Glow);
                    }
                }
                if(Abs(i)>1&&i%2==0)Cypress(p+Z*3.9f,14.08f,1.356f,false);
            }
        }
        // A series of connected bends, measured uphill from the end of the
        // shared lane. Keep every cross-section transverse to Z, including
        // the inner edges of the tightest turns, to avoid folded paving.
        static float BendX(float s){
            if(s<10)return SmoothStep(0,2.6f,s/10);
            if(s<24)return SmoothStep(2.6f,-3.85f,(s-10)/14);
            if(s<38)return SmoothStep(-3.85f,5.3f,(s-24)/14);
            if(s<52)return SmoothStep(5.3f,-2.17f,(s-38)/14);
            if(s<67)return SmoothStep(-2.17f,8.6f,(s-52)/15);
            return SmoothStep(8.6f,5.35f,(s-67)/15);
        }
        static float SlopeY(float s)=>1.008f+.08f*s+.00115f*s*s+4.43f*SmoothStep(0,1,(s-16)/52)-.0042f*Max(0,s-60)*Max(0,s-60);
        static float RoadWidth(float s)=>3.02f-1.08f*SmoothStep(0,1,s/22)-.86f*SmoothStep(0,1,(s-20)/49);
        static V LanePoint(float s,float x=0,float y=0)=>new V(BendX(s)+x,SlopeY(s)+y,-14-s);
        static V Shoulder(float s,int side,float outwards,float lift=0){
            float d=Max(0,outwards-.92f);
            float grass=SmoothStep(0,1,d/9f)*SmoothStep(0,1,(s-15)/19);
            float ridge=2.1f+1.6f*Sin(.29f*s+side)+.82f*Cos(.71f*d+.55f*s);
            float fold=SmoothStep(0,1,(s-40)/28)*SmoothStep(0,1,d/20);
            return LanePoint(s,side*(RoadWidth(s)+outwards),lift+grass*ridge+fold*(4+Sin(.43f*d)*2));
        }
        static void PassRoad(){
            Begin("AR Route des Alpilles");
            float[] strip={.31f,.67f,1.36f,2.33f,3.54f,5,7,9.5f,12.3f,16,20,26,33,46,68,124};
            for(int i=0;i<176;i++){
                float s=i*.5f,t=s+.5f;
                V Left(float u)=>LanePoint(u,-RoadWidth(u));
                V Right(float u)=>LanePoint(u,RoadWidth(u));
                Quad(Left(s),Right(s),Right(t),Left(t),0xa0aed2,Pave);
                for(int side=-1;side<=1;side+=2){
                    V P(float at,float run,float lift=0)=>Shoulder(at,side,run,lift);
                    Quad(P(s,0),P(t,0),P(t,.31f),P(s,.31f),0x777496,Pave);
                    for(int k=0;k<strip.Length-1;k++){
                        float a=strip[k],b=strip[k+1];
                        int c=k<3?0x244149:k<8?0x12343b:0x0d2533;
                        c=Tone(c,.81f+.16f*Sin(s*.62f+k*.28f)+.09f*Cos(s*.22f-k));
                        Quad(P(s,a),P(s,b),P(t,b),P(t,a),c,Art);
                    }
                    // Low dry stone parapets are interrupted by gardens and
                    // paths. Their capstones carry short strokes of moonlight.
                    float height=.104f+.041f*SmoothStep(0,1,s/10);
                    if(side>0&&s>12&&s<22||side<0&&s>4&&s<17||s>26&&s<47)
                        height+=.256f+.038f*Sin(s*1.2f);
                    float a0=.076f,a1=.31f;
                    V b0=P(s,a0,height),b1=P(t,a0,height),b2=P(t,a1,height),b3=P(s,a1,height);
                    int c0=i%4==0?0x525571:i%3==0?0x505b72:0x444f67;
                    int cap=i%7==0?0xcb9866:i%3==0?0x99a7ae:0x7f879b;
                    if(s>30){c0=Tone(c0,.66f);cap=Tone(cap,.74f);}
                    Quad(P(s,a0),P(t,a0),b1,b0,c0,Art);
                    Quad(P(t,a1),P(s,a1),b3,b2,0x22284c,Art);
                    Quad(b0,b1,b2,b3,cap,Art);
                    Quad(P(s,a1),P(s,a0),b0,b3,0x293755,Ink);
                    Quad(P(t,a0),P(t,a1),b2,b1,0x293755,Ink);
                }
            }
            Finish();
        }
        // The common Hill anchor ends the walk at z=-13.825. Set the
        // ironwork just behind that face. Art and Ink keep this one mesh
        // out of the kerb and encounter surveys.
        static void PassGrille(){
            Begin("AR Grille des Alpilles",0,SlopeY(0),-13.94f);
            const int iron=0x112239,blue=0x39566b,brass=0xba7843,gold=0xeab764;
            const float pier=3.2f,leaf=2.94f;
            // The two leaves dip in the middle, keeping the pass in view.
            float Rail(float x)=>1.088f+.247f*SmoothStep(0,1,(x-.25f)/2.65f);
            void Finial(V p,float scale){
                Tube(p,p+Y*(.064f*scale),.024f*scale,iron,Ink,7,.016f*scale);
                Tube(p+Y*(.035f*scale),p+Y*(.057f*scale),.033f*scale,brass,Art,8,.039f*scale,true);
                V waist=p+Y*(.099f*scale);
                Tube(p+Y*(.057f*scale),waist,.012f*scale,blue,Art,4,.044f*scale);
                Tube(waist,p+Y*(.188f*scale),.044f*scale,iron,Ink,4,.002f*scale);
                Face(waist+Z*(.047f*scale),waist-X*(.047f*scale),p+Y*(.188f*scale)+Z*.002f,gold,Art);
            }
            for(int side=-1;side<=1;side+=2){
                V u=X*side;
                V P(float x,float y,float z=0)=>u*x+Y*y+Z*z;
                // Courses of blue-grey stone, with a warm edge on the cornice.
                void Pier(float x,float size){
                    V foot=P(x,0,-.098f);
                    void Stone(float y,float w,float h,int c){
                        Block(foot+Y*y,w*size,h,w,c,Art,.012f);
                    }
                    Stone(.689f,.323f,1.48f,0x263450);
                    Stone(.1f,.418f,.264f,0x3c4964);
                    Stone(.263f,.386f,.064f,0x8c8291);
                    for(int i=0;i<5;i++)
                        Stone(.403f+i*.222f,.352f,.218f,i%2==0?0x59637d:0x646883);
                    Stone(1.427f,.394f,.066f,0x958383);
                    Stone(1.49f,.42f,.064f,0x313956);
                    Stone(1.543f,.415f,.046f,0xc59463);
                    V baseCap=foot+Y*1.563f;
                    Tube(baseCap,baseCap+Y*.094f,.177f,iron,Ink,8,.071f,true);
                    Oval(baseCap+Y*.162f,X*.092f,Y*.115f,Z*.092f,blue,Art,10,6);
                    Tube(baseCap+Y*.156f,baseCap+Y*.18f,.095f,brass,Art,10,.094f,true);
                    Oval(baseCap+Y*.275f,X*.03f,Y*.037f,Z*.03f,gold,Art);
                }
                Pier(pier,1);
                float end=side<0?4.89f:5.01f;
                Pier(end,.83f);
                // Stationary wings return to the last houses. The two
                // leaves share the same spacing and have a narrow centre seam.
                void Panel(float a,float b,int bays,bool wing){
                    float Height(float x)=>wing?1.335f:Rail(x);
                    float step=(b-a)/bays;
                    for(int i=0;i<=bays;i++){
                        float x=a+i*step,h=Height(x);
                        bool stile=i==0||i==bays;
                        V head=P(x,h);
                        Block(P(x,(h+.105f)*.5f),stile?.073f:.039f,h-.105f,stile?.076f:.043f,iron,Ink,.006f);
                        Block(P(x+.014f,(h+.18f)*.5f,stile?.039f:.022f),.009f,h-.2f,.004f,blue,Art);
                        Finial(head,stile?1.32f:.93f);
                        if(i==bays)break;
                        V next=P(x+step,Height(x+step));
                        Edge(head,next,.065f,iron,Ink,.079f);
                        Edge(head+P(0,.025f,.04f),next+P(0,.025f,.04f),.012f,brass,Art,.007f);
                        Edge(head-Y*.151f,next-Y*.151f,.033f,blue,Art,.041f);
                        // Forged loops below the handrail echo the lamplight.
                        V hub=(head+next)*.5f-Y*.08f;
                        for(int j=0;j<12;j++)
                            Tube(hub+XY(j*circle/12)*.057f,hub+XY((j+1)*circle/12)*.057f,
                                .009f,j<5?brass:blue,Art,5);
                    }
                    Block(P((a+b)*.5f,.176f),b-a,.078f,.066f,iron,Ink);
                    Block(P((a+b)*.5f,.215f,.029f),b-a,.012f,.012f,blue,Art);
                }
                Panel(.046f,leaf,12,false);
                Panel(pier+.195f,end-.17f,6,true);
                for(int i=0;i<2;i++){
                    float h=i==0?.238f:1.19f;
                    Block(P(2.864f,h,.035f),.429f,.075f,.037f,blue,Art,.008f);
                    Tube(P(2.993f,h-.079f,.045f),P(2.993f,h+.079f,.045f),.041f,brass,Art,8,-1,true);
                    for(int j=0;j<2;j++)Oval(P(2.714f+j*.131f,h,.057f),X*.016f,Y*.016f,Z*.012f,gold,Art);
                }
                // Mirrored scrolls grow from the latch and the outer stiles.
                for(int k=0;k<2;k++){
                    float dir=k==0?1:-1;
                    V stem=k==0?P(.046f,.78f,.046f):P(leaf,1.03f,.046f);
                    V last=stem;
                    for(int i=1;i<=26;i++){
                        float t=i/26f,angle=2.86f*PI*t;
                        float r=Lerp(.254f,.016f,t);
                        V point=stem+u*(dir*(.254f-Cos(angle)*r))-Y*(.183f+Sin(angle)*r-.183f*Exp(-t*24));
                        Tube(last,point,.016f,i<22?blue:brass,Art,6);
                        last=point;
                    }
                    Oval(last,X*.029f,Y*.029f,Z*.022f,gold,Art);
                }
                Block(P(.056f,.791f,.047f),.093f,.239f,.026f,blue,Art,.01f);
                Oval(P(.046f,.789f,.079f),X*.024f,Y*.024f,Z*.017f,gold,Art);
            }
            Block(Y*.789f+Z*.071f,.332f,.053f,.024f,brass,Art,.005f);
            Block(X*.115f+Y*.789f+Z*.076f,.035f,.105f,.052f,iron,Ink,.008f);
            Finish();
        }
        static void NorthGate(){
            PassRoad();
            PassGrille();
            for(int s=-1;s<=1;s+=2){
                Begin("AR Upper galleries "+s);
                V front=X*(-s);
                void HouseAt(float x,float z,V direction,float w,float height,int color,int shutter,int seed){
                    float y=SlopeY(-z-14)-.19f;
                    V foot=new V(x,y,z);
                    GateBlock(foot-direction*2.38f-Y*.882f,direction,w,1.77f,4.735f,0x243352,Art);
                    GateHome(foot,direction,w,height,color,shutter,seed);
                }
                float x0=s>0?6.22f:-5.81f;
                HouseAt(x0,-17.748f,front,6.527f,s>0?8.16f:5.62f,
                    s>0?0x4f79be:0xd99640,0x214484,s>0?1:4);
                for(int j=0;j<(s>0?3:2);j++)GateWindow(new V(x0+s*2.41f,2.652f+j*2.17f,-14.48f),Z,0x173d62,j==1,false);
                HouseAt(s>0?8.17f:-6.97f,-24.439f,front,6.762f,s>0?5.91f:8.08f,
                    s>0?0xe9a54c:0x4164ab,0x25695f,s>0?5:6);
                HouseAt(12.97f*s,-31.235f,front,6.715f,5.367f,0xc67142,0x1a4583,s>0?8:3);
                HouseAt(s>0?7.562f:-10.146f,s>0?-29.86f:-33.28f,Z,s>0?6.133f:6.695f,s>0?4.96f:8.05f,
                    s>0?0xe6a347:0x4369c2,0x1b5063,s>0?6:8);
                HouseAt(16.64f*s,-39.264f,Z,6.881f,6.548f,0x2856a7,gateLapis,3);
                CafeLamp(new V(3.642f*s,SlopeY(2.333f)+.008f,-16.333f),3.908f);
                CafeLamp(new V(3.461f*s,SlopeY(15.807f)+.012f,-29.807f),3.456f);
                Cypress(new V(s>0?5.85f:-5.07f,SlopeY(s>0?9:12)-.12f,s>0?-23.05f:-26.08f),s>0?7.93f:6.754f,.85f,true);
                Cypress(new V(s>0?5.71f:-4.82f,SlopeY(4.4f)-.11f,-18.4f),5.54f,.487f,false);
                Finish();
            }
            Begin("AR Hameau");
            GateDistance();
            Finish();
            // Details beyond the last row of houses have an isolated seed.
            // Changes here cannot rearrange the river bank across the street.
            var old=Random.state;
            try{
                Random.InitState(188805);
                Begin("AR Oliviers et cypres");
                for(int side=-1;side<=1;side+=2){
                    for(int j=0;j<24;j++){
                        float s=R(24,80),offset=R(2.2f,16.5f);
                        V foot=Shoulder(s,side,offset,-.32f);
                        // Preserve a gap to the saddle even at eye level.
                        if(Abs(foot.x)<s*.159f+1.3f)continue;
                        float tall=R(3.6f,7.3f);
                        Cypress(foot,tall,R(.48f,.93f),j<3);
                    }
                    for(int j=0;j<216;j++){
                        float s=R(.72f,72),u=R(.57f,5.96f);
                        V m=Shoulder(s,side,u,-.04f);
                        if(s<19&&u>1.41f||s<18&&Abs(s-15.81f)<1.12f)continue;
                        float growth=R(.104f,.373f);
                        int c=Pick(0x143c45,0x243747,0x172d45,0x15363a,0x214149);
                        Oval(m,X*.46f,Y*growth*.8f,Z*.49f,c,Art,7,4);
                        for(int k=0;k<12;k++){
                            V root=m+Rad(R(0,circle))*R(.08f,.47f);
                            V tip=root+Y*growth*R(.43f,1.61f)+Rad(R(0,circle))*.124f;
                            V edge=Rad(R(0,circle))*.048f;
                            Face(root-edge,tip,root+edge,Pick(0x315358,0x3b5d61,0x152e41,0x456a5b),Art);
                        }
                    }
                }
                Finish();
                Begin("AR Lacets");
                for(int j=0;j<8;j++){
                    float s=29+6.61f*j;
                    int side=j%2==0?-1:1;
                    V foot=Shoulder(s,side,1.08f,-.156f);
                    Cypress(foot,2.46f+.632f*Sin(j*2.33f),.391f,false);
                }
                Finish();
                DarkMountains();
            }finally{Random.state=old;}
        }
    }
}