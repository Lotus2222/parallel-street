using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
  static partial class Trio {
    public static partial class Spore {
        const int earth=1110,slab=1111,marquetry=1112,ceramic=1113,lamp=1114,copper=1123;
        static readonly V sx=V.right,sy=V.up,sz=V.forward;
        public static bool Soft(int tag)=>tag==1102||tag==1103||tag==1106||tag>=1130&&tag<=1153||tag>=1170;
        public static void Build(GameObject root){
            var was=mat;var state=Random.state;
            try{
                Random.InitState(1967514);
                Folder("The garden of wakes",root.transform);mat=Surface("Spore");
                Valley();
                SummerFair();
                StartKerbs();
                for(int s=-1;s<=1;s+=2){
                    Market(s,0,-4.46f,8.22f,4.13f);
                    Market(s,1,4.57f,9.76f,s>0?4.822f:4.32f);
                    Market(s,2,s>0?19.15f:18.9f,7.34f,s>0?4.58f:4.91f);
                    Market(s,3,30.2f,5.52f,s>0?4.62f:4.11f);
                    Market(s,4,40.85f,5.07f,s>0?5.61f:4.85f);
                }
                EndKerbs();
                Forest();
                Fungi();
                Garlands();
                Submarine();Tribute();
                Choir();SolarDisc();
                AirSeeds();
                root.SetActive(false);
            }finally{mat=was;Random.state=state;}
        }
        public static float FloorY(float x,float z){
            float along=SmoothStep(0,1,InverseLerp(51.8f,63.4f,z));
            float away=SmoothStep(0,1,InverseLerp(3,10,Abs(x)));
            float rough=(PerlinNoise(x*.27f+140,z*.28f+78)-.5f)*.46f+(PerlinNoise(x*.064f+900,z*.052f)-.39f)*1.23f;
            float y=Lerp(G(z),-7,along);
            float rise=SmoothStep(0,1,InverseLerp(11,27,Abs(x)))+SmoothStep(0,1,InverseLerp(70,100,z));
            return y+Max(away,along)*rough*(1-.78f*along)+rise*(3.7f+rough*5);
        }
        static V Soil(float x,float z,float dy=0)=>new V(x,FloorY(x,z)+dy,z);
        static void SummerFair(){
            // Faded pennants hang above the street. The paper lanterns
            // alternate with the last few hand-painted peace emblems.
            Begin("Spore - the summer fair");
            for(int k=0;k<5;k++){
                float z=new[]{-5,6.35f,18.46f,30.13f,40.74f}[k];
                float high=k%2==0?5.59f:6.24f;
                V Cord(float u){
                    float x=Lerp(-4.98f,4.98f,u);
                    float offset=z+(u-.5f)*(k%2==0?2.16f:-2.68f);
                    return new V(x,G(offset)+high-5.1f*u*(1-u),offset);
                }
                int n=k%2==0?26:19;
                int[] dyes={0xec5c45,0xd9a744,0xf5e4b0,0x46766d,0xf0a294,0xd4cc96};
                for(int j=0;j<n;j++){
                    V a=Cord((float)j/n),b=Cord((j+1f)/n),c=(a+b)*.5f;
                    Tube(a,b,.013f,0x49412a,1162,4);
                    if(k==1||k==3||j%3==1){
                        V bulb=c-sy*(.14f+.061f*Cos(j*1.52f));
                        Tube(c,bulb,.014f,0x342319,1162,4);
                        Tube(bulb,bulb-sy*.08f,.042f,0x2f433a,1162,7);
                        Tube(bulb-sy*.08f,bulb-sy*.145f,.038f,0xffab57,1114,8,.078f);
                        Tube(bulb-sy*.145f,bulb-sy*.224f,.078f,0xffde84,1114,8,.017f,true);
                    }else{
                        V tail=c+sz*.05f*Sin(j*.944f)-sy*(.316f+.115f*Cos(j*1.21f));
                        V mid=c-sy*.17f+sz*.048f;
                        Face(a+sx*.034f,b-sx*.034f,mid,dyes[(j+k)%6],1165);
                        Face(a+sx*.034f,mid,tail,dyes[(j+k)%6],1165);
                        Face(mid,b-sx*.034f,tail,Tone(dyes[(j+k)%6],.84f),1165);
                    }
                }
            }
            Finish();
        }
        static void Valley(){
            Begin("Spore - basin");
            for(int i=-80;i<80;i++)for(int j=-41;j<164;j++){
                float x=i*.74f,z=j*.74f;
                if(Abs(x)<2.02f&&z> -15&&z<50)continue;
                Quad(Soil(x,z,-.053f),Soil(x,z+.74f,-.053f),Soil(x+.74f,z+.74f,-.053f),Soil(x+.74f,z,-.053f),0x425e41,earth);
            }
            B(0,-10.5f,40,342,1,244,0x315b42,earth);
            // The old stone paving dissolves into a carpet of spores at the lip.
            for(int j=-18;j<52;j++)Quad(Soil(-3.1f,j),Soil(-3.1f,j+1),Soil(3.1f,j+1),Soil(3.1f,j),0x514c38,earth);
            for(int j=-22;j<63;j++)for(int i=-3;i<=3;i++){
                float z=j*.827f+.39f+(i%2)*.32f;
                if(z>51.7f)continue;
                float x=i*.65f+.105f*Sin(z*.53f);
                float w=R(.307f,.322f),l=R(.396f,.409f),cut=R(.038f,.16f);
                if(Abs(i)==3){if(R()<.29f)continue;x+=R(-.02f,.16f)*Sign(i);}
                int stone=Tone(Pick(0x938771,0x948a6c,0x777760,0x8b8463,0x7c8271),R(.85f,1.1f));
                V centre=Soil(x,z,R(.009f,.019f));
                V Pav(float a,float b)=>Soil(x+a,z+b,centre.y-G(z)+R(-.005f,.004f));
                V[] ring={Pav(-w,-l+cut),Pav(-w,l-cut),Pav(-w+cut,l),Pav(w-cut,l),Pav(w,l-cut),Pav(w,-l+cut),Pav(w-cut,-l),Pav(-w+cut,-l)};
                for(int a=0;a<8;a++){
                    V b=ring[a],c=ring[(a+1)%8],bb=V.Lerp(b,centre,.042f)+sy*.009f,cc=V.Lerp(c,centre,.042f)+sy*.009f;
                    Face(centre+sy*.009f,bb,cc,stone,slab);
                    Quad(bb,b,c,cc,Tone(stone,.78f),slab);
                }
            }
            Finish();
            Begin("Spore - overgrown belvedere");
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<8;j++){
                    float z=36.3f+j*2.22f;
                    V a=Soil(s*3.22f,z);
                    Tube(a-sy*.14f,a+sy*.81f,.153f,0x54736b,ceramic,9,.101f,true);
                    Tube(a+sy*.79f,a+sy*.895f,.167f,0xc49146,copper,10,.079f,true);
                    if(j>0){
                        var b=Soil(s*3.22f,z-2.22f);
                        Tube(a+sy*.77f,b+sy*.77f,.051f,0x916344,copper);
                        Wire(a+sy*.57f,b+sy*.57f,.31f,.031f,0x447456);
                    }
                }
            }
            for(int j=0;j<=9;j++){
                float x=(j-4.5f)*.72f;
                var a=Soil(x,52);
                Tube(a-sy*.28f,a+sy*.32f,.094f,0x537761,ceramic,9,.062f,true);
                if(j>0)Tube(a+sy*.31f,a+sy*.31f-sx*.72f,.046f,0xb79545,copper);
            }
            Finish();
        }
    }
  }
}
