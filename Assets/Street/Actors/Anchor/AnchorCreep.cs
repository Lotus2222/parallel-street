using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    float spiderWeight,spiderStep;
    bool creepingLow;
    bool EnoughRoom(V p,V forward){
        if(Headroom==null||Ground.Space(p)<79)return false;
        for(int j=-1;j<=1;j++){
            V foot=p+forward*(j*.638f);
            if(Ground.Space(foot)<65||!Headroom.Open(foot,.54f,.225f,1.251f))return false;
        }
        return true;
    }
    void SpiderBlend(float dt){
        float moved=Max(0,paceLength-lastSpiderDistance);
        lastSpiderDistance=paceLength;
        bool run=chapter==Beat.Rush;
        bool stalking=trailing||watchingBack||chapter==Beat.Threat&&!inRecess&&!airborne;
        bool possible=StreetBody&&!airborne&&!leaningOut&&!emerging&&!provokedAtCloseRange&&turnBeforeRush<=0;
        bool wants=run?chase==Chase.Low||quietCharge&&creepingLow||creepingLow&&chase==Chase.Drive:
                    stalking&&creepingLow&&!called;
        float d=Flat(transform.position-visitor.foot).magnitude;
        bool usable=possible&&wants&&d>(run?3.45f:3.1f)&&EnoughRoom(visitor.foot,anchorDirection);
        spiderWeight=MoveTowards(spiderWeight,usable?1:0,dt*(usable?(run?4.82f:2.78f):5.73f));
        if(moved<2)spiderStep+=moved*2*PI/(run?2.32f:1.34f);
    }
    float lastSpiderDistance;
    void LowShape(ref HollowBody.Action a){
        if(spiderWeight<.001f||a.window||a.aloft||leaningOut)return;
        a.crawl=SmoothStep(0,1,spiderWeight)*(1-a.extend);
        a.climbPhase=spiderStep;
        a.torque=personalTilt*Lerp(158,67,a.run);
    }

    // Each rail is a continuous, near-horizontal underside in the actual
    // render mesh survey. A wire or an isolated lintel cannot support a gait.
    V soffitFrom,soffitTo;
    float soffitTravel,soffitLength,soffitDwell;
    bool skitterBack;
    bool FindUnderside(out V a,out V b){
        a=b=default;
        if(!AlignedDepth||!Snapshot||Headroom==null||InMoor)return false;
        V here=eye.transform.position;
        float best=0;
        for(int col=8;col<=56;col++){
            float x=col*.2f-6.3f;
            int start=0;float lo=0,hi=0;
            for(int row=2;row<=328;row++){
                float z=.2f*row-13.9f;
                float h=Headroom.Underside(col,row);
                if(h< -20||row==328||start>0&&(h<hi-.216f||h>lo+.216f)){
                    if(start>0&&row-start>=16){
                        // Start on the far end of the canopy, even if it is
                        // behind the listener. Do not crawl away from them.
                        int dir=(start+row-1)*.1f-13.9f>=here.z?1:-1;
                        float near=dir==1?start:row-1,far=dir==1?row-1:start;
                        V begin=new V(x,hi-.015f,far*.2f-13.9f-dir*1.025f);
                        V end=new V(x,hi-.015f,near*.2f-13.9f+dir*1.064f);
                        // Stop just inside the near lip or at the first
                        // visible bay if a wall hides the near end.
                        V along=V.forward*dir;
                        float lane=V.Dot(begin-end,along);
                        if(lane>1.04f){
                            float depth=V.Dot(here-end,along);
                            end+=along*Clamp(depth+1.03f,0,lane-1.04f);
                        }
                        float distance=V.Distance(end,here);
                        float score=17-Abs(distance-8)-.53f*Abs(x);
                        if(score+5>best&&distance>3.24f&&distance<17&&CanReach(Figure(begin,19,"soffit",0))){
                            bool Hidden(V p){
                                for(int t=-1;t<=1;t++)for(int j=0;j<3;j++)
                                    if(InSight(p+V.right*(t*.44f)-V.up*(.19f+.39f*j)))return false;
                                return true;
                            }
                            if(Hidden(begin)&&Hidden(begin-along*.89f)&&Hidden(begin+along*.91f)){
                                for(V bay=end;V.Dot(begin-bay,along)>.79f;bay+=along*.43f){
                                    V reveal=bay-along*.74f-V.up*.65f;
                                    V axis=(reveal-here).normalized;
                                    float dot=V.Dot(axis,eye.transform.forward);
                                    bool seen=Exposed(reveal,.135f)>=3;
                                    if(!seen&&(dot>.73f||dot<-.65f||distance>10.9f))continue;
                                    if(!Headroom.ClearRay(here,reveal))continue;
                                    float value=score+(seen?5:dot)-Abs(bay.z-end.z)*.6f;
                                    if(value>best){a=begin;b=bay;best=value;}
                                    break;
                                }
                            }
                        }
                    }
                    start=0;
                }
                if(h< -20)continue;
                if(start==0){start=row;hi=lo=h;}
                lo=Min(lo,h);hi=Max(hi,h);
            }
        }
        return best>0;
    }
    bool TryCling(){
        if(Refuge(World)||afterTravel>0||quiet<Grace||!FindUnderside(out soffitFrom,out soffitTo))return false;
        soffitLength=V.Distance(soffitFrom,soffitTo);
        if(soffitLength<.76f)return false;
        visitor=Figure(soffitFrom,19,"soffit",1);visitor.overhead=true;
        intent=Intent.Observe;
        BeginStudy();markPane=false;doorPending=false;
        olderFoot=lastFoot;olderMap=lastMap;lastMap=World;lastFoot=visitor.foot;
        lastPlace=visitor.place;previousPane=false;
        chapter=Beat.Soffit;
        timer=bodyClock=focusTime=visibleTime=lostFor=soffitTravel=0;
        recognised=skitterBack=encountered=tracked=false;
        anchorDirection=Direction(soffitTo-soffitFrom);
        soffitDwell=Dice(1.96f,3.58f);
        ForgetCall();
        phaseChoice=Dice(0,1);
        // Give the player a chance to turn toward an offscreen crawler.
        if(phaseChoice<.63f||!InSight(soffitTo-V.up*.61f)){
            listening=Listening.Waiting;breathAt=.16f+Min(.83f,soffitLength*.17f);
        }
        ClingPose();
        return true;
    }
    void ClingPose(){
        visitor.foot=V.Lerp(soffitFrom,soffitTo,soffitTravel/soffitLength);
        var a=Gesture(visitor,bodyClock);
        tenant.rotation=Q.LookRotation(anchorDirection,V.down);
        a.aloft=true;a.grade=0;a.stare=1;a.crawl=1;
        a.climbPhase=soffitTravel*2*PI/1.34f;
        a.call=ThroatOpen;
        puppet.Perform(a);
    }
    void ClingTick(float dt){
        float speed=.73f+.27f*Sin(bodyClock*4.03f);
        if(soffitTravel<=.01f&&skitterBack&&lostFor<.16f&&timer>15){
            // The observer moved around the column. Search for the
            // lip again instead of staying frozen on an exposed beam.
            skitterBack=false;soffitDwell=1.35f;recognitionTime=timer;
        }
        if(HoldingEnd&&AgainstEnd)skitterBack=true;
        if(!skitterBack){
            soffitTravel=Min(soffitLength,soffitTravel+speed*dt);
            if(soffitTravel>=soffitLength)soffitDwell-=dt;
            if(soffitDwell<=0||recognised&&timer-recognitionTime>1.38f)skitterBack=true;
        }else soffitTravel=Max(0,soffitTravel-dt*1.48f);
        ClingPose();
        V gaze=puppet.Face-eye.transform.position;
        bool visible=AlignedDepth&&Exposed(puppet.Crown-gaze.normalized*.205f,.094f)>=3;
        bool fixedLook=visible&&V.Angle(gaze,eye.transform.forward)<8.3f&&dt<.13f&&
            V.Angle(lastGaze,eye.transform.forward)<dt*21;
        lastGaze=eye.transform.forward;
        if(visible){visibleTime+=dt;lostFor=0;encountered=true;}else lostFor+=dt;
        focusTime=fixedLook?focusTime+dt:0;
        if(!recognised&&focusTime>=.86f)RegisterLook();
        AnswerLook(fixedLook,dt);
        // A player who has changed position may now see the old hiding
        // spot. Keep the single body there until it is fully occluded.
        if((skitterBack&&soffitTravel<=0||timer>14)&&lostFor>.245f&&
           AlignedDepth&&!InSight(puppet.Chest)&&!InSight(puppet.Hand(0))&&!InSight(puppet.Hand(1))){
            NoteLocation();VeilWait(RestFromVisit());
        }
    }
}
