using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // Adjacent arch segments share their radial cuts. No overlapping front caps.
        static void BathArch(V p,float rx,float ry,float w,float depth,int col,int k,int side=1){
            V Point(int j,float inset){
                float a=PI*j/24;
                return p+At((rx+inset)*Cos(a),side*(ry+inset)*Sin(a),0);
            }
            V f=V.forward*(depth*.5f);
            for(int j=0;j<24;j++){
                int a=side>0?j:j+1,b=side>0?j+1:j;
                V u=Point(a,-w*.5f),v=Point(a,w*.5f),x=Point(b,-w*.5f),y=Point(b,w*.5f);
                Quad(u+f,v+f,y+f,x+f,col,k);
                Quad(x-f,y-f,v-f,u-f,col,k);
                Quad(v+f,v-f,y-f,y+f,col,k);
                Quad(x+f,x-f,u-f,u+f,col,k);
            }
        }

        // Form the reflective bands in the same skin as the float.
        static void BathRing(V centre,float radius,float tube,int col,bool striped=false){
            const int count=40,segments=10;
            int Section(int i,int tint){
                int start=pts.Count;
                float angle=tau*(i%count)/count;
                V radial=At(Cos(angle),Sin(angle),0);
                for(int j=0;j<segments;j++){
                    float t=tau*j/segments;
                    V n=radial*Cos(t)+V.forward*Sin(t);
                    Pt(centre+radius*radial+tube*n,n,tint,rail);
                }
                return start;
            }
            int previous=col,last=Section(0,col);
            for(int i=0;i<count;i++){
                // Duplicate only the painted seam, keeping a crisp colour boundary.
                int tint=striped&&i%10>=4&&i%10<6?paper:col;
                int a=tint==previous?last:Section(i,tint),b=Section(i+1,tint);
                for(int j=0;j<segments;j++){
                    int h=(j+1)%segments;
                    Tri(a+j,b+j,b+h);Tri(a+j,b+h,a+h);
                }
                previous=tint;last=b;
            }
        }

        // Every clock in 909 reads 09:09. The pool gate faces the opposite way.
        static void BathClock(V centre,float r,int side){
            V f=V.forward*(r*side);
            V Ray(float minute){
                float a=tau*minute/60;
                return r*At(-side*Sin(a),Cos(a),0);
            }
            int ink=0x484d79;
            Tube(centre,centre+f*.161f,r,ink,rail,40,-1,true);
            Tube(centre+f*.15f,centre+f*.21f,r*.906f,0xffedcd,glow,40,-1,true);
            V p=centre+f*.228f;
            for(int i=0;i<60;i+=r>1?1:5){
                bool hour=i%5==0;
                V v=Ray(i);
                Edge(p+v*(hour?.668f:.786f),p+v*.864f,(hour?.065f:.023f)*r,i%15==0?0xd24d59:ink,rail,.047f*r);
            }
            Edge(p-Ray(45.75f)*.118f,p+Ray(45.75f)*.53f,.093f*r,ink,rail,.063f*r);
            Edge(p+f*.041f-Ray(9)*.15f,p+f*.041f+Ray(9)*.762f,.056f*r,0xd24d59,rail,.068f*r);
            Tube(p,p+f*.125f,.094f*r,0xe99a55,brass,12,-1,true);
        }
    }
}
