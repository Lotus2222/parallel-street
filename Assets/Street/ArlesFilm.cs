using UnityEngine;
using System.Collections;
using System.IO;

public partial class Walk {
    // Only invoked by the standalone proof runner. Animation time and camera
    // travel have the same fixed step, even if encoding takes longer than a frame.
    IEnumerator ArlesFilm(string folder){
        DirectTravel(StreetIndex.Arles);
        const int fps=30,w=1600,h=900;
        var previous=RenderTexture.active;
        var before=eye.targetTexture;
        var rate=Time.captureFramerate;
        var target=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var frame=new Texture2D(w,h,TextureFormat.RGB24,false);
        bool lamps=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetArlesLamps")>=0;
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
            Debug.Log("ARLES TAKE "+index);
        }
        try{
            Time.captureFramerate=fps;
            eye.targetTexture=target;
            if(lamps){
                var paving=new Vector4(.86f,46.06f,40,26);
                var light=new Vector4(-.8f,44.62f,38,6);
                var cafe=new Vector4(-1.72f,5.35f,-76,-14);
                var turn=new Vector4(.24f,-13.45f,180,-6);
                var river=new Vector4(.74f,51.45f,0,-9);
                yield return Take(6,paving,paving,59);
                yield return Take(4,light,light,63);
                yield return Take(4,cafe,cafe,71);
                yield return Take(7,new Vector4(-.55f,-6.52f,176,-4),turn,54);
                yield return Take(4,river,river,62);
            }else{
                // Lock the opening shot so that only sky and water can move.
                var quay=new Vector4(.74f,51.45f,0,-12);
                yield return Take(9,quay,quay,62);
                yield return Take(4,new Vector4(1.34f,-3.14f,-7,-11),new Vector4(-.91f,-2.25f,-22,-3),63);
                yield return Take(5,new Vector4(-.82f,-2.7f,-45,4),new Vector4(-1.51f,1.25f,-67,12),56);
                yield return Take(4,new Vector4(-1.31f,5.47f,-72,15),new Vector4(-1.63f,7.21f,-96,11),55);
                yield return Take(3,new Vector4(-.81f,2.1f,69,-1),new Vector4(.11f,4.76f,92,1),61);
                yield return Take(5,new Vector4(-1.21f,51.2f,-12,8),new Vector4(.46f,51.4f,8,-21),63);
            }
        }finally{
            Time.captureFramerate=rate;
            eye.targetTexture=before;
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(target);
            Destroy(frame);
        }
        bool complete=index==(lamps?25:30)*fps;
        Debug.Log("ARLES FILM CHECK "+complete+" frames="+index);
        Application.Quit(complete?0:3);
    }
}