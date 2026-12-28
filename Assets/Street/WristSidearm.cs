using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using A=StreetSidearm;

internal enum Manipulation { None,Lift,Drop,Stow,Unstow,Join,Inspect }
internal struct WeaponPose {
    internal A model;
    internal int item,rounds,sight;
    internal Manipulation action;
    internal bool joined,pass,guide;
    internal float move,aim,holster,fired,previous,stride;
    internal V drive,lag;
}

// One timeline for both hands, the metalwork and the sound cues.
internal static class AssemblyBeat {
    internal const float Seconds=2.06f,HandOff=.30f;
    internal const float Guide=.29f,Lock=.439f,Grasp=.657f,Draw=.686f,Stop=.754f,LetGo=.78f,Close=.814f;
}

internal sealed partial class WristRig {
    // A single continuously moving forearm path. Positions are in eye-space
    // centimetres. Use unwrapped angles so the elbow takes the short way
    // across the body as the other hand changes contact.
    struct LoadKey {
        public float u;
        public V p,angles;
        public LoadKey(float t,float x,float y,float z,float a,float b,float c){
            u=t;p=Pt(x,y,z);angles=Pt(a,b,c);
        }
    }
    static readonly LoadKey[] loadTrack={
        new LoadKey(0,8.54f,-6.2f,1.25f,-6.4f,7.6f,2.2f),
        new LoadKey(.057f,9.32f,-6.65f,2.31f,-8.72f,11.3f,-.92f),
        new LoadKey(.142f,9.28f,-.31f,5.86f,5.52f,33.4f,-18.6f),
        new LoadKey(.212f,7.43f,2.48f,6.47f,12.64f,43.5f,-29.6f),
        new LoadKey(.269f,7.1f,2.12f,6.02f,10.35f,42.86f,-31.93f),
        new LoadKey(.324f,7.06f,1.52f,5.81f,8.27f,41.89f,-32.41f),
        new LoadKey(.397f,6.86f,1.26f,5.15f,6.99f,40.93f,-31.87f),
        new LoadKey(.434f,6.82f,1.68f,4.58f,7.54f,40.25f,-30.32f),
        new LoadKey(.449f,7.38f,2.56f,4.36f,9.21f,40.97f,-31.1f),
        new LoadKey(.491f,7.03f,1.31f,4.38f,6.7f,38.7f,-29.5f),
        // Keep the muzzle inside the same arc. The supporting hand is
        // already on this side of the frame after seating the magazine.
        new LoadKey(.553f,6.01f,-.67f,4.0f,3.65f,35.7f,-22.8f),
        new LoadKey(.617f,4.7f,-1.97f,3.66f,8.6f,32.4f,-14.0f),
        new LoadKey(AssemblyBeat.Grasp,4.15f,-1.93f,3.81f,13.3f,31.4f,-9.7f),
        new LoadKey(.689f,4.08f,-1.76f,3.94f,14.3f,30.8f,-9.26f),
        new LoadKey(AssemblyBeat.Stop,4.68f,-1.45f,.93f,17.26f,29.1f,-6.5f),
        new LoadKey(AssemblyBeat.LetGo,4.78f,-1.64f,.64f,16.8f,29.3f,-6.4f),
        new LoadKey(.811f,4.93f,-2.26f,-.94f,13.7f,28.4f,-6.54f),
        new LoadKey(.824f,5.01f,-2.78f,-1.83f,10.9f,27.3f,-6.7f),
        new LoadKey(.849f,5.36f,-3.01f,-1.62f,10.78f,24.6f,-6.43f),
        new LoadKey(.936f,6.49f,-6.09f,-1.24f,-2.76f,5.77f,-1.82f),
        new LoadKey(.964f,6.64f,-6.51f,-1.63f,-4.1f,5.01f,-.74f),
        new LoadKey(1,6.6f,-6.23f,-1.1f,-3.1f,5.5f,-1.23f)
    };
    static void LoadMotion(float u,ref V p,ref Q q){
        int k=0,n=loadTrack.Length;
        while(k<n-2&&u>loadTrack[k+1].u)k++;
        var a=loadTrack[Max(0,k-1)];var b=loadTrack[k];var c=loadTrack[k+1];var d=loadTrack[Min(n-1,k+2)];
        float span=c.u-b.u,f=Clamp01((u-b.u)/span),r=1-f;
        float t=f*f*(3-2*f);
        float lead=k==0?0:f*r*r*span/(c.u-a.u);
        float follow=k==n-2?0:-f*f*r*span/(d.u-b.u);
        V pos=V.LerpUnclamped(b.p,c.p,t)+(c.p-a.p)*lead+(d.p-b.p)*follow;
        V angles=V.LerpUnclamped(b.angles,c.angles,t)+(c.angles-a.angles)*lead+(d.angles-b.angles)*follow;
        float mix=Ease(0,.135f,u)*(1-Ease(.937f,1,u));
        p=V.Lerp(p,pos,mix);q=Q.Slerp(q,Q.Euler(angles),mix);
    }
    WeaponPose arm;
    Matrix4x4 mount;
    int visibleParts;
    float support,pull,grab,latch;
    V gasBase,gasAxis,caseAt,caseSpeed;
    float lastFireTime=10;
    internal void Carry(WeaponPose pose){arm=pose;}
    internal void ClearCarry(){arm=default;if(visibleParts!=0){visibleParts=0;DrawPasses(split);}}
    void DrawHardware(){
        if(visibleParts==0||arm.model==null)return;
        for(int i=0;i<A.Count;i++)if(i!=A.Flash&&(visibleParts&(1<<i))!=0)
            render.DrawMesh(arm.model.parts[i],Matrix4x4.identity,material,0,0);
        if((visibleParts&(1<<A.Flash))!=0)
            render.DrawProcedural(Matrix4x4.identity,material,3,MeshTopology.Triangles,6);
        if((visibleParts&1)!=0)render.DrawProcedural(Matrix4x4.identity,material,2,MeshTopology.Triangles,3);
    }
    static readonly V SightPoint=new V(0,2.023f,-13.89f);
    static readonly V BelowMark=new V(0,-1.52f,0);
    internal bool MarkVisible=>arm.guide&&(visibleParts&1)!=0;
    internal float SightCant {
        get {
            V rearL=mount.MultiplyPoint3x4(Pt(-.535f,1.785f,3.56f));
            V rearR=mount.MultiplyPoint3x4(Pt(.535f,1.785f,3.56f));
            V post=mount.MultiplyPoint3x4(Pt(0,1.823f,-13.2f));
            return Max(Abs(rearL.y-rearR.y),Max(Abs(post.x),Abs((rearL.x+rearR.x)*.5f)));
        }
    }
    internal float SightDrift {
        get {V v=mount.MultiplyPoint3x4(SightPoint)-BelowMark;return new Vector2(v.x,v.y).magnitude;}
    }
    static Matrix4x4 Socket(V p,Q q)=>Matrix4x4.TRS(p,q,V.one);
    static Matrix4x4 Pivot(V p,Q q)=>Socket(p,q)*Matrix4x4.Translate(-p);
    void SetGrip(float beat,float comfort,bool flashes){
        int mask=0;
        grab=support=0;
        material.SetFloat("_Report",arm.joined&&arm.item==0&&flashes?(1-Ease(.004f,.076f,arm.fired)):0);
        if(arm.model!=null&&arm.item>=0&&arm.holster<.999f){
            bool passing=arm.pass&&arm.move<0;
            bool magazine=arm.item==1||passing,join=arm.action==Manipulation.Join&&!passing,empty=arm.joined&&arm.rounds==0;
            bool put=arm.action==Manipulation.Drop||arm.action==Manipulation.Stow;
            bool lifting=arm.action==Manipulation.Lift||arm.action==Manipulation.Unstow;
            float u=arm.move,t=arm.fired,aim=SmoothStep(0,1,arm.aim);
            float loose=put?Ease(.15f,.86f,u):lifting?1-Ease(0,.84f,u):0;
            if(arm.pass)loose=passing?Ease(-.171f,-.014f,u):1-Ease(.001f,.161f,u);
            float turn=join?Ease(0,.23f,u)*(1-Ease(.57f,.76f,u)):0;
            float rack=join?Ease(.53f,.697f,u)*(1-Ease(.82f,1,u)):0;
            float tiltGun=arm.action==Manipulation.Inspect?Ease(.015f,.24f,u)*(1-Ease(.59f,1,u)):0;
            // A fast slide stroke precedes the wrist lift. The elbows flex
            // after the impulse. Preserve the recovery tail on a quick pair.
            float tail=arm.previous;
            float kick=Ease(0,.056f,t)*(1-Ease(.057f,.164f,t));
            float thrust=Ease(0,.023f,t)*(1-Ease(.029f,.098f,t));
            float flex=Ease(.012f,.082f,t)*(1-Ease(.088f,.187f,t));
            float bias=Sin(arm.rounds*2.479f);
            float rise=(.91f-.29f*aim)*(1+.073f*bias);
            float Return(float s)=>Ease(.107f,.176f,s)*(1-Ease(.181f,.262f,s));
            float Catch(float s)=>Ease(.195f,.254f,s)*(1-Ease(.262f,.342f,s));
            float rebound=Return(t)+Return(tail),settle=Catch(t)+Catch(tail);
            float travel=Ease(0,.031f,t)*(1-Ease(.04f,.098f,t));
            float lever=join?Ease(AssemblyBeat.Draw,AssemblyBeat.Stop,u)*
                (1-Ease(AssemblyBeat.LetGo,AssemblyBeat.Close,u)):0;
            pull=1-Ease(.046f,.138f,t);latch=Max(rack,turn);
            float wobble=comfort*(1-aim)*walk*(1-latch);
            float amplitude=(.57f+.43f*comfort);
            float tuck=SmoothStep(0,1,arm.holster);
            float ready=Clamp01(1-Max(loose,tuck));
            grab=Ease(.001f,.162f,ready);
            // The free hand meets the grip at low ready. It only lets go to
            // handle the watch, put the item away, or look into the open slide.
            float brace=arm.joined?1-Ease(.0f,.19f,arm.holster):0;
            if(arm.action==Manipulation.Inspect)brace=1-Ease(0,.18f,u)*(1-Ease(.675f,.958f,u));
            if(put||lifting)brace*=Ease(.43f,.96f,ready);
            support=magazine?0:(join?Ease(.001f,.058f,u):Max(aim,brace))*grab;
            float span=Clamp(eye.aspect/1.71f,.61f,1.2f);
            float sprint=run*(1-aim)*(1-latch)*(.43f+.57f*comfort);
            V natural=arm.joined?Pt(span*6.6f,-6.23f,-1.1f):Pt(span*8.54f,-6.2f,1.25f);
            // Load alternates across the feet. A short dip follows the sound
            // of contact, then a longer return. Heavy arms trail sidesteps.
            float phase=arm.stride,side=Cos(phase-.82f),trail=Sin(phase-.82f);
            float foot=.5f+.5f*Cos(phase*2-.83f);
            float dip=foot*foot-.375f;
            float swing=wobble*(1+.32f*run)*(1-.32f*flex);
            float brake=arm.lag.z,bank=arm.lag.x,strafe=arm.drive.x;
            float inertia=comfort*(1-aim)*(1-latch);
            natural+=Pt(.95f,-1.48f,2.09f)*sprint;
            natural+=Pt(.51f*side+.074f*dip,-.54f*dip+.076f*trail,.24f*trail+.27f*dip)*swing;
            natural+=Pt(-1.33f*bank-.25f*strafe,-.66f*brake-.2f*Abs(bank),1.54f*brake)*inertia;
            natural+=Pt(.046f*Cos(clock*1.18f),.103f*Sin(clock*2.33f),.069f*Cos(clock*2.33f))*(1-aim)*comfort;
            // Keep the sight plane vertical. The post, rear notch and shot ray
            // share a centre line while the model sits below the reticle.
            material.SetVector("_Pin",new Vector4(arm.guide?.95f:0,1.38f*(1-aim)+2.26f*kick,arm.sight,0));
            Q sight=Q.AngleAxis(3.16f,V.right);
            V tip=sight*SightPoint;
            V p=V.Lerp(natural,new V(BelowMark.x-tip.x,BelowMark.y-tip.y,-6.42f),aim);
            V low=arm.joined?Pt(-3.1f,5.5f,-1.23f):Pt(-6.4f,7.6f,2.2f);
            low+=Pt(-4.27f,5.41f,6.13f)*sprint+
                Pt(-.86f*dip+.27f*trail,.74f*side-.21f*trail,-1.1f*trail-.23f*dip)*swing+
                Pt(-2.64f*brake,1.63f*bank+.35f*strafe,2.24f*bank+.78f*strafe)*inertia;
            float bridge=Sin(PI*aim);
            p+=Pt(.52f,-.46f,-.52f)*bridge;
            Q q=Q.Slerp(Q.Euler(low),sight,aim)*Q.Euler(-1.04f*bridge,.63f*bridge,-1.48f*bridge);

            if(join)LoadMotion(u,ref p,ref q);
            float glance=arm.action==Manipulation.Inspect?Ease(.24f,.43f,u)*(1-Ease(.55f,.79f,u)):0;
            p=V.Lerp(p,Pt(7.67f,-2.86f,4.54f),tiltGun)+Pt(-1.11f,.81f,1.03f)*glance;
            q=Q.Slerp(q,Q.Euler(6.3f,33.4f,23.5f),tiltGun)*Q.Euler(-3.6f*glance,5.4f*glance,13.13f*glance);
            if(magazine){
                p=Pt(8.74f*span,-3.18f,-6.23f)+Pt(.42f*Sin(beat),.33f*Cos(beat*2),.44f*Cos(beat))*wobble;
                p.y+=.13f*Sin(clock*2.09f)*comfort;
                q=Q.Euler(30.25f+2.43f*wobble*Cos(beat),29.6f,25.7f+2.24f*wobble*Sin(beat));
            }
            if(passing){
                float give=Ease(-.175f,-.012f,u);
                p+=Pt(-7.2f*give,1.16f*Sin(PI*give),1.8f*give);
                q*=Q.Euler(-6*give,-12*give,-18*give);
            }
            p+=new V(-2*loose+4*tuck,-23*(1-ready),-9*loose+3*tuck);
            q*=Q.Euler(-27*loose-22*tuck,8*loose,11*tuck);
            V recoil=Pt((.11f+.13f*bias)*thrust+.22f*flex,.74f*kick+.47f*flex-.23f*rebound+.046f*settle,
                2.32f*thrust+1.68f*flex-.38f*rebound+.12f*settle);
            p+=amplitude*rise*recoil;
            q*=Q.Euler((11.37f*kick+1.64f*flex-1.66f*rebound+.31f*settle)*rise*amplitude,
                ((-1.03f+.71f*bias)*kick-.43f*flex+.37f*rebound)*rise*amplitude,
                (-1.83f*flex+(.57f*bias-.68f)*kick+.49f*rebound)*amplitude*rise);
            mount=Socket(p,q);
            float back=empty?Ease(0,.04f,t):Max(travel,lever);
            skin[A.Slot+A.Frame]=mount;
            skin[A.Slot+A.Slide]=mount*Matrix4x4.Translate(V.forward*back*3.55f);
            skin[A.Slot+A.Trigger]=mount*Pivot(new V(0,-2.14f,-3.12f),Q.Euler(-16*pull,0,0));
            skin[A.Slot+A.Hammer]=mount*Pivot(new V(0,-1.01f,4.03f),Q.Euler(42*(arm.joined?1-pull:lever),0,0));
            // Find the lip slowly. Most of the insertion speed is in the
            // last third. The spring compresses and releases at the catch.
            float feed=Ease(AssemblyBeat.Guide,AssemblyBeat.Lock,u);
            float entry=join?.27f*(1-Ease(.177f,.296f,u))+.73f*(1-feed*Lerp(.37f,1,feed)):0;
            float press=join?Ease(.427f,.446f,u)*(1-Ease(.446f,.482f,u)):0;
            float align=join?1-Ease(.119f,.289f,u):0;
            V mp=magazine?V.zero:A.Well+A.Cant*new V(-1.68f*align,-14.8f*entry-7.3f*align+.071f*press,3.31f*align);
            Q mq=magazine?Q.identity:A.Cant*Q.Euler(-7.3f*align,4.3f*align,align*13.41f);
            skin[A.Slot+A.Mag]=skin[A.Slot+A.Round]=mount*Socket(mp,mq);
            // The pressure plume remains at the point of discharge as
            // the muzzle climbs. Cases separate from the recoiling slide.
            V mouth=p+q*Pt(0,.23f,-15.16f);
            if(t<.001f||t<lastFireTime){
                gasBase=mouth;
                gasAxis=q*V.back;
            }
            if(t<.038f||lastFireTime<.038f){
                caseAt=p+q*Pt(.98f,1.11f,-3.12f);
                caseSpeed=q*Pt(129+19*bias,100+24*Cos(arm.rounds*5.22f),56+15*bias);
            }
            lastFireTime=t;
            material.SetVector("_JetStart",V.Lerp(mouth,gasBase,Ease(.006f,.057f,t)));
            material.SetVector("_JetAxis",gasAxis);
            material.SetVector("_Burn",new Vector4(t,arm.rounds*25.21f+7.49f,flashes?1:.11f,aim));
            float e=Max(0,t-.037f);
            skin[A.Slot+A.Case]=Socket(caseAt+caseSpeed*e+V.down*(491*e*e),Q.Euler(1260*e,655*e+bias*31,784*e));
            mask=magazine?0:((1<<A.Frame)|(1<<A.Slide)|(1<<A.Hammer)|(1<<A.Trigger));
            if((magazine||arm.joined)&&(!join||u>.061f)){
                mask|=1<<A.Mag;
                if(arm.rounds>0&&(magazine||join&&u<AssemblyBeat.Lock))mask|=1<<A.Round;
            }
            if(arm.joined&&!magazine&&t<.418f&&tuck<.1f)mask|=1<<A.Flash;
            if(arm.joined&&t>=.037f&&t<.32f)mask|=1<<A.Case;
            if(ready<.174f)mask=0;
            indexReach=Max(aim,1-Ease(.14f,.42f,t));
            SolveContacts(p,q,mp,mq,back,magazine,join,u,aim);
        }
        SetSurfaces(mask);
        if(mask!=visibleParts){visibleParts=mask;DrawPasses(split);}
    }
}
