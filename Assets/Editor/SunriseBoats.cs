using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
    static partial class Sunrise {
        static void Hull(float l,float b,float h,int color,bool hold){
            // Vary beam and sheer together and build a second set of strakes
            // for the inside of the open hull, with thwarts across its ribs.
            V At(float t,float u,int side){
                float width=b*(.13f+.87f*Sqrt(u))*Pow(Max(.0001f,1-t*t),.61f);
                return new V(side*width,h*(u-.38f+.245f*t*t+.047f*t),t*l);
            }
            for(int i=0;i<26;i++){
                float t0=i/13f-1,t1=(i+1)/13f-1;
                for(int s=-1;s<=1;s+=2){
                    for(int j=0;j<6;j++){
                        float a=j/6f,m=(j+1)/6f;
                        V p=At(t0,a,s),q=At(t1,a,s),r=At(t1,m,s),v=At(t0,m,s);
                        Quad(p,q,r,v,j<2?0x462f2b:j==5?Tone(color,1.38f):Tone(color,1+j*.035f),boat);
                        if(hold){
                            V inset=East(-s*.039f);
                            Quad(p+inset,q+inset,r+inset,v+inset,j%2==0?0x634a3a:0x75533f,timber);
                        }
                    }
                    V a0=At(t0,1,s),a1=At(t1,1,s);
                    Tube(a0,a1,b*.041f,hold?0x99724d:0x455058,timber,6);
                    Tube(At(t0,.827f,s),At(t1,.827f,s),b*.013f,0xd5ad71,boat,5);
                    if(!hold)Quad(At(t0,.937f,s),At(t1,.937f,s),At(t1,.937f,0),At(t0,.937f,0),0x725a41,timber);
                }
            }
            if(!hold)return;
            B(0,h*.076f,0,1.05f*b,.076f,1.61f*l,0x513e33,timber);
            for(int j=-1;j<=1;j++)B(0,h*.452f,l*.466f*j,2*b*(j==0?.927f:.791f),.065f,.29f,0x957456,timber);
        }
        static void Dory(float x,float z,float yaw,float k){
            Begin("IS Canot "+floats.Count,x,tide,z,yaw);
            Hull(2.17f*k,.683f*k,.696f*k,Pick(0x1f3943,0x254954,0x1d303d),true);
            V a=new V(-.297f,.405f,-1.46f)*k,b=new V(.391f,.492f,1.36f)*k;
            Tube(a,b,.028f,0xb1845b,timber,7);
            Edge(a,a+(a-b)*.168f,.101f,0x967452,timber,.038f);
            for(int j=0;j<3;j++)Loop(new V(-.02f,.367f+j*.023f,-.954f)*k,East(.197f*k),North(.107f*k),.017f,0xb89a6c,18);
            Tube(new V(0,.252f,1.998f)*k,new V(0,.792f,2.176f)*k,.048f,tar,timber);
            Finish();floats.Add(group);
        }
        static void Lugger(float x,float z,float yaw,float k,bool sail){
            Begin("IS Lougre "+floats.Count,x,tide,z,yaw);
            Hull(5.4f*k,1.56f*k,1.83f*k,0x2c434b,false);
            V bow=North(7.64f*k)+Up(2.21f*k);
            Tube(Up(.92f*k)+North(3.03f*k),bow,.088f,0x66513c,timber,8,.051f);
            V peak=Up(12.47f*k)+North(1.41f*k);
            Tube(North(1.27f*k)+Up(.61f),peak,.111f,0x533d2e,timber,10,.062f);
            Tube(peak,bow,.022f,iron,metal,5);
            Tube(peak,North(-5.29f*k)+Up(1.51f*k),.021f,iron,metal,5);
            for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++)Tube(peak-Up(1.91f*k),new V(1.46f*s,1.04f,.083f-j*.479f)*k,.016f,tar,metal,5);
            B(0,1.31f*k,-1.34f*k,1.86f*k,.592f*k,2.471f*k,0x765d4c,timber);
            Tube(Up(8.31f*k)-North(2.86f*k),Up(1.14f*k)-North(2.77f*k),.074f,0x605043,timber);
            V gaff=new V(-2.58f,10.15f,-1.77f)*k,boom=new V(1.58f,8.16f,3.63f)*k;
            Tube(gaff,boom,.076f,tar,timber);
            Tube(gaff,peak-Up(.44f),.019f,iron,metal,5);
            if(sail){
                V bottomA=new V(-2.47f,2.16f,-1.81f)*k,bottomB=new V(1.83f,2.67f,3.84f)*k;
                for(int j=0;j<12;j++){
                    V At(float u,float v)=>V.Lerp(V.Lerp(gaff,boom,u),V.Lerp(bottomA,bottomB,u),v)
                        +new V(.64f,-.31f,-.65f)*Sin(u*PI)*Sin(v*PI)*k;
                    float u0=j/12f,u1=(j+1)/12f;
                    for(int m=0;m<6;m++){
                        float a=m/6f,b=(m+1)/6f;
                        Quad(At(u0,a),At(u0,b),At(u1,b),At(u1,a),Tone(0xbaa689,1-.08f*Cos(j*.76f)),linen);
                    }
                }
                Face(peak-Up(1.95f*k),new V(0,2.36f,2.86f)*k,bow,0xba8360,linen);
            }
            Face(peak,peak-Up(.65f*k),peak-East(2.11f*k)-Up(.13f*k),0xb24f30,boat);
            Finish(false);floats.Add(group);
        }
        static void Steamer(float x,float z,float yaw,float k){
            Begin("IS Remorqueur "+floats.Count,x,tide,z,yaw);
            Hull(10.436f*k,2.38f*k,2.83f*k,0x263941,false);
            B(0,2.057f*k,.21f*k,3.52f*k,1.62f*k,8.86f*k,0x42525a,timber);
            B(0,3.56f*k,2.57f*k,3.61f*k,1.632f*k,2.81f*k,0x536062,timber);
            B(0,4.452f*k,2.57f*k,3.96f*k,.166f*k,3.31f*k,0x344659,metal);
            Tube(Up(2.16f*k),Up(7.97f*k),.712f*k,0x393838,metal,16,.67f*k,true);
            Tube(Up(6.71f*k),Up(7.29f*k),.711f*k,0x994b31,metal,16);
            for(int s=-1;s<=1;s+=2){
                V mast=North(s*7.06f*k);
                Tube(mast+Up(1.22f*k),mast+Up(11.37f*k),.112f,tar,timber,9,.062f);
                Tube(mast+Up(11.34f*k),mast*1.37f+Up(1.89f*k),.024f,tar,metal,4);
                Tube(mast+Up(11.34f*k),Up(3.78f*k),.027f,tar,metal,5);
                Tube(mast+Up(7.72f*k)-East(2.21f*k),mast+Up(7.72f*k)+East(2.21f*k),.065f,tar,timber,5);
                for(int j=0;j<4;j++)B(s*1.84f*k,3.654f*k,(1.721f+.546f*j)*k,.079f,.554f*k,.4f*k,0x273541,timber);
            }
            Finish(false);floats.Add(group);
        }
    }
}
