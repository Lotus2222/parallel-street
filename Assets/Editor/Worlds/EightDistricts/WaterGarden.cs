using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Allotments(){
            var seed=Random.state;
            Random.InitState(44143);
            // Separate beds at the cross paths. Tomatoes in the lee of the solar trellis,
            // pollinator beds and fruit trees on the sunny bank.
            for(int s=-1;s<=1;s+=2)for(int j=0;j<5;j++){
                float x=s*(5.73f+j*3.126f);
                if(s>0&&(j==1||j==3)){
                    for(int l=0;l<4;l++){
                        V a=At(x,.024f,61.26f+l*7.188f+(j==3?1.04f:0));
                        Disc(a,.98f,.133f,0x876237,oak,14);
                        Disc(a+V.up*.071f,.889f,.08f,0x51422c,wall,14);
                        float h=R(3.77f,6.14f);
                        LowerTree(a,h,(l+j)%2==0?0x6d8d25:0x43722d);
                        for(int k=0;k<43;k++){
                            int node=k%8;
                            V crown=a+Polar(node*2.399f)*h*(.281f-.0187f*node)+V.up*h*(.554f+.041f*node);
                            V v=crown+Polar(k*4.045f+R(-.46f,.46f))*h*.133f-V.up*R(.122f,.381f);
                            Tube(crown,v,.013f,0x725333,oak,4);
                            Pod(v,.099f,.117f,.098f,Pick(0xee9821,0xeb7813,0xf5c02e),leaf,6);
                        }
                    }
                    continue;
                }
                for(int t=0;t<3;t++){
                    float lo=t==0?59.8f:t==1?69.2f:82.34f;
                    float hi=t==0?65.34f:t==1?78.69f:87.977f;
                    float z=(lo+hi)*.5f,r=(hi-lo);
                    int timber=j%2==0?0xa76e39:0x83502f;
                    B(x,.303f,z,2.291f,.586f,r,timber,oak);
                    B(x,.55f,z,2.038f,.156f,r-.273f,0x57452e,wall);
                    for(int u=-1;u<=1;u+=2){
                        B(x+u*1.101f,.612f,z,.144f,.087f,r+.05f,0xcb9458,oak);
                        for(int k=0;k<=3;k++)
                            B(x+u*1.155f,.33f,lo+.091f+(r-.182f)*k/3,.105f,.664f,.148f,bottle,rail);
                    }
                    int patches=CeilToInt(r);
                    for(int k=0;k<patches;k++)for(int u=-1;u<=1;u+=2){
                        V v=At(x+u*.51f,.642f,lo+(k+.5f)*r/patches);
                        int c=(j+t)%3==0?0x7e9f2a:(j+t)%3==1?0x408247:0x8caa59;
                        float h=R(.141f,.42f);
                        Bush(v+V.up*h,At(.47f,h,.476f),Tone(c,R(.79f,1.21f)),78,1.311f);
                        if(s>0&&j==0||j==4&&k%2==1){
                            int petals=t==0?0xffc438:t==1?0xe86831:0xeacfeb;
                            for(int f=0;f<6;f++){
                                V bud=v+At(R(-.41f,.41f),R(.649f,1.32f),R(-.34f,.34f));
                                Tube(v,bud,.014f,0x587b29,leaf,4);
                                V axis=At(R(-.77f,.6f),R(.17f,1.32f),-1).normalized;
                                V side=V.Cross(axis,V.up).normalized,up=V.Cross(axis,side);
                                float scale=R(.076f,.141f);
                                for(int petal=0;petal<9;petal++){
                                    float angle=petal*tau/9;
                                    V outward=side*Cos(angle)+up*Sin(angle);
                                    V across=V.Cross(axis,outward)*scale*.278f;
                                    V tip=bud+outward*scale*1.251f+axis*.02f;
                                    V root=bud+outward*scale*.748f;
                                    int pc=petal%2==0?petals:Tone(petals,.92f);
                                    Quad(bud,root-across,tip,root+across,pc,leaf);
                                    Quad(bud,root+across,tip,root-across,pc,leaf);
                                }
                                Tube(bud-axis*.029f,bud+axis*.018f,scale*.494f,0x653312,leaf,8,-1,true);
                                Blade(bud-V.up*.472f,At(.255f*u,.146f,-.13f),.087f,0x649638);
                            }
                        }else if(s<0&&j<3&&k%2==0){
                            Tube(v,v+At(-u*.51f,1.66f,0),.027f,0xc49351,oak,6);
                            for(int f=0;f<4;f++){
                                V top=v+At(-u*.137f*f,.179f+.427f*f,0);
                                Bush(top,At(.283f,.35f,.286f),0x54832a,42,1.227f);
                                Pod(top+At(u*.216f,0,-.08f),.074f,.089f,.067f,0xee4f28,leaf,6);
                            }
                        }
                    }
                }
            }
            for(int j=0;j<2;j++)B(0,.04f,j==0?67.25f:80.5f,40,.088f,2.82f,0xd0af7c,path);
            B(0,.128f,78,2.86f,.079f,41,0x409499,180);
            Random.state=seed;
        }

        static void VineHouse(){
            // Glulam ribs, with gaps between strips so that the plants below still see the sky.
            V Point(float u,float z)=>At(-9.03f+4.647f*u,2.383f+2.437f*(1-u*u)+.724f*u,z);
            for(int j=0;j<=6;j++){
                float z=61.11f+j*3.604f;
                for(int s=-1;s<=1;s+=2){
                    V v=Point(s,z);
                    Edge(At(v.x,0,z),v,.175f,0xab7038,oak);
                    Edge(v-V.up*.967f,Point(s*.804f,z),.089f,bottle,rail);
                    if(j==6)continue;
                    Edge(v,v+V.forward*3.604f,.169f,bottle,rail);
                }
                for(int i=-8;i<8;i++){
                    V v=Point(i/8f,z),u=Point((i+1)/8f,z);
                    Edge(v,u,.144f,0xe6bb78,oak);
                    if(j==6)continue;
                    Edge(v,v+V.forward*3.604f,.057f,bottle,rail);
                    if(i%4==0||i>4||(j==1||j==5)&&i>0)continue;
                    V x=(u-v)*.5f,y=V.Cross(V.forward,x).normalized;
                    Box(v+x+y*.109f+V.forward*1.802f,x*.963f,y*.032f,V.forward*1.754f,0x25587a,pvGlass);
                }
                if(j%3==0)continue;
                Fall(Point(1,z)+V.right*.21f,0x547f30,1.692f,8);
            }
        }

        static void GardenBridge(float z,float rise){
            // Each plank spans both stringers. Connect the crowns to the footpath on both sides.
            float Deck(float u)=>.117f+rise*(1-u*u);
            for(int i=-10;i<10;i++){
                float u=i*.1f;
                V p=At(u*3.27f,Deck(u),z),q=At((u+.1f)*3.27f,Deck(u+.1f),z);
                V up=V.Cross(V.forward,q-p).normalized;
                Box((p+q)*.5f-up*.058f,(q-p)*.486f,up*.057f,V.forward*1.221f,i%4==0?0xbf8243:0xa86a37,oak);
                for(int s=-1;s<=1;s+=2){
                    V off=At(0,-.168f,s*1.094f);
                    Edge(p+off,q+off,.146f,bottle,rail);
                    if(i%2!=0)continue;
                    V t=p+off+V.up*1.179f;
                    Edge(p+off,t,.067f,bottle,rail);
                    V end=At((u+.2f)*3.27f,Deck(u+.2f),z)+off+V.up*1.179f;
                    Edge(t,end,.102f,0xce8745,oak);
                    for(int l=1;l<=2;l++)Edge(t-V.up*l*.29f,end-V.up*l*.29f,.031f,bottle,rail);
                    if(i==8)Edge(end-V.up*1.179f,end,.067f,bottle,rail);
                }
            }
        }
        static void WaterGarden(){
            VineHouse();
            GardenBridge(67.25f,.575f);
            GardenBridge(80.5f,.379f);
            for(int s=-1;s<=1;s+=2){
                B(s*1.521f,.186f,78,.253f,.247f,41.23f,porcelain,stone);
                for(int j=0;j<31;j++){
                    float z=R(58,94);
                    if(Abs(z-67.25f)<2||Abs(z-80.5f)<2)continue;
                    V foot=At(s*1.328f,.172f,z);
                    for(int k=0;k<13;k++)
                        Blade(foot,At(R(-.33f,.33f),R(.18f,.92f),R(-.486f,.486f)),.04f,Pick(0x81982e,0x587b31,0x517939));
                    for(int k=0;k<3;k++){
                        V pad=foot+At(-s*R(.14f,.683f),.008f*k,R(-.57f,.57f));
                        Disc(pad,R(.108f,.185f),.014f,Pick(0x86a543,0x387660),leaf,10);
                        if(k==1&&j%3==0)Pod(pad+V.up*.067f,.094f,.071f,.094f,0xffdabd,leaf,7);
                    }
                }
            }
        }
    }
}
