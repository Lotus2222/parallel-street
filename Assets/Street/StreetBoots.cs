using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Walk {
    internal const int LegsLayer=25, LegsBit=1<<LegsLayer;
    readonly SkinnedMeshRenderer[] legs=new SkinnedMeshRenderer[2];
}

internal sealed partial class SoldierRig {
    // The view rig has its own hip, two thighs, shin plates, kneepads and
    // ankles. Reuse the suits' bind coordinates, compacting the mesh so
    // invisible backpack, hand and head vertices are never skinned here.
    Transform[] view;
    static int ViewIndex(int i)=>i<3?0:1+(i-3)/PerSide*4+(i-3)%PerSide;
    internal void BindLegs(SkinnedMeshRenderer renderer,Mesh source){
        if(view==null){
            view=new Transform[9];
            for(int i=0;i<bones.Length;i++){
                if(i==Chest||i==Head||i>=3&&(i-3)%PerSide>=Upper)continue;
                var joint=new GameObject("View "+bones[i].name).transform;
                joint.SetParent(root,false);
                view[ViewIndex(i)]=joint;
            }
        }
        var pose=new Matrix4x4[view.Length];
        for(int i=0;i<bones.Length;i++){
            if(i==Chest||i==Head||i>=3&&(i-3)%PerSide>=Upper)continue;
            pose[ViewIndex(i)]=bind[i];
        }
        var points=source.vertices;var normals=source.normals;
        var tangents=source.tangents;var uv=source.uv;var weights=source.boneWeights;
        var index=new int[points.Length];
        int count=0;
        for(int i=0;i<points.Length;i++){
            int joint=weights[i].boneIndex0;
            bool arm=joint>=3&&(joint-3)%PerSide>=Upper;
            if(points[i].y>=1.04f||arm){index[i]=-1;continue;}
            int k=index[i]=count++;
            points[k]=points[i];normals[k]=normals[i];tangents[k]=tangents[i];uv[k]=uv[i];
            var w=weights[i];
            if(points[k].y>.95f)w=Blend(Pelvis,Pelvis,0);
            w.boneIndex0=ViewIndex(w.boneIndex0);w.boneIndex1=ViewIndex(w.boneIndex1);
            w.boneIndex2=ViewIndex(w.boneIndex2);w.boneIndex3=ViewIndex(w.boneIndex3);
            weights[k]=w;
        }
        var ids=source.triangles;
        var lower=new List<int>(ids.Length/2);
        for(int i=0;i<ids.Length;i+=3){
            int a=index[ids[i]],b=index[ids[i+1]],c=index[ids[i+2]];
            if(a<0||b<0||c<0)continue;
            lower.Add(a);lower.Add(b);lower.Add(c);
        }
        var mesh=new Mesh{name=source.name+" • legs",indexFormat=count<65535?
            UnityEngine.Rendering.IndexFormat.UInt16:UnityEngine.Rendering.IndexFormat.UInt32};
        mesh.SetVertices(points,0,count);mesh.SetNormals(normals,0,count);
        mesh.SetTangents(tangents,0,count);mesh.SetUVs(0,uv,0,count);
        System.Array.Resize(ref weights,count);
        mesh.bindposes=pose;mesh.boneWeights=weights;
        mesh.SetTriangles(lower,0);
        renderer.sharedMesh=mesh;
        renderer.bones=view;
    }
    // Fit each segment between two joints. The correction is along the bone,
    // leaving the armour's width, the kneepad and the entire boot rigid.
    static Quaternion Segment(Transform bone,Vector3 origin,Vector3 axis,Vector3 target){
        Vector3 size=Vector3.one;
        size.y=Sqrt(Max(.01f,target.sqrMagnitude-axis.x*axis.x-axis.z*axis.z))/Abs(axis.y);
        var q=Quaternion.FromToRotation(Vector3.Scale(size,axis),target);
        bone.SetLocalPositionAndRotation(origin,q);
        bone.localScale=size;
        return q;
    }
    void ViewLeg(int j,int s,float low,float move,Vector3 fieldHip,Vector3 fieldKnee,Vector3 ankle,Quaternion foot){
        if(view==null)return;
        int k=ViewIndex(j);
        // Give the near thigh room under the lens. Both rigs finish at
        // exactly the same ankle transform, including pitch, yaw and roll.
        var hips=bones[Pelvis];
        Vector3 seat=new Vector3(0,-.069f*(1-low),-.436f+.096f*low);
        if(s<0)view[0].SetLocalPositionAndRotation(hips.localPosition+seat,hips.localRotation);
        var hip=fieldHip+seat;
        var knee=fieldKnee+new Vector3(s*(.018f+.015f*low),-.026f*(1-low),-.184f+.043f*low);
        // Split the foreshortening across the two links when the leading
        // boot is extended. Keep the knee on its own side during strafes.
        knee.z+=.10f*move*Clamp01((ankle.z+.03f)*3);
        knee.x=s*Max(.096f,knee.x*s);
        var thigh=Segment(view[k+Thigh],hip,rest[j+Shin]-rest[j+Thigh],knee-hip);
        var shin=Segment(view[k+Shin],knee,rest[j+Boot]-rest[j+Shin],ankle-knee);
        view[k+Knee].SetLocalPositionAndRotation(knee,Quaternion.Slerp(thigh,shin,.50f));
        view[k+Boot].SetLocalPositionAndRotation(ankle,foot);
    }

    readonly bool[] planted=new bool[2];
    internal readonly bool[] strike=new bool[2];
    bool wasGrounded;
    readonly RaycastHit[] groundHits=new RaycastHit[8];
    readonly Vector3[] grounds=new Vector3[2];
    readonly float[] heights=new float[2];

    internal Vector3 Sole(int side){
        int i=side>0?0:1;
        var ankle=bones[Side(side)+Boot];
        var heel=ankle.TransformPoint(HeelPad(i));var toe=ankle.TransformPoint(ToePad(i));
        var n=root.TransformVector(grounds[i]).normalized;
        return Vector3.Lerp(heel,toe,Clamp(.5f+Vector3.Dot(heel-toe,n)*12,.2f,.8f));
    }

    readonly Vector3[] lockedFeet=new Vector3[2],previousGoals=new Vector3[2];
    void EaseStride(ref Vector3 goal,int foot,float move,bool down,float dt,bool grounded){
        // A planted shoe remains in street coordinates. Release the lock on
        // quick turns, reversals or stops instead of dragging one leg across
        // the other. Limit only abrupt changes, never steady stride speed.
        if(dt>0&&grounded&&wasGrounded){
            var held=root.InverseTransformPoint(lockedFeet[foot]);
            held.y=goal.y;
            if(down&&planted[foot]&&move>.8f){
                float drift=(held-goal).magnitude;
                goal=Vector3.Lerp(goal,held,1-Ramp(.018f,.115f,drift));
            }
            var last=previousGoals[foot];
            float speed=down?4.1f:7.8f;
            if(move<.96f)speed=Lerp(1.45f,speed,move);
            goal=Vector3.MoveTowards(last,goal,dt*speed);
        }
        previousGoals[foot]=goal;
        lockedFeet[foot]=root.TransformPoint(goal);
    }

    Quaternion GroundBoot(ref Vector3 goal,int foot,bool grounded,float dt){
        Vector3 point=root.TransformPoint(new Vector3(goal.x,0,goal.z+.044f));
        Vector3 normal=Vector3.up;
        float height=0;
        if(grounded){
            float nearest=.52f;
            int count=Physics.RaycastNonAlloc(point+Vector3.up*.27f,Vector3.down,groundHits,
                nearest,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            for(int i=0;i<count;i++){
                var hit=groundHits[i];
                if(hit.normal.y<.62f||hit.distance>=nearest||hit.transform==root.parent)continue;
                nearest=hit.distance;
                normal=root.InverseTransformVector(hit.normal).normalized;
                height=hit.point.y-point.y+normal.z*.044f/normal.y;
            }
        }
        float k=dt<=0||!wasGrounded?1:1-Exp(-49*dt);
        grounds[foot]=Vector3.Lerp(grounds[foot],normal,k);
        heights[foot]=Lerp(heights[foot],height,k);
        goal.y+=heights[foot];
        return Quaternion.FromToRotation(Vector3.up,grounds[foot]);
    }
}
