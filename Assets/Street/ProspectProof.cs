using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector3;

public partial class Walk {
    IEnumerator HorizonTour(string folder){
        const int width=1440,height=810,fps=30;
        Time.captureFramerate=fps;
        sound.enabled=false;eye.enabled=false;
        var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var frame=new Texture2D(width,height,TextureFormat.RGB24,false);
        var saved=RenderTexture.active;
        for(int i=0;i<24*fps;i++){
            bool fair=i<12*fps;
            int w=fair?7:12;
            if(World!=w)DirectTravel(w);
            float t=(i%(12*fps))/(float)fps;
            bool detail=t>=5;
            float sweep=Mathf.SmoothStep(0,1,(t-4.54f)/7.94f);
            float z=detail?51.47f:Mathf.SmoothStep(38.72f,51.32f,(t+.57f)/5.67f);
            float yaw=detail?Mathf.Lerp(-31.24f,30.1f,sweep):0;
            float pitch=detail?(fair?-9.71f:-4.22f):(fair?-8.176f:-3.06f);
            Place(new V(.04f,-.072f*z+.025f,z),yaw,pitch);
            eye.fieldOfView=detail?48.6f:65.06f;
            yield return null;
            var rail=Street(w).GetComponent<Skyrail>();
            if(rail)rail.Pose(t-4.57f);
            Street(w).GetComponent<Exhibition>().Pose(fair?t-.62f:t-4.57f);
            eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
            frame.ReadPixels(new Rect(0,0,width,height),0,0,false);
            File.WriteAllBytes(Path.Combine(folder,i.ToString("0000")+".jpg"),frame.EncodeToJPG(94));
            RenderTexture.active=saved;eye.targetTexture=null;
        }
        Destroy(frame);RenderTexture.ReleaseTemporary(rt);
        Debug.Log("TOUR CHECK True");Application.Quit(0);
    }
    IEnumerator LookOver(string folder){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetVistaTour")>=0){
            yield return HorizonTour(folder);yield break;
        }
        foreach(int w in new[]{7,12}){
            DirectTravel(w);
            yield return null;
            bool fair=w==7;
            float shot=fair?2.67f:0;
            var rail=Street(w).GetComponent<Skyrail>();
            var mover=Street(w).GetComponent<Exhibition>();
            if(!mover){Debug.LogError("Missing exhibition.");Application.Quit(58);yield break;}
            void Take(string name,float z,float a,float b,float fov,float t=-1){
                Place(new V(.04f,-.072f*z+.025f,z),a,b);eye.fieldOfView=fov;
                if(t<0)t=shot;
                if(rail)rail.Pose(t);
                mover.Pose(t);
                Snap(folder,w+name,1680);
            }
            Take("Plaza",51.5f,0,fair?-9:-2,66,0);
            Take("Face",51.34f,0,fair?-8:0,56,5.1f);
            Take("West",51.24f,-44,-4,61);
            Take("East",51.24f,44,-4,61);
            Take("Wing",51.14f,73,-3,55);
            Take("Rake",51.14f,-75,-3,55);
            Take("Upper",50.92f,-12,fair?-17:-6,33);
            Take("Detail",51.39f,18,fair?-9:-1,30);
            Take("Court",51.07f,0,9.21f,44);
            Take("Deck",40.5f,0,-5,62,0);
            Take("Road",22.37f,3,-3,57);
            Take("Return",10,179,-12,61);
            Take("Gate",-1.14f,2,-6,62);
            Take("Uphill",-7.4f,180,-26,62);
        }
        Debug.Log("PROSPECT CHECK True");Application.Quit(0);
    }
}
