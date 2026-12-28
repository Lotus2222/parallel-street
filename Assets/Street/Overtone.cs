using System;
using UnityEngine;
using static UnityEngine.Mathf;

// Sound follows the encounter. It never registers a sighting, schedules an
// attack, or consumes the director's random sequence.
public partial class Walk {
    internal bool HoldScore=>settingsOpen||previewVeil||(!proof&&!Application.isFocused);
    internal bool ClearScore=>falling||quiet<Grace||nightAge<=0;
    internal bool ListenForSteps=>trailing||windowTail||chapter==Beat.Leap||
        chapter==Beat.Threat||chapter==Beat.Rush||chapter==Beat.Torn||chapter==Beat.Hook;
    internal float Dissonance {
        get {
            if(ClearScore)return 0;
            float rise=Ease(12,HuntAge+38,nightAge);
            float pursuit=Ease(EchoAge,HuntAge,nightAge)*Clamp01(pressure/4f);
            return Clamp01(.88f*rise+.12f*Ease(HuntAge,HuntAge+90,nightAge)+.16f*pursuit);
        }
    }
}

public partial class SummerSound {
    Walk walker;
    AudioClip harbor,rainKeys,courtyard;
    readonly AudioSource[] melodies=new AudioSource[2];
    AudioSource nocturne;
    int lead;
    float entryPitch,entryGain,scoreAge,unease,listen=1;
    System.Random scoreRandom;
    float Between(float min,float max)=>Lerp(min,max,(float)scoreRandom.NextDouble());
    static float Ramp(float start,float end,float value)=>SmoothStep(0,1,InverseLerp(start,end,value));
    static AudioClip Music(string name){
        var clip=Resources.Load<AudioClip>("Overtone/"+name);
        if(!clip)throw new InvalidOperationException("Missing score recording "+name);
        return clip;
    }
    void PrepareScore(){
        walker=GetComponent<Walk>();
        scoreRandom=proof?new System.Random(5187):new System.Random();
        harbor=Music("Harbor");rainKeys=Music("AfterRain");courtyard=Music("Courtyard");
        melodies[0]=Voice(true);melodies[1]=Voice(true);
        nocturne=Voice(true);nocturne.clip=Music("Undertone");
        PrepareInterference();
    }

    // Entry points are rests, breaths or the lead-in to a phrase. Gains are
    // relative to the ambience control; they never multiply the street decks.
    (AudioClip clip,float gain,float pitch,float offset) Opening(int slot){
        switch(slot){
            case 1:return (harbor,.042f,1,7);
            case 2:return (courtyard,.04f,1.04f,2);
            case 3:return (rainKeys,.033f,.82f,12);
            case 4:return (harbor,.04f,.92f,18);
            case 5:return (courtyard,.044f,.93f,25);
            case 6:return (rainKeys,.034f,.91f,31);
            case 7:return (rainKeys,.043f,1.07f,13);
            case 8:return (rainKeys,.047f,1.01f,41);
            case 9:return (harbor,.031f,.85f,37);
            case 10:return (courtyard,.038f,.91f,9);
            case 11:return (harbor,.045f,.98f,25);
            case 12:return (rainKeys,.04f,.96f,30);
            case 13:return (harbor,.032f,.87f,45);
            case 14:return (courtyard,.029f,.82f,18);
            case StreetIndex.Rail:return (rainKeys,.034f,.87f,40);
            case StreetIndex.Orchard:return (courtyard,.042f,.96f,3);
            case StreetIndex.Forest:return (courtyard,.036f,.88f,24);
            case StreetIndex.Haifeng:return (harbor,.034f,.96f,6);
            case StreetIndex.Futuro:return (rainKeys,.045f,1.045f,13);
            case StreetIndex.Sunrise:return (harbor,.036f,1.03f,19);
            case StreetIndex.Sunshower:return (courtyard,.04f,1.02f,9);
            case StreetIndex.Shambhala:return (courtyard,.037f,.81f,19);
            case StreetIndex.Bharata:return (courtyard,.034f,.94f,2);
            // The Paris radio, industrial, marsh, strongly authored dark
            // ambiences and the unlisted street keep their own openings.
            default:return (null,0,1,0);
        }
    }

    bool Sanctuary=>world==11||world==count;
    static void Silence(AudioSource voice){
        voice.Stop();voice.volume=0;
    }
    void StillNight(){
        unease=0;listen=1;
        Silence(nocturne);
        ClearInterference();
    }
    void ChooseScore(){
        if(Sanctuary||walker.ClearScore)StillNight();else ClearInterference();
        var cue=Opening(world);
        entryPitch=cue.pitch;entryGain=cue.gain;scoreAge=0;
        if(world==count){
            foreach(var a in melodies){Silence(a);a.clip=null;}
            return;
        }
        // On rapid Tab changes recycle the quieter voice. Adjacent worlds
        // sharing a cue can continue the same musical phrase.
        if(!cue.clip)return;
        if(melodies[lead].clip!=cue.clip){
            if(melodies[1-lead].clip==cue.clip||melodies[lead].volume>=melodies[1-lead].volume)lead=1-lead;
        }
        var next=melodies[lead];
        if(next.clip!=cue.clip){
            Silence(next);
            next.clip=cue.clip;next.pitch=cue.pitch;next.time=cue.offset;
            next.Play();
        }
    }
    void MixScore(float dt){
        bool hold=walker.HoldScore;
        if(!hold)scoreAge+=dt;
        bool clear=Sanctuary||walker.ClearScore;
        if(clear&&unease>0)StillNight();
        float level=Air*Air;
        if(!hold&&!clear){
            unease=MoveTowards(unease,walker.Dissonance,dt*.12f);
            listen=MoveTowards(listen,walker.ListenForSteps?.26f:1,dt*(walker.ListenForSteps?3.9f:.56f));
        }
        float space=1-.68f*Ramp(.36f,.89f,Sin(scoreAge*.167f+world*.46f));
        float opening=entryGain*level*(1-Ramp(.035f,.73f,unease))*space*
                      Ramp(0,3.25f,scoreAge)*Lerp(.56f,1,listen);
        for(int i=0;i<2;i++){
            var a=melodies[i];
            if(!a.clip)continue;
            bool outgoing=i!=lead||entryGain<=0;
            if(!outgoing)a.pitch=MoveTowards(a.pitch,entryPitch,dt*.052f);
            float target=outgoing?0:opening;
            a.volume=level==0?0:Lerp(a.volume,target,1-Exp(-dt*(outgoing?3.3f:2.5f)));
            if(outgoing&&a.volume<.000013f){Silence(a);a.clip=null;}
        }
        if(clear)return;
        float dark=Ramp(.13f,.95f,unease);
        if(dark>0&&!nocturne.isPlaying){
            nocturne.time=Between(0,31);nocturne.Play();
        }
        // Keep gaps in the drone even at full pressure. There is only one
        // continuous low score when crossing worlds in the same pursuit.
        float breath=.5f+.5f*Sin(noiseClock*.31f+Sin(noiseClock*.133f)*1.8f);
        float ceiling=world==StreetIndex.Zone||world==StreetIndex.Portico?.044f:
                     world==StreetIndex.Moor||world==StreetIndex.Empire?.069f:.103f;
        nocturne.pitch=.956f+.043f*Sin(noiseClock*.076f);
        nocturne.volume=ceiling*level*dark*listen*Lerp(.47f,1,breath)*(hold?.25f:1);
        MixInterference(hold?0:dt,hold);
    }
}
