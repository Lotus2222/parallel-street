using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Bharata {
        static void Palm(V p,float h,float lean,bool detailed){
            V P(float t)=>p+Y*h*t+Rad(lean)*(h*.146f*Sin(t*1.59f))+Rad(lean+1)*h*.061f*t*t;
            int n=detailed?15:5;
            for(int i=0;i<n;i++){
                float f=i/(float)n;
                float r=.231f-.113f*f+.082f*Exp(-f*14);
                Tube(P(f),P((i+1f)/n),r,Shade(0x876044,.174f),bark,detailed?10:6,r*.962f);
                if(detailed)for(int j=0;j<3;j++){
                    float v=f+j/(3f*n);
                    Tube(P(v),P(v+.0027f),r*1.054f,0xad8158,bark,9,r);
                }
            }
            V crown=P(1);
            if(detailed)for(int i=0;i<8;i++){
                V a=crown+Rad(i*2.4f)*.264f-Y*R(.051f,.412f);
                Oval(a,.123f,.169f,.122f,Pick(0x939236,0x9d6f34,0x566230),bush,7,4);
            }
            for(int j=0;j<(detailed?19:12);j++){
                float a=j*2.39996f+lean,f=j/19f;
                V u=Rad(a),v=Rad(a+PI*.5f);
                float l=R(2.658f,4.012f)*Min(1,h/7f),rise=R(.282f,.511f)+f*.529f;
                int c=Shade(Pick(0x446a26,0x38662c,0x6d8c2d,0x56813a,0x385d25),.147f);
                V F(float t)=>crown+l*(u*(1-.46f*f*f)*t+Y*(rise*t-.747f*t*t)+v*.081f*t*t);
                if(detailed){
                    for(int i=0;i<6;i++)Tube(F(i/6f),F((i+1f)/6f),.044f-.006f*i,0x9b9e44,frond,4,.039f-.006f*i);
                    for(int i=1;i<=22;i++){
                        float t=i/23f;
                        V q=F(t);
                        float len=(.094f+.179f*Sin(PI*t))*l;
                        for(int sign=-1;sign<=1;sign+=2){
                            V b=q+len*(v*(sign*.653f)+u*.327f-Y*R(.461f,.997f));
                            V k=F(t+.048f);
                            Quad(q,k,b+(k-q)*.565f,b,Shade(c,.093f),frond);
                            Face(b,b+(k-q)*.565f,b+u*.13f-Y*len*.168f,c,frond);
                        }
                    }
                }else{
                    for(int i=0;i<5;i++){
                        float t=i*.2f;
                        V q=F(t),b=F(t+.2f);
                        float w=.069f+.429f*Sin(t*PI);
                        Quad(q-v*w,q+v*w,b+v*w*.69f,b-v*w*.69f,c,frond);
                    }
                }
            }
        }
        static void Banana(V p,float h){
            V a=p+Y*h*.53f;
            Tube(p-Y*.18f,a,.117f,0x829043,frond,7,.085f);
            for(int j=0;j<10;j++){
                V u=Rad(2.39996f*j+p.z),v=V.Cross(u,Y);
                float l=R(.56f,.875f)*h,k=.51f+j*.107f;
                V F(float t)=>a+l*(u*t*(1.05f-.041f*j)+Y*(k*t-.728f*t*t));
                int c=Pick(0x5d932e,0x478734,0x7aab35,0x649730,0x356931);
                for(int i=0;i<9;i++){
                    float t=i/9f,s=(i+1)/9f;
                    V m=F(t),n=F(s);
                    Tube(m,n,.014f,0xb9be58,frond,4,.011f);
                    for(int side=-1;side<=1;side+=2){
                        V spread=(side*v-Y*R(.24f,.711f))*l*.138f;
                        V tip=n+spread*Pow(Sin(PI*Min(.999f,s)),.52f);
                        if(i==0)Face(m,n,tip,c,frond);
                        else Quad(m,n,tip,m+spread*Pow(Sin(PI*t),.52f),Shade(c,.076f),frond);
                    }
                }
            }
        }
        static void Banyan(V p,float h,int side){
            V a=p+Y*h*.517f;
            for(int j=0;j<9;j++){
                V u=Rad(j*circle/9),b=a+u*R(.081f,.376f)-Y*R(0,.796f);
                int color=Shade(0x796043,.172f);
                Tube(p+u*.277f,b,.247f,color,bark,8,.163f);
                Tube(p+u*.898f-Y*.044f,p+u*.273f+Y*1.07f,.245f,color,bark,7,.12f);
                V end=b+u*R(1.639f,3.338f)+Y*R(.673f,2.081f);
                Tube(b,end,.279f,color,bark,8,.111f);
                for(int k=0;k<7;k++){
                    V e=end+Rad(j*11.7f+k*2.45f)*R(.765f,1.8f)+Y*R(.177f,2.074f);
                    Tube(end,e,.091f,color,bark,6,.027f);
                    int green=Pick(0x3e6224,0x4e7a34,0x5e872e,0x335a20,0x2b5428);
                    Oval(e,1.073f,.654f,1.104f,green,bush,8,5);
                    for(int i=0;i<85;i++){
                        V v=Rad(i*2.39f+j),ux=V.Cross(Y,v);
                        float alt=R(-1.1f,1.37f);
                        V t=e+v*1.027f*Cos(alt)+Y*.684f*Sin(alt);
                        Petal(t,t+v*.282f-Y*R(-.013f,.39f),ux*.141f,v*.075f,Shade(green,.361f),frond);
                    }
                }
                for(int i=0;i<8;i++){
                    V q=V.Lerp(b,end,R(.09f,1)),tip=q-Y*R(.661f,2.79f)+u*.173f;
                    if(side*q.x>3.81f&&i<2)tip.y=G(q.z)-.112f;
                    // Keep hanging aerial roots clear of the shared jump corridor.
                    if(side*tip.x<3.28f)tip.y=Max(tip.y,G(tip.z)+3.27f);
                    Tube(q,tip,.031f,color,bark,5,.014f);
                }
            }
        }
        static void Flowers(V p,float h){
            for(int j=0;j<26;j++){
                V u=Rad(2.399f*j);
                V q=p+u*R(.115f,.473f)+Y*R(.134f,h);
                Petal(p,q,V.Cross(Y,u)*.083f,u*.065f,Pick(0x496d2c,0x66852d,0x34572a),frond);
                if(j%2!=0)continue;
                V b=q+Y*.112f;
                Tube(p,b,.006f,0x678232,frond,4);
                int c=Pick(0xf66034,0xfdac34,0xe95b61,0xbd2852,0xf39b1e);
                for(int i=0;i<6;i++)Petal(b,b+Rad(i*1.047f)*.077f+Y*.051f,Rad(i*1.047f+1.57f)*.028f,Y*.033f,c,bloom);
                Oval(b+Y*.029f,.022f,.03f,.022f,saffron,bloom,5,3);
            }
        }
        static void GreenStreet(){
            Begin("BA Palm walk");
            // The gaps between the tiled roofs narrow to 70 cm at the eaves.
            // Bend these trunks across the street, never along the row of houses.
            Palm(At(-3.694f,-4.388f,-.095f),9.64f,-.113f,true);
            Palm(At(-3.655f,5.754f,-.116f),9.333f,-.202f,true);
            Palm(At(-3.706f,15.164f,-.117f),8.914f,.18f,true);
            Palm(At(-3.733f,25.684f,-.117f),11.259f,-.118f,true);
            Palm(At(-3.914f,35.31f,-.122f),10.792f,-.23f,true);
            Palm(At(-3.376f,43.226f,-.116f),9.74f,-.36f,true);
            Palm(At(3.891f,8.321f,-.112f),10.48f,3.05f,true);
            Palm(At(3.015f,16.218f,-.119f),9.626f,3.021f,true);
            Palm(At(3.719f,37.077f,-.126f),11.862f,3.02f,true);
            Palm(At(3.152f,44.866f,-.118f),9.336f,3.171f,true);
            Palm(At(3.151f,50.505f,-.156f),9.211f,3.231f,true);
            Finish();
            Begin("BA Aerial roots");
            Banyan(At(-4.323f,37.042f,-.165f),8.199f,-1);
            Banyan(At(4.958f,-2.416f,-.111f),8.856f,1);
            Finish();
            Begin("BA Verandah gardens");
            foreach(float z in new[]{-4.09f,5.81f,15.339f,25.716f,35.137f,44.112f}){
                Banana(At(-4.54f,z),R(2.358f,3.485f));
                Flowers(At(-3.207f,z+.177f),.58f);
            }
            foreach(float z in new[]{-13.21f,8.32f,29.04f,37.214f,44.849f}){
                Banana(At(4.515f,z),R(2.162f,2.97f));
                Flowers(At(3.171f,z-.513f),.71f);
            }
            for(int j=-1;j<=1;j+=2){
                for(int i=0;i<5;i++)Flowers(At(j*3.662f,45.791f+i*.596f),R(.286f,.713f));
                for(int k=0;k<65;k++){
                    float z=R(-13,51.38f);
                    if(j==1&&z>2&&z<6)continue;
                    V p=At(j*R(2.741f,3.66f),z,-.016f);
                    for(int i=0;i<8;i++){
                        V v=Rad(i*.786f);
                        Petal(p,p+v*R(.052f,.164f)+Y*R(.031f,.215f),V.Cross(v,Y)*.022f,v*.027f,Shade(0x828532,.368f),frond);
                    }
                }
            }
            Finish();
        }
        static void Hills(){
            Begin("BA Rock gardens");
            for(int s=-1;s<=1;s+=2){
                for(int j=0;j<13;j++){
                    V p=new V(s*R(31,43),courtY+R(-1.29f,.37f),R(54,76));
                    Oval(p,R(2,6.763f),R(3.75f,8.779f),R(2.58f,6.69f),Shade(0xb88761,.24f),rock,17,11);
                }
                for(int j=0;j<7;j++){
                    V a=At(s*R(19,24.47f),R(-12,47.28f),-1.027f);
                    Oval(a,R(2.68f,6.07f),R(2.81f,5.62f),R(2.347f,5.25f),Shade(0x9f7250),rock,17,9);
                }
                for(int j=0;j<6;j++)Palm(new V(s*18.994f,courtY-.316f,54.66f+3.679f*j),R(6.842f,12.78f),s>0?PI+.08f:.11f,true);
            }
            Finish();
            Begin("BA Coconut groves");
            for(int i=0;i<134;i++){
                int s=i%2==0?-1:1;
                V p=i<67?new V(s*R(13.752f,78),courtY-.37f,R(95.93f,132.03f)):At(s*R(17,33),R(-27,50),-1.26f);
                Palm(p,R(6.14f,16.174f),R(0,circle),false);
                for(int j=0;j<3;j++){
                    V k=p+Rad(j*2.1f)*1.83f;
                    Oval(k,R(2.61f,5.446f),R(3.89f,7.147f),R(2.771f,5.486f),Shade(0x476931,.324f),bush,9,5);
                }
            }
            for(int s=-1;s<=1;s+=2)for(int j=0;j<7;j++)
                Palm(new V(s*(11.882f+j*3.05f),courtY-.353f,87.774f+R(-.78f,1.2f)),R(8.68f,14.889f),R(0,circle),true);
            for(int i=0;i<43;i++){
                V p=Rad(i*circle/43)*R(112,193)+Z*44-Y*9;
                Oval(p,R(35,64),R(23,44),R(33,61),Shade(0x63805e,.238f),hill,23,11);
            }
            Finish(false);
        }
    }
}
