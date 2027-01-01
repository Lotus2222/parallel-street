using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class SummerSound {
    AudioSource receiver,incident;
    AudioLowPassFilter incidentFilter;
    AudioClip[] noises;
    Renderer glass;
    Brook aquarium;
    MaterialPropertyBlock screenBlock;
    static readonly int SnowId=Shader.PropertyToID("_ChannelLoss");
    V monitor,origin;
    float noiseClock,signalDrop,intervalLeft,incidentAge,incidentLevel;
    int previousNoise=-1,quadrant=-1;

    void PrepareInterference(){
        StageSounds();
        receiver=Voice(true);receiver.clip=Music("Wire");
        noises=new[]{Music("Slats"),Music("Duct"),Music("Rattle"),Music("Scrape"),Music("Pipe")};
        // Keep an emitter fixed at its original world point as the player
        // walks past. Unity's listener follows the camera, including turns.
        var node=new GameObject("Distant street");
        node.transform.SetParent(transform,false);
        incident=node.AddComponent<AudioSource>();
        incident.playOnAwake=false;incident.spatialBlend=1;incident.dopplerLevel=0;
        incident.minDistance=2;incident.maxDistance=32;incident.rolloffMode=AudioRolloffMode.Linear;
        incidentFilter=node.AddComponent<AudioLowPassFilter>();
        incidentFilter.lowpassResonanceQ=1;
        if(!walker.aero)return;
        foreach(var r in walker.aero.GetComponentsInChildren<MeshRenderer>(true)){
            if(r.name!="AQ liquid crystal")continue;
            glass=r;
            aquarium=walker.aero.GetComponent<Brook>();
            monitor=r.transform.TransformPoint(new V(0,.879f,.357f));
            screenBlock=new MaterialPropertyBlock();
            r.GetPropertyBlock(screenBlock);
            break;
        }
    }
    void Snow(float amount){
        if(!glass)return;
        if(aquarium)aquarium.channelLoss=amount;
        screenBlock.SetVector(SnowId,new Vector4(amount,noiseClock,0,0));
        glass.SetPropertyBlock(screenBlock);
    }
    void ClearInterference(){
        StopStreet();
        Silence(receiver);Silence(incident);incident.clip=null;
        if(signalDrop>0)Snow(0);
        signalDrop=0;intervalLeft=Between(3,8);
    }
    // Loss begins with occasional broken sync. Late in the encounter the
    // tuning briefly clears and then goes out again. Both senses share it.
    void Reception(float dt,bool hold){
        bool radioSet=world==StreetIndex.Paris;
        if(!radioSet&&(world!=8||!glass))return;
        float t=noiseClock;
        float swell=.5f+.25f*Sin(t*1.27f+Sin(t*.43f))+.25f*Sin(t*.823f);
        float gaps=Ramp(.51f,.85f,swell+.09f*Sin(t*4.5f));
        float strength=Ramp(.16f,.96f,unease);
        float target=strength*Lerp(gaps,.83f+.17f*gaps,Ramp(.47f,.97f,unease));
        if(target<=0&&signalDrop<=0)return;
        signalDrop=MoveTowards(signalDrop,target,dt*(target>signalDrop?2.35f:1.18f));
        if(!radioSet)Snow(signalDrop);
        V delta=(radioSet?cafe:monitor)-ears.position;
        float range=delta.magnitude;
        float reach=radioSet?10.78f:6.8f;
        if(range>reach||signalDrop<=0){
            if(receiver.isPlaying)Silence(receiver);
            return;
        }
        if(!receiver.isPlaying){
            receiver.time=Between(0,12);receiver.Play();
        }
        receiver.panStereo=(radioSet?.68f:.87f)*V.Dot(ears.right,delta.normalized);
        receiver.pitch=(radioSet?.87f:1.08f)+.04f*Sin(t*1.93f);
        float flutter=1-.38f*Ramp(.56f,.93f,.5f+.5f*Sin(t*2.53f+2*Sin(t*.91f)));
        receiver.volume=flutter*(radioSet?.101f:.068f)*Air*Air*signalDrop*listen*
            (1-Ramp(1.25f,reach,range))*(hold?.2f:1);
    }
    void CastNoise(float strength){
        int which=scoreRandom.Next(noises.Length-(previousNoise<0?0:1));
        if(which>=previousNoise&&previousNoise>=0)which++;
        previousNoise=which;
        quadrant=(quadrant+scoreRandom.Next(1,4))%4;
        float azimuth=quadrant*90+Between(-38,38);
        float radius=Between(Lerp(7,3.8f,strength),14.5f);
        V forward=V.ProjectOnPlane(ears.forward,V.up).normalized;
        if(forward.sqrMagnitude<.01f)forward=V.forward;
        V ray=Quaternion.AngleAxis(azimuth,V.up)*forward;
        float lift=which==0||which==1?Between(1.8f,6.3f):Between(-.86f,2.14f);
        origin=ears.position+ray*radius+V.up*lift;
        incident.transform.position=origin;
        incident.clip=noises[which];incident.pitch=Between(.76f,1.07f);
        incidentAge=0;
        incidentLevel=Between(.081f,.138f)*Lerp(.52f,1,strength);
        incident.Play();
        // Leave irregular holes between sounds even during a prolonged hunt.
        intervalLeft=incident.clip.length/incident.pitch+Lerp(Between(14,26),Between(2.6f,7.2f),strength);
        if(scoreRandom.NextDouble()<.16)intervalLeft+=Between(5,12);
    }
    void MixInterference(float dt,bool hold){
        noiseClock+=dt;
        Reception(dt,hold);
        StreetVoices(dt,hold);
        float strength=Ramp(.17f,.94f,unease);
        if(!hold&&!walker.ListenForSteps&&strength>0&&Air>0&&!Muted){
            intervalLeft-=dt;
            if(intervalLeft<=0)CastNoise(strength);
        }
        if(!incident.clip)return;
        incidentAge+=dt;
        if(incidentAge*incident.pitch>=incident.clip.length){
            Silence(incident);incident.clip=null;
            return;
        }
        incident.transform.position=origin;
        V direction=origin-ears.position;
        float back=Ramp(-.28f,.88f,-V.Dot(direction.normalized,ears.forward));
        incidentFilter.cutoffFrequency=Lerp(8200,2400,back)/(1+.019f*direction.magnitude);
        incident.volume=hold?0:Air*Air*incidentLevel*listen;
    }
}
