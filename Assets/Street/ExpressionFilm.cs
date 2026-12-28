using UnityEngine;
using System.Collections;
using System.IO;

public partial class Walk {
    // Only invoked by the standalone proof runner. Animation time and camera
    // travel have the same fixed step, even if encoding takes longer than a frame.
    IEnumerator ExpressionismFilm(string folder){
        DirectTravel(StreetIndex.Expressionism);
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
            Debug.Log("EXPRESSIONISM TAKE "+index);
        }
        try{
            Time.captureFramerate=fps;
            eye.targetTexture=target;
            yield return Take(4,new Vector4(-.94f,-2.81f,2,-10),new Vector4(.46f,1.39f,-8,-4),58);
            yield return Take(4,new Vector4(-.76f,1.36f,58,-1),new Vector4(-1.04f,4.16f,103,-3),64);
            yield return Take(4,new Vector4(.24f,3.29f,188,-8),new Vector4(-.48f,-4.69f,172,-17),61);
            yield return Take(4,new Vector4(1.32f,13.96f,17,-7),new Vector4(-1.37f,20.13f,3,-17),60);
            yield return Take(4,new Vector4(.62f,25.46f,-9,19),new Vector4(-.87f,33.66f,3,-6),59);
            yield return Take(5,new Vector4(-1.39f,42.76f,-5,-4),new Vector4(1.33f,51.47f,7,-16),58);
        }finally{
            Time.captureFramerate=rate;
            eye.targetTexture=before;
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(target);
            Destroy(frame);
        }
        bool complete=index==25*fps;
        Debug.Log("EXPRESSIONISM FILM CHECK "+complete+" frames="+index);
        Application.Quit(complete?0:3);
    }
}

