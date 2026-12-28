using UnityEngine;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    static partial class Meridian {
        static void CityOfTomorrow(Transform root){
            Folder("63   Science centre",root);
            Begin("ME sunken plaza");
            B(0,-13.45f,164,581,2,239,0xd2a573,78);
            B(0,-8.559f,51.99f,85,9.48f,.56f,petrol,stone);
            for(int i=0;i<43;i++){
                float z=52.29f+i*.347f;
                float y=-3.913f-i*.1991f;
                B(0,y-.242f,z,13.42f,.484f,.35f,0xdebc89,78);
            }
            for(int i=-1;i<=1;i++){
                V a=P3(6.32f*i,-3.01f,52.32f);
                V b=a+P3(0,-8.53f,14.86f);
                Strut(a,b,.051f,brass);
                for(int j=0;j<=7;j++){
                    V p=V.Lerp(a,b,j/7f);
                    Strut(p,p-Y*1.1f,.039f,petrol);
                }
            }
            for(int s=-1;s<=1;s+=2){
                for(int i=0;i<5;i++){
                    float z=53.956f+i*3.042f,y=-4.623f-i*1.684f;
                    Tray(s*24.51f,y-4.21f,z,35.53f,8.42f,3.21f,1.064f,cream,stone);
                    Tray(s*24.51f,y+.04f,z,35.406f,.228f,3.038f,1.017f,0x53723d,79);
                    for(int j=0;j<24;j++){
                        V pt=P3(s*R(7.45f,28),y+.311f,z+R(-.83f,.8f));
                        Bush(pt,P3(.74f,.567f,.612f),Pick(0x556e31,0x20492e,0x76904d),43,1);
                        if(j%3==1)Bush(pt+Y*.433f,P3(.456f,.144f,.367f),Pick(oxide,cream,0xf69b23),24,.64f);
                    }
                    if(i%2==0)Grove(P3(s*(8.14f+R(1,6)),y,z),R(4,6),false,0x6b8334);
                }
                for(int j=0;j<8;j++){
                    float x=s*(8.56f+1.26f*j);
                    Tube(P3(x,-12.5f,71),P3(x,-7.39f,71),.043f,petrol,steel,8);
                    Pod(P3(x,-7.12f,71),.263f,.293f,.263f,light,burn);
                }
                Tray(15.2f*s,-12.312f,77.22f,17.94f,.41f,12.206f,4.94f,chalk);
                Tray(15.2f*s,-12.081f,77.22f,17.33f,.044f,11.7f,4.86f,0x298891,84);
            }
            Finish();
            Orbital.Mobile();
            var flight=root.gameObject.AddComponent<Exhibition>();
            FairGarden();
            // A folded shell hangs between two curving reinforced spines.
            Begin("ME flight terminal",17.1f,-12.47f,104,-14);
            Tray(0,3.34f,1,27,6.88f,12,5.91f,0x163f59,glazing);
            for(int i=-10;i<=10;i++){
                float x=i*1.01f;
                Strut(P3(x,0,-5.04f),P3(x*1.29f,7.462f+.021f*x*x,-5.22f),.118f,brass);
            }
            V Shell(float u,float v){
                return P3(19.64f*u*(1-.177f*v*v),7.53f+6.82f*u*u+3.03f*Pow(v,4)-.77f*v,-1+9.66f*v+1.61f*u*u);
            }
            for(int j=-22;j<22;j++){
                float a=j/22f,b=a+1/22f;
                for(int i=-10;i<10;i++){
                    float v=i*.1f,w=v+.1f;
                    V l=Shell(a,v),r=Shell(b,v),s=Shell(a,w),t=Shell(b,w);
                    Quad(l,s,t,r,chalk,enamel);
                    Quad(l-Y*.31f,r-Y*.31f,t-Y*.31f,s-Y*.31f,0xba8552,wood);
                    if(i==-10||i==9){
                        V left=i<0?l:s,right=i<0?r:t;
                        Quad(left,right,right-Y*.31f,left-Y*.31f,oxide,enamel);
                        Tube(left,right,.146f,oxide,enamel,10);
                    }
                    if(Abs(j)==22||j==21)Tube(j<0?l:r,j<0?s:t,.174f,oxide,enamel);
                    if(j%3==0)Tube(l-Y*.312f,s-Y*.312f,.098f,brass,steel);
                }
            }
            Finish();
            Begin("ME terminal clock",17.1f,-12.47f,104,166);
            Letters("ASTRA",P3(0,4.68f,5.49f),1.466f,cream,lit,1.437f);
            B(0,4.68f,5.267f,12.13f,2.49f,.22f,petrol,enamel);
            Hoop(P3(0,7.22f,5.11f),1.09f,.13f,brass,steel);
            Finish();
            Transit(root);
            TerminalApron();
            Folder("64   Manhattan of tomorrow",root);
            FairSkyline(flight);
            root.GetComponent<Skyrail>().Pose(0);
            flight.Pose(0);
        }
        static void Steamer(float x,float z,float w,int floors,int id,int accent){
            Begin("ME streamline "+id,x,-12.44f,z,x>0?21:-12);
            for(int j=0;j<floors;j++){
                float p=3.42f*j;
                float span=w*(j>floors-4?.812f:1);
                Tray(0,p+1.67f,0,span,3.46f,13.6f,5.77f,0x1c465d,glazing);
                Tray(0,p+.404f,0,span+1.22f,.89f,14.76f,6.35f,j%3==0?accent:chalk,enamel);
                for(int i=-4;i<=4;i++){
                    float u=(span-10.8f)*i*.123f;
                    B(u,p+2.01f,-6.817f,.12f,2.93f,.21f,brass,steel);
                }
            }
            for(int i=-1;i<=1;i++)B(-w*.31f+.643f*i,1.736f*floors,-5.693f,.39f,3.57f*floors,3.71f,chalk,stone);
            Tray(0,3.42f*floors+.23f,0,w*.83f,.64f,13.95f,5,chalk);
            Tube(Y*(floors*3.42f),Y*(floors*3.42f+8.15f),.291f,brass,steel,16,.04f,true);
            Finish();
        }
        static void Transit(Transform root){
            Begin("ME aerial promenade");
            for(int i=-119;i<119;i++){
                V a=Skyrail.Point(i),b=Skyrail.Point(i+1);
                for(int k=-1;k<=1;k++){
                    float y=k==0?-.79f:k>0?-.194f:-1.32f;
                    V normal=V.Cross(b-a,Y).normalized;
                    Box((a+b)*.5f+Y*y,(b-a)*.503f,Y*(k==0?.505f:.127f),normal*(k==0?.53f:.899f),k==1?oxide:k==0?chalk:petrol,enamel);
                }
            }
            for(int j=-7;j<=7;j++){
                float x=j*16.22f+7.46f;
                V p=Skyrail.Point(x);
                for(int s=-1;s<=1;s+=2){
                    V q=P3(x+s*2.93f,-12.74f,p.z);
                    Tube(q,p-Y*1.54f,.27f,chalk,enamel,12,.61f);
                    Strut(q+Y*1.31f-X*(s*.44f),Skyrail.Point(x+s*3.041f)-Y*1.36f,.146f,brass,steel);
                }
            }
            Finish();
            var train=root.gameObject.AddComponent<Skyrail>();
            for(int j=0;j<3;j++){
                Begin("ME comet car "+j);
                train.cars[j]=group;solid=false;
                Tray(0,.69f,0,9.444f,.939f,2.922f,1.36f,oxide,enamel,.213f);
                Tray(0,1.46f,0,9.421f,.89f,2.966f,1.38f,cream,enamel,.19f);
                Tray(0,2.019f,0,9.36f,1.389f,2.911f,1.381f,0x19384d,glazing,.18f);
                Tray(0,2.739f,0,9.392f,.391f,2.979f,1.38f,chalk,enamel,.172f);
                for(int k=-3;k<=3;k++)B(k*1.066f,1.911f,0,.087f,1.34f,2.957f,chalk,enamel);
                for(int s=-1;s<=1;s+=2)B(s*3.31f,.214f,0,1.061f,.434f,1.031f,jet,steel);
                RailDetails(j);
                Finish();
            }
        }
    }
}
