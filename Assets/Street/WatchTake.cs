using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    IEnumerator WatchTake(string folder){
        const int width=1280,height=720;
        const float dt=1f/30;
        int frame=0,shots=0;
        var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var print=new Texture2D(width,height,TextureFormat.RGB24,false);
        var saved=RenderTexture.active;
        void Cue(string cue,float pitch,float volume,float pan)=>Debug.Log($"CUE {frame} {cue} {pitch:F4} {volume:F4} {pan:F4}");
        void Capture(){
            eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
            print.ReadPixels(new Rect(0,0,width,height),0,0,false);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,frame.ToString("0000")+".jpg"),print.EncodeToJPG(94));
            frame++;eye.targetTexture=null;RenderTexture.active=saved;
        }
        void StartShot(int w){
            Debug.Log($"SCENE {frame} {StreetIndex.Recording(w)}");
            sound.onCue=(cue,pitch,volume,pan)=>Cue(cue.ToString(),pitch,volume,pan);
            sound.onEcho=Cue;
        }
        void EndShot(string name,bool valid){
            Debug.Log($"TAKE {name} {frame-1} valid={valid} {chapter}");
            sound.onCue=null;sound.onEcho=null;
            if(valid)shots++;
        }
        Q Aim(V p)=>Q.LookRotation(p-eye.transform.position,V.up);
        // The camera cuts out long periods of silence. Each action is
        // played at normal speed with the movement and audio callbacks.
        WatchEnd(21,true,1869);
        StartShot(21);
        timer=8;rest=0;
        for(int k=0;k<175;k++)TickVeil(dt);
        for(int k=0;k<36;k++){TickVeil(dt);Capture();if(k%6==0)yield return null;}
        timer=0;VeilRender();bool fell=TryDrop();
        if(fell){
            float h=flight.from.y-flight.to.y;
            Q axis=eye.transform.rotation;
            for(int k=0,after=0;k<150;k++){
                if(chapter!=Beat.Torn)
                    eye.transform.rotation=Q.Slerp(axis,Aim(puppet.Face),.57f*Ease(3,13,k)*(1-Ease(14,28,k)));
                TickVeil(dt);Capture();
                if(k%4==0)yield return null;
                if(chapter==Beat.Torn&&++after>7)break;
            }
            EndShot($"drop {h:F1}m",chapter==Beat.Torn);
        }else EndShot("no route",false);

        WatchWindow();
        StartShot(3);
        int marked=-1,empty=-1,behind=-1,end=0;
        Q locked=eye.transform.rotation;
        for(int k=0;k<930;k++){
            if(chapter==Beat.Watch&&visitor.window&&!recognised&&!peeking)
                locked=Q.Slerp(locked,Aim(puppet.Face),.34f);
            if(recognised&&marked<0)marked=k;
            if(chapter==Beat.Wait&&empty<0)empty=k;
            if(trailing&&behind<0)behind=k;
            if(chapter!=Beat.Torn){
                eye.fieldOfView=Lerp(56,32,Ease(0,49,k))+(behind>=0?24*Ease(24,42,k-behind):0);
                eye.transform.rotation=behind<0?locked:Q.Slerp(locked,Aim(puppet.Face),Ease(31,51,k-behind));
            }
            TickVeil(dt);
            bool omit=chapter==Beat.Wait&&empty>=0&&k-empty>32&&paneAttention<paneThreshold-.52f;
            if(omit){if(!Snapshot||depthAge>.083f)VeilRender();}
            else Capture();
            if(k%6==0)yield return null;
            if(chapter==Beat.Torn&&++end>6)break;
            if(k>600&&behind<0)break;
        }
        EndShot($"pane at={marked} empty={empty} behind={behind} seen={noticed} silent={quietCharge}",quietCharge&&chapter==Beat.Torn&&noticed==1);

        SetPassage(8,1,934);
        StartShot(8);
        int warningAt=-1;float near=0;
        if(TryTail()){
            Q view=eye.transform.rotation;
            for(int k=0,after=0;k<265;k++){
                if(warningAt<0&&called){warningAt=k;near=Flat(visitor.foot-transform.position).magnitude;}
                if(chapter!=Beat.Torn&&warningAt>=0)
                    eye.transform.rotation=Q.Slerp(view,Aim(puppet.Face),Ease(1,17,k-warningAt));
                TickVeil(dt);Capture();
                if(k%6==0)yield return null;
                if(chapter==Beat.Torn&&++after>8)break;
            }
        }
        EndShot($"behind warning={near:F2}m",warningAt>=0&&near<=4.25f&&chapter==Beat.Torn);

        SetPassage(2,1,100);timer=4;StartShot(2);
        int active=-1;
        for(int k=0,after=0;k<305;k++){
            if(chapter!=Beat.Torn){
                float turn=Ease(27,47,k)-Ease(61,80,k);
                eye.transform.rotation=Q.Euler(-2,turn*170,0);
                if(active>0){
                    var look=Q.Euler(-2,0,0);
                    eye.transform.rotation=Q.Slerp(look,Aim(puppet.Face),Ease(14,36,k-active));
                }
                if(k<114){
                    int before=sound.ShoeContacts;
                    Advance(V.forward,false,false,dt);Physics.SyncTransforms();
                    if(sound.ShoeContacts!=before)sound.CaptureFoot(Cue);
                }
            }
            if(k==96){triggerWait=timer=0;VeilRender();}
            TickVeil(dt);
            if(active<0&&trailing)active=k;
            Capture();if(k%5==0)yield return null;
            if(chapter==Beat.Torn&&++after>8)break;
        }
        EndShot($"checking entry={active}",active>=0&&quietCharge&&chapter==Beat.Torn);
        sound.onCue=null;sound.onEcho=null;
        RenderTexture.ReleaseTemporary(rt);Destroy(print);
        Debug.Log($"TAKE COMPLETE {shots} frames={frame}");
        Application.Quit(shots==4?0:2);
    }
}
