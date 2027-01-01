using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public partial class Walk {
    Manipulation action;
    int handlingId=-1;
    float manipulationTime,manipulationLength,fireTime=5,aimWeight,holster;
    V drive,carried;
    float previousReport=5,releaseKey;
    bool pressPending,slideWasLocked,handlingLeft;
    ParcelReach reach;
    const float ShotCycle=.208f,AdvancePress=.042f;
    bool StowForWatch=>wristRaised||keys.Count!=0||falling||departingView!=null||settingsOpen||chapter==Beat.Torn;
    // The preview and live events share the same contacts. The first part
    // of the slide samples is rail travel, before the hard stops.
    static readonly (float time,Clack cue,float level)[] loadBeats={
        (AssemblyBeat.Guide,Clack.Draw,.53f),
        (AssemblyBeat.Lock-.011f/AssemblyBeat.Seconds,Clack.Seat,.84f),
        (AssemblyBeat.Transfer,Clack.Transfer,.21f),
        (AssemblyBeat.Grasp-.056f,Clack.Glove,.17f),
        // Contact transients sit 140 and 65 ms into the recorded takes.
        (AssemblyBeat.Stop-.140f/AssemblyBeat.Seconds,Clack.Back,.68f),
        (AssemblyBeat.Close-.065f/AssemblyBeat.Seconds,Clack.Forward,.84f),
        (.89f,Clack.Glove,.26f)
    };
    void HandleItem(Manipulation move,int part,bool left=false){
        pressPending=false;
        slideWasLocked=cargo.slideLocked;
        handlingId=part;action=move;handlingLeft=left;
        manipulationLength=move switch {
            Manipulation.Join=>AssemblyBeat.Seconds,
            Manipulation.Inspect=>.81f,
            Manipulation.Examine=>2.15f,
            Manipulation.Toss=>.49f,
            Manipulation.Eject=>.65f,
            Manipulation.Lift or Manipulation.Unstow=>.475f,
            Manipulation.Drop=>.68f,
            Manipulation.Stow=>.72f,
            _=>.412f
        };
        // When the magazine was in the dominant hand, lower it for a
        // handoff first. Do not replace it with the frame in plain view.
        manipulationTime=move==Manipulation.Join&&part==Magazine?-AssemblyBeat.HandOff/manipulationLength:0;
        aimWeight=0;
        if(move==Manipulation.Inspect){
            cargo.slideLocked=true;
            ClickGun(Clack.Dry,.73f);return;
        }
        bool lifting=move==Manipulation.Lift||move==Manipulation.Unstow;
        if(lifting||move==Manipulation.Drop||move==Manipulation.Stow){
            reach=new ParcelReach(parcels[part],ParcelPivot(part),lifting,
                move==Manipulation.Unstow||move==Manipulation.Stow);
            if(!lifting)parcels[part].gameObject.SetActive(false);
        }
        ClickGun(Clack.Glove,.40f);
    }
    void FinishHandling(){
        if(reach!=null){
            reach=null;
            if(parcels[Receiver]&&parcels[Magazine])RefreshCargo();
        }
        action=Manipulation.None;handlingId=-1;manipulationTime=0;
    }
    void CancelHandling(){
        pickupDepth=0;
        FinishHandling();holster=aimWeight=0;fireTime=5;
        drive=carried=V.zero;previousReport=5;pressPending=false;releaseKey=0;
        wrist?.ClearCarry();
    }
    bool Releasing=>action==Manipulation.Toss||action==Manipulation.Eject;
    void InterruptHandling(){
        pickupDepth=0;
        if(Releasing||action==Manipulation.Examine||reach!=null)FinishHandling();
    }
    void UpdateCarry(float dt){
        if(cargo==null||wrist==null)return;
        UpdateMechanics();SpatterStep(dt);
        scars?.Tick(World,dt);
        bool hide=StowForWatch;
        // A pending Tab stroke frees the left wrist only. Keep the right
        // hand on the object until the instant a different street opens.
        bool leaving=keys.Count>0&&Held>=0&&departingView==null&&!falling;
        releaseKey=MoveTowards(releaseKey,leaving?1:0,dt*5.65f);
        holster=MoveTowards(holster,hide&&!leaving?1:0,dt*(leaving?6.1f:hide?6.8f:4.25f));
        if(hide){InterruptHandling();aimWeight=leaving?MoveTowards(aimWeight,0,dt*7):0;pressPending=false;}
        if(action!=Manipulation.None){
            bool seatOnly=action==Manipulation.Join&&cargo.rounds==0;
            float before=manipulationTime;
            manipulationTime=Min(1,before+dt/manipulationLength);
            // Render the exact release pose once, even at low frame rates.
            // Next frame the street mesh takes over from that same socket.
            const float release=.46f;
            if(Releasing&&before<release)manipulationTime=Min(release,manipulationTime);
            else if(Releasing&&before==release&&dt>0)LaunchParcel(handlingId,action==Manipulation.Eject);
            bool On(float f)=>before<f&&manipulationTime>=f;
            if(action==Manipulation.Eject&&On(.18f))ClickGun(Clack.Draw,.52f);
            if(action==Manipulation.Examine&&On(.52f))ClickGun(Clack.Glove,.24f);
            if(action==Manipulation.Join){
                foreach(var beat in loadBeats){
                    if(seatOnly&&beat.time>AssemblyBeat.Transfer)break;
                    if(On(beat.time))ClickGun(beat.cue,beat.level);
                }
            }
            if(reach!=null){
                if(On(reach.lifting?.38f:.546f))ClickGun(Clack.Glove,.26f);
                if(On(reach.lifting?.263f:ParcelReach.Seated)){
                    if(action==Manipulation.Drop&&handlingId==Magazine)
                        ClickAt(Clack.MagDrop,reach.center,.12f*MagazineFloorGain(reach.center));
                    else ClickAt(reach.basket?Clack.Wire:Clack.Seat,reach.center,reach.lifting?.27f:.47f);
                }
            }
            if(manipulationTime>=(seatOnly?AssemblyBeat.EmptyEnd:1))FinishHandling();
        }
        StepFlights(dt);
        AdvanceMask(dt);
        int model=Held;
        if(handlingId<FilterSlot&&(action==Manipulation.Drop||action==Manipulation.Stow))model=handlingId;
        bool guide=Held==Receiver&&!Releasing&&action!=Manipulation.Examine&&Lens.sight!=noSight&&!hide&&holster<.12f&&
            (action==Manipulation.None||action==Manipulation.Inspect||manipulationTime>(action==Manipulation.Join?.903f:.72f));
        // Filter real travel, not input. Pushing against a wall must not
        // keep pumping the arms. Braking produces the opposite displacement.
        var motion=body.enabled?Quaternion.Inverse(Quaternion.Euler(0,yaw,0))*body.velocity/Max(.01f,speed):V.zero;
        motion=V.ClampMagnitude(new V(motion.x,0,motion.z),1.88f);
        drive=V.Lerp(drive,motion,1-Exp(-dt*25));
        carried=V.Lerp(carried,drive,1-Exp(-dt*7.8f));
        wrist.Carry(new WeaponPose{mask=new RespiratorPose{model=respirator,relay=relay,right=RightLoose,moving=handlingId,left=handlingLeft},
            offhand=offDisplay,offRaise=offAmount,maskRaise=maskAmount,model=sidearm,guide=guide,sight=Lens.sight,item=model,rounds=cargo.rounds,joined=cargo.Complete,
            slideLocked=cargo.slideLocked,slideWasLocked=slideWasLocked,
            drive=carried,lag=drive-carried,previous=previousReport,key=releaseKey,reach=reach,
            action=action,pass=action==Manipulation.Join&&handlingId==Magazine,move=manipulationTime,aim=aimWeight,holster=holster,fired=fireTime});
        fireTime+=dt;previousReport+=dt;
    }
    void HandleCargoKeys(float dt,bool mid,bool put,bool fire,bool aim,bool toss=false,bool eject=false,bool examine=false){
        if(cargo==null)return;
        // Once seated, let a new interaction take priority over the empty
        // wrist's return stroke. Keep the deposited prop in the same place.
        if(reach!=null&&!reach.lifting&&manipulationTime>=ParcelReach.Seated&&(mid||fire))FinishHandling();
        if(action==Manipulation.Examine&&(fire||aim||mid||put||toss||eject||examine)){
            FinishHandling();examine=false;
        }
        bool ready=!StowForWatch&&holster<.035f&&action==Manipulation.None;
        aimWeight=MoveTowards(aimWeight,ready&&ArmReady&&aim?1:0,dt*(aim?4.76f:3.92f));
        if(!ready||!ArmReady||cargo.rounds<=0)pressPending=false;
        if(!ready){CancelPunch(dt);return;}
        if(mid&&InstallCore()){CancelPunch(dt);return;}
        if(LooseItemKeys(mid,put,toss)){CancelPunch(dt);return;}
        if(toss&&Held>=0){HandleItem(Manipulation.Toss,Held);return;}
        if(eject&&ArmReady){HandleItem(Manipulation.Eject,Magazine);return;}
        if(put&&Held>=0){LayDown(false);return;}
        if(mid&&TakeOrJoin(LookForParcel())){CancelPunch(dt);return;}
        if(mid&&AddressMerchant()){CancelPunch(dt);return;}
        if(examine&&Held>=0&&!aim&&!fire){HandleItem(Manipulation.Examine,Held);return;}
        if(Held==EmptyHand&&LeftItem<0&&wrist!=null&&wrist.HandsFree){StepPunch(dt,fire);return;}
        CancelPunch(dt);
        if(Held!=Receiver||(!fire&&!pressPending))return;
        if(fireTime<ShotCycle){
            // Accept one slightly early click, never a held button.
            if(fire&&ArmReady&&cargo.rounds>0&&fireTime>=ShotCycle-AdvancePress)pressPending=true;
            return;
        }
        pressPending=false;
        if(!cargo.Complete){
            ClickGun(Clack.Dry,.41f);return;
        }
        if(cargo.rounds==0){HandleItem(Manipulation.Inspect,Receiver);return;}
        cargo.rounds--;cargo.slideLocked=cargo.rounds==0;
        previousReport=fireTime;fireTime=0;ReportShot();
        ResolveImpact(new Ray(eye.transform.position,eye.transform.forward));
    }
}
