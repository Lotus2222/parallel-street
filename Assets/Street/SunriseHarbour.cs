using UnityEngine;

// Small tidal displacements are local to the moored boats.
public sealed class SunriseHarbour : MonoBehaviour {
    public Texture2D pigment;
    public Transform[] boats;
    Vector3[] moorings;
    Quaternion[] rotations;
    void OnEnable(){
        if(!Application.isPlaying||boats==null)return;
        if(moorings==null){
            moorings=new Vector3[boats.Length];rotations=new Quaternion[boats.Length];
            for(int i=0;i<boats.Length;i++){
                moorings[i]=boats[i].localPosition;
                rotations[i]=boats[i].localRotation;
            }
        }
        Tide(Time.time);
    }
    void OnDisable(){
        if(moorings==null)return;
        for(int j=0;j<boats.Length;j++)if(boats[j]){
            boats[j].localPosition=moorings[j];boats[j].localRotation=rotations[j];
        }
    }
    void Update(){if(moorings!=null)Tide(Time.time);}
    void Tide(float t){
        for(int i=0;i<boats.Length;i++){
            float phase=(.68f+.077f*(i%4))*t+1.891f*i;
            boats[i].localPosition=moorings[i]+Vector3.up*(.034f*Mathf.Sin(phase)+.012f*Mathf.Sin(2.3f*phase));
            boats[i].localRotation=rotations[i]*Quaternion.Euler(.49f*Mathf.Cos(phase),0,1.21f*Mathf.Sin(1.24f*phase+.37f));
        }
    }
}

public partial class Walk {
    public const float Tide=-5.46f;
    public bool InSunrise=>World==StreetIndex.Sunrise;
    [HideInInspector] public Material dawnFinish;
    [HideInInspector] public Texture2D dawnPaint;
    [System.NonSerialized] public bool rawDawn;
    public void PaintHarbour(RenderTexture source,RenderTexture dest,Material contact){
        if(rawDawn||!dawnFinish.shader.isSupported){
            Graphics.Blit(source,dest,contact);return;
        }
        int w=Mathf.Max(source.width/2,1),h=Mathf.Max(source.height/2,1);
        var a=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGBHalf);
        var b=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGBHalf);
        var paint=RenderTexture.GetTemporary(source.width,source.height,0,source.format);
        try{
            a.filterMode=b.filterMode=FilterMode.Bilinear;
            Graphics.Blit(source,a,dawnFinish,0);
            Graphics.Blit(a,b,dawnFinish,1);
            Graphics.Blit(b,a,dawnFinish,2);
            dawnFinish.SetTexture("_Tensor",a);
            Graphics.Blit(source,paint,dawnFinish,3);
            Graphics.Blit(paint,dest,contact);
        }finally{
            dawnFinish.SetTexture("_Tensor",null);
            RenderTexture.ReleaseTemporary(a);
            RenderTexture.ReleaseTemporary(b);
            RenderTexture.ReleaseTemporary(paint);
        }
    }
}
