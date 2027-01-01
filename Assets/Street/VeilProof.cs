using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Walk {
    bool asyncVeilTest;
    void VeilRender(){
        var target=eye.targetTexture;var saved=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        depthWait=0;eye.targetTexture=rt;eye.Render();
        eye.targetTexture=target;RenderTexture.active=saved;
        RenderTexture.ReleaseTemporary(rt);
    }
    // Turn away for one frame to exercise the same off-screen entry
    // restriction as normal play. Never switch the actor on in a test.
    void CheckBlindSpot(){
        if(chapter!=Beat.Ready)return;
        var old=eye.transform.rotation;
        eye.transform.rotation=Quaternion.LookRotation(eye.transform.position-visitor.Look,V.up);
        TickVeil(1f/60);
        eye.transform.rotation=old;
        VeilRender();
    }
    void Scout(){
        VeilRender();TickVeil(1f/30);CheckBlindSpot();
    }
    IEnumerator VeilProof(string path){
        veilTest=true;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetPassage")>=0){yield return PassageProof(path);yield break;}
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetVeilTake")>=0){
            quiet=Grace;PrepareVeil();ForgetVeil();yield return PassageTake(path);yield break;
        }
        bool ok=true;
        void Test(bool b,string what){
            if(!b)ok=false;
            Debug.Log("VEIL "+(b?"PASS ":"FAIL ")+what);
        }
        void Face(V p){eye.transform.rotation=Quaternion.LookRotation(p-eye.transform.position,V.up);}
        void Look(float z=0){
            Place(z==0?start:new V(-.14f,VeilGround(z)+.013f,z),angle.y,angle.x);
            Physics.SyncTransforms();eye.fieldOfView=56;
        }
        void Step(int frames){
            for(int i=0;i<frames;i++){
                if(chapter!=Beat.Wait||timer<.2f){
                    if(depthAge>.11f||!Snapshot)VeilRender();
                }
                TickVeil(1f/30);
            }
        }
        void Reset(int w,float z=0){
            DirectTravel(w);Look(z);
            ForgetVeil();quiet=121;triggerWait=0;
        }
        void Details(string id){
            var v=eye.WorldToViewportPoint(visitor.Look);
            Debug.Log($"VEIL {id} world {World} site {visitor.place} {visitor.pose} at {visitor.foot} depth {v.z:F1} x{v.x:F3} y{v.y:F3} exposure {Exposed(visitor.Look,.10f)} {chapter}");
        }
        void See(string id,int width=1280){
            if(chapter==Beat.Watch||chapter==Beat.Threat){
                if(chapter==Beat.Watch)WatchPose();
                else {var act=Gesture(visitor,bodyClock);act.fold=.5f;puppet.Perform(act);}
                Details(id);
            }
            Snap(path,id,width);
        }
        DirectTravel(3);Look();ResetPrelude();ForgetVeil();quiet=0;
        int initial=sound.Calls+sound.Echoes;
        for(int i=0;i<3600;i++)TickVeil(.05f);
        Test(quiet==0&&initial==sound.Calls+sound.Echoes&&!tenant,"no signs until death");
        steamDead=true;BeginMerchantPrelude();
        Test(sound.Calls+sound.Echoes==initial+1,"cough on death");
        int shoes=sound.Echoes;
        bool unseen=true;
        for(int i=0;i<1199;i++){
            if(i%9==0)sound.Track(.9f,false);
            TickVeil(.05f);
            if(tenant&&tenant.gameObject.activeSelf)unseen=false;
        }
        Test(quiet<120&&unseen&&sound.Echoes>shoes&&sound.Calls>=2,"second minute: footsteps, cough and distant voice only");
        TickVeil(.1f);
        Test(quiet>=120&&chapter==Beat.Wait&&nightAge<.2f,"no reveal on the clock edge");
        PrepareVeil();
        Reset(3);nightAge=180;timer=30;sinceHidden=10;
        int contactsBefore=sound.Echoes;
        for(int n=0;n<130;n++){
            if(n==4||n==20||n==51)sound.Track(.84f,n==51);
            TickVeil(1f/30);
        }
        Test(sound.Echoes==contactsBefore,"player contacts produce no duplicate shoes");
        Reset(3,51.4f);Test(ProofTrolleyShift(),"covered platform shift");
        yield return null;
        void OpenProofPane(PaneAct act,float x=1.82f){
            Reset(3);nightAge=133;noticed=1;
            Place(new V(x,VeilGround(17.62f)+.012f,17.62f),0,0);
            Physics.SyncTransforms();eye.fieldOfView=39;
            visitor=haunts[3].Find(s=>s.window&&s.foot.x<0&&Mathf.Abs(s.foot.z+2.41f)<.05f&&s.foot.y<3);
            if(visitor.pose==6)visitor.pose=5;
            Face(visitor.foot+V.up*(visitor.rise*.53f));VeilRender();chapter=Beat.Ready;
            for(int f=0;f<110&&(chapter==Beat.Ready||peeking);f++)Step(1);
            paneAct=act;
            for(int f=0;f<65&&!recognised&&chapter==Beat.Watch;f++){
                Face(puppet.Face);if(f==0)VeilRender();Step(1);
            }
        }
        OpenProofPane(PaneAct.Avert);
        Step(48);
        Test(avert>.9f&&noticed==2,$"window turns away {avert:F2} confirmed={noticed}");
        Face(puppet.Face);eye.transform.Rotate(0,16,0);VeilRender();Step(16);
        Face(puppet.Face);VeilRender();Step(2);
        Test(caughtPeek&&avert>.08f&&avert<.95f&&noticed==2,$"interrupted look back {avert:F2}");
        Snap(path,"caught-looking",1440);
        OpenProofPane(PaneAct.Lower);
        Step(45);bool crouched=foldAway>lowPeek+.2f;Step(45);
        Test(crouched&&lowPeek>.12f&&Mathf.Abs(foldAway-lowPeek)<.04f&&noticed==2&&chapter==Beat.Watch,$"the same face returns lower {lowPeek:F2}");
        Snap(path,"low-return",1440);
        yield return null;
        Reset(3);
        VeilRender();TickVeil(1f/30);
        Test(chapter==Beat.Ready&&visitor.window,"Soviet street selects real residential window");
        for(int f=0;f<112&&(chapter==Beat.Ready||peeking);f++)Step(1);
        Test(chapter==Beat.Watch&&visitor.window,"peers out of the actual sill");
        if(chapter==Beat.Watch&&visitor.window){
            Face(puppet.Face);VeilRender();Step(10);
            eye.transform.Rotate(0,25,0);VeilRender();Step(4);
            Test(noticed==0&&focusTime==0,"a glance does not count");
            Face(puppet.Face);eye.fieldOfView=32;VeilRender();Step(37);
            float before=paneOffset;
            Test(noticed==1&&nightAge<7&&chapter==Beat.Watch,"first dwell keeps time and stays behind glass");
            Snap(path,"first-window",1920);
            eye.transform.position+=eye.transform.right*.8f;
            Face(puppet.Face);VeilRender();Step(58);
            Debug.Log($"PANE slide {paneOffset-before:F2} target {sidestep:F2} visible {visibleTime:F2} state {chapter}");
            Test(hasStepped&&Mathf.Abs(paneOffset-before)>.07f&&noticed==1,"one delayed sidestep without second count");
            Snap(path,"seeks-opening",1920);
            float offset=paneOffset;
            Step(12);Test(Mathf.Abs(paneOffset-offset)<.02f,"does not continue sliding with the camera");
            for(int i=0;i<210&&chapter!=Beat.Wait;i++)Step(1);
            Test(chapter==Beat.Wait&&timer>54&&!tenant.gameObject.activeSelf,"vacant pane and at least 54s of silence");
            Snap(path,"empty-window",1600);
            float ageAtExit=nightAge,remaining=timer;
            int preTravel=sound.Calls+sound.Echoes;
            DirectTravel(4);
            Test(remembered&&timer>=remaining-.1f&&noticed==1&&nightAge==ageAtExit,"first Tab preserves the long pause and memory");
            Step(900);
            Test(chapter==Beat.Wait&&sound.Calls+sound.Echoes==preTravel&&!tenant.gameObject.activeSelf,"no immediate re-entry or chorus");
        }
        // Third dwell can never make the clock advance to the chase.
        Reset(8);nightAge=230;noticed=2;
        var fixedSite=Figure(new V(.44f,VeilGround(18),18),8,"post",1);
        visitor=fixedSite;Enter();Face(puppet.Face);VeilRender();Step(37);
        Test(noticed==3&&!MayHunt&&chapter==Beat.Watch&&nightAge<232,"third distinct fixation does not unlock an early attack");
        int echoCount=sound.Calls+sound.Echoes;
        DirectTravel(11);Step(110);
        Test(!tenant.gameObject.activeSelf&&noticed==0&&!remembered&&nightAge==0&&sound.Calls+sound.Echoes==echoCount,"Art Deco is a complete refuge");
        DirectTravel(Unlisted);Step(150);
        Test(World==Unlisted&&!tenant.gameObject.activeSelf&&sound.Calls+sound.Echoes==echoCount,"hidden undertow is a complete refuge");
        Reset(StreetIndex.Portico);nightAge=245;noticed=1;
        var p0=new V(.84f,0,22.4f);p0.y=Ground.Height(p0);
        visitor=Figure(p0,7,"arcade",1);Enter();Face(puppet.Face);VeilRender();Step(8);
        var firstFoot=visitor.foot;
        eye.transform.Rotate(0,180,0);VeilRender();Step(108);
        var nextFoot=visitor.foot;
        Face(puppet.Face);VeilRender();Step(16);
        Test(Flat(nextFoot-firstFoot).magnitude>1.5f&&Flat(visitor.foot-nextFoot).magnitude>.08f&&chapter==Beat.Watch,
             $"creeps {Flat(nextFoot-firstFoot).magnitude:F2}m unseen, makes a short dash when caught");
        Snap(path,"turn-back",1440);
        Test(watchingBack&&!airborne,"caught follower stays grounded");
        var tilt=personalTilt;
        DirectTravel(3);
        Test(remembered&&timer>=35&&timer<53&&afterTravel>=35,"travel interrupts contact for about forty seconds");
        var pause=timer;
        int callsBeforeTravel=sound.Calls;
        for(int n=0;n<2000&&timer>.16f&&chapter==Beat.Wait;n++)TickVeil(.03333f);
        Debug.Log($"MEMORY pause={pause:F2} cough={sound.Calls-callsBeforeTravel}, side={lastPassage}");
        Test(sound.Calls==callsBeforeTravel+1&&lastPassage==3,"one displaced cough behind a wall");
        Test(!tenant.gameObject.activeSelf&&nightAge>=245+pause-.2f&&remembered,"time advances across a dangerous crossing");
        for(int n=0;n<510&&chapter!=Beat.Watch;n++)Step(1);
        Test(chapter==Beat.Watch&&returnPose&&personalTilt==tilt,"same tell returns in another world");
        Reset(3);nightAge=HuntAge+54;noticed=2;
        Test(!MayHunt&&DrawHunt()==Intent.Observe,"late clock alone is harmless");
        noticed=3;earliestHunt=nightAge+20;
        Test(!MayHunt,"final sighting leaves a gap even late in play");
        earliestHunt=0;
        Test(MayHunt,"both independent gates are required");
        Reset(3);nightAge=HuntAge+5;noticed=3;intent=Intent.Stalk;
        visitor=Figure(p0,13,"post",1);Enter();called=true;chapter=Beat.Rush;
        DirectTravel(8);
        Test(pressure==1&&timer>10&&chapter==Beat.Wait&&afterTravel>10&&!tenant.gameObject.activeSelf,
            "switch ends the rush, buys respite, leaves pressure");
        Reset(3);
        int crowd=0;
        foreach(var renderer in Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include))
            if(renderer.sharedMesh==puppet.surface.sharedMesh)crowd++;
        Test(crowd==1,"one skinned actor in the scene, including inactive objects");
        yield return null;
        Reset(StreetIndex.Portico);
        bool actuallySeen=false;
        int visits=0;Beat previous=chapter;float lastEntry=-100;
        bool overcrowded=false;int beforeVoice=sound.Calls;
        for(int i=0;i<945;i++){
            Step(1);
            if(previous!=Beat.Watch&&chapter==Beat.Watch){
                if(nightAge-lastEntry<11)overcrowded=true;
                lastEntry=nightAge;visits++;
            }
            previous=chapter;
            if(!actuallySeen&&chapter==Beat.Watch&&visibleTime>.38f){
                actuallySeen=true;Snap(path,"start-arcade",1440);
                Debug.Log($"START {visitor.place} viewed at {nightAge:F1}, {visitor.foot}");
            }
        }
        Test(actuallySeen&&!overcrowded&&visits<=2&&sound.Calls==beforeVoice,$"starting view visits={visits} visible={actuallySeen}, no voice loop");
        Reset(3);quiet=Grace;triggerWait=0;
        bool onScreen=false;
        asyncVeilTest=true;
        for(int f=0;f<204&&noticed==0;f++){
            if(chapter==Beat.Watch&&!peeking){
                Face(puppet.Face);
                if(visibleTime>.1f)onScreen=true;
            }
            // Batchmode has no presentation camera. Drive the same render
            // callback as the live view and wait for the real GPU fence.
            if(!depthBusy&&depthWait<=0)VeilRender();
            double until=Time.realtimeSinceStartupAsDouble+2;
            while(depthBusy&&Time.realtimeSinceStartupAsDouble<until)yield return null;
            TickVeil(1f/30);
            yield return null;
        }
        Debug.Log($"ASYNC focus {focusTime:F2} visible {visibleTime:F2} state {chapter} seen {noticed} depth={Snapshot} site={visitor.place} blocking={forceRead}");
        asyncVeilTest=false;
        Test(onScreen&&noticed==1,"asynchronous depth readback sees and counts a real window");
        int panes=0,confirmed=0,farRooms=0;
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            Reset(w);VeilRender();TickVeil(1f/30);
            if(chapter!=Beat.Ready||!visitor.window)continue;
            panes++;var chosen=visitor;V viewpoint=eye.transform.position;
            for(int f=0;f<105&&(chapter==Beat.Ready||peeking);f++)Step(1);
            bool inside=chapter==Beat.Watch&&room&&room.gameObject.activeSelf;
            if(inside){
                Face(puppet.Face);VeilRender();Step(13);
                Debug.Log($"GLASS aim {w} face={room.InverseTransformPoint(puppet.Face)} mask={room.InverseTransformPoint(puppet.Crown)} view={room.InverseTransformPoint(eye.transform.position)} depth={PaneExposure(puppet.Face+(eye.transform.position-puppet.Face).normalized*.185f,.087f)}");
                if(w==8||w==24||w==25)Snap(path,"window-"+w,1440);
                for(int f=0;f<76&&chapter==Beat.Watch&&noticed==0;f++)Step(1);
            }
            float range=V.Distance(chosen.Look,viewpoint);
            if(noticed==1){confirmed++;if(range>21)farRooms++;}
            Debug.Log($"GLASS {w} {chosen.foot} dist={range:F2} live={inside} count={noticed}");
            yield return null;
        }
        Debug.Log($"GLASS tested={panes} seen={confirmed} distant={farRooms}");
        Test(panes>=4&&confirmed>=4&&farRooms>0,"window reveals visible without looking away");
        // Traverse each map using the production candidate selector, the
        // actual downhill grade and the same movement loop as the player.
        int runs=0,closeCalls=0,tests=0;
        float lowest=10,closest=999;
        var baked=new Mesh();
        void SampleRig(bool contact){
            puppet.surface.BakeMesh(baked);
            var matrix=tenant.localToWorldMatrix;
            foreach(var local in baked.vertices){
                var pt=matrix.MultiplyPoint3x4(local);
                if(contact)closest=Mathf.Min(closest,(pt-eye.transform.position).magnitude);
                if(local.y<.28f&&pt.y+.072f*pt.z<lowest){
                    float y=pt.y+.072f*pt.z;
                    if(y<-.021f&&lowest-y>.002f)Debug.Log($"SOLE world={World} {chapter} {chase} t={timer:F3} local={local} floor={y:F4} root={visitor.foot}");
                    lowest=y;
                }
            }
            tests++;
        }
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            Reset(w);nightAge=380;noticed=3;intent=Intent.Stalk;phaseChoice=.58f;
            Scout();
            if(chapter!=Beat.Threat){
                Debug.Log("ROUTE missing "+w+" state "+chapter);
                continue;
            }
            if(w==3){
                Face(puppet.Face);Step(12);var before=visitor.foot;
                eye.transform.Rotate(0,180,0);
                Step(38);
                Debug.Log($"PROWL moved={Flat(before-visitor.foot).magnitude:F2} state={chapter} called={called}");
                Test(Flat(before-visitor.foot).magnitude>.54f&&(chapter==Beat.Threat||chapter==Beat.Rush),"advances when unobserved");
                Face(puppet.Face);
                Step(12);
            }
            int frames=0;
            for(;frames<268&&chapter==Beat.Threat;frames++)Step(1);
            while(frames++<460&&(chapter==Beat.Rush||chapter==Beat.Leap)){
                TickVeil(.03333f);
                if(Ground.Space(visitor.foot)<52)closeCalls++;
                if((w==3||w==21||w>=StreetIndex.Portico)&&frames%7==0)SampleRig(false);
            }
            if(chapter==Beat.Torn){
                runs++;
                if(w==3||w>=StreetIndex.Portico)
                    for(int frame=0;frame<131;frame++){TickVeil(1f/60);if(frame%5==0)SampleRig(true);}
            }else Debug.Log("ROUTE blocked "+w+" at "+visitor.foot+" state "+chapter);
            yield return null;
        }
        Destroy(baked);
        Debug.Log($"ROUTE tests={runs} narrow={closeCalls} poses={tests} sole={lowest:F4} camera={closest:F3}");
        Test(runs==Worlds-1&&closeCalls==0,"clear approach on each hostile street");
        Test(lowest>-.022f&&closest>.09f,"ground and lens clearance");
        Reset(StreetIndex.Moor);
        Place(new V(18,FellGround.Feet(18,26.77f)+.035f,26.77f),-90,0);
        Physics.SyncTransforms();nightAge=380;noticed=3;intent=Intent.Stalk;phaseChoice=.58f;
        Scout();
        Test(chapter==Beat.Threat,"approach through the churchyard gate");
        See("churchyard",1600);
        int tight=0;
        for(int f=0;f<480&&(chapter==Beat.Threat||chapter==Beat.Rush||chapter==Beat.Leap);f++){
            if(chapter==Beat.Threat)Step(1);else TickVeil(1f/30);
            if(Ground.Space(visitor.foot)<52||Mathf.Abs(visitor.foot.y-FellGround.Feet(visitor.foot.x,visitor.foot.z))>.14f)tight++;
        }
        Debug.Log($"CHURCHYARD {chapter} near {visitor.foot} tight={tight}");
        Test(chapter==Beat.Torn&&tight==0,"clear approach along uneven ground");
        Debug.Log("VEIL COMPLETE "+ok);
        Application.Quit(ok?0:2);
    }
}
