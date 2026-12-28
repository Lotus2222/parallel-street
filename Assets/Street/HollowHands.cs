using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public sealed partial class HollowBody {
    // Traveller's cuffs and hands are their own meshes. They reach to the
    // actual moving wrists and leave the frame as the player's grip fails.
    readonly Transform[] gloves=new Transform[2];
    readonly Mesh[] handMesh=new Mesh[2];
    void MakeArms(){
        for(int i=0;i<2;i++){
            int s=2*i-1;
            var g=new GameObject("Traveller cuff");
            gloves[i]=g.transform;
            gloves[i].SetParent(root,false);
            int coat=0x39474a,cloth=0x273239,stitch=0x94785b,leather=0x936347;
            Barrel(0,-1,Y(-.506f),Y(-.022f),coat,.084f,new[]{1.42f,1.28f,1.26f,1.19f,1.25f,1.02f,.98f,.88f,.975f,.91f,.71f});
            Link(0,cloth,Y(-.076f),Y(.008f),.069f,1,20);
            for(int j=0;j<6;j++)Link(0,j==1?stitch:boot,Y(-.069f+j*.013f),Y(-.063f+j*.013f),.070f,1,20);
            Egg(0,leather,Y(.048f),.053f,.101f,.037f,16,s*-6);
            for(int j=0;j<4;j++){
                float x=s*(j-1.47f)*.025f;
                float h=.189f-.016f*Abs(j-1);
                V b=P(x,.093f,0);
                V k=P(x*.97f,h-.04f,.029f);
                V e=P(x*.9f,h-.037f,.086f);
                V tip=P(x*.82f,h-.073f,.103f);
                Cord(0,leather,.0142f,new[]{b,k,e,tip},.69f,10);
                foreach(var p in new[]{k,e,tip})Egg(0,leather,p,.012f,.013f,.012f,10);
                Link(0,wire,b-Z(.019f),k-Z(.014f),.0016f);
            }
            Cord(0,leather,.019f,new[]{P(-s*.022f,.029f,0),P(-s*.063f,.056f,.029f),P(-s*.061f,.09f,.075f)},.76f,12);
            Egg(0,leather,P(-s*.061f,.09f,.075f),.016f,.016f,.016f,10);
            var m=handMesh[i]=new Mesh{name="Traveller sleeve and grip"};
            m.SetVertices(vertices);m.SetColors(ink);m.SetUVs(1,vertices);m.SetTriangles(index,0);m.RecalculateNormals();
            g.AddComponent<MeshFilter>().sharedMesh=m;g.AddComponent<MeshRenderer>().sharedMaterial=skin;
            g.SetActive(false);
            vertices.Clear();index.Clear();ink.Clear();weights.Clear();
        }
    }
    public void Relax(){foreach(var t in gloves)if(t)t.gameObject.SetActive(false);}
    public void Release(){
        if(contact)Object.Destroy(contact);if(patch)Object.Destroy(patch);
        foreach(var m in handMesh)if(m)Object.Destroy(m);
        if(mesh)Object.Destroy(mesh);if(root)Object.Destroy(root.gameObject);
    }
    public void Resist(Transform cam,float grasp,float t){
        for(int i=0;i<2;i++){
            var g=gloves[i];g.gameObject.SetActive(grasp>.01f);
            int s=i*2-1;
            V near=V.Lerp(Hand(i),joints[elbow[i]].position,.242f);
            V goal=near+root.forward*.062f-V.up*(.046f+.012f*Sin(t*31+s));
            V from=cam.position+root.right*(s*.233f)+root.forward*.1f-V.up*.479f;
            V up=(near-from).normalized;
            g.SetPositionAndRotation(V.Lerp(from,goal,grasp),Q.LookRotation(-root.forward,up)*Q.Euler(-14,0,-s*11));
        }
    }
}
