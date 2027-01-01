using UnityEngine;
[ExecuteAlways,RequireComponent(typeof(Camera))]
public class Contact:MonoBehaviour
{
    public Material effect;
    [System.NonSerialized] public Walk player;
    [System.NonSerialized] public RainOptics optics;
    void OnEnable(){GetComponent<Camera>().depthTextureMode|=DepthTextureMode.Depth;}
    void OnRenderImage(RenderTexture src,RenderTexture dest){
        if(player&&!player.RecordingStreet){player.SampleStreet(src);player.AmbientFrame(src);}
        var output=dest;
        bool rip=player&&player.Shredding;
        bool blend=player&&!rip&&player.ComposeStreet;
        if(rip||blend)dest=RenderTexture.GetTemporary(src.width,src.height,0,src.format);
        if(player&&player.InSpores&&player.sporeLens)player.SporeImage(src,dest);
        else if(player&&player.OnRidge&&player.ridgeAir)player.RidgeImage(src,dest,effect);
        else if(player&&player.InSunrise&&player.dawnFinish)player.PaintHarbour(src,dest,effect);
        else if(player&&player.InSunshower&&player.showerAir)player.ShowerImage(src,dest,effect);
        else if(optics&&player&&(player.InMoor||player.InHaifeng||player.Raining||player.InSteam||player.InAero||player.InRime||player.InTrio||player.InShaft||player.InEmpire||player.InMatera||player.InPlain))optics.Finish(src,dest,effect);
        else if(effect&&effect.shader.isSupported) Graphics.Blit(src,dest,effect);
        else Graphics.Blit(src,dest);
        if(rip||blend){
            try{
                if(blend)player.ComposeFrame(dest,output);
                else player.Rip(dest,output);
            }finally{RenderTexture.ReleaseTemporary(dest);}
        }
        if(player&&!player.RecordingStreet)player.DrawSettings(output,src.width,src.height);
    }
}