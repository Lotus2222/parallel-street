using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    V exitGoal;
    float exitRetry,exitDelay;
    FloorStrip exitDeck;
    bool slipping;
    void StartExit(){
        leavingLow=inRecess;inRecess=false;planted=false;
        flight=default;slipping=false;exitRetry=paceLength=0;
        trailing=false;watchingBack=false;
        exitDelay=Dice(.16f,.53f);
        exitDeck=null;
        if(visitor.window)return;
        if(visitor.foot.z>52){
            exitDeck=shiftDeck;
            if(exitDeck==null)remoteFooting.TryGetValue(visitor.foot,out exitDeck);
        }else if(visitor.foot.z<51.7f)exitDeck=Ground;
    }
    bool ShelterAcross(V p){
        V startAt=visitor.foot;
        if(exitDeck==null||exitDeck.Space(p)<62||platformShift&&!BehindCurb(p))return false;
        if(Flat(p-transform.position).magnitude<Flat(startAt-transform.position).magnitude-.35f)return false;
        p.y=exitDeck.Height(p);
        if(!Concealed(p)||!Unoccupied(p,.44f)||!Sweep(startAt,p,.4f))return false;
        if(exitDeck==Ground&&!LaneTo(startAt,p,59))return false;
        exitGoal=p;return true;
    }
    bool HideNearby(){
        if(!AlignedDepth||exitDeck==null)return false;
        V at=visitor.foot;
        V away=Direction(at-eye.transform.position);
        V across=V.Cross(V.up,away)*(at.x<0?-1:1);
        for(int k=0;k<(exitDeck==Ground?10:3);k++){
            float d=.49f+k*.38f;
            for(int j=0;j<10;j++){
                float angle=j/2*16-6;
                V v=Q.AngleAxis((j%2==0?1:-1)*angle*Sign(at.x),V.up)*across*(j%2==0?1:-1);
                if(ShelterAcross(at+v*d))return true;
            }
        }
        return false;
    }
    bool LastStepToCover(){
        if(!fromEdge||exitDeck!=Ground||!AlignedDepth)return false;
        V here=visitor.foot;
        if(Flat(here-edgeOrigin).sqrMagnitude>1.84f)return false;
        V right=Direction(eye.transform.right)*Sign(V.Dot(eye.transform.right,here-transform.position));
        for(int j=0;j<10;j++)for(int k=0;k<13;k++){
            float direction=k==0?0:(k%2==0?1:-1)*((k+1)/2)*18;
            V p=here+Q.AngleAxis(direction,V.up)*right*(.065f+j*.087f);
            if(Ground.Space(p)<52||Flat(p-transform.position).sqrMagnitude<1.29f)continue;
            p.y=Ground.Height(p);
            if(!EdgeHidden(p)||!Unoccupied(p,.38f)||!LaneTo(here,p,52))continue;
            exitGoal=edgeOrigin=p;return true;
        }
        return false;
    }
    void QuitStreet(float dt){
        if(visitor.window){
            foldAway=Lerp(retreatFrom,1,Ease(.06f,1.16f,timer));WatchPose();return;
        }
        if(leavingLow&&timer<.28f){HoldRecess();return;}
        if(!slipping&&timer>=exitRetry&&timer>exitDelay){
            exitRetry=timer+Dice(.56f,.92f);
            slipping=fromEdge?LastStepToCover():HideNearby();
            if(!slipping&&fromEdge&&exitDeck==Ground&&Flat(edgeOrigin-visitor.foot).sqrMagnitude>.00001f&&
               Flat(edgeOrigin-transform.position).sqrMagnitude>1.35f&&LaneTo(visitor.foot,edgeOrigin,52)){
                exitGoal=edgeOrigin;slipping=true;
            }
            if(!slipping&&fromEdge)slipping=HideNearby();
        }
        float speed=0,side=0;
        if(slipping){
            V at=visitor.foot;
            V dir=Direction(exitGoal-at);
            float left=Flat(exitGoal-at).magnitude;
            speed=Ease(exitDelay,exitDelay+.27f,timer)*Lerp(.22f,1,Ease(.02f,.47f,left));
            V p=V.MoveTowards(at,exitGoal,dt*speed*1.86f);
            p.y=exitDeck.Height(p);
            if(left<.0009f||exitDeck.Space(p)<(fromEdge&&exitGoal==edgeOrigin?52:57)||!Sweep(at,p,.38f)||Flat(p-transform.position).sqrMagnitude<(fromEdge&&exitGoal==edgeOrigin?1.28f:10.24f)){
                slipping=false;exitRetry=timer+.62f;speed=0;
            }else{
                side=V.Dot(V.Cross(V.up,anchorDirection),dir);
                paceLength+=Flat(p-at).magnitude;visitor.foot=p;
            }
        }
        // No safe retreat? Keep the body on its last footing. Being
        // approached can interrupt this state, just as it can a reveal.
        anchorDirection=Direction(V.RotateTowards(anchorDirection,Direction(transform.position-visitor.foot),dt*3.7f,0));
        var a=Gesture(visitor,bodyClock);
        a.phase=paceLength*PI/.465f;
        a.fold=.49f;a.tilt=.24f;a.cant=personalTilt*12;
        a.creep=speed;a.lateral=side;a.stare=1;a.study=true;
        a.coil=leavingLow?.93f*(1-Ease(.28f,.69f,timer)):0;
        puppet.Perform(a);
    }
}
