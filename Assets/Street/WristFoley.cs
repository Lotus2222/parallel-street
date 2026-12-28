using UnityEngine;

public partial class SummerSound {
    AudioSource press,release,swipe,arc;
    AudioClip[] crackle;
    int discharges;
    internal int PressCount {get;private set;}
    internal int ReleaseCount {get;private set;}
    internal int SwipeCount {get;private set;}
    internal int ArcCount=>discharges;
    void LoadReceiver(){
        AudioSource Near(float pan){
            var s=Voice(false);s.panStereo=pan;s.priority=55;
            return s;
        }
        press=Near(-.13f);release=Near(-.14f);arc=Near(-.18f);swipe=Near(-.08f);
        press.clip=Sample("WristPush");
        release.clip=Sample("WristLift");
        swipe.clip=Sample("WristSwipe");
        crackle=new[]{Sample("WristSpark0"),Sample("WristSpark1"),Sample("WristSpark2")};
    }
    void ReceiverLevels(){
        press.volume=Steps*.49f;release.volume=Steps*.29f;
        swipe.volume=Steps*.36f;arc.volume=Steps*.67f;
    }
    public void StrokeSound(bool broken,bool rapid){
        ReceiverLevels();
        PressCount++;
        press.pitch=rapid?1.055f:1;
        press.Play();
        if(!broken)return;
        arc.clip=crackle[discharges++%crackle.Length];
        arc.Play();
    }
    public void LiftSound(){
        ReceiverLevels();ReleaseCount++;
        release.Play();
    }
    public void DialSound(int sign){
        ReceiverLevels();SwipeCount++;
        swipe.pitch=sign>0?1.02f:.97f;swipe.Play();
    }
}
