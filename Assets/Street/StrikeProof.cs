using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    // Optional recorder for deterministic player captures. Normal gameplay
    // never allocates a mix buffer or reads audio samples.
    System.Action<AudioSource,float> sampleCue;
    void MixProofCue(float[] mix,AudioSource a,float time){
        const int hz=44100;
        if(mix==null||!a.clip)return;
        var clip=a.clip;
        var samples=new float[clip.samples*clip.channels];
        if(!clip.GetData(samples,0))return;
        float pitch=clip.frequency*a.pitch/hz;
        int at=RoundToInt(time*hz);
        float gain=a.volume*Min(1,3.8f/Max(1,V.Distance(eye.transform.position,a.transform.position)));
        float pan=Clamp(a.panStereo+.84f*a.spatialBlend*V.Dot(eye.transform.right,(a.transform.position-eye.transform.position).normalized),-1,1);
        float left=Sqrt(1-pan),right=Sqrt(1+pan);
        for(int j=at;j<mix.Length/2;j++){
            int index=(int)((j-at)*pitch);
            if(index>=clip.samples)break;
            float sample=samples[index*clip.channels]*gain;
            mix[j*2]+=sample*left;
            mix[j*2+1]+=sample*right;
        }
    }
    IEnumerator StrikeProof(string path){
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;
        int errors=0;
        void Check(bool ok,string message){
            Debug.Log("STRIKE "+(ok?"PASS ":"FAIL ")+message);
            if(!ok)errors++;
        }
        const float dt=1/60f;
        double clock=30;
        void Frames(int count){
            while(count-->0){
                clock+=dt;
                WristKeys(clock,0,false);
                HandleCargoKeys(dt,false,false,false,false);
                WristFrame(clock,dt);
            }
        }
        void Enter(int slot){
            DirectTravel(slot);ClearPassage();
            SetParcel(Receiver,Where.Hand);SetParcel(Magazine,Where.InWell);
            RefreshCargo();FinishHandling();fireTime=5;quiet=0;
            Place(start,angle.y,angle.x);
            Physics.SyncTransforms();
        }
        int Count()=>scars?.Count(World)??0;
        void Fire()=>HandleCargoKeys(dt,false,false,true,false);
        // A surface may span several city blocks. Include the invisible
        // walking boundary, shared ground and side facades in this probe.
        var times=new List<double>();
        for(int i=1;i<=Worlds;i++){
            Enter(i);
            var sw=new System.Diagnostics.Stopwatch();
            int hits=0;
            foreach(var dir in new[]{V.down,new V(1,.22f,.31f),new V(-1,.31f,.7f),V.forward}){
                var ray=new Ray(eye.transform.position,dir.normalized);
                sw.Restart();
                bool found=TryStreetSurface(ray,105,out var h);
                sw.Stop();
                times.Add(sw.Elapsed.TotalMilliseconds);
                if(!found)continue;
                hits++;
                if(V.Distance(ray.GetPoint(h.distance),h.point)>.006f||Abs(h.normal.magnitude-1)>.012f||
                   V.Dot(h.normal,ray.direction)>.001f||h.distance<.01f||h.distance>105){
                    Check(false,$"invalid point in {i} on {h.owner}");
                }
            }
            Check(hits>0,$"world {i} surfaces={hits}/4");
            if(i%4==0)yield return null;
        }
        times.Sort();
        Debug.Log($"STRIKE QUERY N={times.Count} median={times[times.Count/2]:F2}ms p95={times[(int)(times.Count*.95f)]:F2}ms max={times[times.Count-1]:F2}ms");
        var samples=new HashSet<SurfaceKind>();
        foreach(int id in new[]{4,3,11,2,7,10,23,24}){
            Enter(id);Frames(22);
            int before=Count();
            // Select real, broad faces, so the close-up can show the edge of
            // the chip and the underlying texture without a debug overlay.
            for(int step=0;step<45;step++){
                float z=1.42f+(step/9)*3.67f;
                float x=step%2==0?1:-1;
                V p=new V(x*1.55f,VeilGround(z),z);
                V view=new V(x,(step%3-1)*.32f,(step%9/3-1)*.36f).normalized;
                var ray=new Ray(p+V.up*1.595f,view);
                if(!TryStreetSurface(ray,9,out var face)||face.distance<1.16f||face.distance>5.5f||
                   V.Dot(face.normal,view)>-.82f||face.kind==SurfaceKind.Water)continue;
                if(samples.Contains(face.kind)&&(id!=11||Count()!=before))continue;
                if(Min((face.b-face.a).magnitude,(face.c-face.b).magnitude)<.26f&&step<39)continue;
                Place(p,0,0);
                eye.transform.rotation=Q.LookRotation((face.point-eye.transform.position).normalized);
                Frames(4);
                int n=Count(),ammo=cargo.rounds;
                string name=face.kind.ToString()+id;
                Debug.Log($"STRIKE FRAME {name} on {face.owner.name} d={face.distance:F2} at={face.point:F3} n={face.normal:F2}");
                Fire();Frames(3);
                Check(Count()==n+1&&cargo.rounds==ammo-1&&cargo.stains.Count==0,$"{name} from centre, no ink");
                if(Count()==n)continue;
                Snap(path,name+"Dust",1440);
                Frames(38);
                Snap(path,name,1440);
                eye.transform.position=face.point+face.normal*.69f+V.up*.035f;
                eye.transform.rotation=Q.LookRotation(-face.normal);
                Snap(path,name+"Detail",1440);
                samples.Add(face.kind);
                if(id==11)break;
                if(samples.Count>=4)break;
            }
            if(id==11)Check(Count()>before&&Refuge(World)&&!Stunned,"safe street still receives marks");
            if(samples.Count>=4&&id>=11)break;
            yield return null;
        }
        Check(samples.Contains(SurfaceKind.Stone)&&samples.Count>=3,"distinct visible materials "+string.Join(", ",samples));
        Enter(4);Frames(18);
        int rainMarks=Count();
        Check(rainMarks>0,"rain street retains marks");
        Enter(1);Frames(18);Check(Count()==0,"no cross-world marks");
        Enter(4);Frames(18);Check(Count()==rainMarks,"marks persist on return");
        cargo.rounds=0;
        Fire();Frames(24);
        Check(Count()==rainMarks,"dry trigger leaves no mark");
        Enter(4);Frames(30);
        bool record=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetHandlingFrames")>=0;
        int shoes=sound.ShoeContacts;
        Place(start,0,3);
        cargo.rounds=4;
        const int hz=44100;
        float[] mix=record?new float[2*hz*6]:null;
        int frame=0;
        void Capture(AudioSource a,float delay)=>MixProofCue(mix,a,frame*dt+delay);
        sampleCue=Capture;
        int shots=0;
        for(;frame<360;frame++){
            int before=sound.ShoeContacts;
            clock+=dt;
            WristKeys(clock,0,false);
            var input=frame<12||frame>=168?V.zero:frame<124?V.forward:new V(.61f,0,1);
            Advance(input,frame>=89&&frame<162,false,dt);
            if(before!=sound.ShoeContacts)Capture(sound.LastShoe,0);
            bool aim=frame>=183&&frame<274;
            bool fire=frame==58||frame==209||frame==220||frame==258||frame==294;
            int ammo=cargo.rounds;
            HandleCargoKeys(dt,false,false,fire,aim);
            if(ammo!=cargo.rounds){
                shots++;
                Debug.Log($"STRIKE REPORT t={frame*dt:F3}s rounds={cargo.rounds}");
            }
            WristFrame(clock,dt);
            if(frame==220)Check(pressPending&&cargo.rounds==2,"slightly early tap buffered");
            if(frame==223)Check(!pressPending&&cargo.rounds==1,"one queued tap, one round");
            if(frame==250)Check(wrist.SightDrift<.01f&&wrist.SightCant<.001f,"steady again after moving and paired shots");
            if(frame==296)Check(action==Manipulation.Inspect,"dry press inspects open slide");
            if(frame%2==0&&record)Snap(path,"Stride"+(frame/2).ToString("D3"),768);
            if(frame%30==0)yield return null;
        }
        sampleCue=null;
        Check(sound.ShoeContacts-shoes>=5,"sounded gait "+(sound.ShoeContacts-shoes));
        Check(shots==4&&cargo.rounds==0,"four discharges including last hold-open");
        if(record)SaveAudition(path,"Stride",mix,2);
        cargo.rounds=2;
        Fire();Frames(11);Fire();
        Check(pressPending,"pending before watch");
        ToggleWrist();Frames(23);ToggleWrist();Frames(42);
        Check(cargo.rounds==1&&!pressPending,"watch cancels early press");
        int saved=Lens.gunVolume;
        foreach(int volume in new[]{0,100,125,150}){
            Lens.gunVolume=volume;
            float loudest=0;
            sampleCue=(a,delay)=>loudest=Max(loudest,a.volume);
            ReportShot();
            Check(Abs(loudest-.91f*.65f*volume*.01f)<.001f,$"gain {volume}% peak control {loudest:F3}");
        }
        Lens.gunVolume=saved;sampleCue=null;
        foreach(int fps in new[]{30,60,120}){
            Enter(4);
            cargo.rounds=3;
            float tick=1f/fps;
            for(int j=0;j<fps;j++){
                clock+=tick;
                WristKeys(clock,0,false);
                HandleCargoKeys(tick,false,false,j==0||j==fps/6,false);
                WristFrame(clock,tick);
            }
            Check(cargo.rounds==1&&!pressPending,"paired presses, no automatic fire at "+fps+" fps");
        }
        // Check a loose magazine in addition to the assembled frame.
        cargo=NewCargo();SetParcel(Magazine,Where.Hand);RefreshCargo();
        Place(start,0,3);Frames(38);
        passageProof=true;
        int source=World;
        WristKeys(clock,0,true);Frames(10);
        Check(Held==Magazine&&wrist.ShowsItem,"magazine kept during approach");
        Frames(7);Snap(path,"LeaveClip",1152);
        Check(World!=source&&departingView?.parcel!=null&&Held<0&&cargo.parts[Magazine].world==source,"loose magazine lingers in source");
        WristKeys(clock,0,true);Frames(18);Frames(70);
        Check(departingView==null&&carry==null&&Held<0&&cargo.rounds==Capacity,"rapid tap releases visual without duplicating item");
        Enter(4);Frames(24);ToggleWrist();Frames(28);
        WristKeys(clock,0,true);Frames(19);Snap(path,"LeaveWatch",1152);
        Check(Held<0&&departingView?.parcel!=null&&cargo.parts[0].world==4,"cross with raised watch");
        Frames(67);passageProof=false;
        Debug.Log("STRIKE CHECK errors="+errors);
        Application.Quit(errors==0?0:1);
    }
}
