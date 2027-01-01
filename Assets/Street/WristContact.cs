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
    // Centimetres between the skinned index pad and its point on the
    // curved blade. Sample while the inspection grip is settled.
    internal float TriggerPadGap=>V.Distance(
        skin[right+6].MultiplyPoint3x4(Pt(16.32681f,-3.77381f,-1.17585f)),
        skin[A.Slot+A.Trigger].MultiplyPoint3x4(Pt(-.29972f,-3.44771f,-3.25250f)));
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
    void Digit(int first,GripPath path,V heel,Q palm,float rail){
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
            if(rail>0){
                // The index pad rests on the bevel, the middle pad on the
                // cheek and the thumb at the rear corner. Keep the little
                // finger outboard of the dominant thumb during the draw.
                float pressure=Ease(.612f+lag,AssemblyBeat.Grasp,u)*
                    (1-Ease(AssemblyBeat.LetGo-.007f-lag,.808f-lag,u));
                if(digit==4){
                    V pin=Pt(0,.978148f,.207912f);
                    q1=Q.Slerp(q1,Q.Euler(-8,23,25),rail);
                    q2=Q.Slerp(q2,Q.AngleAxis(8,pin),rail);
                    q3=Q.Slerp(q3,Q.AngleAxis(6,pin),rail);
                }else{
                    Vector4 curl=slideGrip[digit];
                    float slack=1-pressure;
                    q1=Q.Slerp(q1,Q.AngleAxis(Max(-9,curl.x-4*slack),V.up)*Q.AngleAxis(curl.w,V.forward),rail);
                    q2=Q.Slerp(q2,Q.AngleAxis(Max(0,curl.y-5*slack),V.up),rail);
                    q3=Q.Slerp(q3,Q.AngleAxis(Max(0,curl.z-3*slack),V.up),rail);
                }
            }
            float Release(float delay){
                float a=Ease(.477f+lag+delay,.531f+lag+delay,u)*(1-Ease(.559f,.616f+lag,u));
                float b=Ease(.797f+lag+delay,.845f+lag+delay,u)*(1-Ease(.888f+lag,.974f,u));
                return Max(a,b);
            }
            if(digit==4){
                q1=Q.Slerp(q1,Q.Euler(-7,26,4),.71f*Release(.008f));
                q2=Q.Slerp(q2,Q.identity,.55f*Release(.004f));
                q3=Q.Slerp(q3,Q.identity,.69f*Release(0));
            }else{
                // The index leads into the next contact. The ring and
                // little fingers stay loosely gathered against the palm.
                V open=freeSwing[digit];
                Q spread=Q.AngleAxis(open.x,V.up)*Q.AngleAxis(-4+digit*2,V.forward);
                q1=Q.Slerp(q1,spread,.92f*Release(.008f));
                q2=Q.Slerp(q2,Q.AngleAxis(open.y,V.up),.94f*Release(.004f));
                q3=Q.Slerp(q3,Q.AngleAxis(open.z,V.up),.96f*Release(0));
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
            case 1:return new GripPath(Pt(.24f,.09f,-4.2f),Pt(-1.92f,.19f,-3.21f),Pt(-2.32f,.22f,-.52f));
            case 2:return new GripPath(Pt(.39f,-1.19f,-4.32f),Pt(-2.01f,-1.18f,-3.6f),Pt(-2.91f,-1.01f,-1.4f));
            case 3:return new GripPath(Pt(.69f,-2.48f,-4.29f),Pt(-1.1f,-2.36f,-4.03f),Pt(-2.7f,-2.18f,-2.61f));
            default:return new GripPath(Pt(-1.13f,2.29f,3.97f),Pt(-2.91f,1.86f,2.26f),Pt(-2.96f,1.12f,-.19f));
        }
    }
    // Support wraps the knuckles of the other glove, with a forward thumb.
    static GripPath Support(int j){
        if(j==4)return new GripPath(Pt(4.57f,1.81f,-2.54f),Pt(3.49f,2.44f,-4.57f),Pt(2.38f,2.76f,-6.99f));
        float y=.94f-1.90f*j,sz=j==3?.69f:j==2?.91f:1;
        return new GripPath(Pt(1.33f+.47f*j,y+.18f,-4.18f-1.71f*sz),
            Pt(1.33f+.47f*j-2.52f*sz,y+.36f,-4.09f-1.73f*sz),Pt(1.33f+.47f*j-4.39f*sz,y+.43f,-3.95f));
    }
    // MCP, PIP, DIP flexion and spread at the metacarpal.
    static readonly Vector4[] slideGrip={
        new Vector4(10,26,24,4),new Vector4(1,11,13,0),
        new Vector4(0,16,9,-5),new Vector4(-9,3,2,1)
    };
    static readonly V[] freeSwing={Pt(8,12,4),Pt(16,26,12),Pt(24,37,17),Pt(33,49,19)};
    static GripPath ClampPart(int j){
        const float half=1.18f;
        if(j==4)return new GripPath(Pt(-.35f,3.52f,3.71f),Pt(-2.11f,3.33f,2.13f),Pt(-1.99f,2.94f,-.46f));
        float y=2.27f-j*1.96f;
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
        float rack=arm.SeatOnly?0:up;
        float reach=rack*Ease(.45f,.657f,u)*(1-Ease(.81f,.984f,u));
        float retract=rack*Ease(.661f,.769f,u)*(1-Ease(.792f,.966f,u));
        float seat=up*Ease(.294f,.446f,u)*(1-Ease(.468f,.567f,u));
        float spring=Ease(0,.052f,arm.fired)*(1-Ease(.055f,.264f,arm.fired));
        float advance=SmoothStep(0,1,arm.aim);
        V shoulder=Pt(side*(18.8f-2.8f*advance),-19.2f+3.7f*advance,53.8f-4.3f*advance);
        V pole=Pt(side*((main?.34f:.52f)-.14f*advance),-1,-.18f);
        // Follow the reaching hand with the shoulder. Keeping it fixed
        // locks the elbow straight at the rim and exposes the sleeve end.
        float lean=0;
        if(main&&arm.reach!=null){
            lean=arm.reach.lifting?Ease(.03f,.29f,u)*(1-Ease(.50f,.906f,u)):
                Ease(.083f,.35f,u)*(1-Ease(.723f,.977f,u));
            shoulder+=Pt(1.2f,-3.6f,-18.3f)*lean;
            pole.x+=.14f*lean;
        }
        if(main){
            shoulder+=Pt(1.5f*gather-4.3f*reach,1.3f*gather+1.8f*reach,3.4f*gather-3.15f*reach+1.2f*spring);
            pole+=Pt(.63f*gather-.27f*reach,.12f*seat-.24f*reach,.1f*spring);
        }else{
            shoulder+=Pt(2.31f*gather+5.24f*reach,1.1f*seat+4.32f*reach,1.9f*gather-3.46f*reach+3.3f*retract);
            pole+=Pt(-.46f*gather-.53f*reach,.26f*seat-.14f*reach,.31f*retract);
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
        float limit=main?35+5*gather:36-4*reach;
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
            if(pinch>0)path=path.Toward(rightHand?HandCarry(j):ClampPart(j),pinch);
            Digit(root+4+j*3,path,heel,cup,top);
        }
    }
    // A straight blend from the frame to the blade cuts through the bow.
    // Swing the knuckle out first, curl the tip around the front edge,
    // then settle the pad on the stationary blade. Leave by the same path.
    void ExamineIndex(float u){
        int k=right+4;
        float t=Min(u,1-u);
        float clear=Ease(.032f,.10f,t),enter=Ease(.123f,.222f,t);
        float bend=Ease(.044f,.154f,t),settle=Ease(.148f,.222f,t);
        Q knuckle=Q.AngleAxis(Lerp(-9,14,enter),V.up)*Q.AngleAxis(-.2f,V.forward);
        contactPose[k].rot=Q.Slerp(contactPose[k].rot,knuckle,clear);
        contactPose[k+1].rot=Q.Slerp(contactPose[k+1].rot,Q.AngleAxis(Lerp(71,64.84f,settle),V.up),bend);
        contactPose[k+2].rot=Q.Slerp(contactPose[k+2].rot,Q.AngleAxis(Lerp(28,29.2f,settle),V.up),bend);
    }
    void SolveContacts(V p,Q q,V mp,Q mq,float back,bool mag,bool join,float u,float aim){
        V palm=p+q*Pt(0,-6.49f,1.24f);
        Q rake=q*A.Cant;
        float touch=arm.joined&&!join?Max(aim,indexReach):0;
        V rightHeel=mag?Pt(1.65f,-.48f,7.48f):Pt(.75f,-.72f,7.46f);
        expectedKnuckle=palm+rake*Pt(3.33f,.40f,-1.57f);
        SolveHand(true,mag?p+q*Pt(0,-6.86f,0):palm,mag?q:rake*Q.AngleAxis(1.4f,V.forward)*Q.AngleAxis(11.8f,V.right),rightHeel,mag?8.6f:13.9f,mag?1:0,0,touch);
        if(!mag&&arm.action==Manipulation.Examine)ExamineIndex(u);
        if(support<.0001f)return;
        if(!join){
            SolveHand(false,palm,rake,Pt(4.18f,-1.64f,5.41f),.91f,0,0,0);return;
        }
        // The left hand yields as the magazine enters, then catches the
        // base at the end of the stroke. No movement along the grip after lock.
        float seat=Ease(.296f,.432f,u);
        V onMag=mp+mq*Pt(-.18f*seat,-9.19f-7.18f*seat,-.04f*seat);
        // Plan the actual wrist pivot, independent of finger opening and
        // palm rotation. Drop away from the floorplate before moving left.
        V magHeel=Pt(2.16f,-.62f,7.59f),guardHeel=Pt(4.18f,-1.64f,5.41f);
        V Wrist(V h)=>Pt(-h.x,h.y,h.z);
        V start=onMag+mq*Wrist(magHeel);
        if(arm.SeatOnly){
            // Clear the base plate, then cup the grip without reaching for the slide.
            float wrapEmpty=Ease(.522f,.68f,u);
            V emptyHeel=V.Lerp(magHeel,guardHeel,wrapEmpty);
            V guard=Pt(0,-6.49f,1.24f)+A.Cant*Wrist(guardHeel);
            V path=Swing(start,start+Pt(-1,-6.4f,.04f),Pt(-12,-11.5f,7.8f),guard,
                Ease(.452f,AssemblyBeat.EmptyEnd,u));
            SolveHand(false,p+q*(path-mq*Wrist(emptyHeel)),q*mq,emptyHeel,
                Lerp(5.8f,.91f,wrapEmpty),1-wrapEmpty,0,0);
            return;
        }
        V grip=Pt(-7.38f,-8.79f,9.31f+(u<AssemblyBeat.LetGo?back:1)*3.55f);
        V outside=Pt(-12.1f,-15,9.8f),tangent=Pt(-2,5.9f,.21f);
        float t=Ease(.452f,AssemblyBeat.Grasp,u);
        V wrist=t<=.5f?Swing(start,start+Pt(-1,-6.4f,.04f),outside-tangent,outside,2*t)
                       :Swing(outside,outside+tangent,Pt(-10.4f,-8.8f,9.11f),grip,2*t-1);
        // Let the slide go forward on its own. The returning forearm
        // travels below the grip and only then wraps the firing hand.
        wrist+=Pt(-6.5f,-.74f,.62f)*Ease(AssemblyBeat.LetGo-.006f,.842f,u);
        if(u>.842f)wrist=Swing(wrist,Pt(-16,-11,12.3f),Pt(-9,-11.5f,6.8f),
            Pt(0,-6.49f,1.24f)+A.Cant*Wrist(guardHeel),Ease(.842f,.98f,u));
        float wrap=Ease(.85f,.966f,u);
        float rail=Ease(.493f,.628f,u)*(1-Ease(.832f,.967f,u));
        V heel=V.Lerp(magHeel,guardHeel,wrap);
        const float cup=5.8f;
        Q side=Q.Euler(33,-11,-4)*Q.AngleAxis(-cup,V.up);
        Q angle=Q.Slerp(mq,side,rail);
        SolveHand(false,p+q*(wrist-angle*Wrist(heel)),q*angle,heel,Lerp(cup,.91f,wrap),1-wrap,rail,0);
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
        if(index==0){
            float free=Ease(.06f,.77f,arm.key);
            float cleared=arm.reach!=null&&!arm.reach.lifting?1-Ease(.09f,.38f,arm.move):1;
            a.pos.y-=grab*14.5f*(1-free)*cleared;
            // Hold the button to the left of the object until the two
            // streets have parted, leaving the falling silhouette visible.
            a.pos.x-=6.5f*Max(free,1-Ease(.11f,.53f,releaseAge))*Clamp(eye.aspect/1.71f,.55f,1);
        }
        if(r&&releaseAge<.41f&&grab<=0&&index-right<=18){
            // The fingertips let go first. Let the empty hand recoil away
            // from the object before it returns to the normal gait.
            float u=Ease(0,.32f,releaseAge);
            float open=Ease(0,.138f+(index-right)*.002f,releaseAge);
            var held=contactPose[index];
            if(index==right)held.pos+=Pt(6.8f*u,-2.1f*u,2.3f*u);
            a=Pose.Mix(held,a,index-right<4?Ease(.047f,.41f,releaseAge):open);
            return;
        }
        if((index==0||index==right)&&arm.pass&&arm.action==Manipulation.Join)
            a.pos.y-=(1-grab)*18;
        float f=r?grab:support;
        if(f<=0||(r?index-right:index)>18)return;
        a=Pose.Mix(a,contactPose[index],f);
        if(index==0){
            V arc=arm.reach!=null&&!arm.reach.lifting?Pt(-3.2f,3.6f,-.58f):Pt(-6.7f,-.82f,1.54f);
            a.pos+=arc*Sin(f*PI);
        }
    }
}
