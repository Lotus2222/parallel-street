using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public partial class Walk {
    IEnumerator PassageOpticsProof(string path){
        int failures=0;
        void Check(bool ok,string label){
            Debug.Log("OPTICS "+(ok?"PASS ":"FAIL ")+label);
            if(!ok)failures++;
        }
        Place(start,angle.y,angle.x);PrepareHands();
        if(wrist==null){Debug.LogError("OPTICS no wrist");Application.Quit(4);yield break;}
        double time=5;
        void Step(float delta,int turn=0,bool tab=false){
            time+=delta;
            if(falling)TickFall(delta);else WristKeys(time,turn,tab);
            WristFrame(time,delta);
        }
        void Wait(float seconds){
            int n=Mathf.CeilToInt(seconds*60);
            for(int i=0;i<n;i++)Step(seconds/n);
        }
        void View(string file){
            Snap(path,file,1152);
            Debug.Log($"OPTICS FRAME {file} slot={World} phase={CrossingFraction:F3} wet={wrist.Moisture:F3} film={wrist.Monochrome:F3}");
        }
        void Swipe(int sign,string name){
            DirectTravel(StreetIndex.Spore);Step(.016f);ToggleWrist();Wait(.29f);
            int tapsBefore=sound.SwipeCount;
            Step(.016f,sign);Wait(.27f);View(name+"Begin");
            float first=wrist.GlassY,row=wrist.Dial;
            Wait(.17f);View(name+"End");
            float dy=wrist.GlassY-first,rows=wrist.Dial-row;
            Debug.Log($"OPTICS SWIPE {name} glass={dy:F3} rows={rows:F3}");
            int expected=sign<0?StreetIndex.Matera:1;
            Check(sign*dy>.4f&&sign*rows>.2f&&preview==expected&&sound.SwipeCount==tapsBefore+1,name+" drag follows labels");
        }
        Swipe(-1,"Q");Swipe(1,"E");yield return null;
        DirectTravel(StreetIndex.Portico);Step(.016f);
        Wait(.23f);View("Idle");
        ToggleWrist();Wait(.26f);Step(.016f,1);Wait(.35f);View("Dial");
        Step(.016f,0,true);Wait(.89f);View("Day");
        DirectTravel(StreetIndex.Paris);ToggleWrist();Wait(.25f);Step(.016f,1);Wait(.4f);View("Print");
        Check(wrist.Monochrome>.999f,"Paris film covers the whole rig");
        DirectTravel(4);ToggleWrist();Wait(.25f);Step(.016f,1);Wait(.105f);yield return null;
        Wait(.8f);View("RainStart");Wait(1.8f);View("Rain");
        Check(wrist.Moisture>.65f,"rain uptake");
        yield return null;
        DirectTravel(StreetIndex.Sunshower);ToggleWrist();Wait(.25f);Step(.016f,1);Wait(.92f);View("Shower");
        DirectTravel(StreetIndex.Moor);ToggleWrist();Wait(.25f);Step(.016f,1);Wait(.88f);View("Fell");
        yield return null;
        DirectTravel(StreetIndex.Futuro);ToggleWrist();Wait(.25f);Step(.016f,1);Wait(.88f);View("Drying");
        float remaining=wrist.Moisture;Wait(18);
        Check(remaining>.3f&&wrist.Moisture<.001f,"retained water evaporates");
        DirectTravel(StreetIndex.Expressionism);ToggleWrist();Wait(.25f);Step(.016f,1);Wait(.84f);View("Ink");
        DirectTravel(StreetIndex.Portico);ToggleWrist();Wait(.25f);Step(.016f,1);Wait(.82f);View("Sun");
        Place(start,-119,-2);Step(.016f);View("Turn");
        Place(start,angle.y,angle.x);
        yield return null;
        DirectTravel(1);
        float bright=-1,dark=2;
        Vector3 lit=start,shade=start;
        for(int j=0;j<12;j++){
            float z=-4+j*4.65f;
            var spot=new Vector3(j%2==0?-1.77f:1.77f,-.072f*z+.03f,z);
            Place(spot,angle.y,angle.x);Step(.016f);
            float sun=wrist.ReadSunForCheck();
            Debug.Log("OPTICS SUN "+spot+" visibility="+sun);
            if(sun>bright){lit=spot;bright=sun;}
            if(sun<dark){shade=spot;dark=sun;}
        }
        Check(dark>=0&&bright>dark+.38f,"street geometry changes sunlight");
        Place(lit,angle.y,angle.x);Step(.016f);View("StreetLight");
        Place(shade,angle.y,angle.x);Step(.016f);View("StreetShade");
        yield return null;
        Place(start,angle.y,angle.x);passageProof=true;
        Step(.016f);Wait(.24f);Step(.016f,0,true);Wait(.16f);View("Before");
        Check(keys.Count==1&&World==1&&departingView==null,"pending stroke keeps street live");
        Wait(.06f);View("Contact");Check(World==3&&departingView!=null,"contact opens passage");
        Wait(.17f);View("Far");
        Wait(.145f);View("Open");
        Wait(.145f);View("Middle");
        Check(wrist.SplitAmount>.7f&&sound.PressCount>0&&sound.ReleaseCount>0,"hand echoes and contact sound");
        Wait(.14f);View("Drift");
        // Also render to the actual game target. A hidden Windows player can
        // skip every screen draw, even with runInBackground enabled.
        if(!Application.isBatchMode){
            var screen=RenderTexture.GetTemporary(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32);
            var buffer=new CommandBuffer{name="Street passage display check"};
            buffer.Blit(BuiltinRenderTextureType.CameraTarget,screen);
            var save=RenderTexture.active;
            var capture=new Texture2D(screen.width,screen.height,TextureFormat.RGB24,false);
            eye.AddCommandBuffer(CameraEvent.AfterEverything,buffer);
            try{
                eye.Render();
                RenderTexture.active=screen;
                capture.ReadPixels(new Rect(0,0,screen.width,screen.height),0,0,false);
                capture.Apply(false);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(path,"Display.png"),capture.EncodeToPNG());
                Check(capture.GetPixel(screen.width/2,screen.height/2).maxColorComponent>.015f,"screen presentation");
            }finally{
                eye.RemoveCommandBuffer(CameraEvent.AfterEverything,buffer);buffer.Release();
                RenderTexture.active=save;
                Destroy(capture);RenderTexture.ReleaseTemporary(screen);
            }
        }
        Wait(.14f);View("Near");
        Wait(.165f);View("Finish");
        Wait(.235f);View("After");
        Check(wrist.SplitAmount==0,"no afterimage on arrival");
        Check(departingView==null&&carry==null&&World==3,"both live layers released");
        yield return null;
        DirectTravel(StreetIndex.Paris);Wait(.49f);View("ToPrint");
        Wait(.72f);View("PrintEnd");Check(wrist.Monochrome>.999f,"colour drains with channel");
        Lens.motion=2;float fov=eye.fieldOfView;
        DirectTravel(4);Wait(.2f);
        yaw+=12;eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);Step(.02f);
        View("TurnInTransit");
        Wait(.65f);View("Stable");
        Check(wrist.SplitAmount==0,"stable hands do not split");
        Check(eye.fieldOfView==fov&&CrossingFraction>.6f&&wrist.Monochrome<.24f,"stable transition follows the eye");
        Wait(.35f);Step(.01f,0,true);Wait(.13f);View("Pending");
        OpenSettings(true);CloseSettings(false);Wait(.45f);
        Check(World==4&&carry==null&&departingView==null&&keys.Count==0,"menu cancels held destination");
        yield return null;
        Lens.motion=0;
        DirectTravel(StreetIndex.Sunshower);Wait(1.22f);
        DirectTravel(3);
        var from=transform.position;
        for(int step=0;step<20;step++){
            Advance(Vector3.forward,true,false,1f/60);
            Step(1f/60);
        }
        View("Running");
        Check(transform.position.z>from.z+.29f&&departingView!=null,"locomotion remains live during passage");
        Wait(.86f);
        OpenSettings(true);selected=4;CloseSettings(true);
        Check(World==4&&departingView!=null,"menu travel uses channel");
        Wait(1.15f);
        for(int j=0;j<10;j++){
            Step(.006f,0,true);Wait(.111f);
            if(j==5)View("Rapid");
            yield return null;
        }
        Wait(.14f);Check(falling&&departingView==null&&carry==null,"tenth press discards passage");
        Wait(.5f);View("Fall");
        int arcs=sound.ArcCount;
        Check(arcs==0,"no short circuit on ordinary presses");
        Wait(1.2f);Step(.01f,0,true);Wait(.28f);View("Short");
        Check(sound.ArcCount==arcs+1&&wrist.SplitAmount==0,"spark sound without hand split");
        Check(World==Unlisted&&keys.Count==0&&departingView==null&&carry==null&&!falling,"no channel for a broken receiver");
        // Return through an ordinary entrance, then run one more transfer with
        // a full render each frame, as in play. This also exercises resuming
        // the receiver after a short circuit without carrying over its tape.
        DirectTravel(1);Place(start,angle.y,angle.x);
        Step(.016f);Wait(.64f);
        int crossingFrames=0;
        var origin=transform.position;
        for(int i=0;i<91;i++){
            Advance(Vector3.forward,true,false,1f/60);
            yaw+=.17f;
            eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
            Step(1f/60,0,i==2);
            if(departingView!=null)crossingFrames++;
            if(i==43)View("Stride");
            else if(!Application.isBatchMode)eye.Render();
            else if(i%6==0){
                var temp=RenderTexture.GetTemporary(768,432,24);
                var target=eye.targetTexture;
                var active=RenderTexture.active;
                try{eye.targetTexture=temp;eye.Render();}
                finally{eye.targetTexture=target;RenderTexture.active=active;RenderTexture.ReleaseTemporary(temp);}
            }
            yield return null;
        }
        Debug.Log($"OPTICS CONTINUOUS frames={crossingFrames} yaw={yaw-angle.y:F2} distance={Vector3.Distance(origin,transform.position):F2}");
        Check(World==3&&crossingFrames>=64&&crossingFrames<=67&&transform.position.z>origin.z+1&&
            departingView==null&&carry==null,"running turn through full passage after returning");
        // Let the final light probes, submitted cameras and async readbacks retire.
        for(int i=0;i<4;i++)yield return null;
        Debug.Log("OPTICS CHECK errors="+failures);
        Application.Quit(failures==0?0:5);
    }
}
