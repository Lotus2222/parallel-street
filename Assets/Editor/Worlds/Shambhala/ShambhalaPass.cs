using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Shambhala {
            static void Stupa(V p,float s,bool near=true){
                void Step(float y,float w,float h,int c,int k=lime)=>Block(p+Y*(y*s),w*s,h*s,w*s,c,k,near?.023f:0);
                void Ring(float y,float a,float b,float h,int c,int k=brass)=>Tube(p+Y*s*y,p+Y*s*(y+h),a*s,c,k,near?24:10,b*s,true);
                Step(.092f,2.13f,.425f,0xa89579,masonry);
                Step(.476f,1.886f,.38f,milk);Step(.746f,1.756f,.159f,madder);
                for(int i=0;i<4;i++)Step(.901f+i*.146f,1.732f-.155f*i,.144f,milk);
                Ring(1.412f,.603f,.761f,.351f,milk,lime);
                Ring(1.76f,.774f,.799f,.24f,milk,lime);
                Ring(1.999f,.799f,.699f,.239f,milk,lime);
                Ring(2.235f,.708f,.422f,.374f,milk,lime);
                Step(2.611f,1.084f,.138f,cinnabar);Step(2.764f,.824f,.182f,milk);
                Step(2.893f,.961f,.107f,gold,brass);
                for(int j=0;j<13;j++){
                    float r=.374f-.019f*j;
                    Ring(2.943f+j*.089f,r,r-.043f,.091f,j%2==0?gold:0xc47725);
                }
                Ring(4.068f,.089f,.317f,.123f,gold);
                Ring(4.18f,.352f,.078f,.124f,gold);
                Ovoid(p+Y*4.437f*s,At(.104f,.145f,.104f)*s,0xffda69,brass,near?16:7,5);
                if(!near)return;
                for(int j=-1;j<=1;j+=2){
                    V a=p+Z*s*j*.789f+Y*1.94f*s;
                    Block(a,.553f*s,.716f*s,.113f*s,0xb88941,brass,.016f);
                    Panel(a+Z*j*.064f*s,X*j*.214f*s,Y*.314f*s,8);
                }
            }
            static void Forecourt(){
                Begin("Shambhala - chortens and public terrace");
                Stupa(Land(-4.42f,9.11f),1.02f);
                Stupa(Land(4.45f,18.133f),.887f);
                Stupa(Land(-5.067f,42.179f),1.397f);
                Stupa(Land(5.34f,46.14f),1.137f);
                Stupa(Land(-4.764f,-12.751f),1.064f);
                for(int s=-1;s<=1;s+=2){
                    for(int k=0;k<12;k++){
                        float z=29.64f+k*1.942f;
                        V a=Land(7.482f*s,z);
                        Block(a-Y*1.6f,.762f,4.81f,1.979f,milk,lime);
                        Block(a+Y*.801f,.907f,.138f,1.977f,cinnabar);
                    }
                    // Low timber benches, baskets and jars sit outside the walking line.
                    V bench=Land(3.991f*s,38.81f,.471f);
                    Block(bench,.572f,.121f,2.13f,oak,bark,.027f);
                    for(int j=-1;j<=1;j+=2)Block(bench+Z*.797f*j-Y*.293f,.469f,.576f,.128f,wine,bark);
                    for(int j=0;j<4;j++){
                        V a=Land((4.66f+.41f*j)*s,39.351f-R(.02f,.647f));
                        Tube(a,a+Y*.366f,.123f,0xa16333,copper,12,.178f,true);
                        for(int k=0;k<6;k++)Tube(a+Y*(.083f+.05f*k),a+Y*(.101f+.05f*k),.147f+.006f*k,0xd59952,bark,14);
                    }
                    if(s>0)for(int j=0;j<3;j++){
                        V p=Land(s*(4.13f+j*.975f),49.531f);
                        Block(p+Y*.46f,.753f,.948f,1.069f,milk,lime,.036f);
                        Block(p+Y*.982f,.891f,.136f,1.22f,madder);
                        for(int i=0;i<4;i++)Block(p+Y*(1.069f+.086f*i),.823f-.062f*i,.089f,1.079f-.082f*i,0x9f826a,masonry,.018f);
                        Panel(p+Y*.562f-Z*.541f,-X*.232f,Y*.23f,j*2);
                    }
                    for(int j=0;j<4;j++){
                        V p=Land(s*3.387f,j==0?-2.24f:j==1?8.072f:j==2?29.55f:40.588f);
                        Tube(p,p+Y*6.33f,.087f,oak,bark,12,.046f);
                        for(int i=0;i<6;i++)Tube(p+Y*(.41f+i),p+Y*(.49f+i),.092f,0xb1742e,brass,10);
                        Tube(p+Y*6.27f,p+Y*6.83f,.142f,gold,brass,13,.012f,true);
                    }
                }
                for(int i=-9;i<=9;i++){
                    V a=Land(i*.795f,52.153f);
                    Block(a-Y*1.963f,.815f,4.754f,.53f,0xe1d4bb,masonry,.021f);
                    Block(a+Y*.429f,.79f,.14f,.61f,0x6a4236,masonry,.014f);
                    if(i%3==0){
                        Block(a+Y*.584f,.391f,.735f,.532f,milk,lime);
                        Block(a+Y*.962f,.446f,.124f,.58f,cinnabar);
                    }
                }
                Finish();
                Begin("Shambhala - high gate",0,G(-15.54f),-15.54f);
                // Stop the plaster behind the jamb. The old face at +.195 lay
                // exactly on the door lining, visible through every reveal.
                Block(At(0,2.271f,-.765f),12.56f,6.56f,1.82f,milk,lime);
                Trim(At(0,5.392f,-.67f),12.812f,2.186f);
                for(int j=-2;j<=2;j++)if(j!=0){
                    V recess=At(j*2.414f,2.801f,.26f);
                    Block(recess-Z*.119f,1.763f,1.666f,.147f,0x39231c,bark);
                    Window(recess,1.51f,madder);
                }
                Portal(false,cinnabar);Dharma(At(0,4.069f,.45f),.712f);
                // Bronze votive cups and dark stone on the two flanks of the gate.
                for(int s=-1;s<=1;s+=2){
                    V foot=At(s*1.769f,-.127f,.51f);
                    Batter(foot,.947f,.855f,.724f,.086f,0x8a7161,masonry);
                    Block(foot+Y*.851f,1.054f,.122f,.823f,0x50332a,masonry,.022f);
                    Block(foot+Y*.945f,.981f,.071f,.72f,madder,bark,.014f);
                    Panel(foot+Y*.509f+Z*.347f,X*.212f,Y*.202f,s>0?5:1);
                    for(int j=-1;j<=1;j++){
                        V q=foot+Y*.98f+X*j*.278f;
                        Tube(q,q+Y*.084f,.079f,0x613523,bronze,15,.045f);
                        Tube(q+Y*.082f,q+Y*.193f,.043f,0xbf8940,brass,18,.116f,true);
                        Tube(q+Y*.189f,q+Y*.211f,.119f,0x623a1f,bronze,20,.117f,true);
                        if(s<0&&j<1||s>0&&j==1)
                            Ovoid(q+Y*.244f,At(.017f,.041f,.017f),0xffd74f,flame,8,7);
                    }
                    Pendant(At(1.278f*s,2.823f,.757f),.689f);
                    for(int m=0;m<3;m++){
                        V a=At(2.491f*s,.021f+m*.122f,.535f);
                        Block(a,.546f-.058f*m,.12f,.558f,0x887663,masonry,.031f);
                    }
                }
                GoldRoof(At(0,5.761f,-.64f),4.61f,2.12f,1.07f);
                Finish();
            }
            static readonly int[] pigments={0x1855b6,0xfff3d4,0xe53c29,0x139469,0xffbf21};
            static void Flags(V a,V b,float sag,float size,bool far=false){
                V along=(b-a).normalized;
                V wind=new V(.951f,.063f,.318f);
                V C(float t)=>V.Lerp(a,b,t)+(-Y+wind*.151f)*(sag*4*t*(1-t));
                int count=Clamp(FloorToInt((a-b).magnitude/(size*.859f)),4,169);
                int dx=far?1:4,dy=far?2:6;
                for(int i=0;i<count;i++){
                    V p=C(i/(float)count),q=C((i+1f)/count);
                    Tube(p,q,far?.036f:.009f,0x6e492c,stringCord,5);
                    float len=size*R(.891f,1.14f),phase=R(0,6.283f);
                    int first=pts.Count,col=Tone(pigments[i%5],R(.846f,1.08f));
                    for(int j=0;j<=dy;j++)for(int k=0;k<=dx;k++){
                        float u=k/(float)dx,v=j/(float)dy;
                        V pos=V.Lerp(p,q,.026f+u*.944f);
                        pos+=len*v*(-Y*(.897f-.071f*Sin(u*6+phase))+wind*(.184f+.14f*Sin(phase)));
                        pos+=V.Cross(along,Y)*(.044f*len*Sin(u*9+phase)*v);
                        PointUV(pos,V.Cross(q-p,-Y).normalized,col,far?distantFlag:windhorse,u,v);
                        if(k!=0&&j!=0){
                            int t=pts.Count-1;
                            Joint(t-dx-2,t-dx-1,t,t-1);
                        }
                    }
                }
            }
            static void Strings(){
                Begin("Shambhala - wind horses");
                Flags(Land(-4.1f,.731f,5.843f),Land(3.864f,5.831f,5.599f),1.102f,.554f);
                Flags(Land(-3.387f,8.072f,5.89f),Land(3.387f,-2.24f,5.34f),.831f,.442f);
                Flags(Land(-3.387f,8.072f,6.18f),Land(3.387f,8.072f,5.531f),1.385f,.473f);
                Flags(Land(-4.784f,16.29f,6.309f),Land(5.106f,12.981f,4.107f),1.174f,.398f);
                Flags(Land(-3.387f,29.55f,6.07f),Land(3.436f,20.408f,5.487f),1.211f,.478f);
                Flags(Land(-3.387f,29.55f,5.85f),Land(3.387f,29.55f,6.03f),1.053f,.418f);
                Flags(Land(-6.97f,32.86f,6.021f),Land(3.387f,40.588f,6.076f),.963f,.56f);
                Flags(Land(-3.387f,40.588f,5.82f),Land(6.82f,34.31f,4.277f),.85f,.417f);
                for(int s=-1;s<=1;s+=2){
                    Flags(Land(3.387f*s,-2.24f,5.631f),Land(-s*5,-14.59f,5.69f),1.26f,.468f);
                    Flags(Land(3.387f*s,40.588f,6.1f),Land(7.51f*s,51.121f,1),.839f,.49f);
                    Flags(Land(s*7.48f,52.1f,.881f),At(49*s,-3,91),11,.716f,true);
                    Flags(At(49*s,-3,91),At(12,8,147),14,1.01f,true);
                }
                Finish();
            }
        }
    }
}
