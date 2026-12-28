using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    IEnumerator PassageTake(string folder){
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
        void WalkUp(bool run){
            int step=sound.ShoeContacts;
            Advance(V.forward,run,false,dt);
            Physics.SyncTransforms();
            if(step!=sound.ShoeContacts)sound.CaptureFoot(Cue);
        }
        // Each sequence runs ordinary state updates at 30 Hz. Only the
        // long gaps between appearances and the starting vantage are staged.
        SetPassage(2,1,1401);nightAge=238;noticed=2;
        if(TryJamb()){
            StartShot(2);
            var initial=eye.transform.rotation;
            V point=revealAt+V.up*1.51f;
            bool saw=false;
            for(int k=0;k<165;k++){
                eye.fieldOfView=Lerp(48,32,Ease(12,53,k));
                eye.transform.rotation=Q.Slerp(initial,Aim(point),.45f+.55f*Ease(8,55,k));
                if(chapter!=Beat.Wait)TickVeil(dt);
                Capture();
                if(chapter==Beat.Watch&&Glimpse(visitor))saw=true;
                if(k%5==0)yield return null;
            }
            EndShot("jamb",saw);
        }
        SetPassage(3,0,628);nightAge=135;noticed=1;
        Place(new V(1.82f,VeilGround(5.57f)+.012f,5.57f),0,0);
        Physics.SyncTransforms();
        visitor=haunts[3].Find(s=>s.window&&s.foot.x<0&&Abs(s.foot.z+2.41f)<.05f&&s.foot.y<3);
        if(visitor.pose==6)visitor.pose=5;
        var aim=Aim(visitor.foot+V.up*(visitor.rise*.53f));
        eye.transform.rotation=aim;eye.fieldOfView=39;
        VeilRender();chapter=Beat.Ready;
        StartShot(3);
        int met=-1;
        for(int k=0;k<190;k++){
            if(chapter==Beat.Watch&&!recognised){
                paneAct=PaneAct.Lower;coughAt=99;
                if(!peeking)aim=Q.Slerp(aim,Aim(puppet.Face),.18f);
            }
            if(recognised&&met<0)met=k;
            eye.fieldOfView=Lerp(39,32,Ease(0,53,k));
            eye.transform.rotation=aim;
            if(chapter!=Beat.Wait)TickVeil(dt);
            Capture();if(k%5==0)yield return null;
        }
        EndShot("window",met>=0&&lowPeek>.12f);

        // Two looks over the same shoulder. The actor moves only during
        // the blind interval. Then walk directly at it, still on sighting one.
        SetPassage(8,1,84);nightAge=241;noticed=1;
        if(TryTail()){
            StartShot(8);
            float far=0,near=0;
            int after=0;
            for(int k=0;k<302;k++){
                float turn=Ease(5,26,k)-Ease(38,56,k)+Ease(126,146,k);
                if(chapter!=Beat.Torn){
                    var delta=puppet.Face-eye.transform.position;
                    float heading=Atan2(delta.x,delta.z)*Rad2Deg;
                    if(heading<0)heading+=360;
                    yaw=heading*turn;
                    pitch=Clamp(DeltaAngle(0,Aim(puppet.Face).eulerAngles.x),-28,28)*turn;
                    eye.transform.rotation=Q.Euler(pitch,yaw,0);
                    if(k>158&&chapter==Beat.Watch)WalkUp(true);
                }
                if(chapter!=Beat.Wait)TickVeil(dt);
                if(k==30)far=Flat(visitor.foot-transform.position).magnitude;
                if(k==148)near=Flat(visitor.foot-transform.position).magnitude;
                Capture();if(k%5==0)yield return null;
                if(chapter==Beat.Torn&&++after>5)break;
            }
            EndShot($"follow {far:F2}m -> {near:F2}m counter={provokedAtCloseRange}",far-near>1&&chapter==Beat.Torn);
        }
        SetPassage(22,1,15401);
        if(TryRecess()){
            StartShot(22);
            int after=0;var axis=eye.transform.rotation;bool sprang=false;
            for(int k=0;k<190;k++){
                if(k>=14&&inRecess)WalkUp(false);
                if(chapter!=Beat.Wait)TickVeil(dt);
                if(diving)sprang=true;
                if(chapter!=Beat.Torn){
                    var look=inRecess||diving?axis*Q.Euler(4,previousFlank*(inRecess?5:18),0):Aim(puppet.Face);
                    eye.transform.rotation=Q.RotateTowards(eye.transform.rotation,look,dt*83);
                }
                Capture();if(k%5==0)yield return null;
                if(chapter==Beat.Torn&&++after>5)break;
            }
            EndShot("recess",sprang&&chapter==Beat.Torn);
        }
        SetPassage(21,1,448);
        nightAge=140;noticed=1;PlaceWatcher(4.75f);
        StartShot(21);
        for(int k=0,after=0;k<114;k++){
            if(k>15&&chapter==Beat.Watch)WalkUp(false);
            if(chapter!=Beat.Torn)eye.transform.rotation=Q.RotateTowards(eye.transform.rotation,Aim(puppet.Face),dt*62);
            if(chapter!=Beat.Wait)TickVeil(dt);
            Capture();if(k%5==0)yield return null;
            if(chapter==Beat.Torn&&++after>6)break;
        }
        EndShot("close",provokedAtCloseRange&&chapter==Beat.Torn);
        sound.onCue=null;sound.onEcho=null;RenderTexture.ReleaseTemporary(rt);Destroy(print);
        Debug.Log($"TAKE COMPLETE {shots} frames={frame}");
        Application.Quit(shots==5?0:2);
    }
}
