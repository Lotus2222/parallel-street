using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using Cry=SummerSound.Cry;
using static UnityEngine.Mathf;

public partial class Walk {
    const float Grace=120;
    enum Beat {Wait,Ready,Watch,Leave,Threat,Rush,Leap,Torn,Hook,Soffit}
    enum Intent {Observe,Feint,Far,Stalk,Close,Trail,Ambush}
    Beat chapter;
    Intent intent,lastIntent;
    Site visitor;
    int noticed,pressure,lastMap,olderMap;
    V lastFoot,olderFoot,lastGaze,trail;
    float timer,focusTime,lostFor,warning,paceLength,interval,turnAmount;
    float bodyClock,coughAt,coughTime,delayCall,memory,patience,phaseChoice,waitSearch,surveyWait;
    bool tracked,previewVeil,veilTest,called,feinted,nearLast;
    double quiet;
    System.Random hauntRandom=new System.Random();
    float Urgency=>Clamp01(.36f+pressure*.095f+.35f*Ease(HuntAge,HuntAge+150,nightAge));
    static bool Refuge(int w)=>w==11||w==Unlisted;
    float Dice(float lo,float hi)=>Lerp(lo,hi,(float)hauntRandom.NextDouble());
    static float Ease(float lo,float hi,float t)=>SmoothStep(0,1,InverseLerp(lo,hi,t));
    static V Flat(V v){v.y=0;return v;}
    static V Direction(V d)=>Flat(d).sqrMagnitude<.00001f?V.back:Flat(d).normalized;
    float RaspMotion=>coughTime>0&&coughTime<2.1f?.37f*Max(0,Sin(coughTime*10.9f))*Clamp01(2.4f-coughTime):0;
    float rest,burstAge,holdClock,hideTime,visibleTime,stillFor,blindFor,creepBlend,lockedFor;
    int pursuits;
    bool listens,encountered,rustled,tip;
    bool previousPane,detour;
    float nextRoute;
    V bypass;
    void VeilWait(float delay){
        ClearWounds();
        beyondRail=false;distantDeck=null;
        ClearOverhang();spiderWeight=spiderStep=lastSpiderDistance=0;creepingLow=false;
        if(listening!=Listening.Interrupted)ForgetCall();
        else stillVoice=0;
        nextRoute=0;detour=fromEdge=false;ClearFlight();
        quietCharge=caughtRunning=windowTail=false;
        leaningOut=foldingBack=trailing=watchingBack=provokedAtCloseRange=false;turnBeforeRush=0;
        HideVeil();ClearView();DropCover();if(sound)sound.StopPursuit();
        chapter=Beat.Wait;timer=Max(delay,rest);lostFor=warning=paceLength=0;
        called=false;waitSearch=surveyWait=0;coughTime=8;coughAt=99;
        intent=Intent.Observe;tip=encountered=rustled=recognised=false;
        holdClock=hideTime=visibleTime=stillFor=blindFor=creepBlend=lockedFor=0;
        waitingAt=transform.position;waitingFacing=eye?eye.transform.forward:V.forward;
        stopAt=interest=0;triggerWait=Dice(2.4f,9.8f);
    }
    void ForgetVeil(){
        ResetPresence();
        if(vacantRoom)ShutRoom();
        noticed=pressure=lastMap=olderMap=0;memory=patience=0;
        pursuits=0;burstAge=rest=0;
        previousFlank=0;lastEntrance=Passage.None;previousChase=Chase.None;
        lastIntent=Intent.Observe;nearLast=feinted=previousPane=false;lastPlace=null;lastSide=0;
        VeilWait(0);
    }
    void BreakSight(){
        if(chapter==Beat.Wait)return;
        NoteLocation();
        VeilWait(Max(firstGap,Dice(20,37)));
    }
    // Travel breaks contact, with a longer quiet stretch after a cluster of chases.
    float RestAfterEscape(){
        if(burstAge<=0)pursuits=0;
        burstAge=128;
        if(++pursuits>=3){pursuits=0;return Dice(52,78);}
        return Lerp(26,11,Urgency)*Dice(.93f,1.24f);
    }
    void VeilTravel(int to){
        PauseSigns();ClearLookout();
        if(vacantRoom)ShutRoom();
        if(Refuge(to)){ForgetVeil();return;}
        if(quiet<Grace){VeilWait(0);return;}
        float wait=chapter==Beat.Wait?Max(0,timer):0;
        bool contact=chapter==Beat.Watch||chapter==Beat.Soffit||chapter==Beat.Leave||chapter==Beat.Threat||
                     chapter==Beat.Rush||chapter==Beat.Leap;
        bool escape=chapter==Beat.Threat||chapter==Beat.Rush||chapter==Beat.Leap;
        if(contact){
            trail=visitor.foot;
            if(visibleTime>.25f||encountered||escape)remembered=true;
        }
        if(noticed>0)remembered=true;
        if(escape){pressure=Min(6,pressure+1);patience=0;}
        float breath=escape?RestAfterEscape():remembered?Dice(36,52):Dice(8,20);
        // Rapid changes do not reroll a running pause. Keep a first sighting's silence.
        if(wait>0&&!contact)breath=Max(wait,Min(breath,7.5f));
        if(recognised&&firstGap>0)breath=Max(breath,firstGap);
        afterTravel=Max(wait,breath);
        memory=remembered?afterTravel+60:0;
        doorPending=remembered&&!escape&&lastPassage!=to&&afterTravel>26&&
                    (band>=1||noticed>1);
        doorDelay=afterTravel*Dice(.61f,.79f);
        hasOrigin=false;rest=afterTravel;
        VeilWait(afterTravel);
    }
    // Choose one interception before the ordinary lookout lottery. A hidden
    // approach is scarce, so survey the side street before taking the much
    // easier open-air route when the walker is heading into it.
    bool TryInterception(){
        if(!MayHunt||!AlignedDepth||Guarded)return false;
        float speed=Flat(velocity).magnitude;
        float moving=Ease(.45f,3.5f,speed);
        bool fromStreet=lastEntrance==Passage.Crouch||lastEntrance==Passage.Corner;
        bool fromAbove=lastEntrance==Passage.Drop;
        float chance=(fromStreet||fromAbove)?.35f:nearLast?.47f:.66f;
        if(Dice(0,1)>=chance+.09f*moving)return false;
        if(fromStreet)return TryDrop();
        bool canDrop=!fromAbove&&nightAge>=nextDescent;
        bool streetFirst=!canDrop||Dice(0,1)<.60f+.24f*moving;
        if(!streetFirst&&TryDrop())return true;
        if(TryRecess()||TryCorner())return true;
        // In an exposed plaza a failed stakeout can still be a quiet
        // appearance. The absence of a side street must not predict a fall.
        return streetFirst&&canDrop&&Dice(0,1)<.88f&&TryDrop();
    }
    Intent DrawHunt(){
        if(!MayHunt)return Intent.Observe;
        float roll=Dice(0,1);
        if(!feinted&&lastIntent!=Intent.Observe&&roll<.19f)return Intent.Feint;
        if(memory>0&&roll>.84f&&Flat(trail-transform.position).magnitude>(nearLast?12f:8f))return Intent.Trail;
        if(!nearLast&&lastIntent!=Intent.Close&&roll<.26f+.065f*Urgency)return Intent.Close;
        if(roll>.64f&&lastIntent!=Intent.Far)return Intent.Far;
        return Intent.Stalk;
    }
    V HeadAt(Site s){
        if(tenant&&tenant.gameObject.activeSelf&&s.foot==visitor.foot)return puppet.Face;
        if(s.window)return s.foot+V.up*(s.pose==6?.4f:.74f)+s.normal*.143f;
        if(s.overhead)return s.foot+V.up*.42f;
        float lean=s.pose==8?-.176f:s.pose==13?.11f:s.pose==14?.09f:0;
        var right=V.Cross(V.up,s.foot-eye.transform.position).normalized;
        return s.Look+right*(lean*s.height*(s.flip?-1:1));
    }
    bool Glimpse(Site s){
        if(!Snapshot)return false;
        if(s.window&&V.Dot(s.normal,(eye.transform.position-s.Look).normalized)<.12f)return false;
        if(tenant&&tenant.gameObject.activeSelf&&s.foot==visitor.foot){
            // An opaque skinned mesh writes its own depth. Sample the near
            // surface and the shoulders, not a point behind its skull.
            var toEye=(eye.transform.position-puppet.Face).normalized;
            V face=puppet.Face+toEye*.185f;
            if(s.window){
                // A horizontal sash can cross the jaw while the whole upper
                // mask is visible. Require a cluster of visible depth samples.
                V brow=puppet.Crown+toEye*.196f+V.up*.063f;
                return PaneExposure(face,.087f)>=3||PaneExposure(brow,.076f)>=4||
                    PaneExposure(puppet.Crown,.094f)>=4;
            }
            if(fromEdge&&s.place=="alley"){
                V high=puppet.Crown+toEye*.207f+V.up*.034f;
                return Exposed(face,.088f)>=3||Exposed(high,.107f)>=4;
            }
            // On four limbs the mask itself occludes the sternum.
            if(beyondRail||leaningOut||spiderWeight>.33f)return Exposed(face,.087f)>=3||Exposed(puppet.Crown+toEye*.18f,.085f)>=3;
            return Exposed(face,.087f)>=3&&Exposed(puppet.Chest+toEye*.365f,.12f)>=2;
        }
        if(s.window){
            // Survey the outside face of a closed opening, including the
            // depth of the shutters. Once inside, only the real head counts.
            V pane=s.foot+V.up*Min(1.04f,s.rise*.56f);
            // Check both sides of the projected mask on the original
            // glass. A distant balcony which leaves only one pixel open
            // cannot support a readable emergence.
            var front=pane+s.normal*.028f;
            return Exposed(front,.097f)>=4||Exposed(front-V.up*.22f,.099f)>=4;
        }
        float r=Clamp(s.height*.07f,.067f,.13f);
        var head=HeadAt(s);
        V trunk=s.foot+V.up*(s.height*.54f);
        return Exposed(head,r)>=4&&Exposed(trunk,r)>=2;
    }
    bool ChooseSite(){
        if(!Snapshot)return false;
        if(returning&&ReturnToWatch())return true;
        if(!returning&&intent==Intent.Observe&&(TryCounter()||TryInterception()||TryVista()))return true;
        if(intent==Intent.Observe&&noticed==0&&lastPlace!="jamb"&&AlignedDepth&&
           Flat(transform.position-start).magnitude>3.15f&&Dice(0,1)<.33f&&TryJamb())return true;
        bool searchedAbove=false;
        if(!returning&&intent==Intent.Observe&&noticed>0&&(!remembered||noticed>=2)&&AlignedDepth){
            // A moving player may acquire a silent follower. A pause by an
            // opening favours a face emerging around masonry instead.
            float pickAction=Dice(0,1);
            float chance=MayHunt?.27f:.73f;
            bool walk=Flat(velocity).magnitude>.94f;
            searchedAbove=lastPlace!="soffit"&&pickAction<(MayHunt?.08f:.23f);
            if(searchedAbove&&TryCling())return true;
            if(lastPlace!="jamb"&&pickAction<chance*(walk?.62f:.94f)&&TryJamb())return true;
            if(band>0&&lastPlace!="shadow"&&pickAction>1-(walk?.44f:.21f)&&TryTail())return true;
        }
        if(!searchedAbove&&intent==Intent.Observe&&!MayHunt&&noticed>0&&lastPlace!="soffit"&&AlignedDepth&&TryCling())return true;
        int w=World;
        if(!returning&&MayHunt&&intent==Intent.Observe){
            intent=DrawHunt();phaseChoice=Dice(0,1);
        }
        bool hostile=intent>=Intent.Far;
        bool lure=intent==Intent.Feint;
        int leg=rangeBand;
        V camera=eye.transform.position;
        bool field=w==StreetIndex.Moor&&(Abs(camera.x)>3.25f||Abs(eye.transform.forward.x)>.68f);
        float best=float.NegativeInfinity;
        float min=leg==0?22:leg==1?14f:9.4f;
        float max=leg==0?58:leg==1?44:38;
        float ideal=leg==0?41:leg==1?26:17;
        if(!hostile&&leg>=1&&previousPane&&originWorld==World)ideal=Max(ideal,20);
        if(lure){min=13;max=49;ideal=Lerp(17,35,phaseChoice);}
        if(hostile){
            switch(intent){
                case Intent.Close:min=6.4f;max=11.6f;ideal=Lerp(7.2f,10.5f,phaseChoice);break;
                case Intent.Trail:min=nearLast?11:7.4f;max=35;ideal=Flat(trail-camera).magnitude;break;
                case Intent.Far:min=21;max=37;ideal=Lerp(22,32,phaseChoice);break;
                default:min=11.3f;max=22.5f;ideal=Lerp(12.7f,19.8f,phaseChoice);break;
            }
        }
        bool favourGlass=!hostile&&(leg==0||remembered||Dice(0,1)<(lastMap==w&&previousPane?.18f:leg==1?.81f:.42f));
        Site pick=default;
        void Consider(Site s,bool lane){
            if(lane){
                if(Ground.Space(s.foot)<62)return;
                s.foot.y=Ground.Height(s.foot);
            }
            V look=HeadAt(s),to=look-camera;
            float d=to.magnitude;
            float cutoff=s.window?paneRange:leg==0&&s.foot.z>60?19.7f:min;
            if(s.window&&(!PaneInRange(s)||hostile))return;
            if(!CanReach(s))return;
            if(!hostile&&leg==0&&!s.window&&d<21)return;
            if(!hostile&&!s.window&&s.place=="wall"&&leg==0)return;
            if(d<cutoff||d>(s.window?69:max)||hostile&&nearLast&&d<11.55f)return;
            if(!hostile&&!(HoldingEnd&&s.window&&sinceHidden>39)&&((lastMap==w&&(s.foot-lastFoot).sqrMagnitude<9)||
                         (olderMap==w&&(s.foot-olderFoot).sqrMagnitude<4)))return;
            V p=eye.WorldToViewportPoint(look);
            if(p.z<=0||p.x<.067f||p.x>.933f||p.y<.115f||p.y>.91f)return;
            float off=Abs(p.x-.5f)+.6f*Abs(p.y-.5f);
            float score=s.weight+Dice(0,2.04f)-Abs(d-(s.window?Max(ideal,29):ideal))*(hostile?.47f:.175f)+TraceWeight(s);
            if(!hostile)score+=PlatformWeight(s);
            if(!hostile&&leg==0&&s.window)score+=7.45f;
            if(!hostile&&originWindow&&lastMap==w&&!s.window&&s.place!="wall")score+=2.1f;
            // A handrail or a parked scooter can hide the lower body. Keep
            // these silhouettes and prefer the periphery over the crosshair.
            score+=Min(off,.32f)*4.15f;
            if(s.corner)score+=1.12f;
            if(!hostile&&w==StreetIndex.Portico&&s.place=="arcade")score+=4.7f;
            // A scenic perch can be trapped on the far side of a pillar.
            // Favour a stalker with a real exit when both are in the frame.
            if(!hostile&&!lane&&!s.window&&!s.overhead&&s.foot.z<51&&s.foot.z> -12.85f
                &&!ClearLane(s.foot))score-=6.35f;
            if(!s.window&&Abs(s.foot.x)>1.18f&&Exposed(s.foot+V.up*.55f,.22f)<=2)score+=1.57f;
            if(HoldingEnd&&!hostile&&s.window){
                score+=11-9*off;
                if(w==lastMap&&(s.foot-lastFoot).sqrMagnitude<2&&!recognised&&noticed==0)score-=22;
                if(w==lastMap&&(s.foot-lastFoot).sqrMagnitude<9)score-=6;
            }
            if(s.place==lastPlace)score-=2.61f;
            if(lastSide!=0&&Sign(s.foot.x)==lastSide)score-=.92f;
            if(s.window){
                float facing=V.Dot(s.normal,-to/d);
                if(!CanPeer(s,to))return;
                // Low crouches are illegible at distance. Let the mask and
                // one shoulder clear the sill, still inside the room.
                if(s.pose==6&&(d>16||s.rise<1.3f))s.pose=5;
                if(s.place=="pane"){
                    score+=(favourGlass?(leg==0?9.4f:5.6f):-1.15f)+facing*1.85f;
                    if(s.foot.z>52)score+=1.84f;
                    if(s.foot.y>VeilGround(s.foot.z)+2.16f)score+=1.24f;
                    if(previousPane&&lastMap==w)score-=2.1f;
                    if(Abs(s.normal.z)<.2f&&noticed>0)score+=.68f;
                }else score+=(s.place=="canal"?13:3)+facing;
                    if(d<21&&leg==0)score-=1.17f;
            }
            if(s.pose==lastDress)score-=.66f;
            if(!hostile&&off<.054f)score-=1.4f;
            if(score<=best||(!Glimpse(s)&&!CoveredPlatform(s))||lane&&!ClearLane(s.foot))return;
            if(!lane&&!s.window&&s.foot.z<52&&!Unoccupied(s.foot,.41f))return;
            best=score;pick=s;
        }
        if(!hostile){
            foreach(var site in haunts[w])if(site.window)Consider(site,false);
            if(!pick.window&&(TryFarDeck()||TryJamb(leg==0)||leg==0&&TryJamb()))return true;
            // An exposed full figure on the far pavement is too readable.
            // Keep the bus shelter and real parapets, with part of the torso occluded.
            if(!pick.window)foreach(var site in haunts[w]){
                if(site.window||site.overhead)continue;
                if(CoveredPlatform(site)||!InSight(site.foot+V.up*.93f)&&InSight(HeadAt(site)))Consider(site,false);
            }
        }
        if(hostile&&edges[w]!=null)foreach(var edge in edges[w]){
            if(edge.foot.z>51||edge.foot.z< -12.7f||!CanReach(edge))continue;
            if(edge.place!="post"&&edge.place!="wall end"&&edge.place!="wall")continue;
            Consider(edge,hostile);
        }
        if(intent==Intent.Trail&&memory>0){
            var previous=Figure(trail,13,"trace",12);
            if((field||Abs(trail.x)<3.4f)&&trail.z> -12.9f&&trail.z<50.85f)Consider(previous,true);
        }
        if(hostile&&intent!=Intent.Trail){
            // Come out of cover only if there is a traversable run to the player.
            foreach(var s in haunts[w]){
                if(s.window||s.overhead||s.foot.z>50.8f||s.foot.z< -12.6f||(!field&&Abs(s.foot.x)>3.8f))continue;
                var p=s.foot;
                var origin=Figure(p,s.pose==7||s.pose==8?s.pose:13,s.place,s.corner?2.42f:2.68f);
                origin.corner=s.corner;
                Consider(origin,true);
                if(!field&&Abs(p.x)>1.89f){
                    p.x=Sign(p.x)*1.82f;
                    Consider(Figure(p,13,s.place,1.21f),true);
                }
            }
        }
        if(field&&hostile){
            // Side paths are transverse to the long axis of the other streets.
            // Probe the approach in view space, still requiring a swept route.
            V forward=Direction(eye.transform.forward);
            for(int j=-3;j<=3;j++)for(int step=-2;step<=2;step++){
                V p=camera+Quaternion.Euler(0,j*11,0)*forward*(ideal+step*1.45f);
                if(p.z< -12.8f||p.z>50.84f)continue;
                Consider(Figure(p,hostile?13:10,"moor path",.38f),true);
            }
        }
        if(hostile)for(int direction=-1;direction<=1;direction+=2){
            for(int n=0;n<8;n++){
                float z=camera.z+direction*(ideal+(n%2==0?1:-1)*((n+1)/2)*(hostile?1.16f:1.48f));
                if(z< -12.8f||z>50.84f)continue;
                for(int side=-1;side<=1;side+=2){
                    float x=side*(n>=5?Dice(.17f,.83f):hostile?Dice(.57f,1.65f):Dice(1.27f,1.88f));
                    int pose=hostile?(phaseChoice<.4f?15:13):noticed==0?10:noticed==1?8:15;
                    Consider(Figure(new V(x,VeilGround(z),z),pose,"curb",0),true);
                }
            }
        }
        if(hostile&&pick.pose==0){
            // Search the actual clear part of a narrow street. A handful of
            // random curb samples can all miss the same opening in a railing.
            float median=(min+max)*.5f;
            for(int j=0;j<9&&pick.pose==0;j++)for(int side=-1;side<=1;side+=2){
                float distance=Clamp(median+((j+1)/2)*(j%2==0?1:-1)*1.65f,min+.32f,max-.38f);
                float z=camera.z+side*distance;
                if(z< -12.8f||z>50.84f)continue;
                for(int x=-5;x<=5;x++){
                    var p=new V(x*.29f,VeilGround(z),z);
                    Consider(Figure(p,hostile?13:10,"crossing",0),true);
                }
            }
        }
        if(pick.pose==0){
            if(intent==Intent.Trail||waitSearch>1.25f&&(intent==Intent.Far||intent==Intent.Feint))intent=Intent.Stalk;
            return false;
        }
        // Ground entries need cover. A real window has its own cover:
        // the head can rise behind the sill even with the camera on it.
        visitor=pick;chapter=Beat.Ready;timer=0;
        return true;
    }
    bool Outside(Site s){
        var t=eye.transform;
        var center=s.window?s.foot+V.up*(s.rise*.5f)-s.normal*.21f:s.foot+V.up*1.08f;
        var u=t.InverseTransformPoint(center);
        float r=s.window?Max(1.25f,Max(s.span,s.rise)*.69f):1.26f;
        if(u.z< -r)return true;
        float top=Tan(eye.fieldOfView*Deg2Rad*.5f);
        return Abs(u.x)>(u.z+r)*top*eye.aspect+r||Abs(u.y)>(u.z+r)*top+r;
    }
    bool Behind(){
        if(SideWindow())return true;
        bool attack=intent>=Intent.Far;
        float d=noticed==0?31:noticed==1?20:noticed==2?13:
            intent==Intent.Far?26:intent==Intent.Close?9:intent==Intent.Feint?21:16;
        float floor=noticed==0?22:noticed==1?14.5f:noticed==2?9.3f:!attack?13:nearLast?11.5f:7.1f;
        float best=-99;
        Site candidate=default;
        // Look in the direction the player just left, including side alleys
        // and windows. This replaces the guaranteed centre-of-road return.
        foreach(var site in haunts[World]){
            if(!attack&&!site.window)continue;
            if(site.overhead||site.foot.z>51.15f||site.foot.z< -12.7f||attack&&site.window)continue;
            V delta=site.Look-eye.transform.position;
            float dist=delta.magnitude;
            if(dist<floor||dist>(site.window?49:d+12f)||!CanReach(site))continue;
            if(!Outside(site)||World==lastMap&&Flat(lastFoot-site.foot).magnitude<3.5f)continue;
            if(site.window&&(!PaneInRange(site)||!CanPeer(site,delta)))continue;
            float score=site.weight+TraceWeight(site)+Dice(0,2.23f)-Abs(dist-d)*.57f+(site.corner?1.3f:0);
            if(lastPlace==site.place)score-=2.47f;
            if(score<=best||!site.window&&(!Unoccupied(site.foot,.43f)||attack&&!ClearLane(site.foot)))continue;
            best=score;candidate=site;
        }
        if(attack)for(int side=-1;side<=1;side+=2)for(int j=0;j<10;j++){
            float offset=d+(j%2==0?1:-1)*(j/2)*.9f;
            if(offset<floor)continue;
            V at=new V(Dice(-1.54f,1.54f),0,transform.position.z+offset*side);
            if(InMoor&&Abs(transform.position.x)>3.25f)
                at=transform.position+Quaternion.Euler(0,side*(j/2)*23,0)*Direction(-eye.transform.forward)*offset;
            if(at.z>50.5f||at.z< -12.7f||Ground.Space(at)<68)continue;
            at.y=Ground.Height(at);
            var s=Figure(at,attack?13:10,"return",0);
            float score=Dice(0,2)-Abs(d-offset);
            if(score<=best||!CanReach(s)||!Outside(s)||!ClearLane(at))continue;
            if(World==lastMap&&Flat(lastFoot-at).magnitude<3.5f)continue;
            best=score;candidate=s;
        }
        if(candidate.pose==0)return false;
        visitor=candidate;return true;
    }
    void Enter(){
        var s=visitor;
        if(s.window&&!PaneInRange(s)){VeilWait(Dice(2.8f,6.4f));return;}
        if(intent>=Intent.Far&&!MayHunt&&visitor.place!="pane descent")intent=Intent.Observe;
        if(returning){returning=false;intent=Intent.Observe;}
        BeginStudy();doorPending=markPane=false;firstGap=0;
        bool attack=intent>=Intent.Far;
        bool lure=intent==Intent.Feint;
        if(!attack)phaseChoice=Dice(0,1);
        olderMap=lastMap;olderFoot=lastFoot;lastMap=World;lastFoot=s.foot;
        previousPane=s.window;lastPlace=s.place;lastSide=(int)Sign(s.foot.x);
        anchorDirection=s.window?s.normal:Direction(eye.transform.position-s.foot);
        if(attack||lure){
            lastIntent=intent;feinted=lure;
            nearLast=Flat(s.foot-transform.position).magnitude<11.1f;
            if(attack)memory=0;
        }
        chapter=attack?Beat.Threat:Beat.Watch;
        if(!inRecess&&!diving)lastEntrance=Passage.None;
        timer=lostFor=turnAmount=focusTime=warning=bodyClock=paceLength=0;
        tracked=called=false;
        listens=attack&&phaseChoice<.16f&&intent!=Intent.Close&&pressure<3;
        delayCall=Lerp(1.98f,.92f,Urgency)*Dice(.84f,1.17f);
        interval=lure?Dice(3.8f,6.4f):Dice(8.3f,14.6f);
        coughAt=band==0||attack||Dice(0,1)<.61f?99:Dice(2.5f,5.15f);
        if(s.window){
            rimSign=s.flip?1:-1;
            jambWindow=visitor.span>.68f&&visitor.span<3.6f&&s.pose!=6&&phaseChoice<.79f&&
                V.Dot(s.normal,(eye.transform.position-s.foot).normalized)>.373f;
            OpenRoom(s);
            float folded=foldAway;
            foldAway=0;WatchPose();SettleInRoom();foldAway=folded;
            paneHome=paneOffset;
            if(band==0)coughAt=99;
            interval+=2.25f;
        }
        if(trailing||leaningOut)coughAt=99;
        TuneCall();
        creepingLow=trailing&&phaseChoice<.69f||StreetBody&&intent>=Intent.Far&&!diving&&phaseChoice<.46f;
        if(emerging&&visitor.place=="alley"){
            anchorDirection=Direction(coverGoal-visitor.foot);
            Emerge(0);
        }else if(inRecess)HoldRecess();
        else if(diving)PoseFlight(0);
        else if(attack)Poise();else WatchPose();
    }
    void Ready(){
        float range=Flat(visitor.foot-transform.position).magnitude;
        int leg=rangeBand;
        float floor=leg==0?18.2f:leg==1?11.2f:leg==2?8.3f:6.1f;
        bool invalid=(visitor.window?!PaneInRange(visitor):range<floor||range>74f)||!CanReach(visitor);
        if(invalid&&visitor.window){VeilWait(Dice(2.7f,5.4f));return;}
        if(!invalid&&Outside(visitor)&&(visitor.window||intent>=Intent.Far)){
            if(intent>=Intent.Far&&!ClearLane(visitor.foot)){VeilWait(Dice(6,12));return;}
            Enter();return;
        }
        if(!invalid&&visitor.window){
            if(timer>.26f&&AlignedDepth&&Glimpse(visitor)&&CanPeer(visitor,HeadAt(visitor)-eye.transform.position)){
                peeking=true;foldAway=1;peekDuration=Dice(1.42f,2.16f);
                Enter();return;
            }
            if(timer<1.48f)return;
            invalid=true;
        }
        if(!invalid&&!visitor.window&&TryWaitAtStop())return;
        if(!visitor.window&&intent<Intent.Far){
            if(TryJamb())return;
            if(timer>.93f)VeilWait(Dice(3.8f,7.45f));
            return;
        }
        if(!invalid&&timer>(noticed>=3?.38f:.76f)&&timer>holdClock){
            holdClock=timer+.32f;
            if(StepOut())return;
        }
        if(timer>(noticed>=3?1.24f:2.45f)||invalid){
            if(!HoldingEnd&&Behind()){Enter();return;}
            if(invalid||timer>3.95f)VeilWait(Dice(3.4f,8.6f));
        }
    }
    void Breathing(Cry kind,V at){
        sound.Utter(kind,at,Dice(.86f,1.03f));rustled=true;coughAt=99;coughTime=0;
    }
    void Leave(){
        if(listening!=Listening.Interrupted)listening=Listening.Spent;
        sound.HushBreath();stillVoice=0;
        leaningOut=watchingBack=trailing=provokedAtCloseRange=caughtRunning=false;
        turnBeforeRush=0;
        chapter=Beat.Leave;timer=0;holdClock=0;focusTime=0;
        peeking=emerging=false;hideTime=coverTime=0;retreatFrom=foldAway;
        StartExit();
    }
    bool CanLaunch()=>MayHunt&&!visitor.window&&!visitor.overhead&&visitor.foot.z<51.1f&&
        visitor.foot.z> -12.9f&&ClearLane(visitor.foot);
    void Withdraw(float dt){
        if(beyondRail){RetractDistant(dt);return;}
        bool blocked=!visitor.window&&AlignedDepth&&(leavingLow?LowCover(visitor.foot):BehindCover(visitor.foot));
        hideTime=blocked?hideTime+dt:0;
        if(Outside(visitor)||hideTime>.16f||visitor.window&&foldAway>=1||
           fromEdge&&timer>.21f&&EdgeHidden(visitor.foot)){
            if(visitor.window&&foldAway>=1&&!Outside(visitor)){
                vacantPane=visitor;vacantRoom=true;RememberPane();
            }
            NoteLocation();
            VeilWait(RestFromVisit());return;
        }
        if(Guarded&&MayHunt&&StreetBody&&!slipping&&timer>1.36f&&ClearLane(visitor.foot)){
            ChargeWithoutCall();return;
        }
        QuitStreet(dt);
    }
    void FollowUnseen(float amount){
        V from=visitor.foot;
        if(detour&&Flat(bypass-from).magnitude<.16f)detour=false;
        if(!detour&&timer>=nextRoute){
            nextRoute=timer+.67f;
            V target=transform.position+Direction(from-transform.position)*1.1f;
            if(!LaneTo(from,target,57))detour=FindExit(out bypass);
        }
        V goal=detour?bypass:transform.position;
        if(amount>.0001f&&!March(goal,Min(amount,Flat(goal-from).magnitude),true)){
            detour=false;nextRoute=Min(nextRoute,timer+.12f);
        }
    }
    void Observe(float dt,bool visible){
        if(visitor.window&&Flat(visitor.foot-eye.transform.position).sqrMagnitude<paneWithdraw*paneWithdraw){Leave();return;}
        if(beyondRail&&unfold<1){
            if(!DistantStep(dt,false)){Leave();return;}
            WatchPose();return;
        }
        if(peeking){
            // The time below the sill and the moving reveal never count as
            // one of the three sustained sightings.
            foldAway=1-Ease(0,peekDuration,timer);
            if(foldAway>.001f){WatchPose();return;}
            peeking=false;foldAway=0;lostFor=0;encountered=false;
        }
        bool canFollow=(band>=1||trailing)&&StreetBody;
        bool away=canFollow&&Outside(visitor);
        float distance=Flat(visitor.foot-transform.position).magnitude;
        ShadowStep(dt,distance,away,canFollow,visible);
        if(chapter!=Beat.Watch)return;
        V target=HeadAt(visitor),p=eye.WorldToViewportPoint(target);
        var ray=eye.transform.InverseTransformDirection((target-eye.transform.position).normalized);
        bool still=tracked&&(ray-lastGaze).magnitude<=.31f*dt;
        bool centered=(p.x-.5f)*(p.x-.5f)*eye.aspect*eye.aspect+(p.y-.5f)*(p.y-.5f)<.011f;
        tracked=visible;lastGaze=ray;
        // A steady view down the street can register a figure to the
        // side. A fast scan still cannot count, even at the end wall.
        bool peripheral=Guarded&&p.x>.167f&&p.x<.833f&&p.y>.21f&&p.y<.79f;
        if(!windowTail&&!recognised&&visible&&still&&(centered||peripheral)&&dt<=.12f&&depthAge<.19f&&searchStart<0)
            focusTime+=dt*(centered?1:.59f);
        else focusTime=0;
        if(visible)visibleTime+=dt;
        if(focusTime>=.86f)RegisterLook();
        AnswerLook(centered&&visible&&still,dt);
        if(focusTime>.33f||recognised)tip=true;
        if(leaningOut){LookAroundEdge(dt,visible);return;}
        if(visitor.window){
            FindClearPatch(visible);
            SeekGap(visible);
            TickEavesdrop(dt,visible);
        }else if(!trailing&&!watchingBack)TickOcclusionStudy(dt,visible);
        turnAmount=MoveTowards(turnAmount,tip?1:0,dt*(visitor.window?.85f:1.06f));
        WatchPose();
        if(trailing||caughtRunning)return;
        if(Guarded&&MayHunt&&StreetBody&&timer>1.12f&&ClearLane(visitor.foot)){ChargeWithoutCall();return;}
        if(!fromEdge&&StreetBody&&distance<5.1f&&TouchLane(visitor.foot)&&!Outside(visitor))return;
        if(HoldForCover())return;
        if(recognised){
            if(visitor.window&&(timer>=withdrawAt&&!HoldWindow()||Outside(visitor)&&lostFor>.39f)){
                Leave();return;
            }
            if(!visitor.window&&(timer>=withdrawAt&&(!away||!canFollow)||blindFor>14)){
                Leave();return;
            }
        }
        if(visitor.window&&AlignedDepth&&!visible&&!Outside(visitor)&&lostFor>(hasStepped?2.75f:1.85f)){
            Leave();return;
        }
        float patienceAway=canFollow?14.2f:visitor.window?3.2f:1.8f;
        if(!recognised&&(visibleTime>interval&&focusTime<=0||encountered&&lostFor>patienceAway)){
            Leave();return;
        }
        if(!encountered&&timer>(canFollow?21:visitor.window?13:14))Leave();
    }
    void Poise(){
        var a=Gesture(visitor,bodyClock);
        float rise=InverseLerp(delayCall*.61f,delayCall+.31f,warning);
        a.raise=BellowsGait.Lift(rise);
        a.duck=visitor.pose==15?.82f:.19f;
        a.fold=visitor.pose==13?.76f:.32f;
        a.tilt=visitor.pose==8?.67f:.16f;
        a.call=called?Ease(0,.32f,lockedFor):RaspMotion;
        a.study=!called;a.stare=Ease(.05f,.62f,visibleTime);
        a.creep=creepBlend;a.phase=paceLength*PI/.465f;
        if(planted){
            a.coil=LandingBend;a.tilt+=a.coil*.37f;
            a.fold=.61f;a.raise=Ease(.09f,.41f,landTime);
            a.duck=.25f*(1-a.raise);a.bank=tiltInAir*.42f*a.coil;
            if(landResponse==Landing.Flow){
                a.coil=Max(.28f,a.coil);a.fold=.35f;a.raise*=.66f;
                a.tilt+=.26f;a.call*=.75f;
            }else if(landResponse==Landing.Listen){
                a.raise=Ease(.18f,.74f,landTime);a.stare=1;
                a.cant=tiltInAir*21*Ease(.12f,.45f,landTime)*(1-Ease(.66f,.96f,landTime));
                a.call*=1-Ease(.37f,.76f,landTime);
            }
        }
        LowShape(ref a);puppet.Perform(a);
    }
    float PlayerHearingRange(bool loud,bool still)=>loud?35:still?9.7f:LowStance?10:23;
    void Threaten(float dt,bool visible){
        V delta=Flat(visitor.foot-transform.position);
        float range=delta.magnitude;
        bool blind=Outside(visitor);
        if(planted)anchorDirection=Direction(V.RotateTowards(anchorDirection,Direction(-delta),dt*6.2f,0));
        float speed=Flat(velocity).magnitude;
        float approach=V.Dot(velocity,Direction(delta));
        bool loud=jumping||speed>2.78f;
        bool still=speed<.25f&&!jumping;
        if(visible)visibleTime+=dt;
        if(!called&&!planted&&StreetBody){
            if(!trailing&&blind&&(range>4.25f||blindFor>.11f))StartTail();
            if(trailing){
                ShadowStep(dt,range,blind,true,visible);
                if(chapter==Beat.Threat&&!called)WatchPose();
                return;
            }
        }
        if(!called){
            stillFor=still?stillFor+dt:0;
            blindFor=blind?blindFor+dt:0;
            exposureLock=visible?exposureLock+dt:Max(0,exposureLock-2*dt);
            // Sight is only one way to acquire the player. Running, jumping
            // and crossing an occupied stretch of street all carry farther.
            bool hears=range<PlayerHearingRange(loud,still);
            heardFor=hears?heardFor+dt:Max(0,heardFor-dt);
            bool hasTarget=encountered||heardFor>.16f;
            bool closing=approach>1.1f&&range<15.5f;
            bool provoked=range<8.55f||closing||loud&&range<21||exposureLock>.36f&&range<13.5f;
            if(provoked||exposureLock>.63f)listens=false;
            if(!hasTarget&&!rustled&&timer>1.6f)Breathing(Cry.Bellows,puppet.Face);
            bool stalk=(blindFor>.13f||!visible&&lostFor>.34f)&&range>4.3f;
            creepBlend=MoveTowards(creepBlend,stalk?1:0,dt*6.4f);
            if(stalk&&creepBlend>.01f&&range>3.2f){
                float gait=Lerp(1.05f,hasTarget?2.94f:1.84f,Ease(.12f,1.63f,blindFor))+.37f*Urgency;
                FollowUnseen(dt*gait*creepBlend);
                anchorDirection=Direction(V.RotateTowards(anchorDirection,Direction(transform.position-visitor.foot),dt*4.3f,0));
            }
            if(listens&&stillFor>1.81f&&range>12.5f&&blindFor>1.24f){
                intent=Intent.Feint;feinted=true;Leave();return;
            }
            if(!hasTarget&&timer>5.2f&&blind){
                if(CanLaunch())hasTarget=true;
                else{Leave();return;}
            }
            if(!visible&&!blind&&lostFor>2.4f&&!CanLaunch()){Leave();return;}
            if(hasTarget){
                float rate=1+Clamp01(speed/3.86f)*.79f+Clamp01(approach*.35f)*.67f;
                if(listens&&still)rate=.24f;
                warning+=dt*rate;
                if(provoked)warning=Max(warning,delayCall-.23f);
                if(warning>=delayCall){
                    if(!CanLaunch()){Leave();return;}
                    blindCall=!visible&&exposureLock<.1f;
                    sound.Utter(Cry.Wail,puppet.Face,Dice(.87f,1.043f),Lerp(.79f,1,Urgency));
                    called=true;lockedFor=0;
                }
            }
        }
        if(called){
            lockedFor+=dt;warning+=dt;
            // Keep travelling during a warning outside the player's view.
            // The last five metres always wait for the full warning.
            bool pressing=blind&&range>5.6f&&(!planted||landTime>.32f);
            creepBlend=MoveTowards(creepBlend,pressing?1:0,dt*5.3f);
            if(pressing)March(transform.position,dt*creepBlend*2.1f,true);
        }
        Poise();
        float hold=blindCall?Max(1.06f,planted?landingPause:0):planted?landingPause:.56f+.19f*phaseChoice;
        if(called&&lockedFor>=hold)BeginRun();
    }
    void TickVeil(float dt){
        if(!steamDead&&quiet<Grace)return;
        if(settingsOpen||previewVeil||falling||dt<=0||Refuge(World))return;
        if(quiet<Grace){
            quiet+=dt;
            if(quiet<Grace)Prelude();
            else{
                // End the sound-only interval before the first reveal.
                PauseSigns();
                VeilWait(Dice(1.5f,6.5f));
            }
            if(quiet>112&&!veilPost)PrepareVeil();
            if(quiet<Grace)return;
        }
        PrepareVeil();
        if(vacantRoom&&Outside(vacantPane))ShutRoom();
        depthAge+=dt;depthWait-=dt;memory=Max(0,memory-dt);
        burstAge=Max(0,burstAge-dt);rest=Max(0,rest-dt);patience+=dt;
        if(patience>78&&pressure>0){pressure--;patience=0;}
        nightAge+=dt;afterTravel=Max(0,afterTravel-dt);
        TickCurrent(dt);
        if(strikes>0){hitGap+=dt;woundAge+=dt;}
        if(Stunned){InjuryStep(dt);return;}
        if(returning&&chapter==Beat.Wait){
            timer=Max(0,timer-dt);sinceHidden+=dt;
            if(timer<=0&&rest<=0&&afterTravel<=0&&AlignedDepth&&!ChooseSite())timer=.64f;
            return;
        }
        ReadLookout(dt);
        BreathTick(dt);
        if(chapter==Beat.Wait){
            sinceHidden+=dt;
            timer=Max(0,timer-dt);
            if(WatchVacancy(dt)||AtStop(dt))return;
            RecallAcrossStreet(dt);
            bool moment=InterestingMoment(dt);
            if(timer<=0&&rest<=0&&Snapshot&&(moment||surveyWait>0)){
                // A running turn can outrun the last depth readback. Keep
                // this opportunity briefly, without rerolling it every tick.
                if(intent==Intent.Observe&&MayHunt&&!Guarded&&!AlignedDepth&&surveyWait<.24f){
                    surveyWait+=dt;depthWait=0;return;
                }
                surveyWait=0;
                if(!ChooseSite()){
                    waitSearch+=.72f;timer=.72f;
                    if(waitSearch>1.42f&&!HoldingEnd&&Behind())Enter();
                }
            }
            return;
        }
        timer+=dt;
        if(chapter==Beat.Ready){Ready();return;}
        bodyClock+=dt;coughTime+=dt;
        if(chapter==Beat.Hook){HookTick(dt);return;}
        if(chapter==Beat.Soffit){ClingTick(dt);return;}
        if(tenant.gameObject.activeSelf)sound.MoveVoice(puppet.Face);
        if(chapter!=Beat.Torn)SpiderBlend(dt);
        if(chapter==Beat.Torn){Seizure();return;}
        if(airborne){Fly(dt);return;}
        if(chapter!=Beat.Rush&&chapter!=Beat.Leap&&Intercept(dt))return;
        if(inRecess){ListenInRecess(dt);return;}
        if(planted)landTime+=dt;
        if(chapter==Beat.Rush||chapter==Beat.Leap){Pursue(dt);return;}
        if(chapter==Beat.Leave){Withdraw(dt);return;}
        if(emerging){Emerge(dt);return;}
        var p=eye.WorldToViewportPoint(HeadAt(visitor));
        bool visible=!peeking&&(!beyondRail||unfold>=1)&&p.z>.2f&&p.x>.012f&&p.x<.988f&&p.y>.026f&&p.y<.975f&&Glimpse(visitor);
        lostFor=visible?0:lostFor+dt;
        if(visible)encountered=true;
        if(!called&&!rustled&&timer>coughAt&&band>0&&chapter==Beat.Watch)
            Breathing(phaseChoice<.39f?Cry.Bellows:Cry.Cough,puppet.Face);
        if(chapter==Beat.Threat)Threaten(dt,visible);
        else Observe(dt,visible);
    }
}
