using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // A compact two-ended estate court. All fixtures share one playing
        // surface, one centre and a local axis pointing into play at either end.
        static void SchoolCourt(){
            const float x=10,z=69.39f,deck=.127f,half=9.405f,side=5.79f;
            const float stripe=.062f,paint=deck+.014f;
            const int white=0xf2e8cd,apron=0x547368,clay=0xa2563d,key=0x416a60;
            B(x,deck-.09f,z,13.26f,.18f,21.02f,apron,wall);

            // No tubular outlines or projecting strips. The arcs and stripes are
            // diffuse, upward-facing paint surfaces with a small depth bias.
            void Patch(float cx,float cz,float w,float d,int tint,float y){
                V p=At(cx,y,cz),u=V.right*(w*.5f),v=V.forward*(d*.5f);
                Quad(p-u-v,p-u+v,p+u+v,p+u-v,tint,wall,V.up);
            }
            void Arc(float cz,float radius,float start,float end,int n){
                V p=At(x,paint+.002f,cz);
                V Ray(float angle)=>At(Cos(angle),0,Sin(angle));
                float inner=radius-stripe*.5f,outer=radius+stripe*.5f;
                V u=Ray(start);
                for(int j=1;j<=n;j++){
                    V v=Ray(Lerp(start,end,j/(float)n));
                    Quad(p+u*inner,p+v*inner,p+v*outer,p+u*outer,white,wall,V.up);
                    u=v;
                }
            }
            Patch(x,z,2*side,2*half,clay,deck+.005f);
            Patch(x,z,side*2,stripe,white,paint);
            Arc(z,1.296f,0,tau,64);
            for(int s=-1;s<=1;s+=2){
                const float lane=1.79f,line=4.16f,board=1.03f,hoop=board+.378f,three=4.852f;
                float baseline=z-s*half,free=baseline+line*s;
                float a=s>0?0:PI;
                Patch(x+side*s,z,stripe,2*half+stripe,white,paint);
                Patch(x,baseline,2*side-stripe,stripe,white,paint);
                Patch(x,baseline+s*line*.5f,lane*2,line,key,deck+.009f);
                Patch(x,free,2*lane-stripe,stripe,white,paint);
                Arc(free,1.296f,a,a+PI,36);
                for(int j=0;j<10;j++)Arc(free,1.296f,a+PI+j*PI/10,a+PI+(j+.53f)*PI/10,3);
                Arc(baseline+s*hoop,three,a,a+PI,70);
                for(int t=-1;t<=1;t+=2){
                    Patch(x+t*lane,baseline+s*line*.5f,stripe,line,white,paint);
                    Patch(x+t*three,baseline+s*hoop*.5f,stripe,hoop,white,paint);
                    for(int j=0;j<4;j++)
                        Patch(x+t*(lane+.088f),baseline+s*(1.27f+j*.697f),.166f,stripe,white,paint);
                }
                Basket(At(x,deck,baseline+board*s),s,board+.724f);
                // Posts, continuous top and bottom rails and taut square mesh.
                // Leave a pedestrian opening at each end of the side screens.
                const float run=18.79f;
                float fx=x+s*6.525f;
                for(int j=0;j<=7;j++){
                    float u=z-run*.5f+run*j/7;
                    B(fx,deck+1.389f,u,.079f,2.786f,.079f,bottle,rail);
                    B(fx,deck+2.799f,u,.085f,.035f,.085f,0x44665d,rail);
                    if(j==7)continue;
                    for(int k=1;k<12;k++)
                        B(fx,deck+1.42f,u+run*k/84,.011f,2.614f,.011f,bottle,rail);
                }
                for(int j=0;j<=12;j++){
                    float w=j==0||j==12?.049f:.011f;
                    B(fx,deck+.11f+.218f*j,z,w,w,run,bottle,rail);
                }
            }
        }

        static void Basket(V face,int inward,float reach){
            // Local origin is directly under the front of the backboard.
            // Positive depth is in front, negative is behind it.
            const int frame=0x295449,oxide=0xac4020,cord=0xf4e4c7;
            V Pnt(float x,float h,float depth)=>face+At(x,h,inward*depth);
            void Part(float x,float h,float d,float w,float height,float depth,int c,int mat=rail){
                V p=Pnt(x,h,d);
                B(p.x,p.y,p.z,w,height,depth,c,mat);
            }
            Part(0,.076f,-reach,.566f,.152f,.56f,0x897e6b,stone);
            Part(0,.172f,-reach,.394f,.054f,.396f,frame);
            Part(0,1.543f,-reach,.183f,2.741f,.162f,frame);
            Part(0,1.074f,-reach,.222f,1.74f,.215f,0x385f58,wall);
            V head=Pnt(0,2.854f,-reach),neck=Pnt(0,3.176f,-.174f);
            Edge(head,neck,.153f,frame,rail,.133f);
            Edge(Pnt(0,1.979f,-reach),V.Lerp(head,neck,.7f),.094f,frame);
            // Welded rear cradle, steel strap corners and through bolts.
            Part(0,3.285f,-.109f,1.384f,.087f,.085f,frame);
            Part(0,3.12f,-.136f,.284f,.394f,.13f,frame);
            for(int t=-1;t<=1;t+=2){
                Part(t*.63f,3.423f,-.084f,.076f,.877f,.061f,frame);
                Edge(Pnt(0,2.868f,-reach),Pnt(.63f*t,3.756f,-.111f),.062f,frame);
                Edge(V.Lerp(head,neck,.43f),Pnt(.63f*t,3.285f,-.114f),.054f,frame);
                for(int j=0;j<2;j++){
                    float y=3.059f+j*.738f;
                    Tube(Pnt(t*.63f,y,-.142f),Pnt(t*.63f,y,-.112f),.034f,0x94907a,rail,8,-1,true);
                }
            }
            // Painted steel board. Its face and the ring's mounting plate
            // meet at depth zero. No target or part of the rim on the back.
            Part(0,3.425f,-.03f,1.8f,1.05f,.06f,0xe8dfc8,wall);
            for(int t=-1;t<=1;t+=2){
                Part(t*.88f,3.425f,-.028f,.04f,1.05f,.073f,frame);
                Part(0,3.425f+t*.505f,-.028f,1.72f,.04f,.073f,frame);
                Part(t*.272f,3.252f,.004f,.046f,.45f,.008f,oxide,wall);
                Part(0,3.252f+t*.202f,.004f,.498f,.046f,.008f,oxide,wall);
            }
            Part(0,3.023f,.022f,.185f,.166f,.044f,oxide);
            Part(0,3.035f,.097f,.124f,.029f,.145f,oxide);
            for(int t=-1;t<=1;t+=2)
                Edge(Pnt(t*.057f,2.964f,.037f),Pnt(t*.057f,3.035f,.154f),.017f,oxide);
            V hoop=Pnt(0,3.039f,.378f);
            Loop(hoop,V.right*.236f,V.forward*.236f,.011f,0xd84c21,40);
            // Open-bottom knotted net with staggered rows of diamonds.
            V Knot(int l,int k){
                float a=tau/12*(k+.5f*l);
                float r=.236f-.1f*Sin(l*.26f);
                return hoop+At(r*Cos(a),-.079f*l,r*Sin(a));
            }
            for(int k=0;k<12;k++)for(int l=0;l<5;l++){
                V p=Knot(l,k);
                Tube(p,Knot(l+1,k),.0047f,cord,wall,5);
                Tube(p,Knot(l+1,k-1),.0047f,cord,wall,5);
            }
        }
    }
}
