using System.IO;
using UnityEngine;

// Design review only. Store the actual bind mesh and local bone transforms
// in a compact interchange buffer so the model can be inspected off street.
public sealed partial class HollowBody {
    public void Archive(string folder){
        using(var file=new BinaryWriter(File.Create(Path.Combine(folder,"Bellows.rig")))){
            void Vector(Vector3 v){file.Write(v.x);file.Write(v.y);file.Write(v.z);}
            var indices=mesh.triangles;
            file.Write(joints.Count);file.Write(mesh.vertexCount);file.Write(indices.Length);
            for(int j=0;j<joints.Count;j++){
                file.Write(joints[j].name);file.Write(joints.IndexOf(joints[j].parent));Vector(rest[j]);
            }
            foreach(var v in mesh.vertices)Vector(v);
            foreach(var n in mesh.normals)Vector(n);
            foreach(var c in mesh.colors32){file.Write(c.r);file.Write(c.g);file.Write(c.b);file.Write(c.a);}
            foreach(var w in mesh.boneWeights){file.Write(w.boneIndex0);file.Write(w.boneIndex1);file.Write(w.weight0);file.Write(w.weight1);}
            foreach(var k in indices)file.Write(k);
            const int samples=181;
            file.Write(samples);
            for(int frame=0;frame<samples;frame++){
                float t=frame/30f;
                var pose=new Action{time=t,look=root.TransformPoint(0,1.68f,4.5f),side=1};
                pose.raise=Ease(1.0f,2.33f,t);
                pose.duck=.55f;pose.fold=.58f;pose.tilt=.41f;
                pose.call=Ease(1.85f,2.6f,t)*(1-Ease(3,3.74f,t));
                pose.run=Ease(3,3.49f,t);pose.phase=(t-3)*10.23f;
                pose.extend=Ease(4.8f,5.37f,t);pose.capture=Ease(5.34f,5.89f,t);
                pose.hold=root.TransformPoint(0,1.64f+.35f*pose.capture,.92f);
                Perform(pose);
                foreach(var b in joints){
                    Vector(b.localPosition);var q=b.localRotation;
                    file.Write(q.x);file.Write(q.y);file.Write(q.z);file.Write(q.w);
                }
            }
        }
    }
}
