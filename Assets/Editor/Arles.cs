using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Arles {
        const int Wall=900,Roof=901,Trim=902,Pave=903,Shutter=904,Wood=905,Metal=906,Glow=907,Cloth=908,Board=909,Leaf=910,Petal=911,Ceramic=912,Ink=913,Door=914,Water=915,Pane=916,Art=917,Letter=918,Far=919;
        const int midnight=0x0c1840,azure=0x2066bd,lemon=0xffdf48,cream=0xffe49a;
        const float circle=2*PI;
        static readonly V X=V.right,Y=V.up,Z=V.forward,D=new V(0,-.072f,1);
        static V At(float x,float z,float h=0)=>new V(x,G(z)+h,z);
        static V Rad(float a)=>Cos(a)*X+Sin(a)*Z;
        static V XY(float a)=>Cos(a)*X+Sin(a)*Y;
        static int Shade(int color,float v=.1f)=>Tone(color,R(1-v,1+v));
        static void Block(V p,float w,float h,float d,int color,int k=Wall,float bevel=0){
            if(bevel>0)RoundBox(p,X*(w*.5f),Y*(h*.5f),Z*(d*.5f),Min(bevel,Min(w,Min(h,d))*.34f),color,k);
            else B(p.x,p.y,p.z,w,h,d,color,k);
        }
        static void Oval(V p,V u,V v,V w,int c,int tag,int steps=9,int rings=5){
            int start=pts.Count;
            V a=u/Max(.000001f,u.sqrMagnitude),b=v/Max(.000001f,v.sqrMagnitude),d=w/Max(.000001f,w.sqrMagnitude);
            for(int j=0;j<=rings;j++){
                float t=PI*(j/(float)rings-.5f),s=Cos(t);
                for(int i=0;i<steps;i++){
                    float f=circle*i/steps,x=s*Cos(f),y=Sin(t),z=s*Sin(f);
                    Pt(p+x*u+y*v+z*w,(a*x+b*y+d*z).normalized,c,tag);
                    if(j==0)continue;
                    int k=start+(j-1)*steps+i,n=start+(j-1)*steps+(i+1)%steps;
                    if(j>1)Tri(k,k+steps,n);
                    if(j<rings)Tri(n,k+steps,n+steps);
                }
            }
        }
        public static void Build(){
            Material old=mat;
            mat=studyOnly?new Material(Shader.Find("Lane/Arles")):Surface("Arles");
            try{
                lightSeeds.Clear();
                Trio.StartKerbs();
                Street();
                Cafe();
                Trio.EndKerbs();
                NorthGate();
                Rhone();
                BakeHalos();
            }finally{mat=old;}
        }
    }
}