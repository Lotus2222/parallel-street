using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using Cry=SummerSound.Cry;
using static UnityEngine.Mathf;

public partial class Walk {
    V gripStart,impactAxis;
    Q caughtView;
    float caughtLens,fallSide;
    bool slammed;
    enum Chase { None, Drive, Hook, Stutter, Low }
    Chase chase,previousChase;
    bool hooking,strikeSpent;
    float checkAt,cutSign,accent,bankWeight;
    V hookGoal;
    void BeginRun(){
        chapter=Beat.Rush;timer=paceLength=0;holdClock=0;
        tailStride=.49f;stepGap=0;
        hookGoal=visitor.foot;
        hooking=strikeSpent=false;bankWeight=0;
        float d=Flat(transform.position-visitor.foot).magnitude;
        checkAt=Dice(.31f,.64f);cutSign=Dice(0,1)<.5f?-1:1;
        accent=Dice(.72f,1);
        float r=Dice(0,1);
        // Choose late, at launch. A runner invites a cut across their line.
        float sidestep=Abs(V.Dot(velocity,V.Cross(V.up,Direction(transform.position-visitor.foot))));
        chase=d>4.35f&&(r<.28f||sidestep>1.28f)?Chase.Hook:
            d>5.15f&&r<.5f?Chase.Stutter:r>.74f?Chase.Low:Chase.Drive;
        if(chase==Chase.Stutter&&d<8)checkAt=Dice(.18f,.29f);
        if(chase==previousChase&&Dice(0,1)<.82f)chase=chase==Chase.Low?Chase.Drive:Chase.Low;
        if(chase==Chase.Hook){
            V to=Direction(transform.position-visitor.foot);
            V right=V.Cross(V.up,to);
            if(Abs(V.Dot(right,velocity))>.9f)cutSign=Sign(V.Dot(right,velocity));
            for(int i=0;i<4;i++){
                V p=visitor.foot+to*Min(4.32f,d*.44f)+right*(cutSign*(i>=2?.9f:1.54f));
                p.y=Ground.Height(p);
                if(Ground.Space(p)>=71&&LaneTo(visitor.foot,p,58)&&ClearLane(p)){
                    hookGoal=p;hooking=true;break;
                }
                cutSign=-cutSign;
            }
            if(!hooking)chase=Chase.Low;
        }
        // Keep the last two strides ambiguous, even at the same distance.
        strikeSpent=Dice(0,1)<(chase==Chase.Low?.65f:chase==Chase.Stutter?.2f:.39f);
        if(provokedAtCloseRange||quietCharge){
            chase=Chase.Drive;hooking=false;strikeSpent=true;
        }
        previousChase=chase;
    }
    bool SpringAt(V forward,float d){
        if(strikeSpent||spiderWeight>.32f||timer<.095f||hooking||chase==Chase.Stutter&&timer<checkAt+.32f||d<2.5f||d>3.78f||!MayHunt)return false;
        strikeSpent=true;
        // The last bound can miss. Stop short of the player's centre, retain
        // a real collision test and never grab a player during flight.
        if(Ground.Space(visitor.foot)<70||V.Dot(velocity,forward)<-1.5f)return false;
        V landing=visitor.foot+forward*(d-.964f);
        if(Ground.Space(landing)<68||!LaneTo(visitor.foot,landing,56))return false;
        landing.y=Ground.Height(landing);
        var jump=new Flight{kind=Passage.Spring,from=visitor.foot,to=landing,
                         arch=Dice(.27f,.41f),time=Clamp((d-.96f)/6.4f,.29f,.41f)};
        if(!SafeArc(jump))return false;
        chapter=Beat.Leap;launchAt=.048f;flightTime=0;flight=jump;tiltInAir=cutSign*.44f;
        return true;
    }
    void Pursue(float dt){
        V delta=Flat(transform.position-visitor.foot);
        float d=delta.magnitude;
        V forward=Direction(delta);
        if(SpringAt(forward,d))return;
        float speed=(Lerp(7.22f,8.72f,Urgency)+.85f*Ease(.55f,1.86f,timer))*Lerp(.29f,1,Ease(0,.34f,timer));
        float halt=chase==Chase.Stutter?Ease(checkAt-.14f,checkAt,timer)*(1-Ease(checkAt+.16f,checkAt+.35f,timer)):0;
        speed*=1-.94f*halt;
        if(chase==Chase.Low)speed*=.94f+.155f*Sin(timer*14);
        if(hooking&&(Flat(hookGoal-visitor.foot).magnitude<.29f||d<4.24f||timer>1.24f))hooking=false;
        bankWeight=MoveTowards(bankWeight,hooking?cutSign:0,dt*5.1f);
        float travel=Min(Max(0,d-.91f),dt*speed);
        if(d<2.45f)travel=Min(travel,dt*4.58f);
        if(hooking)travel=Min(travel,Flat(hookGoal-visitor.foot).magnitude);
        if(travel>.0001f&&!March(hooking?hookGoal:transform.position,travel)){
            hooking=false;holdClock+=dt;
            if(holdClock>.34f){
                called=false;Leave();turnAmount=1;
                rest=Max(rest,Dice(10,22));sound.StopPursuit();return;
            }
        }else holdClock=0;
        if(quietCharge)Footfall(dt,true);
        V foot=visitor.foot;
        forward=Direction(transform.position-foot);
        V bearing=hooking?Direction(hookGoal-foot):forward;
        anchorDirection=Direction(V.RotateTowards(anchorDirection,bearing,dt*8,0));
        float left=Flat(transform.position-foot).magnitude;
        var a=Gesture(visitor,bodyClock);
        a.raise=1;a.phase=paceLength*(2*PI/3.39f);
        a.run=Ease(0,.24f,timer)*(1-.92f*halt);
        a.coil=Max(.72f*halt,.51f*LandingBend);
        if(planted&&landResponse==Landing.Flow)a.coil=Max(a.coil,.28f*(1-Ease(0,.22f,timer)));
        a.skitter=chase==Chase.Low?accent:chase==Chase.Hook?.47f:0;
        a.bank=bankWeight*.67f+cutSign*halt*.56f;
        a.extend=1-Ease(.91f,2.56f,left);
        a.call=quietCharge?0:1-Ease(.25f,1.6f,timer);
        a.hold=eye.transform.position;
        LowShape(ref a);puppet.Perform(a);
        if(left<=1.015f){
            if(!TouchLane(foot)){Leave();return;}
            // A collision ends the chase, not a timeout on an animation.
            if(Physics.Linecast(foot+V.up*1.35f,eye.transform.position,
               out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.collider!=body){
                Leave();return;
            }
            impactAxis=forward;anchorDirection=impactAxis;
            gripStart=eye.transform.position;caughtView=eye.transform.rotation;
            caughtLens=eye.fieldOfView;fallSide=visitor.flip?1:-1;slammed=false;
            chapter=Beat.Torn;timer=0;
            velocity=V.zero;gravity=0;pace=0;jumping=false;ResetTravel();
            sound.SilenceShoes();
        }
    }
    void Seizure(){
        float t=timer;
        if(t>=2.36f){
            ResetTravel();Place(start,angle.y,angle.x);SetBaseLens();
            quiet=0;ResetPrelude();ForgetVeil();return;
        }
        if(hookGrip){InvertedSeizure();return;}
        V baseP=visitor.foot;
        var head=eye.transform;
        V right=V.Cross(V.up,impactAxis)*fallSide;
        float grab=Ease(0,.23f,t);
        float lift=Ease(.12f,.64f,t);
        float strike=Ease(.71f,.98f,t);
        float drop=Clamp01((t-.94f)/.53f);
        float impact=Max(0,t-1.47f);
        float bounce=.078f*Exp(-impact*9)*Abs(Sin(impact*24));
        float collapse=Ease(.97f,1.36f,t);
        float roll=fallSide*(grab*6-13*lift+34*strike+49*Ease(1.04f,1.49f,t)+bounce*47);
        float shake=Sin(61*t)*(.007f*grab*(1-strike)+bounce*.18f);
        V pin=baseP+impactAxis*(1.012f-.047f*lift+.299f*strike)+right*(.035f*lift-.16f*strike)+V.up*(1.538f+.494f*lift-.24f*strike+shake);
        V view=V.Lerp(gripStart,pin,grab);
        V floor=baseP+impactAxis*1.72f-right*.194f;
        if(Ground.Space(floor)<23)floor=transform.position;
        floor.y=Ground.Height(floor)+.179f+bounce;
        view=V.Lerp(gripStart,V.Lerp(view,floor,drop*drop),ForcedMotion);
        // Keep the eye on the walkable side of walls, railings and the bike.
        V origin=transform.position+V.up*Clamp(view.y-transform.position.y,.18f,1.71f);
        V cast=view-origin;
        if(cast.sqrMagnitude>.01f&&Physics.SphereCast(origin,.096f,cast.normalized,out var hit,cast.magnitude,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.collider!=body)
            view=origin+cast.normalized*Max(0,hit.distance-.04f);
        Vector3 toEye=view-baseP;
        float reach=Flat(toEye).magnitude;
        if(reach<.89f)view+=impactAxis*(.89f-reach);
        head.position=view;
        var a=Gesture(visitor,bodyClock);
        a.raise=1;a.extend=1-collapse;a.capture=grab*(1-collapse);
        a.call=Ease(.16f,.57f,t)*(1-Ease(.84f,1.09f,t));
        a.force=Ease(.72f,1.01f,t)*(1-Ease(1.29f,1.91f,t));
        a.hold=view;a.look=view;
        puppet.Perform(a);
        V target=puppet.Face+V.down*(.046f+.079f*(1-lift)+.38f*drop)+right*(shake+.13f*strike-.097f*drop);
        head.rotation=Q.Slerp(caughtView,Q.LookRotation(target-view),grab*ForcedMotion)*Q.Euler(0,0,roll*ForcedMotion);
        eye.fieldOfView=Lerp(caughtLens,Lerp(caughtLens,61,grab)+2*strike-4*drop,ForcedMotion);
        puppet.Resist(head,grab*(1-Ease(.84f,1.13f,t)),t);
        if(!slammed&&t>=.665f){
            slammed=true;sound.Utter(Cry.Seize,puppet.Hand(1),.94f);
        }
    }
}
public partial class SummerSound {
    public void SilenceShoes(){
        foreach(var shoe in shoes)if(shoe)shoe.Stop();
        distance=0;
    }
}
