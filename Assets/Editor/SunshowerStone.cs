using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using P=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Sunshower {
            // A folded blade or a five-lobed maple. Water gathers the litter at
            // the margin, leaving a few copper leaves along the walking line.
            static void FallenLeaf(V p,V d,V w,int c,int i){
                if(Abs(p.x)<1.38f&&i%4!=0)return;
                if(Abs(p.x)>1.84f&&Abs(p.x)<2.496f)return;
                if(Abs(p.x)>2.5f)p-=Y*.01f;
                p-=Y*.003f;
                V mid=p+Y*.005f;
                if(i%3!=0){
                    V end=p+d+Y*.009f;
                    for(int side=-1;side<=1;side+=2){
                        V u=w*side;
                        int tint=side>0?c:Tone(c,.76f);
                        Face(p-d,p+u*.67f-d*.32f,mid,tint,litter);
                        Face(p+u*.67f-d*.32f,p+u*.59f+d*.22f,mid,tint,litter);
                        Face(p+u*.59f+d*.22f,end,mid,tint,litter);
                    }
                }else{
                    for(int j=-2;j<=2;j++){
                        float a=j*.884f;
                        V tip=(d*Cos(a)+w*Sin(a)*1.89f)*(1-.14f*Abs(j));
                        V b=V.Cross(Y,tip)*.242f;
                        V e=p+tip+Y*(.003f+.003f*Abs(j));
                        Face(mid,p+tip*.433f+b,e,c,litter);
                        Face(mid,e,p+tip*.433f-b,Tone(c,.76f),litter);
                    }
                    Face(mid+w*.055f,mid-w*.055f,p-d*.787f,Tone(c,.64f),litter);
                }
            }
            static void Coping(float x,float z,float h,float w,float height,int c){
                float u=PerlinNoise(3.17f*x,z*1.86f);
                var p=Ground(x,z,h+(u-.5f)*.019f);
                RoundBox(p,X*(w*.5f+(u-.5f)*.021f),Y*(height*.5f),D*.32f,.012f,c,rock);
            }
            // A single bed of split andesite. Clip the stones to one another in plan
            // so joints meet at real corners, even on the little pieces by the drains.
            // Collision still comes from the common street surface.
            static void Flagstones(){
                var sites=new List<P>();
                var shades=new List<float>();
                for(float z=-15;z<52;){
                    float len=R(.43f,.79f),x=-1.891f;
                    while(x<1.885f){
                        float w=R(.53f,1.13f);if(x+w>1.48f)w=1.89f-x;
                        float offset=R(-.038f,-.032f)+.035f;
                        sites.Add(new P(x+w*.5f,z+len*.5f+offset*52f));
                        shades.Add(R(.84f,1.13f));
                        x+=w;
                    }
                    z+=len;
                }
                var old=Random.state;
                Random.InitState(42114);
                try{
                    for(int s=-1;s<=1;s+=2){
                        for(float z=-14.7f;z<52;z+=R(.28f,.64f)){
                            var q=new P(s*R(1.72f,1.87f),z);
                            if(sites.Exists(v=>(v-q).sqrMagnitude<.067f))continue;
                            sites.Add(q);shades.Add(R(.77f,.98f));
                        }
                    }
                    var polygon=new List<P>(12);
                    var temp=new List<P>(12);
                    for(int i=0;i<sites.Count;i++){
                        P a=sites[i];
                        polygon.Clear();
                        polygon.Add(new P(-1.885f,-15.1f));polygon.Add(new P(1.885f,-15.1f));
                        polygon.Add(new P(1.885f,52.1f));polygon.Add(new P(-1.885f,52.1f));
                        for(int j=0;j<sites.Count;j++){
                            P b=sites[j],axis=b-a;
                            if(j==i||axis.sqrMagnitude>4.9f)continue;
                            P centre=(a+b)*.5f;
                            axis.y*=1.457f;
                            temp.Clear();
                            P last=polygon[polygon.Count-1];
                            float d=Vector2.Dot(last-centre,axis);
                            foreach(P current in polygon){
                                float e=Vector2.Dot(current-centre,axis);
                                if((e>0)!=(d>0))temp.Add(Vector2.Lerp(last,current,d/(d-e)));
                                if(e<=0)temp.Add(current);
                                d=e;last=current;
                            }
                            var swap=polygon;polygon=temp;temp=swap;
                        }
                        int slate=Pick(0x87877d,0x888679,0x737b7a,0x7a8081,0x8e887e,0x7a796e);
                        DressStone(a,polygon,Tone(slate,shades[i]));
                    }
                }finally{Random.state=old;}
            }
            static void DressStone(P a,List<P> polygon,int c){
                float seed=R(0,.245f),periphery=SmoothStep(0,1,InverseLerp(1,1.84f,Abs(a.x)));
                float elevation=R(-.002f,.011f)+.006f*(PerlinNoise(a.x+.89f,a.y*.894f)-.4f);
                float tiltX=R(-.011f,.011f),tiltZ=R(-.011f,.011f);
                V normal=new V(-tiltX,1,.072f-tiltZ).normalized;
                var edges=new List<P>(28);
                int n=polygon.Count;
                for(int j=0;j<n;j++){
                    P p=polygon[j],q=polygon[(j+1)%n];
                    float distance=(p-q).magnitude;
                    if(distance<.028f)continue;
                    float pad=Min(.22f,R(.018f,.062f)/distance);
                    edges.Add(Vector2.Lerp(p,q,pad));
                    if(distance>.22f){
                        float u=R(.31f,.67f);
                        P middle=Vector2.Lerp(p,q,u);
                        if(R()<.43f){
                            edges.Add(Vector2.Lerp(p,q,u-.076f));
                            edges.Add(Vector2.MoveTowards(middle,a,R(.009f,.038f)));
                            edges.Add(Vector2.Lerp(p,q,u+.11f));
                        }else edges.Add(Vector2.MoveTowards(middle,a,R(-.003f,.01f)));
                    }
                    edges.Add(Vector2.Lerp(p,q,1-pad));
                }
                if(edges.Count<3)return;
                int start=pts.Count;
                void Vertex(P uv,float height,V up,float relief,float tint){
                    Pt(Ground(uv.x,uv.y,height),up,Tone(c,tint),slabs,relief);
                    ids[ids.Count-1]=new P(slabs+seed,relief);
                }
                Vertex(a,elevation+.005f,normal,1,1.035f);
                for(int j=0;j<edges.Count;j++){
                    P p=edges[j],dir=(p-a).normalized;
                    P lip=p-dir*R(.004f,.011f),flat=lip-dir*R(.009f,.029f);
                    float y=elevation+(p.x-a.x)*tiltX+(p.y-a.y)*tiltZ+R(-.0024f,.0024f);
                    V outwards=X*dir.x+Z*dir.y;
                    Vertex(flat,y,normal,.126f,R(.91f,1.04f));
                    Vertex(lip,y-R(.007f,.016f),(normal*.62f+outwards).normalized,0,.71f);
                    Vertex(lip,-.039f,outwards,0,.32f);
                    int v=start+1+j*3,u=start+1+((j+1)%edges.Count)*3;
                    Tri(start,u,v);Joint(v,u,u+1,v+1);Joint(v+1,u+1,u+2,v+2);
                }
                for(int j=0;j<edges.Count;j++){
                    var p=edges[j];
                    float y=elevation;
                    if(R()<periphery*.24f&&y>-.008f){
                        V anchor=Ground(p.x,p.y,y-.005f);
                        for(int k=0;k<5;k++){
                            V d=Polar(k*2.41f)*.003f;
                            Face(anchor-d,anchor+d,anchor+Polar(k)*R(.009f,.031f)+Y*R(.019f,.064f),Tone(0x7c912d,R(.53f,1.02f)),foliage);
                        }
                    }
                }
            }
        }
    }
}

