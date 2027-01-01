using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Unlisted
    {
        static void Receiver(){
            // The screen's tangent is (-.5,0,-.866) at this rotation. Position
            // and aperture also define the tape UVs in Unlisted.cginc.
            Begin("UT   Living room television",-2.78f,G(3)+1.217f,3,120);
            B(0,-.835f,-.44f,2.056f,.358f,.885f,0x7a4628,timber);
            B(0,-.654f,-.44f,2.168f,.095f,.955f,0xad6a3b,timber);
            for(int i=-1;i<=1;i+=2){
                B(i*.5f,-.852f,.027f,.948f,.233f,.063f,0x97572d,timber);
                B(i*.5f,-.852f,.096f,.239f,.036f,.093f,brass,steel);
                for(int j=0;j<2;j++)B(i*.913f,-1.118f,-.136f-j*.608f,.089f,.376f,.106f,0x713c1f,timber);
            }
            B(.068f,-.586f,-.458f,1.63f,.105f,.614f,coal);
            B(.091f,.034f,-.506f,1.7f,1.173f,.895f,0x352923,timber);
            B(.087f,.037f,-.119f,1.735f,1.186f,.193f,0x99714d,timber);
            B(.009f,0,-.057f,1.425f,1.12f,.121f,0xd8bc8e,steel);
            B(0,0,-.024f,1.39f,1.055f,.08f,0x241f21,steel);
            B(.833f,.036f,-.006f,.207f,1.103f,.072f,0x302a27,steel);
            for(int j=0;j<2;j++){
                V p=A(.835f,.4f-j*.24f,.044f);
                Rod(p,p+V.forward*.066f,.089f,0xdbcda6);
                Rod(p+V.forward*.069f,p+V.forward*.094f,.073f,0x242021);
                Bar(p+A(-.02f,-.061f,.1f),p+A(.02f,.061f,.1f),.014f,.012f,white);
            }
            for(int j=0;j<11;j++)B(.835f,-.391f+j*.033f,.039f,.155f,.01f,.017f,grey,steel);
            Pod(A(.841f,-.45f,.043f),.024f,.024f,.013f,0xff210b,light,12);
            // Rounded glass, mounted proud of the metal bezel.
            V Bulge(int i,int j){
                float u=(i-14)/14f,v=(j-10)/10f;
                return A(.635f*u*(1-.031f*v*v),.47625f*v*(1-.053f*u*u),.027f+.067f*(2-u*u-v*v));
            }
            for(int i=0;i<28;i++)for(int j=0;j<20;j++)
                Quad(Bulge(i,j),Bulge(i+1,j),Bulge(i+1,j+1),Bulge(i,j+1),white,screen);
            Pod(A(0,.628f,-.366f),.173f,.055f,.098f,coal,steel);
            for(int j=-1;j<=1;j+=2){
                V tip=A(j*.661f,.68f+(j==-1?.834f:.66f),-.35f);
                Rod(A(0,.64f,-.365f),tip,.011f,0x837f7b);
                Pod(tip,.023f,.026f,.024f,coal,steel,10);
            }
            Hit(.03f,-.329f,-.438f,2.127f,1.82f,1.018f);
            Finish();
        }
        static void Balloon(V foot,V centre,float r){
            V tie=centre-V.up*(1.44f*r);
            V prev=foot;
            for(int j=1;j<=16;j++){
                float t=j/16f;
                V q=V.Lerp(foot,tie,t)+V.right*(Mathf.Sin(t*6.283f)*r*.163f);
                Rod(prev,q,r*.016f,0xe4e0c7,175);prev=q;
            }
            for(int j=0;j<20;j++){
                V Point(float a,int i){
                    float x=i*Mathf.PI/20,thick=r*Mathf.Sin(x)*(1+.203f*Mathf.Cos(x));
                    return centre+A(thick*Mathf.Cos(a),1.32f*r*Mathf.Cos(x),thick*Mathf.Sin(a));
                }
                for(int k=0;k<36;k++){
                    float a=k*tau/36,b=a+tau/36;
                    void Skin(float t,int row){
                        V p=Point(t,row);
                        V normal=p-centre;normal.y*=.652f;
                        normal.y-=r*.127f;
                        Pt(p,normal.normalized,red,latex);
                    }
                    int start=pts.Count;
                    Skin(a,j);Skin(b,j);Skin(b,j+1);Skin(a,j+1);
                    Tri(start,start+1,start+2);Tri(start,start+2,start+3);
                }
            }
            Tube(tie,tie+V.up*(.14f*r),.112f*r,wine,176,9,.043f*r,true);
        }
    }
}
