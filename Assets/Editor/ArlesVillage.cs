using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Arles {
        static void Street(){
            Begin("AR Ochre and slate");
            for(int s=-1;s<=1;s+=2){
                Box(At(39.0f*s,19,-.865f),X*36.05f,Y*.84f,D*33,0x7372a1,Pave);
                Box(At(2.963f*s,19,-.08f),X*.053f,Y*.073f,D*33,0x535886,Pave);
                for(int i=0;i<70;i++){
                    float z=-14+(i+.5f)*66/70;
                    Box(At(3.12f*s,z,.007f),X*.145f,Y*.052f,D*.466f,Shade(0xbac6d1,.16f),Pave);
                }
                // A second row visible through the alleys.
                for(int i=0;i<9;i++){
                    float h=R(4.1f,9.6f);
                    V m=At(16*s,-10+i*7,h*.5f-.66f);
                    Block(m,8,h+1.45f,6.96f,Pick(0x164386,0x252762,0x365a9b),Wall);
                    Block(m+Y*(h*.5f+.83f),8.26f,.36f,7.1f,0x131d53,Roof);
                    for(int j=-1;j<=1;j++)Block(m+X*(-s*4.01f)+Z*(j*1.92f)+Y*.5f,.076f,1.2f,.74f,R()<.38f?0xffb431:midnight,R()<.5f?Pane:Wood);
                }
            }
            Finish();
            House(-1,-13.85f,-3.55f,4.83f,2,0xe46836,0x21837a);
            House(-1,10.95f,19.47f,5.6f,3,0x798da6,0x1f4658);
            House(-1,19.47f,26.73f,4.85f,2,0x537285,0x263746);
            House(-1,27.13f,35.3f,5.05f,2,0x7b7d8e,0x235a59);
            House(-1,35.3f,42.4f,5.62f,2,0x9994ce,0x4c3d78);
            House(1,-13.85f,-8.43f,4.95f,3,0x4b71ae,0x365985);
            House(1,-8.43f,-.63f,4.84f,2,0x9c729f,0x147b89);
            House(1,-.63f,9.77f,4.21f,2,0x7492a2,0x1a7564,true);
            House(1,9.77f,17.7f,4.78f,3,0x9e749b,0x296da3);
            House(1,17.7f,25.22f,5.87f,2,0xb69579,0x1e3b50);
            House(1,25.22f,34.01f,4.76f,3,0x626cbb,0x1f9381);
            House(1,34.01f,42.54f,5.04f,2,0xd77845,0x2560a0);
            Begin("AR Avenue des lampes");
            foreach(var p in new[]{At(3.53f,-6.1f),At(-3.47f,20.53f),At(3.43f,30.65f),At(3.65f,48.4f)})
                CafeLamp(p-Y*.027f,4.1f);
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<9;j++)Cypress(At(s*R(11.8f,14.4f),R(-12,43),-.23f),R(9,16),R(.71f,1.41f),false);
                Cypress(At(5.2f*s,s<0?45.5f:44.78f,-.2f),s<0?13.95f:9.85f,s<0?1.42f:1.01f,true);
                Cypress(At(7.37f*s,46.8f,-.24f),R(7.18f,10.82f),1.03f,true);
                for(int j=0;j<8;j++)Cypress(At(s*(10+j*3.94f),R(43.93f,48.8f),-.25f),R(7.2f,13.2f),R(.96f,1.59f),j<2);
                for(int j=0;j<32;j++){
                    V a=At(s*(4.24f+j*1.41f),51.5f);
                    Block(a+Y*.231f,1.42f,.789f,.39f,0x58629d,Wall);
                    Block(a+Y*.66f,1.423f,.124f,.51f,0x98b2c3,Trim);
                }
            }
            Finish();
        }
        static void House(int side,float from,float to,float dist,int floors,int stone,int shutter,bool home=false){
            float z=(from+to)/2,w=to-from-.018f,h=3.7f+(floors-1)*2.71f+R(-.25f,.42f);
            Begin(home?"AR Number fourteen":"AR Maison "+side+" "+RoundToInt(z*100),dist*side,G(z),z,-90*side);
            V center=new V(0,h*.5f-.54f,-3.6f);
            Block(center,w,h+1.08f,7.2f,stone,Wall);
            Mass(group.TransformPoint(center),X*(w/2),Y*(h*.5f+.54f),Z*3.6f,Wall);
            Block(Y*.055f+Z*.038f,w,.93f,.1f,Tone(stone,.56f),Trim);
            Block(Y*.567f+Z*.055f,w,.101f,.14f,0xd2a360,Trim);
            Block(Y*3.4f+Z*.067f,w,.093f,.167f,0xd18c4a,Trim);
            for(int i=-1;i<=1;i+=2){
                float x=i*(w/2-.19f);
                for(int j=-1;j<h/.38f;j++)Block(new V(x,j*.38f+.171f,.034f),j%2==0?.37f:.263f,.37f,.1f,Shade(Tone(stone,1.08f)),Trim);
            }
            float d=home?0f:w<6?-.86f:0;
            Doorway(new V(d,0,0),home?0x168275:Tone(shutter,.68f),home);
            if(home){
                V pos=new V(1.39f,2.17f,.136f);
                Block(pos,.89f,.674f,.086f,lemon,Metal,.018f);
                Block(pos+Z*.049f,.804f,.602f,.04f,0x102151,Ink);
                Trio.Number14(pos.x,pos.y,pos.z+.083f,.415f,0xfff3c1,Letter);
            }
            for(int j=-1;j<=1;j+=2)if(w>6||j==1){
                float x=j*w*.317f;
                Bay(new V(x,1.91f,.021f),shutter,home?j==1:R()<.26f,false);
            }
            for(int level=1;level<floors;level++){
                int count=w>7.1f?3:2;
                for(int j=0;j<count;j++){
                    float x=(j-(count-1)*.5f)*(w-.21f)/count;
                    Bay(new V(x,1.87f+2.71f*level,.015f),shutter,R()<.19f,level==1&&j==1&&(home||R()<.58f));
                }
            }
            RoofTiles(w,h);
            if(w>6.4f){
                V p=new V(w*.5f-.386f,0,.152f);
                Tube(p-Y*.54f,p+Y*h,.049f,0x314370,Metal);
                for(int i=0;i<5;i++)Tube(p+Y*i,p+Y*(i+.05f),.076f,midnight,Metal);
            }
            Finish();
        }
        static void RoofTiles(float w,float h){
            Block(new V(0,h-.115f,.039f),w+.059f,.163f,.297f,0x39275c,Ink);
            Block(new V(0,h+.038f,.104f),w+.086f,.155f,.409f,0xe5b874,Trim);
            for(int j=-1;j<=1;j+=2){
                V a=new V(0,h+.154f,-3.55f+j*4.027f),b=new V(0,h+1.812f,-3.55f);
                Box((a+b)*.5f,X*(w*.5f+.04f),Y*.1f,(a-b)*.5f,0x843844,Roof);
                for(int i=0;i<32;i++){
                    V e=X*((i-15.5f)*w/32);
                    Tube(a+e+Y*.104f,b+e+Y*.105f,.083f,Shade(0xc85331,.21f),Roof,7,.073f,true);
                    Block(a+e-Y*.137f,.11f,.16f,.13f,0x882b2d,Wood);
                }
                Face(a+X*j*w*.5f,b+X*j*w*.5f,new V(j*w*.5f,h+.154f,-3.55f-j*4.027f),0xae654f,Wall);
            }
            Tube(new V(-w*.51f,h+1.925f,-3.55f),new V(w*.51f,h+1.925f,-3.55f),.173f,0xdf7741,Roof,8);
            V pot=new V(-w*.326f,h+1.802f,-2.46f);
            Block(pot,.67f,2.12f,.816f,0xb1634e,Wall);
            Block(pot+Y*1.096f,.839f,.162f,1.01f,0x582844,Roof);
            for(int j=-1;j<=1;j+=2)Tube(pot+Z*.21f*j+Y*1.16f,pot+Z*.21f*j+Y*1.568f,.153f,0xa24538,Roof,10,.12f,true);
        }
        static void Bay(V p,int c,bool lit,bool balcony){
            Block(p,1.406f,1.936f,.122f,midnight,Ink);
            Block(p+Z*.058f,1.266f,1.816f,.083f,0xcb9765,Wood);
            V u=X*.541f,v=Y*.809f,q=p+Z*.114f;
            Quad(q-u-v,q+u-v,q+u+v,q-u+v,lit?Pick(0xffac22,0xffd348,0xff9432):Pick(0x123677,0x14325e,0x196491),3,Z);
            Block(q+Z*.029f,.059f,1.722f,.076f,midnight,Wood);
            for(int s=-1;s<=1;s+=2){
                Block(q+Y*.283f*s+Z*.025f,1.099f,.05f,.068f,midnight,Wood);
                V a=p+X*.944f*s+Z*.082f;
                Block(a,.483f,1.859f,.135f,Tone(c,.61f),Shutter);
                for(int j=0;j<14;j++)Block(a+Y*((j-6.5f)*.12f)+Z*.081f,.438f,.092f,.076f,Shade(c),Shutter);
                for(int j=-1;j<=1;j+=2)Block(a+Y*.686f*j+Z*.139f,.445f,.084f,.036f,midnight,Metal);
            }
            Block(p+Y*.98f,1.56f,.141f,.261f,0xd7a871,Trim);
            Block(p-Y*.946f,1.654f,.131f,.432f,0xf3ce8c,Trim);
            if(!balcony)return;
            p+=Z*.52f-Y*.932f;
            Block(p,2.37f,.215f,1.23f,0xb89169,Trim,.035f);
            for(int i=-7;i<=7;i++){
                V a=p+X*i*.161f+Z*.552f;
                Tube(a,a+Y*1.051f,.019f,midnight,Metal,5);
                if(i%2==0)for(int j=0;j<10;j++)Tube(a+Y*.63f+XY(j*circle/10)*.136f,a+Y*.63f+XY((j+1)*circle/10)*.136f,.014f,0x187e85,Metal,5);
            }
            for(int j=0;j<2;j++)Block(p+Y*(j*.718f+.316f)+Z*.552f,2.317f,.061f,.064f,midnight,Metal);
            for(int j=-1;j<=1;j+=2)Block(p+X*j*1.13f+Y*1.039f,.071f,.062f,1.18f,midnight,Metal);
        }
        static void Doorway(V p,int c,bool home){
            Block(p+Y*1.48f,1.91f,2.97f,.211f,0x122048,Ink);
            Block(p+Y*1.42f+Z*.116f,1.55f,2.681f,.066f,c,Door);
            for(int j=-1;j<=1;j+=2){
                Block(p+Y*1.44f+X*.935f*j+Z*.095f,.159f,2.91f,.18f,0xd8964b,Trim);
                for(int i=0;i<2;i++){
                    V a=p+X*.374f*j+Y*(.824f+1.095f*i);
                    Block(a+Z*.175f,.601f,.937f,.066f,midnight,Wood);
                    Block(a+Z*.217f,.51f,.846f,.049f,Tone(c,1.21f),Door,.021f);
                }
                Oval(p+Y*1.26f+X*.116f*j+Z*.27f,X*.067f,Y*.067f,Z*.069f,lemon,Metal);
            }
            Block(p+Y*2.578f+Z*.19f,1.396f,.266f,.066f,home?0xffce37:0x163050,home?Glow:Wood);
            for(int j=-3;j<=3;j++)Block(p+X*j*.211f+Y*2.578f+Z*.239f,.032f,.298f,.045f,c,Wood);
            Block(p+Y*2.99f+Z*.088f,2.279f,.221f,.476f,0xf5cc83,Trim);
            Block(p+Y*.027f+Z*.299f,2.242f,.319f,.741f,0xc19886,Pave);
            Block(p-Y*.081f+Z*.821f,2.478f,.319f,.348f,0x9993ac,Pave);
            if(home)Pendant(p+Y*3.783f+Z*.69f,.88f,false);
        }
    }
}