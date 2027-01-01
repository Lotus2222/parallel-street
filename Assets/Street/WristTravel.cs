using System.Collections.Generic;
using UnityEngine;

public partial class Walk {
    const double ContactDelay=.205;
    struct WristStroke {
        public double when;
        public int world;
    }
    readonly Queue<WristStroke> keys=new Queue<WristStroke>(5);
    WristRig wrist;
    int planned,preview;
    double lastContact=-100;
    bool wristRaised;
    void ToggleWrist(){
        if(settingsOpen||falling||chapter==Beat.Torn)return;
        wristRaised=!wristRaised;
        if(wristRaised)return;
        preview=0;
        dialAt=double.PositiveInfinity;
        wrist?.Lower(keys.Count==0?World:planned);
    }
    bool wristFailed;
    double dialAt=double.PositiveInfinity,liftAt=double.PositiveInfinity;
    int dialSign;
    void PrepareHands(){
        if(wrist!=null||wristFailed||!terrace)return;
        try{wrist=new WristRig(eye,World,Worlds);}
        catch(System.Exception error){
            wristFailed=true;Debug.LogException(error);
        }
    }
    void ResetHands(){
        punch=default;queuedPunch=false;
        wristRaised=false;planned=preview=0;lastContact=-100;keys.Clear();
        dialAt=liftAt=double.PositiveInfinity;
        wrist?.Reset(isActiveAndEnabled?World:1);
    }
    void WristKeys(double now,int turn,bool hit){
        if(now>=dialAt){
            if(!hit&&preview!=0)sound.DialSound(dialSign);
            dialAt=double.PositiveInfinity;
        }
        if(now>=liftAt){
            if(keys.Count==0||keys.Peek().when+ContactDelay>now+.048)sound.LiftSound();
            liftAt=double.PositiveInfinity;
        }
        // Consume by the original press time. Frame hitches, dial animation and
        // a tenth pending press do not change the interval between taps.
        while(keys.Count>0&&keys.Peek().when+ContactDelay<=now){
            var k=keys.Dequeue();
            sound.StrokeSound(World==Unlisted,now-lastContact<.22);
            TapTab(k.when,k.world);
            liftAt=falling?double.PositiveInfinity:now+.158;
            lastContact=k.when+ContactDelay;
            if(falling)return;
            if(preview==0)wrist?.Arrive(now,World,World==Unlisted);
        }
        if(keys.Count==0)planned=World;
        // The automatic red-button animation does not unlock the selector.
        if(turn!=0&&Held!=Receiver&&wristRaised&&wrist!=null&&wrist.CanDial&&World!=Unlisted){
            if(!hit){
                dialSign=turn;
                dialAt=now+(preview>0?.018:.183);
            }
            int from=preview>0?preview:planned;
            preview=StreetIndex.Step(from,turn);
            wrist?.Browse(now,turn);
        }
        if(!hit)return;
        dialAt=double.PositiveInfinity;
        planned=World==Unlisted?Unlisted:preview>0?preview:StreetIndex.Step(planned);
        preview=0;
        keys.Enqueue(new WristStroke{when=now,world=planned});
    }
    float ThumbTime(double now){
        float after=(float)(now-lastContact);
        // The sample reaches the red button at 261 ms. Compress the approach
        // only, preserving the roll from little finger to thumb.
        if(keys.Count>0){
            double start=keys.Peek().when;
            if(after<.043f&&now+.044<start+ContactDelay)return .261f+after;
            if(start<lastContact+.17){
                double lift=System.Math.Max(start,lastContact);
                float stroke=Mathf.Clamp01((float)((now-lift)/(start+ContactDelay-lift)));
                float down=.261f-.071f*Mathf.Sin(stroke*Mathf.PI);
                return Mathf.Lerp(.261f+after,down,Mathf.SmoothStep(0,1,stroke*2.8f));
            }
            return .261f*Mathf.Clamp01((float)((now-start)/ContactDelay));
        }
        return .261f+after;
    }
    void WristFrame(double now,float dt){
        PassageStep(dt);
        if(wrist==null)return;
        if(!isActiveAndEnabled||settingsOpen||chapter==Beat.Torn||(!proof&&!Application.isFocused)){
            wrist.Show(false);return;
        }
        UpdateCarry(dt);
        int slot=World;
        float stride=Mathf.Clamp01(pace*1.52f)*(LowStance?.55f:1);
        // Use actual horizontal travel on slopes and against obstacles.
        float gait=Mathf.InverseLerp(1.15f,1.77f,groundSpeed);
        wrist.Passage(CrossingFraction,ForcedMotion,departingView==null?0:passageDuration,Lens.flicker);
        wrist.Frame(now,dt,stride,stride*gait,sound.FootPhase,punch,ThumbTime(now),wristRaised,preview>0,slot==Unlisted,
            falling?dropTime:-1,ForcedMotion,Lens.flicker);
        DressHands(slot,dt);
        FollowHands();
    }
    void LateUpdate(){
        if(!proof){PrepareHands();WristFrame(Time.unscaledTimeAsDouble,Mathf.Min(Time.unscaledDeltaTime,.0625f));}
    }
}
