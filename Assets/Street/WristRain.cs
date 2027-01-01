using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using A=StreetSidearm;

internal sealed partial class WristRig {
    // Contacts are in bind-space centimetres. Only spray and detached beads
    // are integrated in world metres, so a turn cannot drag them with the eye.
    struct Drop {
        public ClothSite site;
        public int box; // -2 woven glove, -1 receiver glass, otherwise a RainBox
        public float radius,age,life,travel;
        public V velocity,track;
    }
    // Short segments stay on the surface as a rivulet turns the corner.
    struct Runlet {
        public ClothSite site;
        public V tail;
        public float radius,age;
    }
    readonly Runlet[] tracks=new Runlet[256];
    int trackCount;
    struct Spray {
        public V p,v;
        public float radius,life;
    }
    const int capacity=1024,sprayLimit=128;
    readonly Drop[] drops=new Drop[capacity];
    readonly Spray[] spray=new Spray[sprayLimit];
    int rainCount,flying;
    internal int gloveHits,glassHits,metalHits,unions,runoff,clothUnions,clothRunoff;
    internal bool Dry=>!rainActive&&water==0&&beads==0;
    V carrierSpeed;
    float incoming;
    uint seed=7331;
    float Sample(){
        seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
        return (seed>>8)*(1f/16777216);
    }

    // The broad rigid faces are sampled by projected area. Glove sites
    // already represent equal areas on both hands, before skinning.
    readonly int[] hardJoints={22,A.Slot+A.Frame,A.Slot+A.Slide,A.Slot+A.Mag};
    readonly Matrix4x4[] inverseSkin=new Matrix4x4[64];
    readonly V[] localRain=new V[64],pullDown=new V[64],lastCentre=new V[64],lastSpeed=new V[64];
    int previousMask;
    bool rainActive;
    static readonly V lensCentre=new V(-.604f,.116f,1.042f);
    static readonly V lensHalf=new V(3.5675f,3.026f,0);
    static V Clamped(V p,V half)=>V.Max(-half,V.Min(half,p));
    bool Present(int joint)=>joint<A.Slot || (visibleParts&(1<<(joint-A.Slot)))!=0;

    void RainMotion(V source,V gravity,float dt){
        foreach(int joint in hardJoints){
            if(!Present(joint))continue;
            var inverse=inverseSkin[joint]=skin[joint].inverse;
            localRain[joint]=inverse.MultiplyVector(source).normalized;
            // Finite differences capture the slide's short stroke separately
            // from the recoil of the frame. Ignore teleports and re-equips.
            V p=skin[joint].MultiplyPoint3x4(joint<A.Slot?lensCentre:V.zero);
            V speed=V.zero,accel=V.zero;
            if(rainActive && dt>.0001f && (joint<A.Slot||(previousMask&(1<<(joint-A.Slot)))!=0)){
                speed=(p-lastCentre[joint])/dt;
                if(speed.sqrMagnitude<400*400)
                    accel=V.ClampMagnitude((speed-lastSpeed[joint])/dt,4905);
                else speed=V.zero;
            }
            lastSpeed[joint]=speed;lastCentre[joint]=p;
            pullDown[joint]=inverse.MultiplyVector(gravity-accel);
        }
        previousMask=visibleParts;
    }

    void PlaceDrop(ClothSite s,out V p,out V n){
        var m=skin[s.a];
        p=m.MultiplyPoint3x4(s.p);n=m.MultiplyVector(s.n);
        if(s.w>0){
            m=skin[s.b];
            p=V.LerpUnclamped(p,m.MultiplyPoint3x4(s.p),s.w);
            n=V.LerpUnclamped(n,m.MultiplyVector(s.n),s.w);
        }
        n.Normalize();
    }

    bool Blocked(V p,V source,int box){
        // Use the contact volumes for grip, magazine and slide, and the
        // animated forefinger for a sweep across the display.
        if(box==-2){
            if((visibleParts&1)!=0){
                for(int j=0;j<6;j++)if(Under(j))return true;
            }
            if((visibleParts&(1<<A.Mag))!=0 && (Under(6)||Under(7)))return true;
            var into=inverseSkin[22];
            if(new Bounds(V.zero,Pt(10.6f,8.7f,2)).IntersectRay(
                new Ray(into.MultiplyPoint3x4(p),into.MultiplyVector(source))))return true;
        }else{
            V finger=skin[right+6].MultiplyPoint3x4(Pt(16.792f,-3.976f,-.453f))-p;
            if((finger-source*Max(0,V.Dot(finger,source))).sqrMagnitude<1.05f)return true;
            if(box>=0){
                var boxes=arm.model.rainBoxes;
                for(int i=0;i<boxes.Count;i++){
                    if(i==box)continue;
                    var b=boxes[i];int j=A.Slot+b.part;
                    if(!Present(j))continue;
                    var rotation=Quaternion.Inverse(b.rotation);
                    V q=rotation*(inverseSkin[j].MultiplyPoint3x4(p)-b.centre);
                    if(new Bounds(V.zero,2*b.half).IntersectRay(new Ray(q,rotation*localRain[j])))return true;
                }
            }
        }
        return false;
        bool Under(int i){
            var m=skin[FitSlot+i];
            return new Bounds(V.zero,(V)shells[i]*2).IntersectRay(new Ray(m.MultiplyPoint3x4(p),m.MultiplyVector(source)));
        }
    }

    void Land(ClothSite site,int box,V source,Matrix4x4 basis,float dt){
        if(rainCount>=capacity)return;
        PlaceDrop(site,out V p,out V n);
        // Cloth is drawn from the entire surface, including the underside.
        if(box==-2 && V.Dot(n,source)<=Sample())return;
        if(Abs(p.x)>39||Abs(p.y)>26||Blocked(p,source,box)||Sample()>=roof.Open(basis.MultiplyPoint3x4(p)))return;
        float size=Sample();
        drops[rainCount++]=new Drop{site=site,box=box,track=site.p,age=-.021f-dt*Sample(),
            radius=(.068f+.14f*size*size)*(box==-2?.91f:1),
            life=box==-2?.59f+1.29f*size:2.2f+3.4f*size};
    }

    void ReceiveRain(Matrix4x4 basis,V source,float flux,float dt){
        incoming+=clothArea*flux;
        while(incoming>=1){
            incoming--;
            Land(rainCloth[(int)(Sample()*rainCloth.Length)],-2,source,basis,dt);
        }
        float lensRate=flux*4*lensHalf.x*lensHalf.y*.8f*Max(0,localRain[22].z);
        for(float i=Sample();i<lensRate;i++){
            V p=lensCentre+Pt((2*Sample()-1)*lensHalf.x,(2*Sample()-1)*lensHalf.y,0);
            Land(new ClothSite{p=p,n=V.forward,a=22},-1,source,basis,dt);
        }
        if(visibleParts==0||arm.model==null)return;
        var boxes=arm.model.rainBoxes;
        for(int i=0;i<boxes.Count;i++){
            var b=boxes[i];int j=A.Slot+b.part;
            if(!Present(j))continue;
            V h=b.half,dir=Quaternion.Inverse(b.rotation)*localRain[j];
            for(int axis=0;axis<3;axis++){
                int u=(axis+1)%3,v=(axis+2)%3;
                float hits=4*h[u]*h[v]*Abs(dir[axis])*flux;
                for(float z=Sample();z<hits;z++){
                    V q=V.zero;
                    q[axis]=Sign(dir[axis])*h[axis];
                    q[u]=(2*Sample()-1)*h[u];q[v]=(2*Sample()-1)*h[v];
                    Rounded(b,q,out V p,out V n);
                    if(V.Dot(n,localRain[j])>.02f)
                        Land(new ClothSite{p=p,n=n,a=j},i,source,basis,dt);
                }
            }
        }
    }
    // A rounded-box distance field continues from the slide roof over the
    // bevel and down its cheek without switching to a different UV chart.
    static void Rounded(A.RainBox b,V q,out V p,out V n){
        V core=Clamped(q,b.half-V.one*b.bevel);
        n=b.rotation*(q-core).normalized;
        p=b.centre+b.rotation*core+n*b.bevel;
    }
    void Fly(V p,V v,float radius,float life){
        if(flying<sprayLimit)spray[flying++]=new Spray{p=p,v=v+carrierSpeed,radius=radius,life=life};
    }
    void Splash(Drop d,Matrix4x4 basis,V fall){
        PlaceDrop(d.site,out V p,out V n);
        V wp=basis.MultiplyPoint3x4(p),up=basis.MultiplyVector(n).normalized;
        float impact=Max(0,-V.Dot(fall,up));
        float energy=impact*d.radius*(d.box==-2?.55f:1);
        if(energy<.47f || roof.Open(wp)<.4f)return;
        V x=V.Cross(up,Abs(up.y)>.9f?V.forward:V.up).normalized,y=V.Cross(up,x);
        float angle=Sample()*2*PI;
        int count=Min(5,1+FloorToInt(energy*2));
        for(int i=0;i<count;i++){
            angle+=2.4f+Sample()*.6f;
            V v=(x*Cos(angle)+y*Sin(angle))*(.15f+.42f*Sample())+up*(.19f+.56f*Sample());
            Fly(wp,v*Min(1.25f,energy)+(fall+impact*up)*.038f,d.radius*(.14f+.18f*Sample()),.055f+.089f*Sample());
        }
    }

    bool Flow(ref Drop d,float dt,Matrix4x4 basis){
        int j=d.site.a;
        V n=d.site.n,g=pullDown[j];
        V tangent=g-n*V.Dot(g,n);
        // Contact-line pinning holds smaller drops. Once moving, hysteresis
        // lowers the threshold. Drag is integrated exponentially in cm/s.
        float pin=(d.box<0?9.5f:11.8f)/Max(.001f,d.radius*d.radius);
        if(d.velocity.sqrMagnitude>.2f)pin*=.53f;
        float drive=tangent.magnitude;
        V target=tangent*(Max(0,1-pin/Max(1,drive))*(d.box<0?.0092f:.0082f));
        d.velocity=V.Lerp(d.velocity,target,1-Exp(-19*dt));
        bool detach=V.Dot(g,n)>1.75f*pin;
        if(!detach&&d.velocity.sqrMagnitude<.0001f)return true;
        V p=d.site.p+d.velocity*dt;
        if(d.box==-1){
            V shift=p-lensCentre;
            detach|=Abs(shift.x)>lensHalf.x || Abs(shift.y)>lensHalf.y;
            d.site.p=p;
        }else{
            var b=arm.model.rainBoxes[d.box];
            V q=Quaternion.Inverse(b.rotation)*(p-b.centre);
            Rounded(b,q,out d.site.p,out d.site.n);
            d.velocity=V.ProjectOnPlane(d.velocity,d.site.n);
        }
        TraceWetPath(ref d,detach);
        if(!detach)return true;
        runoff++;
        V point=skin[j].MultiplyPoint3x4(d.site.p);
        V speed=skin[j].MultiplyVector(d.velocity)+lastSpeed[j];
        Drip(basis,point,speed,d.radius);
        return false;
    }

    void TraceWetPath(ref Drop d,bool detach){
        V delta=d.site.p-d.track;
        if(delta.sqrMagnitude>(detach?.001f:.038f)){
            if(trackCount<tracks.Length)
                tracks[trackCount++]=new Runlet{site=d.site,tail=delta,radius=.68f*d.radius};
            d.track=d.site.p;
        }
    }

    void Drip(Matrix4x4 basis,V point,V speed,float radius){
        V wp=basis.MultiplyPoint3x4(point),v=basis.MultiplyVector(speed);
        Fly(wp,v,radius*.84f,.235f);
        // The thinning neck pinches off into smaller satellite drops.
        if(radius>.119f){
            Fly(wp,v*.67f+V.up*.09f,radius*.44f,.158f);
            Fly(wp,v*.41f+V.up*.14f,radius*.23f,.092f);
        }
    }

    // The sleeve holds a longer wet track than a finger. The weave wicks
    // water out of small drops. Larger drops can break away on the underside.
    bool Wick(ref Drop d,V gravity,float dt,Matrix4x4 basis){
        if(d.radius<.121f||d.age<.06f)return true;
        PlaceDrop(d.site,out V p,out V n);
        V slope=V.ProjectOnPlane(gravity,n);
        var s=d.site;
        float pin=15.5f/(d.radius*d.radius);
        if(V.Dot(gravity,n)>pin*1.3f){
            clothRunoff++;
            Drip(basis,p,slope*.005f,d.radius);
            return false;
        }
        // Follow the local tangent only over distances small compared to
        // the radius of curvature of each part of the skinned glove.
        float limit=s.a%27>=4?.39f:s.p.x<0?1.02f:.61f;
        float dist=Min(limit-d.travel,dt*Max(0,slope.magnitude-pin)*.0036f);
        if(dist<=0)return true;
        V dir=slope.normalized;
        V local=V.Lerp(skin[s.a].transpose.MultiplyVector(dir),skin[s.b].transpose.MultiplyVector(dir),s.w);
        d.site.p+=local*dist;d.travel+=dist;
        TraceWetPath(ref d,false);
        return true;
    }

    // Limit pair tests to nearby beads on the same part. The maximum
    // combined radius is .51 cm, less than half a 1.2 cm cell.
    readonly int[] heads=new int[2048],nextDrop=new int[capacity];
    static int Bucket(int x,int y,int z,int joint)=>(x*73856093^y*19349663^z*83492791^joint*239)&2047;
    bool Coalesce(int i){
        ref var a=ref drops[i];
        V p=a.site.p/1.2f;
        int x=FloorToInt(p.x),y=FloorToInt(p.y),z=FloorToInt(p.z);
        int dx=p.x-x<.5f?-1:1,dy=p.y-y<.5f?-1:1,dz=p.z-z<.5f?-1:1;
        for(int cell=0;cell<8;cell++){
            int hash=Bucket(x+(cell&1)*dx,y+((cell>>1)&1)*dy,z+(cell>>2)*dz,a.site.a);
            for(int k=heads[hash]-1;k>=0;k=nextDrop[k]){
                ref var b=ref drops[k];
                if(b.box!=a.box||b.site.a!=a.site.a||V.Dot(a.site.n,b.site.n)<.7f)continue;
                float reach=a.radius+b.radius;
                if((a.site.p-b.site.p).sqrMagnitude>reach*reach)continue;
                float ma=a.radius*a.radius*a.radius,mb=b.radius*b.radius*b.radius,w=ma/(ma+mb);
                b.site.p=V.Lerp(b.site.p,a.site.p,w);
                b.velocity=V.Lerp(b.velocity,a.velocity,w);
                b.radius=Min(.255f,Pow(ma+mb,1f/3));
                b.life=Max(a.life-a.age,b.life-b.age)+.12f;
                if(b.box==-2){
                    b.life=Min(b.life,1.5f);clothUnions++;
                }else unions++;
                b.age=.12f;
                return true;
            }
        }
        int own=Bucket(x,y,z,a.site.a);
        nextDrop[i]=heads[own]-1;heads[own]=i+1;
        return false;
    }

    void StepRain(float dt,Matrix4x4 basis,V fall,float intensity,V velocity){
        if(dt<=0 || (!rainActive&&intensity<=0))return;
        carrierSpeed=velocity;
        var inverse=basis.inverse;
        V source=-inverse.MultiplyVector(fall).normalized;
        V gravity=inverse.MultiplyVector(V.down*9.81f);
        RainMotion(source,gravity,dt);
        for(int i=trackCount-1;i>=0;i--){
            ref var t=ref tracks[i];
            if(!Present(t.site.a)||(t.age+=dt)>.72f)tracks[i]=tracks[--trackCount];
        }
        for(int i=flying-1;i>=0;i--){
            ref var s=ref spray[i];
            if((s.life-=dt)<=0){spray[i]=spray[--flying];continue;}
            s.p+=dt*(s.v+V.down*(4.905f*dt));s.v.y-=9.81f*dt;
        }
        System.Array.Clear(heads,0,heads.Length);
        if(intensity>0)ReceiveRain(basis,source,.56f*intensity*dt,dt);
        for(int i=0;i<rainCount;i++){
            ref Drop d=ref drops[i];
            d.age+=dt;
            bool keep=Present(d.site.a)&&d.age<d.life&&(intensity>0||d.age>=dt);
            if(keep && d.age>=0){
                if(d.age<dt){
                    if(d.box==-2)gloveHits++;else if(d.box==-1)glassHits++;else metalHits++;
                    Splash(d,basis,fall);
                }
                if(d.box==-2){
                    keep=Wick(ref d,gravity,dt,basis);
                }else{
                    // Limit travel per integration step on the curved edges.
                    for(float t=Min(dt,d.age);t>0&&keep;t-=.008f)
                        keep=Flow(ref d,Min(t,.008f),basis);
                }
                if(keep&&Coalesce(i))keep=false;
            }
            if(!keep)drops[i--]=drops[--rainCount];
        }
        bool draw=rainCount+flying+trackCount>0;
        if(draw)UploadRain(inverse,fall);
        if(draw!=rainActive){rainActive=draw;DrawPasses(split);}
    }

    // An 80x48 grid on the reference view plane culls distant contacts.
    // Each cell contains up to twelve offsets. The fragment shader uses the
    // original 3D position and normal, not the tile, to shade the contact.
    const int marksStart=4096,sprayStart=marksStart+capacity*3;
    const int trailStart=sprayStart+2*sprayLimit;
    readonly Vector4[] stamp=new Vector4[128*128];
    Texture2D rainMap;
    void DrawSpray(){
        if(rainActive)render.DrawProcedural(Matrix4x4.identity,material,4,MeshTopology.Triangles,sprayLimit*6);
    }
    static Vector4 Pack(V v,float w)=>new Vector4(v.x,v.y,v.z,w);
    void UploadRain(Matrix4x4 inverse,V fall){
        if(!rainMap){
            rainMap=new Texture2D(128,128,TextureFormat.RGBAFloat,false,true){
                filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp,name="Hand rain contacts"};
            material.SetTexture("_RainMarks",rainMap);
        }
        System.Array.Clear(stamp,0,marksStart);
        System.Array.Clear(stamp,8192,8192);
        int count=0;
        void Free(V p,V v,float r,float alpha){
            if(count>=sprayLimit)return;
            int b=sprayStart+2*count++;
            stamp[b]=Pack(p,r);stamp[b+1]=Pack(v,alpha);
        }
        for(int i=0;i<flying;i++){
            ref var s=ref spray[i];
            Free(inverse.MultiplyPoint3x4(s.p),inverse.MultiplyVector(s.v-carrierSpeed)*.004f,s.radius,Ease(0,.041f,s.life)*.76f);
        }
        V streak=inverse.MultiplyVector(fall);
        for(int i=0;i<rainCount;i++){
            ref Drop d=ref drops[i];
            PlaceDrop(d.site,out V p,out V n);
            if(d.age<0){
                if(d.radius>.084f)Free(p+streak*d.age,streak*.004f,d.radius*.37f,.27f);
                continue;
            }
            V tail=skin[d.site.a].MultiplyVector(d.site.p-d.track);
            float fade=1-Ease(.46f,1,d.age/d.life);
            float reach=d.age<.084f?.47f:d.radius*(d.box==-2?2.6f:1.5f)+.042f;
            int start=marksStart+3*i;
            stamp[start]=Pack(p,d.radius);
            stamp[start+1]=Pack(n,d.age);
            stamp[start+2]=Pack(tail,fade);
            Index(start,p-tail*.5f,reach+.5f*tail.magnitude);
        }
        for(int i=trackCount-1;i>=0;i--){
            ref var s=ref tracks[i];
            PlaceDrop(s.site,out V p,out V n);
            int start=trailStart+3*i;
            V tail=skin[s.site.a].MultiplyVector(s.tail);
            stamp[start]=Pack(p,s.radius);
            stamp[start+1]=Pack(n,s.age);
            stamp[start+2]=Pack(tail,1-Ease(0,.72f,s.age));
            Index(start,p-tail*.5f,s.radius+.5f*tail.magnitude+.06f);
        }
        void Index(int start,V p,float reach){
            float scale=94/Max(1,94-p.z);
            float x=40+p.x*scale,y=24+p.y*scale,r=reach*scale*1.24f;
            int x1=Min(79,FloorToInt(x+r)),y1=Min(47,FloorToInt(y+r));
            for(int v=Max(0,FloorToInt(y-r));v<=y1;v++)
            for(int u=Max(0,FloorToInt(x-r));u<=x1;u++){
                int id=v*80+u;
                if(stamp[id].w!=0)id+=stamp[id+8192].w==0?8192:12288;
                ref var cell=ref stamp[id];
                if(cell.x==0)cell.x=start;
                else if(cell.y==0)cell.y=start;
                else if(cell.z==0)cell.z=start;
                else if(cell.w==0)cell.w=start;
            }
        }
        material.SetInt("_SprayCount",count);
        rainMap.SetPixelData(stamp,0);rainMap.Apply(false,false);
    }
}
