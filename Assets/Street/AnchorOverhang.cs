using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using Cry=SummerSound.Cry;
using Breath=SummerSound.Breath;

public partial class Walk {
    V hookStand,hookForward,hookRight,hookEar;
    float hookSide,hookSpace,hookReach,hookStart,hookDelay;
    bool hookClosing,hookRetreat,hookGrip;
    bool AgainstEnd=>transform.position.z>49.71f||
        transform.position.z<(World==8?AeroBackStop+1.58f:-11.83f);
    void ClearOverhang(){
        hookReach=hookStart=hookDelay=0;
        hookClosing=hookRetreat=hookGrip=false;
    }
    // Wait for sustained stationary play at the stop, not a visit to the
    // railing. There is a separate, longer grace for a first encounter.
    bool AtStop(float dt){
        if(!AgainstEnd||jumping||afterTravel>0||StudyingPane||
                !HoldingEnd&&Direction(eye.transform.forward).z*Sign(transform.position.z)>-.65f){
            hookDelay=0;return false;
        }
        if(!HoldingEnd){hookDelay=0;return true;}
        hookDelay+=dt;
        if(hookDelay<(MayHunt?1.4f:7.4f))return true;
        if(!BeginHook()){
            hookDelay=0;
            return false;
        }
        return true;
    }
    bool BeginHook(){
        if(Refuge(World)||quiet<Grace||afterTravel>0||chapter!=Beat.Wait||!HoldingEnd||!AgainstEnd)return false;
        V at=eye.transform.position;
        V inward=V.forward*(-Sign(transform.position.z));
        V ahead=Direction(Direction(eye.transform.forward)+inward*.46f);
        if(V.Dot(ahead,inward)<.68f)return false;
        V right=V.Cross(V.up,ahead);
        // Find a shallow volume over the actual, reachable side of the stop.
        // Short canopies require a more tightly flexed back.
        int first=transform.position.x>0?-1:1;
        float best=-1;
        for(int side=first,m=0;m<2;m++,side=-side){
            V mid=at+ahead*.581f+right*(side*.085f);
            for(int i=0;i<=5;i++){
                float space=1-i*.2f;
                if(space<=best)break;
                if(Headroom!=null&&(!Headroom.Open(mid,.293f,-.1f,1.045f+space*.925f)||
                   !Headroom.Open(mid+ahead*.286f,.205f,-.19f,.653f+.63f*space)))continue;
                if(Physics.Linecast(at,mid+ahead*.292f+V.up*.173f,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.collider!=body)continue;
                best=space;hookSide=side;
            }
        }
        if(best<0)return false;
        hookSpace=best;
        hookStand=transform.position;hookEar=at;
        hookForward=ahead;hookRight=right;
        hookStart=MayHunt?2.48f:3.27f;
        hookReach=0;hookRetreat=hookGrip=hookClosing=false;
        chapter=Beat.Hook;timer=bodyClock=0;
        visitor=Figure(transform.position,8,"overhang",0);
        visitor.overhead=true;intent=Intent.Ambush;
        ForgetCall();doorPending=markPane=false;
        if(vacantRoom)ShutRoom();
        sound.StopPursuit();
        sound.Breathe(Breath.Hook,at-ahead*1.4f+V.up*1.18f+right*(hookSide*.62f),.976f);
        return true;
    }
    V MaskOnHook(float reach){
        float arc=Ease(0,.62f,reach);
        // A slow, uneven hinge. Show the mask first, then bring
        // the jaw the last few centimetres to the player's eyes.
        float lower=.88f*Ease(.11f,.766f,reach)+.12f*Ease(.76f,.978f,reach);
        V reveal=hookEar+hookForward*Lerp(.128f,.738f,arc);
        reveal+=V.up*Lerp(.608f+.54f*hookSpace,.036f,lower);
        return reveal+hookRight*hookSide*Lerp(.18f,.029f,lower);
    }
    void ShowHook(V mask,V target,float grip,float crush){
        if(!tenant.gameObject.activeSelf){
            tenant.gameObject.SetActive(true);
            if(puppet.surface.HasPropertyBlock())puppet.surface.SetPropertyBlock(null);
            shell.enabled=false;
            veilSkin.SetColor("_Dye",LocalDye(World));
        }
        puppet.Invert(mask,hookForward,target,hookReach,grip,crush,hookSide,bodyClock,hookSpace);
    }
    void HookTick(float dt){
        V at=eye.transform.position;
        float walked=Flat(transform.position-hookStand).magnitude;
        if(!hookRetreat&&(walked>.79f||jumping||!AgainstEnd&&walked>.37f)){
            hookRetreat=true;sound.HushBreath();
        }
        if(hookRetreat){
            hookReach=MoveTowards(hookReach,0,dt*2.16f);
            if(hookReach<=0){ClearLookout();VeilWait(Dice(9,18));return;}
        }else{
            float u=timer-hookStart;
            hookReach=Clamp01(u/1.89f);
            if(!hookClosing&&u>=-.52f){
                hookClosing=true;
                sound.Breathe(Breath.Focus,hookEar-hookForward*.29f+V.up*.71f,.735f);
            }
            if(hookReach<=0)return;
        }
        V mask=MaskOnHook(hookReach);
        if(hookRetreat){
            // Step out over the walker's shoulder, never through their lens.
            float advance=V.Dot(at-hookEar,hookForward);
            mask+=hookForward*Max(0,advance)+V.up*.38f*(1-hookReach);
        }
        sound.MoveBreath(mask,true);
        if(!hookRetreat&&hookReach>.16f&&
           (V.Dot(mask-at,hookForward)<.45f&&hookReach>.52f||
            V.Distance(mask,at)<.43f||V.Distance(mask,at)>2.12f))hookRetreat=true;
        if(!hookRetreat&&hookReach>.53f&&
           Physics.Linecast(at,mask,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.collider!=body)
            hookRetreat=true;
        if(hookRetreat)sound.HushBreath();
        ShowHook(mask,at,0,0);
        if(hookRetreat||hookReach<1)return;
        if(V.Distance(mask,at)>1.01f||Min(V.Distance(puppet.Hand(0),at),V.Distance(puppet.Hand(1),at))>.56f){
            hookRetreat=true;sound.HushBreath();return;
        }
        // Contact, not the warning, takes control of the camera.
        hookGrip=true;gripStart=at;caughtView=eye.transform.rotation;
        caughtLens=eye.fieldOfView;slammed=false;
        chapter=Beat.Torn;timer=0;velocity=V.zero;gravity=pace=0;jumping=false;
        ResetTravel();sound.SilenceShoes();
    }
    void InvertedSeizure(){
        float t=timer;
        float close=Ease(.06f,.48f,t),snap=Ease(.61f,.833f,t);
        float down=Ease(.855f,1.49f,t),recoil=Ease(.93f,1.77f,t);
        float shake=.011f*Sin(t*66)*close*(1-down);
        V head=gripStart+V.up*((.187f+.12f*hookSpace)*close-.23f*snap+shake)
               +hookForward*(.061f*close+.08f*snap)+hookRight*(hookSide*.072f*snap);
        V floor=transform.position+V.up*.203f+hookForward*.12f;
        V view=V.Lerp(gripStart,V.Lerp(head,floor,down),ForcedMotion);
        V axis=transform.position+V.up*Clamp(view.y-transform.position.y,.2f,1.59f);
        if(Physics.Linecast(axis,view,out var hit,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&hit.collider!=body)
            view=V.Lerp(axis,view,.05f);
        V mask=MaskOnHook(1)+V.up*((.132f+.14f*hookSpace)*close-.21f*snap+.86f*recoil);
        mask+=hookForward*(-.08f*close+.063f*snap)-hookRight*(hookSide*.104f*snap);
        float along=V.Dot(mask-view,hookForward);
        if(along<.534f)mask+=hookForward*(.534f-along);
        hookReach=1-recoil*.97f;
        ShowHook(mask,view,close*(1-recoil),snap*(1-recoil));
        eye.transform.position=view;
        V aim=puppet.Face-view+hookRight*shake;
        Q hold=Q.LookRotation(aim,V.up);
        Q fallen=Q.LookRotation(hookForward*1.21f+V.up*.32f);
        eye.transform.rotation=Q.Slerp(caughtView,Q.Slerp(hold,fallen,down),Ease(0,.197f,t)*ForcedMotion)*
            Q.Euler(0,0,hookSide*(close*5-snap*33-down*49)*ForcedMotion);
        eye.fieldOfView=Lerp(caughtLens,Lerp(caughtLens,62,Ease(0,.24f,t))-5*close+9*snap,ForcedMotion);
        puppet.Resist(eye.transform,Ease(.04f,.266f,t)*(1-Ease(.75f,1.04f,t)),t);
        if(!slammed&&t>=.635f){
            slammed=true;sound.Utter(Cry.Seize,puppet.Hand(0),.843f);
        }
    }
}
