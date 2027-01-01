using UnityEngine;
using V=UnityEngine.Vector3;

public static partial class BuildLane
{
    static void Downpour(Transform root){
        Folder("35   Night rain",root);Random.InitState(93204);
        var old=mat;mat=Surface("Rain");
        for(int cell=0;cell<2;cell++){
            Begin(cell==0?"Rain between eaves":"Channel rain");
            group.gameObject.layer=29;
            for(int j=0;j<(cell==0?21710:16600);j++){
                float z=cell==0?R(-17.49f,52.35f):R(52.35f,97);
                var p=new V(cell==0?R(-4,4):R(-39,39),R(-10,22),z);
                int seed=Random.Range(0,16777216);
                int q=pts.Count;
                Pt(p,V.up,seed,-1,0);Pt(p,V.up,seed,1,0);Pt(p,V.up,seed,1,1);Pt(p,V.up,seed,-1,1);
                Tri(q,q+1,q+2);Tri(q+2,q+3,q);
            }
            Finish(false);
        }
        mat=old;
    }
}
