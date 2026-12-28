using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Expressionism {
        static void StreetFurniture(){
            Begin("DX Lamplighters");
            for(int i=0;i<lamps.Length;i++){
                int s=i%2==0?1:-1;
                Lamp(P(s*2.919f,lamps[i]),s,1+.084f*Sin(3.55f*i));
            }
            for(int j=0;j<trees.Length;j++){
                int s=j%2==0?-1:1;
                V p=P(s*3.5f,trees[j]);
                Tub(p,.61f,.42f);
            }
            Finish();
            for(int i=0;i<trees.Length;i++){
                int s=i%2==0?-1:1;
                Begin("DX Thorn "+i);
                Thorn(P(s*3.51f,trees[i]),s,1+.135f*Sin(i*1.46f));
                Finish();
            }
            Begin("DX Iron trade signs");
            ShopSign(-1,4.82f,4.04f,4.97f,0);
            ShopSign(1,19.43f,3.81f,3.95f,1);
            ShopSign(-1,32.19f,4.03f,4.29f,2);
            Finish();
        }
        static void Tub(V p,float r,float h){
            Tube(p-Y(.19f),p+Y(h),r*.86f,carbon,wood,7,r,true);
            Tube(p+Y(h-.08f),p+Y(h+.015f),r+.065f,lead,wrought,7,-1,true);
            for(int j=0;j<9;j++){
                V v=Dir(j*2.4f);
                Face(p+Y(h)+v*.23f,p+Y(h)+v*.44f,p+Y(h+R(.17f,.62f))+v*R(.17f,.74f),Pick(soot,slate,oxblood),wood);
            }
        }
        static void Thorn(V p,int s,float scale){
            V A(float x,float y,float z=0)=>p+new V(-s*x,y,z)*scale;
            void Limb(V a,V b,float r,float tip){
                Tube(a,b,r*scale,pitch,wood,5,tip*scale,true);
                V u=V.Cross(b-a,V.forward).normalized;
                Face(a+u*(r*.79f*scale),b+u*(tip*.76f*scale),a+u*(r*.85f*scale)+Z(.047f),lead,brush);
            }
            V a=A(.31f,1.69f,.09f),b=A(-.274f,2.76f,.163f),c=A(1.58f,4.26f,-.192f);
            Limb(p-Y(.156f),a,.344f,.217f);Limb(a,b,.236f,.184f);Limb(b,c,.195f,.137f);
            void Fork(V start,float angle,float slope,float len,float r,int depth){
                V dir=Dir(angle);
                V q=start+scale*len*(dir*Cos(slope)+V.up*Sin(slope));
                Limb(start,q,r,depth>0?r*.68f:.003f);
                if(depth==0)return;
                float twist=R(.36f,1.21f);
                Fork(q,angle+twist,Min(2.33f,slope+R(.41f,.96f)),len*R(.61f,.94f),r*.63f,depth-1);
                Fork(q,angle-twist*1.47f,Max(-.46f,slope-R(.2f,.89f)),len*R(.45f,.78f),r*.54f,depth-1);
                if(depth>=2)Fork(q,angle+2.71f,.54f,len*.64f,r*.45f,depth-2);
            }
            for(int j=0;j<5;j++)Fork(j<2?b:c,j*1.44f+s*.64f,.53f+.221f*j,R(1.18f,2.23f),j<2?.096f:.121f,3);
            V k=A(1.07f,5.46f,.67f),l=A(2.82f,6.31f,.21f);
            Limb(c,k,.143f,.121f);Limb(k,l,.123f,.069f);
            Fork(l,s==1?PI:0,.93f,1.235f,.087f,3);
        }
        static void Lamp(V p,int s,float k){
            V a=p+Y(.73f*k),b=p+Y(2.51f*k)-X(s*.36f),c=p+Y(3.34f*k)-X(s*.089f),d=c-X(s*.72f)+Y(.37f);
            Tube(p-Y(.11f),a,.179f,pitch,wrought,5,.12f,true);
            Tube(a,b,.097f,pitch,wrought,5,.061f);
            Tube(b,c,.073f,pitch,wrought,5,.057f);
            Tube(c,d,.084f,pitch,wrought,5,.062f);
            Tube(b,d-Y(.038f),.041f,soot,wrought,5);
            for(int j=0;j<3;j++)Tube(a+Y(.055f*j),a+Y(.055f*j+.038f),.147f,j==1?pewter:soot,wrought,6,-1,true);
            Lantern(d-Y(.11f),.95f);
        }
        static void Lantern(V p,float k){
            V top=p-Y(k*.162f),basePt=p-Y(k*.836f)+X(.072f*k);
            Tube(p+Y(k*.108f),top,.029f,pitch,wrought,5,.397f*k,true);
            Tube(top,basePt,.292f*k,butter,glow,5,.171f*k,true);
            for(int j=0;j<5;j++){
                V n=Dir(j*2*PI/5);
                Tube(top+n*.312f*k,basePt+n*.182f*k,.029f,pitch,wrought,5);
            }
            Tube(basePt,basePt-Y(k*.211f),.242f*k,soot,wrought,5,.026f,true);
        }
        static void ShopSign(int s,float z,float y,float x,int motif){
            V a=P(s*(x+.45f),z,y),b=P(s*2.11f,z,y+.28f);
            Bar(a,b,.135f,.139f,soot);
            Bar(a-Y(.79f),b,.088f,.078f,carbon);
            V p=b+X(s*.668f)-Y(.871f);
            foreach(int side in new[]{-1,1}){
                V v=p+X(.42f*side);
                Tube(v+Y(motif==2?.031f:.272f),v+Y(.871f-.124f*(.668f+.42f*s*side)),.023f,soot,wrought,5);
            }
            if(motif==1){
                // A blade sign on the little cinema. Separate faces read
                // in the correct direction on the way back up the hill.
                SolidDiamond(p+Z(.066f),1.45f,.73f,.132f,pitch);
                foreach(int face in new[]{-1,1}){
                    V Pt(float u,float v)=>p+new V(-face*u,.226f*v+.092f*u,.11f*face);
                    void Pen(params float[] points){
                        for(int j=2;j<points.Length;j+=2)
                            Bar(Pt(points[j-2],points[j-1]),Pt(points[j],points[j+1]),.045f,.033f,butter,type);
                    }
                    Pen(-.76f,-.87f,-.72f,1);Pen(-.48f,1,-.735f,-.09f,-.46f,-.85f);
                    Pen(-.281f,-1.09f,-.236f,1.1f);Pen(-.327f,1.09f,-.142f,1.09f);
                    Pen(-.054f,-1.14f,-.034f,1.16f,.304f,-.96f,.33f,1.119f);
                    Pen(.44f,-.66f,.464f,.77f,.642f,1,.791f,.61f,.762f,-.71f,.566f,-1,.44f,-.66f);
                }
                return;
            }
            if(motif==2){
                // A suspended key, one solid bow with the sky visible through it.
                V q=p+X(s*.416f);
                Loop(q,X(.474f),Y(.437f),.113f,soot,8);
                Loop(q+Z(.016f),X(.352f),Y(.32f),.034f,pearl,8);
                Bar(q-X(.264f*s),q-X(1.56f*s),.166f,.143f,pitch);
                for(int j=0;j<3;j++){
                    V tooth=q-X(s*(1.06f+j*.201f));
                    Bar(tooth,tooth-Y(j==1?.226f:.339f),.109f,.122f,pitch);
                }
                return;
            }
            SolidDiamond(p+Z(.014f),1.09f,.664f,.028f,pitch);
            for(int face=-1;face<=1;face+=2)for(int j=0;j<18;j++){
                float t=j/9f-1,u=(j+1)/9f-1;
                V At(float k,int sign)=>p+X(k*.872f)+Y(sign*.324f*(1-k*k))+Z(.022f*face);
                Quad(At(t,-1),At(u,-1),At(u,1),At(t,1),pearl,type);
            }
            Tube(p-Z(.046f),p+Z(.046f),.309f,carbon,wrought,17,-1,true);
            Tube(p-Z(.062f),p+Z(.062f),.206f,lamp,type,13,-1,true);
            Tube(p-Z(.079f),p+Z(.079f),.12f,pitch,type,12,-1,true);
            Tube(p+X(.098f)+Y(.068f)-Z(.09f),p+X(.098f)+Y(.068f)+Z(.09f),.049f,pearl,type,9,-1,true);
        }
    }
}
