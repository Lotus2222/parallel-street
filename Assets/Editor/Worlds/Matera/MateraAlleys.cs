using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Matera {
        static void Alleys(){

            // Stone ledges form the roofs of the chambers below. The lane
            // keeps its original, uninterrupted 7.2 percent downhill grade.
            Begin("MT   Substratum");
            B(0,-16.58f,18,30,25.442f,68.32f,basalt,Tufa);
            for(int side=-1;side<=1;side+=2){
                Box(new V(side*10.49f,G(18.5f)-1.18f,18.5f),X*4.63f,Y*1.146f,new V(0,G(33.5f),33.5f),umber,Pavement);
            }
            Finish();
            // Side, number, position down the street, setback, frontage,
            // eaves, stone, footprint (house/stair/cave), upper storey.
            Court(1,0,-6.43f,4.21f,10.04f,4.69f,0xbca384,2,true);
            Court(1,1,3.57f,3.93f,8.98f,3.87f,0xe9d2a9,0,true);
            Court(1,6,10.285f,5.18f,4.32f,3.77f,0xcbad88,1,true);
            Court(1,2,16.82f,4.32f,6.94f,4.21f,0xe6cda2,0,false);
            Court(1,3,22.74f,6.21f,5.64f,4.32f,0xdac8ae,2,true);
            Court(1,4,29.44f,3.76f,7.921f,3.67f,0xe6ceb0,0,true);
            Court(1,5,37.34f,5.29f,7.7f,3.83f,0xe5d8c7,1,true);
            Court(1,7,44.61f,5.184f,6.97f,4.236f,0xc5af8a,2,false);
            Court(-1,0,-8.54f,5.18f,9.2f,3.84f,0xbda37c,1,true);
            Court(-1,1,1.74f,4.47f,9.87f,4.52f,0xc7a985,2,true);
            Court(-1,2,10.26f,3.739f,7.22f,3.91f,0xd2b48f,0,true);
            Court(-1,3,16.824f,4.753f,6.78f,4.22f,0xedddc5,2,false);
            Court(-1,6,24.05f,5.28f,7.8f,3.91f,0xd9c3a0,1,true);
            Court(-1,4,31.286f,4.21f,6.64f,4.16f,0xceb588,0,false);
            Court(-1,5,37.93f,4.8f,6.78f,4.49f,0xbf9e79,2,true);
            Court(-1,7,44.528f,6.748f,6.72f,3.972f,0xeddfbb,0,false);
            for(int s=-1;s<=1;s+=2)Hillside(s);
            Archway();
            Gate();
            Lookout();
            Begin("MT   Threads above the courtyards");
            Wire(new V(3.88f,5.74f,1),new V(-4.71f,4.72f,6.53f),.55f,.012f);
            Wire(new V(-4.4f,4.83f,6.57f),new V(-3.63f,4.41f,12.96f),.248f,.016f);
            Wire(new V(-3.64f,4.43f,12.94f),new V(4.75f,4.086f,15.24f),.156f,.012f);
            V hookA=new V(-3.14f,4.124f,24.53f),hookB=new V(-3.36f,3.442f,31.91f);
            Edge(hookA,new V(-5.42f,4.124f,24.53f),.041f,wrought,Iron);
            Tube(hookB-Y*1.728f,hookB+Y*.084f,.034f,wrought,Iron,8);
            Edge(hookB-Y*1.69f,new V(-4.33f,1.752f,31.91f),.047f,wrought,Iron);
            Laundry(hookA,hookB);
            Wire(new V(3.71f,3.656f,29.27f),new V(-4.67f,4.11f,37.2f),.55f,.012f);
            Finish();
        }
        static void Hillside(int s){
            // The deepest court ends at 6.21 + 2.83 m. Keep both the
            // backing mass and its eroded skin behind every recessed door.
            Begin("MT   Strata "+s,s*10.21f,0,17,-90*s);
            for(int j=0;j<10;j++){
                float z=-12.4f+j*6.26f;
                float x=(z-17)*s,h=R(5.5f,8.83f)-Max(0,z-35)*.26f;
                V p=new V(x,G(z),0);
                B(x,p.y+h*.5f-1,-2,6.41f,h+2,4,Tone(0xb9a686,R(.77f,1.08f)),Tufa);
                Crag(p-Y*.62f,6.73f,h+.816f,R(1,2.4f),0xd0b892,true);
                if(z>39)continue;
                float roof=R(2.32f,4.61f);
                V deck=p+Y*(h-.483f)+Z*R(-2.17f,-.327f);
                int c=Pick(0xcab490,0xdad2be,0xcbb2a3,0xb89872);
                Stone(deck+Y*(roof*.5f)-Z*2.57f,6.23f,roof,5.14f,c,Stucco);
                for(int i=-1;i<=1;i++)Aperture(deck+X*i*1.855f+Y*1.406f,j%4==0&&i==-1,false,.735f,1.14f);
                Roof(deck+Y*roof,6.38f,5.14f,c,j%3==1);
            }
            Finish();
            foreach(float centre in s<0?new[]{-3.52f,19.8f,34.93f}:new[]{-1.18f,25.47f,40.95f}){
                float seam=s<0?(centre<0?-3.13f:centre<30?19.567f:34.57f)
                              :(centre<0?-1.41f:centre<30?25.32f:41.47f);
                float w=s<0?(centre<0?1.43f:centre<30?.933f:.79f)
                            :(centre<0?1.42f:centre<30?.825f:.73f);
                Begin("MT   Outcrop "+s+" "+RoundToInt(centre*10),s*4.04f,G(seam),seam,-90*s);
                B(0,2.72f,-2.19f,w,7.73f,4.22f,0xb79a75,Tufa);
                Crag(-Y*.63f,w+.128f,7.53f,.673f,0xc2a17a);
                Cactus(new V(0,6.587f,-.557f),Min(1.26f,w*1.24f));
                Finish();
            }
            float mid=s>0?22.5f:44;
            Begin("MT   Cistern court "+s,s*3.04f,G(mid),mid,-90*s);
            for(int j=0;j<6;j++){
                float x=(j-2.5f)*.58f;
                V a=new V(x,G(s*x),0);
                Cut(a+Y*.346f,.581f,1.052f,.319f,Tone(chalk,R(.84f,1.036f)));
                Cut(a+Y*.918f,.578f,.109f,.399f,Tone(cream,R(.79f,1.01f)),Stucco);
            }
            Finish();
        }
        static void Archway(){
            Begin("MT   Arco del vicinato",0,G(12.53f),12.53f,180);
            Vault(V.zero,9.12f,3.076f,2.334f,6.04f,1.451f,0xc5ae8d,true);
            Moulding(Y*2.334f-Z*1.451f,3.076f,.255f,chalk,25);
            Cut(Y*6.063f-Z*.714f,9.53f,.194f,1.778f,cream);
            Cut(Y*6.385f-Z*.023f,9.28f,.584f,.321f,chalk);
            Cut(Y*6.684f-Z*.023f,9.38f,.119f,.46f,cream);
            Rail(new V(-4.29f,6.132f,-1.33f),new V(4.29f,6.132f,-1.33f),.861f);
            for(int i=-2;i<=1;i++)Geranium(new V(i*.51f+.714f,6.747f,-.072f),R(.71f,1.093f));
            V icon=new V(.02f,5.945f,.213f);
            Cut(icon,.532f,.582f,.153f,chalk,Stucco);
            Cut(icon+Z*.103f,.088f,.427f,.061f,umber,Stucco);
            Cut(icon+Z*.104f+Y*.078f,.296f,.077f,.059f,umber,Stucco);
            Light(new V(3.348f,2.731f,.148f),1.07f);
            Finish();
        }
        static void Gate(){
            Begin("MT   Porta della roccia",0,G(-13.8f),-13.8f);
            Vault(V.zero,18.14f,2.225f,1.71f,5.637f,4.2f,0xb99c72);
            for(int j=0;j<9;j++){
                float z=-.276f-.463f*j;
                Cut(new V(0,.143f*j,z),4.446f,.273f,.514f,Tone(chalk,R(.76f,1)));
            }
            Door(new V(0,1.242f,-4.186f),2.21f,1.97f,0x553629);
            Pool(new V(-1.87f,2.21f,-1.215f),1.38f);
            for(int s=-1;s<=1;s+=2){
                Crag(new V(s*5.726f,-.47f,.018f),5.81f,6.78f,1.15f,0xc19f72);
                Light(new V(2.59f*s,2.461f,.174f),1.22f);
            }
            Stone(new V(0,7.317f,-3.07f),11.34f,3.872f,5.12f,0xd6bea2,Stucco);
            for(int j=-2;j<=2;j++)Aperture(new V(2.163f*j,7.11f,-.494f),j==1);
            Balcony(new V(.09f,6.22f,-.461f),6.66f,true);
            Roof(new V(0,9.271f,-.52f),11.46f,4.98f,0xbca481,true);
            Finish();
        }
        static void Lookout(){
            Begin("MT   Belvedere",0,G(52),52.012f);
            Stone(-Y*1.16f,29,3.36f,.353f,0xc2a680);
            for(int j=-15;j<=15;j++){
                Cut(new V(j*.888f,.546f,0),.885f,.136f,.448f,Tone(chalk,R(.81f,1.07f)),Stucco);
            }
            for(int s=-1;s<=1;s+=2){
                float x=s*3.795f;
                Cut(new V(x,.26f,-.972f),.792f,1.656f,.791f,0xba9673);
                Cut(new V(x,1.129f,-.972f),.923f,.167f,.917f,cream);
                Cut(new V(x,.216f,-2.776f),.421f,1.176f,4.16f,0xd7c19f);
                Cut(new V(x,.84f,-2.776f),.522f,.136f,4.297f,cream);
                // The lane already rises 34 cm here. Lift both pots clear
                // of the paving and leave space beside the parapet cap.
                Cut(new V(s*3.428f,.168f,-4.739f),1.243f,.721f,1.374f,umber);
                Cut(new V(s*3.428f,.541f,-4.739f),1.316f,.092f,1.423f,chalk);
                if(s<0)Olive(new V(s*3.131f,.586f,-4.716f),1.176f);
                else Cactus(new V(s*3.147f,.586f,-4.594f),1.224f);
                if(s>0){
                    V bulb=new V(x,3.11f,-.972f);
                    Tube(new V(x,1.216f,-.972f),bulb,.08f,wrought,Iron,9,.043f);
                    Tube(bulb-Y*.19f,bulb+Y*.147f,.108f,0xffcb75,Flame,6,.167f,true);
                    Tube(bulb+Y*.154f,bulb+Y*.336f,.232f,wrought,Iron,7,.023f,true);
                    Glow(bulb,1.84f,0xffb54e);Pool(bulb,1.781f);
                }
            }
            Finish();
        }
    }
}
