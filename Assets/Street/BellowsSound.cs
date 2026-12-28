using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class SummerSound {
    // A place in the scene feeds the same listener, mute switch and ambience
    // fader as the other street sounds. Use two mouths of one resonator, so
    // the overtone can bloom while the low breath is dying away.
    public enum Breath { Trace, Reply, Focus, Hook }
    AudioClip murmur,tuning,descent;
    class Partial {
        public AudioSource voice;
        public AudioLowPassFilter filter;
        public V at;
        public float weight,cut,range;
        public bool fading;
    }
    Partial bass,upperNote;
    internal System.Action<Breath,V> onBreath;
    internal bool BreathActive=>bass!=null&&(bass.voice.isPlaying||upperNote.voice.isPlaying);
    void WarmBreath(){
        if(bass!=null)return;
        murmur=Sample("CantusTrace");tuning=Sample("CantusFocus");descent=Sample("CantusHook");
        Partial Part(string label){
            var node=new GameObject(label);
            node.transform.SetParent(transform,false);
            var voice=node.AddComponent<AudioSource>();
            voice.playOnAwake=false;voice.volume=0;
            voice.mute=Muted;voice.priority=39;voice.dopplerLevel=0;
            voice.spatialBlend=1;voice.rolloffMode=AudioRolloffMode.Linear;
            voice.minDistance=2.4f;voice.maxDistance=96f;
            return new Partial{voice=voice,filter=node.AddComponent<AudioLowPassFilter>()};
        }
        bass=Part("Low breath");upperNote=Part("Upper partial");
    }
    void CutBreath(bool immediate){
        if(bass==null)return;
        void Cut(Partial part){
            part.fading=true;
            if(immediate){
                part.voice.Stop();part.voice.clip=null;
                part.voice.volume=part.cut=0;
            }
        }
        Cut(bass);Cut(upperNote);
    }
    public void HushBreath()=>CutBreath(false);
    public void Breathe(Breath cue,V at,float pitch){
        WarmBreath();
        bool focus=cue==Breath.Focus,hook=cue==Breath.Hook;
        if(focus)bass.fading=true;
        if(hook)CutBreath(true);
        var p=focus?upperNote:bass;
        p.at=at;p.cut=1;p.fading=false;p.range=hook?.012f:focus?.025f:.049f;
        p.weight=hook?.456f:focus?.451f:cue==Breath.Reply?.475f:.397f;
        var v=p.voice;
        v.Stop();v.clip=hook?descent:focus?tuning:murmur;
        v.pitch=pitch;v.mute=Muted;
        PositionPartial(p,0);
        if(cue==Breath.Reply)v.timeSamples=RoundToInt(v.clip.frequency*.2f);
        v.Play();onBreath?.Invoke(cue,at);
    }
    void PositionPartial(Partial part,float dt){
        var v=part.voice;
        if(!v||!v.clip)return;
        if(part.fading)part.cut=Max(0,part.cut-dt*9.6f);
        if(part.cut<=0){v.Stop();v.clip=null;v.volume=0;return;}
        V d=part.at-ears.position;
        v.transform.position=part.at;v.mute=Muted;
        float far=1/(1+.63f*part.range*Max(0,d.magnitude-2.4f));
        // A muted top end behind the listener keeps the warning distinct
        // from the brighter answer which moves over the player's head.
        float front=SmoothStep(0,1,InverseLerp(-.85f,.62f,V.Dot(ears.forward,d.normalized)));
        part.filter.cutoffFrequency=Lerp(1480,8100,front)*Lerp(.67f,1,far);
        v.volume=Air*far*part.weight*part.cut*part.cut;
    }
    public void MoveBreath(V point,bool focus){
        if(bass==null)return;
        if(focus)upperNote.at=point;else bass.at=point;
    }
    public void Ring(float dt){
        if(bass==null)return;
        PositionPartial(bass,dt);PositionPartial(upperNote,dt);
    }
}
