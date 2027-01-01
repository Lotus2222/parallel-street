using UnityEngine;
using V=UnityEngine.Vector3;
using Cry=SummerSound.Cry;
using static UnityEngine.Mathf;

public partial class Walk {
    // Keep only the pursuer's own state. The player leaves no replay trail.
    const float PersonalSpace=3.12f;
    bool trailing,watchingBack,provokedAtCloseRange;
    float tailStop,catchAt,glanceUntil,tailStride,shadowHold,turnBeforeRush;
    bool StreetBody=>!beyondRail&&!visitor.window&&!visitor.overhead&&visitor.foot.z> -12.9f&&visitor.foot.z<51.1f;
    bool caughtRunning,windowTail,quietCharge;
    float dashUntil,stepGap;
    const float CreepStep=.67f;
    // This permission belongs only to the tail that answered the empty
    // pane. It never changes the normal sighting counter or hunt time.
    bool CanStrikeFromTail=>MayHunt||windowTail&&quiet>=Grace&&afterTravel<=0&&!Refuge(World);
    void BeginVigil(){
        windowTail=visitor.place=="vacant pane"||visitor.place=="pane descent";
        trailing=visitor.place=="shadow"||windowTail&&!diving;
        watchingBack=provokedAtCloseRange=caughtRunning=quietCharge=false;
        turnBeforeRush=catchAt=shadowHold=dashUntil=stepGap=glanceUntil=0;
        tailStop=noticed>=2?5.65f:7.6f;
        tailStride=CreepStep*.7f;
        if(trailing)StartTail();
    }
    void StartTail(){
        trailing=true;coughAt=99;creepingLow=phaseChoice<.69f;
        tailStop=CanStrikeFromTail?Dice(3.48f,4.06f):tailStop+Dice(.04f,1.1f);
        tailStride=paceLength+CreepStep*.7f;
    }
    // One weighted contact per pair of creeping steps. The retreating
    // player can hear which side the next foot will land on.
    void Footfall(float dt,bool running){
        stepGap=Max(0,stepGap-dt);
        if(paceLength<tailStride||stepGap>0)return;
        float stride=running?1.695f:CreepStep;
        int foot=FloorToInt(paceLength/stride);
        V at=visitor.foot+V.Cross(V.up,anchorDirection)*((foot%2==0?1:-1)*.19f);
        float range=Flat(at-transform.position).magnitude;
        float weight=(running?1.95f:Lerp(2.06f,1.56f,Ease(3.5f,14,range)))*(foot%2==0?1:.86f);
        sound.EchoStep(at,hauntRandom.Next(0,4),Dice(.72f,.87f),weight);
        tailStride=(foot+(running?1:2)+.7f)*stride;
        stepGap=running?.14f:.265f;
    }
    void ChargeWithoutCall(){
        called=encountered=quietCharge=true;
        watchingBack=trailing=leaningOut=caughtRunning=emerging=slipping=inRecess=false;
        turnBeforeRush=warning=lockedFor=0;planted=blindCall=false;
        intent=lastIntent=Intent.Close;nearLast=true;firstGap=0;
        BeginRun();
    }
    bool TouchLane(V p){
        if(!StreetBody||Ground.Space(p)<50)return false;
        V here=transform.position;
        if(Abs(p.y-Ground.Height(p))>.13f||Abs(p.y-here.y)>1.41f)return false;
        // Inspect both actual render geometry and moving scene colliders.
        // A wall between the head and the player is never a short cut.
        float d=Flat(here-p).magnitude;
        V dir=Direction(here-p);
        // The clearance raster includes scenery behind an observer who
        // is flush against a wall. Stop at the player's capsule surface.
        // The chest-to-eye ray below still runs to the eye itself.
        for(float t=.06f;t<d-.312f;t+=.085f){
            V q=p+dir*t;
            if(Ground.Space(q)<(t<d-.54f?34:11))return false;
            if(Headroom!=null&&Abs(q.x)<6.19f&&q.z<51.65f&&q.z> -13.65f){
                q.y=Ground.Height(q);
                if(!Headroom.Open(q,.085f,.57f,1.63f))return false;
            }
        }
        if(Physics.Linecast(p+V.up*1.36f,eye.transform.position,out var h,
           Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&BlocksAnchor(h.collider))return false;
        if(d<=.83f)return true;
        // Follow the actual grade. A horizontal sweep clips the uphill
        // pavement at about 1.3 m, even when the street is completely clear.
        V end=p+dir*(d-.80f);
        end.y=Ground.Height(end);
        return Sweep(p,end,.33f);
    }
    void StartGroundAttack(bool close){
        if(!StreetBody||(!close&&!CanStrikeFromTail))return;
        if((trailing||watchingBack)&&!Outside(visitor)){ChargeWithoutCall();return;}
        bool warned=called&&chapter==Beat.Threat;
        provokedAtCloseRange=close;
        trailing=watchingBack=leaningOut=slipping=leavingLow=false;
        inRecess=emerging=peeking=detour=onEdge=false;
        turnBeforeRush=close?Clamp(.11f+Flat(visitor.foot-transform.position).magnitude*.059f,.145f,.3f):.65f;
        called=encountered=true;
        chapter=Beat.Threat;timer=lockedFor=paceLength=creepBlend=0;
        warning=delayCall=0;planted=blindCall=false;
        intent=lastIntent=Intent.Close;nearLast=true;firstGap=0;
        if(!warned)sound.Utter(Cry.Wail,puppet.Face,Dice(.88f,1.02f),.79f+.21f*Urgency);
    }
    bool Intercept(float dt){
        if(!StreetBody||Refuge(World)||quiet<Grace||afterTravel>0||airborne)return false;
        float gap=Flat(visitor.foot-transform.position).magnitude;
        // Unprovoked hunts need three sightings. Deliberately crowding a
        // physical actor on the same pavement is a separate trigger.
        if(!provokedAtCloseRange&&gap<=PersonalSpace&&TouchLane(visitor.foot)&&
           (!fromEdge||Flat(eye.transform.position-firstEye).sqrMagnitude>.42f*.42f)){
            if(CanStrikeFromTail||Flat(eye.transform.position-firstEye).sqrMagnitude>.42f*.42f)
                StartGroundAttack(true);
        }
        if(chapter==Beat.Rush)return true;
        if(turnBeforeRush<=0)return false;
        lockedFor+=dt;
        V dir=Direction(transform.position-visitor.foot);
        anchorDirection=YawBlend(anchorDirection,dir,Clamp01(dt/Max(dt,turnBeforeRush-lockedFor)));
        var a=Gesture(visitor,bodyClock);
        float u=Ease(0,turnBeforeRush,lockedFor);
        a.call=Ease(0,.12f,lockedFor);a.stare=1;
        a.coil=.48f-.16f*u;a.raise=.79f*u;a.tilt=.31f*(1-u);
        a.cant=personalTilt*11*(1-u);
        a.extend=(1-Ease(.9f,2.28f,gap))*u*.67f;a.hold=eye.transform.position;
        puppet.Perform(a);
        if(lockedFor>=turnBeforeRush){
            turnBeforeRush=0;
            if(provokedAtCloseRange&&gap<=PersonalSpace&&!TouchLane(visitor.foot)){Leave();return true;}
            BeginRun();
        }
        return true;
    }
    bool TryTail(bool atPane=false){
        if(Refuge(World)||afterTravel>0||quiet<Grace)return false;
        if(atPane){
            if(!StudyingPane||!AlignedDepth)return false;
        }else if(noticed==0||band==0||!AlignedDepth&&!CheckingBack)return false;
        V forward=Direction(eye.transform.forward);
        V across=V.Cross(V.up,forward);
        int s=previousFlank==0?(Dice(0,1)>.5f?-1:1):-previousFlank;
        float distance=(atPane?10.4f:MayHunt?9.7f:12.4f)+Dice(0,4.4f);
        float minimum=atPane?6.6f:MayHunt?8.75f:noticed>=2?10.5f:12.25f;
        // Look behind the current lens first, then fan across the side
        // pavement if the lens is pointing at a facade.
        for(int n=0;n<(atPane?21:13);n++){
            float d=distance+(n%2==1?-1:1)*((n+1)/2)*.84f;
            if(d<minimum||d>23)continue;
            for(int j=0;j<(atPane||CheckingBack?24:6);j++){
                int side=j%2==0?s:-s;
                V offset=j<6?-forward*d+across*(side*(1.91f-j/2*.67f)):
                    Quaternion.AngleAxis(side*(j/2-2)*9.6f,V.up)*(-forward*d);
                V at=transform.position+offset;
                if(at.z< -12.72f||at.z>50.7f||Ground.Space(at)<70)continue;
                at.y=Ground.Height(at);
                var candidate=Figure(at,8,atPane?"vacant pane":"shadow",1);
                if(!Outside(candidate)||!ClearLane(at)||!AirRoom(at,.22f,.5f))continue;
                if(atPane){
                    if((vacantPane.foot-at).magnitude>sinceHidden*6.25f)continue;
                }else if(!OnApproach(at))continue;
                visitor=candidate;previousFlank=side;intent=Intent.Observe;
                Enter();return true;
            }
        }
        return false;
    }
    void GroundAttention(ref HollowBody.Action a){
        if(leaningOut){PoseAroundEdge(ref a);return;}
        if(!trailing&&!watchingBack)return;
        if(caughtRunning){
            float weight=Ease(catchAt,catchAt+.14f,timer)*(1-Ease(dashUntil-.13f,dashUntil,timer));
            a.run=weight;a.creep=0;a.phase=paceLength*2*PI/3.39f;
            a.tilt=.31f;a.fold=.64f;a.stare=1;a.skitter=weight*.68f;a.cant=personalTilt*11;
            return;
        }
        a.phase=paceLength*PI/CreepStep;
        float caught=watchingBack?1-Ease(.48f,1.31f,timer-catchAt):0;
        a.fold=.38f+.23f*creepBlend+.27f*caught;
        a.tilt=.24f+.49f*caught;a.duck=.31f+.19f*caught;
        a.turn=.09f+.44f*caught;a.cant=personalTilt*(7+14*caught);
        a.stare=watchingBack?1:.73f;
    }
    // During observation, a discovered tail makes a short, nonlethal
    // dash and brakes. A pane response or an open hunt instead commits
    // it to a full charge. Neither plays the stationary scream pose.
    void CatchTail(float distance){
        if(CanStrikeFromTail&&ClearLane(visitor.foot)){ChargeWithoutCall();return;}
        if(watchingBack)return;
        watchingBack=true;catchAt=timer;
        glanceUntil=timer+Dice(2.26f,3.79f);
        if(distance>4.82f&&ClearLane(visitor.foot)){
            caughtRunning=true;
            dashUntil=timer+Clamp((distance-4.28f)/6.1f,.32f,1.06f);
            tailStride=paceLength+.48f;
        }
    }
    void ShadowStep(float dt,float distance,bool away,bool canFollow,bool visible){
        blindFor=away?blindFor+dt:0;
        if(!canFollow||leaningOut)return;
        if(away)restAtEdge=Max(0,restAtEdge-dt);
        if(!away&&visible&&(trailing||creepBlend>.08f||watchingBack)&&(!watchingBack||CanStrikeFromTail)){
            CatchTail(distance);
            if(chapter==Beat.Rush)return;
        }
        if(caughtRunning){
            anchorDirection=Direction(transform.position-visitor.foot);
            float speed=6.75f*Ease(0,.13f,timer-catchAt)*(1-Ease(dashUntil-.14f,dashUntil,timer));
            float stride=Min(distance-4.26f,dt*speed);
            if(stride>0)March(transform.position,stride);
            Footfall(dt,true);
            if(timer>=dashUntil||distance<4.27f){
                caughtRunning=false;creepBlend=0;tailStride=paceLength+.48f;
            }
            return;
        }
        if(blindFor>.22f)watchingBack=false;
        if(trailing&&CanStrikeFromTail&&tailStop>4.23f)tailStop=Dice(3.48f,4.06f);
        float limit=trailing?tailStop:band<2?11.75f:noticed<2?9.4f:6.15f;
        bool move=blindFor>(trailing?.1f:.36f)&&distance>limit&&restAtEdge<=0;
        creepBlend=MoveTowards(creepBlend,move?1:0,dt*(move?3.7f:7.3f));
        if(move){
            if(trailing){
                float pulling=Max(0,V.Dot(velocity,Direction(transform.position-visitor.foot)));
                float speed=Min(5.3f,1.58f+Min(1.42f,(distance-limit)*.245f)+.79f*pulling);
                FollowUnseen(Min(distance-limit,dt*speed*creepBlend));
            }else EdgeWalk(distance,limit,dt);
            Footfall(dt,false);
        }
        if(away||watchingBack)anchorDirection=Direction(V.RotateTowards(anchorDirection,
            Direction(transform.position-visitor.foot),dt*4.1f,0));
        shadowHold=away&&distance<limit+.22f?shadowHold+dt:0;
        if(trailing&&CanStrikeFromTail&&away&&nightAge>turningUntil&&distance<=4.25f&&shadowHold>.12f&&ClearLane(visitor.foot)){
            StartGroundAttack(false);return;
        }
        if(watchingBack&&timer>glanceUntil&&visible){Leave();return;}
        if(trailing&&(timer>26||distance>29))Leave();
    }
}
