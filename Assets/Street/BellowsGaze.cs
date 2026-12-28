using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using Breath=SummerSound.Breath;

public partial class Walk {
    // The second pulse is an acoustic after-image. The actor does not move
    // through a pane or duplicate itself just to put a sound closer.
    enum Listening { Silent, Waiting, Calling, Interrupted, Reply, Spent }
    Listening listening;
    float breathAt,heardAt,breathAngle,firstRange,stillVoice,focusRing;
    bool focusPlayed;
    V breathRay,breathStop,heardFrom;
    void ForgetCall(){
        listening=Listening.Silent;
        focusPlayed=false;focusRing=stillVoice=0;
    }
    void TuneCall(){
        ForgetCall();
        if(chapter!=Beat.Watch||trailing||visitor.overhead||inRecess)return;
        var dist=V.Distance(visitor.foot,eye.transform.position);
        if(dist<7.1f)return;
        float chance=leaningOut?.71f:visitor.window?.62f:.41f;
        if(phaseChoice<chance){
            listening=Listening.Waiting;
            breathAt=leaningOut?peekWait+peekDurationOut*.35f:peeking?peekDuration*.56f:.72f;
            breathAt+=.32f+1.65f*phaseChoice;
            coughAt=99;
        }
    }
    void BreathTick(float dt){
        sound.Ring(dt);
        bool observing=chapter==Beat.Watch||chapter==Beat.Soffit;
        if(!observing&&chapter!=Beat.Leave&&chapter!=Beat.Wait)return;
        if(listening==Listening.Interrupted){
            if(nightAge-heardAt>14||afterTravel>0){
                listening=Listening.Spent;return;
            }
            V v=eye.transform.position;
            float progress=Flat(transform.position-breathStop).magnitude;
            if(progress>1.47f&&nightAge-heardAt>1.11f&&stillVoice<.33f){
                V to=heardFrom-v;
                if(to.magnitude<4)return;
                // The second pulse is in open air on the same bearing.
                heardFrom=v+to.normalized*Min(to.magnitude*.78f,firstRange*.67f);
                sound.Breathe(Breath.Reply,heardFrom,.886f);
                listening=Listening.Reply;heardAt=nightAge;
                breathRay=eye.transform.forward;breathAngle=V.Angle(breathRay,heardFrom-v);
            }
        }else if(listening==Listening.Reply||listening==Listening.Calling){
            bool first=listening==Listening.Calling;
            if(first&&observing&&tenant.gameObject.activeSelf){
                heardFrom=puppet.Crown;sound.MoveBreath(heardFrom,false);
            }
            V ray=eye.transform.forward;
            float angle=V.Angle(ray,heardFrom-eye.transform.position);
            float delta=V.Angle(ray,breathRay);
            bool turn=delta>4.7f&&(angle<12||breathAngle-angle>3.4f);
            if(turn||stillVoice>.18f){
                sound.HushBreath();
                listening=first?Listening.Interrupted:Listening.Spent;
                breathStop=transform.position;heardAt=nightAge;
            }else if(nightAge-heardAt>3.82f)listening=Listening.Spent;
        }
        if(!observing||trailing||watchingBack||!tenant.gameObject.activeSelf)return;
        if(listening==Listening.Waiting&&timer>=breathAt&&stillVoice<.12f&&!recognised){
            heardFrom=puppet.Crown;firstRange=V.Distance(heardFrom,eye.transform.position);
            breathRay=eye.transform.forward;
            breathAngle=V.Angle(breathRay,heardFrom-eye.transform.position);
            if(firstRange<(chapter==Beat.Soffit?3:6)||timer>breathAt+2.4f){listening=Listening.Spent;return;}
            if(breathAngle<5)return;
            sound.Breathe(Breath.Trace,heardFrom,.942f+.084f*phaseChoice);
            listening=Listening.Calling;heardAt=nightAge;
        }
    }
    void AnswerLook(bool steady,float dt){
        if(trailing||watchingBack||windowTail||peeking)return;
        stillVoice=steady?stillVoice+dt:0;
        if(!focusPlayed&&recognised&&stillVoice>=.48f){
            focusPlayed=true;listening=Listening.Spent;coughAt=99;
            focusRing=nightAge;
            sound.Breathe(Breath.Focus,puppet.Face,.913f+.105f*phaseChoice);
        }
        if(focusPlayed){
            sound.MoveBreath(puppet.Face,true);
            if(lostFor>.25f&&nightAge-focusRing>.31f)sound.HushBreath();
        }
    }
    float ThroatOpen=>focusPlayed?.29f*Ease(0,.55f,nightAge-focusRing)*(1-Ease(1.93f,3.05f,nightAge-focusRing)):
        listening==Listening.Calling?.11f*Ease(0,.48f,nightAge-heardAt):0;
}
