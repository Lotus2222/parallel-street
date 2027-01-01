using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            static void Poster(V p,V across,V up,int picture,int tint=0xffffff){
                int b=pts.Count;
                V n=V.Cross(up,across).normalized;
                void Corner(float u,float v){
                    Pt(p+across*(u-.5f)+up*(v-.5f),n,tint,1100+picture);
                    ids[ids.Count-1]=new Vector2(1100+picture+u*.25f,v);
                }
                Corner(0,0);Corner(1,0);Corner(1,1);Corner(0,1);
                Tri(b,b+1,b+2);Tri(b,b+2,b+3);
            }
            static void StreetMarket(){
                var saved=Random.state;
                Random.InitState(41218);
                Begin("Gorge - lower landing");
                // A second, raised frontage on the return of the neighbourhood office.
                // Its edge ends at the broken stone ramp leading back to the landing.
                Slab(P(9.03f,35.84f,-1.146f),9.54f,2.186f,10.17f,0x695f4f,1041);
                for(int i=0;i<8;i++){
                    float run=.324f,top=.072f+(i+1)*.169f,x=4.16f+run*(i+.5f);
                    Slab(P(x,37.84f,top-.971f),run,1.93f,2.37f,0x756e5f,1041);
                    Slab(P(x,37.84f,top),run+.019f,.071f,2.431f,Tone(0x787365,R(.9f,1.12f)),step,.022f);
                    if(i%2==0){
                        V p=P(x,39,top);
                        Tube(p,p+Y*.902f,.025f,0x5e6259);
                        Tube(p+Y*.902f,p+Y*1.24f+X*run*2,.038f,0x63756b,paint);
                    }
                }
                Slab(P(10.09f,37.84f,-.258f),6.72f,3.432f,2.43f,0x776958,1041);
                Slab(P(9.201f,33.874f,.14f),8.566f,3.247f,5.615f,0x908272,1041);
                Slab(P(9.18f,33.84f,1.829f),8.722f,.167f,5.793f,0x918979,rough);
                Slab(P(9.36f,34,3.359f),6.475f,3.054f,5.326f,0xbba984);
                Slab(P(9.36f,34,2.333f),6.526f,1.094f,5.374f,0x66817b,dado);
                Slab(P(9.19f,34,4.924f),7.54f,.171f,5.931f,0x918571,rough);
                for(int i=0;i<4;i++){
                    float z=32.09f+i*1.236f;
                    V p=P(6.1f,34,3.227f)+Z*(z-34);
                    Slab(p,.108f,1.476f,1.089f,0x232a29,paneGlass);
                    for(int j=-1;j<=1;j++)Slab(p-X*.071f+Z*j*.544f,.094f,1.562f,.058f,0x657369,wood);
                    for(int j=-1;j<=1;j++)Slab(p-X*.068f+Y*(j==0?.298f:j*.751f),.094f,.056f,1.128f,0x697469,wood);
                    Slab(p-X*.111f-Y*.797f,.392f,.09f,1.188f,old,rough);
                    if(i==3)Slab(p-Y*.619f,.094f,1.427f,1.091f,enamel,paint);
                }
                V shelter=P(5.304f,34,4.306f);
                PlainBox(shelter,X*.92f+Y*.174f,Y*.029f,Z*2.787f,0x526773,roof);
                for(int i=0;i<3;i++){
                    V p=shelter+Z*(i-1)*2.602f-X*.781f-Y*.159f;
                    Tube(p,p-Y*2.239f,.034f,0x73634f);
                    Tube(p,p+Y*.159f+X*1.786f,.024f,pipe);
                    Tube(p-Y*.541f,p+Y*.133f+X*.949f,.021f,pipe);
                }
                for(int i=0;i<6;i++)Jar(P(5.104f,34,1.932f)+Z*(i*.537f-2.287f),R(.13f,.251f),Pick(0x895747,old,0x84533a),true);
                for(int j=0;j<3;j++){
                    V p=P(4.903f,34,1.765f)+Z*R(-2.39f,2);
                    Spray(p,Z*R(.55f,1.248f),Y*R(.53f,1.374f),1,0xabb784);
                }
                V sign=P(4.897f,34,.797f)+Z*1.781f;
                Poster(sign,Z*.531f,Y*.755f,2,0xd5c9ab);
                for(int s=-1;s<=1;s+=2){
                    int side=s;
                    float z=side>0?39.93f:36.925f;
                    V basePt=P(side*5.36f,z);
                    Slab(basePt-Y*1.064f,3.187f,2.326f,2.08f,0x7e7464,1041);
                    for(int i=0;i<4;i++){
                        V a=basePt+X*R(-.962f,.949f)+Z*R(-.693f,.734f)+Y*.099f;
                        Debris(a,.461f,14);
                        SideWeeds(a,R(.461f,.831f),R(.392f,.874f));
                    }
                }
                Finish();
                Begin("Gorge - market cart");
                V stand=P(3.683f,33.471f,.086f);
                // Rubber wheels, steel tray, slatted hinged front and a battered ice chest.
                for(int j=-1;j<=1;j+=2){
                    V axle=stand+X*.437f*j+Y*.277f-Z*.386f;
                    Ring(axle,Z*.245f,Y*.245f,.032f,0x252523,rough);
                    Ring(axle,Z*.215f,Y*.215f,.014f,old);
                    for(int k=0;k<10;k++)Tube(axle,axle+(Z*Cos(k*tau/10)+Y*Sin(k*tau/10))*.218f,.005f,old,steel,5);
                    Tube(axle-X*.065f,axle+X*.065f,.049f,pipe,steel,9,-1,true);
                    V leg=stand+X*.361f*j+Z*.689f;
                    Tube(leg-Y*.101f,leg+Y*.866f,.029f,0x7b5642);
                    Tube(leg+Y*.769f,leg+Y*.816f+Z*.512f,.021f,pipe);
                }
                Slab(stand+Y*.564f,.872f,.532f,1.694f,0x775137,wood);
                for(int i=0;i<4;i++)Slab(stand-X*.452f+Y*(.391f+i*.123f),.061f,.113f,1.733f,Tone(0x467065,R(.79f,1.13f)),paint,.009f);
                Slab(stand+Y*.848f,1.063f,.089f,1.847f,0x967b56,wood,.016f);
                Slab(stand+Y*1.093f-Z*.483f,.679f,.402f,.656f,0xa39e86,paint,.051f);
                Slab(stand+Y*1.337f-Z*.483f,.712f,.103f,.679f,0xb39468,paint,.034f);
                Hamper(stand+Y*.888f+Z*.435f,.238f,false);
                Hamper(P(3.571f,34.936f,.067f),.327f,true);
                Debris(P(3.31f,32.066f,.073f),.378f,11);
                V hub=stand+X*.239f+Y*2.812f;
                Tube(stand+X*.239f,hub+Y*.077f,.029f,0xbbbbb0,steel,12,-1,true);
                Tube(hub,hub+Y*.118f,.058f,redPaint,paint,12,.037f,true);
                for(int i=0;i<12;i++){
                    int c=i%2==0?Pick(0xc74635,0xcb453d,0xb53931):Pick(0xe3daba,0xdfd5bf,0xe5daba);
                    V Canopy(float t,float u){
                        float a=tau*(i+u+.27f)/12;
                        float fold=4*u*(1-u);
                        return hub+Rad(a)*((1.48f-.053f*fold)*t)
                            -Y*(.147f*t+.467f*t*t+.061f*fold*t+.071f*t*Cos(a));
                    }
                    for(int j=0;j<6;j++){
                        float u=j/6f,v=(j+1)/6f;
                        for(int k=0;k<5;k++){
                            float t=k/5f,r=(k+1)/5f;
                            if(k==0)Face(hub,Canopy(r,v),Canopy(r,u),c,1049);
                            else Quad(Canopy(t,u),Canopy(t,v),Canopy(r,v),Canopy(r,u),c,1049);
                        }
                        V a=Canopy(1,u),b=Canopy(1,v);
                        V l=a-Y*(.139f+.047f*Sin(PI*u)),rgt=b-Y*(.139f+.047f*Sin(PI*v));
                        Quad(a,b,rgt,l,Tone(c,.822f),1049);
                        Tube(l,rgt,.008f,dirty,paint,5);
                    }
                    V p=Canopy(.713f,0)-Y*.02f;
                    Tube(hub-Y*.974f,p,.009f,pipe,steel,5);
                    Tube(hub,p,.012f,old,steel,5);
                    Tube(p,Canopy(1,0)-Y*.026f,.012f,old,steel,5);
                }
                Finish();
                Random.state=saved;
            }
            static void Cables(){
                var saved=Random.state;
                Random.InitState(14291);
                Begin("Gorge - distribution lines");
                V p=P(3.482f,25.383f,.466f),q=P(-3.291f,30.528f,.067f);
                foreach(V foot in new[]{p,q}){
                    Tube(foot-Y*.54f,foot+Y*8.911f,.143f,0x9a958a,rough,12,.091f,true);
                    Tube(foot,foot+Y*.914f,.145f,0x645d53,paint,11);
                    for(int j=0;j<2;j++){
                        V anchor=foot+Y*(8.53f-j*.601f);
                        Slab(anchor,1.526f,.074f,.113f,pipe,steel);
                        Beam(anchor-Y*.473f,anchor+X*.541f,.043f);
                        for(int i=-1;i<=1;i+=2){
                            Tube(anchor+X*.613f*i,anchor+X*.613f*i+Y*.235f,.043f,0xbeb8a1,paint,7);
                            for(int t=0;t<3;t++){
                                V bulb=anchor+X*.613f*i+Y*(.091f+t*.056f);
                                Tube(bulb,bulb+Y*.027f,.073f,0x898675,paint,7,.064f,true);
                            }
                        }
                    }
                    V junction=foot+Y*4.689f;
                    Slab(junction-Z*.189f,.432f,.63f,.226f,0x494a44,paint,.018f);
                    Slab(junction-Z*.317f,.357f,.542f,.042f,0x73756b,paint);
                    Ring(junction+X*.228f+Y*.113f,Z*.253f,Y*.368f,.034f,ink,steel,16);
                    for(int i=0;i<5;i++){
                        Wire(junction-X*.149f+Z*.012f*i-Y*.282f,junction-X*.184f+Y*(.631f+i*.041f)-Z*.427f,.571f,.012f,ink,10);
                    }
                }
                void Bundle(V a,V b,int count,float drop){
                    for(int i=0;i<count;i++){
                        V s=a+X*R(-.134f,.134f)+Y*R(-.061f,.082f)+Z*R(-.151f,.194f);
                        V e=b+X*R(-.117f,.135f)+Y*R(-.103f,.042f)+Z*R(-.121f,.13f);
                        float sag=drop+R(-.193f,.11f);
                        Wire(s,e,sag,R(.009f,.021f),Pick(0x2b2e2f,0x252425,0x464646),18);
                    }
                }
                Bundle(P(-3.242f,11.092f,5.018f),p+Y*4.92f,8,1.308f);
                Bundle(P(-3.292f,10.727f,8.828f),p+Y*8.456f,3,1.638f);
                Bundle(P(4.794f,14.71f,7.476f),q+Y*4.944f,4,1.236f);
                Bundle(P(-3.212f,11.092f,5.119f),q+Y*5.047f,3,1.057f);
                Bundle(q+Y*4.878f,p+Y*4.983f,6,.987f);
                Bundle(q+Y*4.829f,P(-4.419f,35.503f,4.029f),3,.771f);
                Bundle(p+Y*4.893f,P(5.121f,34.236f,4.263f),2,.678f);
                for(int i=0;i<4;i++){
                    V offset=X*(i%2==0?.61f:-.61f)+Y*(8.746f-i/2*.601f);
                    Wire(P(3.298f,10.853f,11.182f)+offset-Y*8.6f,p+offset,.974f+i*.074f,.017f,ink,17);
                    Wire(p+offset,q+offset,.648f+i*.092f,.016f,ink,14);
                    Wire(q+offset,P(-5.789f,33.582f,9.761f+i*.31f),.622f,.017f,ink,12);
                }
                Finish();
                Begin("Gorge - river lights");
                void Lamp(V a,float height,bool pair){
                    const int iron=0x343735;
                    Tube(a-Y*.12f,a+Y*height,.058f,iron,steel,9,.04f);
                    Tube(a,a+Y*.811f,.106f,0x383d3c,paint,10,.088f,true);
                    for(int j=0;j<4;j++){
                        V collar=a+Y*(j<2?.101f+j*.621f:height-.357f+(j-2)*.282f);
                        Tube(collar,collar+Y*.055f,j<2?.117f:.076f,pipe,steel,10,-1,true);
                    }
                    for(int j=0;j<(pair?2:1);j++){
                        V basePt=a+Y*height,d=pair?Z*(j==0?1:-1):V.zero;
                        V l=basePt+d*.39f;
                        if(pair){
                            Beam(basePt,l,.068f,iron);
                            Beam(basePt-Y*.31f,l,.044f,iron);
                        }
                        Slab(l,.352f,.079f,.352f,iron,steel,.012f);
                        Slab(l+Y*.266f,.284f,.451f,.284f,0xffe7c4,1047);
                        Slab(l+Y*.497f,.477f,.041f,.477f,iron,steel);
                        for(int t=0;t<4;t++){
                            V corner=Rad(PI*(.25f+t*.5f));
                            V next=Rad(PI*(.75f+t*.5f));
                            Face(l+Y*.506f+corner*.352f,l+Y*.506f+next*.352f,l+Y*.697f,pipe,steel);
                            Beam(l+corner*.197f,l+corner*.228f+Y*.499f,.032f,iron);
                            Beam(l+Y*.14f+corner*.21f,l+Y*.14f+next*.21f,.023f,iron);
                        }
                        Tube(l+Y*.663f,l+Y*.799f,.039f,iron,steel,7,.017f,true);
                    }
                }
                Lamp(P(-2.717f,14.537f,.072f),3.196f,false);
                Lamp(P(3.578f,21.965f,.075f),3.324f,true);
                Lamp(P(-3.133f,26.342f,.111f),2.827f,true);
                Lamp(P(3.389f,37.501f,.068f),2.968f,false);
                Finish();
                Random.state=saved;
            }
        }
    }
}
