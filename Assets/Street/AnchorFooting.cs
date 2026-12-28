using System.Collections.Generic;
using System.IO;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Walk {
    sealed class FloorStrip {
        public V origin;
        public float slope;
        public int w,h;
        byte[] grid;
        readonly bool field;
        public FloorStrip(BinaryReader r,bool terrain=false){
            field=terrain;
            origin=new V(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            w=r.ReadInt32();h=r.ReadInt32();slope=r.ReadSingle();
            grid=r.ReadBytes(w*h*2);
        }
        int Cell(V p){
            int x=FloorToInt((p.x-origin.x)*10),z=FloorToInt((p.z-origin.z)*10);
            return (uint)x<(uint)w&&(uint)z<(uint)h?(z*w+x)*2:-1;
        }
        float Sample(int k)=>(grid[k+1]-130)/320f;
        public int Space(V p){int k=Cell(p);return k<0?0:grid[k];}
        public float Height(V p){
            int k=Cell(p);
            float grade=origin.y+(field?FellGround.SurveyGrade(p.x,p.z):p.z*slope);
            if(k<0)return grade;
            // Suppress little changes at joints between paving slabs. The
            // feet, unlike the root, sample the grade at their own positions.
            float y=Sample(k);
            if(grid[k]>=28)y=.5f*y+.125f*(Sample(k-2)+Sample(k+2)+Sample(k-2*w)+Sample(k+2*w));
            return grade+y+.007f;
        }
        public bool Seat(ref Site site,int radius){
            V desired=site.foot;
            int steps=slope==0?13:15;
            float best=float.PositiveInfinity;
            for(int dz=-steps;dz<=steps;dz++)for(int dx=-steps;dx<=steps;dx++){
                float score=dx*dx+dz*dz*1.26f;
                if(score>=best||score>steps*steps)continue;
                V p=desired+new V(.1f*dx,0,.1f*dz);
                if(Space(p)<radius)continue;
                float y=Height(p);
                if(Abs(y-site.foot.y)>.37f)continue;
                if(slope!=0&&Abs(p.x)<.96f&&Abs(desired.x)>1.67f)continue;
                best=score;p.y=y;site.foot=p;
            }
            return best<float.PositiveInfinity;
        }
    }
    FloorStrip[] pavement;
    FloorStrip Ground=>pavement[World];
    CapsuleCollider shell;
    readonly RaycastHit[] sweepHits=new RaycastHit[16];
    readonly Collider[] solidHits=new Collider[16];
    readonly HashSet<Collider> playerFences=new HashSet<Collider>();
    bool BlocksAnchor(Collider c)=>c!=body&&c!=shell&&!playerFences.Contains(c);
    void FitSites(){
        // The player's corridor has two invisible lateral stops, even across
        // open arcades. Keep the ground and all physical walls. The actor
        // also checks the raster of the actual scene at every step.
        foreach(var c in pavingColliders)if(c&&c.transform==streetPaving.transform&&
            Abs(Abs(c.center.x)-5.075f)<.01f&&Abs(c.size.x-4.06f)<.01f&&c.size.y>13.9f)playerFences.Add(c);
        var survey=Resources.Load<TextAsset>("WindowVeil/Footing");
        pavement=new FloorStrip[Worlds+1];
        using(var r=new BinaryReader(new MemoryStream(survey.bytes))){
            if(r.ReadInt32()!=Worlds)throw new InvalidDataException("Resurvey the street before packaging");
            for(int w=1;w<=Worlds;w++){
                int n=r.ReadInt32();
                if(n==0)continue;
                var map=pavement[w]=new FloorStrip(r,w==StreetIndex.Moor);
                var fit=new List<Site>();
                foreach(var mark in haunts[w]){
                    var s=mark;
                    if(s.window){fit.Add(s);continue;}
                    var area=s.foot.z>52?new FloorStrip(r):map;
                    if(s.overhead)continue;
                    if(!area.Seat(ref s,s.pose==13||s.pose==14||s.pose==15?74:58))continue;
                    if(w==3&&!SafePlatformSite(s))continue;
                    if(area!=map)remoteFooting[s.foot]=area;
                    fit.Add(s);
                }
                FindCorners(map,fit);
                FindEdges(w,map,fit);
                haunts[w]=fit;
            }
        }
        // The player controller collides with the body. Sensor queries use
        // DefaultRaycastLayers, which excludes this layer and prevents self hits.
        var torso=new GameObject("Solid thorax"){layer=2};
        torso.transform.SetParent(tenant,false);
        shell=torso.AddComponent<CapsuleCollider>();shell.radius=.337f;
        shell.height=2.06f;shell.center=V.up*1.05f;
    }
    bool Unoccupied(V p,float radius){
        int n=Physics.OverlapCapsuleNonAlloc(p+V.up*(radius+.09f),p+V.up*(2.12f-radius),radius,solidHits,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++)if(BlocksAnchor(solidHits[i]))return false;
        return n<solidHits.Length;
    }
    bool Sweep(V from,V to,float radius){
        V d=to-from;
        float span=d.magnitude;
        if(span<.0001f)return true;
        int n=Physics.CapsuleCastNonAlloc(from+V.up*(radius+.095f),from+V.up*(2.12f-radius),
            radius,d/span,sweepHits,span+.013f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++)if(BlocksAnchor(sweepHits[i].collider))return false;
        return n<sweepHits.Length;
    }
    bool LaneTo(V a,V b,int radius){
        int steps=Max(1,CeilToInt(Flat(b-a).magnitude/.085f));
        var deck=Ground;
        for(int j=1;j<=steps;j++)if(deck.Space(V.Lerp(a,b,j/(float)steps))<radius)return false;
        b.y=deck.Height(b);
        return Sweep(a,b,.37f);
    }
    bool ClearLane(V foot){
        if(Ground.Space(foot)<61||!Unoccupied(foot,.43f))return false;
        V goal=transform.position+Direction(foot-transform.position)*1.05f;
        if(!LaneTo(foot,goal,52)){
            // The central strip is a real detour around projecting doorways.
            var hub=V.Lerp(foot,goal,.57f);hub.x=0;hub.y=Ground.Height(hub);
            if(!LaneTo(foot,hub,52)||!LaneTo(hub,goal,52))return false;
        }
        return true;
    }
    // Short look-ahead plus a swept capsule, in addition to the pre-baked
    // silhouette. Test the whole move even when a render frame is slow.
    bool March(V toward,float amount,bool slow=false){
        var deck=Ground;
        V startAt=visitor.foot;
        int limit=slow?57:52;
        float left=Min(amount,1.85f);
        while(left>.0001f){
            float stride=Min(.09f,left);
            V from=visitor.foot,heading=Direction(toward-from);
            float best=-99;V next=from;
            int sign=visitor.flip?1:-1;
            for(int k=0;k<9;k++){
                float angle=k==0?0:(k%2==1?1:-1)*sign*((k+1)/2)*21f;
                var dir=Quaternion.Euler(0,angle,0)*heading;
                V p=from+dir*stride;
                if(deck.Space(p)<limit)continue;
                V future=from+dir*Min(.67f,Max(stride,Flat(toward-from).magnitude-1.02f));
                int room=Min(deck.Space(future),deck.Space((from+future)*.5f));
                float score=V.Dot(dir,heading)*2+Min(85,room)*.0065f-(room<limit?2:0);
                if(score<=best)continue;
                p.y=deck.Height(p);
                if(!Sweep(from,p,.375f))continue;
                best=score;next=p;
                if(k==0&&room>=limit+10)break;
            }
            if(next==from)break;
            visitor.foot=next;left-=stride;
        }
        float moved=Flat(visitor.foot-startAt).magnitude;
        paceLength+=moved;
        return moved>amount*.52f;
    }
}
