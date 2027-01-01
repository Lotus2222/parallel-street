using UnityEngine;

public partial class Walk {
    // A full running step every ~0.27 s. Keep the last four impacts in
    // world space, independent of the boot that has already lifted away.
    const int WaterHistory=4;
    readonly Vector4[] waterContacts=new Vector4[WaterHistory]; // centre.xyz, force
    readonly Vector4[] waterSteps=new Vector4[WaterHistory];    // forward.xz, grade, age
    static readonly int treadWorld=Shader.PropertyToID("_TreadWorld");
    static readonly int treadHits=Shader.PropertyToID("_TreadHits");
    static readonly int treadSteps=Shader.PropertyToID("_TreadSteps");
    static readonly int treadLive=Shader.PropertyToID("_TreadLive");
    int waterWorld,waterNext;
    bool waterActive;

    void ClearFootWater(){
        waterWorld=waterNext=0;
        waterActive=false;
        System.Array.Clear(waterContacts,0,WaterHistory);
        Shader.SetGlobalFloat(treadWorld,0);
        Shader.SetGlobalFloat(treadLive,0);
    }

    void FootWater(Vector3 leftBoot,Vector3 rightBoot,bool leftDown,bool rightDown,float speed,float dt){
        int w=World;
        if(w!=waterWorld){
            ClearFootWater();
            waterWorld=w;
            Shader.SetGlobalFloat(treadWorld,w);
        }
        if(!waterActive&&!leftDown&&!rightDown)return;
        if(w!=4&&w!=StreetIndex.Zone&&w!=StreetIndex.Haifeng&&w!=StreetIndex.Moor&&
            w!=StreetIndex.Sunrise&&w!=StreetIndex.Sunshower&&w!=StreetIndex.Gorge)return;
        bool active=false;
        for(int i=0;i<WaterHistory;i++){
            if(waterContacts[i].w<=0)continue;
            waterSteps[i].w+=Mathf.Max(0,dt);
            if(waterSteps[i].w>=.92f)waterContacts[i].w=0;
            else active=true;
        }
        if(!onStool){
            float strength=leftDown&&rightDown?1.13f:Mathf.Lerp(.43f,1,Mathf.InverseLerp(.6f,3.85f,speed));
            if(leftDown)active|=StampWater(leftBoot,strength);
            if(rightDown)active|=StampWater(rightBoot,strength);
        }
        if(active!=waterActive)Shader.SetGlobalFloat(treadLive,active?1:0);
        waterActive=active;
        if(!active)return;
        Shader.SetGlobalVectorArray(treadHits,waterContacts);
        Shader.SetGlobalVectorArray(treadSteps,waterSteps);
    }

    bool StampWater(Vector3 boot,float force){
        float x=boot.x,z=boot.z;
        bool flat=waterWorld==StreetIndex.Haifeng&&z>=52;
        float grade=flat?0:.072f;
        float plane=flat?-3.757f:-grade*z;
        if(Mathf.Abs(boot.y-plane)>.135f||SummerSound.OnLid(waterWorld,boot))return false;
        // The spur has dry raised sleepers, even in the flooded sections.
        if(waterWorld==StreetIndex.Zone&&(!MarshTrack.Wet(x,z)||MarshTrack.Rail(x,z)||
            (Mathf.Abs(x-MarshTrack.Axis(z))<1.05f&&MarshTrack.Sleepers(z))))return false;
        if(waterWorld==StreetIndex.Moor&&(z>60||Mathf.Abs(x)>2.25f||Squall<=.01f))return false;
        if(waterWorld==StreetIndex.Sunrise&&Mathf.Abs(x)>2.32f)return false;
        float heading=yaw*Mathf.Deg2Rad;
        waterContacts[waterNext]=new Vector4(x,boot.y,z,force);
        waterSteps[waterNext]=new Vector4(Mathf.Sin(heading),Mathf.Cos(heading),grade,0);
        waterNext=(waterNext+1)%WaterHistory;
        return true;
    }
}
