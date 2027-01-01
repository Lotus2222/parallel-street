using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Arles {
        // Coopered wine barrels under the closed shutters by the steps.
        static void Cask(V p,float scale){
            float Rho(float t)=>scale*(.305f+.058f*Sin(PI*t));
            V Stave(float t,float a)=>p+scale*.918f*t*Y+Rad(a)*Rho(t);
            for(int i=0;i<18;i++){
                float a=i*circle/18,b=(i+1)*circle/18;
                int c=Shade(0x936042,.24f);
                for(int j=0;j<4;j++){
                    float t=j*.25f;
                    Quad(Stave(t,a),Stave(t+.25f,a),Stave(t+.25f,b),Stave(t,b),c,Wood);
                }
                Face(p+Y*(.918f*scale),Stave(1,b),Stave(1,a),0xb18058,Wood);
            }
            foreach(float t in new[]{.034f,.237f,.727f,.927f})
                Tube(p+Y*(t*.918f*scale),p+Y*((t+.048f)*.918f*scale),Rho(t)*1.035f,0x182d32,Metal,18,Rho(t+.048f)*1.035f);
        }
        static void CanalSide(){
            // The end façades need openings too when seen from the quay.
            for(int s=-1;s<=1;s+=2){
                float z=s<0?42.397f:42.538f;
                Begin("AR Maison du quai "+s,s*(s<0?9.22f:8.64f),G(z),z);
                for(int j=-1;j<=1;j++){
                    Bay(new V(j*2.372f,2.026f,.03f),0x317994,j==1,false);
                    Bay(new V(j*2.372f,4.817f,.03f),0x3678a9,j==-1,false);
                }
                Finish();
            }
            Begin("AR Cave du quai");
            Cask(At(4.81f,19.18f,-.054f),1.16f);
            Cask(At(4.37f,19.99f,-.054f),.88f);
            Finish();
        }
    }
}
