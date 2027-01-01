using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    // Fixed seeds only in the headless camera tests. Keep the production
    // candidate search, depth pass, cue, movement and contact code in use.
    void SetPassage(int w,int slot,int seed){
        DirectTravel(w);hauntRandom=new System.Random(seed);ForgetVeil();quiet=Grace+1;
        float z=slot==0?-2:slot==1?11:slot==2?28:36;
        float x=-.25f;
        float y=w==StreetIndex.Moor?FellGround.Feet(x,z):VeilGround(z);
        Place(new V(x,y+.016f,z),slot==3?180:0,-3);
        Physics.SyncTransforms();eye.fieldOfView=56;
        nightAge=395;noticed=3;phaseChoice=.61f;timer=0;triggerWait=0;ClearView();VeilRender();
    }
    void PlaceWatcher(float d){
        V p=transform.position+Direction(eye.transform.forward)*d;
        p.y=Ground.Height(p);visitor=Figure(p,8,"wall end",0);
        intent=Intent.Observe;Enter();VeilRender();
    }
    IEnumerator PassageProof(string path){
        quiet=Grace;PrepareVeil();ForgetVeil();
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetCantus")>=0){
            yield return CantusProof(path);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetWatch")>=0){
            yield return WatchProof(path);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetPassageTake")>=0){
            yield return PassageTake(path);yield break;
        }
        int errors=0;
        void Check(bool pass,string what){
            if(!pass){errors++;Debug.Log($"PASSAGE FAIL {World} {what} at {visitor.foot} {chapter}");}
        }
        void Tick(int k){
            if(k%4==0&&chapter!=Beat.Rush&&chapter!=Beat.Leap)VeilRender();
            TickVeil(1f/30);
        }
        SetPassage(3,0,126);
        noticed=2;Check(!TryCorner()&&!TryRecess(),"two looks");
        noticed=3;nightAge=HuntAge-.1f;Check(!TryCorner()&&!TryRecess(),"too early");
        nightAge=400;afterTravel=2;Check(!TryCorner(),"travel grace");
        DirectTravel(11);Check(!TryCorner()&&!TryRecess(),"art deco");
        DirectTravel(Unlisted);Check(!TryCorner()&&!TryRecess(),"undertow");
        // The same approach first behind a solid obstruction, then with
        // the obstruction removed. A close player still has to be reachable.
        SetPassage(3,1,735);nightAge=176;noticed=1;
        PlaceWatcher(4.4f);
        Place(transform.position+new V(0,-.14f,1.91f),0,0);
        Physics.SyncTransforms();
        Check(TouchLane(visitor.foot),"open uphill pavement");
        var slab=new GameObject("Test partition");
        slab.transform.position=V.Lerp(visitor.foot,transform.position,.5f)+V.up;
        slab.AddComponent<BoxCollider>().size=new V(2.48f,3.4f,.25f);
        Physics.SyncTransforms();
        Check(!TouchLane(visitor.foot),"opaque partition blocks physical contact");
        for(int k=0;k<8;k++)Tick(k);
        Check(chapter==Beat.Watch&&!called&&!provokedAtCloseRange,"through partition");
        slab.GetComponent<BoxCollider>().enabled=false;
        slab.SetActive(false);Destroy(slab);Physics.SyncTransforms();
        yield return null;
        Physics.SyncTransforms();
        Check(TouchLane(visitor.foot),"unobstructed again");Tick(0);
        Check(chapter==Beat.Threat&&called&&provokedAtCloseRange,"open partition");
        DirectTravel(4);
        Check(chapter==Beat.Wait&&!provokedAtCloseRange&&!tenant.gameObject.activeSelf,"interrupted approach");
        SetPassage(3,0,740);nightAge=175;noticed=1;
        visitor=haunts[3].Find(s=>s.window);
        Enter();
        Check(!StreetBody&&!Intercept(1f/30)&&!TouchLane(visitor.foot),"closed window");
        DirectTravel(11);
        Check(!tenant.gameObject.activeSelf&&!leaningOut&&!trailing&&!inRecess,"refuge reset");
        int close=0,turned=0,catches=0,followed=0,seen=0,peeks=0,cover=0,grades=0;
        int arcs=0,landed=0,timed=0,holds=0,chases=0;
        float maxHeight=0;
        bool interrupted=false;
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            for(int j=0;j<2;j++){
                SetPassage(w,j==0?1:3,w*6+j);
                PlaceWatcher(3.02f);
                bool clear=TouchLane(visitor.foot);
                if(clear)grades++;
                Check(clear,"grade at 3m");
                SetPassage(w,j==0?1:3,w*6+j);
                nightAge=126;noticed=1;
                PlaceWatcher(4.4f);
                if(j==1)Leave();
                bool responded=false;
                for(int t=0;t<97&&chapter!=Beat.Torn&&chapter!=Beat.Wait;t++){
                    if(t<25&&!responded)Advance(V.forward,true,false,1f/30);
                    Physics.SyncTransforms();Tick(t);
                    if(provokedAtCloseRange)responded=true;
                }
                if(responded){if(j==0)close++;else turned++;}
                if(chapter==Beat.Torn)catches++;
                Check(responded&&chapter==Beat.Torn&&Flat(visitor.foot-transform.position).magnitude<=1.017f,
                      j==0?"crowd observer":"interrupt exit");
            }
            SetPassage(w,1,76+w);
            nightAge=241;noticed=1;
            if(TryTail()){
                V original=visitor.foot;
                for(int k=0;k<84;k++)Tick(k);
                V end=visitor.foot;
                float progress=Flat(original-end).magnitude;
                eye.transform.rotation=Q.LookRotation(puppet.Face-eye.transform.position,V.up);
                for(int k=0;k<13;k++)Tick(k);
                bool caught=watchingBack&&Flat(end-visitor.foot).magnitude>.08f&&
                    Flat(visitor.foot-transform.position).magnitude>4.1f;
                Debug.Log($"TAIL {w} progress={progress:F2} caught={caught} at={visitor.foot}");
                if(progress>.48f)followed++;
                if(caught)seen++;
                Check(chapter==Beat.Watch&&!airborne,"no automatic attack in tail");
            }
            for(int slot=0;slot<4;slot++){
                int seed=w*700+slot;
                SetPassage(w,slot,seed);
                nightAge=238;noticed=2;
                if(TryJamb()){
                    peeks++;float peak=0;bool visible=false;
                    for(int k=0;k<116&&leaningOut;k++){
                        Tick(k);
                        if(k%3==0&&AlignedDepth&&Glimpse(visitor)){
                            visible=true;peak=Max(peak,peekProgress);
                        }
                        if(Abs(Ground.Height(visitor.foot)-visitor.foot.y)>.05f||airborne)errors++;
                    }
                    if(visible&&peak>.65f)cover++;
                    Debug.Log($"JAMB {w} {slot} shown={visible} peak={peak:F2} {hideAt} -> {revealAt}");
                }
                SetPassage(w,slot,seed);
                if(!TryCorner())continue;
                arcs++;
                Flight plan=flight;
                Check(Concealed(plan.from)&&!shell.enabled,"open spawn");
                if(!interrupted){
                    TickVeil(launchAt+.07f);
                    DirectTravel(w==3?1:3);
                    Check(!airborne&&!tenant.gameObject.activeSelf&&chapter==Beat.Wait,"Tab clears flight");
                    interrupted=true;
                    SetPassage(w,slot,seed);Check(TryCorner(),"repeatable route");
                }
                bool feet=false;
                for(int k=0;k<180&&chapter!=Beat.Wait&&chapter!=Beat.Torn&&chapter!=Beat.Leave;k++){
                    Tick(k);
                    if(airborne)maxHeight=Max(maxHeight,visitor.foot.y-Ground.Height(visitor.foot));
                    if(!feet&&!diving){
                        feet=true;
                        Check(Flat(plan.to-visitor.foot).sqrMagnitude<.001f&&called,"landing before attack");
                        landed++;
                    }
                }
                if(chapter==Beat.Torn)chases++;
                Debug.Log($"CORNER {w} {slot} {plan.from} to {plan.to} {chapter}");
            }
            // Deliberately look up just as a withdrawal begins. No return
            // to an overhead pose, even when no screened exit exists.
            SetPassage(w,0,w*700);PlaceWatcher(5.75f);Leave();
            for(int k=0;k<100&&chapter==Beat.Leave;k++){
                if(k==18)eye.transform.rotation=Q.Euler(-56,0,0);
                Tick(k);
                if(chapter==Beat.Leave)Check(!airborne&&Abs(visitor.foot.y-Ground.Height(visitor.foot))<.025f,"unsupported withdrawal");
            }
            if(chapter==Beat.Wait)timed++;else holds++;
            yield return null;
        }
        int ordinary=0,behind=0,edgesFound=0,traps=0,drops=0,soffits=0;
        int late=0,lateSelected=0,lateDrops=0,lateCrouches=0,lateCorners=0;
        var cost=new System.Diagnostics.Stopwatch();
        double peakMs=0;
        int peakWorld=0;
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            for(int trial=0;trial<7;trial++){
                int slot=trial%4;
                SetPassage(w,slot,w*177+trial*35);
                if(trial>=4){nightAge=225;noticed=2;}
                double before=cost.Elapsed.TotalMilliseconds;
                if(trial<4)cost.Start();
                TickVeil(.03333f);
                cost.Stop();
                double elapsed=cost.Elapsed.TotalMilliseconds-before;
                if(elapsed>peakMs){peakWorld=w;peakMs=elapsed;}
                if(chapter!=Beat.Wait)ordinary++;
                if(diving&&flight.kind==Passage.Drop)drops++;
                if(chapter==Beat.Soffit)soffits++;
                if(trailing)behind++;if(leaningOut)edgesFound++;if(inRecess||diving)traps++;
                if(trial<4){
                    late++;
                    if(chapter!=Beat.Wait)lateSelected++;
                    if(inRecess)lateCrouches++;
                    else if(flight.kind==Passage.Drop)lateDrops++;
                    else if(flight.kind==Passage.Corner)lateCorners++;
                }else Check(!inRecess&&!diving,"premature ambush");
            }
            yield return null;
        }
        Debug.Log($"PASSAGE natural={ordinary} tails={behind} edges={edgesFound} traps={traps} drops={drops} ceilings={soffits}");
        Debug.Log($"PASSAGE late trials={late} selected={lateSelected} drop={lateDrops} crouch={lateCrouches} corner={lateCorners}");
        Debug.Log($"PASSAGE survey mean={cost.Elapsed.TotalMilliseconds/late:F2}ms peak={peakMs:F2}ms world={EarthCode(peakWorld)}");
        Check(ordinary>100&&behind>3&&edgesFound>0&&traps>0,"unforced selection");
        Debug.Log($"PASSAGE grades={grades} approach={close} duringExit={turned} contacts={catches} follow={followed} seen={seen} jamb={peeks} revealed={cover}");
        Debug.Log($"PASSAGE groundExits={timed+holds} corners={arcs} landed={landed} contacts={chases} maxClearance={maxHeight:F3}");
        Check(peeks>0&&cover>0&&followed>=16&&seen>=10,"tracking and reveal");
        Check(arcs>=3&&landed==arcs&&chases>=arcs*.91f&&maxHeight<.85f,"street corner height");
        yield return RecessCheck(value=>errors+=value);
        yield return MovingPassageCheck(path,Check);
        // Exercise ordinary opportunities with history preserved. Direct
        // counters to an occupied end or a watched window have separate rules.
        int history=0;
        foreach(int w in new[]{19,22,3,2,8,14,25,27}){
            for(int i=0;i<12;i++){
                SetPassage(w,i%4,7919+i*23+w);
                nearLast=true;
                bool drop=i%3==0;
                lastEntrance=drop?Passage.Drop:i%3==1?Passage.Corner:Passage.Crouch;
                bool cooling=i%3==2;
                if(cooling)nextDescent=nightAge+10;
                TickVeil(1f/30);
                if(drop||cooling)Check(flight.kind!=Passage.Drop,"repeated or cooling drop");
                if(!drop)Check(!inRecess&&flight.kind!=Passage.Corner,"repeated street attack");
                history++;
            }
            yield return null;
        }
        Debug.Log($"PASSAGE history trials={history}");
        Debug.Log($"PASSAGE CHECK errors={errors}");
        Application.Quit(errors==0?0:2);
    }
    // Unlike the fixed-camera comparison, let the controller get up to speed
    // before selection. Sample depth after the step and honour its refresh delay.
    IEnumerator MovingPassageCheck(string path,System.Action<bool,string> check){
        const float dt=1f/30;
        int trials=0,selected=0,crouches=0,hidden=0,sprang=0,corners=0,drops=0,landed=0;
        var recorded=new System.Collections.Generic.HashSet<Passage>();
        foreach(int w in new[]{19,22,3,2,8,14,25,27}){
            for(int slot=0;slot<4;slot++){
                SetPassage(w,slot,4109+w*137+slot);
                trials++;
                bool run=slot==1||slot==2;
                float heading=yaw,turn=slot==1?12:slot==3?-12:0;
                timer=.38f+.033f*((w+slot)%3);
                int frame=0;
                void Step(){
                    frame++;
                    yaw=heading+turn*(Ease(2,19,frame)-Ease(19,37,frame));
                    Advance(V.forward,run,false,dt);
                    eye.transform.localRotation=Q.Euler(pitch,yaw,0);
                    Physics.SyncTransforms();
                    TickVeil(dt);
                    if(depthWait<=0&&(chapter!=Beat.Wait||timer<=.25f))VeilRender();
                }
                // Allow normal retries after an out-of-date view during a turn.
                while(chapter==Beat.Wait&&frame<84)Step();
                if(chapter!=Beat.Wait)selected++;
                if(!inRecess&&!diving)continue;
                Passage kind=inRecess?Passage.Crouch:flight.kind;
                V from=visitor.foot;
                string label="Move"+kind;
                bool capture=recorded.Add(kind);
                // Give the skinned mesh a render frame at each recorded pose.
                if(capture){yield return null;Snap(path,label+"Start",1280);}
                Debug.Log($"PASSAGE move {EarthCode(w)} slot={slot} run={run} turn={turn} frame={frame} kind={kind} from={from} player={transform.position} capture={capture}");
                if(inRecess){
                    crouches++;
                    if(LowCover(from))hidden++;
                    V approach=transform.position;
                    int startFrame=frame;
                    while(inRecess&&frame-startFrame<420){
                        Step();
                        if(inRecess)check((visitor.foot-from).sqrMagnitude<.0001f,"moving stakeout drift");
                    }
                    if(!diving){
                        Debug.Log($"PASSAGE moving release {EarthCode(w)} slot={slot} state={chapter} called={called} frames={frame-startFrame}");
                        if(capture)recorded.Remove(kind);
                        continue;
                    }
                    sprang++;
                    float closed=V.Dot(transform.position-approach,laneDirection);
                    check(closed>=2&&flight.kind==Passage.Crouch&&(flight.from-from).sqrMagnitude<.0001f,"moving stakeout takeoff");
                }else if(kind==Passage.Drop)drops++;
                else corners++;
                V goal=flight.to;
                bool arc=false;
                for(int n=0;n<60&&diving;n++){
                    Step();
                    if(capture&&!arc&&diving&&flightTime>=launchAt+flight.time*(kind==Passage.Drop?.78f:.57f)){
                        arc=true;yield return null;Snap(path,label+"Arc",1280);
                    }
                }
                if(planted&&!diving&&Flat(visitor.foot-goal).sqrMagnitude<.001f){
                    landed++;
                    check(Abs(visitor.foot.y-Ground.Height(goal))<.04f,"moving landing height");
                    if(capture){yield return null;Snap(path,label+"Land",1280);}
                }else{
                    check(!diving,"moving flight stalled");
                    Debug.Log($"PASSAGE moving abort {EarthCode(w)} slot={slot} state={chapter} kind={kind}");
                    if(capture)recorded.Remove(kind);
                }
            }
            yield return null;
        }
        Debug.Log($"PASSAGE moving trials={trials} selected={selected} drop={drops} crouch={crouches} hidden={hidden} sprang={sprang} corner={corners} landed={landed}/{drops+sprang+corners}");
        check(selected>0&&landed>0,"moving encounters");
    }
}
