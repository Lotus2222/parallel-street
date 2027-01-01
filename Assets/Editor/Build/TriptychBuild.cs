using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public static partial class BuildLane {
    static readonly int[] triptych={5,14,StreetIndex.Futuro};
    [MenuItem("Lane/Update Jacaranda, Pomegranate and Tidelands")]
    public static void TriptychBake(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        if(walk.BakeIndex!=StreetIndex.Portico-1 || walk.BakeCount!=StreetIndex.Total+1 ||
           !walk.patio.name.EndsWith("Calle de la jacaranda") ||
           !walk.BakeRoot(13).name.EndsWith("Pomegranate") ||
           !walk.BakeRoot(StreetIndex.Futuro-1).name.EndsWith("Tidelands"))
            throw new InvalidDataException("Expected the complete 30-street scene");
        Surface("Opal");Surface("Contact");
        Refit(walk,5,JacarandaLane);
        foreach(int slot in new[]{14,StreetIndex.Futuro}){
            occluders.Clear();shaping=false;triangles=0;mat=walk.usualSkin;
            int index=slot-StreetIndex.FirstExtra;
            var old=walk.additions[index];
            var updated=Trio.Districts(index,index+1)[index];
            updated.transform.SetSiblingIndex(old.transform.GetSiblingIndex());
            walk.additions[index]=updated;
            Object.DestroyImmediate(old);
            if(slot==StreetIndex.Futuro)BindDinamo(walk);
            else {
                BindNar(walk);
                    walk.laneOcclusion[slot-1]=Occlusion(updated,slot,true);
                walk.courtOcclusion[slot-1]=Occlusion(updated,slot,false);
                BakeElevations(walk,slot-1);
            }
            Debug.Log($"REFIT {slot} faces={triangles}");
        }
        occluders.Clear();
        SaveRefit(walk);
        WindowSurvey();
        StalkerSurvey();
    }
    // Run in a fresh editor process so the reflection camera sees the reimported
    // mesh buffers even on drivers that cache the previous GPU copy.
    public static void TriptychPackage(){
        EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        BakeElevations(walk,4);
        BakeElevations(walk,13);
        SaveRefit(walk);
        Package();
    }
    public static void TriptychSurvey(){
        EditorSceneManager.OpenScene(scenePath);
        var walk=GameObject.Find("Walking").GetComponent<Walk>();
        var path=System.Environment.GetEnvironmentVariable("TRIPTYCH_REVIEW")??"Review/Triptych";
        Directory.CreateDirectory(path);
        int initial=walk.BakeIndex;
        foreach(int slot in triptych){
            walk.Survey(slot-1);
            new SkinAudit().Check(walk,slot);
            SurveyReach(walk,slot);
        }
        walk.Survey(initial);
        walk.TriptychViews(path,1440);
    }

    // Compare the distance actually available to a standing capsule with
    // rendered surfaces. Sample both walking and jumping eye heights.
    static void SurveyReach(Walk walk,int slot){
        var body=walk.GetComponent<CharacterController>();
        body.enabled=false;
        Physics.SyncTransforms();
        const int samples=1304;
        const float step=.05f,first=-13.59f;
        float[] height={.36f,.76f,1.12f,1.45f,1.57f,1.67f,1.82f,1.97f,2.11f,2.24f,2.32f};
        var reach=new float[2,samples];
        var worst=new float[2,samples];
        var part=new string[2,samples];
        for(int i=0;i<samples;i++){
            float z=first+i*step;
            var p=new Vector3(0,G(z)+.035f,z)+body.center;
            var dy=Vector3.up*(body.height*.5f-body.radius);
            for(int s=0;s<2;s++){
                var dir=s==0?Vector3.left:Vector3.right;
                if(!Physics.CapsuleCast(p-dy,p+dy,body.radius,dir,out var hit,4f))
                    throw new InvalidDataException("Missing street edge at "+z);
                reach[s,i]=hit.distance+body.skinWidth;
            }
        }
        foreach(var filter in walk.BakeRoot(slot-1).GetComponentsInChildren<MeshFilter>()){
            var box=filter.GetComponent<Renderer>().bounds;
            if(box.min.x>3.1f||box.max.x< -3.1f||box.max.z<first||box.min.z>52)continue;
            var mesh=filter.sharedMesh;
            var v=mesh.vertices;var indices=mesh.triangles;
            var matrix=filter.transform.localToWorldMatrix;
            string name=filter.name;
            for(int j=0;j<v.Length;j++){
                var p=matrix.MultiplyPoint3x4(v[j]);
                v[j]=new Vector3(p.x,p.y-G(p.z),(p.z-first)/step);
            }
            for(int k=0;k<indices.Length;k+=3){
                var a=v[indices[k]];var b=v[indices[k+1]];var c=v[indices[k+2]];
                var lo=Vector3.Min(a,Vector3.Min(b,c));var hi=Vector3.Max(a,Vector3.Max(b,c));
                if(lo.x>3.1f||hi.x< -3.1f||lo.z>=samples||hi.z<0||hi.y<height[0]||lo.y>height[height.Length-1])continue;
                var u=b-a;var t=c-a;
                float det=u.z*t.y-u.y*t.z;
                if(Mathf.Abs(det)<1e-7f)continue;
                int start=Mathf.Max(0,Mathf.CeilToInt(lo.z)),end=Mathf.Min(samples-1,Mathf.FloorToInt(hi.z));
                foreach(float h in height){
                    if(h<lo.y||h>hi.y)continue;
                    for(int i=start;i<=end;i++){
                        float l=((i-a.z)*t.y-(h-a.y)*t.z)/det,m=(u.z*(h-a.y)-u.y*(i-a.z))/det;
                        if(l<0||m<0||l+m>1)continue;
                        float x=a.x+l*u.x+m*t.x;int s=x<0?0:1;
                        float overlap=reach[s,i]+(h>=1.45f?.12f:.165f)-Mathf.Abs(x);
                        if(overlap>worst[s,i]){
                            worst[s,i]=overlap;
                            part[s,i]=$"{name} x={x:F2} h={h:F2}";
                        }
                    }
                }
            }
        }
        int hits=0;
        for(int s=0;s<2;s++)for(int i=0;i<samples;i++){
            if(part[s,i]==null)continue;
            hits++;
            if(i==0||part[s,i-1]==null||i%6==0)
                Debug.Log($"EDGE {slot} z={first+i*step:F2} {part[s,i]} intrusion={worst[s,i]:F3}");
        }
        Debug.Log($"REACH {slot} samples={samples*2} risks={hits}");
    }
}
