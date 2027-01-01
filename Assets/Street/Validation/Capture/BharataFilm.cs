using UnityEngine;
using System.Collections;
using System.IO;

public partial class Walk {
    // Only invoked by the standalone proof runner. Animation time and camera
    // travel have the same fixed step, even if encoding takes longer than a frame.
    IEnumerator BharataFilm(string folder){
        DirectTravel(StreetIndex.Bharata);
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
            Debug.Log("BHARATA TAKE "+index);
        }
        try{
            Time.captureFramerate=fps;
            eye.targetTexture=target;
            yield return Take(4,new Vector4(.39f,-2.17f,3,-6),new Vector4(-.83f,1.48f,12,-1),60);
            yield return Take(4,new Vector4(-1.18f,1.51f,54,3),new Vector4(-1.26f,4.13f,96,-3),61);
            yield return Take(4,new Vector4(-.94f,9.61f,33,3),new Vector4(.66f,15.62f,15,-9),60);
            yield return Take(4,new Vector4(-1.14f,20.12f,64,-4),new Vector4(1.44f,22.89f,93,-6),44);
            yield return Take(4,new Vector4(1.22f,29.82f,-23,0),new Vector4(-.67f,38.12f,2,-9),60);
            yield return Take(4,new Vector4(-1.49f,45.63f,8,-7),new Vector4(.52f,51.29f,-7,4),64);
            yield return Take(6,new Vector4(-1.49f,51.44f,-23,27),new Vector4(1.61f,51.46f,-2,-12),53);
        }finally{
            Time.captureFramerate=rate;
            eye.targetTexture=before;
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(target);
            Destroy(frame);
        }
        bool complete=index==30*fps;
        Debug.Log("BHARATA FILM CHECK "+complete+" frames="+index);
        Application.Quit(complete?0:3);
    }
}

