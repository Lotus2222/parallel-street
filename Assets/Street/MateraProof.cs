using System.Collections;
using UnityEngine;

public partial class Walk {
    public const int MateraLimit=32;
    [HideInInspector] public Texture2D materaShadows;
    [HideInInspector] public Texture3D materaCity;
    [HideInInspector] public Vector4[] materaLights;
    void LightMatera(){
        if(materaShadows){
            Shader.SetGlobalTexture("_SassiDepth",materaShadows);
            Shader.SetGlobalVector("_SassiTexel",new Vector4(1f/materaShadows.width,1f/materaShadows.height,materaShadows.width/6f,0));
        }
        if(materaCity)Shader.SetGlobalTexture("_SassiCity",materaCity);
        if(fellMaps!=null)foreach(var tex in fellMaps)if(tex)Shader.SetGlobalTexture("_"+tex.name,tex);
        int count=0;
        if(materaLights!=null&&materaLights.Length==MateraLimit){
            Shader.SetGlobalVectorArray("_MateraLight",materaLights);
            while(count<MateraLimit&&materaLights[count].w>0)count++;
        }
        Shader.SetGlobalInt("_MateraCount",count);
    }
#if UNITY_EDITOR
    public void MateraSetup(){
        proof=true;eye.GetComponent<Contact>().player=this;
        eye.GetComponent<Contact>().optics=eye.GetComponent<RainOptics>();
        Survey(StreetIndex.Matera-1);
        Shader.SetGlobalFloat("_HasBakes",0);
    }
#endif
    public void MateraPhotos(string path,int width){
        void Look(string name,float x,float z,float turn,float tilt,float field=56){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(tilt,turn,0);eye.fieldOfView=field;
            depthWait=0;depthWorld=0;
            Snap(path,name,width);
        }
        Look("Arrival",start.x,start.z,angle.y,angle.x);
        Look("Fourteen",-1.32f,1.26f,64,-4,57);
        Look("Uphill",1.46f,-5,187,-6,67);
        Look("Caves",1.3f,2.84f,-67,-1,63);
        Look("Arco",.05f,7.73f,3,-10,68);
        Look("Fountain",-.86f,13.6f,54,5,56);
        Look("Vicinato",-1.74f,18.23f,63,-3,64);
        Look("Stairs",1.4f,19.74f,-46,-4,62);
        Look("Lantern",-.21f,24.32f,12,-3,59);
        Look("Church",1.28f,29.13f,-58,-8,60);
        Look("Way",.24f,33.7f,-3,-4,54);
        Look("Belvedere",-.83f,43.6f,-4,-4,57);
        Look("Civita",.48f,51.44f,2,2,51);
        Look("Twilight",.96f,51.52f,6,2,61);
        Look("Stones",1.56f,4.528f,35,7,54);
        Look("Campanile",1.15f,51.49f,-6,-6,27);
        Look("Gravina",.45f,51.5f,-32,28,56);
        Look("Barisano",-1.63f,51.46f,55,3,55);
        Look("Return",1.6f,51.3f,186,-8,60);
        if(System.Environment.GetEnvironmentVariable("MATERA_COURTS")=="1"){
            // Check every recessed door both from across the lane and obliquely
            // along the wall, where a projecting rock or step can hide the jamb.
            void Facades(string side,int s,float[] stations){
                for(int j=0;j<stations.Length;j++){
                    float z=stations[j];
                    Look(side+j,-s*1.45f,z,90*s,-6,60);
                    Look(side+j+"Near",s*1.68f,z-2.22f,55*s,-3,67);
                }
            }
            Facades("East",1,new[]{-6.43f,3.57f,10.62f,16.82f,22.74f,29.44f,37.34f,44.61f});
            Facades("West",-1,new[]{-8.54f,1.74f,10.26f,16.824f,24.05f,31.286f,37.93f,44.528f});
            Look("Light",1.59f,4.85f,72,-29,40);
            Look("Knocker",1.57f,3.34f,86,7,39);
            Look("Road",1.4f,5.8f,-11,62,54);
        }
    }
    IEnumerator MateraProof(string path){
        const int w=StreetIndex.Matera;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-materaFilm")>=0){
            yield return MateraFilm(path);yield break;
        }
        bool ok=true;
        void Check(bool pass,string label){ok&=pass;Debug.Log("MATERA "+(pass?"PASS ":"FAIL ")+label);}
        var bike=GameObject.Find("01   Slope/Bicycle").GetComponent<MeshFilter>();
        var mesh=bike.sharedMesh;
        bool Anchor()=>mesh==bike.sharedMesh&&bike.transform.position==new Vector3(2.453f,-.072f*4.57f,4.57f)
            &&bike.GetComponent<BoxCollider>().enabled;
        DirectTravel(w-1);Place(start,angle.y,angle.x);TapTab(2);yield return null;
        Check(World==w&&EarthCode(w)=="earth-1964"&&TravelSlot(19,true)==w&&TravelSlot(19,false)==0&&StreetIndex.Recording(w)==40,"address and travel");
        Check(sound.Audible(w)&&!Refuge(w)&&Anchor()&&streetPaving.enabled&&pavingColliders[0].enabled,"ambience and shared anchors");
        Check(materaSkin.shader.isSupported&&Shader.GetGlobalFloat("_Season")==23&&bike.GetComponent<MeshRenderer>().sharedMaterial==materaSkin&&Shader.GetGlobalInt("_MateraCount")>8,"lighting");
        Check(materaShadows&&Shader.GetGlobalTexture("_SassiDepth")==materaShadows&&
            materaShadows.height*6==materaShadows.width*Shader.GetGlobalInt("_MateraCount"),"lantern shadow atlas");
        PrepareVeil();
        Check(Ground!=null&&Ground.Space(start)>60&&haunts[w].FindAll(s=>s.window).Count>=8&&haunts[w].Exists(s=>!s.window),"encounters and ground");
        body.enabled=false;MateraPhotos(path,1920);body.enabled=true;
        veilTest=true;forceRead=true;
        for(int s=1;s>=-1;s-=2){
            ForgetVeil();quiet=Grace+1;intent=Intent.Observe;
            float z=s==1?15:36.5f;
            Place(new Vector3(-1.6f*s,VeilGround(z)+.01f,z),36*s,5);
            eye.fieldOfView=56;Physics.SyncTransforms();ClearView();VeilRender();
            bool hit=TryMateraParapet();
            Check(hit,"screened behind wall "+s+" sites="+haunts[w].FindAll(a=>a.place=="parapet").Count);
            if(hit){
                for(int j=0;j<92&&unfold<1;j++)CantusFrame();
                Snap(path,s>0?"Watch":"Watch2",1600);
            }
        }
        ForgetVeil();veilTest=false;forceRead=false;quiet=0;
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();Snap(path,"Menu",1600);CloseSettings(false);
        Check(World==w&&Anchor()&&sound.Audible(w),"menu and audio");
        for(int side=-1;side<=1;side++){
            Place(new Vector3(side*1.63f,start.y,start.z),180,0);
            for(int i=0;i<310;i++)Advance(Vector3.forward,true,i==175,1f/60);
            Check(body.isGrounded&&transform.position.z> -13.825f&&transform.position.z< -13.27f,"upper gate "+transform.position);
            Place(new Vector3(side*1.63f,start.y,start.z),0,0);
            for(int i=0;i<960;i++)Advance(Vector3.forward,true,i==247||i==813,1f/60);
            Check(body.isGrounded&&transform.position.z>51.26f&&transform.position.z<51.8f,"belvedere "+transform.position);
        }
        Place(start,angle.y,angle.x);
        bool isolated=true;
        for(int i=1;i<=Worlds;i++){
            if(i==w)continue;
            DirectTravel(w);
            isolated&=World==w&&Anchor()&&streetPaving.enabled&&pavingColliders[0].enabled&&Street(w).activeInHierarchy;
            DirectTravel(i);
            isolated&=World==i&&Anchor()&&!Street(w).activeInHierarchy&&Shader.GetGlobalFloat("_Season")!=23;
            foreach(var r in sharedStreet)if(r)isolated&=r.sharedMaterial!=materaSkin;
        }
        Check(isolated,"round trips with "+(Worlds-1)+" other streets");
        Debug.Log("MATERA CHECK "+ok);Application.Quit(ok?0:8);
    }
    IEnumerator MateraFilm(string path){
        DirectTravel(StreetIndex.Matera);
        const int fps=30,w=1600,h=900;
        var oldTarget=eye.targetTexture;var active=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var frame=new Texture2D(w,h,TextureFormat.RGB24,false);
        int index=0,rate=Time.captureFramerate;
        IEnumerator Pan(int duration,Vector4 a,Vector4 b,float lens){
            for(int j=0;j<duration*fps;j++){
                float t=j/(float)(duration*fps-1);
                var p=Vector4.Lerp(a,b,Mathf.Lerp(t,Mathf.SmoothStep(0,1,t),.71f));
                Place(new Vector3(p.x,VeilGround(p.y)+.01f,p.y),p.z,p.w);
                eye.fieldOfView=lens;eye.Render();RenderTexture.active=rt;
                frame.ReadPixels(new Rect(0,0,w,h),0,0,false);RenderTexture.active=active;
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(path,$"S{index++:D4}.jpg"),frame.EncodeToJPG(97));
                yield return null;
            }
        }
        try{
            eye.targetTexture=rt;Time.captureFramerate=fps;
            yield return Pan(4,new Vector4(-.35f,-1.93f,6,-2),new Vector4(-1.22f,1.47f,49,-1),58);
            yield return Pan(4,new Vector4(.67f,3.75f,53,4),new Vector4(.14f,9.83f,6,-4),55);
            yield return Pan(4,new Vector4(-1.41f,19.54f,62,-6),new Vector4(-.36f,25.57f,14,-1),57);
            yield return Pan(4,new Vector4(.44f,36.51f,-6,-5),new Vector4(.66f,46.36f,3,-4),56);
            yield return Pan(8,new Vector4(-1.66f,51.37f,24,19),new Vector4(1.26f,51.47f,1,1),54);
        }finally{
            eye.targetTexture=oldTarget;Time.captureFramerate=rate;RenderTexture.active=active;
            RenderTexture.ReleaseTemporary(rt);Destroy(frame);
        }
        Debug.Log("MATERA FILM "+index);Application.Quit(index==720?0:8);
    }
}
