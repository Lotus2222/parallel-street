using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public static partial class BuildLane {
    // Offline only. Rasterise the actual render triangles including street furniture
    // that has no player collider. Each court has its own reference elevation.
    sealed class FootingMap {
        public V origin;
        int w,h;
        float slope;
        float[] floor;
        bool[] solid;
        readonly V[] tri=new V[10],tmp=new V[10],poly=new V[10],row=new V[10],cut=new V[10];
        readonly bool field;
        public FootingMap(V p,int width,int length,float grade,bool terrain=false){
            field=terrain;
            origin=p;w=width;h=length;slope=grade;
            floor=new float[w*h];solid=new bool[w*h];
            for(int i=0;i<floor.Length;i++)floor[i]=-9;
        }
        static int Clip(V[] a,int count,V[] b,int axis,float level,bool above){
            int n=0;
            if(count==0)return 0;
            var u=a[count-1];bool inside=(u[axis]>=level)==above;
            for(int i=0;i<count;i++){
                var v=a[i];bool keep=(v[axis]>=level)==above;
                if(keep!=inside)b[n++]=V.LerpUnclamped(u,v,(level-u[axis])/(v[axis]-u[axis]));
                if(keep)b[n++]=v;
                u=v;inside=keep;
            }
            return n;
        }
        V Local(V v)=>new V((v.x-origin.x)*10,v.y-origin.y-(field?FellGround.SurveyGrade(v.x,v.z):v.z*slope),(v.z-origin.z)*10);
        public PassageAir air;
        // Clip to horizontal cells before recording the vertical interval.
        // Otherwise the bounding box of a long diagonal wire closes a whole lane.
        readonly V[] slab=new V[12],cell=new V[12];
        public void Elevation(V a,V b,V c,V lo,V hi){
            if(hi.y<.18f||lo.y>=12.8f||hi.z<0||lo.z>=660)return;
            float margin=w*.5f-64;
            if(hi.x<margin||lo.x>=margin+128)return;
            a.x-=margin;b.x-=margin;c.x-=margin;
            tri[0]=a;tri[1]=b;tri[2]=c;
            int last=Min(329,FloorToInt(hi.z*.5f));
            for(int z=Max(0,FloorToInt(lo.z*.5f));z<=last;z++){
                int n=Clip(tri,3,row,2,z*2,true);
                n=Clip(row,n,cut,2,z*2+2,false);
                if(n==0)continue;
                float l=128,r=0;
                for(int k=0;k<n;k++){l=Min(l,cut[k].x);r=Max(r,cut[k].x);}
                int end=Min(63,FloorToInt(r*.5f));
                for(int x=Max(0,FloorToInt(l*.5f));x<=end;x++){
                    int m=Clip(cut,n,slab,0,x*2,true);
                    m=Clip(slab,m,cell,0,x*2+2,false);
                    if(m==0)continue;
                    float bottom=13,top=-1;
                    for(int k=0;k<m;k++){bottom=Min(bottom,cell[k].y);top=Max(top,cell[k].y);}
                    air.Mark(x,z,bottom,top);
                }
            }
        }
        public void Collect(V[] verts,int[] ix,Bounds box,Vector2[] uv,int world){
            if(box.max.x<origin.x||box.min.x>origin.x+w*.1f||box.max.z<origin.z||box.min.z>origin.z+h*.1f)return;
            float low=slope==0?-.36f:-.13f,high=slope==0?.14f:world==21?.151f:.115f;
            for(int i=0;i<ix.Length;i+=3){
                if(uv!=null){
                    int tag=RoundToInt(uv[ix[i]].x);
                    if(world==StreetIndex.Sunrise&&tag==615)continue;
                    if(world==StreetIndex.Arles&&Walk.ArlesDetail(tag))continue;
                    if(world==StreetIndex.Spore&&Trio.Spore.Soft(tag))continue;
                    if(world==StreetIndex.Pomegranate&&Trio.Nar.Soft(tag))continue;
                    if(world==StreetIndex.Plain&&Plain.Detail(tag))continue;
                    if(world==StreetIndex.Bastion&&Trio.Bastion.Soft(tag))continue;
                    if(world==StreetIndex.Shambhala&&Trio.Shambhala.Soft(tag))continue;
                    if(world==StreetIndex.Sunshower&&Trio.Sunshower.SoftPlant(tag))continue;
                    if(world==21&&(tag==219||tag==227)||tag==5&&(world==9||world==StreetIndex.Futuro)||
                       world==StreetIndex.Haifeng&&tag==222||
                       world==StreetIndex.Moor&&(tag==416||tag==417||tag==419||tag==425))continue;
                }
                var a=Local(verts[ix[i]]);var b=Local(verts[ix[i+1]]);var c=Local(verts[ix[i+2]]);
                var lo=V.Min(a,V.Min(b,c));var hi=V.Max(a,V.Max(b,c));
                if(air!=null)Elevation(a,b,c,lo,hi);
                if(lo.x>=w||hi.x<0||lo.z>=h||hi.z<0||lo.y>2.26f||hi.y<low)continue;
                int min=Max(0,FloorToInt(lo.z)),max=Min(h-1,FloorToInt(hi.z));
                if(lo.y<=high){
                    var u=b-a;var v=c-a;float det=u.x*v.z-v.x*u.z;
                    if(Abs(det)>.00005f){
                        int l=Max(0,FloorToInt(lo.x)),r=Min(w-1,FloorToInt(hi.x));
                        for(int z=min;z<=max;z++)for(int x=l;x<=r;x++){
                            float dx=x+.5f-a.x,dz=z+.5f-a.z;
                            float q=(dx*v.z-dz*v.x)/det,k=(dz*u.x-dx*u.z)/det;
                            if(q<-.00001f||k<-.00001f||q+k>1.00001f)continue;
                            float y=a.y+q*u.y+k*v.y;
                            if(y>=low&&y<=high)floor[z*w+x]=Max(floor[z*w+x],y);
                        }
                    }
                }
                if(hi.y<high)continue;
                tri[0]=a;tri[1]=b;tri[2]=c;
                int n=Clip(tri,3,tmp,1,high,true);
                n=Clip(tmp,n,poly,1,2.26f,false);
                if(n==0)continue;
                for(int z=min;z<=max;z++){
                    int k=Clip(poly,n,row,2,z,true);
                    k=Clip(row,k,cut,2,z+1,false);
                    if(k==0)continue;
                    float l=w,r=-1;
                    for(int j=0;j<k;j++){l=Min(l,cut[j].x);r=Max(r,cut[j].x);}
                    int last=Min(w-1,FloorToInt(r));
                    for(int x=Max(0,FloorToInt(l));x<=last;x++)solid[z*w+x]=true;
                }
            }
        }
        // Conservative 8-neighbour distance field in centimetres.
        public int Save(BinaryWriter f){
            int[] d=new int[w*h];
            for(int i=0;i<d.Length;i++){
                bool edge=i<w||i>=d.Length-w||i%w==0||i%w==w-1;
                if(field){
                    float x=origin.x+(i%w+.5f)*.1f,z=origin.z+(i/w+.5f)*.1f;
                    if(Abs(x)>2.2f&&z>=Min(FellGround.BridgeStart,FellGround.Stream(x)-8.4f))edge=true;
                }
                d[i]=solid[i]||floor[i]<-1||edge?0:250;
            }
            for(int p=1;p>=-1;p-=2){
                for(int i=p>0?w+1:d.Length-w-2;i>=w+1&&i<d.Length-w-1;i+=p){
                    if(d[i]==0)continue;
                    int up=i-p*w;
                    d[i]=Min(d[i],Min(Min(d[up],d[i-p])+10,Min(d[up+1],d[up-1])+14));
                }
            }
            f.Write(origin.x);f.Write(origin.y);f.Write(origin.z);f.Write(w);f.Write(h);f.Write(slope);
            int available=0;
            for(int i=0;i<d.Length;i++){
                int radius=Max(0,FloorToInt(.92f*d[i])-10);
                if(radius>=50)available++;
                f.Write((byte)radius);
                f.Write((byte)Clamp(RoundToInt(130+floor[i]*320),0,255));
            }
            return available;
        }
    }
    public static void SurveyAndPackage(){StalkerSurvey();Package();}
    [MenuItem("Lane/Anchor/Survey collision")]
    public static void StalkerSurvey(){
        if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene(scenePath);
        var walk=Object.FindAnyObjectByType<Walk>();
        const string path="Assets/Resources/WindowVeil/Footing.bytes";
        const string sky="Assets/Resources/WindowVeil/Passages.bytes";
        using(var columns=new BinaryWriter(File.Create(sky)))
        using(var fs=new BinaryWriter(File.Create(path))){
            columns.Write(1);columns.Write(StreetIndex.Total);
            fs.Write(StreetIndex.Total);
            var common=new List<MeshFilter>();
            foreach(var r in walk.sharedStreet)if(r.TryGetComponent<MeshFilter>(out var m))common.Add(m);
            for(int w=1;w<=StreetIndex.Total;w++){
                columns.Write(w!=11);
                if(w==11){fs.Write(0);continue;}
                bool field=w==StreetIndex.Moor;
                int half=field?380:64;
                var parts=new List<FootingMap>{new FootingMap(new V(-half*.1f,0,-14),2*half,660,-.072f,field)};
                var air=parts[0].air=new PassageAir(field);
                foreach(var p in walk.CourtMarks(w))parts.Add(new FootingMap(p-new V(1.95f,0,1.95f),39,39,0));
                var geometry=new List<MeshFilter>(common);
                geometry.AddRange(walk.BakeRoot(w-1).GetComponentsInChildren<MeshFilter>(true));
                foreach(var m in geometry){
                    if((w==StreetIndex.Moor||w==StreetIndex.Sunshower||w==StreetIndex.Shambhala||w==StreetIndex.Pomegranate||w==StreetIndex.Bastion||w==StreetIndex.Spore)&&m.GetComponent<MeshRenderer>()==walk.streetPaving)continue;
                    var mesh=m.sharedMesh;
                    if(!mesh||!mesh.isReadable||!m.TryGetComponent<MeshRenderer>(out var r))continue;
                    if(r.sharedMaterial&&(r.sharedMaterial.shader.name=="Lane/Flurry"||r.sharedMaterial.shader.name=="Lane/Rain"))continue;
                    if(m.gameObject.layer==29||m.name.StartsWith("AQ wing ")||m.name.StartsWith("AQ swallowtail "))continue;
                    if(w==StreetIndex.Futuro&&m.GetComponentInParent<Traction>(true)!=null)continue;
                    if(m.GetComponentInParent<SignalTrolley>(true)!=null)continue;
                    float limit=field?38:23;
                    if(r.bounds.max.z< -14||r.bounds.min.z>100||r.bounds.min.x>limit||r.bounds.max.x< -limit)continue;
                    var v=mesh.vertices;var ix=mesh.triangles;var matrix=m.transform.localToWorldMatrix;
                    for(int i=0;i<v.Length;i++)v[i]=matrix.MultiplyPoint3x4(v[i]);
                    var uv=w==StreetIndex.Spore||w==StreetIndex.Bastion||w==StreetIndex.Pomegranate||w==StreetIndex.Arles||w==StreetIndex.Shambhala||w==StreetIndex.Sunshower||w==StreetIndex.Sunrise||w==StreetIndex.Futuro||w==21||w==9||w==StreetIndex.Haifeng||w==StreetIndex.Moor?mesh.uv:null;
                    foreach(var part in parts)part.Collect(v,ix,r.bounds,uv?.Length==v.Length?uv:null,w);
                }
                air.Save(columns);
                fs.Write(parts.Count);
                string counts="";
                foreach(var part in parts)counts+=" "+part.Save(fs);
                Debug.Log("FOOTING "+w+" open"+counts);
            }
        }
        AssetDatabase.ImportAsset(path);AssetDatabase.ImportAsset(sky);
    }
}
