using System;
using System.IO;
using UnityEngine;

public partial class SummerSound : MonoBehaviour
{
    const int rate=24000;
    static readonly int count=StreetIndex.Total+1;
    public const int seconds=22;
    const string root="StreetSound/";
    const string airKey="QuietStreet.Air",footKey="QuietStreet.Foot";
    readonly AudioClip[] atmos=new AudioClip[count];
    readonly AudioSource[] decks=new AudioSource[2];
    readonly AudioSource[] shoes=new AudioSource[4];
    readonly float[] fade=new float[2];
    readonly int[] resumes=new int[count];
    AudioSource drop,radio,thunder;
    public float tempest=1;
    public void Peal(float side){
        if(!thunder||world!=StreetIndex.Moor)return;
        thunder.panStereo=side;thunder.pitch=UnityEngine.Random.Range(.91f,1.04f);
        thunder.Play();
    }
    Transform ears;
    bool heard;
    static readonly Vector3 cafe=new Vector3(-3.487f,.832f,3.45f);
    int world,active;
    float duck;
    bool proof;
    public float Air {get;private set;}
    public float Steps {get;private set;}
    public bool Muted {get;private set;}
    public void ToggleMute(){
        Muted=!Muted;
        incident.mute=Muted;
        foreach(var local in room)local.source.mute=Muted;
        foreach(var source in GetComponents<AudioSource>())source.mute=Muted;
    }
    public void SetLevel(bool air,float value){
        value=Mathf.Clamp01(value);
        if(air)Air=value;else Steps=value;
        if(!proof)PlayerPrefs.SetFloat(air?airKey:footKey,value);
    }
    public void Save(){if(!proof)PlayerPrefs.Save();}
    AudioSource Voice(bool loop){
        var a=gameObject.AddComponent<AudioSource>();
        a.playOnAwake=false;a.loop=loop;a.spatialBlend=0;a.volume=0;
        return a;
    }
    static AudioClip Sample(string name){
        var clip=Resources.Load<AudioClip>(root+name);
        if(!clip)throw new InvalidOperationException("Missing street recording "+name);
        return clip;
    }
    void Awake(){
        proof=Array.IndexOf(Environment.GetCommandLineArgs(),"-streetProof")>=0;
        Air=proof?.45f:Mathf.Clamp01(PlayerPrefs.GetFloat(airKey,.45f));
        Steps=proof?.65f:Mathf.Clamp01(PlayerPrefs.GetFloat(footKey,.65f));
        for(int i=0;i<count;i++)atmos[i]=Sample("A"+StreetIndex.Recording(i+1).ToString("00"));
        decks[0]=Voice(true);decks[1]=Voice(true);
        for(int i=0;i<shoes.Length;i++)shoes[i]=Voice(false);
        LoadSoles();LoadReceiver();LoadBastion();LoadGorge();
        thunder=Voice(false);thunder.clip=Sample("FellThunder");
        radio=Voice(false);radio.clip=Sample("Poste");
        ears=GetComponentInChildren<Camera>().transform;
        drop=Voice(false);drop.clip=Sample("Descent");
        PrepareScore();
    }
    // Only committed travel changes the mixer. The menu renders previews silently.
    public void Choose(int target){
        int nextWorld=target==-1?count:target;
        if(nextWorld==world||nextWorld>count||nextWorld<1)return;
        if(world!=0)resumes[world-1]=decks[active].timeSamples;
        if(world==StreetIndex.Plain&&plainTrain)plainTrain.Stop();
        if(world==StreetIndex.Paris){radio.Stop();radio.volume=0;heard=false;}
        if(world==StreetIndex.Zone){
            Shader.SetGlobalVector("_MarshLeft",Vector4.zero);
            Shader.SetGlobalVector("_MarshRight",Vector4.zero);
        }
        if(world==StreetIndex.Moor)thunder.Stop();
        if(world==StreetIndex.Shambhala||nextWorld==StreetIndex.Shambhala)RidgeSound(nextWorld==StreetIndex.Shambhala);
        if(world==StreetIndex.Sunshower||nextWorld==StreetIndex.Sunshower)ShowerSound(nextWorld==StreetIndex.Sunshower);
        if(world==StreetIndex.Bastion||nextWorld==StreetIndex.Bastion)BastionSound(nextWorld==StreetIndex.Bastion);
        bool crossingGorge=world==StreetIndex.Gorge||nextWorld==StreetIndex.Gorge;
        if(crossingGorge){
            // No outgoing crossfade in the empty reservoir. Discard both tails,
            // including one from the previous world if Tab was tapped rapidly.
            foreach(var a in decks){a.Stop();a.clip=null;a.volume=0;}
            fade[0]=fade[1]=0;
            GorgeVoices(nextWorld==StreetIndex.Gorge);
        }
        world=nextWorld;
        ChooseScore();
        int slot=1-active;
        if(decks[slot].clip!=atmos[world-1]){
            // Rapid taps may arrive mid-fade. Keep the louder channel as the tail.
            if(fade[slot]>fade[active])slot=active;
            var voice=decks[slot];
            voice.Stop();voice.volume=fade[slot]=0;
            voice.clip=atmos[world-1];
            voice.timeSamples=resumes[world-1]%voice.clip.samples;
            voice.Play();
        }
        active=slot;
        distance=0;
    }
    void Update()=>Mix(Time.unscaledDeltaTime);
    float RadioLevel(float distanceToCafe)=>.115f*Air*Air*(1-Mathf.SmoothStep(0,1,(distanceToCafe-1.62f)/9.16f));
    void Mix(float delta){
        float dt=Mathf.Min(.05f,delta);
        ReceiverLevels();MoveEcho();
        MixScore(dt);
        if(world==StreetIndex.Plain)RailFreight(dt);
        if(world==StreetIndex.Bastion)MixBastion();
        if(world==StreetIndex.Gorge)MixGorge(dt);
        if(world==StreetIndex.Paris){
            Vector3 offset=cafe-ears.position;
            if(!heard&&offset.sqrMagnitude<49){radio.Play();heard=true;}
            radio.panStereo=.68f*Vector3.Dot(ears.right,offset.normalized);
            radio.volume=Mathf.MoveTowards(radio.volume,RadioLevel(offset.magnitude)*(1-.976f*signalDrop),dt*.19f);
        }
        if(world==StreetIndex.Shambhala)RidgeMix(dt);
        if(world==StreetIndex.Sunshower)ShowerMix(dt);
        thunder.volume=.19f*Air*Air*tempest;
        duck=Mathf.MoveTowards(duck,0,dt*2.85f);
        float gain=BedGain(world,transform.position.z)*(1-.116f*duck);
        for(int i=0;i<2;i++){
            var a=decks[i];
            if(!a.clip)continue;
            fade[i]=Mathf.MoveTowards(fade[i],i==active?1:0,dt*(i==active?2.15f:3.12f));
            a.volume=gain*Mathf.SmoothStep(0,1,fade[i]);
            if(i!=active&&fade[i]<=0){a.Stop();a.clip=null;}
        }
    }
    float BedGain(int id,float z){
        float down=Mathf.SmoothStep(0,1,(z-30)/21);
        if(id==StreetIndex.Gorge)return Air*Air*(.051f+.056f*Mathf.SmoothStep(0,1,(z-14)/25)+.046f*down);
        if(id==StreetIndex.Moor)return .132f*Air*Air*(.08f+.92f*tempest)*(.87f+.21f*down);
        if(id==StreetIndex.Shambhala)return .118f*Air*Air*(.861f+.47f*down);
        if(id==StreetIndex.Sunshower)return .097f*Air*Air*(.98f+.13f*down);
        if(id==StreetIndex.Haifeng)return .094f*Air*Air*(.91f+.15f*down);
        if(id==StreetIndex.Futuro)return .096f*Air*Air*(.82f+.61f*down);
        if(id==StreetIndex.Portico)return .064f*Air*Air*(.82f+.43f*down);
        if(id==StreetIndex.Matera)return .084f*Air*Air*(.83f+.47f*down);
        if(id==StreetIndex.Zone)return .129f*Air*Air*(.886f+.31f*down);
        if(id==StreetIndex.Empire)return .083f*Air*Air*(.928f+down*.212f);
        if(id==StreetIndex.Pomegranate)return .096f*Air*Air*(.73f+.74f*down);
        if(id==StreetIndex.Plain)return .11f*Air*Air*(.79f+.48f*Mathf.InverseLerp(-11,51,z));
        if(id==StreetIndex.Bastion)return .117f*Air*Air*(.81f+.59f*down);
        bool water=id==5||id==10||id==StreetIndex.Orchard;
        float space=water||id==StreetIndex.Rail?.79f+.33f*down:id==3||id==7||id==11?1-.27f*down:.93f;
        return .086f*Air*Air*space;
    }
    public void Fall(){
        drop.volume=.31f*Air;drop.Play();
    }
    public static float TapeDistance(float t){
        // Linger between the television and bicycle, then reach the same
        // overlook. Use this time base for both steps and camera travel.
        float u=Mathf.Clamp01((t-4f)/3f);
        float v=(48.65f-5f*.79f)/15f;
        float end=Mathf.Clamp(t-19.75f,0,1.5f);
        return .79f*Mathf.Max(Mathf.Min(t,21.25f)-.5f,0)+(v-.79f)*(1.5f*u*u+Mathf.Max(Mathf.Min(t,21.25f)-7f,0))-v*end*end/3;
    }
    public static float TourDistance(float t){
        // One uninterrupted descent with a short easing interval at either end.
        t=Mathf.Clamp(t-.55f,0,20.75f);
        float v=48.65f/19.25f;
        if(t<1.5f)return t*t*v/3;
        if(t>19.25f)return 48.65f-Mathf.Pow(20.75f-t,2)*v/3;
        return (t-.75f)*v;
    }
}
