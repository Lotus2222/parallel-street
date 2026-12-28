using UnityEngine;

public partial class Walk {
    [HideInInspector] public Material showerSkin,showerAir;
    [HideInInspector] public Texture2D showerLeaves,showerDepth;
    [HideInInspector] public Matrix4x4 showerProject;
    public bool InSunshower=>World==StreetIndex.Sunshower;
    public void LightSunshower(){
        // Retain the grade and limit colliders and the shared bicycle. The
        // dressed stone path has its own receiver and uses the same physics.
        if(streetPaving)streetPaving.enabled=false;
        foreach(var t in fellMaps)if(t)Shader.SetGlobalTexture("_"+t.name,t);
        Shader.SetGlobalTexture("_ShowerLeaves",showerLeaves);
        Shader.SetGlobalTexture("_ShowerDepth",showerDepth);
        Shader.SetGlobalMatrix("_ShowerProject",showerProject);
        Shader.SetGlobalVector("_ShowerSun",SunAngle(StreetIndex.Sunshower)*Vector3.back);
    }
    public void ShowerImage(RenderTexture src,RenderTexture dest,Material grade){
        float slope=Mathf.Tan(eye.fieldOfView*.5f*Mathf.Deg2Rad);
        var t=eye.transform;
        showerAir.SetVector("_SSRight",t.right*(slope*eye.aspect));
        showerAir.SetVector("_SSUp",t.up*slope);
        showerAir.SetVector("_SSAhead",t.forward);
        showerAir.SetVector("_SSEye",t.position);
        var fog=RenderTexture.GetTemporary(src.width/2,src.height/2,0,RenderTextureFormat.ARGBHalf);
        var scene=RenderTexture.GetTemporary(src.width,src.height,0,src.format);
        fog.filterMode=FilterMode.Bilinear;fog.wrapMode=TextureWrapMode.Clamp;
        try{
            Graphics.Blit(src,fog,showerAir,0);
            showerAir.SetTexture("_AirVolume",fog);
            Graphics.Blit(src,scene,showerAir,1);
            Graphics.Blit(scene,dest,grade);
        }finally{
            showerAir.SetTexture("_AirVolume",null);
            RenderTexture.ReleaseTemporary(scene);RenderTexture.ReleaseTemporary(fog);
        }
    }
}

public partial class SummerSound {
    AudioSource runoff,furin;
    float nextChime=4.2f;
    readonly System.Random chimes=new System.Random(429);
    static readonly Vector3[] eaves={
        new Vector3(3.09f,2.17f,5.04f),new Vector3(-4.1f,.81f,22.28f),new Vector3(4.39f,.68f,23.82f)
    };
    void ShowerSound(bool enter){
        if(!enter){
            if(runoff){runoff.Stop();furin.Stop();}
            return;
        }
        if(!runoff){
            runoff=Voice(true);runoff.clip=Sample("SunRunoff");
            furin=Voice(false);furin.clip=Sample("SunFurin");
        }
        runoff.mute=furin.mute=Muted;
        runoff.volume=0;runoff.Play();
    }
    void ShowerMix(float dt){
        Vector3 p=ears.position;
        float side=p.x<0?-1:1;
        float reach=Mathf.Clamp01(Mathf.Abs(p.x)*.438f);
        float flow=Mathf.SmoothStep(0,1,Mathf.Clamp01((p.z-31)/20));
        float gain=Air*Air;
        runoff.volume=Mathf.MoveTowards(runoff.volume,(.024f+.052f*reach+.062f*flow)*gain,dt*.25f);
        runoff.panStereo=Mathf.Lerp(runoff.panStereo,.62f*reach*side*ears.right.x+flow*.29f*ears.right.z,dt*6);
        int at=p.z<13?0:p.x<0?1:2;
        Vector3 toBell=eaves[at]-p;
        if((nextChime-=dt)<=0&&toBell.sqrMagnitude<240){
            nextChime=12f+18f*(float)chimes.NextDouble();
            furin.pitch=.84f+.233f*(float)chimes.NextDouble();
            furin.Play();
        }
        furin.volume=.083f*gain/(1+.031f*toBell.sqrMagnitude);
        furin.panStereo=.82f*Vector3.Dot(ears.right,toBell.normalized);
    }
}
