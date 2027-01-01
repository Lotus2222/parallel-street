using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Arles {
        static void DarkMountains(){
            Begin("AR Les Alpilles de minuit");
            // Looking uphill towards -Z, the taller shoulder is on the left.
            // The first pass meets the road at x=8. Each ridge has a different
            // skyline, a long folded near slope and a shorter reverse slope.
            Ridge(0,-94.12f,24,0x030509,0x0f1d2b,0x223a48,new[]{
                -166f,32,-124,23,-92,36,-66,20,-51,26,-37,21,-26,28,
                -21,32,-16,39,-11,43,-6,33,1,27,8,21.2f,14,29,
                21,34,25,36,29,40.2f,33,38,41,29,47,27,59,19,
                74,24,93,35,119,22,143,29,166,26
            });
            Ridge(1,-127,21,0x071129,0x193262,0x295081,new[]{
                -191f,35,-131,37,-92,30,-71,45,-53,32,-41,40,-33,43,
                -22,39,-12,34,-3,37,6,33,13,45,20,38,34,31,44,42,
                51,46.5f,60,41,66,35,73,37,82,32,95,28,148,42,191,36
            });
            Ridge(2,-156,23,0x102045,0x204580,0x345893,new[]{
                -212f,39,-144,47,-102,32,-82,39,-65,36,-55,45,-31,34,
                -17,41,-11,46,-2,40,5,38,16,34,21,36,31,44,51,33,
                64,42,85,41,94,46,103,43,136,37,168,45,212,39
            });
            Finish(false);

            void Ridge(int layer,float start,float run,int dark,int blue,int rim,float[] knots){
                const int rows=12, crest=8;
                float left=knots[0],right=knots[knots.Length-2];
                int cols=CeilToInt((right-left)/(1.54f+layer*.57f));
                int first=pts.Count;
                int Id(int u,int v)=>first+u*rows+v;
                float phase=layer*4.87f;
                int segment=0;
                for(int i=0;i<=cols;i++){
                    float x=Lerp(left,right,(float)i/cols);
                    while(segment+4<knots.Length && knots[segment+2]<x)segment+=2;
                    float a=InverseLerp(knots[segment],knots[segment+2],x);
                    float top=Lerp(knots[segment+1],knots[segment+3],Lerp(a,a*a*(3-2*a),.32f));
                    top+=.53f*Sin(x*1.22f+phase)+.33f*Sin(x*2.71f-phase);
                    float distance=run+2.71f*Sin(x*.144f+phase)+1.56f*Cos(x*.31f-phase);
                    for(int j=0;j<rows;j++){
                        // Vertical skirt below the foothills closes off the horizon
                        // when the camera is above the street or near the parapet.
                        float t=Clamp01((j-1f)/(crest-1));
                        float s=(j-crest)/3f;
                        float spur=x+3.3f*(1-t)*Sin(x*.133f+phase)+.9f*Sin(t*6+x*.18f);
                        float fold=.65f*Sin(.72f*spur+phase)+.35f*Cos(.35f*spur+.6f*t);
                        float baseY=layer==0?12.9f+4.45f*Exp(-.021f*(x-8)*(x-8)):5;
                        float height=Lerp(baseY,top,Pow(t,.9f))+2.38f*fold*Sin(PI*t);
                        if(j==0)height=-9;
                        if(j>crest)height=Lerp(top,-8,s);
                        float z=start-distance*t-1.49f*fold*Sin(PI*t)-Max(0,s)*17;
                        float tint=Clamp01(.12f+.51f*t+.24f*fold+.103f*Sin(.17f*x+phase));
                        if(j>crest)tint*=.24f;
                        var paintColor=Color32.Lerp(ColorFor(dark),ColorFor(blue),tint);
                        int pigment=(paintColor.r<<16)|(paintColor.g<<8)|paintColor.b;
                        Pt(new V(x,height,z),Z,pigment,Art);
                        if(i==0||j==0)continue;
                        int n=Id(i,j);
                        Tri(n-rows-1,n-1,n);
                        Tri(n-rows-1,n,n-rows);
                    }
                }
                // Let the brush cross the crests only in short, broken runs.
                // Each mark follows the silhouette in depth, never a screen quad.
                for(int i=1+layer;i<cols;i+=4+(i+layer)%5){
                    V a=pts[Id(i,crest)],b=pts[Id(i+1,crest)];
                    if(Abs(a.x)>108||Sin(a.x*.527f+phase)<-.41f)continue;
                    V edge=V.Lerp(a,b,.13f)+Z*.079f;
                    V end=V.Lerp(a,b,.97f)+Z*.079f;
                    V mid=V.Lerp(edge,end,.61f);
                    Quad(edge,mid-Y*.18f+Z*.21f,end,mid+Y*.094f,rim,Art,Z);
                }
            }
        }
    }
}