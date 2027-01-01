using System.Collections;
using System.IO;
using UnityEngine;

public partial class Walk {
    IEnumerator WaveProof(string path){
        int errors=0;
        void Expect(bool ok,string what){
            if(!ok)errors++;
            Debug.Log("WAVE "+(ok?"PASS ":"FAIL ")+what);
        }
        Place(start,angle.y,angle.x);
        DirectTravel(1);PrepareHands();passageProof=true;
        double clock=1;
        void Step(bool tab=false,float turn=0){
            float dt=1f/60;
            yaw+=turn;
            eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
            clock+=dt;
            WristKeys(clock,0,tab);
            Advance(Vector3.back,true,false,dt);
            WristFrame(clock,dt);
        }
        void Inspect(string tag,int w=1152){
            Snap(path,tag,w);
            var other=otherEye.transform;
            float delta=(other.position-eye.transform.position).magnitude;
            Debug.Log($"WAVE VIEW {tag} world={World} phase={CrossingFraction:F3} now={eye.transform.position:F3} old={other.position:F3} delta={delta:F5}");
            Expect(delta<.001f&&Quaternion.Angle(other.rotation,eye.transform.rotation)<.08f&&otherEye.projectionMatrix==eye.projectionMatrix,"two live eyes agree "+tag);
        }
        // At 0% compare both eyes at the same new pose. The outer border is
        // precisely the region that did not exist in a stored departure shot.
        for(int j=0;j<24;j++)Step();
        var before=transform.position;
        Switch(2);
        for(int j=0;j<14;j++){Advance(Vector3.back,true,false,1f/60);yaw+=.86f;}
        eye.transform.localRotation=Quaternion.Euler(-2.5f,yaw,0);
        wrist.Show(false);Inspect("EdgeLive");
        Expect((transform.position-before).magnitude>.7f,"retreated before first render");
        ClearPassage();ShowWorld(1);
        Snap(path,"EdgeReference",1152);
        yield return null;
        Place(start,angle.y,angle.x);
        for(int j=0;j<18;j++)Step();
        before=transform.position;
        for(int j=0;j<88;j++){
            Step(j==0,j>20?.24f:0);
            if(j==10)Snap(path,"Approach",1152);
            if(j==16||j==26||j==37||j==46||j==55||j==68)Inspect("Back"+j);
            if(j==83)Snap(path,"Back83",1152);
            if(j%8==0)yield return null;
        }
        Expect(World==3&&departingView==null&&carry==null&&!Street(1).activeSelf&&transform.position.z<before.z-4,"backpedal with turn");
        Place(start,angle.y,angle.x);
        for(int j=0;j<68;j++){
            Step(j==0||j==23||j==31||j==40,.16f);
            if(j==18||j==37||j==46||j==54||j==64)Inspect("Chain"+j);
            if(j%7==0)yield return null;
        }
        Expect(World==7,"four queued switches while backpedalling");
        OpenSettings(true);CloseSettings(false);
        Expect(!wristRaised&&carry==null&&departingView==null,"reset on settings");
        var baseColliders=new int[Worlds+1];
        for(int j=1;j<=Worlds;j++)
            foreach(var c in Street(j).GetComponentsInChildren<Collider>(true))if(c.enabled)baseColliders[j]++;
        for(int j=1;j<=Worlds;j++){
            int next=StreetIndex.Step(j);
            Place(start,angle.y,angle.x);DirectTravel(j);PassageStep(.01f);ClearPassage();
            Switch(next);
            for(int k=0;k<10;k++)Step(false,-.8f);
            bool safe=departingView!=null&&World==next;
            foreach(var c in Street(j).GetComponentsInChildren<Collider>(true))safe&=!c.enabled;
            Snap(path,"Across"+j,640);
            safe&=departingView!=null&&departingView.view&&World==next&&renderingSlot==0;
            ClearPassage();
            int count=0;
            foreach(var c in Street(j).GetComponentsInChildren<Collider>(true))if(c.enabled)count++;
            foreach(var r in Street(next).GetComponentsInChildren<Renderer>(true))safe&=!r.forceRenderingOff;
            Expect(safe&&!Street(j).activeSelf&&count==baseColliders[j],"restored "+j+" to "+next);
            yield return null;
        }
        // Compare the same view before, within and after the overlap. No hand
        // or camera movement here, so colour changes come from the passage.
        wrist.Show(false);
        void Expose(int from,int to,string label){
            Place(start,angle.y,angle.x);
            DirectTravel(from);ClearPassage();
            Snap(path,label+"Source",1152);
            Switch(to);
            foreach(int percent in new[]{0,14,23,31,39,46,53,59,68,77,86,100}){
                passageTime=passageDuration*(percent*.01f);
                Snap(path,label+percent,1152);
            }
            ClearPassage();
            Snap(path,label+"Target",1152);
            Expect(World==to&&!Street(from).activeSelf&&renderingSlot==0,"exposure "+label);
        }
        Expose(1,2,"Day");yield return null;
        Expose(StreetIndex.Sunshower,3,"Dusk");yield return null;
        Expose(4,StreetIndex.Futuro,"Dawn");yield return null;
        Expose(StreetIndex.Portico,StreetIndex.Paris,"Film");yield return null;
        // A fixed patch of street must be at the same phase when viewed
        // near the edge or centre of the screen. Repeat at a different FOV.
        Place(start,0,18);DirectTravel(1);ClearPassage();
        Switch(2);
        float savedLens=eye.fieldOfView;
        foreach(int percent in new[]{21,29,36,41,44,47,49,52,56,61}){
            passageTime=passageDuration*(percent*.01f);
            Snap(path,"Ground"+percent,960);
            if(percent==36){
                eye.transform.localRotation=Quaternion.Euler(18,23,0);
                Snap(path,"GroundSide",960);
                eye.fieldOfView=73;
                Snap(path,"GroundWide",960);
                eye.fieldOfView=savedLens;
                eye.transform.localRotation=Quaternion.Euler(18,0,0);
            }
        }
        Debug.Log("WAVE GROUND fov="+savedLens);
        ClearPassage();yield return null;
        // Exercise real standing, charging and masked actors. For each render
        // also take an otherwise identical frame without the departing skin.
        // There must be no audible or collidable actor in the destination.
        passageProof=false;veilTest=true;quiet=Grace+1;PrepareVeil();
        void ActorFrames(int to,string tag){
            bool live=tenant&&tenant.gameObject.activeSelf;
            Expect(live,tag+" actor ready");if(!live)return;
            Vector3 chest=puppet.Chest;
            float d=Vector3.Distance(PulseOrigin,chest);
            float hit=radialClock.x+radialClock.y*d/(d+radialClock.z);
            Debug.Log($"WAVE BODY {tag} at={d:F3} t={hit:F4}");
            Snap(path,tag+"Before",1152);
            passageProof=true;
            Switch(to);
            Expect(departingView?.actor!=null&&chapter==Beat.Wait&&!tenant.gameObject.activeSelf,tag+" real pursuit ended");
            if(departingView==null)return;
            void InspectBody(string mark,float phase){
                passageTime=passageDuration*phase;
                var saved=departingView.actor;
                Snap(path,tag+mark,1152);
                departingView.actor=null;
                Snap(path,tag+mark+"Clear",1152);
                departingView.actor=saved;
                Expect(!tenant.gameObject.activeSelf&&chapter==Beat.Wait&&!shell.enabled&&
                    !veilSkin.IsKeywordEnabled("PANE_VIEW")&&veilSkin.GetVector("_ReleaseSphere")==Vector4.zero&&
                    veilSkin.GetVector("_ReleaseBand")==Vector4.zero,tag+" isolated "+mark);
            }
            InspectBody("Contact",0);
            InspectBody("Ahead",hit*.55f);
            // Measure the actual advancing pose, including the last running stride.
            float meet=hit;
            for(int i=0;i<3;i++){
                var actor=departingView.actor;
                var origin=PulseOrigin+departingView.offset;
                if(!actor.Present(this,origin,meet,meet*passageDuration))break;
                float delta=Vector3.Distance(origin,puppet.Chest);
                meet=radialClock.x+radialClock.y*delta/(delta+radialClock.z);
                actor.Conceal(this);
            }
            Debug.Log($"WAVE TOUCH {tag} phase={meet:F4} seconds={meet*passageDuration:F4}");
            InspectBody("Edge",meet-.016f);
            InspectBody("Meet",meet);
            InspectBody("Tail",meet+.012f);
            InspectBody("After",hit+.085f);
            InspectBody("Return",hit+.213f);
            if(tag=="Rush"){
                passageTime=passageDuration*.15f;
                Switch(4);PassageStep(.02f);
                Snap(path,"NextPress",960);
                Expect(carry!=null&&!tenant.gameObject.activeSelf&&!shell.enabled,"actor stays out of second destination");
            }
            ClearPassage();passageProof=false;
            Expect(World==to||tag=="Rush","correct destination "+tag);
        }
        SetPassage(1,0,526);PlaceWatcher(4.4f);
        yield return null;
        ActorFrames(2,"Watch");yield return null;
        SetPassage(3,0,526);PlaceWatcher(8.2f);
        BeginRun();chase=Chase.Drive;
        for(int f=0;f<21&&chapter==Beat.Rush;f++)TickVeil(1f/60);
        Expect(chapter==Beat.Rush,"active rush at contact");
        yield return null;
        ActorFrames(11,"Rush");yield return null;
        WatchWindow();
        for(int j=0;j<110&&(chapter==Beat.Ready||peeking);j++)CantusFrame();
        Expect(visitor.window&&chapter==Beat.Watch,"real window pose");
        if(chapter==Beat.Watch&&visitor.window){
            eye.transform.rotation=Quaternion.LookRotation(puppet.Crown-eye.transform.position,Vector3.up);
            eye.fieldOfView=32;
            yield return null;
            ActorFrames(4,"Pane");
        }
        veilTest=false;
        Debug.Log("WAVE CHECK errors="+errors);
        Application.Quit(errors==0?0:8);
    }

    // Retain both landmarks and small everyday details for the printed atlas.
    IEnumerator FieldBookProof(string path){
        Place(start,angle.y,angle.x);
        Lens.dot=false;
        int photos=0;
        void Frame(string prefix,float x,float z,float a,float b,float lens){
            const int w=1600,h=900;
            Place(new Vector3(x,-.072f*z+.025f,z),a,b);
            eye.fieldOfView=lens;
            var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var prev=RenderTexture.active;
            var target=eye.targetTexture;
            var picture=new Texture2D(w,h,TextureFormat.RGB24,false);
            try{
                eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
                picture.ReadPixels(new Rect(0,0,w,h),0,0);picture.Apply();
                File.WriteAllBytes(Path.Combine(path,prefix+".jpg"),picture.EncodeToJPG(93));
                photos++;
            }finally{
                eye.targetTexture=target;RenderTexture.active=prev;
                Destroy(picture);RenderTexture.ReleaseTemporary(rt);
            }
        }
        for(int i=1;i<=Worlds+1;i++){
            int slot=i==Worlds+1?Unlisted:i;
            ShowWorld(slot);
            if(slot==Unlisted){Shader.SetGlobalFloat("_Noon",6);RecordDoor(false);}
            string label=EarthCode(slot);
            Frame(label+"-A",-.60f,-1.14f,1.34f,-3,58);
            Frame(label+"-B",.18f,51.39f,0,i==15?-12:-2,58);
            Frame(label+"-C",.53f,11.35f,-39,-8,58);
            Frame(label+"-D",-.7f,26.85f,178,-8,54);
            Debug.Log("BOOK "+label+" "+Street(slot).name);
            yield return null;
        }
        Debug.Log("BOOK CHECK photos="+photos);Application.Quit();
    }
}
