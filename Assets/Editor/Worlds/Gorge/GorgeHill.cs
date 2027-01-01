using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            // Looking up the hill, +X is on the left of the frame. Keep all
            // three meshes in world coordinates for the painted demolition mark.
            static void StairCourt(){
                var saved=Random.state;
                Random.InitState(20686);
                Begin("Gorge - uphill stair");
                WornTreads();
                UpperPassage();
                Finish();
                Begin("Gorge - arched house");
                CourtGate();
                CourtSash();
                Finish();
                Begin("Gorge - timber court");
                UnderEaves();
                CourtBelongings();
                CourtBranches();
                Finish();
                Random.state=saved;
            }

            // Each tread consists of two or three stones; the worn centre falls
            // away very slightly. The lip returns at a different angle on each.
            static void StepBlock(float x0,float x1,float y,float z,float run,int tint){
                V prev=V.zero,bevel=V.zero,back=V.zero;
                float lean=R(-.021f,.021f);
                for(int i=0;i<=4;i++){
                    float t=i*.25f, x=Lerp(x0,x1,t);
                    float wear=.026f*Exp(-2.2f*Pow(x-1.634f,2));
                    V a=new V(x,y-wear+R(-.008f,.007f),z+lean*(t-.5f)+R(-.009f,.01f));
                    V b=a-Y*R(.018f,.045f)+Z*R(.014f,.036f);
                    V c=new V(x,y+.005f,z-run-.024f);
                    if(i>0){
                        Quad(prev,a,c,back,tint,step);
                        Quad(bevel,b,a,prev,Tone(tint,1.04f),step);
                        Quad(bevel-Y*.275f,b-Y*.275f,b,bevel,Tone(tint,.81f),step);
                    }
                    if(i==0||i==4){
                        Quad(b-Y*.275f,b,c,c-Y*.285f,0x665e4c,rough);
                        Face(b,a,c,tint,step);
                    }
                    prev=a;bevel=b;back=c;
                }
            }

            static void WornTreads(){
                float z=-14.04f,y=1.012f;
                for(int i=0;i<32;i++){
                    bool landing=i==13||i==25;
                    float run=landing?.946f:R(.286f,.362f);
                    y+=landing?.149f:R(.155f,.187f);
                    float bend=Clamp01((i-13)*.15f),slope=Clamp01(i*.09f);
                    float a=-.157f+.4f*slope+.56f*bend,b=3.335f-.252f*slope+.85f*bend;
                    float seam=Lerp(a,b,R(.32f,.62f));
                    int tint=Tone(0x9a8d72,R(.87f,1.035f));
                    if(i%3==1){
                        StepBlock(a,seam-.381f,y,z,run,tint);
                        StepBlock(seam-.372f,seam+.476f,y+.005f,z,run,Tone(tint,.9f));
                        seam+=.486f;
                    }else StepBlock(a,seam-.003f,y,z,run,tint);
                    StepBlock(seam+.005f,b,y+R(-.01f,.01f),z,run,Tone(tint,.94f));
                    Slab(new V((a+b)*.5f,y-1.124f,z-run*.5f-.061f),b-a,2.11f,run+.057f,0x5f594b,rough);
                    if(i<23){
                        V rim=new V(b-.14f,y+.115f,z-run*.5f);
                        Slab(rim-Y*.281f,.238f,.543f,run+.013f,0x7a6f5b,1041);
                        if(i%3==1)SideWeeds(rim-X*.175f-Y*.125f,R(.167f,.37f),R(.067f,.234f));
                        if(i>=4&&i%3==2)
                            SideWeeds(new V(Max(.354f,a+.053f),y-.023f,z-.191f),.264f,.195f);
                    }
                    if(i==1){
                        V basket=new V(.272f,y-.004f,z-.223f);
                        Hamper(basket,.306f,true);
                        Wash(basket+Y*.474f+Z*.178f,X,.423f,.247f,0xb34951,false);
                        Wash(basket+Y*.441f+Z*.298f,X,.235f,.253f,0xad7e60,false);
                    }
                    if(i==8||i==13||i==20)
                        Jar(new V(b-.522f,y-.004f,z-.22f),i==8?.126f:.177f,0x774837,true);
                    for(int j=0;j<3;j++){
                        V p=new V((j==1?b-.317f:a+.14f)+R(-.079f,.079f),y+.013f,z-run*R(.34f,.84f));
                        V leafAxis=Rad(R(0,tau))*R(.029f,.073f),w=V.Cross(leafAxis,Y)*.33f;
                        Quad(p-leafAxis,p+w,p+leafAxis+Y*.006f,p-w,Pick(0x816139,0x584738,0x60552f),fleck,Y);
                    }
                    z-=run;
                }
                // A final glimpse of a doorway round the bend.
                Slab(new V(2.526f,y-.767f,z-.52f),5.128f,1.53f,1.41f,old,step);
                Slab(new V(1.34f,y+.71f,z-2.514f),12.04f,8.52f,3.021f,0x98876a,1048);
                Slab(new V(3.481f,y+1.133f,z-.94f),1.391f,2.26f,.186f,0x28221a,1045);
                Slab(new V(3.523f,y+2.36f,z-.609f),2.24f,.14f,1.169f,0x6f5844,wood);
            }

            static void UpperPassage(){
                Slab(new V(-2.973f,4.88f,-23.608f),7.589f,9.12f,6.92f,0xa49579,limeCoat);
                Slab(new V(-.894f,6.133f,-20.048f),1.385f,1.294f,.254f,0x453d2c,wood);
                PaneFrame(new V(-.894f,6.133f,-19.912f),1.327f,1.239f,0x766958,3,true);
                Poster(new V(.463f,4.832f,-20.128f),-X*.516f,Y*.645f,4);
                Slab(new V(.622f,4.987f,-20.115f),.045f,2.047f,.049f,0x5f5845,wood);
                Slab(new V(6.631f,4.123f,-23.688f),5.742f,10.172f,9.618f,0x7e7057,1048);
                for(int i=0;i<7;i++){
                    V p=new V(3.652f,5.637f,-20.41f-.77f*i);
                    Slab(p,.245f,2.918f,.173f,0x513c2a,wood);
                    Slab(p+Y*1.395f,.544f,.142f,.798f,0x5e513d,wood);
                }
                Tube(new V(3.578f,4.33f,-20.153f),new V(3.55f,6.642f,-25.177f),.044f,pipe,steel,10);
                CourtRoof(new V(3.065f,7.644f,-22.831f),Z,X,7.62f,2.374f);
                Tube(new V(.937f,4.355f,-20.57f),new V(.937f,8.983f,-20.57f),.044f,0x777058,paint,10);
                for(int i=0;i<3;i++)Wire(new V(.927f,6.685f+i*.219f,-20.574f),new V(3.665f,7.286f,-23.516f-.52f*i),.279f,.011f);
                Spray(new V(.743f,8.133f,-20.01f),X*1.911f,Y*1.322f,1,0xd9ce9b);
                Slab(new V(-2.473f,9.54f,-23.555f),7.577f,.167f,7.562f,0x665f4e,rough);
                Spray(new V(.168f,9.617f,-19.737f),X*1.867f,Y*2.163f,1,0xcac8a2);
            }

            // Continuous opening with a recessed intrados. The stone ring
            // has tapered ends and alternating setbacks, not boxes at tangents.
            static void CourtGate(){
                const float r=.917f, bottom=1.117f;
                V c=new V(-1.91f,2.518f,-14.9f);
                Slab(new V(-1.914f,.672f,-17.465f),4.378f,.902f,5.21f,0x6a624b,1041);
                Slab(new V(-1.911f,1.086f,-14.686f),2.372f,.169f,.587f,0xa29374,step,.025f);
                for(int side=-1;side<=1;side+=2){
                    Slab(c+X*side*1.5535f-Y*.012f-Z*.324f,1.273f,2.86f,.648f,0x907e61,1041);
                    Slab(c+X*side*2.024f+Y*.056f-Z*2.931f,.299f,2.739f,4.752f,0x786c53,1041);
                    Slab(c+X*side*2.072f+Y*1.477f-Z*2.537f,.263f,.174f,5.078f,0x635a46,rough);
                    for(int i=0;i<5;i++){
                        float w=R(.19f,.265f);
                        Slab(c+X*side*(r+w*.5f)-Y*(.142f+.284f*i)-Z*.244f,w,.277f,.581f,
                            Tone(0x8a8069,R(.83f,1.09f)),step,.011f);
                    }
                }
                Slab(c+Y*.706f-Z*4.616f,4.13f,4.492f,.328f,0x151513,1045);
                Slab(c+Y*1.478f-Z*2.537f,3.889f,.176f,5.183f,0x635a46,rough);
                for(int i=0;i<19;i++){
                    V Arc(float j)=>X*Cos(j*PI/19)+Y*Sin(j*PI/19);
                    V l=Arc(i)*r,m=Arc(i+1)*r;
                    V a=c+l,b=c+m,d=Z*.648f;
                    V topA=c+X*l.x+Y*1.423f,topB=c+X*m.x+Y*1.423f;
                    Quad(a,b,topB,topA,0x827458,1041,Z);
                    Quad(a-d,b-d,b,a,0x554c3b,rough);
                    Quad(a-d,b-d,topB-d,topA-d,0x514738,rough);
                    V u=Arc(i+.033f),v=Arc(i+.967f);
                    float h=r+(i==9?.305f:R(.219f,.264f));
                    V f=c+Z*R(.061f,.094f);
                    V[] stones={f+u*(r-.021f),f+u*h,f+v*h,f+v*(r-.021f)};
                    int color=Tone(0x92866d,R(.76f,1.06f));
                    Quad(stones[0],stones[1],stones[2],stones[3],color,step);
                    for(int j=0;j<4;j++){
                        V s=stones[j],t=stones[(j+1)%4];
                        Quad(s,t,t-Z*.178f,s-Z*.178f,Tone(color,.76f),step);
                    }
                }
                // One leaf remains close to its stop, the opposite opens into
                // the unlit stairwell. Sawtooth plank heights follow the arch.
                for(int side=-1;side<=1;side+=2){
                    float angle=side==1?.126f:1.05f;
                    V start=c+X*(r*side)-Z*.384f-Y*(c.y-bottom);
                    V u=-X*side*Cos(angle)-Z*Sin(angle),n=new V(-side*Sin(angle),0,Cos(angle));
                    for(int i=0;i<7;i++){
                        float dist=(i+.5f)*.13f;
                        float h=1.398f+Sqrt(r*r-Pow(r-dist,2));
                        V p=start+u*dist;
                        PlainBox(p+Y*(h*.5f),u*.063f,Y*(h*.5f),n*.039f,Tone(0x6b4d31,R(.78f,1.13f)),wood);
                        for(int j=0;j<3;j++){
                            V q=p+Y*(.25f+.66f*j)+n*.044f;
                            Tube(q,q+n*.012f,.011f,pipe,steel,6,-1,true);
                        }
                    }
                    for(int j=0;j<3;j++)PlainBox(start+u*.455f+Y*(.247f+j*.658f)-n*.059f,u*.462f,Y*.064f,n*.045f,frame,wood);
                    V lockPt=start+u*.818f+Y*1.038f+n*.051f;
                    PlainBox(lockPt,u*.062f,Y*.134f,n*.023f,0x453e30,steel);
                    Ring(lockPt+n*.053f-Y*.064f,u*.058f,Y*.076f,.009f,old,steel,14);
                    Tube(lockPt,lockPt+n*.069f,.017f,pipe,steel,9,-1,true);
                }
                Chai(new V(-.335f,2.481f,-14.856f),.47f);
                Poster(new V(-3.381f,2.945f,-14.883f),-X*.591f+Y*.057f,Y*.738f+X*.071f,2);
                Poster(new V(-3.933f,2.841f,-14.881f),-X*.451f-Y*.034f,Y*.57f-X*.042f,3);
                for(int i=0;i<13;i++){
                    float t=R(0,PI);
                    V p=c+(X*Cos(t)+Y*Sin(t))*R(1.217f,1.381f);
                    SideWeeds(p+Z*.012f,R(.087f,.216f),R(.061f,.183f));
                }
            }
            static void CourtRoof(V p,V along,V inward,float length,float d){
                V rise=inward+Y*.279f;
                PlainBox(p+rise*d*.5f,along*length*.5f,Y*.064f,rise*d*.5f,0x504334,wood);
                for(int j=0;j<length/.184f;j++){
                    V q=p+along*(j*.184f-length*.5f+.091f)+Y*.061f;
                    Tube(q-rise*.13f,q+rise*d,.061f,Tone(0x5e594d,R(.79f,1.07f)),rough,8,-1,true);
                    if(j%3==0)Beam(q-Y*.19f,q-Y*.19f+rise*d,.11f,frame,wood);
                }
            }
            static void CourtSash(){
                V p=new V(-1.929f,5.407f,-14.962f);
                // Return both jambs through the full depth of the stair wall.
                // Only the recess behind the bars receives the dark room material.
                const float depth=5.185f,halfWindow=.98f,halfHouse=2.195f;
                V centre=p-Z*2.612f;
                Slab(centre-Y*1.066f,halfHouse*2,.538f,depth,0xb6a781,1048);
                Slab(centre+Y*1.297f,halfHouse*2,1f,depth,0x9e9572,1048);
                Slab(p-Z*2.962f,halfWindow*2,1.594f,4.212f,0x34291c,1045);
                for(int s=-1;s<=1;s+=2){
                    Slab(centre+X*s*((halfHouse+halfWindow)*.5f),halfHouse-halfWindow,1.594f,depth,0xbaaf8b,1048);
                    Slab(p+Y*s*.797f,2.17f,.104f,.205f,0x716548,wood);
                    V hinge=p+X*.965f*s+Z*.049f;
                    Slab(hinge,.103f,1.622f,.168f,0x4d5137,wood);
                    V arm=X*s*(s>0?.42f:.177f)+Z*(s>0?.849f:.925f);
                    V outer=V.Cross(arm,Y).normalized;
                    PlainBox(hinge+arm*.5f,arm*.454f,Y*.752f,outer*.016f,0x776f51,paneGlass);
                    for(int j=0;j<=4;j++){
                        V start=hinge+Y*(.383f*j-.765f);
                        PlainBox(start+arm*.5f,arm*.51f,Y*(j==0?.073f:.031f),outer*.034f,0x68754e,wood);
                    }
                    PlainBox(hinge+arm,arm*.049f,Y*.802f,outer*.036f,0x697e50,wood);
                }
                for(int i=-5;i<=5;i++){
                    V a=p+X*.163f*i-Z*.098f;
                    Tube(a-Y*.762f,a+Y*.81f,.013f,0x795d41,steel);
                }
                Wash(p+Y*.687f-Z*.156f,X,1.28f,.354f,0x8a5039,false);
                CourtRoof(p+Y*1.727f+Z*.826f,X,-Z,4.875f,6.34f);
                for(int i=0;i<4;i++){
                    V q=p+X*(1.38f-i*.084f)-Y*.954f+Z*.048f;
                    Slab(q,.127f,.207f,.03f,0xc4bba3,limeCoat);
                }
                Slab(new V(-5.21f,3.364f,-15.486f),2.42f,7.18f,2.935f,0x8e7d62,1048);
                Slab(new V(-5.248f,2.32f,-11.625f),3.621f,5.682f,4.84f,0x5e5545,1041);
                for(int i=0;i<7;i++){
                    V a=new V(-3.421f,1.723f,-9.937f-i*.608f);
                    Slab(a,.32f,2.12f,.182f,0x62543c,wood);
                }
                Spray(new V(-3.85f,4.5f,-13.926f),X*1.465f,Y*1.72f,1,0xa2a981);
            }
            static void UnderEaves(){
                Slab(new V(5.911f,3.131f,-15.058f),3.935f,7.221f,10.318f,0x625440,1048);
                for(int i=0;i<=6;i++){
                    V basePt=new V(3.432f,1.037f,-10.401f-i*1.536f);
                    Slab(basePt+Y*1.846f,.173f,4.826f,.181f,0x483525,wood);
                    Beam(basePt+Y*3.656f,basePt+Y*2.876f+X*.49f,.128f,0x49392d,wood);
                    if(i==6)break;
                    Slab(basePt+Y*1.041f+X*.439f-Z*.762f,.131f,2.654f,1.499f,i<3?0x504535:0x242319,wood);
                    for(int j=1;j<11;j++)Slab(basePt+Y*2.962f+X*.369f-Z*j*.139f,.072f,1.285f,.053f,frame,wood);
                }
                Tube(new V(3.322f,1,-14.87f),new V(3.333f,6.21f,-14.732f),.076f,0x7f7863,paint,9);
                CourtRoof(new V(2.747f,4.914f,-15.285f),Z,X,10.3f,2.88f);
                V l=new V(3.571f,5.81f,-18.019f),r=new V(.371f,6.195f,-17.59f);
                Tube(l,l-Y*.888f,.046f,frame,wood,8,-1,true);
                Tube(r-X*.14f,r+X*.024f,.043f,pipe,steel,7,-1,true);
                Wire(l,r,.334f,.017f,0x292321);
                int[] clothes={0x423538,0x65526b,0x9e7765,0xd9c8a8,0xaa4853};
                for(int j=0;j<5;j++){
                    float t=.157f+.157f*j;
                    Wash(V.Lerp(l,r,t)-Y*(1.336f*t*(1-t)),X,.468f,R(.689f,1.075f),clothes[j],j%2==0);
                }
            }
            static void CourtBelongings(){
                V bottom=new V(-2.887f,1.031f,-14.023f);
                for(int j=0;j<30;j++){
                    V v=Rad(R(.02f,6.28f));
                    PlainBox(bottom+X*R(-.918f,.776f)+Z*R(-.76f,.538f)+Y*R(-.082f,.386f),v*.271f,
                        Y*R(.08f,.292f),V.Cross(Y,v)*.117f,Pick(pipe,old,ink,frame,0x664435),j%2==1?wood:rough);
                }
                V a=new V(.774f,.633f,.03f),b=new V(-.614f,.751f,-.234f),n=V.Cross(a,b).normalized;
                V mid=bottom+Y*1.168f+Z*.496f;
                PlainBox(mid,a*.566f,b*.826f,n*.476f,0x6b4930,wood);
                PlainBox(mid+n*.483f,a*.498f,b*.768f,n*.019f,0xac6935,wood);
                for(int s=-1;s<=1;s+=2){
                    PlainBox(mid+n*.51f+a*.523f*s,a*.034f,b*.839f,n*.043f,frame,wood);
                    PlainBox(mid+n*.51f+b*.798f*s,a*.594f,b*.043f,n*.065f,frame,wood);
                }
                Ring(mid+n*.576f+b*.772f+a*.215f,a*.072f,b*.072f,.013f,0xc1944b,steel);
                Jar(new V(-3.38f,1.746f,-14.409f),.267f,0x744638,true);
                Hamper(bottom+X*.859f+Z*.786f-Y*.119f,.279f,false);
            }
            static void CourtBranches(){
                V tree=new V(-3.593f,.91f,-10.986f);
                Fig(tree,7.472f,-1);
                // The tree at the bend grows from the retaining wall. Keep the
                // spread clear of the new brick return and the washing line.
                Fig(new V(.105f,4.322f,-21.08f),4.582f,-1);
            }
        }
    }
}
