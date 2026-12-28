using UnityEngine;
using V=UnityEngine.Vector3;

// The neutral bicycle has no audio or detection radius. This emitter follows
// the moving anchor once it appears. Phantom steps never advance the player gait.
public partial class SummerSound {
    public enum Cry { Cough,Bellows,Wail,Seize,Across,Rift,Split }
    AudioClip[] throat;
    AudioSource lung,echoShoe;
    float fury;
    V echoPoint;
    float echoWeight;
    public int Echoes{get;private set;}
    public System.Action<string,float,float,float> onEcho;
    V throatPoint;
    Cry cueKind;
    public int Calls{get;private set;}
    public System.Action<Cry,float,float,float> onCue;
    public void WarmVoice(){
        if(throat!=null)return;
        throat=new[]{Sample("Cough"),Sample("Bellows"),Sample("Wail"),Sample("Seize"),Sample("Across"),Sample("Rift"),Sample("Split")};
        WarmBreath();
        lung=Voice(false);lung.mute=Muted;
        lung.dopplerLevel=0;lung.ignoreListenerPause=false;
    }
    public void StopPursuit(){
        CutBreath(true);
        if(lung){lung.Stop();lung.clip=null;}
        if(echoShoe){echoShoe.Stop();echoShoe.clip=null;}
    }
    public void EchoStep(V source,int variant,float pitch,float weight=1){
        if(!echoShoe)echoShoe=Voice(false);
        echoPoint=source;echoWeight=weight;
        echoShoe.Stop();echoShoe.mute=Muted;
        echoShoe.clip=soles[(int)Surface(world,source),variant];
        echoShoe.pitch=pitch;Echoes++;
        MoveEcho();
        onEcho?.Invoke(echoShoe.clip.name,pitch,echoShoe.volume,echoShoe.panStereo);
        echoShoe.Play();
    }
    public void MoveEcho(){
        if(lung&&lung.clip)VoiceLevel();
        if(!echoShoe||!echoShoe.clip)return;
        V d=echoPoint-ears.position;
        echoShoe.volume=StepGain(false,false)*.88f*echoWeight/(1+.071f*d.magnitude);
        echoShoe.panStereo=.95f*V.Dot(ears.right,d.normalized);
    }
    public void Utter(Cry cue,V source,float pitch,float rage=0){
        if(cue==Cry.Wail||cue==Cry.Seize)CutBreath(false);
        WarmVoice();Calls++;fury=Mathf.Clamp01(rage);
        cueKind=cue;throatPoint=source;
        lung.Stop();lung.mute=Muted;
        lung.pitch=pitch;lung.clip=throat[(int)cue];
        VoiceLevel();
        onCue?.Invoke(cue,pitch,lung.volume,lung.panStereo);
        lung.Play();
    }
    public void MoveVoice(V at){
        throatPoint=at;
        if(lung&&lung.clip)VoiceLevel();
    }
    void VoiceLevel(){
        V d=throatPoint-ears.position;
        float near=1f/(1+.048f*Mathf.Max(0,d.magnitude-2));
        bool touch=cueKind==Cry.Seize;
        float v=touch?.42f:cueKind==Cry.Wail?Mathf.Lerp(.57f,.99f,fury):cueKind==Cry.Bellows?.48f:.43f;
        lung.volume=v*Air*(touch?1:cueKind==Cry.Wail?Mathf.Lerp(near,Mathf.Sqrt(near),fury*.74f):near);
        lung.panStereo=touch?0:.92f*V.Dot(ears.right,d.normalized);
    }
}
