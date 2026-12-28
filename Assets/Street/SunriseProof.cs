using UnityEngine;
using System.Collections;
public partial class Walk {
    void DawnViews(string path,int width,bool compare,System.Action<string> before=null,System.Action<string> during=null){
        void Take(string name,float x,float z,float turn,float tilt,float field=56,bool pair=false){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);
            eye.fieldOfView=field;
            depthWait=0;depthWorld=0;
#if UNITY_EDITOR
            if(!Application.isPlaying)eye.GetComponent<RainOptics>().StudyShower(this);
#endif
            Snap(path,name,width);
            if(!compare||!pair)return;
            before?.Invoke(name);
            rawDawn=true;depthWait=0;depthWorld=0;
            Snap(path,name+"-Base",width);
            during?.Invoke(name);
            rawDawn=false;
        }
        Take("Street",start.x,start.z,angle.y,angle.x,56,true);
        Take("Jetty",-1.88f,1.42f,-36,9,52);
        Take("Fourteen",-.58f,1.76f,70,-3,63,true);
        Take("Cycle",-.37f,4.63f,91,14,43);
        Take("Harbour",-1.76f,15.3f,-34,6,47,true);
        Take("Luggers",-1.66f,26.2f,-92,6,56);
        Take("Paving",1.14f,21.38f,-12,36,56);
        Take("Quay",.89f,34.5f,-17,1,52);
        Take("Dories",-1.92f,49.25f,-32,12,52);
        Take("Impression",-.54f,51.38f,-25,1,44,true);
        Take("Basin",.63f,51.5f,-6,3,58);
        Take("Return",-.34f,46.83f,173,-4,59,true);
        Take("Clouds",.06f,17.86f,-12,-32,59);
        // Look uphill from the lamp and both sides of the head of the quay.
        Take("Uphill",-.56f,1.7f,-147,-10.6f,56,true);
        Take("Terrace",1.86f,-8.32f,-163,-11,62);
        Take("Corner",-2.28f,-12.95f,-127,2,64);
        Take("SeaWall",-2.28f,-5.31f,-124,12,58);
        Take("South",.84f,12.73f,-142,-3,53);
        Take("Landing",-1.95f,1.18f,-109,6,49);
        Take("Treads",-2.32f,-9.12f,-108,24,64);
        Take("Cafe",.04f,-12.84f,-178,-9,61);
    }
#if UNITY_EDITOR
    public void StudySunrise(string path){
        Atmosphere(StreetIndex.Sunrise);
        DawnViews(path,1280,true);
    }
#endif
    // Render a real camera sweep in unattended builds, with a readback at
    // each end so the measurement includes GPU work.
    void TestPortCost(){
        const int w=1440,h=810,count=48;
        var previous=RenderTexture.active;
        var before=eye.targetTexture;
        var target=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
        var look=eye.transform.localRotation;
        void Sync(){
            RenderTexture.active=target;
            pixel.ReadPixels(new Rect(w/2,h/2,1,1),0,0,false);
            RenderTexture.active=previous;
        }
        try{
            eye.targetTexture=target;
            for(int pass=0;pass<2;pass++){
                rawDawn=pass==0;
                eye.transform.localRotation=look;
                for(int i=0;i<6;i++)eye.Render();
                Sync();
                var watch=System.Diagnostics.Stopwatch.StartNew();
                for(int i=0;i<count;i++){
                    float t=i/(float)(count-1);
                    eye.transform.localRotation=Quaternion.Euler(-3+11*t,angle.y-37*t,0);
                    eye.Render();
                }
                Sync();
                watch.Stop();
                Debug.Log($"SUNRISE RENDER kuwahara={!rawDawn} {w}x{h} MSAA={target.antiAliasing} {count} renders avg={watch.Elapsed.TotalMilliseconds/count:F2}ms");
            }
        }finally{
            eye.transform.localRotation=look;rawDawn=false;
            eye.targetTexture=before;RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(target);Destroy(pixel);
        }
    }
    IEnumerator SunriseProof(string path){
        const int w=StreetIndex.Sunrise;
        var fleet=Street(w).GetComponent<SunriseHarbour>();
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var original=bike.sharedMesh;
        var collider=bike.GetComponent<BoxCollider>();
        var position=bike.transform.position;
        var rotation=bike.transform.rotation;
        bool ok=true;
        void Check(bool pass,string title){
            ok&=pass;
            Debug.Log("SUNRISE "+(pass?"PASS ":"FAIL ")+title);
        }
        DirectTravel(w-1);
        Place(start,angle.y,angle.x);
        TapTab(2);
        yield return null;
        Check(World==w&&Worlds==StreetIndex.Total&&EarthCode(w)=="earth-1872"&&TravelSlot(13,true)==w&&
              !Refuge(World)&&sound.Audible(w)&&transform.position==start,"slot, shortcut, hostiles, sound and origin");
        bool valid=dawnFinish.shader.isSupported&&sunriseSkin.shader.isSupported&&dawnPaint&&fleet.boats.Length>=18;
        foreach(var r in fleet.GetComponentsInChildren<MeshRenderer>())valid&=r.sharedMaterial&&r.sharedMaterial.shader.isSupported;
        Check(valid&&Shader.GetGlobalTexture("_DawnPaint")==dawnPaint,"pigments, filters and floating hulls");
        Check(collider&&collider.enabled&&collider.size==new Vector3(1.79f,1.07f,.45f)&&
              position==new Vector3(2.453f,-.072f*4.57f,4.57f)&&bike.transform.position==position&&
              bike.transform.rotation==rotation&&bike.sharedMesh==original&&bike.GetComponent<BoxCollider>()==collider,
              "unchanged shared bicycle mesh, transform and collider");
        TestPortCost();
        PrepareVeil();veilTest=true;quiet=Grace+1;timer=0;forceRead=true;
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].Exists(s=>s.window)&&
            haunts[w].Exists(s=>!s.window),"street and window sites");
        body.enabled=false;
        float[] saved=null;
        void Before(string name){saved=Snapshot?(float[])distanceMap.Clone():null;}
        void During(string name){
            int changed=0;
            if(saved!=null)for(int j=0;j<saved.Length;j++)if(Mathf.Abs(saved[j]-distanceMap[j])>.001f)changed++;
            Check(saved!=null&&Snapshot&&changed==0,$"{name} physical depth samples={distanceMap.Length} changes={changed}");
        }
        DawnViews(path,1600,true,Before,During);
        veilTest=false;quiet=0;
        body.enabled=true;
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();
        Snap(path,"Menu",1440);
        CloseSettings(false);
        Check(World==w&&sound.Audible(w)&&bike.sharedMesh==original&&bike.transform.position==position&&bike.transform.rotation==rotation,"menu round trip");
        for(int i=0;i<22;i++)Advance(Vector3.forward,true,i==14,1f/60);
        var mid=transform.position;
        float up=gravity;bool jump=true;
        for(int j=0;j<20;j++){
            TapTab(5+j);
            jump&=World==w%Worlds+1&&transform.position==mid&&gravity==up&&bike.sharedMesh==original;
            DirectTravel(w);
            jump&=transform.position==mid&&bike.sharedMesh==original&&bike.transform.position==position&&bike.transform.rotation==rotation;
        }
        Check(jumping&&up>0&&jump,"twenty mid-air switches");
        for(int side=-1;side<=1;side++){
            Place(new Vector3(side*1.94f,start.y,start.z),180,0);
            bool held=true;
            for(int i=0;i<280;i++){
                Advance(Vector3.forward,true,i==183,1f/60);
                held&=transform.position.z> -13.825f;
            }
            var stop=transform.position;
            Check(held&&stop.z< -13.31f&&body.isGrounded,"uphill stop after jumping "+stop);
            TapTab(35+side);
            DirectTravel(w);
            Check(transform.position==stop&&World==w,"crest round trip "+side);
        }
        Place(start,0,0);
        for(int i=0;i<940;i++)Advance(Vector3.forward,true,i==184,1f/60);
        Check(transform.position.z>51.23f&&body.isGrounded,"run and jump to end of quay "+transform.position);
        DirectTravel(StreetIndex.Portico);
        Check(!fleet.isActiveAndEnabled&&bike.sharedMesh==original&&bike.transform.position==position&&
              bike.transform.rotation==rotation&&collider.enabled&&bike.GetComponent<MeshRenderer>().sharedMaterial==porticoSkin&&
              Shader.GetGlobalTexture("_DawnPaint")!=dawnPaint,"original mesh, lighting and materials restored");
        Debug.Log("SUNRISE CHECK "+ok);
        Application.Quit(ok?0:7);
    }
}
