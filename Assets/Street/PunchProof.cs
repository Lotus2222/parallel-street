using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

internal sealed partial class WristRig {
    internal float ArmLead=>world[right].m23-world[0].m23;
    internal float SprintWeight=>run;
    internal V Knuckle(int side)=>world[(side>0?right:0)+7].GetColumn(3);
    // Project the knuckles using the same lens as WristGlass.
    internal float GloveHeight(int side){
        int start=side>0?right:0;
        float height=-1;
        for(int j=4;j<=18;j++){
            V p=world[start+j].GetColumn(3);
            height=Max(height,.5f+.5f*p.y*(94/15.7f)*Min(1,eye.aspect/1.24f)/(94-p.z));
        }
        return height;
    }
}

public partial class Walk {
    IEnumerator PunchProof(string path){
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;
        DirectTravel(3);ClearPassage();Place(start,angle.y,angle.x);
        Physics.SyncTransforms();
        int errors=0;
        void Check(bool ok,string label){
            Debug.Log("PUNCH "+(ok?"PASS ":"FAIL ")+label);
            if(!ok)errors++;
        }
        double now=30;
        const float dt=1f/60;
        void Tick(bool press=false,float delta=dt){
            now+=delta;WristKeys(now,0,false);
            HandleCargoKeys(delta,false,false,press,false);
            WristFrame(now,delta);
        }
        void Wait(int n){while(n-->0)Tick();}
        void Shot(string name)=>Snap(path,name,1280);
        Wait(30);Shot("Idle");
        var args=System.Environment.GetCommandLineArgs();
        if(System.Array.IndexOf(args,"-streetStride")>=0){
            bool record=System.Array.IndexOf(args,"-streetStrideTake")>=0;
            foreach(int fps in new[]{30,60,120}){
                DirectTravel(3);Place(start,angle.y,angle.x);
                float delta=1f/fps,highL=-1,highR=-1,lowL=1,lowR=1,lead=0;
                for(int i=0;i<fps*6;i++){
                    float t=i*delta;
                    V input=t<.4f||t>=5?V.zero:t>=4.4f?V.right:V.forward;
                    Advance(input,t>=3.1f&&t<3.95f,false,delta);
                    Tick(false,delta);
                    if(t>=1&&t<3){
                        float l=wrist.GloveHeight(-1),r=wrist.GloveHeight(1);
                        highL=Max(highL,l);lowL=Min(lowL,l);
                        highR=Max(highR,r);lowR=Min(lowR,r);
                        lead=Max(lead,Abs(wrist.ArmLead));
                    }
                    if(fps==60){
                        if(record&&i%2==0)Shot($"Gait{i/2:D3}");
                        if(!record&&i>=70&&i<121&&(i-70)%5==0)Shot($"Phase{i:D3}");
                        if(i==261||i==290||i==307||i==355)Shot($"Blend{i:D3}");
                    }
                    if(i%fps==0)yield return null;
                }
                Debug.Log($"STRIDE {fps}fps left={lowL:F3}-{highL:F3} right={lowR:F3}-{highR:F3} lead={lead:F2}cm");
                Check(Min(lowL,lowR)>.08f&&Max(highL,highR)<.345f,"chest framing at "+fps);
                Check(Max(highL-lowL,highR-lowR)<.08f&&Min(highL-lowL,highR-lowR)>.01f&&
                    lead>.35f&&lead<2.4f,"subtle step movement at "+fps);
                Check(Abs(wrist.ArmLead)<.1f,"stopped at "+fps);
                Check(Min(wrist.GloveHeight(-1),wrist.GloveHeight(1))>.08f,"relaxed idle at "+fps);
            }
            foreach(float aspect in new[]{4f/3,21f/9}){
                Place(start,angle.y,angle.x);
                eye.aspect=aspect;
                bool seen=false;
                for(int i=0;i<72;i++){
                    Advance(V.forward,false,false,dt);Tick();
                    if(i<30||seen||Min(wrist.GloveHeight(-1),wrist.GloveHeight(1))<.08f)continue;
                    Snap(path,aspect<1.6f?"Narrow":"Wide",RoundToInt(540*aspect),540);
                    seen=true;
                }
                Check(seen,"forward stroke at aspect "+aspect);
                eye.ResetAspect();
            }
            ToggleWrist();
            for(int i=0;i<20;i++){Advance(V.forward,false,false,dt);Tick();}
            Check(wrist.CanDial,"raise while walking");
            Shot("WalkWatch");ToggleWrist();
            for(int i=0;i<40;i++){Advance(V.back,false,false,dt);Tick();}
            Check(wrist.HandsFree,"lower while reversing");
            Debug.Log($"STRIDE CHECK errors={errors}");
            Application.Quit(errors==0?0:4);yield break;
        }
        foreach(bool fast in new[]{false,true}){
            string gait=fast?"Run":"Walk";
            int steps=0;
            for(int i=0;i<108;i++){
                int previous=sound.ShoeContacts;
                Advance(V.forward,fast,false,dt);Tick();
                if(previous==sound.ShoeContacts||i<25)continue;
                float lead=wrist.ArmLead;
                Check(lead*Cos(sound.FootPhase)>(fast?7:.35f),$"{gait} heel {steps} lead={lead:F2}cm");
                if(steps<2)Shot(gait+(lead>0?"Left":"Right"));
                steps++;
            }
            Check(steps>=3,gait+" alternating contacts");
            Check(fast?wrist.SprintWeight>.8f:wrist.SprintWeight<.2f,gait+" steady pose");
            for(int i=0;i<35;i++){
                Advance(V.forward,fast,false,dt);Tick(i==0);
                if(i==9){Shot(gait+"Punch");Check(punch.side==1&&!punch.hit,gait+" punch in air");}
            }
            Check(punch.side==0&&pace>.95f,gait+" recovers in motion");
            yield return null;
        }
        for(int i=0;i<72;i++){Advance(V.zero,false,false,dt);Tick();}
        Check(Abs(wrist.ArmLead)<.1f,"settled after stopping");
        int initial=emitter;
        for(int i=0;i<64;i++){
            Tick(i==0||i==5||i==16);
            if(i==4)Shot("Draw");
            if(i==7)Shot("Extend");
            if(i==9||i==30){
                int side=i==9?1:-1;
                var k=wrist.Knuckle(side);
                Check(punch.side==side&&Abs(k.x)<3&&Abs(k.y)<4&&k.z< -19,$"straight {side} knuckle={k}");
                Shot(side>0?"Right":"Left");
            }
            if(i==16)Shot("Retract");
        }
        Check(emitter==initial+2&&punch.side==0&&!queuedPunch,"one buffered follow-up without automatic repeats");
        foreach(int fps in new[]{30,60,120}){
            int before=emitter;
            for(int i=0;i<fps;i++)Tick(i==0,1f/fps);
            Check(emitter==before+1&&punch.side==0,"single swing at "+fps+" fps");
        }
        Tick(true);Wait(2);ToggleWrist();Wait(20);Tick(true);
        Check(wrist.CanDial&&punch.side==0&&!queuedPunch,"watch interrupts and blocks punching");
        ToggleWrist();Wait(28);Tick(true);Wait(3);Tick(true);
        WristKeys(now,0,true);Tick();
        Check(punch.cancelled&&!queuedPunch,"Tab cancels an early double click");
        ResetTravel();
        Check(punch.side==0&&!queuedPunch,"reset clears attack");
        SetParcel(Magazine,Where.Hand);RefreshCargo();Wait(20);Tick(true);
        Check(punch.side==0&&Held==Magazine,"loose magazine blocks punch");
        SetParcel(Receiver,Where.Hand);SetParcel(Magazine,Where.InWell);RefreshCargo();Wait(22);Tick(true);
        Check(punch.side==0&&cargo.rounds==Capacity-1,"armed left click still fires");
        cargo=NewCargo();RefreshCargo();CancelHandling();
        SetPassage(3,0,426);ClearPassage();afterTravel=0;Wait(40);
        PlaceWatcher(4.5f);
        eye.transform.rotation=Quaternion.LookRotation(puppet.Chest-eye.transform.position);
        yield return null;
        Tick(true);Wait(10);
        Check(!punch.hit&&!Stunned,"target beyond reach");
        VeilWait(10);Wait(32);
        PlaceWatcher(1.67f);BeginRun();chase=Chase.Drive;
        yield return null;
        for(int i=0;i<9;i++){
            eye.transform.rotation=Quaternion.LookRotation(puppet.Chest-eye.transform.position);
            Tick(i==0);TickVeil(dt);
        }
        Check(chapter==Beat.Rush&&!Stunned,"no early hit during pursuit");
        eye.transform.rotation=Quaternion.LookRotation(puppet.Chest-eye.transform.position);
        Tick();
        Check(punch.hit&&Stunned&&strikes==0&&cargo.stains.Count==0&&cargo.rounds==Capacity,"near hit staggers without gun damage");
        for(int i=0;i<32;i++){
            TickVeil(dt);Tick();
            if(i==2)Shot("Contact");
        }
        Check(!Stunned&&!ruptured,"short stagger ends");
        VeilWait(10);Place(start,angle.y,0);Wait(36);
        Ray wall=new Ray(eye.transform.position,V.left);
        if(TryStreetSurface(wall,8,out var surface)){
            Check(PunchContact(new Ray(surface.point+V.right*.48f,V.left)),"solid surface contact");
        }else Check(false,"test wall present");
        Lens.motion=2;
        float maximum=0;
        for(int i=0;i<90;i++){
            Advance(V.forward,true,false,dt);Tick();
            if(i>36)maximum=Max(maximum,Abs(wrist.ArmLead));
        }
        Check(maximum>2&&maximum<5.5f,"reduced swing in comfort mode");
        Debug.Log("PUNCH CHECK errors="+errors);
        Application.Quit(errors==0?0:4);
    }
}
