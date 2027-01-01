using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        // Each strip and splash keeps its launch velocity and time of flight.
        // The GPU advances water in the local frame without a particle emitter per spout.
        sealed class FountainWater {
            readonly List<V> starts=new List<V>();
            readonly List<Vector4> corners=new List<Vector4>(),motion=new List<Vector4>();
            readonly List<Vector2> seeds=new List<Vector2>();
            readonly List<int> indices=new List<int>();
            readonly System.Random rng=new System.Random(54981);
            const float g=9.81f;
            float Roll(float lo,float hi)=>Lerp(lo,hi,(float)rng.NextDouble());
            V Offset(float r){
                float a=Roll(0,2*PI);
                return new V(Cos(a),0,Sin(a))*r*Roll(.18f,1);
            }
            void Pair(V start,V velocity,float duration,float age,float width,float style,float phase,float fade,bool connect){
                int i=starts.Count;
                for(int s=-1;s<=1;s+=2){
                    starts.Add(start);
                    corners.Add(new Vector4(s,age,width,style));
                    motion.Add(new Vector4(velocity.x,velocity.y,velocity.z,duration));
                    seeds.Add(new Vector2(phase,fade));
                }
                if(!connect)return;
                indices.Add(i-2);indices.Add(i);indices.Add(i-1);
                indices.Add(i-1);indices.Add(i);indices.Add(i+1);
            }
            void Drop(V origin,V velocity,float duration,float width,int style,float fade){
                float offset=Roll(0,1);
                Pair(origin,velocity,duration,-1,width,style,offset,fade,false);
                Pair(origin,velocity,duration,1,width,style,offset,fade,true);
            }
            void Stream(V a,V end,float lift,float r,int kind,float opacity){
                float vy=Sqrt(2*g*Max(.001f,lift));
                float time=(vy+Sqrt(vy*vy+2*g*(a.y-end.y)))/g;
                V v=(end-a)/time;
                v.y=vy;
                float phase=Roll(0,1);
                int count=kind==0?40:22;
                for(int j=0;j<=count;j++)
                    Pair(a,v,time,(float)j/count,r,kind,phase,opacity,j!=0);
                int drops=kind==0?46:14;
                for(int j=0;j<drops;j++){
                    // Aeration increases towards the end of the fall.
                    V dv=Offset(Roll(.06f,.34f))+V.up*Roll(-.126f,.142f);
                    float spray=Clamp(time*1.65f,.36f,1);
                    V sv=v+dv*spray;
                    float flight=(sv.y+Sqrt(sv.y*sv.y+2*g*(a.y-end.y)))/g;
                    Drop(a,sv,flight,Roll(.007f,.023f)*spray*(kind==0?1:.73f),2,Roll(.44f,.97f)*opacity);
                }
            }
            void Impact(V centre,float size,int count){
                for(int i=0;i<count;i++){
                    V p=centre+Offset(size*.33f);
                    V scatter=Offset(1.59f)*size;
                    scatter.y=Roll(.68f,2.62f)*Sqrt(size);
                    Drop(p,scatter,2*scatter.y/g,Roll(.007f,.034f)*Sqrt(size),3,Roll(.24f,.87f));
                    if(i%4==0)
                        Drop(p+V.up*.026f,scatter*.57f,1.14f*scatter.y/g,Roll(.12f,.372f)*size,4,Roll(.073f,.209f));
                }
            }
            public void Spout(V a,V end,float lift,float width,float scale){
                Stream(a,end,lift,width,0,.94f);
                for(int k=0;k<3;k++)Stream(a,end+Offset(.23f*scale),lift*Roll(.876f,1.097f),width*Roll(.29f,.48f),1,.63f);
                Impact(end,scale,76);
            }
            public void Spill(V p,V d,float radius,float high,float below,float landing,float span,float scale){
                V across=V.Cross(V.up,d);
                for(int j=-3;j<=3;j++){
                    float f=j/3f;
                    V start=p+(d*radius+V.up*high+across*f*span*.5f)*scale;
                    V target=p+(d*(landing+Roll(-.073f,.074f))+V.up*below+across*f*span*.708f)*scale;
                    Stream(start,target,.0012f*scale,(.046f+.017f*(1-Abs(f)))*scale,1,Roll(.38f,.77f));
                    if(j%3==0)Impact(target,.47f*scale,13);
                }
            }
            public void Plume(V p,float s){
                for(int j=0;j<15;j++){
                    V a=Offset(.087f),turn=Offset(.71f);
                    float height=j<3?Roll(1.74f,2.016f):Roll(.59f,1.71f);
                    V start=p+(a+V.up*5.526f)*s;
                    V end=p+(turn+V.up*5.298f)*s;
                    Stream(start,end,height*s,Roll(.024f,.064f)*s,j<3?0:1,.68f);
                    Impact(end,.452f,12);
                }
            }
            public void Apply(string name,Bounds bounds){
                var sceneObject=new GameObject(name);
                sceneObject.transform.SetParent(group,false);
                var data=new Mesh {name=name,indexFormat=starts.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
                data.SetVertices(starts);
                data.SetUVs(0,corners);data.SetUVs(1,motion);data.SetUVs(2,seeds);
                data.SetTriangles(indices,0);
                data.bounds=bounds;
                string path=cache+name+".asset";
                var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if(old){EditorUtility.CopySerialized(data,old);Object.DestroyImmediate(data);data=old;}
                else AssetDatabase.CreateAsset(data,path);
                sceneObject.AddComponent<MeshFilter>().sharedMesh=data;
                var mr=sceneObject.AddComponent<MeshRenderer>();
                mr.sharedMaterial=Surface("Acqua");
                mr.shadowCastingMode=ShadowCastingMode.Off;
                mr.receiveShadows=false;
                mr.lightProbeUsage=LightProbeUsage.Off;
                triangles+=indices.Count/3;
            }
        }
    }
}
