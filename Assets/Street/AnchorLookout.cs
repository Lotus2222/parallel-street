using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    // Evidence comes from the current street only. A pan is not a check
    // over the shoulder until the walker has turned away and back again.
    V guardPoint,checkAxis,checkPosition,previousBearing;
    float turningUntil;
    float sentryTime,checkWindow,travelDuringCheck,repeatLook;
    bool turnedRound;
    bool HoldingEnd=>sentryTime>=5.6f;
    bool CheckingBack=>repeatLook>0;
    bool Guarded=>HoldingEnd||CheckingBack;
    float paneAttention,paneThreshold,paneRetry,paneLapse;
    bool markPane;
    bool StudyingPane=>chapter==Beat.Wait&&markPane&&vacantRoom&&sinceHidden<32&&afterTravel<=0;
    void ClearLookout(){
        hookDelay=0;
        sentryTime=checkWindow=travelDuringCheck=repeatLook=0;
        turnedRound=markPane=false;checkAxis=previousBearing=default;turningUntil=0;
        guardPoint=checkPosition=transform.position;
        paneAttention=paneLapse=paneRetry=0;
    }
    void ReadLookout(float dt){
        V here=transform.position;
        V forward=Direction(eye.transform.forward);
        if(previousBearing!=default&&V.Dot(previousBearing,forward)<Cos(Min(.83f,dt*1.5f)))
            turningUntil=nightAge+.16f;
        previousBearing=forward;
        bool end=(here.z< -8.6f&&forward.z>.65f)||(here.z>46.5f&&forward.z<-.65f);
        if(Flat(here-guardPoint).sqrMagnitude>1.82f){
            guardPoint=here;sentryTime=0;
        }
        sentryTime=Clamp(sentryTime+dt*(end?1:-1.9f),0,14);
        repeatLook=Max(0,repeatLook-dt);
        checkWindow-=dt;
        if(checkAxis==default||checkWindow<0&&!turnedRound){
            checkAxis=forward;checkWindow=6;travelDuringCheck=0;
        }
        travelDuringCheck+=Min(Flat(here-checkPosition).magnitude,dt*4.8f);
        checkPosition=here;
        float dot=V.Dot(checkAxis,forward);
        if(turnedRound){
            if(checkWindow<0||dot>.64f){
                if(dot>.64f&&travelDuringCheck>.51f)repeatLook=9;
                turnedRound=false;checkWindow=-1;
            }
        }else if(dot<-.50f){
            turnedRound=true;checkWindow=4.2f;
        }
    }
    // Keep the location of an empty pane. The unmodified facade's
    // depth distinguishes a real watch from a wall in front of it.
    void RememberPane(){
        markPane=recognised||visibleTime>.43f;
        paneAttention=paneLapse=paneRetry=0;
        paneThreshold=Clamp(Flat(visitor.foot-transform.position).magnitude*.21f+2.7f,5.1f,10.4f)+Dice(.4f,1.8f);
    }
    bool WatchVacancy(float dt){
        if(!StudyingPane||Refuge(World))return false;
        V pane=vacantPane.foot+V.up*Min(1.04f,vacantPane.rise*.56f);
        V toward=pane-eye.transform.position;
        V screen=eye.WorldToViewportPoint(pane);
        float radial=Pow((screen.x-.5f)*eye.aspect,2)+Pow(screen.y-.5f,2);
        float radius=Clamp(.032f+Max(vacantPane.span,vacantPane.rise)*.5f/Max(screen.z,1),.047f,.102f);
        bool looking=screen.z>1&&radial<radius*radius&&AlignedDepth&&
            (Exposed(pane-toward.normalized*.3f,.115f)>=3||Exposed(pane-toward.normalized*.3f-V.up*.21f,.1f)>=3);
        if(!looking){
            paneLapse+=dt;
            if(paneLapse>.24f)paneAttention=0;
            return false;
        }
        paneLapse=0;paneAttention+=dt;
        if(paneAttention<paneThreshold||sinceHidden<paneRetry)return false;
        paneRetry=sinceHidden+.58f;
        // Looking into the empty opening invites one real attack, even
        // on the first encounter. Travel cancels it.
        if(TryTail(true)||paneAttention>paneThreshold+1.8f&&TryDrop(true)){
            markPane=false;
            return true;
        }
        return false;
    }
    bool TryCounter(){
        if(!Guarded)return false;
        if(!MayHunt){
            return CheckingBack&&noticed>0&&band>0&&lastPlace!="shadow"&&TryTail();
        }
        if(HoldingEnd)return TryDrop()||TryCorner();
        if(lastPlace!="shadow"&&TryTail())return true;
        if(TryDrop()||TryCorner())return true;
        return false;
    }

    // Cover entries elsewhere in the street can retrace their route.
    bool fromEdge;
    V edgeOrigin;
    bool EdgeHidden(V p){
        // The body leans toward the lane. Test its entire near side
        // against the actual horizontal frustum, also with wide lenses.
        V q=eye.transform.InverseTransformPoint(p+V.up*1.1f);
        float side=Tan(eye.fieldOfView*Deg2Rad*.5f)*eye.aspect;
        return Abs(q.x)-Max(0,q.z)*side>.473f*Sqrt(1+side*side)||Concealed(p);
    }
}