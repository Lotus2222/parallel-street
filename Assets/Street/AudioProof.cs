using System.IO;
using System.Collections;
using UnityEngine;

public partial class Walk {
    IEnumerator StreetAudioCheck(string folder){
        bool ok=true;
        var prev=World;
        OpenSettings();
        ok&=sound.Audible(prev);
        float left=sound.Air,right=sound.Steps;
        Slide(airBar,Zone(airBar).xMin);
        ok&=sound.Air==0&&sound.Steps==right;
        Slide(footBar,Zone(footBar).xMax);
        ok&=sound.Air==0&&sound.Steps==1;
        sound.SetLevel(true,left);sound.SetLevel(false,right);
        CloseSettings(false);
        for(int j=1;j<=Worlds+1;j++){
            int target=j>Worlds?Unlisted:j;
            if(j<=Worlds)DirectTravel(j);
            else{ResetTravel();for(int i=0;i<10;i++)TapTab(40+i*.18);TickFall(1.8f);}
            yield return null;
            ok&=World==target&&sound.Prove(j,folder);
        }
        Debug.Log("STREET AUDIO CHECK "+ok);
        Application.Quit(ok?0:6);
    }
}
public partial class SummerSound {
    Vector3 referenceStepLevels;
    public bool Audible(int w)=>world==(w==-1?count:w)&&decks[active].clip==atmos[world-1];
    public bool Prove(int id,string folder){
        for(int i=0;i<18;i++)Mix(.04f);
        bool ok=Audible(id)&&decks[active].volume>0&&decks[1-active].clip==null;
        // Compare walk, run and landing before the per-step variation is applied.
        var levels=new Vector3(StepGain(false,false),StepGain(true,false),StepGain(false,true));
        if(id==1)referenceStepLevels=levels;
        ok&=levels==referenceStepLevels&&levels.x>0&&levels.x<levels.y&&levels.y<levels.z;
        if(id==1||id==StreetIndex.Paris)Debug.Log($"STEP LEVELS {id} {levels.ToString("F5")}");
        if(id==StreetIndex.Paris)ok&=Surface(id,Vector3.zero)==Floor.Stone&&Surface(id,new Vector3(2.52f,0,0))==Floor.Concrete&&
            radio.clip.name=="Poste"&&RadioLevel(12)==0&&RadioLevel(2)>0;
        if(id==StreetIndex.Shaft)ok&=Surface(id,Vector3.zero)==Floor.Concrete&&Surface(id,Vector3.forward*43f)==Floor.Steel;
        if(id==StreetIndex.Orchard)ok&=Surface(id,new Vector3(0,0,30))==Floor.Boards;
        if(id==StreetIndex.Forest)ok&=Surface(id,new Vector3(0,0,11))==Floor.Gravel&&Surface(id,new Vector3(1,0,11))==Floor.Loam;
        if(id!=9&&id!=count)ok&=Surface(id,new Vector3(-.63f,0,5))==Floor.Steel;
        var clip=atmos[id-1];
        ok&=clip.name=="A"+StreetIndex.Recording(id).ToString("00");
        ok&=clip.channels==2&&clip.frequency==rate&&clip.samples>=40*rate;
        for(int k=0;k<id-1;k++)ok&=clip!=atmos[k];
        int older=-1,old=-1;
        for(int i=0;i<10;i++){
            Track(1.4f,i>=7);
            ok&=sampleId!=old&&sampleId!=older&&sampleId<6;
            older=old;old=sampleId;
        }
        Land();ok&=sampleId>=6;
        double sq=0;
        var dry=Mono(clip,0,rate*12);
        float gain=BedGain(id,0);
        foreach(float v in dry)sq+=v*v*gain*gain;
        double db=10*System.Math.Log10(sq/dry.Length);
        ok&=db< -48&&db> -68;
        Export(Path.Combine(folder,"Room"+id+".wav"),true);
        Export(Path.Combine(folder,"Walk"+id+".wav"));
        Debug.Log($"ROOM {id} pass={ok} bed={db:F1}dB surface={floors[id-1]} seconds={clip.samples/rate}");
        return ok;
    }
}
