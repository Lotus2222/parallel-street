using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Portico {
            static void Waiting(){
                Begin("MF   Sunken yard");
                StreetSide(1,3.26f,6.78f,23.42f,.257f,.337f,0xd78639,stucco);
                StreetSide(1,3.35f,-14,-6,.57f,.54f,0xbc6231,stucco);
                StreetSide(1,14.38f,-16,52,1.63f,.88f,0xc77032,stucco);
                StreetSide(-1,13.44f,-15,52,3.45f,.98f,0xba6233,stucco);
                StreetSide(-1,3.28f,26.64f,29.83f,.66f,.312f,0xedb461,stucco);
                B(-13.75f,G(28)+.45f,28,2.11f,.34f,30.5f,earth,stucco);
                B(23,2.87f,15.5f,6.47f,10.424f,8.97f,0xe4a849,stucco);
                B(23,8.16f,15.5f,6.72f,.29f,9.33f,0x9a401e,cut);
                for(int j=0;j<3;j++)B(19.682f,5.968f,12.52f+j*2.95f,.22f,2.596f,.717f,0x211817,black);
                B(-19,3.425f,28,8.81f,12.6f,15,0xd07335,stucco);
                for(int i=0;i<2;i++){
                    V a=P(11.33f+i*1.26f,10.2f+i*.25f);
                    Tube(a,a+Y*(10.8f-i*2.63f),.398f,burnt,stucco,32,.245f,true);
                }
                // Empty fluted column. Its shadow arrives before the shaft is visible.
                V basePt=P(6.35f,17.58f);
                for(int j=0;j<3;j++)Box(basePt+Y*(.108f+j*.233f),X*(1.196f-j*.174f),Y*.122f,Z*(1.196f-j*.174f),j==1?0xc78f4b:bone,cut);
                for(int k=0;k<4;k++)Disc(basePt+Y*(.706f+k*.087f),.741f-.073f*k,.094f,chalk,cut,44);
                Tube(basePt+Y,basePt+Y*6.74f,.552f,0xe3c187,stucco,48,.412f,true);
                for(int j=0;j<20;j++){
                    V n=Polar(j*PI*.1f);
                    Tube(basePt+Y*.99f+n*.543f,basePt+Y*6.702f+n*.401f,.021f,bone,cut,8,.016f);
                }
                for(int j=0;j<5;j++)Disc(basePt+Y*(6.71f+j*.085f),.49f+j*.048f,.09f,bone,cut,48);
                Box(basePt+Y*7.16f,X*.739f,Y*.117f,Z*.739f,chalk,cut);
                Finish();

                Begin("MF   A suitcase with two straps",2.65f,G(7.735f),7.735f,-57);
                Case(0,0,0,1);
                Finish();

                Begin("MF   Cart without a horse",5.645f,G(12.02f)-.004f,12.02f,27);
                group.rotation=Quaternion.Euler(Atan(.072f)*Rad2Deg,0,0)*group.rotation;
                B(0,.698f,0,2.22f,.203f,3.335f,0x49281d,woodwork);
                for(int s=-1;s<=1;s+=2){
                    B(s*1.025f,1.48f,0,.091f,1.409f,3.176f,0xd9984b,stucco);
                    B(s*.954f,1.479f,0,.014f,1.403f,3.134f,0x3d261d,reveal);
                    B(s*1.087f,1.006f,0,.075f,.072f,3.244f,0x8f4323,woodwork);
                    B(s*1.087f,2.11f,0,.075f,.08f,3.244f,0x8f4323,woodwork);
                    B(s*1.022f,1.402f,-1.543f,.174f,1.571f,.118f,umber,woodwork);
                    for(int e=-1;e<=1;e+=2){
                        V hub=new V(s*1.182f,.608f,e*1.023f);
                        Loop(hub,Y*.55f,Z*.55f,.052f,0x311f19,40);
                        Tube(hub-X*.113f,hub+X*.113f,.106f,0x9e542d,woodwork,18,-1,true);
                        for(int j=0;j<12;j++)Tube(hub,hub+.551f*(Y*Cos(j*PI/6)+Z*Sin(j*PI/6)),.021f,0x653621,woodwork,7);
                    }
                }
                B(0,2.211f,0,2.217f,.148f,3.392f,0xe8ae63,stucco);
                B(0,1.46f,1.532f,2.037f,1.449f,.161f,nightBlue,black);
                B(0,.823f,-.08f,1.934f,.037f,3.127f,0x30201b,black);
                // A single door remains half open on the far hinge.
                Box(new V(1.389f,1.478f,-1.876f),new V(.374f,0,-.315f),Y*.686f,new V(.032f,0,.039f),burnt,woodwork);
                Finish();
                Begin("MF   Green ball", -2.36f,G(25.83f),25.83f);
                Oval(Y*.288f,X*.29f,Y*.29f,Z*.29f,0x227458,polished,24,14);
                Finish();
            }

            static void Case(float x,float y,float z,float s){
                void Piece(float a,float b,float c,float w,float h,float d,int colour){
                    B(x+a*s,y+b*s,z+c*s,w*s,h*s,d*s,colour,polished);
                }
                Piece(0,.278f,0,.847f,.54f,.296f,0x924624);
                for(int i=-1;i<=1;i+=2){
                    Piece(0,.278f+i*.263f,0,.865f,.027f,.315f,0x54291f);
                    Piece(.42f*i,.278f,0,.029f,.551f,.31f,0x592719);
                    Piece(.274f*i,.278f,0,.058f,.582f,.327f,0x422621);
                    Piece(.274f*i,.397f,.174f,.075f,.081f,.02f,honeyGold);
                    Piece(.274f*i,.395f,.186f,.04f,.044f,.009f,0x362620);
                    Piece(.121f*i,.587f,0,.026f,.097f,.038f,honeyGold);
                    for(int j=-1;j<=1;j+=2)Piece(.39f*i,.278f+j*.229f,0,.083f,.085f,.327f,0xae7436);
                }
                Piece(0,.641f,0,.263f,.044f,.056f,0x351c15);
                Piece(-.073f,.364f,.155f,.193f,.119f,.019f,bone);
                Piece(-.074f,.361f,.169f,.163f,.036f,.011f,cinnabar);
            }

            static void Oval(V p,V x,V y,V z,int col,int k,int sides=16,int rings=9){
                int v=pts.Count;
                for(int j=0;j<=rings;j++){
                    float a=PI*(j/(float)rings-.5f);
                    for(int i=0;i<sides;i++){
                        float t=tau*i/sides, u=Cos(a)*Cos(t),w=Cos(a)*Sin(t),h=Sin(a);
                        V n=(u*x/x.sqrMagnitude+h*y/y.sqrMagnitude+w*z/z.sqrMagnitude).normalized;
                        Pt(p+x*u+y*h+z*w,n,col,k);
                    }
                }
                for(int j=0;j<rings;j++)for(int i=0;i<sides;i++){
                    int a=v+j*sides+i,b=v+j*sides+(i+1)%sides;
                    Joint(a,a+sides,b+sides,b);
                }
            }
        }
    }
}
