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
    internal float move,aim,holster,fired;
}

// One timeline for both hands, the metalwork and the sound cues.
internal static class AssemblyBeat {
    internal const float Seconds=1.72f,HandOff=.30f;
    internal const float Guide=.29f,Lock=.439f,Grasp=.657f,Draw=.677f,Stop=.763f,LetGo=.781f,Close=.824f;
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
        new LoadKey(0,9.46f,-5.59f,2.28f,-6.61f,8.62f,3.6f),
        new LoadKey(.052f,10.1f,-5.96f,3.23f,-9.27f,11.6f,-.4f),
        new LoadKey(.131f,9.15f,-1.31f,8.55f,-3.34f,23.7f,-24),
        new LoadKey(.223f,5.93f,3.96f,10.6f,5.1f,21.13f,-51.4f),
        new LoadKey(.278f,5.24f,4.12f,9.78f,3.2f,17.32f,-54.8f),
        new LoadKey(.338f,5.89f,3.54f,8.94f,1.75f,14.8f,-51.6f),
        new LoadKey(.427f,6.86f,3.01f,7.23f,-1.4f,8.2f,-49.2f),
        new LoadKey(.456f,7.62f,3.73f,7.00f,-.08f,7.16f,-50.9f),
        new LoadKey(.494f,6.82f,3.25f,7.43f,-1.45f,5.02f,-47.6f),
        new LoadKey(.568f,4.32f,.49f,8.91f,-5.1f,-9.25f,-32.5f),
        new LoadKey(.634f,1.62f,-2.05f,10.53f,-.35f,-24.97f,-16.2f),
        new LoadKey(.687f,1.23f,-2.43f,10.76f,2.5f,-26.16f,-13.8f),
        new LoadKey(.766f,4.48f,-1.14f,5.7f,4.8f,-16.84f,-9.68f),
        new LoadKey(.811f,5.15f,-1.74f,4.9f,2.06f,-13.09f,-6.8f),
        new LoadKey(.849f,5.8f,-2.5f,2.03f,-1.3f,-9.14f,-3.7f),
        new LoadKey(.948f,9.63f,-5.83f,1.52f,-7.86f,9.75f,4.8f),
        new LoadKey(1,9.46f,-5.59f,2.28f,-6.61f,8.62f,3.6f)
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
        float mix=Ease(0,.135f,u)*(1-Ease(.873f,1,u));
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
            float kick=Ease(-.004f,.052f,t)*(1-Ease(.053f,.190f,t));
            float thrust=Ease(0,.031f,t)*(1-Ease(.034f,.176f,t));
            float pressure=1-.39f*aim;
            float bias=Sin(arm.rounds*2.479f);
            float rise=pressure*(1+.085f*bias);
            float rebound=Ease(.110f,.182f,t)*(1-Ease(.185f,.304f,t));
            float travel=Ease(0,.043f,t)*(1-Ease(.058f,.117f,t));
            float lever=join?Ease(AssemblyBeat.Draw,AssemblyBeat.Stop,u)*
                (1-Ease(AssemblyBeat.LetGo,AssemblyBeat.Close,u)):0;
            pull=1-Ease(.046f,.138f,t);latch=Max(rack,turn);
            float wobble=comfort*(1-aim)*walk*(1-latch);
            float amplitude=(.57f+.43f*comfort);
            float tuck=SmoothStep(0,1,arm.holster);
            float ready=Clamp01(1-Max(loose,tuck));
            grab=Ease(.001f,.162f,ready);
            support=magazine?0:Max(aim,join?Ease(.001f,.058f,u)*(1-Ease(.91f,1,u)):0)*grab;
            float span=Clamp(eye.aspect/1.71f,.61f,1.2f);
            V natural=new V(span*(9.46f+.85f*run),-5.59f-1.59f*run,2.28f);
            natural+=new V(.54f*Sin(beat),.34f*Cos(beat*2),.38f*Sin(beat+.64f))*wobble;
            natural.y+=.119f*Sin(clock*2.33f)*(1-aim)*comfort;
            // Keep the sight plane vertical. The post, rear notch and shot ray
            // share a centre line while the model sits below the reticle.
            material.SetVector("_Pin",new Vector4(arm.guide?.95f:0,1.38f*(1-aim)+2.26f*kick,arm.sight,0));
            Q sight=Q.AngleAxis(3.16f,V.right);
            V tip=sight*SightPoint;
            V p=V.Lerp(natural,new V(BelowMark.x-tip.x,BelowMark.y-tip.y,-6.42f),aim);
            Q q=Q.Slerp(Q.Euler(-6.61f-run*7.6f+Sin(beat)*wobble*2.1f,8.62f+run*8.2f,3.6f-2.13f*wobble),sight,aim);

            if(join)LoadMotion(u,ref p,ref q);
            p=V.Lerp(p,new V(6.38f,-1.22f,6.88f),tiltGun);
            q=Q.Slerp(q,Q.Euler(8.3f,42,38),tiltGun);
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
            p+=amplitude*rise*Pt((.21f+.18f*bias)*thrust,.78f*kick-.15f*rebound,3.84f*thrust-.56f*rebound);
            q*=Q.Euler((11.61f*kick-1.9f*rebound)*rise*amplitude,(-1.49f+.67f*bias)*rise*kick,(-2.5f+.55f*bias)*kick*amplitude);
            mount=Socket(p,q);
            float back=empty?Ease(0,.04f,t):Max(travel,lever);
            skin[A.Slot+A.Frame]=mount;
            skin[A.Slot+A.Slide]=mount*Matrix4x4.Translate(V.forward*back*3.55f);
            skin[A.Slot+A.Trigger]=mount*Pivot(new V(0,-2.14f,-3.12f),Q.Euler(-16*pull,0,0));
            skin[A.Slot+A.Hammer]=mount*Pivot(new V(0,-1.01f,4.03f),Q.Euler(42*(arm.joined?1-pull:lever),0,0));
            // Find the lip slowly. Most of the insertion speed is in the
            // last third. The spring compresses and releases at the catch.
            float feed=InverseLerp(AssemblyBeat.Guide,AssemblyBeat.Lock,u);
            float entry=join?.27f*(1-Ease(.177f,.296f,u))+.73f*(1-feed*feed):0;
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
