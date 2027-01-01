using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using Cry=SummerSound.Cry;
using static UnityEngine.Mathf;

public partial class Walk {
    // A trajectory belongs to the one existing actor. It is fixed at takeoff:
    // looking away or changing course never steers a body already in the air.
    enum Passage { None, Corner, Spring, Crouch, Drop }
    struct Flight {
        public Passage kind;
        public V from,to;
        public float time,arch;
        public V At(float u)=>V.Lerp(from,to,u)+V.up*(4*arch*u*(1-u));
    }
    PassageAir[] upper;
    PassageAir Headroom=>upper[World];
    Flight flight;
    Passage lastEntrance;
    enum Landing { Brace, Flow, Listen }
    Landing landResponse;
    float landingPause;
    float launchAt,flightTime,landTime,landWeight,tiltInAir;
    bool airborne=>flight.kind!=Passage.None;
    bool diving=>flight.kind==Passage.Drop||flight.kind==Passage.Corner||flight.kind==Passage.Crouch;
    int previousFlank;
    bool planted;
    float LandingBend=>planted?landWeight*(.5f+.5f*Ease(0,.087f,landTime))*(1-Ease(.091f,.39f,landTime)):0;
    void ClearFlight(){
        flight=default;flightTime=launchAt=landTime=landWeight=tiltInAir=0;
        inRecess=leavingLow=false;cornerFocus=0;
        planted=false;landResponse=Landing.Brace;landingPause=0;slipping=false;exitRetry=0;
        exitDeck=null;hooking=false;strikeSpent=false;
    }
    bool AirRoom(V p,float floor,float halfWidth=.61f){
        return Headroom!=null&&Headroom.Open(p,halfWidth,floor,2.23f);
    }
    bool SafeArc(Flight path){
        // Every jump has two surveyed foot contacts. It cannot finish
        // on a pipe, tree, building face or empty patch of air.
        if(Headroom==null||path.arch>.55f||path.time>.71f||path.time<=0||
           Ground.Space(path.from)<52||Ground.Space(path.to)<52||
           Abs(Ground.Height(path.from)-path.from.y)>.035f||
           Abs(Ground.Height(path.to)-path.to.y)>.035f)return false;
        int steps=Max(8,CeilToInt(((path.to-path.from).magnitude+path.arch*2)/.115f));
        V prev=path.from;
        for(int k=0;k<=steps;k++){
            V p=path.At((float)k/steps);
            if(!AirRoom(p,.22f))return false;
            // A low curb may be crossed if the complete foot volume clears
            // it. Endpoints are still required to have real ground contact.
            if(Ground.Space(p)<52&&!Headroom.Open(p,.43f,.03f,.34f))return false;
            if(p.y<Ground.Height(p)-.035f)return false;
            // Include physics bodies omitted by the static triangle survey.
            if(k%5==0||k==steps){
                if(!Sweep(prev,p,.41f))return false;
                prev=p;
            }
        }
        return Unoccupied(path.from,.42f)&&Unoccupied(path.to,.42f);
    }
    // The whole silhouette must be either out of frame or hidden behind
    // solid scenery. A view result from before a quick turn cannot authorise it.
    bool Concealed(V p){
        var lens=eye.transform;
        V local=lens.InverseTransformPoint(p+V.up*1.08f);
        float aperture=Tan(eye.fieldOfView*.5f*Deg2Rad);
        if(local.z< -1.32f||Abs(local.x)>(local.z+.99f)*aperture*eye.aspect+1.06f||
           Abs(local.y)>(local.z+.99f)*aperture+1.4f)return true;
        if(!AlignedDepth||!BehindCover(p))return false;
        // Test the far edge too. At a screen boundary the back of a
        // shoulder can still be visible when its nearer side is outside.
        var far=p+Direction(p-lens.position)*.41f;
        for(int k=-1;k<=1;k++){
            V q=far+lens.right*(k*.39f);
            if(InSight(q+V.up*.21f)||InSight(q+V.up*1.11f)||InSight(q+V.up*1.94f))return false;
        }
        return true;
    }
    bool EntryFloor(ref V p,bool inFrame=true){
        if(p.z< -12.7f||p.z>50.75f||Ground.Space(p)<73)return false;
        p.y=Ground.Height(p);
        if(inFrame){
            V ray=p+V.up*1.07f;
            V uv=eye.WorldToViewportPoint(ray);
            if(uv.z<2.3f||uv.x<.085f||uv.x>.915f||uv.y<.075f||uv.y>.935f)return false;
            if(AlignedDepth&&Exposed(ray,.24f)<3)return false;
        }
        return AirRoom(p,.22f)&&ClearLane(p);
    }
    bool OnApproach(V p){
        if(!CanReach(Figure(p,13,"arrival",0)))return false;
        return lastMap!=World||Flat(p-lastFoot).sqrMagnitude>8;
    }
    // Look for a real side opening. Deep recesses outrank the outer edges
    // of the player's field of view. No gap -> use a different entrance.
    bool FromCorner(int side,out Flight way){
        way=default;
        V player=transform.position;
        V forward=Direction(eye.transform.forward);
        V across=V.Cross(V.up,forward)*side;
        float closing=Clamp(V.Dot(velocity,forward),0,4.3f);
        float lead=closing*.68f;
        float best=-100;
        // Cover the same near-side openings at walking and running pace.
        // Predict the landing separately, so a sprint doesn't discard the
        // very doorway the player is about to pass.
        for(int j=0;j<42;j++){
            float ahead=1.12f+closing*.19f+(41-j)*(.223f+closing*.012f);
            if(best>=ahead+3.63f)break; // even a sheltered origin can't score higher
            V line=player+forward*ahead;
            for(int k=0;k<15;k++){
                V flank=line+across*(5.48f-.26f*k);
                if(flank.z< -12.65f||flank.z>50.75f||Ground.Space(flank)<62)continue;
                flank.y=Ground.Height(flank);
                if(InSight(flank+V.up*1.04f)||!AirRoom(flank,.23f)||!Concealed(flank)||!OnApproach(flank))continue;
                bool recess=Ground.Space(flank+across*1.1f)<30||Ground.Space(flank-forward*1.05f)<34;
                // Allow a landing on the opposite side but never through the player.
                float cross=V.Dot(flank-player,across);
                for(int m=0;m<5;m++){
                    float z=Max(4.18f+lead,Min(7.35f+lead,ahead-.78f))+.45f*(m%3);
                    float lateral=m<3?.48f-.63f*m:1.08f;
                    V goal=player+forward*z+across*lateral;
                    float d=Flat(goal-flank).magnitude;
                    if(d<1.65f||d>6.48f||cross<1.65f)continue;
                    float score=Min(5.8f,ahead)+(recess?2:0)-.44f*Abs(d-3.76f)+Dice(0,1.63f);
                    if(score<=best||Ground.Space(goal)<73)continue;
                    goal.y=Ground.Height(goal);
                    var arc=new Flight{kind=Passage.Corner,from=flank,to=goal,
                        arch=Clamp(.084f*d,.24f,.49f),time=Clamp(.13f*d,.37f,.68f)};
                    if(z-closing*(.43f+arc.time)<2.58f||!OpenMouth(arc)||!EntryFloor(ref goal)||!SafeArc(arc))continue;
                    way=arc;best=score;
                }
                if(best>6.1f)return true;
            }
        }
        return way.kind!=Passage.None;
    }
    bool TryCorner(){
        if(!MayHunt||!AlignedDepth||Headroom==null||Abs(eye.transform.forward.y)>.68f)return false;
        int side=previousFlank!=0&&Dice(0,1)<.72f?-previousFlank:Dice(0,1)<.5f?-1:1;
        for(int i=0;i<2;i++,side=-side){
            if(!FromCorner(side,out var route))continue;
            intent=Intent.Ambush;
            visitor=Figure(route.from,15,"street mouth",0);
            visitor.flip=side>0;
            flight=route;lastEntrance=route.kind;previousFlank=side;
            launchAt=Dice(.21f,.43f);flightTime=0;tiltInAir=side;
            Enter();nearLast=true;
            sound.Utter(Cry.Bellows,route.from+V.up*1.17f,Dice(.89f,1.12f));
            return true;
        }
        return false;
    }
    static V YawBlend(V from,V to,float u){
        float arc=V.SignedAngle(from,to,V.up);
        return Q.AngleAxis(arc*u,V.up)*from;
    }
    void PoseFlight(float u){
        bool spring=flight.kind==Passage.Spring;
        var tangent=Direction(flight.to-flight.from);
        var look=Direction(transform.position-visitor.foot);
        float load=launchAt>.01f?Ease(0,launchAt*.92f,flightTime):1;
        anchorDirection=YawBlend(tangent,look,Ease(.25f,.94f,u));
        var a=Gesture(visitor,bodyClock);
        float fold=Sin(PI*u);
        a.coil=(spring?.14f:.69f)*load*(1-Ease(0,.32f,u));
        a.tuck=fold;a.aloft=u>0&&u<1;
        a.bank=tiltInAir*.81f*fold;
        a.dive=(spring?.74f:.31f)*fold;
        a.turn=tiltInAir*.29f*fold;
        a.stare=1;
        a.call=Ease(.24f,.9f,u);
        if(spring){
            a.phase=paceLength*(2*PI/3.39f);
            a.run=1-Ease(0,.44f,u);
            a.skitter=chase==Chase.Low?accent:0;
            a.extend=.94f*Ease(.12f,1,u);a.hold=eye.transform.position;
        }
        if(flight.kind==Passage.Corner){
            // Leave the jamb shoulder-first and unfold only when the feet
            // are close to the road. The outside arm trails the chest.
            a.coil=(.54f+.26f*load)*(1-Ease(.02f,.48f,u));
            a.fold=.46f*(1-Ease(.25f,.89f,u));
            a.dive=.56f*fold;
            a.turn=tiltInAir*.44f*fold;
            a.bank=tiltInAir*.59f*fold;
        }else if(flight.kind==Passage.Crouch){
            float release=1-Ease(0,.37f,u);
            a.coil=(.94f+.06f*load)*release;
            a.fold=.79f*release;a.tilt=.43f*release;
            a.dive+=.49f*fold;
        }
        if(flight.kind==Passage.Drop)DropPose(ref a,u);
        puppet.Perform(a);
    }
    // Bound the step in both time and space. Recheck the moving part of
    // the environment after choosing a route. A blocked jump cannot attack.
    void Fly(float dt){
        flightTime+=dt;
        float u=Clamp01((flightTime-launchAt)/flight.time);
        V to=flight.At(u);
        // Changing course can cause a real collision before the planned
        // landing. Stop the last bound at contact, never pass through the eye.
        if(flight.kind==Passage.Spring&&Flat(to-transform.position).sqrMagnitude<.84f){
            float lo=0,hi=u;
            for(int j=0;j<7;j++){
                float m=(lo+hi)*.5f;
                if(Flat(flight.At(m)-transform.position).sqrMagnitude<.84f)hi=m;else lo=m;
            }
            to=flight.At(lo);to.y=Ground.Height(to);u=1;
        }
        if(!Sweep(visitor.foot,to,.377f)||!Unoccupied(to,.37f)){
            if(flight.kind==Passage.Drop)BreakDescent();else CancelArc();
            return;
        }
        visitor.foot=to;
        PoseFlight(u);
        if(u<1)return;
        var kind=flight.kind;flight=default;
        planted=true;landTime=0;landWeight=kind==Passage.Spring?.38f:kind==Passage.Corner?.77f:1;
        if(kind==Passage.Spring)return;
        float tempo=Dice(0,1);
        landResponse=tempo<.34f?Landing.Flow:tempo<.74f?Landing.Brace:Landing.Listen;
        landingPause=landResponse==Landing.Flow?Dice(.34f,.46f):
            landResponse==Landing.Listen?Dice(.92f,1.25f):Dice(.55f,.76f);
        if(kind==Passage.Drop){
            landResponse=tempo<.55f?Landing.Flow:Landing.Brace;
            landingPause=landResponse==Landing.Flow?.43f:.71f;
            sound.EchoStep(visitor.foot,visitor.flip?0:1,.71f,2.55f);
        }else sound.EchoStep(visitor.foot,visitor.flip?0:1,.78f);
        if(!CanStrikeFromTail||!ClearLane(visitor.foot)){Leave();return;}
        called=encountered=true;blindCall=Outside(visitor);lockedFor=warning=0;
        timer=paceLength=0;anchorDirection=Direction(transform.position-visitor.foot);
        if(kind!=Passage.Drop||Flat(visitor.foot-transform.position).sqrMagnitude<36)
            sound.Utter(Cry.Wail,puppet.Face,Dice(.91f,1.12f),Lerp(.8f,1,Urgency));
        Poise();
    }
    void CancelArc(){
        // The entire projected arc was checked for supporting ground.
        // A moving blocker can only abort the attack on the near side.
        if(Ground.Space(visitor.foot)<52){
            // Reverse only the short, already traversed part of this bound.
            // Do not let a mover strand the actor over a curb.
            float u=Clamp01((flightTime-launchAt)/flight.time);
            for(int i=1;i<=24;i++){
                V back=flight.At(u*(1-i/24f));
                if(Ground.Space(back)<52||!Sweep(visitor.foot,back,.34f))continue;
                visitor.foot=back;break;
            }
        }
        visitor.foot.y=Ground.Height(visitor.foot);
        flight=default;called=false;sound.StopPursuit();
        Leave();QuitStreet(0);
    }
}
