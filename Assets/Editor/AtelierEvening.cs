using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static void AtelierEvening(Transform root){
        Folder("1922   Before the last show",root);
        EveningDetails.PedalCar();
        EveningDetails.PressClock();
        EveningDetails.Shelter();
        EveningDetails.Riverside();
    }

    static class EveningDetails
    {
        const int ink=0x253749, petrol=0x267981, milk=0xf4e0af, orange=0xe35534;

        public static void PedalCar(){
            // The sand is .019 m above the incline. Roll all four tyres onto
            // that plane together, keeping the front wheels shy of the edging.
            const float z=9.92f;
            Begin("1922   Number seven in the sand",-5.19f,G(z)+.019f,z,74);
            group.rotation=Quaternion.AngleAxis(Atan(.072f)*Rad2Deg,V.right)*group.rotation;
            local=group.localToWorldMatrix;
            const int red=0xf04e30, wine=0x9e3528, tyre=0x282330, chrome=0xd0c6b7;
            const float axle=.391f;
            int first=pts.Count;
            Pt(V.up*.004f,V.up,0x443638,25);
            for(int j=0;j<=26;j++){
                float t=PI*j/13;
                Pt(new V(.781f*Cos(t),.0017f,.418f*Sin(t)),V.up,0xa28c70,25);
                if(j>0)Tri(first,first+j+1,first+j);
            }
            B(0,.139f,0,1.098f,.061f,.367f,wine,metal);
            B(-.141f,.178f,0,.555f,.024f,.395f,0x503937,metal);
            B(.337f,.232f,0,.545f,.143f,.39f,red,metal);
            B(-.498f,.226f,0,.204f,.144f,.392f,red,metal);
            // A rolled skirt cut around the wheel arches. The top of each
            // wing slopes down at the nose and tail of the stamped body.
            float[] xs={-.597f,-.55f,-.522f,-.51f,-.484f,-.44f,-axle,-.342f,-.298f,-.272f,
                -.26f,-.222f,.222f,.26f,.272f,.298f,.342f,axle,.44f,.484f,.51f,.522f,.55f,.605f};
            V Skirt(float x,int s,int row){
                float d=Abs(Abs(x)-axle);
                float lip=Max(0,Abs(x)-.53f);
                float h=d>.135f?.113f:.113f+Sqrt(Max(0,.131f*.131f-d*d));
                if(row==0)return new V(x,h,(.264f-lip*.41f)*s);
                if(row==1)return new V(x,.293f-lip*.19f,(.278f-lip*.51f)*s);
                if(row==2)return new V(x,.322f-lip*.22f,(.253f-lip*.37f)*s);
                return new V(x,.318f-lip*.22f,.188f*s);
            }
            for(int s=-1;s<=1;s+=2){
                for(int i=1;i<xs.Length;i++){
                    float a=xs[i-1],b=xs[i];
                    for(int j=0;j<3;j++)
                        Quad(Skirt(a,s,j),Skirt(b,s,j),Skirt(b,s,j+1),Skirt(a,s,j+1),j==1?0xff7750:red,metal);
                    V u0=Skirt(a,s,3),u1=Skirt(b,s,3);
                    Quad(u0,u1,u1-V.up*.036f,u0-V.up*.036f,wine,metal);
                    V p=Skirt(a,s,0),q=Skirt(b,s,0);
                    Quad(p,q,q-V.forward*(s*.071f),p-V.forward*(s*.071f),wine,metal);
                    if(i==1||i==xs.Length-1){
                        float u=i==1?a:b;
                        V inner=Skirt(u,s,3);
                        Quad(Skirt(u,s,0),Skirt(u,s,1),Skirt(u,s,2),inner,red,metal);
                        Face(Skirt(u,s,0),inner,new V(u,.113f,inner.z),red,metal);
                    }
                }
                B(0,.274f,s*.277f,1.069f,.022f,.013f,milk,metal);
                B(-.161f,.247f,s*.204f,.51f,.142f,.044f,wine,metal);
                B(s*.591f,.159f,0,.071f,.044f,.516f,chrome,metal);
                Tube(new V(s*axle,.109f,-.252f),new V(s*axle,.109f,.252f),.018f,tyre,metal);
                for(int t=-1;t<=1;t+=2){
                    V hub=new V(s*axle,.109f,.231f*t),outward=V.forward*t;
                    Tube(hub-outward*.031f,hub+outward*.022f,.111f,tyre,metal,24,-1,true);
                    Tube(hub+outward*.021f,hub+outward*.032f,.111f,tyre,metal,24,.093f,true);
                    Tube(hub+outward*.031f,hub+outward*.035f,.076f,milk,metal,24,-1,true);
                    Tube(hub+outward*.034f,hub+outward*.049f,.051f,chrome,metal,20,.033f,true);
                    Tube(hub+outward*.048f,hub+outward*.052f,.02f,red,metal,12,-1,true);
                }
                V side=V.forward*s, disc=new V(-.027f,.202f,.27f*s);
                Tube(disc-side*.01f,disc+side*.012f,.073f,milk,metal,24,-1,true);
                V corner=disc+side*.013f+new V(-.034f*s,.041f,0);
                Edge(corner,corner+V.right*(s*.069f),.018f,wine,metal,.003f);
                Edge(corner,corner+new V(s*.044f,-.088f,0),.018f,wine,metal,.005f);
                V lamp=new V(.608f,.242f,.183f*s);
                Tube(lamp-V.right*.03f,lamp+V.right*.015f,.051f,chrome,metal,20,-1,true);
                Tube(lamp+V.right*.014f,lamp+V.right*.024f,.039f,milk,metal,20,.033f,true);
                B(-.603f,.238f,s*.172f,.024f,.046f,.074f,wine,metal);
                Tube(new V(.132f,.299f,s*.182f),new V(.092f,.421f,s*.196f),.009f,chrome,metal);
            }
            B(.608f,.236f,0,.022f,.099f,.247f,ink,metal);
            for(int i=-2;i<=2;i++)B(.622f,.236f+i*.02f,0,.011f,.008f,.241f,chrome,metal);
            B(.625f,.247f,0,.014f,.034f,.038f,orange,metal);
            // Open footwell, bucket seat, pedals and a three-spoke steering wheel.
            B(-.283f,.218f,0,.191f,.061f,.329f,0x7d4334,metal);
            B(-.387f,.305f,0,.042f,.188f,.328f,0x874331,metal);
            B(-.387f,.396f,0,.045f,.014f,.327f,milk,metal);
            for(int i=-3;i<=3;i++)B(-.364f,.311f,.042f*i,.012f,.116f,.007f,0x5a302b,metal);
            for(int s=-1;s<=1;s+=2){
                B(.029f,.214f,.086f*s,.061f,.063f,.032f,tyre,metal);
                Tube(new V(.04f,.204f,s*.085f),new V(.004f,.166f,s*.12f),.009f,chrome);
            }
            Tube(new V(.092f,.42f,-.2f),new V(.092f,.42f,.2f),.009f,chrome,metal,10,-1,true);
            V centre=new V(-.032f,.37f,0),axis=new V(-.81f,.585f,0).normalized;
            V rim=V.Cross(axis,V.forward)*.097f;
            Tube(centre-axis*.161f,centre,.013f,chrome);
            Loop(centre,rim,V.forward*.097f,.009f,milk,28);
            for(int i=0;i<3;i++){
                float a=PI*(1+i*2f/3);
                Tube(centre,centre+Cos(a)*rim+Sin(a)*V.forward*.097f,.005f,chrome,metal,6);
            }
            Tube(centre-axis*.018f,centre+axis*.017f,.025f,wine,metal,12,-1,true);
            Finish();
        }

        public static void PressClock(){
            Begin("1922   Seventeen past seven",6.342f,G(15.236f),15.236f,-113);
            // Keep all trim above the lettering or below the shop counter.
            B(0,3.107f,1.441f,4.682f,.051f,.048f,milk,metal);
            for(int s=-1;s<=1;s+=2){
                B(2.342f*s,3.105f,-.043f,.043f,.049f,2.961f,milk,metal);
                for(int j=0;j<2;j++){
                    float x=s*(.68f+j*1.112f);
                    Edge(new V(x,.76f,1.152f),new V(x,1.022f,1.391f),.037f,ink,metal);
                    B(x,.902f,1.173f,.059f,.255f,.055f,ink,metal);
                }
            }
            B(0,1.087f,1.459f,3.996f,.027f,.034f,milk,metal);
            V clock=new V(1.089f,3.893f,1.093f);
            B(clock.x,3.272f,clock.z,.828f,.111f,.461f,ink,metal);
            for(int s=-1;s<=1;s+=2){
                float x=clock.x+.22f*s;
                Tube(new V(x,3.31f,.946f),new V(x,3.558f,clock.z),.042f,petrol,worn);
                Tube(new V(x,3.315f,1.225f),new V(x,3.497f,clock.z),.031f,petrol,worn);
            }
            V at=clock+V.forward*.146f;
            Tube(clock-V.forward*.133f,at,.54f,ink,metal,48,-1,true);
            Tube(at-V.forward*.003f,at+V.forward*.047f,.524f,petrol,metal,48,.506f,true);
            Tube(at+V.forward*.046f,at+V.forward*.061f,.464f,0xffdc9d,indoor,48,-1,true);
            V Dial(float minutes)=>new V(-Sin(minutes*PI/30),Cos(minutes*PI/30),0);
            V origin=at+V.forward*.063f;
            for(int j=0;j<60;j++){
                bool major=j%5==0;
                V radial=Dial(j);
                Tube(origin+radial*.471f,origin+Dial(j+1)*.471f,.014f,milk,metal,8);
                Edge(origin+radial*(major?.344f:.404f),origin+radial*.439f,major?.036f:.009f,
                    j==0?orange:ink,metal,.008f);
            }
            void Hand(float minutes,float len,float width,float offset,int tint){
                V d=Dial(minutes),cross=V.Cross(d,V.forward)*width;
                V hub=origin+V.forward*offset;
                Quad(hub-d*.065f-cross,hub+d*len-cross*.48f,hub+d*len+cross*.48f,hub-d*.065f+cross,tint,metal);
            }
            Hand(35+17/12f,.262f,.032f,.013f,ink);
            Hand(17,.374f,.019f,.019f,ink);
            Hand(48,.399f,.0065f,.024f,orange);
            Tube(origin,origin+V.forward*.033f,.039f,orange,metal,16,-1,true);
            Finish();
        }

        public static void Shelter(){
            const float at=SignalTrolley.stop;
            float yaw=-Atan2(Bend(at+3)-Bend(at-3),6)*Rad2Deg;
            Begin("1922   Scalloped roof at Kosmos",at,courtLevel+.131f,Bend(at)+3.656f,yaw);
            // Three shallow shells on the existing slab. Each front reveal
            // comes down past the old roof lip, clear of the sign at the left.
            const float bay=2.642f,front=-1.041f,back=1.249f;
            const int segments=18;
            V Crest(int k,int i){
                float u=i*2f/segments-1;
                return new V((k+u*.5f)*bay,2.802f+.47f*(1-u*u),front);
            }
            V across=V.forward*(back-front);
            V Base(V p)=>new V(p.x,2.661f,front);
            for(int k=-1;k<=1;k++){
                for(int i=0;i<segments;i++){
                    V a=Crest(k,i),b=Crest(k,i+1),p=Base(a),q=Base(b);
                    Quad(a,a+across,b+across,b,0x4f9699,metal);
                    Quad(p,a,b,q,petrol,metal);
                    Quad(q+across,b+across,a+across,p+across,ink,metal);
                    Tube(a,b,.047f,milk,metal,8);
                    Tube(a+across,b+across,.042f,ink,metal,7);
                    for(int j=1;j<4;j++){
                        V d=across*(j*.25f);
                        Tube(a+d,b+d,.022f,0x85b3af,metal,8);
                    }
                }
                for(int j=-1;j<=1;j++){
                    V p=Crest(k,segments/2+4*j);
                    Tube(p,p+across,.018f,0x428483,metal,6);
                }
                B(k*bay,2.703f,front-.013f,bay-.024f,.063f,.064f,orange,metal);
            }
            for(int j=0;j<4;j++){
                V p=new V((j-1.5f)*bay,2.804f,front);
                Tube(p-V.forward*.043f,p+across+V.forward*.022f,.048f,ink,metal,8,-1,true);
                if(j==0||j==3)Quad(p,p+across,Base(p)+across,Base(p),petrol,metal);
            }
            // The thin frames stand proud of the old glazing bars. All new
            // furniture is behind the bench, away from the three waiting marks.
            for(int s=-1;s<=1;s+=2){
                float x=s*2.826f;
                B(x,1.238f,.558f,1.289f,2.06f,.113f,ink,metal);
                PrintFace(new V(x,1.05f,.49f),V.back,1.017f,1.561f,s>0?1:2,true);
                B(x,1.868f,.482f,1.257f,.057f,.111f,milk,metal);
                B(x,.227f,.48f,1.264f,.066f,.128f,petrol,metal);
                B(s*1.51f,.822f,.474f,.084f,.667f,.107f,ink,metal);
            }
            for(int i=0;i<2;i++)B(0,.833f+i*.185f,.441f,3.901f,.142f,.063f,0xba7c4d,metal);
            B(0,1.632f,.566f,3.964f,.851f,.141f,ink,metal);
            B(0,1.636f,.49f,3.832f,.741f,.032f,0x365b66,metal);
            // Raised enamel route diagram, with an amber ring at the cinema.
            V Stop(int j)=>new V(.547f*j,1.554f+(j<-1?-.118f:j>1?.118f:0),.464f);
            for(int j=-3;j<=3;j++){
                V p=Stop(j);
                if(j<3){
                    V end=Stop(j+1),inset=(end-p).normalized*.063f;
                    Edge(p+inset,end-inset,.055f,milk,metal,.03f);
                }
                Tube(p,p-V.forward*.051f,j==1?.153f:.096f,j==1?orange:milk,metal,16,-1,true);
                Tube(p-V.forward*.05f,p-V.forward*.077f,j==1?.088f:.048f,
                    j==1?0xffc87e:ink,j==1?lighted:metal,12,-1,true);
            }
            Finish();
        }

        public static void Riverside(){
            // This is the row directly under the broadcast tower. Retain the
            // open axis and put the taller aerials out on the two shoulders.
            Begin("1922   Receiving the evening broadcast",-2,3.76f,178,3);
            const int shade=0x4b4052, stone=0xc4aca0;
            for(int s=-1;s<=1;s+=2){
                float x=s<0?-9.26f:8.43f,h=s<0?7.68f:5.18f;
                B(x,.516f,-1.89f,1.86f,.917f,1.726f,0x836b66,microdistrict);
                V mast=new V(x,h,-1.89f);
                Tube(new V(x,.736f,-1.89f),mast,.123f,shade,microdistrict,8,.061f,true);
                for(int t=-1;t<=1;t+=2){
                    V bolt=new V(x+t*3.775f,.243f,-3.54f);
                    B(bolt.x,.19f,bolt.z,.423f,.246f,.405f,0x897a71,microdistrict);
                    Tube(bolt,mast-V.up*1.826f,.038f,shade,microdistrict,5);
                }
                for(int row=0;row<(s<0?2:1);row++){
                    V head=mast-V.up*(.319f+row*1.647f);
                    V u=new V(.846f,0,s*.535f),v=V.Cross(u,V.up);
                    Tube(head-u*1.998f,head+u*1.656f,.078f,shade,microdistrict,6);
                    for(int j=0;j<6;j++){
                        V p=head+u*(j*.67f-1.84f),arm=v*(1.385f-j*.147f);
                        Tube(p-arm,p+arm,.053f,0x70575a,microdistrict,6);
                    }
                }
                for(int j=0;j<3;j++){
                    float u=s*(5.415f+j*6.89f),y=.818f+((j+s+1)%3)*.241f;
                    B(u,y*.5f,-4.423f,2.448f,y,1.136f,0x927b75,microdistrict);
                    B(u,y+.146f,-4.423f,2.079f,.342f,.859f,shade,microdistrict);
                    B(u,y+.39f,-4.423f,2.578f,.183f,1.285f,stone,microdistrict);
                }
            }
            // Fourteen bays at 3.41 metres, with loggias in bays 2, 6 and 10.
            // Some households have enclosed their balconies for the winter.
            for(int j=2;j<=10;j+=4){
                float x=(j-6.5f)*3.41f;
                for(int f=0;f<6;f++){
                    float y=-1.74f-f*2.998f;
                    bool enclosed=(j+f*3)%7<3;
                    int paint=(j+f)%3==0?0x7b8684:stone;
                    B(x,y-.255f,-7.217f,2.993f,.11f,.183f,paint,microdistrict);
                    if(!enclosed)continue;
                    bool lit=(j+f)%4==0;
                    B(x,y+.669f,-7.124f,2.787f,1.819f,.136f,lit?0xffba79:0x574e62,lit?lighted:microdistrict);
                    for(int i=-3;i<=3;i+=2)
                        B(x+i*.465f,y+.673f,-7.22f,.101f,1.838f,.122f,paint,microdistrict);
                    for(int s=-1;s<=1;s+=2)
                        B(x+s*1.411f,y+.675f,-6.699f,.131f,1.852f,1.067f,paint,microdistrict);
                    B(x,y+1.576f,-6.718f,3.024f,.154f,1.371f,paint,microdistrict);
                }
            }
            Finish(false);
        }
    }
}
