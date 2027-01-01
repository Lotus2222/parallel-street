using System.Collections;
using UnityEngine.Rendering;
using UnityEngine;

public partial class Walk {
    IEnumerator WristProof(string path){
        int failures=0;
        void Verify(bool test,string name){
            Debug.Log("WRIST "+(test?"PASS ":"FAIL ")+name);
            if(!test)failures++;
        }
        Place(start,angle.y,angle.x);DirectTravel(1);
        PrepareHands();
        Verify(wrist!=null,"GPU skin and display");
        double clock=1;
        void Frame(double t,int turn=0,bool hit=false){
            float dt=(float)(t-clock);clock=t;
            groundSpeed=velocity.magnitude/speed;
            if(pace>0)sound.Track(dt*velocity.magnitude,groundSpeed>1.15f);
            if(falling)TickFall(dt);
            else WristKeys(t,turn,hit);
            WristFrame(t,dt);
        }
        void At(double t,string title=null,int turn=0,bool hit=false){
            while(clock+.01666<t)Frame(clock+.01666);
            Frame(t,turn,hit);
            if(title!=null)Snap(path,title,1280);
        }
        At(1.02,null,1);Verify(!wristRaised&&preview==0,"E gated while lowered");
        At(1.1,"Idle");ToggleWrist();
        At(1.115,null,-1);Verify(preview==0,"Q gated during raise");
        At(1.34,"Raised");
        At(1.35,null,-1);At(1.68,"Selector");
        Verify(World==1&&preview==StreetIndex.Spore,"Q wraps without travel");
        At(1.97,null,1);At(2.4,null,1);At(2.83,null,1);At(3.55,"Select");
        Verify(World==1&&preview==4,"E wraps and advances");
        // Also inspect the normal display pass, independent of the offscreen camera used by Snap.
        if(!Application.isBatchMode){
            var target=RenderTexture.GetTemporary(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32);
            var capture=new CommandBuffer{name="Wrist display check"};
            capture.Blit(BuiltinRenderTextureType.CameraTarget,target);
            eye.AddCommandBuffer(CameraEvent.AfterEverything,capture);
            int seen=0;
            void CountEye(Camera source){if(source==eye)seen++;}
            Camera.onPostRender+=CountEye;
            yield return null;yield return null;
            Debug.Log("WRIST DISPLAY automatic draws="+seen);
            // Minimized players can skip the presentation loop. Request the same
            // camera pass explicitly in this case, without redirecting the eye.
            if(seen==0)eye.Render();
            Camera.onPostRender-=CountEye;
            eye.RemoveCommandBuffer(CameraEvent.AfterEverything,capture);
            var save=RenderTexture.active;
            RenderTexture.active=target;
            var display=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            display.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0,false);
            display.Apply();
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(path,"Display.png"),display.EncodeToPNG());
            Debug.Log("WRIST DISPLAY centre "+display.GetPixel(Screen.width/2,Screen.height/2));
            Destroy(display);RenderTexture.active=save;
            RenderTexture.ReleaseTemporary(target);capture.Release();
        }
        At(3.6,null,0,true);At(3.79,"Closing");
        Verify(World==1&&keys.Count==1&&taps==0,"delay before contact");
        At(3.81,"Contact");
        Verify(World==4&&keys.Count==0&&taps==1,"travel at contact");
        At(4.48,"Arrival");ToggleWrist();At(5.25);
        Verify(!wristRaised&&!wrist.CanDial,"F lowers raised hand");
        pace=1;velocity=Vector3.forward*speed;
        At(5.71,"Walking");velocity*=1.88f;
        At(6.36,"Sprint");At(6.64,"SprintOther");
        pace=0;velocity=Vector3.zero;
        At(7.3,null,0,true);ResetTravel();
        At(7.75);Verify(World==4&&taps==0&&keys.Count==0,"cancel pending input");
        for(int i=0;i<10;i++)At(8+i*.107,null,0,true);
        At(9.16,"Rapid");
        Verify(!falling&&taps==9&&World==13,"queued nine");
        At(9.18);Verify(falling&&keys.Count==0,"queued tenth");
        At(9.43,"Threshold");At(9.74,"High");At(10.24,"Descent");At(10.82,"Landed");
        Verify(World==Unlisted&&!falling&&body.isGrounded,"landed in hidden street");
        At(11.06,null,1);Verify(preview==0,"dial locked");
        At(11.21,null,0,true);At(11.49,"Spark");At(12.07,"Corrupt");
        Verify(World==Unlisted&&!falling&&taps==1,"broken button");
        for(int i=1;i<=10;i++)At(13+i*.15,null,0,true);
        At(14.75);Verify(falling&&World==Unlisted,"repeat fall");
        At(16.4);
        DirectTravel(11);At(16.6,"Returned");
        Verify(World==11&&taps==0&&keys.Count==0,"regular street restored");
        At(16.72,null,0,true);
        At(16.77);OpenSettings(true);CloseSettings(false);At(17.36);
        Verify(World==11&&keys.Count==0,"menu cannot release a pending press");
        At(17.4,null,0,true);At(17.45);OnApplicationFocus(false);At(17.8);
        Verify(World==11&&keys.Count==0&&taps==0,"focus loss cancels pending press");
        ToggleWrist();At(18.1,null,-1);At(21.8);
        Verify(wristRaised&&World==11&&preview==10,"raised preview held");
        ToggleWrist();At(21.94,null,1);Verify(!wristRaised&&preview==0,"lowering clears preview");
        DirectTravel(StreetIndex.Portico);
        ToggleWrist();At(22.22,null,1);At(22.57,"Portico");
        At(22.9,null,0,true);At(23.78,"Haifeng");
        Verify(World==StreetIndex.Haifeng,"gloves on reflected street");
        Debug.Log("WRIST CHECK "+(failures==0));
        yield return null;
        Application.Quit(failures==0?0:4);
    }
}
