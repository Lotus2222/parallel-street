using UnityEngine;
using static UnityEngine.Mathf;

public partial class Walk {
    enum PaneAct { Still, Avert, Lower }
    PaneAct paneAct;
    float hesitation,avert,paneSide,edgeTime,returnAt,paneHoldUntil,lowPeek;
    bool caughtPeek;

    void BeginEavesdrop(){
        paneAct=PaneAct.Still;
        avert=paneSide=edgeTime=paneHoldUntil=lowPeek=0;
        returnAt=-1;caughtPeek=false;
        if(!visitor.window||intent>=Intent.Far||Refuge(World))return;
        hesitation=Dice(.46f,.63f);
        float roll=Dice(0,1);
        if(roll<(noticed==0?.33f:.51f))paneAct=PaneAct.Avert;
        else if(noticed>0&&visitor.pose!=6&&roll>.82f)paneAct=PaneAct.Lower;
    }

    // A look can interrupt the actor once. Neither the turn nor the second
    // peek starts another encounter or changes the recognition clock.
    void TickEavesdrop(float dt,bool visible){
        if(!recognised||!visitor.window||paneAct==PaneAct.Still||caughtPeek)return;
        float elapsed=timer-recognitionTime-hesitation;
        if(elapsed<=0)return;
        if(paneSide==0){
            // A step to see around a post takes precedence over a new gesture.
            if(hasStepped||!room){paneAct=PaneAct.Still;return;}
            Vector3 view=room.InverseTransformPoint(eye.transform.position);
            Vector3 head=room.InverseTransformPoint(puppet.Crown);
            paneSide=Abs(view.x-head.x)<.45f?Sign(personalTilt):Sign(head.x-view.x);
            if(paneAct==PaneAct.Lower){
                // Project onto the real sill from this eye height. Leave a
                // sliver of mask above it on the return, even on upper floors.
                float above=head.y-head.z*view.y/Max(1,view.z);
                if(above<.44f){paneAct=PaneAct.Still;return;}
                lowPeek=Clamp((above-.21f)/1.58f,.14f,.68f);
            }
        }
        if(paneAct==PaneAct.Lower){
            // Keep using the same crouch as emergence/withdrawal. Leave()
            // picks up the exact current pose if the player moves away.
            float down=Min(1,lowPeek+.31f);
            foldAway=down*Ease(0,.81f,elapsed)-(down-lowPeek)*Ease(1.04f,1.87f,elapsed);
            return;
        }
        float angle=Vector3.Angle(eye.transform.forward,puppet.Crown-eye.transform.position);
        if(returnAt<0){
            avert=Ease(0,.96f,elapsed);
            edgeTime=visible&&avert>=1&&angle>11?edgeTime+dt:0;
            if(edgeTime<.13f)return;
            returnAt=timer;
            paneHoldUntil=timer+1.18f;
        }
        // Glance back just once. A quick re-centre catches the neck halfway
        // through the movement, with the shoulders still turned into the room.
        if(visible&&angle<7.5f&&avert>.06f&&avert<.97f){
            caughtPeek=true;
            paneHoldUntil=timer+.74f;
            return;
        }
        avert=1-Ease(0,1.05f,timer-returnAt);
    }

    bool HoldWindow()=>visitor.window&&recognised&&timer<Min(withdrawAt+.94f,paneHoldUntil);
}
