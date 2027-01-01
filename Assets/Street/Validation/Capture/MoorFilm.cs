using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector3;
public partial class Walk {
    // A fixed wall-clock step for the weather, independent of GPU throughput.
    // Every frame is rendered in perspective by the same player camera.
    IEnumerator MoorFilm(string folder){
        DirectTravel(StreetIndex.Moor);
        const int fps=24,w=1600,h=900;
        var frame=new Texture2D(w,h,TextureFormat.RGB24,false);
        var prev=RenderTexture.active;
        var target=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var before=eye.targetTexture;
        eye.targetTexture=target;
        float tick=0;
        int index=0;
        IEnumerator Take(float seconds,V a,V b,float yawA,float yawB,float pitchA,float pitchB,float fov,float storm=1){
            int count=Mathf.RoundToInt(seconds*fps);
            for(int m=0;m<count;m++){
                float k=m/(float)count;
                float travel=Mathf.Lerp(k,Mathf.SmoothStep(0,1,k),.31f);
                V p=V.Lerp(a,b,travel);
                float y=FellGround.Feet(p.x,p.z)+.024f+p.y;
                float wobble=.009f*Mathf.Sin(m*.426f);
                Place(new V(p.x,y+wobble,p.z),Mathf.Lerp(yawA,yawB,travel),Mathf.Lerp(pitchA,pitchB,travel));
                frontTime=7.38f+tick;Squall=storm;
                elapsed=tick<12.52f?52:tick-12.52f;
                boltYaw=.005f;
                ShowFellWeather();
                eye.fieldOfView=fov;
                eye.Render();RenderTexture.active=target;
                frame.ReadPixels(new Rect(0,0,w,h),0,0,false);
                frame.Apply(false,false);
                RenderTexture.active=prev;
                File.WriteAllBytes(Path.Combine(folder,"F"+index.ToString("D4")+".jpg"),frame.EncodeToJPG(96));
                index++;tick=index/(float)fps;
                if(index%6==0)yield return null;
            }
            Debug.Log("FELL TAKE "+index);
        }
        yield return Take(4,new V(-.68f,0,-1.35f),new V(-.59f,0,3.48f),8,1,-6,-9,62);
        yield return Take(3,new V(-.65f,0,14.6f),new V(-.4f,0,18.3f),12,26,-13,-20,62);
        yield return Take(4,new V(-16.79f,0,20.58f),new V(-16.5f,0,23.7f),-1,-5,-12,-22,63);
        yield return Take(4,new V(.37f,0,40.63f),new V(.22f,0,47.54f),-6,-8,-7,-4,62);
        yield return Take(3,new V(-10.73f,0,39.637f),new V(-8.78f,0,40.38f),49,44,5,8,60);
        yield return Take(4,new V(-.61f,0,47.22f),new V(-.52f,0,51.49f),-3,2,5,34,69);
        yield return Take(5,new V(-.56f,0,51.49f),new V(-.67f,0,51.49f),2,-10,34,-12,69,1);
        eye.targetTexture=before;
        RenderTexture.active=prev;
        RenderTexture.ReleaseTemporary(target);
        Destroy(frame);
        Debug.Log("FILM CHECK "+(index==fps*27)+" frames="+index);
        Application.Quit(index==fps*27?0:3);
    }
}
