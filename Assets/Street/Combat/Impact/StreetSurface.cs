using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

internal enum SurfaceKind { Stone,Metal,Glass,Wood,Dirt,Water }

internal struct SurfaceHit {
    public float distance;
    public V point,normal;
    // Original convex face in world space. A triangle repeats c as d.
    public V a,b,c,d;
    public SurfaceKind kind;
    public Transform owner;
}

public partial class Walk {
    // The lane's BoxColliders constrain walking. Windows, rails, signs and
    // frontage details are in the render meshes, often thousands per mesh.
    // Index runs stay in the mesh's own space, including on moving vehicles.
    const int surfaceRun=3*128;
    [Serializable]
    sealed class SurfaceRuns {
        public Mesh mesh;
        public Bounds[] boxes;
    }
    [SerializeField,HideInInspector] SurfaceRuns[] bakedSurfaces;
    Dictionary<Mesh,Bounds[]> surfaceRuns;
    readonly List<MeshRenderer> surfaceRenderers=new List<MeshRenderer>(160);
    readonly List<SurfaceCandidate> surfaceQueue=new List<SurfaceCandidate>(32);
    struct SurfaceCandidate : IComparable<SurfaceCandidate> {
        public MeshRenderer renderer;
        public float entry;
        public int CompareTo(SurfaceCandidate other)=>entry.CompareTo(other.entry);
    }

    // Read Unity's underlying streams directly. Never copy the distant city
    // into managed memory on a trigger press. The street builder writes one
    // triangle submesh and stores its surface code in the first UV channel.
    readonly ref struct SurfaceData {
        readonly ReadOnlySpan<ushort> shorts,halfTags;
        readonly ReadOnlySpan<int> ints;
        readonly ReadOnlySpan<float> xyz,tags;
        readonly int stride,start,uvStep,uvStart,baseVertex,first;
        public readonly int count;
        public SurfaceData(Mesh.MeshData data){
            this=default;
            if(data.subMeshCount!=1||!data.HasVertexAttribute(VertexAttribute.Position)
                ||data.GetVertexAttributeFormat(VertexAttribute.Position)!=VertexAttributeFormat.Float32)return;
            var sub=data.GetSubMesh(0);
            if(sub.topology!=MeshTopology.Triangles)return;
            count=sub.indexCount;baseVertex=sub.baseVertex;first=sub.indexStart;
            if(data.indexFormat==IndexFormat.UInt16)shorts=data.GetIndexData<ushort>().AsReadOnlySpan();
            else ints=data.GetIndexData<int>().AsReadOnlySpan();
            int stream=data.GetVertexAttributeStream(VertexAttribute.Position);
            xyz=data.GetVertexData<float>(stream).AsReadOnlySpan();
            stride=data.GetVertexBufferStride(stream)/4;
            start=data.GetVertexAttributeOffset(VertexAttribute.Position)/4;
            const VertexAttribute uv=VertexAttribute.TexCoord0;
            if(!data.HasVertexAttribute(uv))return;
            stream=data.GetVertexAttributeStream(uv);
            if(data.GetVertexAttributeFormat(uv)==VertexAttributeFormat.Float32){
                tags=data.GetVertexData<float>(stream).AsReadOnlySpan();
                uvStep=data.GetVertexBufferStride(stream)/4;
                uvStart=data.GetVertexAttributeOffset(uv)/4;
            }else if(data.GetVertexAttributeFormat(uv)==VertexAttributeFormat.Float16){
                halfTags=data.GetVertexData<ushort>(stream).AsReadOnlySpan();
                uvStep=data.GetVertexBufferStride(stream)/2;
                uvStart=data.GetVertexAttributeOffset(uv)/2;
            }
        }
        int Index(int i)=>baseVertex+(shorts.IsEmpty?ints[first+i]:shorts[first+i]);
        public V P(int i){
            int j=start+Index(i)*stride;
            return new V(xyz[j],xyz[j+1],xyz[j+2]);
        }
        public int Code(int i){
            int j=uvStart+Index(i)*uvStep;
            return !tags.IsEmpty?RoundToInt(tags[j]):!halfTags.IsEmpty?RoundToInt(HalfToFloat(halfTags[j])):0;
        }
        bool Quad(int i)=>i>=0&&i+5<count&&Index(i)==Index(i+3)&&Index(i+2)==Index(i+4);
        public void Face(int i,Matrix4x4 m,ref SurfaceHit hit){
            int q=Quad(i)?i:Quad(i-3)?i-3:-1;
            if(q>=0){
                var a=P(q);var b=P(q+1);var c=P(q+2);var d=P(q+5);
                V n=V.Cross(b-a,c-a);
                // Reject a neighbour across a crease, even if indices match.
                if(Abs(V.Dot(n,d-a))<=.00015f*n.magnitude&&V.Dot(n,V.Cross(c-a,d-a))>0
                   &&V.Dot(n,V.Cross(c-b,d-b))>0&&V.Dot(n,V.Cross(d-b,a-b))>0){
                    hit.a=m.MultiplyPoint3x4(a);hit.b=m.MultiplyPoint3x4(b);
                    hit.c=m.MultiplyPoint3x4(c);hit.d=m.MultiplyPoint3x4(d);
                    return;
                }
            }
            hit.a=m.MultiplyPoint3x4(P(i));hit.b=m.MultiplyPoint3x4(P(i+1));
            hit.d=hit.c=m.MultiplyPoint3x4(P(i+2));
        }
    }

#if UNITY_EDITOR
    // The build scene gets only a small set of local bounds. Editor play
    // and old scenes use the same intersection code without this fast path.
    internal void IndexStreetSurfaces(){
        var runs=new List<SurfaceRuns>();
        var seen=new HashSet<Mesh>();
        var parts=new List<MeshFilter>();
        for(int w=1;w<=Worlds+1;w++){
            Street(w>Worlds?Unlisted:w).GetComponentsInChildren(true,parts);
            if(w==1){
                foreach(var r in sharedStreet)if(r&&r.TryGetComponent<MeshFilter>(out var mf))parts.Add(mf);
                if(hills)parts.AddRange(hills.GetComponentsInChildren<MeshFilter>(true));
            }
            foreach(var mf in parts){
                var mesh=mf.sharedMesh;
                if(!mesh||!mesh.isReadable||!seen.Add(mesh)||mesh.vertexCount<2048)continue;
                using var access=Mesh.AcquireReadOnlyMeshData(mesh);
                var data=new SurfaceData(access[0]);
                if(data.count==0)continue;
                var boxes=new Bounds[(data.count+surfaceRun-1)/surfaceRun];
                for(int b=0;b<boxes.Length;b++){
                    int from=b*surfaceRun,end=Min(data.count,from+surfaceRun);
                    V lo=data.P(from),hi=lo;
                    for(int j=from+1;j<end;j++){
                        var p=data.P(j);lo=V.Min(lo,p);hi=V.Max(hi,p);
                    }
                    boxes[b].SetMinMax(lo-V.one*.001f,hi+V.one*.001f);
                }
                runs.Add(new SurfaceRuns{mesh=mesh,boxes=boxes});
            }
        }
        bakedSurfaces=runs.ToArray();
        Debug.Log("STREET SURFACES indexed "+runs.Count+" meshes");
    }
#endif

    // UV.x is authored by the street builders. Some ranges are reused by
    // different worlds: painted shutters in Haifeng share a number with
    // the Zone's enamel, and the desert and moor both start at 400.
    public static bool ArlesDetail(int tag)=>tag==910||tag==911||tag==913||tag==917||tag==918;

    static bool SurfaceType(int w,int k,string shader,V p,out SurfaceKind kind){
        kind=SurfaceKind.Stone;
        switch(shader){
            case "Lane/Acqua":case "Lane/HarbourWater":case "Lane/GorgeRiver":
                kind=SurfaceKind.Water;return true;
            case "Lane/MeridianGlass":case "Lane/Acrylic":case "Lane/StairGlass":
                kind=SurfaceKind.Glass;return true;
        }
        if(k==5||k==52||k==82||k==97||k==102||k==111||k==113||k==149||k==151)return false;
        if(w==StreetIndex.Matera&&k>=900){
            if(k==907||k==908||k==910||k==915)return false;
            if(k==904)kind=SurfaceKind.Wood;
            if(k==905||k==911)kind=SurfaceKind.Metal;
            if(k==912)kind=SurfaceKind.Water;
            return true;
        }
        if(w==StreetIndex.Plain){
            if(shader=="Lane/PlainMist"||k==985||k==986||k>=1000)return false;
            if(k==982||k==992)kind=SurfaceKind.Metal;
            if(k==983)kind=SurfaceKind.Wood;
            if(k==984||k==988||k==989||k==990)kind=SurfaceKind.Glass;
            if(k==996)kind=SurfaceKind.Water;
            if(k>=980)return true;
        }
        if(w==StreetIndex.Bastion&&k>=950&&k<=975){
            if(k>=966)return false;
            if(k==954)kind=SurfaceKind.Wood;
            if(k==951||k==963||k==961&&Abs(p.x)>1.58f)kind=SurfaceKind.Dirt;
            if(k==950||k==952||k==955||k==956||k==958||k==959||k==962||k==964)kind=SurfaceKind.Metal;
            return true;
        }
        if(w==StreetIndex.Arles&&k>=900&&k<=919){
            if(ArlesDetail(k))return false;
            if(k==904||k==905||k==909||k==914)kind=SurfaceKind.Wood;
            if(k==906)kind=SurfaceKind.Metal;
            if(k==907||k==916)kind=SurfaceKind.Glass;
            if(k==915)kind=SurfaceKind.Water;
            return true;
        }
        if(w==StreetIndex.Moor&&k>=400){
            if(k==416||k==417||k==419||k==420||k==421||k==425)return false;
            if(k==405||k==414||k==415)kind=SurfaceKind.Wood;
            if(k==406)kind=SurfaceKind.Metal;
            if(k==407||k==408)kind=SurfaceKind.Glass;
            if(k==409||k==410||k==412)kind=SurfaceKind.Dirt;
            if(k==418||k==427)kind=SurfaceKind.Water;
            return true;
        }
        if(w==StreetIndex.Futuro&&k>=400){
            if(k==403||k==413)kind=SurfaceKind.Glass;
            if(k==401||k==411)kind=SurfaceKind.Metal;
            if(k==420&&(Abs(p.x)>2.95f||p.z>52||p.z< -14))kind=SurfaceKind.Dirt;
            return true;
        }
        if(w==StreetIndex.Zone&&k>=210&&k<=227){
            if(k==219||k==227)return false;
            if(k==212||k==213||k==216||k==217||k==221)kind=SurfaceKind.Metal;
            if(k==214||k==222)kind=SurfaceKind.Wood;
            if(k==215)kind=SurfaceKind.Glass;
            if(k==218||k==220)kind=SurfaceKind.Dirt;
            return true;
        }
        if(w==StreetIndex.Shaft&&k>=212&&k<=221){
            // The pump district uses 215 for painted iron and 219 for lit panes.
            if(k==212||k==213||k==215||k==216)kind=SurfaceKind.Metal;
            if(k==219)kind=SurfaceKind.Glass;
            return true;
        }
        if(w==StreetIndex.Haifeng&&k==222||w==StreetIndex.Portico&&(k==270||k==273)
           ||w==StreetIndex.Sunrise&&k==615||w==StreetIndex.Shambhala&&(k>=620&&k<=624||k==611)
           ||w==StreetIndex.Sunshower&&k>=506&&k<=511
           ||w==StreetIndex.Pomegranate&&(k==910||k==911||k==912||k==913||k==914))return false;
        if(w==StreetIndex.Gorge&&k>=1020){
            if(k>=1030&&k<=1035||k>=1050)return false;
            if(k==1023||k==1024||k==1037)kind=SurfaceKind.Metal;
            if(k==1025)kind=SurfaceKind.Wood;
            return true;
        }
        switch(k){
            // Rainport.Pane bakes the curtains into the front glass when lit.
            // Both warm and unlit panes must crack, unlike their alloy frames.
            case 3:case 15:case 16:case 19:case 34:case 35:case 38:case 40:case 63:case 72:
            case 91:case 99:case 110:case 123:case 129:case 144:case 145:case 154:
            case 165:case 169:case 173:case 194:case 233:case 234:case 264:
                kind=SurfaceKind.Glass;break;
            case 4:case 22:case 32:case 33:case 41:case 58:case 59:case 60:case 71:
            case 124:case 143:case 146:case 153:case 170:case 190:case 191:case 201:
            case 217:case 223:case 269:case 274:case 514:case 605:case 606:
            case 907:case 627:case 631:case 633:case 707:case 806:case 810:
                kind=SurfaceKind.Metal;break;
            case 24:case 46:case 62:case 77:case 101:case 128:case 142:case 162:
            case 904:case 262:case 501:case 503:case 602:case 702:case 803:case 812:
                kind=SurfaceKind.Wood;break;
            case 26:case 79:case 95:case 122:case 127:case 155:case 166:
            case 265:case 505:case 520:case 521:case 821:case 822:
                kind=SurfaceKind.Dirt;break;
            case 39:case 48:case 49:case 65:case 96:case 150:case 180:case 235:case 518:case 818:case 819:
                kind=SurfaceKind.Water;break;
            case 604:if(w==StreetIndex.Sunrise)kind=SurfaceKind.Glass;break;
            case 608:if(w==StreetIndex.Sunrise)kind=SurfaceKind.Wood;break;
        }
        return true;
    }

    void QueueSurface(MeshRenderer r,Ray ray,float limit){
        if(!r||!r.enabled||r.forceRenderingOff||!r.gameObject.activeInHierarchy||
           (eye.cullingMask&(1<<r.gameObject.layer))==0||r.shadowCastingMode==ShadowCastingMode.ShadowsOnly)return;
        if(!r.bounds.IntersectRay(ray,out float entry)||entry>limit)return;
        surfaceQueue.Add(new SurfaceCandidate{entry=entry,renderer=r});
    }

    bool TryStreetSurface(Ray ray,float limit,out SurfaceHit hit){
        hit=default;
        if(limit<=.02f||!eye)return false;
        int w=World;
        Street(w).GetComponentsInChildren(false,surfaceRenderers);
        foreach(var r in surfaceRenderers)QueueSurface(r,ray,limit);
        if(hills&&hills.activeInHierarchy){
            hills.GetComponentsInChildren(false,surfaceRenderers);
            foreach(var r in surfaceRenderers)QueueSurface(r,ray,limit);
        }
        foreach(var r in sharedStreet)QueueSurface(r,ray,limit);
        if(hillWall)QueueSurface(hillWall,ray,limit);
        surfaceRenderers.Clear();
        surfaceQueue.Sort();
        if(surfaceRuns==null){
            surfaceRuns=new Dictionary<Mesh,Bounds[]>();
            if(bakedSurfaces!=null)foreach(var set in bakedSurfaces)
                if(set.mesh)surfaceRuns[set.mesh]=set.boxes;
        }
        hit.distance=limit;
        foreach(var part in surfaceQueue){
            if(part.entry>hit.distance)break;
            CastSurface(part.renderer,ray,w,ref hit);
        }
        surfaceQueue.Clear();
        return hit.owner!=null;
    }

    void CastSurface(MeshRenderer r,Ray ray,int w,ref SurfaceHit hit){
        if(!r.TryGetComponent<MeshFilter>(out var mf))return;
        Mesh mesh=mf.sharedMesh;
        if(!mesh||!mesh.isReadable||!r.sharedMaterial)return;
        // Allow only scenery passes. Excludes sky, weather, the wrist, the
        // actor, black residue, and all previous impact meshes and particles.
        string shader=r.sharedMaterial.shader.name;
        switch(shader){
            case "Lane/Summer":case "Lane/Backwater":case "Lane/Tempera":
            case "Lane/Smalt":case "Lane/Haifeng":case "Lane/Fell":case "Lane/Opal":
            case "Lane/Sunrise":case "Lane/Sunshower":case "Lane/Shambhala":
            case "Lane/Bastion":case "Lane/Pomegranate":case "Lane/Expressionism":case "Lane/Gorge":case "Lane/GorgeRiver":case "Lane/Arles":case "Lane/Matera":case "Lane/HarbourWater":
            case "Lane/Acqua":case "Lane/MeridianGlass":case "Lane/Acrylic":
            case "Lane/StairGlass":case "Lane/Dew":break;
            default:return;
        }
        var owner=r.transform;
        var local=owner.worldToLocalMatrix;
        V o=local.MultiplyPoint3x4(ray.origin),v=local.MultiplyVector(ray.direction);
        float scale=v.magnitude;
        if(scale<.00001f)return;
        Ray probe=new Ray(o,v);
        surfaceRuns.TryGetValue(mesh,out var boxes);
        using var access=Mesh.AcquireReadOnlyMeshData(mesh);
        var data=new SurfaceData(access[0]);
        if(data.count==0)return;
        if(boxes!=null&&boxes.Length!=(data.count+surfaceRun-1)/surfaceRun)boxes=null;
        int winner=-1;
        for(int from=0;from<data.count;from+=surfaceRun){
            if(boxes!=null&&(!boxes[from/surfaceRun].IntersectRay(probe,out float t)||t>hit.distance*scale))continue;
            int end=Min(from+surfaceRun,data.count);
            for(int i=from;i<end;i+=3){
                V a=data.P(i),ab=data.P(i+1)-a,ac=data.P(i+2)-a;
                V h=V.Cross(v,ac);
                float determinant=V.Dot(ab,h);
                if(Abs(determinant)<.00000001f)continue;
                V s=o-a;
                float u=V.Dot(s,h)/determinant;
                if(u<-.000001f||u>1.000001f)continue;
                V q=V.Cross(s,ab);
                float b=V.Dot(v,q)/determinant;
                if(b<-.000001f||u+b>1.000001f)continue;
                float d=V.Dot(ac,q)/determinant;
                if(!(d>.02f&&d<hit.distance))continue;
                V p=ray.GetPoint(d);
                if(!SurfaceType(w,data.Code(i),shader,p,out var kind))continue;
                winner=i;hit.point=p;hit.kind=kind;hit.distance=d;
            }
        }
        if(winner<0)return;
        hit.owner=owner;
        data.Face(winner,owner.localToWorldMatrix,ref hit);
        V n=V.Cross(hit.b-hit.a,hit.c-hit.a);
        hit.normal=n*(V.Dot(n,ray.direction)>0?-1f:1f)/Max(n.magnitude,1e-12f);
    }
}

#if UNITY_EDITOR
// Generated after the scene is loaded by the player builder, even on a
// package-only build. Never write bake data to the authoring scene.
public sealed class StreetSurfaceBake : UnityEditor.Build.IProcessSceneWithReport {
    public int callbackOrder=>0;
    public void OnProcessScene(UnityEngine.SceneManagement.Scene scene,UnityEditor.Build.Reporting.BuildReport report){
        if(report==null||!UnityEditor.BuildPipeline.isBuildingPlayer)return;
        foreach(var root in scene.GetRootGameObjects())
            if(root.TryGetComponent<Walk>(out var walk)&&walk.afternoon)walk.IndexStreetSurfaces();
    }
}
#endif
