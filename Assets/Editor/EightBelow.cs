using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Uphill(int i){
            int c=trim[i];
            for(int s=-1;s<=1;s+=2){
                B(5.51f*s,5.23f,.256f,.41f,7.548f,.571f,c,stone);
                if(i==0||i==6||i==7){
                    for(int f=0;f<2;f++){
                        float y=2.69f+3.16f*f;
                        float x=(i==6?2.66f:3.09f)*s;
                        B(x,y,.481f,4.48f,.217f,1.386f,c,stone);
                        B(x,y+.818f,1.179f,4.462f,.079f,.075f,c,rail);
                        for(int k=-6;k<=6;k++)B(x+k*.36f,y+.424f,1.179f,.041f,.783f,.047f,c,rail);
                        if(i==6||i==7)Bush(At(x,y+.624f,1.01f),At(1.949f,.47f,.487f),0x51712f,97,1.29f);
                    }
                }
            }
            if(i==3){
                B(0,9.132f,-.406f,14.37f,.338f,4.27f,c,rail);
                for(int j=-2;j<=2;j++)Capsule(At(j*2.866f,10.651f,1.54f),true,4+j);
                B(0,12.113f,-.406f,14.37f,.217f,4.27f,c,rail);
            }
            if(i==1)for(int k=-3;k<=3;k++)ArcBand(At(3.19f*k,9.17f,.21f),1.595f,2.149f,.224f,.41f,paper,wall);
        }
        static void Footings(int i){
            var seed=Random.state;
            // Give each shared footfall a physical cause.
            if(i==6){
                V f=At(0,-.072f,1),up=At(0,1,.072f);
                for(int j=0;j<20;j++){
                    V position=P(0,28.1f+.2f*j,.014f);
                    Box(position,V.right*2.012f,up*.017f,f*.097f,Tone(0xbb854f,R(.81f,1.068f)),oak);
                    for(int k=-1;k<=1;k+=2){
                        V bolt=position+At(1.814f*k,.016f,0);
                        Tube(bolt,bolt+up*.006f,.018f,0x676e5d,brass,7,-1,true);
                    }
                }
            }
            if(i==3){
                for(int q=0;q<3;q++){
                    float z=5.5465f+11.83f*q,y=G(z)+6.153f;
                    for(int s=-1;s<=1;s+=2){
                        B(0,y+.412f,z+s*.81f,11.989f,.087f,.076f,lead,rail);
                        for(int k=-4;k<4;k++){
                            float x=k+.5f;
                            B(x,y-.26f,z+s*.756f,.959f,.183f,.173f,0x748287,rail);
                            B(x,y-.348f,z+s*.74f,.627f,.049f,.138f,0xfbd084,glow);
                        }
                        Tube(At(-5.67f,y-.269f,z+s*.451f),At(5.67f,y-.269f,z+s*.451f),.086f,terracotta,rail);
                    }
                }
            }
            // Only the wild path carries gravel and roots. Keep the asphalt unobstructed.
            if(i==7)for(int j=0;j<524;j++){
                float x=R(-2.406f,2.406f),z=R(-13,51.74f);
                float r=R(.023f,.172f)*Lerp(.31f,1,Abs(x)*.44f);
                Pod(P(x,z,.002f),r,.296f*r,r*.74f,Pick(0x977951,0x92785d,0x6f673c,0x5f572f),stone,6);
            }
            if(i==0||i==6||i==7)for(int j=0;j<156;j++){
                int s=j%2==0?1:-1;
                float z=R(-12,51),x=s*R(1.35f,2.484f);
                V v=P(x,z,.021f),d=Polar(R(0,tau))*R(.053f,.152f),b=V.Cross(d,V.up)*.34f;
                int c=Pick(0x676532,0x989341,0x586b37);
                Face(v-d*.51f,v+b,v+d*.49f+V.up*.007f,c,leaf);
                Face(v-d*.51f,v-b,v+d*.49f+V.up*.007f,Tone(c,.72f),leaf);
            }
            Random.state=seed;
        }
        static void Beyond(int i){
            var seed=Random.state;
            Random.InitState(88231+i);
            if(i==0){
                // Outbuildings overlap the foot of the tower and taper into a tree belt.
                B(0,.065f,98,86,.134f,23,0x888057,path);
                for(int s=-1;s<=1;s+=2){
                    float x=s*7.67f;
                    B(x,2.046f,105,8.942f,4.092f,9.52f,s==1?0x9f704d:0xa37658,brickwork);
                    B(x,4.148f,105,9.376f,.343f,10.18f,0x565b4c,slate);
                    for(int j=-2;j<=2;j++){
                        B(x+1.602f*j,2.641f,100.223f,1.339f,1.19f,.174f,0x304443,pane);
                        B(x+1.602f*j,2.641f,100.105f,1.416f,.081f,.108f,0xc8a687,rail);
                        LowerTree(At(s*11.98f+j*4.26f,.061f,118+3.24f*j),R(6.72f,12.09f),0x666b37);
                    }
                    for(int j=0;j<6;j++){
                        float u=s*(2.86f+1.818f*j);
                        B(u,1.061f,93.92f,.281f,2.123f,.281f,0x8e5a41,brickwork);
                        B(u,2.123f,93.92f,.444f,.17f,.336f,0xb6ac93,stone);
                        B(u+.91f*s,.668f,93.92f,1.82f,1.33f,.156f,0xbb9d70,wall);
                    }
                }
                // Service ladder, guard cage and gallery around the old water tower.
                V foot=At(1,0,117);
                for(int j=0;j<36;j++){
                    V v=Polar(j*tau/36);
                    Tube(foot+v*5.331f+V.up*26.49f,foot+v*5.331f+V.up*27.96f,.066f,lead,rail,6);
                    if(j%3==0)Tube(foot+v*1.779f+V.up*21,foot+v*5.239f+V.up*23.911f,.115f,0xd8b696,stone);
                }
                for(int j=0;j<2;j++)Loop(foot+V.up*(27.147f+j*.793f),V.right*5.331f,V.forward*5.331f,.062f,lead,44);
                for(int j=-1;j<=1;j+=2)B(1.394f+j*.412f,10.642f,115.141f,.107f,21.264f,.09f,lead,rail);
                for(int k=0;k<43;k++)B(1.394f,k*.49f,115.128f,.872f,.092f,.08f,lead,rail);
                for(int j=-2;j<=2;j++)if(j!=0){
                    float x=j*2.044f;
                    B(x,1.347f,79.662f,.251f,2.718f,.277f,bottle,rail);
                    WallLamp(At(x,2.674f,79.46f),lead,true);
                }
            }
            if(i==1){
                for(int s=-1;s<=1;s+=2){
                    // Pool ladders with rolled ends, inset lane lights and shower roses.
                    B(s*11.026f,.257f,83,.214f,.316f,64,0x7dcbd1,tiles);
                    for(int j=0;j<6;j++){
                        float z=59+8*j;
                        V head=At(11.23f*s,4.142f,z);
                        Disc(head,.398f,.351f,0x98bcbd,rail,13);
                        Disc(head-V.up*.222f,.358f,.074f,0xe1fff8,glow,14);
                        B(s*10.966f,.182f,z,.191f,.227f,1.736f,creamLight,glow);
                        if(j%2==0)continue;
                        for(int k=-1;k<=1;k+=2)ArcBand(At(s*11.166f,.411f,z+k*.522f),.748f,.948f,.102f,.126f,paper,rail);
                        for(int k=0;k<3;k++)B(s*10.422f,.142f*k+.059f,z,.129f,.079f,1.171f,paper,rail);
                    }
                }
                for(int l=-1;l<=1;l+=2){
                    V last=At(-24,2.439f,86+l*3.094f);
                    for(int j=0;j<=26;j++){
                        V p=At(-24+j*1.231f,1+j*.713f,86+l*3.094f);
                        Tube(p,p+V.up*1.439f,.041f,0xdd7169,rail,6);
                        if(j>0)Tube(last,p+V.up*1.439f,.073f,paper,rail,8);
                        last=p+V.up*1.439f;
                    }
                }
            }
            if(i==6){
                for(int s=-1;s<=1;s+=2){
                    B(s*1.52f,.194f,78,.264f,.26f,41.23f,porcelain,stone);
                    for(int j=0;j<4;j++){
                        float z=64+j*9;
                        for(int k=-2;k<=2;k++)B(k*1.461f,.852f,z+s*1.212f,.096f,1.061f,.128f,0x345846,rail);
                        B(0,1.338f,z+s*1.212f,6.473f,.094f,.141f,0x87552e,oak);
                        B(0,.921f,z+s*1.212f,6.473f,.041f,.049f,bottle,rail);
                        for(int k=0;k<5;k++)B(0,.473f,z+s*(.133f+.264f*k),6.873f,.042f,.243f,k%2==0?0x8d6439:0xa87547,oak);
                    }
                    for(int k=0;k<5;k++){
                        float z=62+k*5.252f;
                        ArcBand(At(8.856f*s,.37f,z),4.37f,3.98f,.128f,.175f,porcelain,rail);
                        if(k==4)continue;
                        for(int t=-1;t<=1;t++)B(8.856f*s+t*3.086f,t==0?4.35f:3.186f,z+2.625f,.103f,.123f,5.273f,bottle,rail);
                    }
                }
            }
            Random.state=seed;
        }
    }
}
