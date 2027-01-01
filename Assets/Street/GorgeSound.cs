using UnityEngine;

public partial class SummerSound {
    AudioSource motorGorge,rainGorge,shipGorge;
    float gorgeWait=7.5f;
    public bool GorgeQuiet=>!motorGorge.isPlaying&&!rainGorge.isPlaying&&!shipGorge.isPlaying&&
        decks[0].clip!=atmos[StreetIndex.Gorge-1]&&decks[1].clip!=atmos[StreetIndex.Gorge-1];
    void LoadGorge(){
        motorGorge=Voice(true);motorGorge.clip=Sample("GorgeMotor");motorGorge.pitch=1.26f;
        rainGorge=Voice(true);rainGorge.clip=Sample("GorgeDrops");rainGorge.pitch=.89f;
        shipGorge=Voice(false);shipGorge.clip=Sample("GorgeHorn");shipGorge.pitch=.73f;
    }
    void GorgeVoices(bool here){
        motorGorge.volume=rainGorge.volume=shipGorge.volume=0;
        if(here){motorGorge.Play();rainGorge.Play();}
        else{motorGorge.Stop();rainGorge.Stop();shipGorge.Stop();}
    }
    void MixGorge(float dt){
        float z=ears.position.z;
        void Local(AudioSource a,Vector3 p,float r,float gain){
            Vector3 v=p-ears.position;
            a.panStereo=Vector3.Dot(ears.right,v.normalized)*.86f;
            a.volume=gain*Air*Air*(1-Mathf.SmoothStep(0,1,v.magnitude/r))*
                Mathf.Lerp(.68f,1,Vector3.Dot(ears.forward,v.normalized)*.5f+.5f);
        }
        Local(motorGorge,new Vector3(-3.56f,2.81f,3.83f),15,.112f);
        Local(rainGorge,new Vector3(-3.25f,1.73f,7.12f),13,.14f);
        shipGorge.panStereo=.54f*Vector3.Dot(ears.right,new Vector3(.4f,0,.9165f));
        shipGorge.volume=.057f*Air*Air*Mathf.SmoothStep(0,1,(z-24)/21);
        if(z>34&&!shipGorge.isPlaying&&(gorgeWait-=dt)<=0){
            shipGorge.Play();gorgeWait=62;
        }
    }
}
