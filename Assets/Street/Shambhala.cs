using UnityEngine;

public partial class Walk {
    [HideInInspector] public Material ridgeSkin,ridgeAir;
    [HideInInspector] public Texture2D ridgeArt;
    public bool OnRidge=>World==StreetIndex.Shambhala;
    public void LightRidge(){
        if(streetPaving)streetPaving.enabled=false;
        foreach(var tex in fellMaps)if(tex)Shader.SetGlobalTexture("_"+tex.name,tex);
        Shader.SetGlobalTexture("_RidgeLeaves",showerLeaves);
        Shader.SetGlobalTexture("_RidgePrint",ridgeArt);
        Shader.SetGlobalVector("_RidgeSun",SunAngle(StreetIndex.Shambhala)*Vector3.back);
    }
    public void RidgeImage(RenderTexture src,RenderTexture dest,Material grade){
        var t=eye.transform;
        float f=Mathf.Tan(eye.fieldOfView*Mathf.Deg2Rad*.5f);
        ridgeAir.SetVector("_BasisX",t.right*(eye.aspect*f));
        ridgeAir.SetVector("_BasisY",t.up*f);
        ridgeAir.SetVector("_BasisZ",t.forward);
        ridgeAir.SetVector("_Eye",t.position);
        var clouds=RenderTexture.GetTemporary(src.width/2,src.height/2,0,RenderTextureFormat.ARGBHalf);
        var frame=RenderTexture.GetTemporary(src.width,src.height,0,src.format);
        try{
            clouds.wrapMode=TextureWrapMode.Clamp;
            clouds.filterMode=FilterMode.Bilinear;
            Graphics.Blit(src,clouds,ridgeAir,0);
            ridgeAir.SetTexture("_Clouds",clouds);
            Graphics.Blit(src,frame,ridgeAir,1);
            Graphics.Blit(frame,dest,grade);
        }finally{
            ridgeAir.SetTexture("_Clouds",null);
            RenderTexture.ReleaseTemporary(clouds);RenderTexture.ReleaseTemporary(frame);
        }
    }
    void RidgeJourney(float t,float k,ref float x,ref float z,ref float look,ref float tilt){
        float Cue(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        float house=Cue(.39f,2.08f)-Cue(2.38f,4.53f);
        float flags=Cue(4.71f,5.91f)-Cue(6.1f,7.81f);
        float hall=Cue(7.37f,9.54f)-Cue(10.88f,13.49f);
        float close=Cue(8.67f,10.18f)-Cue(10.38f,11.81f);
        float square=Cue(13.31f,14.86f)-Cue(15.16f,16.39f);
        float bell=Cue(16.14f,18.19f)-Cue(18.52f,20.21f);
        float lookdown=Cue(18.84f,20.29f)-Cue(20.36f,22);
        z+=3.98f*Mathf.SmoothStep(0,1,k);
        x+=-.33f*house+.83f*hall-1.69f*bell;
        float toward=Mathf.Atan2(6.746f-x,23.6f-z)*Mathf.Rad2Deg;
        look=2+55*house-19*flags+(toward-2)*hall-16*square-34*bell+17*lookdown;
        tilt=-4+3*house-15*flags-3*hall-4*close-4*square-3*bell+19*lookdown-5*Cue(20,22);
        eye.fieldOfView=57+7*flags-26*close+6*square+7*lookdown-7*Cue(19.94f,22);
    }
}

public partial class SummerSound {
    AudioSource ridgeBell,hallBed;
    float bellAt=3.63f;
    readonly System.Random ridgeTiming=new System.Random(108);
    static readonly Vector3[] bronzeBells={new Vector3(3.37f,2.71f,4.72f),new Vector3(3.87f,1.69f,22.4f),new Vector3(-4.39f,.81f,36.76f)};
    void RidgeSound(bool enter){
        if(!enter){
            if(ridgeBell)ridgeBell.Stop();
            if(hallBed)hallBed.Stop();
            return;
        }
        if(!ridgeBell){
            ridgeBell=Voice(false);ridgeBell.clip=Sample("RidgeBell");
            // The hall may optionally be supplied with a local field recording.
            var recording=Resources.Load<AudioClip>(root+"RidgeHall");
            if(recording){hallBed=Voice(true);hallBed.clip=recording;}
        }
        ridgeBell.mute=Muted;
        if(hallBed){hallBed.volume=0;hallBed.mute=Muted;hallBed.Play();}
    }
    void RidgeMix(float dt){
        Vector3 p=ears.position;
        if(!ridgeBell.isPlaying&&unease<.41f){
            int slot=p.z<13?0:p.z<30?1:2;
            bellSite=bronzeBells[slot];
            if((bellAt-=dt)<=0&&(bellSite-p).sqrMagnitude<260){
                ridgeBell.pitch=.826f+.31f*(float)ridgeTiming.NextDouble();
                ridgeBell.Play();
                bellAt=8f+11f*(float)ridgeTiming.NextDouble();
            }
        }
        Vector3 d=bellSite-p;
        ridgeBell.panStereo=.84f*Vector3.Dot(ears.right,d.normalized);
        ridgeBell.volume=.115f*Air*Air/(1+.027f*d.sqrMagnitude);
        if(hallBed){
            var q=new Vector3(7,0,23.6f)-p;
            hallBed.panStereo=.61f*Vector3.Dot(ears.right,q.normalized);
            hallBed.volume=.076f*Air*Air/(1+.009f*q.sqrMagnitude);
        }
    }
    Vector3 bellSite;
}
