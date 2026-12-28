using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Sunrise {
        // Keep the crest on the shared street's end stop. All six houses,
        // the pavement and the outward return stand on the same quay.
        const float terrace=1.49f, crest=-13.94f, corner=-18.5f, back=-29.2f;
        static void TerraceWall(){
            const float bottom=tide-.8f, right=25;
            B((corner+right)*.5f,(bottom+terrace)*.5f,(back+crest)*.5f,
                right-corner,terrace-bottom,crest-back,0x68645f,stone);
            B(.46f,1.194f,crest,7.87f,.492f,.209f,0xaba18f,stone);
            V edge=new V(corner,terrace,crest);
            void Ashlar(V origin,V along,V normal,float width){
                for(int row=0;row<13;row++){
                    float y=-.319f-row*.527f;
                    int color=row>=10?0x394e4c:row>=8?0x525a56:0x817869;
                    for(float a=-(row%2)*.585f;a<width;a+=1.17f){
                        float lo=Max(0,a),hi=Min(width,a+1.17f);
                        float wave=Sin(a*19.1f+row*5.31f);
                        Box(origin+along*((lo+hi)*.5f)+Up(y)+normal*.021f,along*((hi-lo)*.5f-.008f),
                            Up(.257f),normal*(.049f+.012f*wave),Tone(color,1+.138f*wave),stone);
                    }
                }
                for(int k=0;k<4;k++){
                    if(normal==V.forward&&k>=2)continue; // Keep the stair flight clear.
                    V p=origin+along*(.29f+k*(width-.58f)/3);
                    Box(p-Up(3.63f)+normal*.107f,along*.282f,Up(3.54f),normal*.218f,0x615e58,stone);
                    Box(p-Up(.41f)+normal*.13f,along*.35f,Up(.128f),normal*.241f,0xada08a,stone);
                    V hook=p-Up(1.44f)+normal*.346f;
                    Tube(hook-normal*.04f,hook+normal*.15f,.081f,iron,metal,9,-1,true);
                    Loop(hook+normal*.108f-Up(.192f),along*.185f,Up(.211f),.036f,iron,16);
                }
            }
            Ashlar(edge,V.right,V.forward,-3.28f-corner);
            Ashlar(edge,V.back,V.left,crest-back);
            // A paved lip and open rail mark the physical limit of travel.
            // Leave a gate above the stairs, just beyond the street's seawall.
            Railing(edge+East(.17f)-North(.133f),V.right,13.04f,5);
            Railing(new V(-3.52f,terrace,crest-.133f),V.right,7.62f,3);
            Railing(edge+East(.17f)-North(.133f),V.back,14.82f,5);
            foreach(float x in new[]{-16.78f,-8.61f,-3.03f,3.37f}){
                B(x,terrace+.123f,crest-.63f,.53f,.301f,.535f,cream,stone);
                Lamp(new V(x,terrace+.261f,crest-.63f));
            }
        }
        static void Railing(V start,V along,float length,int bays){
            V normal=V.Cross(along,V.up);
            float pitch=length/bays;
            for(int j=0;j<=bays;j++){
                V p=start+along*(j*pitch);
                if(j>0||along!=V.back){
                    B(p.x,p.y+.427f,p.z,.183f,.966f,.18f,iron,metal);
                    Tube(p+Up(.89f),p+Up(.957f),.143f,0xb8935d,metal,8,.12f,true);
                    Tube(p+Up(.957f),p+Up(1.091f),.105f,iron,metal,8,.017f,true);
                }
                if(j==bays)break;
                V mid=p+along*(pitch*.5f);
                Box(mid,along*(pitch*.5f-.008f),Up(.089f),normal*.247f,cream,stone);
                for(int k=0;k<=1;k++)
                    Box(mid+Up(.191f+k*.652f),along*(pitch*.5f),Up(.028f),normal*.044f,iron,metal);
                for(int k=1;k<14;k++){
                    V c=p+along*(k*pitch/14);
                    Tube(c+Up(.184f),c+Up(.852f),.017f,iron,metal,5);
                    if(k%2==1)Loop(c+Up(.516f),along*(pitch/14),Up(.209f),.012f,iron,10);
                }
            }
        }
        static void UpperTown(){
            // Draw the layout first. Details can vary without reseeding the
            // trees, sails or silhouette across the northern basin.
            var plots=new (float z,float height,int wall)[6];
            for(int i=0;i<plots.Length;i++)plots[i]=(-19.08f-R(0,.76f),R(7,12),Pick(0xc6b7a0,0xb78268,0xc1bba9));
            var harbourSeed=Random.state;
            int[] shutters={0x5c5145,0x576863,0x345452,0x5c4641,0x405962,0x4e655c};
            for(int i=0;i<plots.Length;i++){
                var site=plots[i];
                bool cafe=i==2;
                Begin("IS Place des pilotes "+i,(i-2)*6.7f,terrace,site.z);
                int floors=i==0?2:cafe||site.height>9.5f?3:2;
                int side=i==0?-1:i==plots.Length-1?1:0;
                Frontage(0,3.35f,floors,cafe?0xd5bc97:i==1?0xb78973:site.wall,shutters[i],side,cafe);
                if(cafe){
                    Bistro(new V(-1.79f,0,2.24f));
                    Bistro(new V(1.79f,0,2.24f));
                }
                foreach(int sign in new[]{-1,1})Planter(new V(2.97f*sign,0,1.04f));
                Finish();
            }
            Tree(3,-4.52f,-16.09f);
            Tree(4,-14.94f,-15.97f);
            Random.state=harbourSeed;
        }
        static void Planter(V p){
            const int clay=0x97583f;
            Tube(p,p+Up(.469f),.191f,clay,stone,12,.303f,true);
            Tube(p+Up(.396f),p+Up(.502f),.324f,0xab7354,stone,12,-1,true);
            for(int j=0;j<30;j++){
                V u=Polar(j*2.4f);
                V a=p+Up(.49f)+u*.056f,b=a+u*R(.16f,.376f)+Up(R(-.024f,.347f));
                V v=V.Cross(u,V.up)*.094f;
                int c=Pick(0x52634a,0x63724a,0x394c3f);
                Quad(a,V.Lerp(a,b,.69f)+Up(.111f)-v,b,V.Lerp(a,b,.54f)+v+Up(.083f),c,leaves);
                if(j%3!=0)continue;
                V head=b+Up(.132f);
                Tube(a,head,.008f,c,leaves,4);
                for(int k=0;k<4;k++){
                    V q=head+Polar(k*PI*.5f)*.049f;
                    Face(q-v*.52f,q+Up(.109f),q+v*.68f,Pick(0xcb644e,0xe5896d,0x9d403e),leaves);
                }
            }
        }
    }
}
