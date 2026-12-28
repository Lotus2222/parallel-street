using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Sunrise {
        const float wharf=tide+2.315f;
        static void SouthBasin(){
            Begin("IS Escalier de la cale");
            Landing();
            Finish();
            Dory(-16.15f,-10.89f,101,.94f);
            Dory(-8.26f,-9.57f,56,.81f);
            Begin("IS Quai du phare");
            const float edge=-21.8f,lightX=-39.6f;
            B(-54,(tide+wharf-.6f)*.5f,edge-1.6f,71,wharf-tide+.6f,3.2f,0x66696a,stone);
            for(int j=0;j<32;j++){
                float x=corner-1.05f-2.1f*j;
                if(Abs(x-lightX)<4.5f)continue;
                B(x,wharf,edge,2.09f,.236f,.55f,Tone(0xafa793,R(.88f,1.05f)),stone);
                if(j%2==0){
                    B(x,tide+.92f,edge+.17f,.23f,3.52f,.261f,0x514437,timber);
                    B(x,wharf+.14f,edge+.17f,.249f,.163f,.28f,iron,metal);
                }
                if(j%5==0)Lamp(new V(x-.87f,wharf,edge-.64f));
            }
            for(int j=0;j<8;j++){
                float x=-23.93f-j*9.02f;
                float h=j==2?3.72f:R(4.25f,7.1f);
                Warehouse(x,wharf,-31.86f-R(0,1.45f),4.29f,h,false);
            }
            for(int j=0;j<12;j++){
                float x=-14.4f-j*6.39f,z=R(-54,-45),h=R(7,14);
                Warehouse(x,wharf,z,3.16f,h,false);
                B(x+1.68f,wharf+h+.79f,z,.726f,4.47f,.81f,0x865d4e,stone);
            }
            Finish(false);
            Lugger(-28.44f,-19.57f,85,.87f,false);
            Lugger(-52.69f,-18.49f,-95,.93f,true);
            Lugger(-72.44f,-18.95f,94,.9f,false);
            LightHouse(lightX,edge);
        }
        static void Landing(){
            const float topX=-5.29f,run=.297f,low=tide+1.097f,depth=1.848f;
            const int count=32;
            const float rise=(terrace-low)/count;
            float z=crest+depth*.5f;
            V start=new V(topX,terrace,crest+depth-.113f);
            V end=start-East(count*run)-Up(count*rise);
            void Step(float x,float y,float width,int color){
                // A shared vertical face avoids a bevel from every tread down to the tide.
                PlainBox(new V(x,(y+tide-.46f)*.5f,z),East(width*.5f),Up((y-tide+.46f)*.5f),North(depth*.5f),0x686765,stone);
                B(x,y-.05f,z+.042f,width-.003f,.126f,depth+.1f,color,stone);
            }
            Step(topX+.968f,terrace,1.936f,0xb4a998);
            Step(end.x-1.635f,low,3.27f,0x7d776c);
            for(int j=1;j<=count;j++){
                Step(topX-(j-.5f)*run,terrace-j*rise,run,Tone(0xb7ad9a,R(.82f,1.09f)*(1-.21f*j/count)));
            }
            float front=crest+depth;
            B(-10.71f,tide+.18f,front,14.69f,.55f,.062f,0x455557,stone);
            foreach(float x in new[]{-17.65f,-15.06f,-11.24f,-6.88f}){
                V p=new V(x,tide-.42f,front+.153f);
                Tube(p,p+Up(1.77f),.152f,tar,timber,10,.13f,true);
                Tube(p+Up(1.61f),p+Up(1.718f),.144f,iron,metal,10);
            }
            V left=start+East(1.82f);
            V[] chain={left-North(depth-.086f),left,start,end,end-East(3.1f),end-East(3.1f)-North(depth-.086f)};
            for(int j=1;j<chain.Length;j++){
                V a=chain[j-1],b=chain[j];
                int posts=j==3?8:1;
                for(int k=0;k<posts;k++){
                    V p=V.Lerp(a,b,(float)k/posts);
                    Tube(p-Up(.23f),p+Up(.911f),.04f,iron,metal);
                }
                if(j!=4)foreach(float y in new[]{.44f,.87f})Tube(a+Up(y),b+Up(y),.034f,iron,metal);
            }
            Tube(chain[5]-Up(.1f),chain[5]+Up(.91f),.04f,iron,metal);
        }
        static void LightHouse(float x,float z){
            Begin("IS Feu du bassin",x,wharf,z);
            const int ochre=0x9e4432,white=0xe8d9b7;
            void Band(float y,float top,float r,float end,int c,int k=stone,int sides=28){
                Tube(Up(y),Up(top),r,c,k,sides,end,true);
            }
            Band(-3.29f,-1.79f,4.71f,4.69f,0x414d4c);
            Band(-1.79f,.061f,4.69f,4.43f,0x786c5c);
            Band(.06f,.29f,4.6f,4.6f,cream);
            Band(.28f,.978f,2.48f,2.34f,0x8e8070);
            Band(.975f,1.37f,2.35f,2.04f,cream);
            Band(1.37f,9.51f,2.04f,1.567f,white);
            Band(9.51f,11.72f,1.567f,1.432f,ochre);
            Band(11.72f,12.28f,1.44f,2.06f,cream);
            Band(12.28f,12.55f,2.166f,2.166f,iron,metal);
            Band(12.55f,13.12f,1.207f,1.207f,ochre,metal,12);
            Band(13.12f,14.34f,1.03f,1.03f,0xefbe7d,lit,12);
            Band(14.34f,14.49f,1.32f,1.32f,iron,metal);
            Band(14.49f,15.14f,1.28f,.36f,ochre,metal);
            Band(15.14f,15.49f,.366f,.126f,iron,metal);
            Band(15.49f,16.15f,.054f,.042f,iron,metal);
            for(int k=0;k<12;k++){
                V ray=Polar(k*PI/6);
                Tube(Up(12.39f)+ray*2.036f,Up(13.36f)+ray*2.036f,.038f,iron,metal,6);
                Tube(Up(12.96f)+ray*1.033f,Up(14.38f)+ray*1.033f,.073f,iron,metal,6);
                Tube(Up(11.33f)+ray*1.41f,Up(12.32f)+ray*2.01f,.098f,iron,metal,6);
            }
            foreach(float y in new[]{12.88f,13.352f})
                Loop(Up(y),East(2.036f),North(2.036f),.037f,iron,28);
            for(int i=0;i<3;i++){
                float y=2.33f+i*2.79f;
                V n=Polar(.58f),along=V.Cross(n,V.up);
                V centre=n*(2.1f-.058f*y)+Up(y);
                Box(centre,along*.304f,Up(.638f),n*.092f,iron,timber);
                Box(centre+n*.087f,along*.031f,Up(.627f),n*.021f,cream,timber);
                Box(centre-Up(.65f),along*.411f,Up(.074f),n*.18f,cream,stone);
            }
            Finish(false);
        }
    }
}
