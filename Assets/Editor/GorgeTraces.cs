using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Gorge {
            // A few abandoned belongings stop at the kerbs and the first uphill steps.
            // Keep them independent of the lane silhouette used by the controller.
            static void Hamper(V p,float r,bool packed){
                int bamboo=0xb18a50;
                float h=r*1.268f;
                Tube(p,p+Y*h,r*.684f,0x745734,wood,24,r);
                Tube(p+Y*(h-.072f),p+Y*(h-.064f),r*.984f,0x4c3822,wood,24,-1,true);
                for(int i=0;i<24;i++){
                    V a=Rad(tau*i/24);
                    Tube(p+a*r*.684f,p+a*r+Y*h,.007f,0xb6935b,wood,5);
                }
                for(int j=0;j<=14;j++){
                    float f=j/14f;
                    float rad=Lerp(.692f,1,f)*r;
                    Ring(p+Y*h*f,X*rad,Z*rad,j==14?.014f:.009f,Tone(bamboo,R(.78f,1.1f)),wood,24);
                }
                if(!packed)return;
                for(int i=0;i<6;i++){
                    V u=Rad(i*2.41f);
                    PlainBox(p+Y*(h+.01f)+u*r*.52f,u*.113f,(Y+u*R(-.52f,.56f))*R(.051f,.188f),
                        V.Cross(u,Y)*.081f,Pick(0x71323c,0x714844,0x917960,0x4e5049),1044);
                }
                Wash(p+Y*(h+.076f)+Z*r,X,.22f,.314f,0x985751,false);
            }
            static void Salvage(V p){
                // The wardrobe has been prised off its base and tilted against the slope.
                V a=new V(.994f,-.098f,0).normalized;
                V b=new V(.091f,.912f,-.371f).normalized;
                V c=V.Cross(a,b).normalized;
                V centre=p+b*.612f;
                PlainBox(centre,a*.424f,b*.591f,c*.249f,0x6e4931,wood);
                PlainBox(centre+c*.251f,a*.338f,b*.518f,c*.017f,0x94613a,wood);
                for(int t=-1;t<=1;t+=2){
                    PlainBox(centre+b*.57f*t,a*.438f,b*.041f,c*.281f,0x594435,wood);
                    PlainBox(centre+a*.379f*t+c*.256f,a*.033f,b*.544f,c*.032f,0x735235,wood);
                    PlainBox(centre+b*.209f*t+c*.274f,a*.389f,b*.017f,c*.018f,0x72452b,wood);
                }
                Slab(centre+c*.305f+a*.248f,.042f,.141f,.05f,0x92836b,steel);
                for(int j=0;j<3;j++){
                    V pt=p+X*(.376f+j*.122f)+Z*.081f;
                    Beam(pt,pt+Y*R(.92f,1.28f)-Z*R(.33f,.63f),.062f,frame,wood,.18f);
                }
            }
        }
    }
}
