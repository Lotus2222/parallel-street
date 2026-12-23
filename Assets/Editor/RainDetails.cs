using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    // Each series is a continuous bend of tubing in a ten-unit square.
    static void GlassLetter(char ch,V origin,float size,int c,float tube){
        void Stroke(params float[] xy){
            V Point(int i)=>origin+new V(xy[i]-5,5-xy[i+1],0)*(size*.1f);
            for(int i=2;i<xy.Length;i+=2){
                V a=Point(i-2),b=Point(i),extra=(b-a).normalized*tube*.45f;
                Tube(a-extra,b+extra,tube,c,tubeLight,7,-1,true);
            }
        }
        switch(ch){
            case '永':
                Stroke(4,0,6,1);Stroke(2,2.5f,5.2f,2.5f,5.2f,9.5f,3.7f,9);
                Stroke(.5f,4.6f,3.3f,4.6f,2.4f,6.7f,.5f,8.5f);
                Stroke(5.3f,4,7.1f,6.6f,9.7f,8.3f);Stroke(8.9f,2.9f,6.4f,5);break;
            case '安':
                Stroke(4.6f,.1f,5.5f,1.6f);Stroke(1,3.6f,1,1.9f,9.1f,1.9f,8.8f,3.4f);
                Stroke(.3f,4.9f,9.7f,4.9f);Stroke(4.6f,3.1f,2.8f,6.6f,6.6f,8,9,9.5f);
                Stroke(7.5f,4.9f,6.4f,7,4.5f,8.5f,1,9.4f);break;
            case '冰':
                Stroke(.55f,1.47f,2,3);Stroke(.4f,8.6f,2.19f,5.2f);
                Stroke(5.91f,.3f,5.91f,9.49f,4.5f,9);
                Stroke(2.8f,3.8f,4.68f,3.8f,4,6.4f,2.4f,8.3f);
                Stroke(6,2.7f,7.5f,6.2f,9.7f,8.3f);Stroke(9.13f,2.3f,7.1f,4.9f);break;
            case '室':
                Stroke(4.59f,.1f,5.35f,1.47f);Stroke(.9f,3,.9f,1.56f,9,1.56f,9,2.96f);
                Stroke(2,3.25f,8,3.25f);Stroke(4.35f,3.3f,2.2f,5.3f,7.5f,5.1f);
                Stroke(6.85f,4.28f,8.37f,5.86f);Stroke(5,5.4f,5,9.23f);
                Stroke(1.91f,7.15f,8.12f,7.15f);Stroke(.61f,9.34f,9.42f,9.34f);break;
            case '洗':
                Stroke(.93f,.7f,2.2f,1.7f);Stroke(.44f,3.56f,1.78f,4.36f);Stroke(.91f,9.13f,2.34f,6.24f);
                Stroke(4.5f,.89f,3.36f,3.53f);Stroke(4,2.5f,9.1f,2.5f);
                Stroke(6.42f,.19f,6.42f,5);Stroke(2.87f,5,9.7f,5);
                Stroke(5.11f,5.2f,4.8f,7.79f,3,9.49f);Stroke(7.26f,5.2f,7.26f,9.15f,9.59f,9.15f,9.59f,7.58f);break;
            case '衣':
                Stroke(4.4f,.25f,5.26f,1.9f);Stroke(.37f,2.34f,9.52f,2.34f);
                Stroke(5.18f,2.4f,3.37f,4.7f,.49f,6.39f);Stroke(3.41f,4.75f,3.41f,9.44f,5.91f,8.13f);
                Stroke(5.23f,2.59f,6.55f,6,9.53f,9.24f);Stroke(8.99f,3.86f,6.56f,5.85f);break;
            case '港':
                Stroke(1,.62f,2.1f,1.8f);Stroke(.49f,3.3f,1.8f,4.3f);Stroke(.6f,9.19f,2,6.31f);
                Stroke(3.18f,1.81f,9.49f,1.81f);Stroke(4.85f,.18f,4.85f,3.84f);Stroke(7.8f,.18f,7.8f,3.84f);
                Stroke(2.91f,3.87f,9.63f,3.87f);Stroke(5,4,2.74f,6.24f);Stroke(7.7f,4,9.86f,6.17f);
                Stroke(4.7f,5.41f,7.72f,5.41f,7.72f,6.98f,4.48f,6.98f,4.48f,9.23f,9,9.23f,9,8.1f);break;
            case '南':
                Stroke(.45f,1.65f,9.57f,1.65f);Stroke(5,.15f,5,3.46f);
                Stroke(1.19f,9.65f,1.19f,3.52f,8.86f,3.52f,8.86f,9.49f,7.65f,9.22f);
                Stroke(3.54f,4.28f,4.24f,5.73f);Stroke(6.55f,4.28f,5.91f,5.73f);
                Stroke(2.7f,5.77f,7.3f,5.77f);Stroke(2.63f,7.4f,7.39f,7.4f);Stroke(5,5.95f,5,9.29f);break;
        }
    }
    static void HangingSigns(){
        void BladeSign(string name,string text,int s,float x,float z,float y,float size,int color){
            float w=size*1.44f,h=size*(text.Length*1.21f+.38f);
            Begin(name,x,G(z)+y,z);
            B(0,0,0,w,h,.273f,0x242e32,alloy);
            for(int i=-1;i<=1;i+=2){
                B(0,h*.49f*i,0,w+.052f,.064f,.332f,0x9e8266,alloy);
                B(w*i*.489f,0,0,.048f,h,.336f,0x70665d,alloy);
                B(1.11f*s,i*h*.36f,0,2.21f,.085f,.094f,oil,alloy);
                Edge(new V(.34f*s,i*h*.36f,0),new V(2*s,i*h*.36f+.626f,0),.066f,pipeRust,alloy);
                B(w*.425f*i,0,-.172f,.018f,h-.284f,.033f,Tone(color,.72f),stripLight);
            }
            for(int j=0;j<text.Length;j++){
                float v=((text.Length-1)*.5f-j)*size*1.21f;
                GlassLetter(text[j],new V(0,v,-.202f),size,color,size*.032f);
                B(0,v,.15f,.58f,.112f,.053f,0x555044,alloy);
            }
            Finish(false);
        }
        BladeSign("Late supper","永安冰室",-1,-2.24f,7.45f,4.91f,.714f,0xff4e33);
        BladeSign("Night wash","洗衣",1,2.347f,15,4.12f,.724f,0x61f5d6);
        BladeSign("South quay","南港",1,2.385f,32.29f,3.98f,.592f,0xf45236);
    }

    static void AlleyFittings(){
        Begin("Inland retaining wall");
        B(0,9,-22,43,25,11,0x899486,ceramic);
        for(int j=-5;j<=5;j++)for(int f=0;f<6;f++){
            Pane(3.41f*j,3+f*3.01f,-16.45f,2.66f,1.56f,f%4==1?0xe5a65b:0x42707a,R()<.21f,oil,j+1);
        }
        for(int j=0;j<3;j++){
            float y=5.63f+3.02f*j;
            Tube(new V(-12,y,-15.66f),new V(12,y,-15.66f),.17f,oil,alloy,12);
        }
        Finish(false);
        Begin("Roof wires");
        for(int i=0;i<12;i++){
            float z=-10.49f+i*5.31f+R(-1.4f,1.4f);
            if(i==6||i==10)continue;
            float y=R(6.43f,11.28f);
            V a=P(-4.8f,z,y),b=P(4.8f,z+R(-4.7f,5.2f),y+R(-1.25f,1.32f));
            for(int n=0;n<(i%3==0?4:2);n++)Wire(a+V.up*(n*.146f),b+V.forward*(n*.152f),R(.53f,1.87f),n==0?.028f:.013f,0x20282f);
        }
        for(int s=-1;s<=1;s+=2){
            for(int j=0;j<6;j++){
                float z=-14+j*11;
                V p=P(s*3.04f,z,s>0?6.61f:8.45f);
                for(int n=0;n<3;n++)
                    Wire(p+V.up*(.116f*n),p+new V(0,-.792f+.116f*n,11),.52f+n*.13f,.023f,0x232828);
                Edge(p-V.right*(s*.19f),p+V.right*s*2,.073f,trimDark,alloy);
            }
        }
        // A short shared pipe rack gives way to open sky at the far end.
        for(int j=0;j<3;j++){
            float z=22.57f+j*.43f;
            var p=P(0,z,6.66f+j*.27f);
            Tube(p-V.right*4.4f,p+V.right*4.26f,j==1?.237f:.139f,j==0?pipeRust:0x576b68,alloy,14);
            for(int q=-1;q<=1;q++)Tube(p+V.right*(q*2.47f),p+V.right*(q*2.47f+.096f),j==1?.284f:.178f,oil,alloy,14);
        }
        for(int s=-1;s<=1;s+=2){
            B(2.36f*s,G(23)+6.32f,23,.167f,.192f,1.683f,oil,alloy);
            Edge(P(s*2.36f,23,6.28f),P(s*4.09f,23,5.188f),.129f,0x51625d,alloy);
        }
        Finish(false);

        void Light(int s,float z,float y,int tint){
            float x=s*1.89f;
            V p=P(x,z,y);
            Tube(p+V.up*.2f,p+V.up*.2f+V.right*s*2.9f,.049f,0x697474,alloy,8);
            Edge(p+V.right*(s*.363f)+V.up*.2f,p+V.right*(2*s)-V.up*.733f,.055f,oil,alloy);
            B(x,p.y+.112f,z,.44f,.214f,1.131f,0x4d6061,alloy);
            B(x,p.y-.014f,z,.373f,.066f,1.056f,tint,tubeLight);
        }
        Begin("Walkway lights");
        Light(-1,11.34f,5.05f,0x8cbfcf);Light(-1,-8.72f,3.37f,celadon);
        Light(-1,34.73f,3.97f,0xffb264);Light(-1,44.42f,4.59f,0x94dbcf);
        Finish(false);
        // Telephones are still in use. One is dark. Two housings were
        // replaced at different times and have different screen sizes.
        void Phone(int id,int side,float z,bool on){
            float x=side*2.92f;
            Begin("Street terminal "+id,x,G(z),z,-side*90);
            B(0,1.057f,0,1.076f,2.246f,.669f,oil,alloy);
            B(0,1.166f,.318f,1.036f,2.05f,.166f,id==0?0x54756c:0x74796f,alloy);
            B(0,1.514f,.397f,.847f,.725f,.131f,0x283434,alloy);
            B(-.029f,1.543f,.469f,.619f,.456f,.055f,on?0x67cbbc:0x374446,crt);
            if(on){
                for(int i=0;i<6;i++){
                    float w=R(.13f,.26f);
                    B(-.27f+w*.5f,1.694f-i*.059f,.503f,w,.015f,.013f,0x214648,alloy);
                }
                for(int i=0;i<3;i++){
                    Loop(new V(.143f,1.592f,.517f),V.right*(.097f-i*.028f),V.up*(.097f-i*.028f),.009f,0x225455,16);
                    B(.134f,1.411f+i*.025f,.507f,.161f,.012f,.012f,0x296061,alloy);
                }
            }
            B(.216f,.976f,.467f,.309f,.284f,.154f,oil,alloy);
            for(int i=0;i<12;i++)B(.141f+i%3*.073f,.897f+i/3*.053f,.554f,.059f,.039f,.049f,
                i==11?0xb97a3f:alloyGray,alloy);
            B(-.19f,.789f,.445f,.35f,.097f,.088f,oil,alloy);
            B(-.19f,.787f,.499f,.24f,.027f,.026f,0xa69164,alloy);
            for(int i=0;i<5;i++)B(.236f,.443f+i*.047f,.424f,.374f,.023f,.054f,oil,alloy);
            B(0,1.162f,.526f,.769f,.061f,.256f,trimDark,alloy);
            B(0,2.211f,.234f,1.24f,.127f,1.143f,trimDark,alloy);
            B(0,2.13f,.653f,.814f,.055f,.081f,on?0xa8ecd8:oil,on?stripLight:alloy);
            B(-.379f,1.437f,.533f,.093f,.514f,.153f,oil,alloy);
            Wire(new V(-.39f,1.216f,.58f),new V(-.194f,1.014f,.46f),.479f,.014f);
            Hit(0,1.13f,.13f,1.09f,2.3f,1);
            Finish(false);
        }
        Phone(0,1,1.97f,true);Phone(1,-1,24.23f,true);Phone(2,1,39.59f,false);
        int no=0;
        foreach(float z in new[]{-5.57f,2.29f,10.01f,18.89f,29.24f,36.73f,46.33f}){
            int s=no%3==0?1:-1;
            Begin("Under eaves "+no,s*2.96f,G(z),z,-s*90);
            for(int j=0;j<3;j++){
                float u=(j-1)*.512f,y=-.072f*u*s,h=R(.174f,.424f);
                B(u,y+h*.46f,0,.441f,h,.403f,Pick(0x844935,0x69826c,0x9d875e),alloy);
                B(u,y+h,0,.471f,.066f,.437f,oil,alloy);
                for(int k=0;k<26;k++)Blade(new V(u,y+h,0),new V(R(-.39f,.39f),R(.14f,.714f),R(-.38f,.39f)),.084f,Pick(0x6d984c,0x50764f,0x779352));
            }
            Hit(0,.33f,0,1.55f,.83f,.49f);Finish(false);no++;
        }
    }
    const int trimDark=0x455557;
}
