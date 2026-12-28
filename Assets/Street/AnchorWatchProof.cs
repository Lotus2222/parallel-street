using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    void WatchEnd(int w,bool uphill,int seed){
        SetPassage(w,1,seed);
        float z=uphill?48:-10;
        V point=new V(-.29f,0,z);
        point.y=Ground.Height(point)+.018f;
        Place(point,uphill?180:0,uphill?-4:4);
        Physics.SyncTransforms();
        // Walk into the real stop. Teleporting to a guessed z can put
        // the camera inside the aquarium at the top of the blue street.
        for(int n=0;n<88;n++)Advance(V.back,false,false,1f/30);
        for(int n=0;n<13;n++)Advance(V.zero,false,false,1f/30);
        Physics.SyncTransforms();ClearLookout();VeilRender();
    }
    void WatchWindow(){
        SetPassage(3,0,628);nightAge=19;noticed=0;
        Place(start,angle.y,angle.x);Physics.SyncTransforms();eye.fieldOfView=56;
        VeilRender();TickVeil(1f/30);
    }
    IEnumerator WatchProof(string path){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetWatchTake")>=0){
            yield return WatchTake(path);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetSentry")>=0){
            yield return SentryProof();yield break;
        }
        int errors=0;
        void Check(bool pass,string what){
            if(!pass){errors++;Debug.Log($"WATCH FAIL {World} {what} {chapter} {visitor.foot}");}
        }
        int wails=0;
        float calledAt=0;
        sound.onCue=(cue,pitch,volume,pan)=>{
            if(cue!=SummerSound.Cry.Wail)return;
            wails++;calledAt=Flat(transform.position-visitor.foot).magnitude;
        };
        void Step(float dt=.0333333f){
            if(chapter!=Beat.Torn&&chapter!=Beat.Rush&&chapter!=Beat.Leap&&
               (!Snapshot||depthAge>.082f||!AlignedDepth)&&(chapter!=Beat.Wait||timer<=.26f||StudyingPane))VeilRender();
            TickVeil(dt);
        }
        void Turn(){
            eye.transform.rotation=Q.LookRotation(puppet.Face-eye.transform.position,V.up);
            VeilRender();Step();
        }
        SetPassage(3,1,520);nightAge=248;noticed=2;
        Check(!TryDrop(),"early drop");nightAge=430;
        Check(!TryDrop(),"two looks");noticed=3;afterTravel=5;
        Check(!TryDrop(),"travel");
        DirectTravel(11);Check(!TryDrop()&&!TryTail(),"art deco");
        DirectTravel(Unlisted);Check(!TryDrop()&&!TryTail(),"hidden street");
        bool tab=false;
        int drops=0,lands=0,hit=0,streets=0,ends=0,handled=0,near=0,caught=0,track=0;
        float minHigh=99,maxHigh=0,furthest=0;
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            int local=0;
            for(int j=0;j<4;j++){
                SetPassage(w,j,55+w*137+j);
                if(!TryDrop())continue;
                var plan=flight;
                float a=plan.from.y-plan.to.y;
                maxHigh=Max(maxHigh,a);minHigh=Min(minHigh,a);
                bool hidden=HighEnough(plan.from);
                bool down=true;
                if(!tab){
                    Step();DirectTravel(11);
                    Check(!airborne&&!tenant.gameObject.activeSelf&&chapter==Beat.Wait,"Tab during descent");
                    tab=true;
                    SetPassage(w,j,55+w*137+j);Check(TryDrop(),"repeatable fall");
                }
                drops++;local++;
                bool landed=false;
                for(int k=0;k<150&&chapter!=Beat.Torn&&chapter!=Beat.Leave&&chapter!=Beat.Wait;k++){
                    V before=visitor.foot;
                    if(k==4)eye.transform.rotation=Q.Euler(-51,j==3?180:0,0);
                    Step();
                    if(!landed){
                        if(visitor.foot.y>=before.y-.0001f)down=false;
                        if(!diving){
                            landed=true;
                            if((visitor.foot-plan.to).sqrMagnitude<.0001f&&called&&shell.enabled)lands++;
                        }else Check(!shell.enabled&&chapter!=Beat.Torn,"airborne contact");
                    }
                }
                if(chapter==Beat.Torn)hit++;
                Check(hidden&&down&&landed,"descent");
                Debug.Log($"WATCH HIGH {w} slot={j} {plan.from} -> {plan.to} {plan.time:F2} {chapter}");
            }
            if(local>0)streets++;
            for(int j=0;j<2;j++){
                WatchEnd(w,j==0,w*89+j);timer=6.6f;rest=0;
                for(int i=0;i<65;i++)TickVeil(.1f);
                Check(HoldingEnd,"end detection");
                ends++;string first=null;
                for(int i=0;i<230&&chapter!=Beat.Torn;i++){
                    Step(.06666667f);
                    if(first==null&&chapter!=Beat.Wait)first=visitor.place;
                }
                if(chapter==Beat.Torn&&hookGrip&&first=="overhang")handled++;
                else {Check(false,"overhead contact at stop");EdgeChecks();}
                Debug.Log($"WATCH END {w} uphill={j==0} first={first} {chapter} actor={visitor.foot} player={transform.position} lane={StreetBody&&TouchLane(visitor.foot)}");
            }
            for(int j=0;j<2;j++){
                SetPassage(w,1,926+w);
                if(!TryTail()){Check(false,"tail missing");continue;}
                int old=sound.Echoes;
                wails=0;calledAt=0;
                for(int k=0;k<190&&chapter==Beat.Watch;k++){
                    if(k==26&&j==0){Turn();break;}
                    Step();
                }
                if(j==0){
                    bool quiet=chapter==Beat.Rush&&quietCharge&&wails==0;
                    if(quiet)caught++;
                    for(int k=0;k<132&&chapter!=Beat.Torn;k++)Step();
                    Check(quiet&&wails==0&&chapter==Beat.Torn,"turn and rush");
                }else{
                    if(wails==1&&calledAt<=4.26f)near++;
                    if(sound.Echoes-old>=3)track++;
                    furthest=Max(furthest,calledAt);
                    Check(wails==1&&calledAt<=4.26f&&sound.Echoes-old>=3,"close scream and steps");
                }
            }
            yield return null;
        }
        Debug.Log($"WATCH drops={drops} worlds={streets} min={minHigh:F2} max={maxHigh:F2} lands={lands} hit={hit}");
        Debug.Log($"WATCH ends={ends} handled={handled} close={near} quiet={caught} steps={track} furthest={furthest:F2}");
        Check(streets>=19&&drops==lands&&hit>=drops*.94f,"fall metrics");
        Check(handled==ends,"both ends");
        for(int n=0;n<4;n++){
            WatchWindow();wails=0;
            for(int i=0;i<380&&chapter!=Beat.Wait;i++){
                if(chapter==Beat.Watch&&!peeking&&!recognised)
                    eye.transform.rotation=Q.LookRotation(puppet.Face-eye.transform.position,V.up);
                Step();
            }
            Check(chapter==Beat.Wait&&StudyingPane&&noticed==1&&timer>49,"empty room");
            if(n==1)eye.transform.Rotate(0,17,0);
            if(n==2)DirectTravel(4);
            int before=sound.Echoes;
            for(int i=0;i<465&&!trailing;i++)Step();
            if(n==0||n==3){
                Check(trailing&&windowTail&&Outside(visitor)&&!MayHunt&&noticed==1,"follow from window");
                float start=Flat(visitor.foot-transform.position).magnitude;
                for(int i=0;i<21;i++)Step();
                float end=Flat(visitor.foot-transform.position).magnitude;
                if(n==0)Turn();
                for(int i=0;i<290&&chapter!=Beat.Torn;i++)Step();
                Debug.Log($"WATCH pane turn={n==0} start={start:F2} end={end:F2} calls={wails} steps={sound.Echoes-before} phase={chapter} looks={noticed}");
                Check(start-end>.34f&&sound.Echoes>before&&chapter==Beat.Torn&&noticed==1&&!MayHunt,"first look lethal");
                Check(n==0?quietCharge&&wails==0:wails==1&&calledAt<=4.26f,"window sound");
                DirectTravel(4);Check(!windowTail&&!MayHunt&&noticed==1&&!trailing,"local permission only");
            }else Check(chapter==Beat.Wait&&!windowTail&&sound.Echoes==before,n==1?"not a stare":"travel clears pane");
        }
        SetPassage(8,1,100);timer=4;
        for(int i=0;i<70;i++){
            if(i<26)Advance(V.forward,false,false,1f/30);
            eye.transform.rotation=Q.Euler(0,180*(Ease(20,29,i)-Ease(36,49,i)),0);
            Step();
        }
        Check(CheckingBack&&!HoldingEnd,"walking checks");
        timer=0;triggerWait=0;Step();
        Check(trailing&&Outside(visitor),"walking check entry");
        if(trailing){wails=0;Turn();Check(quietCharge&&wails==0,"catch the checker");}
        sound.onCue=null;
        Debug.Log($"WATCH CHECK errors={errors}");
        Application.Quit(errors==0?0:2);
    }

    void EdgeChecks(){
        V p=transform.position;
        string cells="";
        for(float z=0;z<11;z+=.5f){
            V a=p+V.forward*(p.z>40?-1:1)*z;
            a.y=Ground.Height(a);
            cells+=$"{Ground.Space(a)}/{(ClearLane(a)?1:0)}/{(AirRoom(a,.22f)?1:0)} ";
        }
        Debug.Log($"WATCH TRACE {World} {p} {chapter} {cells}");
    }
    void ProfileEnd(){
        var count=new int[8];V pos=transform.position;
        VeilRender();
        for(int k=0;k<25;k++)for(int j=0;j<12;j++)for(int side=-1;side<=1;side+=2){
            V at=pos;at.x=side*(4.56f-.15f*k);at.z+=(pos.z>40?-1:1)*(-.15f+.137f*j);
            if(Ground.Space(at)<54||Flat(at-pos).sqrMagnitude<1.39f)continue;count[0]++;
            at.y=Ground.Height(at);
            if(!EdgeHidden(at))continue;count[1]++;
            if(!Unoccupied(at,.4f))continue;count[2]++;
            if(!AirRoom(at,.24f,.375f))continue;count[3]++;
            for(int m=0;m<4;m++){
                V goal=pos+V.forward*(pos.z>40?-1:1)*(4.9f+m*.91f);
                goal.x=side*(.98f-.42f*m);
                goal.y=Ground.Height(goal);
                if(Ground.Space(goal)<63)continue;count[4]++;
                if(!CanReach(Figure(goal,8,"alley",1))||!Unoccupied(goal,.42f))continue;count[5]++;
                if(!LaneTo(at,goal,54))continue;count[6]++;
                if(Exposed(goal+V.up*1.53f,.18f)>=3)count[7]++;
            }
        }
        Debug.Log($"SENTRY EDGE {World} {pos} {string.Join(",",count)} origin={edgeOrigin} step={exitGoal} slip={slipping} from={fromEdge}");
    }
    IEnumerator SentryProof(){
        int errors=0,run=0;
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetFocus")>=0&&w!=9&&w!=12&&w!=14&&w!=21&&w!=24&&w!=30)continue;
            for(int side=0;side<2;side++){
                WatchEnd(w,side==0,w*133+side);
                // Remain absolutely still through the entire observation
                // phase. Do not set a sighting count or steer the viewpoint.
                noticed=0;nightAge=0;timer=6.4f;rest=0;
                int count=0;string trail="";int visits=0;
                bool warned=false;
                for(int i=0;i<5360&&chapter!=Beat.Torn;i++){
                    var prev=chapter;
                    bool need=chapter!=Beat.Wait||StudyingPane||timer<=.25f;
                    // The environment is static while waiting in an empty
                    // lane. Reuse its depth until the actor or camera moves.
                    if(need&&chapter!=Beat.Rush&&chapter!=Beat.Leap&&depthAge>.076f){
                        if(!tenant.gameObject.activeSelf&&depthWorld==World&&depthAge<1.4f)depthAge=0;
                        else VeilRender();
                    }
                    if(prev==Beat.Wait&&!need&&timer>1.1f){
                        TickVeil(1);i+=9;
                    }else TickVeil(.10f);
                    if(chapter==Beat.Hook&&!tenant.gameObject.activeSelf&&timer>=2.3f)warned=true;
                    if(tenant.gameObject.activeSelf&&(prev==Beat.Ready||prev==Beat.Wait)){
                        visits++;if(visits<10)trail+=$" {nightAge:F0}/{visitor.place}";
                    }
                    if(chapter==Beat.Watch&&!emerging&&visitor.place=="alley"&&timer>=1.9f&&timer<2.0f&&visits==1){
                        var face=eye.WorldToViewportPoint(puppet.Face);
                        Debug.Log($"SENTRY FOCUS {w} screen={face} noticed={noticed} dwell={focusTime:F2} visible={visibleTime:F2} lost={lostFor:F2} aligned={AlignedDepth} from={edgeOrigin} to={visitor.foot}");
                    }
                    if(noticed>count){count=noticed;trail+="+";}
                    if(chapter==Beat.Leave&&timer>15)break;
                    if(!airborne&&chapter!=Beat.Ready&&chapter!=Beat.Wait&&timer>34)break;
                }
                run++;bool ok=chapter==Beat.Torn&&hookGrip&&warned&&noticed==0;
                if(!ok){errors++;ProfileEnd();}
                Debug.Log($"SENTRY {(ok?"OK":"FAIL")} w={w} up={side==0} {chapter} t={nightAge:F0} looks={noticed} visits={visits} {trail} foot={visitor.foot}");
                yield return null;
            }
        }
        Debug.Log($"SENTRY CHECK count={run} errors={errors}");
        Application.Quit(errors==0?0:2);
    }
}
