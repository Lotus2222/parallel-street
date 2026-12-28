using UnityEngine;
using System.Collections;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Walk {
    IEnumerator MeridianPoses(string folder){
        DirectTravel(3);PrepareVeil();
        V point=new V(0,-.072f*15.2f+.017f,15.2f);
        for(int i=0;i<8;i++){
            Place(new V(i<4?.02f:2.54f,-.072f*11.7f+.025f,11.7f),0,0);
            eye.transform.rotation=Quaternion.LookRotation(point+V.up*1.071f-eye.transform.position);
            eye.fieldOfView=i<4?42:35;
            anchorDirection=V.back;
            var pose=Gesture(new Site{foot=point},i*.072f);
            pose.phase=i*PI*.5f+.32f;pose.run=1;pose.raise=1;
            pose.look=point+V.back*5+V.up*1.61f;
            puppet.Perform(pose);
            yield return null;
            Snap(folder,"Stride"+i,960);
        }
        HideVeil();
        yield return null;
    }
    // Capture only. The regular director and sound mixer have no demo timeline.
    void MeridianScene(float t){
        int slot=t<10?7:t<19?12:t<24?8:t<33?30:t<44?28:t<51?6:t<58?26:3;
        if(t<32){quiet=nightAge=pressure=0;}
        else{quiet=Grace;nightAge=HuntAge+100;pressure=6;}
        bool enter=World!=slot;
        if(enter){
            if(t>=33)Debug.Log($"SCORE TOUR exit {World} voices={sound.CueCount}");
            DirectTravel(slot);
            if(t>=44)sound.CueSoon();
        }
        float S(float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,t));
        void Move(float x,float z,float a,float b,float fov){
            Place(new V(x,-.072f*z+.025f,z),a,b);
            eye.fieldOfView=fov;
        }
        if(t<5){
            float u=S(0,5);
            Move(-.41f+.74f*u,-1.1f+1.91f*t,8-38*u,-7-4*u,64);
        }else if(t<10){
            float u=S(5,10);
            Move(-.31f+.55f*u,47.13f+.88f*(t-5),-11+15*u,-6-4*u,67);
        }else if(t<15){
            float u=S(10,15);
            Move(.24f-.52f*u,.63f+2.12f*(t-10),-21+22*u,-6-9*u,66);
        }else if(t<19){
            float u=S(15,19);
            Move(-.57f+.36f*u,48.23f+.82f*(t-15),-19+28*u,-3,58);
        }else if(t<24){
            float u=S(19,24);
            Move(-1.95f+1.13f*u,1.19f+2.63f*u,-54,4,54-8*u);
            eye.transform.rotation=Quaternion.LookRotation(sound.DisplayCenter-eye.transform.position);
        }else if(t<29){
            float u=S(24,29);
            Move(-.45f+.64f*u,.34f+1.63f*(t-24),63-42*u,-1-4*u,64);
        }else if(t<33){
            float u=S(29,33);
            Move(.1f,48.86f+.66f*(t-29),-7+9*u,-3,62-8*u);
        }else if(t<44){
            float u=S(33,44);
            Move(-.12f-.38f*u,15.6f+.67f*(t-33),17+58*u,-7-9*u,63);
        }else if(t<51){
            float u=S(44,51);
            Move(-.15f+.63f*u,5.6f+1.3f*(t-44),-20+47*u,-9-9*u,68);
        }else if(t<58){
            float u=S(51,58);
            Move(-.82f+1.35f*u,44.22f+1.01f*(t-51),-27+39*u,-1-3*u,57);
        }else{
            if(enter){
                Move(0,1.7f,0,3,57);PrepareVeil();
                var p=new V(0,0,30.85f);p.y=Ground.Height(p);
                visitor=new Site{foot=p};anchorDirection=V.back;
                quietCharge=true;bodyClock=0;BeginRun();
            }
            float dt=(t<62?.3f:1f)/30;
            eye.transform.localPosition=V.up*height;
            eye.transform.localRotation=Quaternion.Euler(3,0,0);
            if(chapter==Beat.Rush){timer+=dt;bodyClock+=dt;Pursue(dt);}
            if(t<62){
                float u=S(58,62);
                eye.transform.position=visitor.foot+new V(2.19f-1.54f*u,1.24f+.33f*u,-2.84f-.86f*u);
                eye.transform.rotation=Quaternion.LookRotation(visitor.foot+V.up*1.017f-eye.transform.position);
                eye.fieldOfView=42;
            }else eye.fieldOfView=57;
            if(t>63.94f)Debug.Log($"SCORE TOUR final {chapter} {paceLength:0.00}m voices={sound.CueCount}");
        }
    }
}

public partial class SummerSound {
    internal int CueCount=>events;
    internal void CueSoon()=>answerAt=.58f;
}
