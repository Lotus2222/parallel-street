using UnityEngine;
using V=UnityEngine.Vector3;


public static partial class BuildLane
{
    static partial class Rime
    {
        // Contiguous surfaces let old hard snow follow bends and the heel of each
        // retaining wall. The outer edge of a bank tapers underneath the flat grade.
        static void Snowfield(int across,int along,System.Func<float,float,V> place,int color,int material=snow){
            int first=pts.Count,stride=across+1;
            for(int j=0;j<=along;j++)for(int i=0;i<=across;i++){
                float s=i/(float)across,t=j/(float)along;
                V pos=place(s,t);
                int k=pts.Count;
                Pt(pos,V.up,color,material);
                if(i==0||j==0)continue;
                Tri(k-stride-1,k-1,k);Tri(k-stride-1,k,k-stride);
            }
            for(int j=0;j<=along;j++)for(int i=0;i<=across;i++){
                int k=first+j*stride+i;
                V dx=pts[i==across?k:k+1]-pts[i==0?k:k-1];
                V dz=pts[j==along?k:k+stride]-pts[j==0?k:k-stride];
                V n=V.Cross(dz,dx).normalized;
                normals[k]=n.y<0?-n:n;
            }
        }
        static float Noise(float x,float z)=>Mathf.PerlinNoise(x+151.337f,z+61.43f);
        static float Fade(float a,float b,float value)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,value));
        static void Banks(){
            for(int side=-1;side<=1;side+=2){
                Snowfield(53,595,(u,v)=>{
                    float x=1.26f+5.62f*u,z=-14.1f+66.17f*v;
                    float edge=Noise(.72f*side,z*.55f);
                    float run=Noise(x*.892f,z*.43f+side);
                    float lump=Noise(x*2.3f,z*1.81f),fine=Noise(x*8.7f,z*6.2f);
                    float wind=Noise(x*1.074f,z*.297f);
                    float outer=Fade(1.66f,2.28f,x+.403f*(lump-.5f)+.44f*(edge-.5f)+.18f*(fine-.5f));
                    float height=outer*(.159f+.23f*run+.132f*(lump-.44f)+.076f*(fine-.5f));
                    height*=.52f+.68f*wind;
                    height+=Fade(2.48f,3.97f,x)*(.12f+.48f*wind);
                    // The steps are shoveled down to the concrete. Keep the area
                    // behind the bicycle and the adjacent cellar window clear.
                    float clear=1;
                    if(side==1)foreach(float gate in new[]{-7.83f,4.29f,17.3f,31.08f,40.64f}){
                        float dist=Mathf.Abs(gate-z);
                        clear=Mathf.Min(clear,Fade(gate==4.29f?1.53f:1.12f,2.52f,dist+.3f*(edge-.5f)));
                    }
                    else foreach(float gate in new[]{-9.85f,14.72f,26.98f,36.43f})clear=Mathf.Min(clear,Fade(1.05f,2.28f,Mathf.Abs(gate-z)));
                    height*=.032f+.968f*clear;
                    height*=1-.422f*Fade(46,51,z);
                    height+=.39f*Fade(-12.82f,-14.33f,z);
                    return P(x*side,z,height-.034f);
                },0xe0e4e8);
                // A few scallops at the ploughed edge.
                for(int i=0;i<160;i++){
                    float z=R(-13.9f,51.9f);
                    if(side>0&&Mathf.Abs(4.3f-z)<1.54f)continue;
                    float x=side*R(1.69f,2.17f);
                    Drift(P(x,z,-.004f),R(.055f,.22f),R(.033f,.12f),R(.065f,.37f),true,9);
                }
            }
        }
        static void ValleySnow(){
            // Lower talus rises up against the plinths, still revealing their feet.
            Snowfield(185,41,(u,v)=>{
                float x=(u-.5f)*180;
                float z=95.04f+v*(52+.305f*x);
                float n=Noise(x*.064f,z*.086f), detail=Noise(x*.194f,z*.286f);
                float h=Fade(0,.48f,v)*(.29f+6.84f*n+1.78f*(detail-.5f))
                    +3.56f*Fade(.23f,.68f,Mathf.Abs(x*.018f))*Fade(.01f,.63f,v);
                return new V(x,floor+h-.1f,z);
            },0xb6b9b8,ice);
            for(int side=-1;side<=1;side+=2){
                Snowfield(392,21,(u,v)=>{
                    float x=(u-.5f)*170, z=Bend(x)+side*(2.92f+v*4.02f);
                    float n=Noise(x*.42f,z*.673f);
                    float t=v+.11f*(n-.5f);
                    float h=Fade(.083f,.343f,t)*Fade(.882f,.386f,t)*(.15f+.667f*n+.142f*Noise(x*2.37f,z*2.56f));
                    if(side==1)h*=Fade(2.58f,4.62f,Mathf.Abs(x+15.47f))*Fade(2.99f,5.48f,Mathf.Abs(x-16.52f));
                    return new V(x,floor+h-.048f,z);
                },0xdedfe0);
            }
            // Dirty, wind-swept ridgeline immediately below the player's feet.
            Snowfield(183,17,(u,v)=>{
                float x=(u-.5f)*63, z=54.72f+v*1.27f;
                float n=Noise(x*.94f,z*1.251f);
                float h=Fade(.121f,.91f,v+.324f*(n-.5f))*(.113f+.346f*n);
                return new V(x,-5.85f+h*Fade(1.16f,1.76f,Mathf.Abs(x+13.5f)),z);
            },0xd9dcdc);
        }
    }
}
