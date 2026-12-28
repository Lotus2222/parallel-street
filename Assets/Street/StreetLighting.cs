using UnityEngine;
public partial class Walk {
    [HideInInspector] public Texture3D[] laneOcclusion,courtOcclusion;
    [HideInInspector] public Texture2D[] streetGlass;
    [HideInInspector] public Texture2D grain;

    // Sky reflected above the cornice. Diffuse colour and sun angle remain
    // under each world's own shader.
    static readonly Color32[] upperAir={
        new Color32(163,207,244,255),new Color32(160,180,202,255),
        new Color32(255,146,122,255),new Color32(32,60,71,255),
        new Color32(129,185,242,255),new Color32(241,149,89,255),
        new Color32(112,166,202,255),new Color32(86,181,246,255),
        new Color32(194,203,210,255),new Color32(246,207,167,255),
        new Color32(156,104,122,255),new Color32(145,198,231,255)
    };
    static Color HorizonFor(int id)=>id<1?new Color(.45f,.69f,1f):id<=12?(Color)upperAir[id-1]:Color.Lerp(days[id-13].haze,days[id-13].top,.39f);
    void StreetTextures(int id){
        if(id==3)Shader.SetGlobalTexture("_StreetPrint",kosmosPrint);
        else if(id==4||id==7||id==StreetIndex.Orchard)Shader.SetGlobalTexture("_StreetPrint",streetPrint);
        int i=id==Unlisted?Worlds:id-1;
        bool valid=i>=0&&laneOcclusion!=null&&i<laneOcclusion.Length&&laneOcclusion[i]&&courtOcclusion[i];
        Shader.SetGlobalFloat("_HasBakes",valid?1:0);
        Shader.SetGlobalVector("_StreetSky",HorizonFor(id));
        if(!valid)return;
        Shader.SetGlobalTexture("_Aggregate",grain);
        Shader.SetGlobalTexture("_NearMass",laneOcclusion[i]);
        Shader.SetGlobalTexture("_FarMass",courtOcclusion[i]);
        Shader.SetGlobalTexture("_Opposite",streetGlass[i]?streetGlass[i]:Texture2D.blackTexture);
    }
#if UNITY_EDITOR
    public GameObject BakeRoot(int index)=>Street(index==Worlds?Unlisted:index+1);
    public int BakeCount=>Worlds+1;
    public int BakeIndex=>World==Unlisted?Worlds:World-1;
    public Color BakeHorizon=>HorizonFor(World);
    public void Survey(int index)=>ShowWorld(index==Worlds?Unlisted:index+1);
#endif
}
