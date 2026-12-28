using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

// All one-shots are made once. Separating the handling transients keeps
// the latch and the spring locked to the motion, even at a low frame rate.
public partial class Walk {
    enum Clack { Glove,Wire,Draw,Seat,Back,Forward,Fire,Street,Inside,Tunnel,Lock,Dry,Brass,Ink,Crash,Transfer }
    AudioClip[] mechanics;
    AudioSource[] events3D;
    int emitter;
    static AudioClip MachineClip(Clack soundId){
        int k=(int)soundId;
        const int hz=44100;
        var rng=new System.Random(42473+k*417);
        float[] x=new float[(int)(hz*(k==14?.65f:.322f))];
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

            case Clack.Wire:Snap(0,.76f,1.41f);Snap(.052f,.42f,1.7f);Pop(.01f,.098f,.29f,853,3869,.59f);break;
            case Clack.Brass:Snap(.031f,.5f,2.52f);Snap(.119f,.29f,2.73f);Snap(.18f,.14f,2.58f);break;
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
            reports[j]=AudioClip.Create("Field · "+(j+1),n,1,44100,false);
            reports[j].SetData(samples,0);
        }
        mechanics[(int)Clack.Fire]=reports[0];
        // Filter and delay the recording itself for each reflection. Keep
        // the dry onset and the opposing walls on separate spatial sources.
        for(int place=0;place<3;place++){
            var room=(Clack)((int)Clack.Street+place);
            var body=new float[(int)(1.65f*44100)];
            float first=place==0?.072f:place==1?.016f:.044f;
            float decay=place==0?.148f:place==1?.083f:.304f;
            for(int h=0;h<(place==2?17:8);h++){
                reports[(h+place+2)%RangeCount].GetData(samples,0);
                float at=first*(1+h*(.86f+.17f*Sin(h+place)))+.002f*h;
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
            var clip=mechanics[(int)cues[j]]=AudioClip.Create("Handling · "+cues[j],n,1,hz,false);
            clip.SetData(samples,0);
        }
        Resources.UnloadAsset(bank);
    }
    void PrepareMechanics(){
        mechanics=new AudioClip[(int)Clack.Transfer+1];
        LoadReports();
        LoadHandling();
        for(int j=0;j<mechanics.Length;j++)if(!mechanics[j])mechanics[j]=MachineClip((Clack)j);
        events3D=new AudioSource[16];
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
    void ClickAt(Clack id,V p,float gain,float delay=0){
        var a=events3D[emitter++%events3D.Length];a.Stop();
        a.transform.position=p;a.mute=sound.Muted;
        bool source=id==Clack.Fire;
        a.pitch=source?1:1+.024f*Sin(emitter*5.9f);
        a.spatialBlend=source?.53f:((p-eye.transform.position).sqrMagnitude<.48f?.36f:.87f);
        a.volume=gain*sound.Steps;
        a.clip=mechanics[(int)id];
        if(delay<=0)a.Play();else a.PlayDelayed(delay);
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
        ClickAt(Clack.Fire,t.TransformPoint(.12f,-.05f,.64f),.91f);
        ClickAt(echo,origin+t.right*2.71f+t.forward*.83f,.37f);
        ClickAt(echo,origin-t.right*2.4f-t.forward*.52f,.224f,under?.052f:.022f);
        ClickAt(cargo.rounds==0?Clack.Lock:Clack.Forward,t.TransformPoint(.22f,-.12f,.47f),.42f,cargo.rounds==0?.053f:.032f);
        ClickAt(Clack.Brass,origin+t.right*1.14f-V.up*1.36f,.28f,.354f);
    }
}
