using UnityEngine;
using System.Collections;
using System.IO;

public partial class Walk {
    // Only invoked by the standalone proof runner. Animation time and camera
    // travel have the same fixed step, even if encoding takes longer than a frame.
    IEnumerator SunriseFilm(string folder){
        DirectTravel(StreetIndex.Sunrise);
        const int fps=30,w=1600,h=900;
        var previous=RenderTexture.active;
        var before=eye.targetTexture;
        var rate=Time.captureFramerate;
        var target=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var frame=new Texture2D(w,h,TextureFormat.RGB24,false);
        int index=0;
        // Pose stores lateral position, downhill position, yaw and pitch.
        IEnumerator Take(int seconds,Vector4 a,Vector4 b,float fov){
            int count=seconds*fps;
            for(int j=0;j<count;j++){
                float t=j/(float)(count-1);
                var p=Vector4.Lerp(a,b,Mathf.Lerp(t,Mathf.SmoothStep(0,1,t),.65f));
                Place(new Vector3(p.x,-.072f*p.y+.025f,p.y),p.z,p.w);
                eye.fieldOfView=fov;
                eye.Render();
                RenderTexture.active=target;
                frame.ReadPixels(new Rect(0,0,w,h),0,0,false);
                RenderTexture.active=previous;
                File.WriteAllBytes(Path.Combine(folder,$"F{index:D4}.jpg"),frame.EncodeToJPG(96));
                index++;
                yield return null;
            }
            Debug.Log("SUNRISE TAKE "+index);
        }
        try{
            Time.captureFramerate=fps;
            eye.targetTexture=target;
            yield return Take(4,new Vector4(-.54f,-1.16f,3,-3),new Vector4(.41f,2.74f,-11,1),57);
            yield return Take(4,new Vector4(-.69f,1.61f,64,-4),new Vector4(-1.03f,4.43f,95,7),61);
            yield return Take(4,new Vector4(-1.19f,10.71f,-53,8),new Vector4(-1.54f,15.06f,-31,4),52);
            yield return Take(4,new Vector4(.57f,29.1f,-7,17),new Vector4(-.83f,34.16f,-17,1),56);
            yield return Take(4,new Vector4(-.44f,46.72f,-9,8),new Vector4(.56f,51.42f,-24,3),59);
            yield return Take(5,new Vector4(-1.53f,51.05f,-22,2),new Vector4(.37f,51.4f,-26,1),43);
        }finally{
            Time.captureFramerate=rate;
            eye.targetTexture=before;
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(target);
            Destroy(frame);
        }
        bool complete=index==25*fps;
        Debug.Log("SUNRISE FILM CHECK "+complete+" frames="+index);
        Application.Quit(complete?0:3);
    }
}
