using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
public partial class Walk {
    Manipulation action;
    int handlingId=-1;
    float manipulationTime,manipulationLength,fireTime=5,aimWeight,holster;
    bool StowForWatch=>wristRaised||keys.Count!=0||falling||departingView!=null||settingsOpen||chapter==Beat.Torn;
    // The preview and live events share the same contacts. The first part
    // of the slide samples is rail travel, before the hard stops.
    static readonly (float time,Clack cue,float level)[] loadBeats={
        (AssemblyBeat.Guide,Clack.Draw,.67f),
        (AssemblyBeat.Lock,Clack.Seat,.85f),
        (.488f,Clack.Transfer,.33f),
        (AssemblyBeat.Draw,Clack.Back,.76f),
        (AssemblyBeat.LetGo,Clack.Forward,.84f)
    };
    void HandleItem(Manipulation move,int part){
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
        wrist?.ClearCarry();
    }
    void UpdateCarry(float dt){
        if(cargo==null||wrist==null)return;
        UpdateMechanics();SpatterStep(dt);
        bool hide=StowForWatch;
        holster=MoveTowards(holster,hide?1:0,dt*(hide?6.8f:4.25f));
        if(hide)aimWeight=0;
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
        wrist.Carry(new WeaponPose{model=sidearm,guide=guide,sight=Lens.sight,item=model,rounds=cargo.rounds,joined=cargo.Complete,
            action=action,pass=action==Manipulation.Join&&handlingId==Magazine,move=manipulationTime,aim=aimWeight,holster=holster,fired=fireTime});
        fireTime+=dt;
    }
    void HandleCargoKeys(float dt,bool mid,bool put,bool fire,bool aim){
        if(cargo==null)return;
        bool ready=!StowForWatch&&holster<.035f&&action==Manipulation.None;
        aimWeight=MoveTowards(aimWeight,ready&&ArmReady&&aim?1:0,dt*5.3f);
        if(!ready)return;
        if(put&&Held>=0){LayDown(false);return;}
        if(mid&&TakeOrJoin(LookForParcel()))return;
        if(!fire||Held!=Receiver||fireTime<.208f)return;
        if(!cargo.Complete){
            ClickGun(Clack.Dry,.41f);return;
        }
        if(cargo.rounds==0){HandleItem(Manipulation.Inspect,Receiver);return;}
        cargo.rounds--;fireTime=0;ReportShot();
        ResolveImpact(new Ray(eye.transform.position,eye.transform.forward));
    }
}
