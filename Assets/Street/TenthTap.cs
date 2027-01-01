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
    const float cut=.34f, landing=1.31f, finish=1.56f;
    RenderTexture tape;

    void ResetTaps(){taps=0;lastTap=0;}
    void OnApplicationFocus(bool focus){if(!focus){mouseDown=-1;SaveLens();ResetTravel();ClearView();PauseSigns();if(sound)sound.StopPursuit();}}
    void DirectTravel(int id){ResetTravel();Switch(id);wrist?.Reset(World);}
    bool TabTravelLocked=>falling||World==Unlisted;
    void TapTab(double now,int requested=0){
        if(settingsOpen||!terrace||falling)return;
        int next=requested>=1&&requested<=Worlds?requested:StreetIndex.Step(World);
        if(!undertow){Switch(next);return;}
        if(now-lastTap>tapInterval||now<lastTap)taps=0;
        lastTap=now;
        bool inside=World==Unlisted;
        if(++taps<10){
            if(!inside)Switch(next);
            return;
        }
        ClearPassage();ResetTaps();ClearBlink();
        keys.Clear();planned=preview=0;wristRaised=false;
        dialAt=liftAt=double.PositiveInfinity;
        wrist?.Show(false); // Do not record the hands into the hidden CRT.
        // Repeating the gesture can lead only deeper into the same street.
        // Keep a valid menu selection from before the first descent.
        if(!inside)returnTo=World;
        VeilTravel(Unlisted);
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
        body.enabled=false;ResetStance();transform.position=p;body.enabled=true;
        body.Move(Vector3.down*.11f);
        velocity=Vector3.zero;gravity=step=pace=0;jumping=false;
    }
    void TickFall(float dt){
        if(!falling)return;
        dropTime+=Mathf.Max(dt,0);
        if(dropTime>=finish){FinishFall();return;}
        float t=dropTime;
        float ramp=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.217f,cut-.012f,t))
                   -Mathf.SmoothStep(0,1,Mathf.InverseLerp(cut+.017f,.488f,t));
        Shader.SetGlobalFloat("_FallMask",ramp);
        float y,tilt,lens;
        float movement=ForcedMotion;
        if(t<cut){
            float a=t/cut;a*=a;
            y=initialHeight-1.4f*a;tilt=21*a;lens=7*a;
        }else{
            EnterStreet();
            float a=Mathf.Min(1,(t-cut)/(landing-cut));
            float settle=Mathf.InverseLerp(landing,finish,t);
            // Moving through the doorway is part of travel even in the stable profile.
            // Only additional camera motion (roll, lens, rebound) is optional.
            float descent=Mathf.Lerp(Mathf.SmoothStep(0,1,a),a*(.38f+.62f*a),movement);
            y=height+Mathf.Lerp(5.65f,7.55f,movement)*(1-descent)-.127f*movement*Mathf.Sin(Mathf.PI*settle);
            tilt=21*(1-Mathf.SmoothStep(0,1,a))+2.7f*Mathf.Sin(Mathf.PI*settle);
            lens=7*(1-a);
        }
        // The awnings and the hanging lamps each have their own height.
        // Glide into the free space between them until below the first storey.
        Vector3 offset=Vector3.zero;
        if(t>=cut){
            float x=transform.position.x;
            float sign=x>0?1:-1;
            offset.x=(sign*Mathf.Clamp(Mathf.Abs(x),.65f,1.78f)-x)*Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.04f,3.34f,y));
        }
        eye.transform.localPosition=Vector3.up*y+offset*movement;
        eye.transform.localRotation=Quaternion.Euler(Mathf.Min(82,pitch+tilt*movement),yaw,0);
        eye.fieldOfView=initialLens+lens*movement;
    }
    void FinishFall(){
        EnterStreet();
        Shader.SetGlobalFloat("_FallMask",0);
        falling=false;
        eye.transform.localPosition=Vector3.up*height;
        eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
        eye.fieldOfView=initialLens;
        sound.Land();
        wrist?.Wake(Time.unscaledTimeAsDouble);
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
