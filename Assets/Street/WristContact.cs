using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using A=StreetSidearm;

internal sealed partial class WristRig {
    readonly Pose[] contactPose=new Pose[46];
    float indexReach;
    V expectedKnuckle;
    internal float modelContact=>V.Distance(world[right+7].MultiplyPoint3x4(V.zero),expectedKnuckle);
    // The back strap, magazine walls and movable slide have separate
    // coordinate systems. Contact goals are measured in centimetres.
    struct GripPath {
        public V b,c,d;
        public GripPath(V q,V r,V s){b=q;c=r;d=s;}
        public GripPath Toward(GripPath other,float t)=>new GripPath(
            V.Lerp(b,other.b,t),V.Lerp(c,other.c,t),V.Lerp(d,other.d,t));
    }
    static V Pt(float x,float y,float z)=>new V(x,y,z);
    static V GloveAxes(V a)=>new V(-a.z,-a.y,a.x);
    // Positional constraints on three joints per digit. Keep the orientation
    // of the glove seams along the phalanges as the contact chain curls.
    void Digit(int first,GripPath path,V heel,Q palm){
        V Bind(int k)=>-nodes[k].bind.GetColumn(3);
        V P=Bind(first),U=Bind(first+1),T=Bind(first+2);
        V tip=first%27==4?Pt(17.59f,-4.01f,-.49f):
              first%27==7?Pt(18.41f,-.88f,-1.43f):
              first%27==10?Pt(16.91f,1.89f,-1.7f):
              first%27==13?Pt(14.75f,4.11f,-1.72f):Pt(10.63f,-7.39f,-1.02f);
        // Keep each root at the original skin bind. The only animated
        // channels below the palm are rotations, including during a release.
        int digit=(first%27-4)/3;
        V b=U-P,c=T-U,d=tip-T;
        V Goal(V target)=>Q.Inverse(palm)*GloveAxes(target-heel);
        V firstDir=Goal(path.b)-P;
        V secondDir=Goal(path.c)-Goal(path.b);
        V thirdDir=Goal(path.d)-Goal(path.c);
        Q q1,q2,q3;
        if(digit==4){
            // A saddle at the thumb base, then a pair of coupled hinges.
            // Project the last two targets into one opposition plane.
            q1=Q.RotateTowards(Q.identity,Q.FromToRotation(b,firstDir),72);
            V axis=V.Cross(q1*b,thirdDir);
            if(axis.sqrMagnitude<.001f)axis=q1*V.up;
            axis.Normalize();
            float a=Clamp(V.SignedAngle(q1*c,secondDir,axis),-8,56);
            q2=Q.Inverse(q1)*Q.AngleAxis(a,axis)*q1;
            Q next=q1*q2;
            float e=Clamp(V.SignedAngle(next*d,thirdDir,axis),-9,Min(49,24+.79f*Max(a,0)));
            q3=Q.Inverse(next)*Q.AngleAxis(e,axis)*next;
        }else{
            // MCP flexion is across the palm. PIP/DIP rotate around
            // the same local pin. Neither can turn sideways or reverse.
            float Curl(V f)=>Atan2(-f.z,f.x)*Rad2Deg;
            float flex=Clamp(DeltaAngle(Curl(b),Curl(firstDir)),-9,89);
            float fan=Clamp(Asin(Clamp(firstDir.normalized.y,-1,1))*Rad2Deg-
                            Asin(Clamp(b.normalized.y,-1,1))*Rad2Deg,-11,11);
            q1=Q.AngleAxis(flex,V.up)*Q.AngleAxis(fan,V.forward);
            float hinge=Clamp(DeltaAngle(Curl(c),Curl(Q.Inverse(q1)*secondDir)),0,95);
            q2=Q.AngleAxis(hinge,V.up);
            float joint=Clamp(DeltaAngle(Curl(d),Curl(Q.Inverse(q1*q2)*thirdDir)),0,Min(64,.79f*hinge+13));
            q3=Q.AngleAxis(joint,V.up);
        }
        // Relax the fingers sequentially only during the free swing.
        // The tips open first. The knuckles keep a residual bend and
        // the thumb stays opposed until the magazine is clear.
        if(first<right&&arm.action==Manipulation.Join){
            float u=arm.move,lag=(digit==4?1.25f:digit)*.0065f;
            float Release(float delay){
                float a=Ease(.471f+lag+delay,.538f+lag+delay,u)*(1-Ease(.544f+lag,.628f+lag,u));
                float b=Ease(.777f+lag+delay,.832f+lag+delay,u);
                return Max(a,b);
            }
            if(digit==4){
                q1=Q.Slerp(q1,Q.identity,.24f*Release(.006f));
                q2=Q.Slerp(q2,Q.identity,.49f*Release(0));
                q3=Q.Slerp(q3,Q.identity,.63f*Release(0));
            }else{
                q1=Q.Slerp(q1,Q.AngleAxis(21+digit*4,V.up),.61f*Release(.012f));
                q2=Q.Slerp(q2,Q.AngleAxis(28+digit*4,V.up),.75f*Release(.006f));
                q3=Q.Slerp(q3,Q.AngleAxis(12+digit*2,V.up),.82f*Release(0));
            }
        }
        contactPose[first]=new Pose{pos=P-Bind(nodes[first].parent),rot=q1};
        contactPose[first+1]=new Pose{pos=b,rot=q2};
        contactPose[first+2]=new Pose{pos=c,rot=q3};
    }
    // The heel of the hand cups the rear of the grip. The index stays on the
    // outer frame at rest. It clears the bow before moving onto the trigger.
    GripPath Strong(int j,float aim){
        switch(j){
            case 0:
                var along=new GripPath(Pt(2.88f,4.13f,-5.39f),
                    Pt(2.76f,4.48f,-7.81f),Pt(2.54f,4.59f,-10.21f));
                var curl=new GripPath(Pt(2.3f,2.75f,-6.42f),
                    Pt(.36f,2.97f,-6.69f+pull*.37f),Pt(-1.04f,3.11f,-4.82f+pull*.41f));
                var stop=along.Toward(curl,aim);
                float arc=Sin(PI*aim);
                stop.b+=Pt(.93f,-.62f,0)*arc;
                stop.c+=Pt(2.02f,-1.39f,-.11f)*arc;stop.d+=Pt(2.52f,-1.79f,.06f)*arc;
                return stop;
            case 1:return new GripPath(Pt(.38f,.17f,-4.13f),Pt(-2.05f,.21f,-3.08f),Pt(-2.69f,.25f,-.54f));
            case 2:return new GripPath(Pt(.39f,-1.58f,-4.32f),Pt(-2.01f,-1.59f,-3.6f),Pt(-3.06f,-1.47f,-1.4f));
            case 3:return new GripPath(Pt(.78f,-2.83f,-4.27f),Pt(-1.13f,-2.91f,-4.03f),Pt(-2.68f,-2.75f,-2.68f));
            default:return new GripPath(Pt(-1.13f,2.78f,3.99f),Pt(-3.11f,2.42f,2.34f),Pt(-3.15f,1.69f,-.15f));
        }
    }
    // Support wraps the knuckles of the other glove, with a forward thumb.
    static GripPath Support(int j){
        if(j==4)return new GripPath(Pt(4.57f,1.81f,-2.54f),Pt(3.49f,2.44f,-4.57f),Pt(2.38f,2.76f,-6.99f));
        float y=.94f-1.90f*j,sz=j==3?.69f:j==2?.91f:1;
        return new GripPath(Pt(1.33f+.47f*j,y+.18f,-4.18f-1.71f*sz),
            Pt(1.33f+.47f*j-2.52f*sz,y+.36f,-4.09f-1.73f*sz),Pt(1.33f+.47f*j-4.39f*sz,y+.43f,-3.95f));
    }
    static GripPath ClampPart(int j,bool top){
        if(top&&j==4)return new GripPath(Pt(-.42f,2.67f,4.38f),
            Pt(-.49f,.25f,3.91f),Pt(-.06f,-2.04f,3.81f));
        const float half=1.18f;
        if(j==4)return new GripPath(Pt(-.35f,3.52f,3.71f),Pt(-2.11f,3.33f,2.13f),Pt(-1.99f,2.94f,-.46f));
        float y=2.27f-j*1.96f;
        if(top){
            // Overhand grip. Curl around the far cheek of the slide and
            // keep the fingertips outside the lower receiver.
            return new GripPath(Pt(.56f,y+.13f,-3.44f),
                Pt(-1.89f,y+.2f,-3.48f),Pt(-3.94f,y+.25f,-2.93f));
        }
        if(j==3)return new GripPath(Pt(.05f,-3.37f,-3.49f),
            Pt(-1.72f,-3.27f,-2.80f),Pt(-2.43f,-3.18f,-.81f));
        if(j==0)return new GripPath(Pt(-.02f,y+.11f,-4.03f),
            Pt(-2.11f,y+.17f,-2.75f),Pt(-2.27f,y+.18f,-.13f));
        return new GripPath(Pt(-.36f,y+.13f,-3.68f),Pt(-half-1.46f,y+.21f,-2.13f),Pt(-half-1.48f,y+.13f,.12f));
    }
    // Solve the sleeve line from a moving shoulder and an elbow pole.
    // The forearm is 31 cm to the cuff. The upper arm stays off camera,
    // but its swing determines the approach, push, draw and recovery.
    V ArmDirection(bool main,V anchor,Q neutral){
        float side=main?1:-1;
        float u=arm.move;
        float up=arm.action==Manipulation.Join&&u>0?1:0;
        float gather=up*Ease(0,.24f,u)*(1-Ease(.47f,.68f,u));
        float reach=up*Ease(.45f,.657f,u)*(1-Ease(.81f,.984f,u));
        float retract=up*Ease(.661f,.769f,u)*(1-Ease(.792f,.966f,u));
        float seat=up*Ease(.294f,.446f,u)*(1-Ease(.468f,.567f,u));
        float spring=Ease(0,.052f,arm.fired)*(1-Ease(.055f,.264f,arm.fired));
        float advance=SmoothStep(0,1,arm.aim);
        V shoulder=Pt(side*(18.8f-2.8f*advance),-19.2f+3.7f*advance,53.8f-4.3f*advance);
        V pole=Pt(side*((main?.34f:.52f)-.14f*advance),-1,-.18f);
        if(main){
            shoulder+=Pt(1.5f*gather-4.3f*reach,1.3f*gather+1.8f*reach,3.4f*gather-3.15f*reach+1.2f*spring);
            pole+=Pt(.63f*gather-.27f*reach,.12f*seat-.24f*reach,.1f*spring);
        }else{
            shoulder+=Pt(2.31f*gather+5.24f*reach,1.1f*seat+4.32f*reach,1.9f*gather-3.46f*reach+3.3f*retract);
            pole+=Pt(-.46f*gather-.62f*reach,.26f*seat+.48f*reach,.31f*retract);
        }
        V toBody=shoulder-anchor;
        float span=Clamp(toBody.magnitude,14,63.92f);
        const float fore=31,upper=33;
        float along=(fore*fore+span*span-upper*upper)/(2*span);
        V line=toBody.normalized;
        V bend=V.ProjectOnPlane(pole,line).normalized;
        V lower=(along*line+Sqrt(Max(0,fore*fore-along*along))*bend).normalized;
        // The shoulder follows when the arm is reaching across the body.
        // Do not let a fixed elbow force a right-angle bend at the wrist.
        float limit=main?35+5*gather:36+6*reach;
        return V.RotateTowards(neutral*V.left,lower,limit*Deg2Rad,0);
    }
    // The thumb closes diagonally over the first two fingers. Each
    // metacarpal has a different height and the short fingers curl sooner.
    static GripPath HandCarry(int j){
        switch(j){
            case 0:return new GripPath(Pt(-.59f,2.18f,-3.63f),
                Pt(-2.36f,1.96f,-2.07f),Pt(-2.52f,1.76f,.54f));
            case 1:return new GripPath(Pt(-.58f,.17f,-3.63f),
                Pt(-2.30f,.05f,-1.72f),Pt(-2.34f,-.08f,.93f));
            case 2:return new GripPath(Pt(-.27f,-1.86f,-3.53f),
                Pt(-2.17f,-1.97f,-1.91f),Pt(-2.31f,-2.05f,.42f));
            case 3:return new GripPath(Pt(.34f,-3.82f,-3.28f),
                Pt(-1.55f,-3.86f,-2.81f),Pt(-2.47f,-3.92f,-1.07f));
            default:return new GripPath(Pt(-.56f,3.29f,3.48f),
                Pt(-2.32f,2.79f,1.86f),Pt(-2.61f,2.14f,-.65f));
        }
    }
    void SolveHand(bool rightHand,V center,Q axis,V heel,float curve,float pinch,float top,float touch){
        int root=rightHand?right:0;
        V anchor=center+axis*Pt(rightHand?heel.x:-heel.x,heel.y,heel.z);
        Q basis=axis*(rightHand?Q.Euler(0,90,0):Q.Euler(180,90,0));
        Q cup=Q.AngleAxis(-curve,V.up);
        Q neutral=basis*cup;
        V towardElbow=ArmDirection(rightHand,anchor,neutral);
        Q shaft=Q.FromToRotation(neutral*V.left,towardElbow)*neutral;
        Q offset=Q.Inverse(shaft)*basis;
        if(rightHand)offset=new Q(-offset.x,offset.y,-offset.z,offset.w);
        contactPose[root]=new Pose{pos=anchor,rot=shaft};
        contactPose[root+1]=contactPose[root+2]=new Pose{rot=Q.identity};
        contactPose[root+2].pos=V.left*16;
        contactPose[root+3]=new Pose{pos=offset*cup*(-(V)nodes[root+3].bind.GetColumn(3)),rot=offset*cup};
        for(int j=0;j<5;j++){
            GripPath path=rightHand?Strong(j,touch):Support(j);
            if(pinch>0)path=path.Toward(rightHand?HandCarry(j):ClampPart(j,false),pinch);
            if(top>0)path=path.Toward(ClampPart(j,true),top);
            Digit(root+4+j*3,path,heel,cup);
        }
    }
    void SolveContacts(V p,Q q,V mp,Q mq,float back,bool mag,bool join,float u,float aim){
        V palm=p+q*Pt(0,-6.49f,1.24f);
        Q rake=q*A.Cant;
        float touch=arm.joined&&!join?Max(aim,indexReach):0;
        V rightHeel=mag?Pt(1.65f,-.48f,7.48f):Pt(.75f,-.72f,7.46f);
        expectedKnuckle=palm+rake*Pt(3.33f,.40f,-1.57f);
        SolveHand(true,mag?p+q*Pt(0,-6.86f,0):palm,mag?q:rake*Q.AngleAxis(1.4f,V.forward)*Q.AngleAxis(11.8f,V.right),rightHeel,mag?8.6f:13.9f,mag?1:0,0,touch);
        if(support<.0001f)return;
        if(!join){
            SolveHand(false,palm,rake,Pt(4.18f,-1.64f,5.41f),.91f,0,0,0);return;
        }
        // The left hand yields as the magazine enters, then catches the
        // base at the end of the stroke. No movement along the grip after lock.
        float seat=Ease(.296f,.432f,u);
        V onMag=mp+mq*Pt(-.18f*seat,-9.19f-7.18f*seat,-.04f*seat);
        V onSlide=Pt(-.03f,.37f,-.59f+back*3.55f);
        V hold=onMag;
        float reach=Ease(.485f,.617f,u);
        if(u>.452f){
            // Two tangent-matched curves take the palm clear of the grip
            // and over the slide. Braking happens at the contact, not mid-air.
            float t=InverseLerp(.452f,AssemblyBeat.Grasp,u);
            float f=Lerp(t,t*t*(3-2*t),.58f);
            V outside=Pt(-13.1f,-5.13f,5.4f),tangent=Pt(.25f,6.71f,-1.36f);
            hold=f<.5f?Swing(onMag,Pt(-2.4f,-19.54f,4.89f),outside-tangent,outside,2*f)
                       :Swing(outside,outside+tangent,Pt(1.93f,9.16f,-.96f),onSlide,2*f-1);
        }
        hold.y+=2.34f*Ease(.569f,.607f,u)*(1-Ease(.618f,AssemblyBeat.Grasp,u));
        float release=Ease(.768f,.827f,u);
        float peel=Ease(.799f,.94f,u);
        hold+=Pt(-1.4f*release-10.7f*peel,7.28f*release-17.8f*Ease(.846f,.983f,u),2.51f*release+2.9f*peel);
        Q angle=Q.Slerp(mq,Q.LookRotation(V.left,V.forward),reach);
        float swing=Sin(PI*reach);
        angle*=Q.Euler(9.7f*swing-12.4f*peel,7.3f*swing+10*peel,-10.4f*swing+19*peel);
        SolveHand(false,p+q*hold,q*angle,Pt(2.16f,-.62f,Lerp(7.59f,8.08f,reach)),5.8f,1,reach,0);
    }
    static V Swing(V a,V b,V c,V d,float t){
        float r=1-t;
        return a*(r*r*r)+b*(3*r*r*t)+c*(3*r*t*t)+d*(t*t*t);
    }
    // Transforms 54–62 map a point from eye space into each contact
    // surface. The renderer and the off-line contact test use the same
    // volumes. Padding accounts for seams, bevels and the raised checkering.
    const int FitSlot=A.Slot+A.Count;
    static readonly Vector4[] shells={
        new Vector4(1.47f,5.14f,2.46f,0),new Vector4(1.764f,4.064f,2.042f,0),
        new Vector4(1.46f,1.18f,9.47f,0),new Vector4(1.34f,.70f,8.38f,0),
        new Vector4(.625f,.182f,2.37f,0),new Vector4(.65f,1.22f,.19f,0),
        new Vector4(.98f,5.34f,1.79f,0),new Vector4(1.38f,.38f,2.14f,0),
    };
    void SetSurfaces(int mask){
        bool gun=(mask&1)!=0,clip=(mask&(1<<A.Mag))!=0;
        material.SetVector("_Enclose",new Vector4(gun?1:0,clip?1:0,0,0));
        if(!gun&&!clip)return;
        if(gun){
            skin[FitSlot]=(mount*Socket(Pt(0,-6.49f,1.24f),A.Cant)).inverse;
            skin[FitSlot+1]=(mount*Socket(Pt(0,-6.92f,1.50f),A.Cant)).inverse;
            skin[FitSlot+2]=Matrix4x4.Translate(Pt(0,-.265f,5.46f))*skin[A.Slot+A.Slide].inverse;
            skin[FitSlot+3]=Matrix4x4.Translate(Pt(0,1.57f,4.66f))*mount.inverse;
            skin[FitSlot+4]=(mount*Socket(Pt(0,-5.14f,-3.48f),Q.Euler(-4,0,0))).inverse;
            skin[FitSlot+5]=(mount*Socket(Pt(0,-3.11f,-6.44f),Q.Euler(-4,0,0))).inverse;
        }
        if(clip){
            var socket=skin[A.Slot+A.Mag].inverse;
            skin[FitSlot+6]=Matrix4x4.Translate(Pt(0,5.91f,0))*socket;
            skin[FitSlot+7]=Matrix4x4.Translate(Pt(0,11.39f,0))*socket;
        }
    }
    void GripJoint(int index,ref Pose a){
        bool r=index>=right;
        // Keep the wrists below the lens during the off-screen handoff.
        if(index==0)a.pos.y-=grab*14.5f;
        if((index==0||index==right)&&arm.pass&&arm.action==Manipulation.Join)
            a.pos.y-=(1-grab)*18;
        float f=r?grab:support;
        if(f<=0||(r?index-right:index)>18)return;
        a=Pose.Mix(a,contactPose[index],f);
        if(index==0)a.pos+=Pt(-6.7f,-.82f,1.54f)*Sin(f*PI);
    }
}
