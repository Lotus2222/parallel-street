using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Walk {
    // Horizontal distance is deliberate: an upper storey right overhead
    // should never qualify as the far side of the street. Use the same rule
    // for side windows, reverse looks and a moving player's pending reveal.
    const float paneRange=18f, paneWithdraw=14.6f, farRange=25f;
    bool PaneInRange(Site s){
        V delta=Flat(s.foot-eye.transform.position);
        float range=delta.magnitude;
        if(range<paneRange||range>71)return false;
        float closing=Max(0,V.Dot(velocity,delta/range));
        return range>=paneRange+closing*1.75f;
    }
    bool TryVistaPane(bool clearOnly=false){
        V origin=eye.transform.position;
        float best=-100;
        Site pick=default;
        float target=clearOnly?38:Dice(31,52);
        foreach(var site in haunts[World]){
            if(!site.window||!PaneInRange(site)||!CanReach(site))continue;
            if(lastMap==World&&Flat(site.foot-lastFoot).sqrMagnitude<36||
                olderMap==World&&Flat(site.foot-olderFoot).sqrMagnitude<9)continue;
            V point=site.foot+V.up*Min(site.rise*.54f,1.04f);
            V ray=point-origin;
            float d=ray.magnitude;
            if(Flat(ray).sqrMagnitude<farRange*farRange||!CanPeer(site,ray))continue;
            V uv=eye.WorldToViewportPoint(point);
            if(uv.z<=0||uv.x<.085f||uv.x>.915f||uv.y<.14f||uv.y>.897f)continue;
            float facing=-V.Dot(ray/d,site.normal);
            float exposure=site.span*facing/d;
            if(clearOnly&&exposure<.014f)continue;
            // Prefer a legible slice of sky-facing glass across the square.
            // Include uphill and side facades when walking away from it.
            float off=Abs(uv.x-.5f)+.6f*Abs(uv.y-.5f);
            float value=site.weight+Min(3,exposure*110)+1.75f*facing+Dice(0,2.1f)
                +(site.foot.z>52?4.6f:0)-.116f*Abs(d-target)-6*Abs(.174f-off);
            if(lastSide==Sign(site.foot.x))value-=1.4f;
            if(value<=best||!Glimpse(site))continue;
            best=value;pick=site;
        }
        if(!pick.window)return false;
        if(pick.pose==6)pick.pose=5;
        visitor=pick;chapter=Beat.Ready;timer=0;
        return true;
    }

    // A remote floor has its own elevation and a small surveyed walkable
    // area. Find a screened starting point and a real sliver of visible
    // head behind a post or parapet, then retrace that same short path.
    bool beyondRail,overParapet;
    V screenedFoot,viewFoot;
    float distantLean,unfold,unfoldTime;
    FloorStrip distantDeck;

    // These two yards are level with the lane. The occupant curls below
    // the coping instead of walking through it or using a window cutout.
    bool BehindParapet(V p){
        if(!AlignedDepth)return false;
        V towards=Direction(eye.transform.position-p),right=V.Cross(V.up,towards);
        for(int j=-1;j<=1;j++){
            V probe=p+right*(.26f*j);
            if(InSight(probe+V.up*.52f)||InSight(probe+towards*.41f+V.up*.65f))return false;
        }
        return true;
    }
    bool TryMateraParapet(){
        if(!InMatera||!AlignedDepth||lastPlace=="parapet"||intent!=Intent.Observe)return false;
        foreach(var s in haunts[World]){
            if(s.place!="parapet"||!CanReach(s))continue;
            V towards=Direction(eye.transform.position-s.foot);
            float range=Flat(eye.transform.position-s.foot).magnitude;
            if(range<6.5f||range>19||Abs(s.foot.x)<3.8f)continue;
            // At a shallow viewing angle move along the real strip of
            // paving so the outside end of the wall still hides the feet.
            for(int j=0;j<=6;j++){
                V p=s.foot-V.forward*(.18f*j*Sign(towards.z));
                if(!DeckPoint(Ground,s,ref p))continue;
                V mask=p+V.up*1.28f+towards*.4f;
                V uv=eye.WorldToViewportPoint(mask);
                if(uv.z<4||uv.x<.1f||uv.x>.9f||uv.y<.15f||uv.y>.85f)continue;
                if(!BehindParapet(p)||Exposed(mask,.12f)<4||!Unoccupied(p,.42f))continue;
                EnterDistant(s,Ground,p,p,0);
                return true;
            }
        }
        return false;
    }
    bool TryFarDeck(){
        if(!AlignedDepth||!Snapshot)return false;
        var choices=haunts[World];
        int n=choices.Count;
        if(n==0)return false;
        int startAt=hauntRandom.Next(n);
        for(int i=0;i<n;i++){
            var s=choices[(i+startAt)%n];
            if(s.window||s.overhead||s.foot.z<=52||!CanReach(s))continue;
            if(lastMap==World&&Flat(s.foot-lastFoot).sqrMagnitude<12)continue;
            V toward=Direction(eye.transform.position-s.foot);
            V right=V.Cross(V.up,toward);
            float d=V.Distance(eye.transform.position,s.foot);
            if(d<21||d>74||!remoteFooting.TryGetValue(s.foot,out var deck))continue;
            V uv=eye.WorldToViewportPoint(s.foot+V.up*1.65f);
            if(uv.z<10||uv.x<.093f||uv.x>.907f||uv.y<.13f||uv.y>.895f)continue;
            if(Platform(s)&&BusNear(s,16,4.7f)){
                visitor=s;chapter=Beat.Ready;timer=0;return true;
            }
            // A parapet changes height along a sloped sightline. Check
            // distinct strips of this deck, not just its authored midpoint.
            for(int row=0;row<5;row++)for(int j=0;j<15;j++){
                float inset=((row+1)/2)*(row%2==0?1:-1)*.46f;
                V point=s.foot+toward*inset+right*((j%2==0?1:-1)*((j+1)/2)*.173f);
                if(!DeckPoint(deck,s,ref point))continue;
                V head=point+V.up*1.86f+toward*.33f;
                if(Exposed(head,.149f)>=4&&LowCover(point)&&Unoccupied(point,.41f)){
                    EnterDistant(s,deck,point,point,0);return true;
                }
                if(!Screened(point))continue;
                for(int sign=-1;sign<=1;sign+=2){
                    V prev=point;
                    for(int k=0;k<11;k++){
                        V to=point+right*(k*.103f*sign);
                        if(!DeckPoint(deck,s,ref to)||Abs(prev.y-to.y)>.081f)break;
                        prev=to;
                        if(InSight(to+toward*.24f+V.up*1.12f))break;
                        V mask=to+right*(.382f*sign)+toward*.421f+V.up*1.71f;
                        if(Exposed(mask,.131f)<4||!InSight(mask-right*(.084f*sign)))continue;
                        if(!Sweep(point,to,.394f)||!Unoccupied(to,.412f))break;
                        EnterDistant(s,deck,point,to,sign);return true;
                    }
                }
            }
        }
        return false;
    }
    static bool DeckPoint(FloorStrip floor,Site s,ref V p){
        if(floor.Space(p)<60||Platform(s)&&!BehindCurb(p))return false;
        p.y=floor.Height(p);
        return Abs(p.y-s.foot.y)<.21f;
    }
    void EnterDistant(Site s,FloorStrip floor,V from,V to,float side){
        beyondRail=true;overParapet=side==0;
        distantDeck=floor;screenedFoot=from;viewFoot=to;
        distantLean=side;unfold=0;unfoldTime=Dice(1.36f,2.36f);
        visitor=s;visitor.foot=from;visitor.pose=7;
        Enter();
    }
    void DistantPose(ref HollowBody.Action a){
        a.leanOut=distantLean*unfold;
        a.tilt=.08f;a.turn=.16f;a.cant=unfold*(overParapet?personalTilt*21:-distantLean*31);
        a.duck=overParapet?Lerp(.99f,.043f,unfold):.18f;
        a.fold=overParapet?Lerp(.92f,.035f,unfold):.154f;
        if(visitor.place=="parapet"){
            a.crawl=1-Ease(.05f,.83f,unfold);
            a.fold=Lerp(.68f,.29f,unfold);
            a.duck=Lerp(.98f,.76f,unfold);
        }
        a.stare=.78f+.22f*unfold;
        a.lateral=distantLean*(chapter==Beat.Leave?-1:1);
        a.creep=creepBlend;a.phase=paceLength*PI/.465f;
    }
    bool DistantStep(float dt,bool returning){
        float next=MoveTowards(unfold,returning?0:1,dt/(returning?1.07f:unfoldTime));
        V at=V.Lerp(screenedFoot,viewFoot,Ease(0,.83f,next));
        if(distantDeck.Space(at)<57)return false;
        at.y=distantDeck.Height(at);
        float d=V.Distance(visitor.foot,at);
        if(d>.001f&&(!Sweep(visitor.foot,at,.38f)||!Unoccupied(at,.398f)))return false;
        unfold=next;visitor.foot=at;paceLength+=d;
        creepBlend=MoveTowards(creepBlend,Min(.62f,d/Max(.01f,dt)),dt*5);
        return true;
    }
    void RetractDistant(float dt){
        if(Outside(visitor)||unfold<=0&&AlignedDepth&&(visitor.place=="parapet"?BehindParapet(visitor.foot):overParapet?LowCover(visitor.foot):Screened(visitor.foot))){
            NoteLocation();VeilWait(RestFromVisit());return;
        }
        // If traffic has exposed the original hiding spot, stay on the
        // surveyed surface and look for another exit instead of vanishing.
        if(unfold<=0&&AlignedDepth||!DistantStep(dt,true)){
            beyondRail=false;exitDeck=distantDeck;return;
        }
        WatchPose();
    }
    bool TryVista(){
        if(!AlignedDepth||Refuge(World)||afterTravel>0||quiet<Grace||Guarded)return false;
        if(InMatera&&TryMateraParapet())return true;
        bool moved=Flat(transform.position-start).sqrMagnitude>12;
        bool farBefore=lastMap==World&&Flat(lastFoot-firstEye).sqrMagnitude>farRange*farRange;
        float chance=noticed==0?.76f:band<=1?.58f:MayHunt?.225f:.44f;
        if(farBefore)chance*=MayHunt?0:.34f;
        if(!moved&&noticed==0)return TryVistaPane(true);
        bool outlook=transform.position.z>20&&eye.transform.forward.z>.48f;
        if(!farBefore&&outlook)chance=Max(chance,MayHunt?.33f:.77f);
        if(Dice(0,1)>=chance)return false;
        bool deckFirst=previousPane||Dice(0,1)<(outlook?.85f:.33f);
        if(deckFirst&&TryFarDeck())return true;
        if(TryVistaPane())return true;
        if(!deckFirst&&TryFarDeck())return true;
        return lastPlace!="jamb"&&TryJamb(true);
    }
}
