using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static FellGround;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Moor {
            // Two intersecting arcs meet at a pointed crown. Every wedge has a reveal,
            // a bearing face and a rear face, so the sky can show through the ruin.
            static V Lancet(V foot,float r,float h,float t,int s){
                return foot+X*(s*r*(2*Cos(t*PI/3)-1))+Y*(h*Sin(t*PI/3)*1.15470054f);
            }
            static void Arch(V foot,float r,float h,float band,float d,bool infill=false,bool lit=false,int steps=11){
                V back=Z*d*.5f;
                for(int s=-1;s<=1;s+=2){
                    for(int k=0;k<steps;k++){
                        float t=k/(float)steps,u=(k+1)/(float)steps;
                        V p=Lancet(foot,r,h,t,s),q=Lancet(foot,r,h,u,s);
                        V a=Lancet(foot,r+band,h+band*1.31f,t,s),b=Lancet(foot,r+band,h+band*1.31f,u,s);
                        int c=Tone(granite,R(.85f,1.11f));
                        Quad(p+back,q+back,b+back,a+back,c,ashlar);
                        Quad(a-back,b-back,q-back,p-back,c,ashlar);
                        Quad(p-back,q-back,q+back,p+back,c,ashlar);
                        Quad(a-back,b-back,b+back,a+back,c,ashlar);
                        if(infill){
                            Face(foot,p,q,lit?flame:0x283033,lit?fire:fenestra);
                            if(k==3||k==7)Tube(foot+back,p+back,r*.027f,ink,wrought,6);
                        }
                    }
                    if(infill)Tube(foot+back,foot+back+Y*h,.019f,ink,wrought,6);
                }
            }
            static void Cross(V p,float ht,float width,float depth,int c,V lean){
                V up=(Y+lean).normalized;
                V across=V.Cross(up,Z).normalized;
                Box(p+up*(ht*.5f),up*ht*.5f,across*width*.5f,Z*depth*.5f,c,ashlar);
                Box(p+up*ht*.692f,across*ht*.282f,up*width*.49f,Z*depth*.521f,c,ashlar);
            }
            static void Panel(V p,float wide,float tall,bool light,int count){
                float width=wide/count;
                for(int j=0;j<count;j++){
                    V foot=p+X*((j-(count-1)*.5f)*width);
                    float h=tall-Abs(j-(count-1)*.5f)*.338f;
                    int c=light?0xf1b966:0x202627;
                    B(foot.x,foot.y+h*.5f,p.z,width-.075f,h,.071f,c,light?fire:fenestra);
                    for(int s=-1;s<=1;s+=2)B(foot.x+s*width*.5f,foot.y+h*.5f,p.z+.054f,.125f,h,.208f,stoneGrey,ashlar);
                    for(int t=0;t<6;t++)B(foot.x,p.y+t*h/6,p.z+.052f,width,.043f,.04f,ink,wrought);
                    Arch(foot+Y*h,width*.5f-.059f,width*.771f,.109f,.213f,true,light);
                }
                B(p.x,p.y-.109f,p.z,wide+.391f,.244f,.387f,granite,ashlar);
            }
            static void Church(){
                float gy=Slope(12,35);
                // The intact parish church stands just beyond the lichgate.
                Start("St Cuthbert",11.74f,gy,35,-90);
                B(0,3.061f,-10.8f,8.08f,10.4f,17.7f,0x797970,courses);
                Hit(0,3,-10.8f,8.33f,11,18.25f);
                Finish();
                Start("Nave roof",22.54f,gy,35);
                Roof(0,8.25f,0,17.7f,8.08f,4.17f,granite,true);
                Finish();
                Start("Flying piers",11.74f,gy,35,-90);
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<6;j++){
                        float z=-2-j*3.31f;
                        B(s*4.11f,3.76f,z,.967f,8.08f,.508f,0x807a70,courses);
                        B(s*4.118f,7.862f,z,1.11f,.227f,.58f,granite,ashlar);
                    }
                }
                Finish();
                for(int s=-1;s<=1;s+=2){
                    Start("Nave "+s,22.54f,gy,35+4.048f*s,s==1?0:180);
                    for(int j=-2;j<=2;j++)Panel(A(j*3.31f+.411f*s,1.83f,.065f),1.96f,3.966f,j==1&&s==-1,2);
                    B(0,7.76f,.061f,17.91f,.309f,.327f,stoneGrey,ashlar);
                    Finish();
                }
                Start("Belfry",11.74f,gy,35,-90);
                B(0,7.817f,0,5.32f,19,5.32f,0x766e60,courses);
                Hit(0,6,0,5.94f,17,5.94f);
                for(int j=0;j<4;j++){
                    float ht=new[]{.559f,6.45f,10.63f,17.105f}[j];
                    B(0,ht,0,5.68f,.219f,5.68f,granite,ashlar);
                    B(0,ht+.183f,0,5.514f,.138f,5.514f,granite,ashlar);
                }
                for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2){
                    float x=s*2.568f,z=t*2.568f;
                    B(x,8.69f,z,.752f,19.32f,.752f,stoneGrey,ashlar);
                    B(x,17.64f,z,.916f,.296f,.916f,granite,ashlar);
                    Tube(A(x,18.25f,z),A(x,21.164f,z),.526f,granite,courses,6,.023f,true);
                    Knot(A(x,20.5f,z),.163f,granite,ashlar);
                    B(x,2.38f,z+t*.443f,.959f,6.459f,1.009f,granite,courses);
                }
                Tube(Y*17.32f,Y*18.631f,3.167f,0x534f4a,slate,8,1.907f,true);
                Tube(Y*18.61f,Y*28.7f,1.963f,0x484b50,slate,8,.045f,true);
                for(int j=0;j<8;j++){
                    float a=tau*j/8;
                    V p=(Cos(a)*X+Sin(a)*Z)*1.978f+Y*18.609f;
                    Tube(p,Y*28.7f,.054f,0x716c5e,wrought,6,.006f);
                }
                Knot(Y*28.74f,.181f,brassGold,wrought);
                Cross(Y*28.83f,1.83f,.088f,.109f,ink,V.zero);
                Finish();
                for(int j=0;j<4;j++){
                    Start("Clock face "+j,11.74f,gy,35,90*j);
                    Panel(A(0,11.39f,2.709f),3.16f,3.615f,false,3);
                    for(int s=0;s<12;s++)B(0,11.7f+.26f*s,2.792f,2.94f,.107f,.081f,0x363432,wood);
                    for(int s=-3;s<4;s++)B(s*.67f,17.64f,2.546f,.427f,.736f,.356f,granite,ashlar);
                    V clock=Y*8.553f+Z*2.713f;
                    Tube(clock,clock+Z*.107f,1.438f,granite,ashlar,44,-1,true);
                    Tube(clock+Z*.098f,clock+Z*.159f,1.297f,0x25302e,wrought,44,-1,true);
                    Loop(clock+Z*.168f,X*1.213f,Y*1.213f,.037f,brassGold,42);
                    Loop(clock+Z*.164f,X*.847f,Y*.847f,.016f,brassGold,48);
                    for(int m=0;m<60;m++){
                        V ray=X*Cos(m*tau/60)+Y*Sin(m*tau/60);
                        Strut(clock+Z*.184f+ray*1.139f,clock+Z*.184f+ray*1.19f,.023f,.029f,brassGold,ashlar);
                    }
                    for(int k=0;k<12;k++){
                        V axis=X*Cos(k*PI/6)+Y*Sin(k*PI/6);
                        Strut(clock+Z*.189f+axis*.953f,clock+Z*.189f+axis*1.171f,.082f,.04f,brassGold,ashlar);
                    }
                    Strut(clock+Z*.201f,clock+Z*.201f-X*.824f+Y*.589f,.064f,.046f,0xe1bc79,ashlar);
                    Strut(clock+Z*.224f,clock+Z*.224f+X*.305f-Y*.697f,.102f,.047f,0xe1bc79,ashlar);
                    if(j==3){
                        Panel(A(0,.07f,2.713f),2.59f,3.217f,false,2);
                        B(0,1.633f,2.85f,2.478f,3.28f,.192f,umber,wood);
                        for(int i=-6;i<=6;i++)B(.184f*i,1.66f,2.956f,.168f,3.25f,.042f,0x3b3326,wood);
                        Arch(A(0,3.27f,2.781f),1.365f,1.78f,.419f,.51f,true,false);
                        for(int s=-1;s<=1;s+=2){
                            B(1.537f*s,1.512f,2.777f,.411f,3.56f,.591f,granite,ashlar);
                            Loop(A(s*.202f,1.481f,3.07f),X*.113f,Y*.135f,.024f,brassGold,19);
                        }
                    }else Panel(A(0,2.33f,2.693f),1.964f,2.44f,false,2);
                    Finish();
                }
            }
            static void Graveyard(){
                Start("Churchyard");
                Dyke(4.14f,19.1f,25.15f,.441f,true);
                Dyke(4.14f,28.36f,31.9f,.441f,true);
                Dyke(4.14f,37.9f,41.37f,.477f,true);
                for(int s=-1;s<2;s+=2){
                    float z=26.76f+s*1.642f;
                    Pier(4.173f,G(z),z,2.31f,.615f);
                    Cross(A(4.173f,G(z)+2.454f,z),.721f,.111f,.128f,granite,V.zero);
                    for(int k=0;k<10;k++){
                        float x=4.44f+k*.136f,h=1.516f+.331f*Cos(PI*k*.1f);
                        V p=A(x,G(z),z-s*.127f*k*.27f);
                        Tube(p,p+Y*h,.021f,ink,wrought,7,.013f);
                        Tube(p+Y*h,p+Y*(h+.15f),.039f,ink,wrought,5,.001f);
                    }
                    for(int t=0;t<3;t++)Tube(A(4.44f,G(z)+.27f+.52f*t,z),A(5.701f,G(z)+.27f+.52f*t,z-s*.307f),.026f,ink,wrought,7);
                }
                Finish();
                Start("Gravel across the churchyard");
                Grid(48,6,(i,j)=>{
                    float x=1.84f+i*.5f;
                    float z=26.77f+.13f*Sin(x*.47f)+(j-3)*(.196f+.025f*Cos(3*x));
                    return Land(x,z)+Y*.036f;
                },0x8c7856,gravel);
                Finish(false);
                for(int i=0;i<7;i++){
                    Start("Burial ground "+i);
                    for(int j=0;j<10;j++){
                        if(R()<.27f)continue;
                        float x=6.53f+j*2.933f+R(-.21f,.21f),z=17+i*1.36f+R(-.199f,.189f)+(i>=4?4.19f:0);
                        if(i==0||z>30.19f||j>=4&&j<=6&&z<19.7f)continue;
                        // The open gates lead to a continuous east-west path.
                        // Leave the gap clear even when the random plots change.
                        if(z>25.34f&&z<28.26f)z-=2.63f;
                        V b=Land(x,z)-Y*.051f;
                        Grave(b,(j+i)%4==0||j==0&&i%2==0);
                    }
                    Finish();
                }
            }
            static void Markers(){
                for(int n=0;n<5;n++){
                    float z=new[]{23.76f,21.93f,29.66f,37.34f,39.28f}[n];
                    float x=new[]{5.41f,5.18f,5.69f,5.237f,6.38f}[n];
                    Start("Old grave "+n,x,Slope(x,z),z,-102f+9.3f*n);
                    B(0,.144f,0,.86f,.351f,.489f,stoneGrey,rubble);
                    float height=n==0?1.647f:1.274f;
                    V u=A((n%2==0?.14f:-.17f),0,0);
                    Cross(Y*.26f,height,.207f,.216f,0x847d71,u);
                    if(n%2==0)Loop(Y*.26f+(Y+u).normalized*height*.692f,(X-u.x*Y).normalized*height*.199f,(Y+u).normalized*height*.199f,.056f,granite,21);
                    Hit(0,.747f,0,.83f,1.66f,.472f);
                    Finish();
                }
            }
            static void Grave(V p,bool cross){
                float h=R(.773f,1.663f),w=R(.56f,.941f),r=R(-.22f,.22f);
                int c=Pick(0x756d60,0x8b8a79,0x97907c,0xb6afa0,0x6b6a5f);
                V u=Y*Cos(r)+X*Sin(r),v=X*Cos(r)-Y*Sin(r);
                B(p.x,p.y+.047f,p.z,w+.167f,.28f,.483f,c,rubble);
                if(cross){
                    B(p.x,p.y+.233f,p.z,w*.67f,.27f,.388f,c,ashlar);
                    Cross(p+Y*.279f,h,h*.153f,.174f,c,u-Y);
                    if(R()<.49f)Loop(p+Y*.279f+u*h*.692f,v*h*.198f,u*h*.198f,.043f,c,22);
                }else{
                    Box(p+u*h*.465f,v*w*.5f,u*h*.51f,Z*.114f,c,ashlar);
                    for(int k=-4;k<=4;k++){
                        float y=h*.953f+w*.218f*Sqrt(Max(0,1-k*k/21f));
                        Box(p+u*y+v*w*(k/9f)-u*.122f,v*w*.057f,u*.141f,Z*.116f,c,ashlar);
                    }
                    for(int s=-1;s<=1;s+=2){
                        V o=p+Z*.122f*s;
                        Box(o+u*h*.867f,u*.087f,v*.013f,Z*.012f,soot,wrought);
                        Box(o+u*h*.891f,u*.014f,v*.062f,Z*.012f,soot,wrought);
                        for(int k=0;k<5;k++)Box(o+u*h*(.42f+k*.068f),v*w*R(.134f,.36f),u*.009f,Z*.005f,0x605b4e,ashlar);
                    }
                }
                Hit(p.x,p.y+.549f,p.z,w+.081f,1.44f,.324f);
            }
            static void Ruins(){
                // Ruined east end, deep lancets and an empty traceried oculus.
                float x=-17.46f,z=34.3f,y=Slope(x,z);
                Start("Abbey east window",x,y,z,161);
                for(int s=-1;s<2;s+=2){
                    B(s*4.257f,4.886f,0,2.58f,11.881f,1.337f,stoneGrey,rubble);
                    for(int j=0;j<5;j++){
                        float ht=R(8,14.15f);
                        B(s*(4.66f+j*.738f),ht*.5f-.47f,0,.895f,ht,1.546f,stoneGrey,rubble);
                        Crag(A(s*(4.66f+j*.738f),ht-1,0),A(.579f,.751f,.781f),granite,rubble);
                    }
                    for(int j=0;j<2;j++){
                        float ht=j==0?12.41f:8.63f;
                        B(s*(4.211f+j*2.46f),ht*.5f-.61f,.739f,.854f,ht,1.78f,granite,courses);
                        for(int a=0;a<3;a++)B(s*(4.211f+j*2.46f),a*3.431f+1.31f,.739f,1.033f,.233f,2.066f,granite,ashlar);
                    }
                    Hit(s*5.421f,3,0,5.103f,10,1.815f);
                    Tube(A(s*3.02f,-1,.721f),A(s*3.02f,7.04f,.721f),.216f,granite,ashlar,10,.184f,true);
                    if(s<0)Creeper(s*3.63f,.713f,10.774f,4.467f,-1);
                }
                Arch(A(0,7,0),3.006f,4.94f,.942f,1.291f,false,false,18);
                Arch(A(0,7,.654f),2.974f,4.965f,.212f,.271f,false,false,18);
                for(int s=-1;s<2;s+=2){
                    V head=A(0,11.948f,.08f);
                    Tube(head,A(s*.609f,10.396f,.08f),.147f,granite,ashlar,8,.103f,true);
                    Tube(A(s*1.39f,9.143f,.08f),A(s*2.099f,7.836f,.08f),.138f,granite,ashlar,8,.122f,true);
                }
                Loop(A(0,9.038f,.068f),X*1.438f,Y*1.438f,.167f,granite,32);
                Loop(A(0,9.038f,.068f),X*.376f,Y*.376f,.071f,granite,16);
                for(int j=0;j<8;j++){
                    V o=A(0,9.038f,.068f)+(X*Sin(PI*j/4)+Y*Cos(PI*j/4))*.884f;
                    Loop(o,X*.402f,Y*.402f,.078f,granite,14);
                }
                for(int j=-1;j<=1;j++)Arch(A(j*2,6.178f,0),.893f,1.596f,.13f,.276f);
                for(int s=-1;s<2;s+=2){
                    B(s*1.008f,3.02f,0,.244f,6.43f,.399f,granite,ashlar);
                    Hit(s*1.008f,3,0,.253f,6.43f,.411f);
                }
                for(int j=-5;j<6;j++)B(j*.282f,12.718f+R(-.37f,.37f),0,.35f,1.667f,.879f,stoneGrey,rubble);
                Finish();
                for(int s=-1;s<=1;s+=2){
                    Start("Abbey arcade "+s,-17f+s*6f,y,27,90);
                    for(int j=-1;j<3;j++){
                        float h=j==2?(s<0?.98f:3.93f):5.243f;
                        V basePt=A(j*4.384f,0,0);
                        Tube(basePt-Y,basePt+Y*h,.563f,stoneGrey,courses,9,.453f,true);
                        for(int m=0;m<6;m++){
                            V p=basePt+.424f*(X*Sin(m*PI/3)+Z*Cos(m*PI/3));
                            Tube(p-Y,p+Y*h,.157f,granite,ashlar,8,.132f,true);
                        }
                        B(basePt.x,h,0,1.245f,.271f,1.245f,granite,ashlar);
                        B(basePt.x,.294f,0,1.412f,.553f,1.412f,granite,rubble);
                        Hit(basePt.x,h*.5f,0,1.194f,h+1,1.193f);
                        if(j<1)Arch(basePt+X*2.192f+Y*h,1.892f,2.921f,.564f,.861f,false,false,14);
                        if(j==1)for(int k=0;k<6;k++){
                            V a=Lancet(basePt+X*2.192f+Y*h,2.108f,3.224f,k*.049f,-1);
                            B(a.x,a.y,0,.667f,.434f-k*.026f,.943f,stoneGrey,rubble);
                        }
                    }
                    Finish();
                }
            }
        }
    }
}
