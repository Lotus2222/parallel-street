using System.IO;
using UnityEngine;
using System.Collections;

public partial class Walk
{
    // Render an uninterrupted pass through the real controller. The film
    // steers and taps keys, but never sets the position after the first frame.
    IEnumerator RecordLoop(string path){
        const int fps=30,w=1600,h=900;
        const float dt=1f/fps;
        Time.captureFramerate=fps;
        Place(new Vector3(-.56f,-.072f*40+.025f,40),0,-4);
        DirectTravel(10);
        for(int j=0;j<10;j++)TapTab(-6+j*.2);
        TickFall(1.6f);
        var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var shot=new Texture2D(w,h,TextureFormat.RGB24,false);
        eye.enabled=false;eye.targetTexture=rt;
        int laps=0,falls=0;
        var audio=sound.LoopTrack();
        for(int i=0;i<fps*SummerSound.seconds;i++){
            float t=i*dt;
            float Ease(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
            float overlook=Ease(.8f,3.26f)-Ease(4.22f,5.5f);
            float television=Ease(5.65f,7.43f)-Ease(10.76f,12.19f);
            float bike=Ease(11.11f,12.49f)-Ease(12.63f,14.31f);
            float sky=Ease(15,17.24f)-Ease(17.95f,21.88f);
            float z=transform.position.z;
            int shoe=sound.Footfall;
            noon+=dt;
            Shader.SetGlobalFloat("_Noon",noon);
            if(i>=195&&i<=249&&(i-195)%6==0){
                TapTab(t);
                if(falling){falls++;sound.TrackDrop(audio,i,fps);}
            }
            bool run=i<92||i>=354;
            if(falling)TickFall(dt);
            else{
                yaw=-51*television+54*bike+3*sky;
                pitch=-4+5*overlook+14*television+10*bike-5*sky;
                eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
                eye.fieldOfView=60+6*overlook-26*television-4*bike;
                bool moving=run||(i>=138&&i<185);
                Vector3 input=Quaternion.Euler(0,-yaw,0)*Vector3.forward;
                Advance(moving?input:Vector3.zero,run,false,dt);
            }
            if(transform.position.z<z-40)laps++;
            if(sound.Footfall!=shoe)sound.TrackSole(audio,i,fps,run,transform.position.z);
            var previous=RenderTexture.active;
            eye.Render();
            RenderTexture.active=rt;
            shot.ReadPixels(new Rect(0,0,w,h),0,0,false);
            File.WriteAllBytes(Path.Combine(path,"Street"+i.ToString("D4")+".jpg"),shot.EncodeToJPG(95));
            RenderTexture.active=previous;
            if(i%150==0)Debug.Log("Loop frame "+i+" z="+transform.position.z);
            yield return null;
        }
        eye.targetTexture=null;
        RenderTexture.ReleaseTemporary(rt);Destroy(shot);
        sound.EndTrack(audio,Path.Combine(path,"Air.wav"));
        bool ok=laps==1&&falls==1&&World==Unlisted&&!falling&&Mathf.Abs(transform.position.z-40)<1;
        Debug.Log("LOOP MOVIE CHECK "+ok+" walks="+laps+" drops="+falls+" z="+transform.position.z);
        Application.Quit(ok?0:5);
    }
}