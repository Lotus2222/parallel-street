using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public sealed partial class HollowBody {
    public struct Action {
        public float time,cant,side,fold,tilt,call,turn,raise,run,phase,capture,extend,force,duck,grade,stare,creep,avert;
        public float lateral,coil,tuck,bank,dive,skitter,leanOut;
        public float crawl,climbPhase,torque;
        public float impact,woundSide,highHit,fallen,lastLook,slack,erode;
        public bool aloft;
        public bool window,study;
        public int pose;
        public V look,hold;
    }
    void Joint(int b,V p,Q q)=>joints[b].SetPositionAndRotation(root.TransformPoint(p),root.rotation*q);
    V Local(int b)=>root.InverseTransformPoint(joints[b].position);
    static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
    static V Articulate(V a,V goal,V pole,float top,float low,out V tip){
        V aim=(goal-a).normalized;
        float d=Clamp((goal-a).magnitude,Abs(top-low)+.007f,top+low-.0002f);
        float along=(top*top+d*d-low*low)/(2*d);
        V bend=V.ProjectOnPlane(pole,aim).normalized;
        tip=a+aim*d;
        return a+aim*along+bend*Sqrt(Max(0,top*top-along*along));
    }
    static Q Down(V to)=>Q.FromToRotation(V.down,to);
    // Sample the authored, asymmetric hem. The rear pleats are much longer
    // than the front. Fold the two tails back independently on compression.
    Q Dress(int side,V waist,Q swing,float grade){
        V normal=P(-grade*root.right.z,1,-grade*root.forward.z);
        float clearance=V.Dot(normal,waist)-.018f;
        bool Free(Q pose){
            V axis=Q.Inverse(pose)*normal;
            for(int j=0;j<hemCount;j++)if(V.Dot(hem[side,j],axis)<-clearance)return false;
            return true;
        }
        if(Free(swing))return swing;
        Q lifted=Q.Euler(79,0,side==0?-9:9);
        float lo=0,hi=1;
        for(int j=0;j<6;j++){
            float t=(lo+hi)*.5f;
            if(Free(Q.Slerp(swing,lifted,t)))hi=t;else lo=t;
        }
        return Q.Slerp(swing,lifted,hi);
    }
    internal Action LastPose {get;private set;}
    public void Perform(Action a){
        LastPose=a;
        float t=a.time,run=a.run,wind=a.call,reach=a.extend,side=a.side;
        float cycle=a.phase,heel=Sin(cycle),creep=a.creep;
        float restBreath=.0055f*Sin(2.9f*t)+.0016f*Sin(6.3f*t);
        float bob=restBreath+BellowsGait.Bob(cycle)*run*(1-reach)+.021f*wind;
        float tuck=a.tuck,spring=a.coil,lowRun=a.skitter*run*(1-reach);
        float crouch=Max(spring,a.duck*(1-run)*(1-a.raise));
        float fold=a.fold*(1-a.raise)*(1-run);
        float lean=Lerp(11+fold*33+16*crouch-9*wind,36+3.1f*Cos(cycle*2-.23f),run);
        lean=Lerp(lean,17+29*a.force,reach);
        lean+=20*tuck+27*a.dive+16*lowRun+9*spring;
        float lurk=!a.window&&a.study?(1-a.raise)*(1-run)*(1-reach):0;
        lean+=lurk*(9+5*(1-a.stare));
        float slide=a.tilt*side*(1-run)*(1-reach);
        float twist=side*a.turn*(1-run)*(1-reach)+.17f*side*lurk;
        // The sternum leads a dive. Hips lag behind, then sink into
        // the landing while the hands and feet take the load.
        slide+=a.bank*.84f+lowRun*.23f*Sin(cycle)+run*(1-reach)*(.095f*Sin(cycle-.4f)-.088f);
        twist+=a.bank*.42f+side*(.32f*tuck-.21f*spring);
        V baseP=rest[pelvis]+P(.026f*heel*run,bob-.085f*run-.49f*crouch-.126f*fold,-.09f*crouch-.082f*fold);
        baseP+=P(-.071f*a.bank,.119f*a.capture-.19f*a.force-.12f*tuck-.195f*lowRun,-.112f*a.dive);
        // Progress is measured in metres. One foot drags under a high,
        // uneven shoulder while the head stays level.
        float weight=Sin(cycle+.35f);
        baseP+=P(.012f*weight,-.059f+.006f*Cos(2*cycle),.017f)*creep;
        lean+=9*creep;slide+=.29f*creep;twist+=.175f*creep;
        // Lean from the waist. The shoulder clears the jamb first, then
        // the neck, with both feet on the covered side of the threshold.
        baseP.x+=.064f*a.leanOut;
        slide-=.97f*a.leanOut;twist+=.18f*a.leanOut;
        if(a.window)baseP=P(0,1.05f-.43f*crouch+bob,0);
        float spider=a.crawl;
        float arch=Sin(a.climbPhase*2-.37f),rock=Cos(a.climbPhase+.29f);
        if(spider>0){
            baseP=V.Lerp(baseP,P(.039f*rock,.635f+.038f*arch,-.284f+.022f*rock),spider);
            lean=Lerp(lean,96+4*arch,spider);
            slide=Lerp(slide,.36f*rock,spider);
            twist=Lerp(twist,-.177f*rock,spider);
        }
        Q hips=Q.Euler(lean*.24f,19*twist+run*heel*13,slide*8);
        Q mid=Q.Euler(lean*.67f,32*twist,slide*17);
        Q top=Q.Euler(lean,48*twist-Sin(cycle-.42f)*run*18*(1-reach),slide*18+Sin(cycle)*run*3+side*(wind*3+6*lurk));
        if(spider>0){
            hips=Q.Slerp(hips,Q.Euler(41,8*rock,-5*rock),spider);
            mid=Q.Slerp(mid,Q.Euler(74+arch*4,5*rock,4*rock),spider);
            top=Q.Slerp(top,Q.Euler(99+arch*4,-11*rock,8*rock),spider);
        }
        // The hips lag behind the rib cage. Only the struck shoulder
        // recoils hard. The supporting hand travels down before the head.
        if(a.impact!=0||a.fallen>0){
            float jerk=a.impact,sideHit=a.woundSide;
            // Brace the sound arm, push up through the scapula, then let
            // the injured shoulder sag. The head follows after the ribs.
            baseP+=P(-.035f*sideHit*a.slack,.047f*a.lastLook-.042f*a.slack,.046f*a.slack);
            mid*=Q.Euler(-6*a.lastLook+3*a.slack,0,-4*sideHit*a.slack);
            top*=Q.Euler(-9*a.lastLook+5*a.slack,0,sideHit*(5*a.lastLook-12*a.slack));
            baseP+=P(-sideHit*.046f*jerk,-.182f*a.fallen,-.087f*jerk*(1-spider));
            hips*=Q.Euler(-4*jerk,8*sideHit*jerk,4*sideHit*jerk);
            mid*=Q.Euler(-13*jerk,15*sideHit*jerk,8*sideHit*jerk);
            top*=Q.Euler(-19*jerk+7*a.fallen,32*sideHit*jerk,16*sideHit*jerk+sideHit*15*a.fallen);
        }
        V waist=baseP+hips*(rest[spine]-rest[pelvis]);
        V chest=waist+mid*(rest[ribs]-rest[spine]);
        V throat=chest+top*(rest[neck]-rest[ribs])+P(.057f*a.leanOut,0,0);
        V target=root.InverseTransformPoint(a.look);
        V face=throat+Q.Euler(lean*.67f,twist*16,slide*7)*(H-rest[neck]);
        face+=P(.015f*Sin(t*1.37f),.014f*Sin(t*1.73f)+.046f*wind,.05f*a.force);
        face.x+=.063f*a.leanOut;
        if(spider>0)face=V.Lerp(face,throat+P(-.024f*rock,-.084f-.037f*arch,.208f),spider);
        V where=target-face;
        float pitch=-Atan2(where.y,Max(.18f,new Vector2(where.x,where.z).magnitude))*Rad2Deg;
        float yaw=Clamp(DeltaAngle(0,Atan2(where.x,where.z)*Rad2Deg),-63,63);
        if(a.study){
            float lockOn=Ease(0,.61f,a.stare);
            yaw=Lerp(side*(a.window?19:24),yaw,lockOn);
            pitch=Lerp(a.window?26:16+fold*10,pitch,lockOn);
        }
        float shake=wind*(.55f*Sin(t*24)+.32f*Cos(t*31));
        float rollHead=a.cant+slide*17+side*(6*(1-run)+wind*6+(a.study?(a.window?18:9)*Ease(.46f,.92f,a.stare):0))-a.force*14;
        rollHead-=a.bank*22+12*side*lowRun;
        rollHead+=run*(1-reach)*(8.5f+2.4f*Sin(cycle*.5f));
        if(a.window&&a.avert!=0){
            // Head and shoulders turn separately, with the feet behind the sill.
            yaw=Lerp(yaw,Sign(a.avert)*96,Abs(a.avert));
            pitch=Lerp(pitch,7,Abs(a.avert));
            rollHead*=1-.83f*Abs(a.avert);
        }
        Q nod=Q.Euler(Clamp(pitch,-39,49)+fold*19+8*(1-a.raise)*(1-run)*(1-reach)-wind*18+shake*2.7f+6*a.force,
            yaw+twist*8+2*Sin(t*1.26f)+shake,rollHead);
        if(spider>0){
            // The shoulder girdle keeps moving beneath a locked gaze.
            Q lockOn=Q.LookRotation(where.normalized,V.up)*Q.AngleAxis(a.torque+8.7f*Sin(t*2.2f),V.forward);
            nod=Q.Slerp(nod,lockOn,spider);
        }
        if(a.impact!=0||a.fallen>0){
            nod*=Q.Euler(-(12+25*a.highHit)*a.impact+56*a.fallen,24*a.woundSide*a.impact,17*a.woundSide*(a.impact+a.fallen));
            nod*=Q.Euler(-52*a.lastLook+9*a.slack,8*a.woundSide*a.lastLook,
                a.woundSide*(14*a.slack-10*a.lastLook));
            face+=P(0,.036f*a.lastLook,.017f*a.slack);
            face+=P(-.079f*a.woundSide*a.impact,.016f*a.impact,-.067f*a.impact);
        }
        Joint(pelvis,baseP,hips);Joint(spine,waist,mid);Joint(ribs,chest,top);
        Joint(neck,throat,Q.FromToRotation(H-rest[neck],face-throat));Joint(skull,face,nod);
        V hinge=face+nod*(rest[jaw]-H);
        Joint(jaw,hinge,nod*Q.Euler(1.3f+1.2f*Sin(t*2.8f)+wind*51+8*run*(1-reach)+4*shake+18*a.force,0,0));
        for(int i=0;i<2;i++){
            int s=i*2-1;
            Vector4 motion=BellowsGait.Limbs(cycle,i,reach);
            float lift=Clamp01((motion.y-.096f)*2.05f);
            V ha=baseP+hips*(rest[hip[i]]-rest[pelvis]);
            V fp=P((.138f+.096f*crouch+.07f*reach)*s,.097f,.087f*s+.23f*crouch*s+.18f*reach*s);
            V gait=P(.091f*s,Max(.097f,motion.y),motion.x);
            fp=V.Lerp(fp,gait,run*(1-Ease(.58f,1,reach)));
            float stepPhase=cycle+i*PI;
            float step=Repeat(stepPhase/tau,1);
            float swing=Clamp01(step/.39f);
            float tread=Sin(PI*swing);
            // During the remainder of the stride, subtract exactly the
            // distance the body has travelled to leave a planted sole.
            float plant=.93f*(.695f-step);
            float travel=step<.39f?Lerp(-.28365f,.28365f,SmoothStep(0,1,swing)):plant;
            V shuffle=P(s*(.107f+tread*.027f),.108f+tread*tread*(s>0?.064f:.024f),travel);
            // Let the leading foot open the stance and the trailing foot
            // follow. Even at maximum reach each foot stays on its own side.
            float lateral=Clamp(a.lateral,-1,1);
            shuffle.x+=.48f*lateral*travel+s*.094f*Abs(lateral);
            shuffle.z*=1-Abs(lateral);
            fp=V.Lerp(fp,shuffle,creep);
            float roll=run*(48*lift-6*motion.x);
            if(tuck>0){
                // Draw one knee to the ribs and let the other leg trail.
                // Side is fixed at launch, including when turning in flight.
                bool lead=s*side>0;
                fp=V.Lerp(fp,P(s*(lead?.218f:.164f),lead?.524f:.391f,lead?.288f:-.626f),tuck);
                roll=Lerp(roll,lead?14:62,tuck);
            }
            if(spider>0){
                fp=V.Lerp(fp,Pad(i,false,a.climbPhase,a.run),spider);
                roll=Lerp(roll,2,spider);
            }
            float slope=a.grade*(root.right.z*fp.x+root.forward.z*fp.z);
            // Clear the uphill side of the toes during stance and the
            // pitching toe on the descending half of the swing.
            fp.y=Max(fp.y+slope,.106f+slope+.23f*Max(0,Sin(roll*Deg2Rad)));
            if(a.grade!=0)fp.y+=.006f;
            V joint=Articulate(ha,fp,V.Lerp(P(.18f*s,0,1),P(1.04f*s,.15f,.46f),spider),.473f,.473f,out V toe);
            Q thigh=Down(joint-ha);
            Joint(hip[i],ha,thigh);Joint(knee[i],joint,Down(toe-joint));
            Joint(ankle[i],toe,Q.Euler(roll-a.grade*Rad2Deg*root.forward.z,s*10,a.grade*Rad2Deg*root.right.z));
            V belt=baseP+hips*(rest[flap[i]]-rest[pelvis]);
            Q tail=Q.Slerp(hips,thigh,.58f)*Q.Euler(5+run*25+4*Sin(t*3.1f+s),0,s*5);
            Joint(flap[i],belt,a.window?tail:Dress(i,belt,tail,a.grade));
            V shoulder=chest+top*(rest[arm[i]]-rest[ribs]);
            // Let the weight hang through the elbows. A pitched torso moves
            // the shoulders, but neither hand reaches for an imaginary wall.
            float trail=s*side>0?-.115f:.081f;
            V palm=shoulder+P(s*(.064f+.012f*Sin(t*.87f+s)),
                -1.041f+.011f*Sin(t*1.27f+s),trail+.023f*Cos(t*.79f+s));
            palm.y=Max(.379f,palm.y);
            if(a.window)palm=P(s*.299f,.776f+restBreath-.25f*crouch,.209f);
            if(crouch>.01f&&!a.window)palm=V.Lerp(palm,P(s*.293f,.362f,.32f+.05f*s),crouch);
            if(wind>.001f&&!a.window)palm=V.Lerp(palm,shoulder+P(s*.16f,-.972f,.187f),wind*(1-run)*.56f);
            // A low sweep rather than a runner's tucked forearm. The shoulder
            // leads, the elbow opens on the backstroke, and the fingertips lag.
            float drive=run*(1-reach)*(1-tuck)*(1-spring)*(1-a.dive);
            float armLead=BellowsGait.Limbs(cycle-.24f+.057f*s,i,reach).z;
            float sweep=Clamp(armLead*1.18f-.056f,-.71f,.61f);
            float heave=Max(0,sweep)*Max(0,sweep);
            V running=shoulder+P(s*(.116f+.044f*lift+.033f*s),-.916f+.061f*s+.88f*heave+.47f*Min(0,sweep)*Min(0,sweep),sweep);
            running=shoulder+V.ClampMagnitude(running-shoulder,1.066f);
            palm=V.Lerp(palm,running,run);
            V low=shoulder+P(s*(.138f+.026f*weight),s<0?-1.039f:-.91f,
                (s<0?-.109f:.204f)+.054f*Cos(stepPhase-.43f));
            palm=V.Lerp(palm,low,creep);
            if(lowRun>0){
                // Uneven, low gallop. Alternate a claw passing the ground
                // with the other shoulder swinging forward.
                float rake=.5f+.5f*Cos(stepPhase-.55f);
                palm=V.Lerp(palm,P(s*.365f,.372f+.394f*rake,-.27f+1.02f*rake),lowRun);
            }
            if(tuck>0||a.dive>0){
                V catchArm=shoulder+(s*side>0?P(s*.224f,-.71f,.47f):P(s*.289f,-.495f,-.66f));
                palm=V.Lerp(palm,catchArm,tuck);
                palm=V.Lerp(palm,shoulder+P(s*.236f,-.54f,.614f),a.dive);
            }
            if(spring>0)palm=V.Lerp(palm,P(s*.339f,.37f,s*side>0?.68f:.334f),spring);
            palm.y=Max(.365f,palm.y);
            V grip=root.InverseTransformPoint(a.hold);
            if(reach>0){
                float l=Ease(0,1,reach+(s>0?.1f:-.07f)*Sin(reach*PI));
                V spread=P(s*(.224f+.167f*(1-l)),-.256f+.021f*s,-.254f);
                palm=V.Lerp(palm,grip+spread,l);
            }
            V pole=P(s*(.42f+.79f*reach+.36f*crouch),-.35f+.29f*crouch,-1);
            pole=V.Lerp(pole,P(s*.55f,.083f,-1.09f),drive);
            if(spider>0){
                V support=Pad(i,true,a.climbPhase,a.run);
                support.y+=a.grade*(root.right.z*support.x+root.forward.z*support.z);
                palm=V.Lerp(palm,support,spider);
                pole=V.Lerp(pole,P(.88f*s,.37f,-.75f),spider);
            }
            if(a.impact!=0||a.fallen>0){
                float direct=s*a.woundSide>0?1:.29f;
                palm+=P(s*.24f,.19f,-.46f)*(a.impact*direct*(1-a.fallen));
                V brace=P(s*(.377f+.104f*direct),.105f,.61f-.422f*direct);
                brace.x+=s*.088f*direct*a.slack;
                brace.z+=.255f*direct*a.slack-.071f*(1-direct)*a.lastLook;
                brace.y+=a.grade*(root.right.z*brace.x+root.forward.z*brace.z);
                palm=V.Lerp(palm,brace,a.fallen);
            }
            V jointArm=Articulate(shoulder,palm,pole,.514f,.571f,out V end);
            Joint(arm[i],shoulder,Down(jointArm-shoulder));
            Joint(elbow[i],jointArm,Down(end-jointArm));
            Q hand=Down(end-jointArm);
            if(drive>0){
                // Palm normal points in toward the ribs. Use a gravity-relative
                // frame, independent of forearm pronation and elbow IK.
                float lag=Sin(stepPhase-.93f);
                V down=P(s*(.095f+.032f*lag),-1,.45f*sweep-.13f+.124f*lag).normalized;
                V inward=V.ProjectOnPlane(P(-s,.02f,-.165f+.13f*lag),down).normalized;
                Q hanging=Q.LookRotation(inward,-down);
                hand=Q.Slerp(hand,hanging,drive);
            }
            if(a.window)hand=Q.Euler(-12,0,s*-7);
            if(crouch>0&&!a.window)hand=Q.Slerp(hand,Q.Euler(-59,s*8,s*5),crouch);
            if(tuck>0)hand=Q.Slerp(hand,Q.Euler(s*side>0?-50:25,s*13,s*11),tuck);
            if(reach>0)hand=Q.Slerp(hand,Q.Euler(-97,s*9,0),reach);
            if(spider>0)hand=Q.Slerp(hand,Q.Euler(-70-a.grade*Rad2Deg*root.forward.z,s*12,a.grade*Rad2Deg*root.right.z),spider);
            Joint(wrist[i],end,hand);
            PoseDigits(i,s,a);
        }
        Contact(a.grade,a.window||a.aloft?0:1-Ease(.21f,.85f,a.erode),spider);
    }
}
