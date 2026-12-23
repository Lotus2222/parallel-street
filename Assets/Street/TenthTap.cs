using UnityEngine;

// Unlisted is outside the range [1, Worlds]. Neither selection nor preview
// generation enumerates it. The only gameplay entrance is the tenth tap.
public partial class Walk
{
    const int Unlisted=-1;
    const double tapInterval=.5;
    public GameObject undertow;
    int taps,returnTo=1;
    double lastTap;
    bool falling,passedCut;
    float noon,dropTime,initialHeight,initialLens;
    const float cut=.32f, landing=1.18f, finish=1.47f;
    RenderTexture tape;

    void ResetTaps(){taps=0;lastTap=0;}
    void OnApplicationFocus(bool focus){if(!focus)ResetTravel();}
    void DirectTravel(int id){ResetTravel();Switch(id);}
    bool TabTravelLocked=>falling||World==Unlisted;
    void TapTab(double now){
        if(settingsOpen||!terrace||falling)return;
        if(!undertow){Switch(World%Worlds+1);return;}
        if(now-lastTap>tapInterval||now<lastTap)taps=0;
        lastTap=now;
        bool inside=World==Unlisted;
        if(++taps<10){
            if(!inside)Switch(World%Worlds+1);
            return;
        }
        ResetTravel();
        // Repeating the gesture can lead only deeper into the same street.
        // Keep a valid menu selection from before the first descent.
        if(!inside)returnTo=World;
        hintEnd=0;
        RecordDoor(inside);
        falling=true;passedCut=false;dropTime=0;
        initialLens=eye.fieldOfView;
        initialHeight=eye.transform.localPosition.y;
        sound.Fall();
    }
    void EnterStreet(){
        if(passedCut)return;
        passedCut=true;
        noon=0;Shader.SetGlobalFloat("_Noon",0);
        Switch(Unlisted);
        var p=transform.position;
        // Keep the player's horizontal coordinates, even when the tenth tap
        // was in midair. The camera drop ends on the shared collision slope.
        p.y=-.072f*p.z+.03f;
        body.enabled=false;transform.position=p;body.enabled=true;
        body.Move(Vector3.down*.11f);
        velocity=Vector3.zero;gravity=step=pace=0;jumping=false;
    }
    void TickFall(float dt){
        if(!falling)return;
        dropTime+=Mathf.Max(dt,0);
        if(dropTime>=finish){FinishFall();return;}
        float t=dropTime;
        float ramp=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.06f,cut-.03f,t))
                   -Mathf.SmoothStep(0,1,Mathf.InverseLerp(cut+.035f,.644f,t));
        Shader.SetGlobalFloat("_FallMask",ramp);
        float y,tilt,lens;
        if(t<cut){
            float a=t/cut;a*=a;
            y=initialHeight-1.36f*a;tilt=16*a;lens=12*a;
        }else{
            EnterStreet();
            float a=Mathf.Min(1,(t-cut)/(landing-cut));
            float settle=Mathf.InverseLerp(landing,finish,t);
            y=height+5.07f*(1-a*a)-.15f*Mathf.Sin(Mathf.PI*settle);
            tilt=16*(1-a*a)+2.7f*Mathf.Sin(Mathf.PI*settle);
            lens=12*(1-a);
        }
        // The awnings and the hanging lamps each have their own height.
        // Glide into the free space between them until below the first storey.
        Vector3 offset=Vector3.zero;
        if(t>=cut){
            float x=transform.position.x;
            float sign=x>0?1:-1;
            offset.x=(sign*Mathf.Clamp(Mathf.Abs(x),.65f,1.78f)-x)*Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.04f,3.34f,y));
        }
        eye.transform.localPosition=Vector3.up*y+offset;
        eye.transform.localRotation=Quaternion.Euler(Mathf.Min(82,pitch+tilt),yaw,0);
        eye.fieldOfView=initialLens+lens;
    }
    void FinishFall(){
        EnterStreet();
        Shader.SetGlobalFloat("_FallMask",0);
        falling=false;
        eye.transform.localPosition=Vector3.up*height;
        eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
        eye.fieldOfView=initialLens;
        sound.Land();
    }

    // Photograph the bicycle on first entry, then photograph the CRT itself.
    // The extra target avoids sampling a texture while rendering into it.
    void RecordDoor(bool inside){
        if(!tape){
            tape=new RenderTexture(576,432,24,RenderTextureFormat.ARGB32);
            tape.name="The last house";tape.wrapMode=TextureWrapMode.Clamp;
            tape.Create();
        }
        var image=inside?RenderTexture.GetTemporary(tape.width,tape.height,24,RenderTextureFormat.ARGB32):tape;
        Vector3 p=eye.transform.localPosition;
        Quaternion r=eye.transform.localRotation;
        var target=eye.targetTexture;
        var active=RenderTexture.active;
        int fw=frameWidth,fh=frameHeight;
        float lens=eye.fieldOfView;
        try{
            eye.targetTexture=image;
            if(inside){
                eye.transform.position=new Vector3(-1.135f,1.082f,2.041f);
                eye.transform.LookAt(new Vector3(-2.78f,1.001f,3));
                eye.fieldOfView=40.5f;
                eye.Render();
                eye.targetTexture=target;
                // Compensate the CRT's bright blue phosphor on every generation.
                RenderTexture.active=tape;
                GL.PushMatrix();
                try{
                    GL.LoadPixelMatrix(0,tape.width,tape.height,0);
                    Print(new Rect(0,0,tape.width,tape.height),image,new Color(.819f,.729f,.679f,1));
                }finally{GL.PopMatrix();}
                return;
            }
            eye.transform.position=new Vector3(-.64f,1.12f,3.73f);
            eye.transform.LookAt(new Vector3(2.6f,.705f,4.764f));
            eye.fieldOfView=43;
            eye.Render();
            RenderTexture.active=tape;
            frameWidth=tape.width;frameHeight=tape.height;
            LoadType();
            GL.PushMatrix();
            try{
                GL.LoadPixelMatrix(0,frameWidth,frameHeight,0);
                Label(new Rect(0,563,1080,94),"你已经上楼了。",81,Color.black,TextAnchor.MiddleCenter,true);
                Label(new Rect(-5,558,1080,94),"你已经上楼了。",81,new Color(1,.98f,.77f),TextAnchor.MiddleCenter,true);
            }finally{GL.PopMatrix();}
        }finally{
            eye.transform.localPosition=p;eye.transform.localRotation=r;
            eye.targetTexture=target;eye.fieldOfView=lens;
            RenderTexture.active=active;frameWidth=fw;frameHeight=fh;
            if(inside)RenderTexture.ReleaseTemporary(image);
            Shader.SetGlobalTexture("_LastDoor",tape);
        }
    }
    void ReleaseTape(){
        Shader.SetGlobalFloat("_FallMask",0);
        if(tape){Shader.SetGlobalTexture("_LastDoor",Texture2D.blackTexture);tape.Release();Destroy(tape);}
    }
}
