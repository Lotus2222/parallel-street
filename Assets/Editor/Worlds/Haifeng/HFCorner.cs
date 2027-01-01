using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using static BuildLane.Orbital;

public static partial class BuildLane {
    static partial class Trio {
        static partial class Haifeng {
            static void Drip(V lip){
                V wp=local.MultiplyPoint3x4(lip);
                if(Abs(wp.x)>4.21f||wp.z>52f)return;
                float height=wp.y-G(wp.z)-.021f;
                if(height<1.38f)return;
                // A compact crossed pair of facets. Both share a time seed and fall
                // height, keeping their silhouette intact as the camera moves.
                float phase=Repeat(wp.x*16.134f+wp.z*7.773f,1);
                for(int i=0;i<2;i++){
                    V d=(i==0?X:Z)*.0032f;
                    int start=pts.Count;
                    foreach(var p in new[]{lip-Y*.031f,lip+d,lip+Y*.034f,lip-d}){
                        pts.Add(p);normals.Add(i==0?Z:X);
                        ids.Add(new Vector2(222,phase));paint.Add(new Color32(231,240,250,(byte)RoundToInt(height*64)));
                    }
                    Tri(start,start+1,start+2);Tri(start,start+2,start+3);
                }
            }
            static void Shade(V p,float radius,int tint,float ht){
                V q=p+Y*ht;
                Tube(p,q+Y*.114f,.024f,alu,rail,10);
                Disc(p+Y*.191f,.034f,.227f,chinasteel,rail,12);
                Disc(p+Y*.162f,.046f,.036f,0x8f5f3d,rail,12);
                Disc(p+Y*(ht-.565f),.045f,.088f,0x7d7765,rail,10);
                Disc(p+Y*.051f,.203f,.122f,ash,stone);
                for(int j=0;j<12;j++){
                    int c=j%2==0?tint:milk;
                    V s=Polar(j*tau/12)*radius,t=Polar((j+1)*tau/12)*radius;
                    V a=q+s-Y*.463f,b=q+t-Y*.463f,m=(a+b)*.5f-Y*.118f;
                    V u=q+s*.48f-Y*.141f,v=q+t*.48f-Y*.141f;
                    if(j%3==1)Drip(m-Y*.14f);
                    Tube(a,b,.009f,Tone(tint,.79f),canvas,5);
                    Tube(a-Y*.136f,m-Y*.117f,.007f,Tone(c,.781f),canvas,5);
                    Tube(m-Y*.117f,b-Y*.136f,.007f,Tone(c,.781f),canvas,5);
                    Face(q,u,v,c,canvas);Quad(u,a,b,v,c,canvas);
                    Quad(a,b,b-Y*.136f,a-Y*.136f,c,canvas);
                    Face(a-Y*.134f,b-Y*.134f,m-Y*.117f,c,canvas);
                    Tube(q-Y*.58f,u-Y*.025f,.009f,alu,rail,5);Tube(q,u,.013f,alu,rail,5);Tube(u,a,.012f,alu,rail,5);
                }
                Disc(q+Y*.077f,.055f,.068f,tint,painted);
            }
            static void Counter(V p,float w,float d,float h,int c){
                for(int s=-1;s<=1;s+=2)for(int u=-1;u<=1;u+=2){
                    V q=p+At(s*w*.415f,0,u*d*.37f);
                    Edge(q,q+Y*h,.039f,ash,rail);
                }
                for(int s=-1;s<2;s+=2){
                    B(p.x,p.y+.177f,p.z+s*d*.37f,w*.845f,.032f,.03f,0x776b58,rail);
                    B(p.x+s*w*.415f,p.y+h-.086f,p.z,.044f,.065f,d*.811f,0x514938,rail);
                    B(p.x,p.y+h-.092f,p.z+s*d*.397f,w*.917f,.051f,.03f,0x5c4b36,rail);
                }
                B(p.x,p.y+h-.035f,p.z,w,.07f,d,c,oak);
                B(p.x,p.y+h-.008f,p.z,w+.008f,.019f,d+.008f,Tone(c,1.241f),oak);
            }
            static void Market(){
                Begin("HF   Letters from Hong Kong",2.872f,G(50.46f),50.46f,0);
                Shade(At(.862f,0,-.13f),2.01f,vermilion,2.889f);
                V p=At(-.014f,0,.238f);
                Counter(p,1.087f,.645f,.709f,0x9e743e);

                B(0,.648f,-.098f,.413f,.327f,.019f,bisque,oak);
                for(int s=-1;s<=1;s+=2)Tube(At(.173f*s,.78f,-.092f),At(.211f*s,.714f,-.031f),.0045f,0x725024,oak,6);
                for(int s=-1;s<2;s+=2)Tube(At(.17f*s,.768f,-.109f),At(.17f*s,.768f,-.116f),.008f,tar,rail,6,-1,true);
                Print(40,At(0,.678f,-.115f),.388f,.202f,-Z);
                V letter=p+At(-.212f,.721f,.003f);
                B(letter.x,letter.y,letter.z,.291f,.029f,.158f,bisque,canvas);
                Print(58,letter+Y*.018f,.291f,.161f,Y,X);
                V calc=p+At(.081f,.732f,-.059f);
                B(calc.x,calc.y,calc.z,.134f,.045f,.178f,tar,painted);
                B(calc.x,calc.y+.025f,calc.z+.068f,.115f,.008f,.026f,0x82927c,rail);
                for(int m=0;m<4;m++)for(int n=0;n<5;n++)B(calc.x-.047f+.031f*m,calc.y+.027f,calc.z-.07f+n*.028f,.026f,.012f,.02f,m==3?vermilion:n==4?ash:china,rail);
                V tea=p+At(.389f,.705f,.105f);
                Disc(tea+Y*.152f,.084f,.291f,0xaa3931,painted,18);
                Disc(tea+Y*.312f,.075f,.039f,bisque,painted);
                Disc(tea+Y*.34f,.046f,.03f,alu,rail);
                for(int s=-1;s<2;s+=2)Disc(tea+Y*(.149f+.128f*s),.086f,.015f,antique,brass,22);
                Loop(tea+Y*.187f+X*.086f,X*.047f,Y*.093f,.01f,0x753026,16);
                for(int k=0;k<6;k++){
                    V f=tea+Y*.186f-X*.063f-Z*.061f;
                    V d=At(.702f,0,-.712f)*Sin(k*tau/6)+Y*Cos(k*tau/6);
                    Pod(f+d*.023f,.011f,.014f,.012f,0xffd787,painted,6);
                }
                V cup=tea-X*.194f+Z*.018f;
                Disc(cup+Y*.057f,.054f,.108f,milk,painted);
                Disc(cup+Y*.112f,.055f,.01f,canvasBlue,painted);
                Disc(cup+Y*.118f,.049f,.004f,0x997347,rail);
                Loop(cup-X*.063f+Y*.063f,X*.029f,Y*.034f,.006f,milk);
                Stool(At(-.907f,.002f,.086f),vermilion);
                Stool(At(.494f,.039f,-.699f),jade,.387f);
                RestingFan(At(.494f,.449f,-.699f));
                Stool(At(-.42f,.111f,-1.72f),vermilion);
                Print(57,At(-.42f,.528f,-1.72f),.329f,.227f,Y,X);
                B(-.42f,.51f,-1.72f,.329f,.03f,.226f,milk,canvas);
                // Handwritten account book and a pencil on the end of the table.
                B(-.408f,.726f,.463f,.201f,.028f,.144f,0x53716d,oak);
                B(-.408f,.739f,.46f,.188f,.011f,.139f,0xe3d2ac,canvas);
                for(int u=0;u<7;u++)B(-.411f,.745f,.405f+u*.017f,.171f,.001f,.0013f,0x617572,canvas);
                Tube(At(-.465f,.75f,.427f),At(-.333f,.75f,.506f),.005f,0x4c3826,oak,7,-1,true);
                Finish();
                Begin("HF   Morning stall",-3.199f,G(49.082f),49.082f,80);
                Shade(At(-.379f,0,-.776f),1.9f,canvasBlue,2.842f);
                Counter(V.zero,2.06f,.737f,.877f,0x977450);
                B(0,.513f,.352f,2,.602f,.048f,china,mosaic);
                Board(6,0,.513f,.384f,1.867f,.506f,milk,.023f);
                Steamer(At(-.416f,.889f,.012f));Sauce(At(.511f,.89f,.067f));
                for(int j=0;j<4;j++){
                    V dish=At(.177f,.89f+j*.031f,.148f);
                    Tube(dish,dish+Y*.052f,.074f,milk,painted,18,.13f,true);
                    Disc(dish+Y*.052f,.125f,.006f,0x9ba4a3,canvas,18);
                    Loop(dish+Y*.054f,X*.121f,Z*.121f,.004f,teal,18);
                }
                for(int s=-1;s<2;s+=2)B(.787f+s*.208f,1.057f,-.304f,.031f,.373f,.032f,mahogany,oak);
                Board(32,.787f,1.447f,-.282f,.65f,.843f,dark);
                Stool(At(.123f,.005f,.96f),red);Finish();
                Begin("HF   Green traffic sign",0,G(51.582f),51.582f);
                Tube(At(-2.59f,0,0),At(-2.59f,3.095f,0),.054f,0x244b4b,rail,12);
                B(-2.52f,2.772f,0,1.586f,.528f,.098f,china,signMetal);
                Print(3,At(-2.52f,2.772f,-.058f),1.533f,.475f,-Z);
                B(-2.59f,3.25f,0,.069f,.439f,1.52f,china,signMetal);
                Print(42,At(-2.547f,3.243f,0),1.497f,.403f,X);
                Finish();
            }
            static void RestingFan(V hub){
                V spine=At(.52f,0,.854f).normalized,side=V.Cross(spine,Y);
                V tip(float t)=>hub+spine*(.159f*Cos(t))+side*(.138f*Sin(t))+Y*(.013f*Pow(Sin(t),2));
                Tube(hub-spine*.443f,hub,.009f,0xa76e32,oak,9,.004f,true);
                for(int k=0;k<42;k++){
                    float t=tau*k/42;
                    V left=tip(t),right=tip(t+tau/42);
                    Face(hub-spine*.131f,left,right,Tone(0xeabc6f,.94f+.078f*Sin(12.12f*k)),canvas);
                    Tube(left,right,.0046f,0x905f26,oak,6);
                    Tube(hub-spine*.131f+Y*.002f,left,.0016f,0xa86c37,oak,4);
                }
                Tube(hub-spine*.443f,hub-spine*.393f,.011f,ox,rail,8,.01f,true);
            }
            static void LaneProps(){
                for(int i=0;i<8;i++){
                    float z=new[]{-5.7f,2.53f,9.84f,17.08f,23.46f,31.34f,37.013f,43.53f}[i];
                    int s=i%2==0?1:-1;
                    Begin("HF   Parked "+i,s*(i==1?2.34f:i==4?2.48f:i==7?2.361f:2.423f),G(z)+.006f,z,s*90+R(-7,7));
                    group.rotation=Quaternion.AngleAxis(4.118f,X)*group.rotation;local=group.localToWorldMatrix;
                    if(i==4||i==0)Pedal(jade);
                    else Scooter(Pick(ox,teal,0x292f32,0xe4d6b5,vermilion));
                    Finish();
                }
                Begin("HF   Planters and crates");
                for(int i=0;i<14;i++){
                    int s=i%2==1?-1:1;
                    float z=-9.668f+i*4.153f;
                    if(Abs(z-4.57f)<2||Abs(z-17)<1.2f||i==8||i==11)continue;
                    if(i==4)z+=.91f;
                    if(i==2)z-=.34f;
                    if(i==7)z-=.28f;
                    if(i==10)z-=.63f;
                    GlazePot(At((i==1||i==5?2.428f:2.648f)*s,G(z)+.001f,z),R(.73f,1.104f),i%3==0?jade:oxide,i%4!=1);
                }
                for(int i=0;i<4;i++){
                    float z=4.652f+i*.511f;
                    V p=At(-2.526f,G(z)+.013f,z);
                    Crate(p,i%2==0?red:jade);
                    for(int j=0;j<3;j++)BottleRow(p+At(-.169f,.05f,-.154f+.153f*j),4);
                }
                for(int k=0;k<3;k++){
                    float z=13.198f+k*1.169f;
                    Stool(At(-2.242f,G(z),z),k==1?trim:vermilion);
                }
                Counter(At(-2.517f,G(12.482f),12.482f),.938f,.679f,.669f,0xb4764b);
                Sauce(At(-2.6f,G(12.482f)+.678f,12.482f));
                Finish();
                Begin("HF   Banyans in lane");
                Canopy(At(-2.576f,G(21.817f),21.817f),5.62f,2.21f);
                Canopy(At(2.409f,G(35.247f),35.247f),6.76f,2.69f);
                Finish();
            }
            static void Canopy(V p,float ht,float rad){
                V center=p+Y*(ht*.52f)+X*.109f;
                for(int j=0;j<7;j++){
                    V off=Polar(j*tau/7)*rad;
                    Tube(p+off*.081f,center+off*.047f,.042f,0x4d442e,oak,7,.025f);
                    Tube(p+off*.144f,p+off*.054f+Y*(.417f+.079f*Cos(j)),.059f,0x544834,oak,7,.047f,true);
                }
                Tube(p,center,rad*.082f,0x695439,oak,12,rad*.059f,true);
                for(int i=0;i<13;i++){
                    V v=Polar(2.4f*i);
                    V next=center+v*R(.19f,.38f)*rad+Y*R(.124f,.192f)*ht;
                    V tip=p+Y*ht*(.862f+i*.016f)+v*(rad*R(.51f,.791f));
                    Tube(center-Y*R(0,.364f),next,.101f,0x54483a,oak,8,.047f);
                    Tube(next,tip,.057f,0x615338,oak,8,.016f);
                    int green=Pick(0x396931,0x486826,0x6e842e,0x537a37,0x355b34);
                    Bush(tip,At(.474f,.237f,.422f)*rad,green,224,rad*.542f);
                    Bush(V.Lerp(tip,p+Y*ht,.52f),At(.45f,.321f,.41f)*rad,Tone(green,.82f),165,rad*.61f);
                }
            }
            static void Wires(){
                Begin("HF   Utility lines");
                for(int s=-1;s<=1;s+=2){
                    V prev=default;
                    for(int n=0;n<5;n++){
                        // Put poles at the party walls, clear of the canvas and stair nosings.
                        float z=new[]{-7.205f,6.615f,20.435f,34.255f,45.788f}[n]+(s>0?.27f:0);
                        if(n==3&&s>0)z=33.491f;
                        float setback=n==0?2.408f:n==1?2.54f:n==2?2.552f:n==3?2.444f:2.46f;
                        V p=At(s*setback,G(z),z);
                        Tube(p-Y*.21f,p+Y*6.81f,.119f,0xaca899,stone,13,.079f,true);
                        for(int k=0;k<3;k++){
                            V arm=p+Y*(6.47f-k*.61f);
                            B(arm.x,arm.y,arm.z,1.161f,.062f,.062f,ash,rail);
                            for(int j=-1;j<=1;j++){
                                V knob=arm+X*(j*.49f)+Y*.123f;
                                Disc(knob-Y*.061f,.039f,.163f,milk,painted,9);
                                V off=knob-p;
                                if(n>0)Wire(prev+off,knob,.43f+(j+1)*.083f+k*.093f,k==2?.021f:.012f,tar);
                            }
                        }
                        if(n>0){
                            for(int j=0;j<5;j++)Wire(p+Y*(5.011f+j*.069f),prev+Y*5.03f+X*(j*.051f*s),.397f+.054f*j,j==0?.023f:.009f,tar);
                            for(int j=0;j<3;j++)Wire(p+Y*(5.41f+.08f*j),At(-s*3.181f,p.y+5.675f+j*.16f,z-2.49f-j*1.452f),.762f,.011f,tar);
                        }
                        if(s<0){
                            V baseLight=p+Y*4.29f;
                            Tube(baseLight,baseLight+At(1.273f,.299f,0),.029f,ash,rail);
                            Pod(baseLight+At(1.378f,.315f,0),.294f,.071f,.138f,alu,rail,11);
                            Pod(baseLight+At(1.379f,.264f,0),.223f,.052f,.123f,milk,glow,11);
                        }
                        if(n%2==0&&n!=4){
                            B(p.x+s*.117f,p.y+3.481f,p.z,.241f,.582f,.271f,ash,rail);
                            for(int j=0;j<6;j++)Wire(p+Y*3.47f,p+Y*4.71f+X*(s*.631f)+Z*(j*.227f),.603f,.016f,tar);
                        }
                        prev=p;
                    }
                }
                Finish();
            }
        }
    }
}
