using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using System.Collections;
using System.IO;
using Unity.Collections;
using Breath=SummerSound.Breath;

public partial class Walk {
    void ReachStop(int w,bool up,bool early=false){
        WatchEnd(w,up,503);
        if(early){nightAge=0;noticed=0;}
        for(int i=0;i<322&&chapter==Beat.Wait;i++)TickVeil(.05f);
    }
    void CantusAngle(float offset){
        var q=Q.LookRotation(puppet.Crown-eye.transform.position)*Q.Euler(0,offset,0);
        eye.transform.rotation=q;
        yaw=q.eulerAngles.y;pitch=Mathf.DeltaAngle(0,q.eulerAngles.x);
    }
    void CantusFrame(float dt=1f/30){
        if(chapter!=Beat.Hook&&chapter!=Beat.Torn&&chapter!=Beat.Rush&&(!AlignedDepth||depthAge>.072f))VeilRender();
        TickVeil(dt);
    }
    void ReadyCall(){
        WatchWindow();
        for(int j=0;j<60&&chapter==Beat.Ready;j++)CantusFrame();
        if(listening!=Listening.Waiting){phaseChoice=.177f;TuneCall();}
        CantusAngle(23);
    }
    void BelowLedge(int w,float z,int dir,float angle){
        SetPassage(w,1,503);nightAge=126;noticed=1;
        V p=new V(-.25f,0,z);p.y=Ground.Height(p)+.018f;
        Place(p,dir>0?0:180,angle);Physics.SyncTransforms();ClearView();VeilRender();
    }
    IEnumerator CantusProof(string path){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetCantusTake")>=0){
            yield return CantusTake(path);yield break;
        }
        int errors=0;
        void Check(bool pass,string label){
            if(!pass)errors++;
            Debug.Log($"CANTUS {(pass?"OK":"FAIL")} {label} w={World} {chapter} at {timer:F2} {visitor.place} {listening}");
        }
        int trace=0,reply=0,focus=0,hook=0;
        float d=0,r=0;
        sound.onBreath=(cue,at)=>{
            float distance=V.Distance(eye.transform.position,at);
            if(cue==Breath.Trace){trace++;d=distance;}
            if(cue==Breath.Reply){reply++;r=distance;}
            if(cue==Breath.Focus)focus++;
            if(cue==Breath.Hook)hook++;
            Debug.Log($"CANTUS heard {cue} distance={distance:F2} at t={timer:F3} {at} in {World}");
        };
        ReadyCall();
        for(int j=0;j<155&&trace==0;j++)CantusFrame();
        Check(trace==1&&visitor.window,"throat at the window");
        for(int j=0;j<25;j++)CantusFrame();
        CantusAngle(9);
        for(int j=0;j<13;j++)CantusFrame();
        Check(listening==Listening.Interrupted&&reply==0,"turn cuts the call");
        for(int j=0;j<44;j++){
            Advance(j<30?V.forward:V.zero,false,false,1f/30);
            CantusFrame();
        }
        Check(reply==1&&r<d*.7f,"second call closer");
        for(int j=0;j<61;j++){
            CantusAngle(0);CantusFrame();
        }
        Snap(path,"01-window",1600);
        Check(focus==1&&noticed==1,"one answer for a sustained look");
        DirectTravel(11);
        Check(!sound.BreathActive&&chapter==Beat.Wait,"quiet on crossing");
        for(int order=0;order<4;order++){
            ReachStop(3,false,true);
            Check(chapter==Beat.Hook&&noticed==0&&hook==order+1&&!tenant.gameObject.activeSelf,"warning before appearance");
            for(int i=0;i<(order==0?24:order==1?120:order==2?137:0);i++)CantusFrame();
            if(order==0){
                for(int i=0;i<40;i++){Advance(V.forward,false,false,1f/30);CantusFrame();}
                Check(chapter==Beat.Wait&&!hookGrip&&!tenant.gameObject.activeSelf,"walk away");
            }else if(order<3){
                DirectTravel(order==1?11:Unlisted);
                Check(!sound.BreathActive&&chapter==Beat.Wait&&!tenant.gameObject.activeSelf,"travel during descent");
            }else{
                for(int j=0;j<240&&chapter!=Beat.Wait;j++){
                    CantusFrame();
                    if(j==118||j==125||j==132||j==138||j==144||j==153||j==165||j==177||j==202)
                        {yield return null;Snap(path,"02-hook"+j,1280);}
                }
                Check(quiet==0&&slammed&&!hookGrip&&chapter==Beat.Wait,"release after seizure");
            }
        }
        sound.onBreath=null;
        foreach(int map in new int[]{3,5,8,12,30}){
            for(int end=0;end<2;end++){
                ReachStop(map,end==1);
                for(int j=0;j<177&&chapter==Beat.Hook;j++)CantusFrame();
                Check(hookGrip&&chapter==Beat.Torn,"wall contact both ends");
            }
        }
        int count=0,success=0;
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            for(int k=0;k<3;k++){
                int slot=k==2?3:k;int seed=441+slot;
                SetPassage(w,slot,seed);nightAge=k==0?10:117;noticed=k==0?0:1;
                if(!TryJamb())continue;
                count++;
                for(int j=0;j<63&&leaningOut;j++)CantusFrame();
                if(!leaningOut||!Glimpse(visitor))continue;
                success++;
                Debug.Log($"JAMB w={w} slot={slot} h={peekFold} both={secondPeek} from={hideAt} to={revealAt} eye={puppet.Face} screen={eye.WorldToViewportPoint(puppet.Face)}");
                if(success<40){
                    CantusAngle(0);eye.fieldOfView=31;
                    yield return null;
                    Snap(path,$"03-jamb{w}-{slot}",1152);
                }
                break;
            }
            if(w%5==0)yield return null;
        }
        Check(success>0,$"jamb readable={success}/{count}");
        int spans=0;
        foreach(int w in new int[]{19,2,4,5,8,12,30,13,18,25,6,22,24,15}){
            bool found=false;
            for(int j=0;j<24&&!found;j++){
                float z=(j%6)*9-6;
                int dir=(j/6)%2==0?1:-1;
                BelowLedge(w,z,dir,j>=12?-10:2);
                if(!TryCling())continue;
                found=true;spans++;
                int frames=0;
                while(soffitTravel<soffitLength&&frames++<350)CantusFrame(.05f);
                Debug.Log($"SOFFIT w={w} z={z} dir={dir} pitch={pitch} {soffitFrom} -> {soffitTo} revealed={encountered} view={eye.WorldToViewportPoint(puppet.Face)}");
                CantusAngle(0);eye.fieldOfView=43;
                for(int i=0;i<10;i++)CantusFrame();
                Check(visibleTime>.06f,"ceiling visible when turned");
                yield return null;Snap(path,$"04-ceiling{w}",1280);
            }
            yield return null;
        }
        Check(spans>0,$"ceilings={spans}");
        SetPassage(3,1,711);PlaceWatcher(9.6f);
        creepingLow=true;BeginRun();chase=Chase.Low;hooking=false;strikeSpent=true;
        float deepest=0;
        for(int j=0;j<35&&chapter==Beat.Rush;j++){
            CantusFrame();deepest=Max(deepest,spiderWeight);
            if(j==12||j==17||j==21||j==24||j==29){
                Debug.Log($"CRAWL {j} {spiderWeight} foot={visitor.foot} hand={puppet.Hand(0)} face={puppet.Face}");
                yield return null;Snap(path,$"05-stride{j}",1280);
            }
        }
        Check(deepest>.97f,"diagonal gait");
        Debug.Log($"CANTUS CHECK errors={errors}");
        Application.Quit(errors==0?0:2);
    }
    // Camera takes use production placement, gait and audio code.
    // Each cut only sets a player position and a reproducible seed.
    void CantusShot(int i){
        float dt=1f/30;
        if(i<240){
            if(i==0)ReadyCall();
            float t=i*dt;
            float find=Ease(2.43f,3.06f,t),look=Ease(4.74f,5.36f,t);
            if(t>3.15f&&t<4.67f)Advance(t<4.13f?V.forward:V.zero,false,false,dt);
            if(t<5.6f)CantusAngle(23-14*find-9*look);
            eye.fieldOfView=56-24*Ease(4.86f,6.41f,t);
        }else if(i<360){
            if(i==240){
                SetPassage(16,0,441);nightAge=51;noticed=0;
                if(!TryJamb())Debug.LogError("TAKE FAIL jamb");
            }
            if(leaningOut){
                float t=(i-240)*dt;
                eye.transform.rotation=Q.LookRotation(revealAt+V.up*1.37f-eye.transform.position);
                eye.fieldOfView=40-8*Ease(.9f,2,t);
            }
        }else if(i<480){
            if(i==360){
                BelowLedge(30,39,1,2);
                if(!TryCling())Debug.LogError("TAKE FAIL ceiling");
            }
            if(chapter==Beat.Soffit){
                float t=(i-360)*dt;
                Q aim=Q.LookRotation(puppet.Crown-eye.transform.position);
                eye.transform.rotation=Q.Slerp(Q.Euler(2,0,0),aim,Ease(.57f,1.24f,t));
                eye.fieldOfView=56-13*Ease(1.4f,2.71f,t);
            }
        }else if(i<540){
            if(i==480){
                SetPassage(3,1,711);PlaceWatcher(12.7f);
                creepingLow=true;BeginRun();chase=Chase.Low;hooking=false;strikeSpent=true;
                eye.transform.rotation=Q.Euler(9,0,0);
            }
        }else if(i<600){
            if(i==540){
                SetPassage(6,1,878);
                if(!TryDrop())Debug.LogError("TAKE FAIL drop");
            }
        }else if(i==600){
            ReachStop(3,false);
            if(chapter!=Beat.Hook)Debug.LogError("TAKE FAIL hook");
        }
        CantusFrame(dt);
        if(i%12==0)Debug.Log($"SHOT {i} {chapter} {visitor.place} phase={timer:F2} weight={spiderWeight:F2} gaze={focusTime:F2} audio={listening} ring={focusPlayed}");
    }
    IEnumerator CantusTake(string folder){
        const int width=1152,height=648,fps=30;
        int duration=26;
        Time.captureFramerate=fps;
        sound.enabled=false;eye.enabled=false;
        int rate=AudioSettings.outputSampleRate;
        Debug.Log($"SCORE CAPTURE {rate} {AudioSettings.speakerMode} renderer {AudioRenderer.Start()}");
        var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var frame=new Texture2D(width,height,TextureFormat.RGB24,false);
        var saved=RenderTexture.active;
        int written=0;
        using(var mix=new BinaryWriter(File.Create(Path.Combine(folder,"Street.f32")))){
            for(int i=0;i<duration*fps;i++){
                CantusShot(i);
                sound.AdvanceScore(1f/fps);
                yield return null;
                eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
                frame.ReadPixels(new Rect(0,0,width,height),0,0,false);
                File.WriteAllBytes(Path.Combine(folder,i.ToString("0000")+".jpg"),frame.EncodeToJPG(94));
                RenderTexture.active=saved;eye.targetTexture=null;
                int n=AudioRenderer.GetSampleCountForCaptureFrame();
                if(n<=0){Debug.LogError("SCORE FAIL no capture samples");Application.Quit(38);yield break;}
                using(var pcm=new NativeArray<float>(n*2,Allocator.Temp)){
                    if(!AudioRenderer.Render(pcm)){Debug.LogError("SCORE FAIL renderer");Application.Quit(39);yield break;}
                    for(int k=0;k<pcm.Length;k++)mix.Write(pcm[k]);
                    written+=n;
                }
                if(i%90==0)Debug.Log($"SCORE FRAME {i} samples={written}");
            }
        }
        AudioRenderer.Stop();Destroy(frame);RenderTexture.ReleaseTemporary(rt);
        bool ok=Abs(written-duration*rate)<rate*.1f;
        Debug.Log($"SCORE MOVIE CHECK {ok} samples={written} rate={rate}");
        Application.Quit(ok?0:39);
    }
}
