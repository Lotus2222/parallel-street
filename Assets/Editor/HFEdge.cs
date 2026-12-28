using UnityEngine;
using UnityEditor;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public static partial class BuildLane {
    static partial class Trio {
        static float[] leftHF,rightHF;
        public static void StoreEdges(Walk walk){
            walk.hfLeft=leftHF;
            walk.hfRight=rightHF;
        }
        // The contact surface is a single strip on each side. Its envelope stays
        // inside every measured obstacle and has a bounded slope in both directions.
        static void SmoothKerbs(){
            for(int s=0;s<2;s++){
                int sign=s*2-1;
                const float slope=.395f;
                var line=new float[columns+1];
                for(int i=0;i<=columns;i++)
                    line[i]=Min(edge[s,Max(0,i-1)],edge[s,Min(i,columns-1)]);
                for(int i=1;i<=columns;i++)line[i]=Min(line[i],line[i-1]+stepZ*slope);
                for(int i=columns-1;i>=0;i--)line[i]=Min(line[i],line[i+1]+stepZ*slope);
                for(int pass=0;pass<3;pass++){
                    var src=(float[])line.Clone();
                    for(int i=1;i<columns;i++)line[i]=Min(src[i],.25f*(src[i-1]+2*src[i]+src[i+1]));
                }
                if(s==0)leftHF=line;else rightHF=line;
                var go=new GameObject("HF   Walkway "+s);
                go.transform.SetParent(parent,false);
                V[] v=new V[2*line.Length];
                int[] tri=new int[6*columns];
                for(int i=0;i<=columns;i++){
                    float z=startZ+i*stepZ;
                    int a=i*2,k=i*6;
                    v[a]=At(sign*line[i],G(z)-1.26f,z);
                    v[a+1]=At(sign*line[i],G(z)+4.07f,z);
                    if(i==columns)break;
                    tri[k]=a;tri[k+1]=a+(s==0?1:2);tri[k+2]=a+(s==0?2:1);
                    tri[k+3]=a+1;tri[k+4]=a+(s==0?3:2);tri[k+5]=a+(s==0?2:3);
                }
                var mesh=new Mesh{name=go.name,vertices=v,triangles=tri};
                mesh.RecalculateNormals();mesh.RecalculateBounds();
                string name=cache+go.name+".asset";
                var old=AssetDatabase.LoadAssetAtPath<Mesh>(name);
                if(old){EditorUtility.CopySerialized(mesh,old);Object.DestroyImmediate(mesh);mesh=old;}
                else AssetDatabase.CreateAsset(mesh,name);
                go.AddComponent<MeshCollider>().sharedMesh=mesh;
            }
            edge=null;
        }
    }
}
