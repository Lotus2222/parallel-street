using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
using Cry=SummerSound.Cry;
using static UnityEngine.Mathf;

public partial class Walk {
    // One actor. Time opens up behaviours; noticing the actor never changes time.
    // All times here are active seconds AFTER the initial two minutes.
    const float EchoAge=90, StalkAge=210, HuntAge=330;
    float nightAge,earliestHunt,firstGap,sinceHidden,afterTravel;
    int band=>nightAge<EchoAge?0:nightAge<StalkAge?1:nightAge<HuntAge?2:3;
    int rangeBand=>Min(noticed,Min(2,band));
    bool MayHunt=>noticed>=3&&nightAge>=Max(HuntAge,earliestHunt)&&afterTravel<=0&&!Refuge(World);
    bool recognised,hasOrigin,remembered,returnPose;
    float recognitionTime,withdrawAt,personalTilt;
    float paneHome,sidestep,shiftAt,slideClock,stopAt,interest,triggerWait;
    V originAt,firstEye,waitingAt,waitingFacing;
    int originWorld;
    bool originWindow,hasStepped;
    float searchStart,searchDelta,scanHeight;
    V shelterGoal;
    bool onEdge;
    float restAtEdge;
    List<Site>[] edges;
    void PauseSigns(){
        RestoreCurrent();
        ForgetCall();
        if(chapter==Beat.Hook){ClearLookout();VeilWait(7);}
        preludeFeet=0;preludeSource=default;
        if(sound)sound.StopPursuit();
    }
    void ResetPresence(){
        PauseSigns();ClearLookout();nextDescent=0;
        nightAge=earliestHunt=afterTravel=sinceHidden=firstGap=0;
        remembered=returnPose=hasOrigin=false;
        originWorld=0;personalTilt=Dice(0,1)<.5f?-1:1;
        doorPending=false;lastPassage=0;recognised=false;
    }
    void RegisterLook(){
        if(recognised)return;
        recognised=true;
        recognitionTime=timer;
        if(noticed<3){
            noticed++;
            // A clear look buys time, including the third look.
            earliestHunt=Max(earliestHunt,nightAge+Dice(28,48));
            firstGap=noticed==1?Dice(56,76):0;
        }
        withdrawAt=timer+(visitor.window?Dice(3.6f,5.7f):Dice(1.9f,3.7f));
        if(hasStepped)withdrawAt=Min(withdrawAt,Max(timer+1.1f,shiftAt+2.15f));
    }
    void NoteLocation(){
        if(!tenant||!tenant.gameObject.activeSelf)return;
        hasOrigin=true;originAt=visitor.foot;originWorld=World;
        originWindow=visitor.window;sinceHidden=0;
    }
    // No map-wide relocation between cuts. Doors and high windows take longer
    // to leave. A quiet interval can put it farther away again.
    bool CanReach(Site s){
        if(!hasOrigin||originWorld!=World)return true;
        float distance=Flat(s.foot-originAt).magnitude;
        float descent=Abs(s.foot.y-originAt.y)*.8f+(originWindow?3.4f:0);
        return distance+descent<=sinceHidden*(MayHunt?2.05f:1.34f)+.45f;
    }
    float TraceWeight(Site s){
        if(remembered&&s.window)return 3.6f;
        if(!hasOrigin||originWorld!=World||intent>=Intent.Far)return 0;
        float d=Flat(s.foot-originAt).magnitude;
        float score=3.4f*(1-Ease(3,26,d));
        if(originWindow&&!s.window&&Sign(s.foot.x)==Sign(originAt.x))score+=2.6f;
        if(originWindow&&!s.window&&s.place=="shelter")score+=3.5f;
        return score;
    }
    // The player has to interrupt the silence, or wait a little longer.
    bool InterestingMoment(float dt){
        float turn=V.Angle(waitingFacing,eye.transform.forward);
        float moved=Flat(transform.position-waitingAt).magnitude;
        stopAt=Flat(velocity).magnitude<.32f?stopAt+dt:0;
        if(moved>2.7f||turn>19)interest=1;
        if(timer>0)return false;
        triggerWait-=dt;
        return triggerWait<=0||interest>0&&(stopAt>.26f||turnedCorner||moved>7.2f);
    }
    bool turnedCorner=>V.Angle(waitingFacing,eye.transform.forward)>39;
    void BeginStudy(){
        recognised=hasStepped=false;recognitionTime=withdrawAt=0;
        onEdge=false;restAtEdge=0;
        searchStart=-1;searchDelta=scanHeight=0;
        firstEye=eye.transform.position;
        shiftAt=-1;sidestep=slideClock=0;
        returnPose=remembered&&intent<Intent.Far;
        if(returnPose)remembered=false;
        BeginVigil();
        BeginEavesdrop();
        BeginOcclusionStudy();
    }
    // The body stays in room coordinates. If a pole or a jamb takes the
    // face out of sight, it can make ONE delayed, bounded correction.
    // Look for a clear patch beside a mullion before giving up on a real
    // window. Move only once, inside the room and within the aperture.
    void FindClearPatch(bool visible){
        if(!visitor.window||peeking||hasStepped)return;
        if(searchStart>=0){
            float f=Ease(searchStart,searchStart+.82f,timer);
            paneOffset=paneHome+searchDelta*f;
            paneFloor=roomFloor+scanHeight*f;
            if(f>=1){paneHome=paneOffset;searchStart=-2;}
            return;
        }
        if(searchStart!=-1||visible||lostFor<.26f||visibleTime>.48f||!AlignedDepth||Outside(visitor))return;
        V local=room.InverseTransformPoint(puppet.Face);
        V eyeLocal=room.InverseTransformPoint(eye.transform.position);
        float slope=Clamp01(-local.z/Max(.01f,eyeLocal.z-local.z));
        float best=2.45f;
        for(int y=-1;y<=2;y++)for(int x=-3;x<=3;x++){
            float stepX=x*.128f,stepY=y*.135f;
            float across=Lerp(local.x+stepX,eyeLocal.x,slope);
            float height=Lerp(local.y+stepY,eyeLocal.y,slope);
            if(Abs(across)>visitor.span*.5f-.123f||height<.185f||height>visitor.rise-.21f)continue;
            V mark=puppet.Face+room.right*stepX+V.up*stepY;
            mark+=(eye.transform.position-mark).normalized*.188f;
            float score=PaneExposure(mark,.087f)-.12f*Abs(x)-.15f*Abs(y);
            if(score<=best)continue;
            best=score;searchDelta=stepX;scanHeight=stepY;
        }
        if(searchDelta==0&&scanHeight==0)return;
        roomFloor=paneFloor;searchStart=timer;
    }
    float roomFloor;
    void SeekGap(bool visible){
        if(searchStart>=0)return;
        if(!visitor.window||!room||peeking||!encountered)return;
        V moved=eye.transform.position-firstEye;
        float across=V.Dot(moved,room.right);
        float sideways=V.Dot(moved,eye.transform.right);
        if(Abs(sideways)>Abs(across))across=sideways;
        bool obstructed=!visible&&AlignedDepth&&lostFor>.16f;
        if(!hasStepped&&visibleTime>.36f&&!Outside(visitor)&&
           (Abs(across)>.48f||obstructed&&Flat(eye.transform.position-firstEye).magnitude>.16f)){
            V face=puppet.Face;
            float roomHalf=visitor.span*.5f;
            float best=-100;float offset=0;
            float side=Abs(across)>.08f?Sign(across):personalTilt;
            V eyeLocal=room.InverseTransformPoint(eye.transform.position);
            V local=room.InverseTransformPoint(face);
            for(int sign=-1;sign<=1;sign+=2)for(int k=1;k<=4;k++){
                float dx=sign*Min(.105f*k,visitor.span*.34f);
                float reveal=Lerp(local.x+dx,eyeLocal.x,Clamp01(-local.z/Max(.01f,eyeLocal.z-local.z)));
                if(Abs(reveal)>roomHalf-.105f||Abs(paneHome+dx)>roomHalf+2.94f)continue;
                V probe=face+room.right*dx;
                int openings=PaneExposure(probe+(eye.transform.position-probe).normalized*.2f,.078f);
                float score=openings+(sign==side?1.7f:0)-Abs(Abs(dx)-.31f)*5;
                if(score<=best)continue;
                best=score;offset=dx;
            }
            if(Abs(offset)<.07f)return;
            sidestep=offset;shiftAt=timer+Dice(.29f,.68f);hasStepped=true;
            if(recognised)withdrawAt=Max(shiftAt+1.7f,Min(withdrawAt,shiftAt+2.6f));
        }
        if(hasStepped){
            slideClock=Ease(shiftAt,shiftAt+1.06f,timer);
            paneOffset=paneHome+sidestep*slideClock;
            if(slideClock>.35f)tip=true;
        }
    }
    // Select a nearer piece of shelter on the same side before crossing an
    // exposed stretch. The feet must actually reach it, with a swept capsule.
    bool NextShelter(float limit,out V goal){
        V start=visitor.foot;goal=start;
        var choices=edges?[World];
        if(choices==null)return false;
        float best=-100;
        float oldRange=Flat(start-transform.position).magnitude;
        foreach(var item in choices){
            V at=item.foot;
            if(item.window||item.overhead||at.z>50.7f||at.z< -12.6f||Ground.Space(at)<64)continue;
            float dist=Flat(transform.position-at).magnitude;
            float step=Flat(at-start).magnitude;
            if(dist<limit||dist>oldRange-1.05f||step>10.3f||step<1.7f)continue;
            if(Abs(start.x)>1.35f&&start.x*at.x<0)continue;
            float score=Min(item.weight,5)-.44f*Abs(step-4.65f)-.87f*Abs(at.x-start.x);
            if(score<=best||!Unoccupied(at,.44f)||!LaneTo(start,at,58))continue;
            best=score;goal=at;
        }
        return best>-99;
    }
    void EdgeWalk(float range,float limit,float dt){
        if(!onEdge&&timer>=nextRoute){
            onEdge=NextShelter(limit,out shelterGoal);
            nextRoute=timer+1.65f;
        }
        float speed=(band==1?.69f:1.04f)+.34f*Ease(1,5,blindFor);
        float amount=Min(range-limit,dt*speed*creepBlend);
        if(onEdge){
            float left=Flat(shelterGoal-visitor.foot).magnitude;
            if(left<.12f){
                onEdge=false;restAtEdge=Dice(.68f,2.31f);nextRoute=timer+restAtEdge;
            }else if(!March(shelterGoal,Min(left,amount),true)){
                onEdge=false;nextRoute=timer+.2f;
            }
        }else FollowUnseen(amount);
    }
    float RestFromVisit(){
        if(intent>=Intent.Far)return Dice(27,53);
        if(!recognised){
            if(visibleTime<.29f)return Dice(12,25);
            return band>=2?Dice(17,35):Dice(28,48);
        }
        if(firstGap>0)return firstGap;
        return band==0?Dice(52,75):band==1?Dice(38,66):band==2?Dice(29,53):Dice(23,44);
    }
    bool doorPending;
    int lastPassage;
    float doorDelay;
    void RecallAcrossStreet(float dt){
        if(!doorPending||chapter!=Beat.Wait||!remembered||timer<4.5f||lastPassage==World)return;
        doorDelay-=dt;
        if(doorDelay>0)return;
        doorPending=false;
        var walls=edges?[World];if(walls==null)return;
        float best=999;V hit=default;
        foreach(var s in walls){
            if(s.place!="wall"&&s.place!="wall end"&&s.place!="recess")continue;
            V d=Flat(s.foot-transform.position);
            if(d.magnitude<3.4f||d.magnitude>16)continue;
            float score=Abs(d.magnitude-7.7f)+V.Dot(d.normalized,Direction(eye.transform.forward))*3;
            if(score>=best)continue;
            best=score;hit=s.foot+V.right*(Sign(s.foot.x)*1.11f)+V.up*1.45f;
        }
        if(best<999){sound.Utter(Cry.Cough,hit,.86f);lastPassage=World;}
    }
    void FindEdges(int world,FloorStrip map,List<Site> sites){
        if(edges==null)edges=new List<Site>[Worlds+1];
        var list=edges[world]=new List<Site>();
        foreach(Site s in sites){
            if(s.window||s.overhead||s.foot.z< -12.8f)continue;
            if(s.foot.z>52){list.Add(s);continue;}
            if(s.foot.z>50.8f)continue;
            if(s.corner||s.place=="streetlamp"||s.place=="gas lamp"||s.place=="arc lamp"||
               s.place=="lantern"||s.place=="gaslight"||s.place=="pillar"||s.place=="arcade"||
               s.place=="parked scooters"||s.place=="old tree"||s.place=="church gate"||
               s.place=="fence"||s.place=="garden"||s.place=="bench"||s.place=="birch"||
               s.place=="awning"||s.place=="shutter"||s.place=="orchard"||s.place=="palm"||
               s.place=="post office corner"||s.place=="shop awning"||s.place=="hatch")list.Add(s);
        }
        for(int side=-1;side<=1;side+=2){
            float last=-17;
            for(float z=-12.2f;z<50.55f;z+=.28f){
                if(z-last<2.74f)continue;
                for(float x=1.6f;x<=4.35f;x+=.14f){
                    V at=new V(side*x,0,z);
                    if(map.Space(at)<74)continue;
                    V wall=at+V.right*(side*.95f);
                    if(map.Space(wall)>17)continue;
                    at.y=map.Height(at);
                    bool narrow=map.Space(wall+V.forward*.87f)>31&&map.Space(wall-V.forward*.87f)>31;
                    bool end=map.Space(wall+V.forward*1.2f)>43||map.Space(wall-V.forward*1.2f)>43;
                    var s=Figure(at,narrow?8:end?7:2,narrow?"post":end?"wall end":"wall",narrow?4:end?3.1f:1.44f);
                    s.corner=end;list.Add(s);last=z;break;
                }
            }
        }
    }
}
