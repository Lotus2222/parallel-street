using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public partial class Walk {
    Manipulation action;
    int handlingId=-1;
    float manipulationTime,manipulationLength,fireTime=5,aimWeight,holster;
    V drive,carried;
    float previousReport=5;
    bool pressPending;
    const float ShotCycle=.208f,AdvancePress=.042f;
    bool StowForWatch=>wristRaised||keys.Count!=0||falling||departingView!=null||settingsOpen||chapter==Beat.Torn;
    // The preview and live events share the same contacts. The first part
    // of the slide samples is rail travel, before the hard stops.
    static readonly (float time,Clack cue,float level)[] loadBeats={
        (AssemblyBeat.Guide,Clack.Draw,.53f),
        (AssemblyBeat.Lock-.011f/AssemblyBeat.Seconds,Clack.Seat,.84f),
        (.485f,Clack.Transfer,.21f),
        (AssemblyBeat.Grasp-.056f,Clack.Glove,.17f),
        // Contact transients sit 140 and 65 ms into the recorded takes.
        (AssemblyBeat.Stop-.140f/AssemblyBeat.Seconds,Clack.Back,.68f),
        (AssemblyBeat.Close-.065f/AssemblyBeat.Seconds,Clack.Forward,.84f),
        (.89f,Clack.Glove,.26f)
    };
    void HandleItem(Manipulation move,int part){
        pressPending=false;
        handlingId=part;action=move;
        manipulationLength=move==Manipulation.Join?AssemblyBeat.Seconds:move==Manipulation.Inspect?.81f:.412f;
        // When the magazine was in the dominant hand, lower it for a
        // handoff first. Do not replace it with the frame in plain view.
        manipulationTime=move==Manipulation.Join&&part==Magazine?-AssemblyBeat.HandOff/manipulationLength:0;
        aimWeight=0;
        if(move==Manipulation.Inspect){ClickGun(Clack.Dry,.73f);return;}
        if(move==Manipulation.Drop||move==Manipulation.Stow)parcels[part].gameObject.SetActive(false);
        ClickGun(Clack.Glove,.40f);
        if(move==Manipulation.Unstow)ClickAt(Clack.Wire,BasketCenter,.46f);
    }
    void FinishHandling(){
        if((action==Manipulation.Drop||action==Manipulation.Stow)&&handlingId>=0&&parcels[handlingId])
            parcels[handlingId].gameObject.SetActive(true);
        action=Manipulation.None;handlingId=-1;manipulationTime=0;
    }
    void CancelHandling(){
        FinishHandling();holster=aimWeight=0;fireTime=5;
        drive=carried=V.zero;previousReport=5;pressPending=false;
        wrist?.ClearCarry();
    }
    void UpdateCarry(float dt){
        if(cargo==null||wrist==null)return;
        UpdateMechanics();SpatterStep(dt);
        scars?.Tick(World,dt);
        bool hide=StowForWatch;
        holster=MoveTowards(holster,hide?1:0,dt*(hide?6.8f:4.25f));
        if(hide){aimWeight=0;pressPending=false;}
        if(action!=Manipulation.None){
            float before=manipulationTime;
            manipulationTime=Min(1,before+dt/manipulationLength);
            bool On(float f)=>before<f&&manipulationTime>=f;
            if(action==Manipulation.Join){
                foreach(var beat in loadBeats)if(On(beat.time))ClickGun(beat.cue,beat.level);
            }
            if(On(.56f)&&(action==Manipulation.Drop||action==Manipulation.Stow)){
                parcels[handlingId].gameObject.SetActive(true);
                ClickAt(action==Manipulation.Stow?Clack.Wire:Clack.Seat,ParcelCenter(handlingId),.47f);
            }
            if(manipulationTime>=1)FinishHandling();
        }
        int model=Held;
        if(action==Manipulation.Drop||action==Manipulation.Stow)model=handlingId;
        bool guide=Held==Receiver&&Lens.sight!=noSight&&!hide&&holster<.12f&&
            (action==Manipulation.None||action==Manipulation.Inspect||manipulationTime>(action==Manipulation.Join?.903f:.72f));
        // Filter real travel, not input. Pushing against a wall must not
        // keep pumping the arms. Braking produces the opposite displacement.
        var motion=body.enabled?Quaternion.Inverse(Quaternion.Euler(0,yaw,0))*body.velocity/Max(.01f,speed):V.zero;
        motion=V.ClampMagnitude(new V(motion.x,0,motion.z),1.88f);
        drive=V.Lerp(drive,motion,1-Exp(-dt*25));
        carried=V.Lerp(carried,drive,1-Exp(-dt*7.8f));
        wrist.Carry(new WeaponPose{model=sidearm,guide=guide,sight=Lens.sight,item=model,rounds=cargo.rounds,joined=cargo.Complete,
            stride=sound.FootPhase,drive=carried,lag=drive-carried,previous=previousReport,
            action=action,pass=action==Manipulation.Join&&handlingId==Magazine,move=manipulationTime,aim=aimWeight,holster=holster,fired=fireTime});
        fireTime+=dt;previousReport+=dt;
    }
    void HandleCargoKeys(float dt,bool mid,bool put,bool fire,bool aim){
        if(cargo==null)return;
        bool ready=!StowForWatch&&holster<.035f&&action==Manipulation.None;
        aimWeight=MoveTowards(aimWeight,ready&&ArmReady&&aim?1:0,dt*(aim?4.76f:3.92f));
        if(!ready||!ArmReady||cargo.rounds<=0)pressPending=false;
        if(!ready)return;
        if(put&&Held>=0){LayDown(false);return;}
        if(mid&&TakeOrJoin(LookForParcel()))return;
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
        cargo.rounds--;previousReport=fireTime;fireTime=0;ReportShot();
        ResolveImpact(new Ray(eye.transform.position,eye.transform.forward));
    }
}
