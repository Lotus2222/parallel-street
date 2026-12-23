using UnityEngine;
[ExecuteAlways,RequireComponent(typeof(Camera))]
public class Contact:MonoBehaviour
{
    public Material effect;
    [System.NonSerialized] public Walk player;
    [System.NonSerialized] public RainOptics optics;
    void OnEnable(){GetComponent<Camera>().depthTextureMode|=DepthTextureMode.Depth;}
    void OnRenderImage(RenderTexture src,RenderTexture dest){
        if(optics&&player&&(player.Raining||player.InSteam||player.InAero||player.InRime||player.InTrio||player.InShaft))optics.Finish(src,dest,effect);
        else if(effect&&effect.shader.isSupported) Graphics.Blit(src,dest,effect);
        else Graphics.Blit(src,dest);
        if(player)player.DrawSettings(dest,src.width,src.height);
    }
}
