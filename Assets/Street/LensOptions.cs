using System;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Walk {
    const int defaultGunVolume=125,maxGunVolume=150;
    // Both profiles are editable. Switching back restores the player's
    // own values, including the cap that was in use before synchronizing.
    sealed class LensProfile {
        public int fov, sensitivity, bob, zoom, motion, limit, sight, gunVolume;
        public bool dot, sync, flicker;

        public static LensProfile Defaults(bool comfort){
            return new LensProfile{
                fov=comfort?62:56, sensitivity=comfort?80:100,
                bob=comfort?0:100, zoom=comfort?1:0, motion=comfort?2:0,
                dot=comfort, sync=comfort, flicker=!comfort, limit=90, gunVolume=defaultGunVolume
            };
        }
        // Append new controls so older profiles retain their existing settings.
        public string Encode()=>string.Join(",",new[]{fov,sensitivity,bob,zoom,motion,limit,dot?1:0,sync?1:0,flicker?1:0,sight,gunVolume});
        public void Decode(string data){
            string[] fields=data.Split(',');
            if(fields.Length<8||fields.Length>11)return;
            int[] v=new int[fields.Length];
            for(int i=0;i<v.Length;i++)if(!int.TryParse(fields[i],out v[i]))return;
            fov=v[0];sensitivity=v[1];bob=v[2];zoom=v[3];motion=v[4];limit=v[5];
            dot=v[6]==1;sync=v[7]==1;
            if(v.Length>=9)flicker=v[8]==1;
            sight=v.Length>=10&&v[9]>=0&&v[9]<sightNames.Length?v[9]:0;
            gunVolume=v.Length>=11?Clamp(v[10],0,maxGunVolume):defaultGunVolume;
            fov=Clamp(fov,34,76);sensitivity=Clamp(sensitivity,20,200);
            bob=Clamp(bob,0,100);zoom=Clamp(zoom,0,2);motion=Clamp(motion,0,2);
            if(Array.IndexOf(frameCaps,limit)<0)limit=90;
        }
    }
    sealed class LensProfiles {
        public bool comfort;
        public LensProfile normal=LensProfile.Defaults(false);
        public LensProfile gentle=LensProfile.Defaults(true);
        public LensProfile Active=>comfort?gentle:normal;
        public string Encode()=>(comfort?"1|":"0|")+normal.Encode()+"|"+gentle.Encode();
    }
    const string lensPref="street.lens.profiles.v1";
    static readonly int[] frameCaps={30,60,75,90,120,144,165,240,-1};
    LensProfiles profiles=new LensProfiles();
    LensProfile Lens=>profiles.Active;
    float ForcedMotion=>Lens.motion==0?1:Lens.motion==1?.23f:0;
    bool lensDirty;
    void ReadLens(string data){
        profiles=new LensProfiles();
        if(!string.IsNullOrEmpty(data)){
            string[] parts=data.Split('|');
            if(parts.Length==3){
                profiles.comfort=parts[0]=="1";
                profiles.normal.Decode(parts[1]);
                profiles.gentle.Decode(parts[2]);
            }
        }
        lensDirty=false;
        ApplyDisplay();SetBaseLens();
    }
    void ApplyDisplay(){
        QualitySettings.vSyncCount=Lens.sync?1:0;
        Application.targetFrameRate=Lens.sync?-1:Lens.limit;
    }
    void SetBaseLens(){
        targetFov=Lens.fov;
        eye.fieldOfView=targetFov;
    }
    void SaveLens(){
        if(!lensDirty||proof)return;
        PlayerPrefs.SetString(lensPref,profiles.Encode());
        PlayerPrefs.Save();lensDirty=false;
    }
    void OnApplicationQuit()=>SaveLens();
    // Wheel changes are temporary. Returning to the start, changing
    // profile and respawning always recover the stored base field of view.
    float LensSpeed=>lookSensitivity*(Lens.sensitivity*.01f)*(eye.fieldOfView/Lens.fov);
    float ZoomLens(float wide,bool zooming){
        if(!zooming||Lens.zoom==2)return wide;
        return Lens.zoom==1?Max(32,wide*.70f):32;
    }
    float EaseLens(float lens,float wide,bool zooming,float dt){
        float rate=Lens.zoom==1?4.6f:10f;
        return Lerp(lens,ZoomLens(wide,zooming),1-Exp(-dt*rate));
    }
    void StreetLens(float wheel,bool zooming,float dt){
        targetFov=Clamp(targetFov-wheel*3,34,76);
        eye.fieldOfView=EaseLens(eye.fieldOfView,targetFov,zooming,dt);
    }
}
