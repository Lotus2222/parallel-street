using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

// All one-shots are made once. Separating the handling transients keeps
// the latch and the spring locked to the motion, even at a low frame rate.
public partial class Walk {
    enum Clack { Glove,Wire,Draw,Seat,Back,Forward,Fire,Street,Inside,Tunnel,Lock,Dry,Brass,Ink,Crash,Transfer,
                 Mortar,Ring,Shard,Timber,Soil,Splash,Swing,Thump,MagDrop,MagBounce }
    AudioClip[] mechanics;
    AudioSource[] events3D;
    int emitter;
    AudioClip MachineClip(Clack soundId){
        int k=(int)soundId;
        const int hz=44100;
        var rng=new System.Random(42473+k*417);
        float[] x=new float[(int)(hz*(soundId==Clack.Crash?.65f:soundId==Clack.Shard||soundId==Clack.Ring?.46f:.322f))];
        void Pop(float at,float span,float gain,float baseHz,float grit,float tone,float bend=0){
            int first=(int)(hz*at);float a=0,b=0,theta=0;
            float fast=1-Exp(-2*PI*grit/hz),slow=1-Exp(-2*PI*grit*.19f/hz);
            for(int i=first;i<x.Length;i++){
                float t=(float)(i-first)/hz;
                if(t>span*6)break;
                float r=(float)rng.NextDouble()*2-1;
                a+=fast*(r-a);b+=slow*(r-b);
                theta+=2*PI*(baseHz+bend*Exp(-t*74))/hz;
                float y=(a-b)*1.84f+tone*Sin(theta);
                x[i]+=gain*Min(1,(i-first)*.104f)*Exp(-t/span)*y;
            }
        }
        void Snap(float at,float gain,float key){
            Pop(at,.0071f,gain,1650*key,13400,.29f);
            Pop(at+.001f,.027f,.52f*gain,422*key,2900,.51f);
            Pop(at+.002f,.048f,.15f*gain,2416*key,8850,.6f);
            Pop(at+.006f,.04f,.15f*gain,176*key,1550,.61f);
        }
        switch(soundId){
            case Clack.Swing:{
                // The sleeve brightens with the accelerating fist, then trails off.
                float air=0,cloth=0,low=0;
                for(int i=0;i<hz*.176f;i++){
                    float t=(float)i/hz;
                    float speed=SmoothStep(0,1,t/.066f)*SmoothStep(1,0,(t-.066f)/.11f);
                    float cut=.045f+.126f*speed;
                    air+=cut*((float)rng.NextDouble()*2-1-air);
                    cloth+=cut*(air-cloth);
                    low+=.023f*(cloth-low);
                    x[i]=speed*(cloth-low);
                }
                break;
            }
            case Clack.Thump:
                Pop(0,.006f,.64f,285,4800,.15f,135);
                Pop(.001f,.029f,1.12f,89,940,.69f,104);
                Pop(.005f,.019f,.49f,145,1860,.33f,33);
                break;
            case Clack.MagDrop:{
                // Base plate, short hollow body, then a little play in the follower.
                // The flight simulation supplies the actual bounce.
                Pop(0,.004f,.82f,752,5800,.31f,195);
                Pop(.0006f,.021f,.88f,214,1080,.68f,83);
                Pop(.001f,.013f,.44f,494,2230,.6f,61);
                Pop(.003f,.022f,.22f,1671,5300,.86f);
                Pop(.013f,.005f,.31f,982,5100,.43f);
                Pop(.029f,.008f,.25f,886,4500,.48f);
                Pop(.038f,.012f,.135f,2048,4580,.84f);
                Pop(.057f,.005f,.093f,1037,3100,.47f);
                // Slow and damp the recorded catch without altering the reload cue.
                var latch=mechanics[(int)Clack.Seat];
                var take=new float[latch.samples];
                latch.GetData(take,0);
                float edge=0;
                for(int i=0;i<hz*.134f;i++){
                    float pos=i*.79f;
                    int j=(int)pos;
                    edge+=.5f*(Lerp(take[j],take[j+1],pos-j)-edge);
                    x[i]+=.8f*edge*Min(1,i*.04f)*(1-SmoothStep(0,1,(i/(float)hz-.044f)/.09f));
                }
                break;
            }
            case Clack.MagBounce:
                Pop(0,.003f,.81f,934,4300,.32f);
                Pop(.001f,.011f,.75f,362,1560,.62f,51);
                Pop(.004f,.009f,.24f,1128,3130,.53f);
                break;
            case Clack.Mortar:
                Pop(0,.013f,1.12f,258,6250,.24f,190);
                Pop(.003f,.036f,.47f,134,1390,.35f);
                for(int j=0;j<13;j++)Pop(.014f+j*j*.0013f,.008f,.30f/(1+j*.16f),675+j*78,7810,.21f);
                break;
            case Clack.Ring:
                Pop(0,.007f,1.3f,1405,14600,.24f);
                Pop(.001f,.055f,.43f,778,4600,.76f,-64);
                Pop(.002f,.103f,.32f,2013,1550,1);
                Pop(.004f,.063f,.26f,3590,2300,.92f);
                break;
            case Clack.Shard:
                Pop(0,.011f,1.1f,1563,12400,.28f,500);
                Pop(.001f,.029f,.46f,535,7400,.42f);
                for(int j=0;j<13;j++){
                    float key=2230+4390*(float)rng.NextDouble();
                    float t=.008f+j*j*.0019f;
                    Pop(t,.022f,.31f/(1+j*.09f),key,10600,.99f);
                    Pop(t+.002f,.036f,.145f,key*1.45f,3500,1);
                }
                break;
            case Clack.Timber:
                Pop(0,.008f,1.18f,912,7560,.48f);
                Pop(.002f,.037f,.73f,237,1220,.79f,82);
                Pop(.017f,.026f,.31f,395,2910,.63f);
                Pop(.048f,.013f,.22f,611,5030,.33f);
                break;
            case Clack.Soil:
                Pop(0,.021f,.88f,143,1970,.38f,107);
                Pop(.008f,.048f,.43f,95,2680,.21f);
                break;
            case Clack.Splash:
                Pop(0,.018f,.84f,495,6250,.26f,-271);
                Pop(.003f,.054f,.47f,144,1480,.28f);
                for(int j=0;j<19;j++)Pop(.009f+j*.009f,.018f,.18f,540+j*82,8920,.27f,-316);
                break;
            case Clack.Wire:Snap(0,.76f,1.41f);Snap(.052f,.42f,1.7f);Pop(.01f,.098f,.29f,853,3869,.59f);break;
            case Clack.Brass:
                // Three decreasing impacts, with a different rim mode on
                // each bounce. Leave the low midrange to the shot.
                for(int j=0;j<3;j++){
                    float at=j==0?0:j==1?.102f:.157f;
                    float gain=j==0?.68f:j==1?.21f:.09f;
                    Pop(at,.004f,gain,1440,12800,.52f,190);
                    Pop(at,.023f,gain*.38f,3367+57*j,3550,1.18f);
                    Pop(at+.001f,.032f,gain*.24f,5860-108*j,5820,.97f);
                    Pop(at+.004f,.014f,gain*.29f,1665+158*j,7200,.51f);
                }
                break;
            case Clack.Ink:case Clack.Crash:
                Pop(0,.059f,1.63f,79,1210,.51f,93);
                for(int j=0;j<(k==14?28:11);j++)Pop(j*.012f,.008f,.523f,180+j*5,4430,.38f,200);
                if(k==14)Pop(.1f,.136f,.92f,54,563,.48f,126);break;
        }
        float peak=.35f;
        for(int i=0;i<x.Length;i++){x[i]=(float)System.Math.Tanh(x[i]*1.27f)*Clamp01((x.Length-i)/216f);peak=Max(peak,Abs(x[i]));}
        for(int i=0;i<x.Length;i++)x[i]*=.944f/peak;
        var clip=AudioClip.Create("Neutral · "+soundId,x.Length,1,hz,false);
        clip.SetData(x,0);return clip;
    }
    // Five independent field takes by johanwestling (CC0), transients
    // aligned and converted to 44.1 kHz mono. See RangeTakes.md.
    const int RangeCount=5;
    readonly AudioClip[] reports=new AudioClip[RangeCount];
    int reportIndex;
    // Keep all five original attacks. Supersede the outdoor recorder's
    // strong 130 ms slap with the space the player actually occupies.
    static void CloseReport(float[] take,int variant){
        const float rate=44100;
        float bass=0,edge=0,low=0,previous=0;
        int tap=515+variant*23;
        var room=new float[tap];
        float peak=.8f;
        for(int i=0;i<take.Length;i++){
            float t=i/rate;
            float s=take[i]*(1-.87f*SmoothStep(0,1,InverseLerp(.049f,.117f,t)));
            bass+=.029f*(s-bass);low+=.0079f*(bass-low);edge+=.377f*(s-edge);
            float weight=bass-low;
            // Short, damped reflections of the same field take give the
            // impulse weight between the initial crack and the metal stop.
            float early=room[i%tap];
            previous+=.111f*(early-previous);
            room[i%tap]=.74f*weight+.29f*edge+.63f*previous;
            float v=.83f*s+1.71f*weight+.23f*(s-edge)+.77f*previous;
            take[i]=(float)System.Math.Tanh(v*1.26f);
            peak=Max(peak,Abs(take[i]));
        }
        for(int i=0;i<take.Length;i++)take[i]*=.91f/peak;
    }
    void LoadReports(){
        var bank=Resources.Load<TextAsset>("StreetSound/RangeTakes");
        if(!bank||bank.bytes.Length!=595350)throw new System.IO.InvalidDataException("Missing RangeTakes");
        byte[] source=bank.bytes;
        int n=source.Length/(2*reports.Length);
        var samples=new float[n];
        for(int j=0;j<reports.Length;j++){
            for(int i=0;i<n;i++){
                int k=(j*n+i)*2;
                samples[i]=unchecked((short)(source[k]|(source[k+1]<<8)))/32768f;
            }
            CloseReport(samples,j);
            reports[j]=AudioClip.Create("Field · "+(j+1),n,1,44100,false);
            reports[j].SetData(samples,0);
        }
        mechanics[(int)Clack.Fire]=reports[0];
        // Filter and delay the recording itself for each reflection. Keep
        // the dry onset and the opposing walls on separate spatial sources.
        for(int place=0;place<3;place++){
            var room=(Clack)((int)Clack.Street+place);
            var body=new float[(int)(1.65f*44100)];
            float first=place==0?.038f:place==1?.013f:.029f;
            float decay=place==0?.117f:place==1?.059f:.259f;
            for(int h=0;h<(place==2?17:8);h++){
                reports[(h+place+2)%RangeCount].GetData(samples,0);
                float at=first+h*(place==2?.053f:first)+.007f*Sin(1.83f*h+place);
                float level=.66f*Exp(-(at-first)/decay);
                float low=0,high=0;
                float a=1-Exp(-2*PI*Lerp(4600,740,Clamp01(at*3+h*.075f))/44100);
                int start=RoundToInt(at*44100);
                int end=Min(n,body.Length-start);
                for(int i=0;i<end;i++){
                    low+=a*(samples[i]-low);high+=.014f*(low-high);
                    body[start+i]+=level*(low-.69f*high);
                }
            }
            float peak=.84f;
            for(int i=0;i<body.Length;i++)peak=Max(peak,Abs(body[i]));
            for(int i=0;i<body.Length;i++)body[i]*=.94f/peak*Clamp01((body.Length-i)/2300f);
            var clip=mechanics[(int)room]=AudioClip.Create("Return · "+room,body.Length,1,44100,false);
            clip.SetData(body,0);
        }
    }
    // Close mechanical transients by e9118586020, CC0. See Tools/ActionTakes.md.
    // Each sample is a separate event so the handoff or a frame hitch cannot
    // desynchronise the remaining impacts from the hand rig.
    void LoadHandling(){
        var cues=new[]{Clack.Glove,Clack.Draw,Clack.Seat,Clack.Back,Clack.Forward,Clack.Lock,Clack.Dry,Clack.Transfer};
        var bank=Resources.Load<TextAsset>("StreetSound/ActionTakes");
        var source=bank?bank.bytes:null;
        const int hz=44100,n=21168;
        if(source==null||source.Length!=n*2*cues.Length)
            throw new System.IO.InvalidDataException("Missing ActionTakes");
        var samples=new float[n];
        for(int j=0;j<cues.Length;j++){
            for(int i=0;i<n;i++){
                int k=(j*n+i)*2;
                samples[i]=unchecked((short)(source[k]|(source[k+1]<<8)))/32768f;
            }
            // Shorten overlapping cloth/metal tails. The stops themselves
            // remain at their measured offsets in the recordings.
            var cue=cues[j];
            float stop=cue switch{
                Clack.Glove=>.156f,Clack.Transfer=>.137f,Clack.Draw=>.22f,
                Clack.Seat=>.091f,Clack.Back=>.154f,Clack.Forward=>.107f,
                Clack.Lock=>.074f,_=>.155f
            };
            float low=0;
            for(int i=0;i<n;i++){
                float t=(float)i/hz;
                low+=.056f*(samples[i]-low);
                float head=cue==Clack.Glove||cue==Clack.Transfer?.69f:
                    cue==Clack.Back?Lerp(.56f,1,InverseLerp(.084f,.139f,t)):
                    cue==Clack.Forward?Lerp(.53f,1,InverseLerp(.023f,.059f,t)):1;
                float v=samples[i]+low*(cue==Clack.Seat?1.2f:.38f);
                samples[i]=Clamp(v,-.96f,.96f)*head*(1-SmoothStep(0,1,InverseLerp(stop,stop+.078f,t)));
            }
            var clip=mechanics[(int)cues[j]]=AudioClip.Create("Handling · "+cues[j],n,1,hz,false);
            clip.SetData(samples,0);
        }
        Resources.UnloadAsset(bank);
    }
    void PrepareMechanics(){
        mechanics=new AudioClip[(int)Clack.MagBounce+1];
        LoadReports();
        LoadHandling();
        for(int j=0;j<mechanics.Length;j++)if(!mechanics[j])mechanics[j]=MachineClip((Clack)j);
        events3D=new AudioSource[28];
        for(int j=0;j<events3D.Length;j++){
            var a=events3D[j]=new GameObject("Street · transient").AddComponent<AudioSource>();
            a.playOnAwake=false;a.dopplerLevel=0;a.priority=28;a.rolloffMode=AudioRolloffMode.Logarithmic;
            a.minDistance=2.6f;a.maxDistance=74;a.spatialBlend=.87f;
        }
    }
    void ReleaseMechanics(){
        if(events3D!=null)foreach(var a in events3D)if(a)Destroy(a.gameObject);
        if(mechanics!=null){
            mechanics[(int)Clack.Fire]=null;
            foreach(var a in mechanics)if(a)Destroy(a);
        }
        foreach(var r in reports)if(r)Destroy(r);
    }
    void UpdateMechanics(){
        if(events3D==null)return;
        foreach(var a in events3D)if(a)a.mute=sound.Muted;
    }
    void ClickAt(Clack id,V p,float gain,float delay=0,bool shot=false){
        // Rapid pairs overlap. Reuse a silent source before cutting off a
        // distant return or a casing scheduled to land on the pavement.
        int index=emitter++%events3D.Length;
        var a=events3D[index];
        for(int i=1;a.isPlaying&&i<events3D.Length;i++)a=events3D[(index+i)%events3D.Length];
        a.Stop();
        a.transform.position=p;a.mute=sound.Muted;
        bool source=id==Clack.Fire;
        a.pitch=source?1:1+(id==Clack.Brass?.092f:.019f)*Sin(emitter*5.9f);
        a.spatialBlend=source?.53f:((p-eye.transform.position).sqrMagnitude<.48f?.36f:.87f);
        // 100% matches the original default. Keep headroom all the way to
        // 150%, independently of the footstep fader.
        a.volume=gain*(shot?.65f*Lens.gunVolume*.01f:sound.Steps);
        a.clip=mechanics[(int)id];
        sampleCue?.Invoke(a,delay);
        if(delay<=0)a.Play();else a.PlayDelayed(delay);
    }
    float MagazineFloorGain(V point)=>Sqrt(SummerSound.CaseGain(World==Unlisted?Worlds+1:World,point));
    void SoundImpact(SurfaceHit hit){
        var cue=hit.kind switch {
            SurfaceKind.Glass=>Clack.Shard,SurfaceKind.Metal=>Clack.Ring,
            SurfaceKind.Wood=>Clack.Timber,SurfaceKind.Water=>Clack.Splash,
            SurfaceKind.Dirt=>Clack.Soil,_=>Clack.Mortar
        };
        // Let the impact follow the muzzle transient. Keep it in the scene
        // and let the distance roll-off carry the far end of the street.
        ClickAt(cue,hit.point,cue==Clack.Soil?.38f:.55f,.012f+hit.distance*.0047f);
    }
    void ClickGun(Clack id,float gain){
        // Keep the Foley close to the listener and let it cross the body with the hands.
        float x=id==Clack.Draw?-.19f:id==Clack.Transfer?-.16f:id==Clack.Seat?-.05f:id==Clack.Back?.025f:.14f;
        ClickAt(id,eye.transform.TransformPoint(x,-.12f,.49f),gain);
    }
    void ReportShot(){
        var t=eye.transform;V origin=t.position;
        bool under=World==StreetIndex.Shaft||World==StreetIndex.Rail&&origin.y<-4;
        bool roof=Physics.Raycast(origin,V.up,7.8f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        Clack echo=under?Clack.Tunnel:roof?Clack.Inside:Clack.Street;
        mechanics[(int)Clack.Fire]=reports[reportIndex];
        reportIndex=(reportIndex+3)%reports.Length;
        ClickAt(Clack.Fire,t.TransformPoint(.12f,-.05f,.64f),.91f,shot:true);
        // Street reflections remain fixed in the city when the listener
        // turns. The nearer wall responds sooner and more clearly.
        void Return(int side,float gain,float delay){
            V axis=V.right*side;
            float d=Physics.Raycast(origin,axis,out var wall,12,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                ?Clamp(wall.distance,.74f,9):6.6f;
            ClickAt(echo,origin+axis*Min(d,3)+V.forward*(side*.6f),
                gain*Lerp(1.15f,.61f,InverseLerp(1,8,d)),delay+.0058f*d,true);
        }
        Return(1,.32f,0);Return(-1,.218f,under?.038f:.013f);
        bool empty=cargo.rounds==0;
        ClickAt(empty?Clack.Lock:Clack.Forward,t.TransformPoint(.22f,-.12f,.47f),empty?.405f:.31f,empty?.025f:.032f,true);
        V casing=origin+t.right*(1.05f+.21f*Sin(cargo.rounds*2.48f))-V.up*1.36f;
        ClickAt(Clack.Brass,casing,.127f*SummerSound.CaseGain(World,casing),.394f+.043f*Cos(cargo.rounds*5.22f),true);
    }
}
