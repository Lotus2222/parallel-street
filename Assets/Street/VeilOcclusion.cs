using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Walk {
    // Far courts are surveyed in separate 3.9 m squares. Never use street
    // height to fill a gap, even between two apparently adjacent marks.
    readonly Dictionary<V,FloorStrip> remoteFooting=new Dictionary<V,FloorStrip>();
    FloorStrip shiftDeck;
    SignalTrolley eveningBus;
    V shiftGoal;
    bool platformShift,shiftPlanned,shiftEnded;
    float concealedFor,shiftDeadline,shiftDistance;
    static bool Platform(Site s)=>s.place=="shelter"||s.place=="stop sign";
    // Road to body centre .51 m, swept half-width 1.39 m including
    // overhang on the bend, then the actor's own clearance.
    static bool BehindCurb(V p)=>p.z>SignalTrolley.Road(p.x)+2.49f;
    static bool SafePlatformSite(Site s)=>!Platform(s)||BehindCurb(s.foot);
    bool BusNear(Site s,float before,float after){
        if(World!=3||!Platform(s)||intent>=Intent.Far)return false;
        if(!eveningBus)eveningBus=dusk.GetComponentInChildren<SignalTrolley>();
        if(!eveningBus||!eveningBus.isActiveAndEnabled)return false;
        float x=eveningBus.transform.InverseTransformPoint(s.foot).x;
        return x>=-before&&x<=after;
    }
    float PlatformWeight(Site s)=>BusNear(s,17,4)?(s.place=="shelter"?12:9):0;
    bool Screened(V at){
        if(!AlignedDepth)return false;
        var p=sampleView.MultiplyPoint3x4(at+V.up*1.12f);
        // Being out of the captured rectangle is never evidence of cover.
        float halfHeight=(p.z-1.5f)*sampleFov;
        if(Abs(p.x)+1.5f>halfHeight*sampleAspect||Abs(p.y)+1.5f>halfHeight)return false;
        return BehindCover(at);
    }
    bool CoveredPlatform(Site s)=>BusNear(s,4.7f,4.7f)&&Screened(s.foot);
    bool TryWaitAtStop(){
        if(!BusNear(visitor,16,4.7f))return false;
        if(CoveredPlatform(visitor)){Enter();return true;}
        // Let an arriving trolley cross the line of sight. A partial mask
        // or a player who walks away never authorises a visible entry.
        return timer<3.8f&&!Outside(visitor);
    }
    void BeginOcclusionStudy(){
        shiftDeck=null;shiftPlanned=shiftEnded=false;
        shiftDistance=concealedFor=shiftDeadline=0;
        platformShift=World==3&&Platform(visitor);
        if(visitor.window||visitor.overhead||intent>=Intent.Far||Refuge(World))return;
        if(beyondRail)return;
        if(platformShift)remoteFooting.TryGetValue(visitor.foot,out shiftDeck);
        else if(visitor.foot.z<50.88f&&visitor.foot.z> -12.84f)shiftDeck=Ground;
    }
    bool HoldForCover()=>chapter==Beat.Watch&&shiftDeadline>timer&&!Outside(visitor);
    bool ShiftFloor(ref V p){
        if(shiftDeck.Space(p)<58||platformShift&&!BehindCurb(p))return false;
        p.y=shiftDeck.Height(p);
        return true;
    }
    bool ShiftLane(V from,ref V goal){
        int count=Max(1,CeilToInt(Flat(goal-from).magnitude/.045f));
        var prev=from;
        for(int i=1;i<=count;i++){
            var p=V.Lerp(from,goal,i/(float)count);
            if(!ShiftFloor(ref p)||Abs(p.y-prev.y)>.095f)return false;
            prev=p;
        }
        goal=prev;
        return Sweep(from,goal,.395f)&&Unoccupied(goal,.43f);
    }
    bool PlanShift(float limit){
        var at=visitor.foot;
        float best=-100;
        if(!platformShift){
            var choices=edges?[World];
            if(choices==null)return false;
            foreach(var s in choices){
                var p=s.foot;
                if(s.window||s.overhead||p.z< -12.8f||p.z>50.8f||at.x*p.x<0)continue;
                float span=Flat(at-p).magnitude,range=Flat(p-transform.position).magnitude;
                if(span<.42f||span>5.6f||range<limit||range>Flat(at-transform.position).magnitude+.45f)continue;
                float score=Min(s.weight,5)-Abs(span-2.4f)-Abs(p.x-at.x)*.7f;
                if(score<=best||!ShiftLane(at,ref p))continue;
                best=score;shiftGoal=p;
            }
            if(best>-100)return true;
        }
        // The shelter post and the kerb interrupt the straight line to the
        // sign. Probe only the connected patch, favour a sideways correction.
        V right=V.Cross(V.up,Direction(at-eye.transform.position));
        for(int i=0;i<24;i++){
            V dir=Quaternion.Euler(0,i*15,0)*V.right;
            for(float d=.81f;d>.3f;d-=.09f){
                V p=at+dir*d;
                float score=d*(1+.8f*Abs(V.Dot(right,dir)));
                if(score<=best)break;
                if(!platformShift&&(Flat(p-transform.position).magnitude<limit||
                    shiftDeck.Space(p+dir*.87f)>46))continue;
                if(!ShiftLane(at,ref p))continue;
                best=score;shiftGoal=p;break;
            }
        }
        return best>-100;
    }
    void TickOcclusionStudy(float dt,bool visible){
        if(shiftDeck==null||shiftEnded||dt<=0)return;
        if(visible||Outside(visitor)){
            concealedFor=0;
            if(shiftDeadline>0){
                shiftEnded=true;
                shiftDeadline=visible&&shiftDistance>.08f?Min(shiftDeadline,timer+1.65f):0;
            }
            return;
        }
        if(!platformShift&&(!encountered||visibleTime<.32f||band==0))return;
        if(shiftDeadline>0&&timer>=shiftDeadline){shiftEnded=true;return;}
        if(!AlignedDepth||dt>.12f)return;
        var at=visitor.foot;
        if(platformShift&&!BusNear(visitor,4.7f,4.7f)||!Screened(at)){
            concealedFor=0;return;
        }
        concealedFor+=dt;
        if(concealedFor<.26f)return;
        float limit=band<2?14.25f:noticed<2?11.2f:7.4f;
        if(!shiftPlanned){
            shiftPlanned=true;
            if(!PlanShift(limit)){shiftEnded=true;return;}
        }
        float left=Flat(shiftGoal-at).magnitude;
        if(left<.003f)return;
        float speed=(platformShift?.45f:.86f)*Ease(.26f,.8f,concealedFor)*Sqrt(Clamp01(left/.22f));
        V next=V.MoveTowards(at,shiftGoal,Min(.045f,speed*dt));
        if(!ShiftFloor(ref next)||Abs(next.y-at.y)>.095f||!Screened(next)||
           !platformShift&&Flat(next-transform.position).magnitude<limit||
           !Sweep(at,next,.395f)||!Unoccupied(next,.43f))return;
        float moved=Flat(next-at).magnitude;
        visitor.foot=next;paceLength+=moved;shiftDistance+=moved;
        if(shiftDeadline<=0&&shiftDistance>.018f)shiftDeadline=timer+(platformShift?13.5f:3.6f);
        creepBlend=Max(creepBlend,Min(1,moved/(dt*.83f)));
        onEdge=false;
        anchorDirection=Direction(V.RotateTowards(anchorDirection,Direction(transform.position-next),dt*.7f,0));
    }

    // Called by the in-player proof after Reset(3,51.4f). Use real depth
    // readbacks, then take the bus away during the move and demand a stop.
    bool ProofTrolleyShift(){
        if(!veilTest||World!=3)return false;
        var bus=dusk.GetComponentInChildren<SignalTrolley>();
        if(!bus)return false;
        foreach(var s in haunts[3]){
            if(s.place!="shelter"||!SafePlatformSite(s))continue;
            visitor=s;eye.transform.rotation=Quaternion.LookRotation(s.Look-eye.transform.position,V.up);
            bus.Animate(20);VeilRender();
            if(!CoveredPlatform(s))continue;
            Enter();
            for(int i=0;i<38;i++){
                if(i%3==0)VeilRender();
                V from=visitor.foot;
                TickVeil(1f/30);
                if(Flat(visitor.foot-from).magnitude>.016f||!BehindCurb(visitor.foot))return false;
            }
            V after=visitor.foot;
            bus.Animate(30);VeilRender();
            bool revealed=Glimpse(visitor);
            for(int i=0;i<4;i++)TickVeil(1f/30);
            Debug.Log($"VEIL platform shifted {shiftDistance:F3} m revealed {revealed} at {after}");
            return revealed&&shiftDistance>.12f&&visitor.foot==after&&chapter==Beat.Watch;
        }
        return false;
    }
}
