using System.IO;
using System.Collections;
using UnityEngine;

public partial class Walk {
    IEnumerator StreetAudioCheck(string folder){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetOvertone")>=0){
            yield return OvertoneCheck(folder);yield break;
        }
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
        if(floors.Length!=count){Debug.LogError($"Missing floor presets: {floors.Length} for {count} worlds");return false;}
        bool ok=Audible(id)&&decks[active].volume>0&&decks[1-active].clip==null;
        // Compare walk, run and landing before the per-step variation is applied.
        var levels=new Vector3(StepGain(false,false),StepGain(true,false),StepGain(false,true));
        if(id==1)referenceStepLevels=levels;
        ok&=levels==referenceStepLevels&&levels.x>0&&levels.x<levels.y&&levels.y<levels.z;
        if(id==1||id==StreetIndex.Paris)Debug.Log($"STEP LEVELS {id} {levels.ToString("F5")}");
        if(id==StreetIndex.Paris)ok&=Surface(id,Vector3.zero)==Floor.Stone&&Surface(id,new Vector3(2.52f,0,0))==Floor.Concrete&&
            radio.clip.name=="Poste"&&RadioLevel(12)==0&&RadioLevel(2)>0;
        if(id==StreetIndex.Haifeng)ok&=Surface(id,Vector3.zero)==Floor.Asphalt&&Surface(id,Vector3.right*2.57f)==Floor.Concrete&&atmos[id-1].length>42.9f;
        if(id==StreetIndex.Futuro)ok&=Surface(id,Vector3.zero)==Floor.Stone&&Surface(id,new Vector3(2.5f,0,0))==Floor.Gravel&&
            Surface(id,new Vector3(-.63f,0,5))==Floor.Stone&&!OnLid(id,new Vector3(-.63f,0,5))&&
            Surface(id,new Vector3(0,0,49))==Floor.Steel;
        if(id==StreetIndex.Zone)ok&=Surface(id,new Vector3(0,0,10))==Floor.Wet&&
            Surface(id,new Vector3(MarshTrack.Axis(17)-MarshTrack.Gauge,0,17))==Floor.Steel&&
            Surface(id,new Vector3(2.54f,0,10))==Floor.Loam&&
            Surface(id,new Vector3(MarshTrack.Axis(14*MarshTrack.Pitch),0,14*MarshTrack.Pitch))==Floor.Boards&&
            Surface(id,new Vector3(MarshTrack.Axis(48),0,48))==Floor.Gravel&&
            !MarshTrack.Sleepers(45*MarshTrack.Pitch)&&!MarshTrack.Sleepers(39)&&
            !MarshTrack.Rail(MarshTrack.Axis(44.25f)+MarshTrack.Gauge,44.25f);
        if(id==StreetIndex.Empire)ok&=Surface(id,Vector3.zero)==Floor.Stone&&Surface(id,new Vector3(2.51f,0,0))==Floor.Concrete;
        if(id==StreetIndex.Shaft)ok&=Surface(id,Vector3.zero)==Floor.Concrete&&Surface(id,Vector3.forward*43f)==Floor.Steel;
        if(id==StreetIndex.Orchard)ok&=Surface(id,new Vector3(0,0,30))==Floor.Boards;
        if(id==StreetIndex.Bastion)ok&=Surface(id,new Vector3(0,0,11))==Floor.Asphalt&&Surface(id,new Vector3(2,0,11))==Floor.Gravel&&atmos[id-1].name=="A41";
        if(id==StreetIndex.Moor)ok&=Surface(id,Vector3.zero)==Floor.Stone&&Surface(id,Vector3.forward*50)==Floor.Wet&&Surface(id,Vector3.right*7)==Floor.Loam;
        if(id==StreetIndex.Sunshower)ok&=Surface(id,Vector3.zero)==Floor.Wet&&runoff.clip.name=="SunRunoff"&&furin.clip.name=="SunFurin"&&runoff.volume>0&&atmos[id-1].length>48;
        if(id==StreetIndex.Shambhala)ok&=Surface(id,Vector3.zero)==Floor.Stone&&ridgeBell.clip.name=="RidgeBell";
        if(id==StreetIndex.Expressionism)ok&=Surface(id,Vector3.zero)==Floor.Stone&&StreetIndex.Recording(id)==37;
        if(id==StreetIndex.Gorge)ok&=Surface(id,Vector3.zero)==Floor.Concrete&&Surface(id,new Vector3(0,0,50))==Floor.Wet&&StreetIndex.Recording(id)==43;
        if(id==StreetIndex.Arles)ok&=Surface(id,Vector3.zero)==Floor.Stone&&StreetIndex.Recording(id)==39;
        if(id==StreetIndex.Matera)ok&=Surface(id,Vector3.zero)==Floor.Stone&&StreetIndex.Recording(id)==40;
        if(id==count)ok&=Surface(id,Vector3.zero)==Floor.Cork&&StreetIndex.Recording(id)==21;
        if(id==StreetIndex.Spore){
            var oldLid=new Vector3(-.63f,0,5);
            ok&=Surface(id,oldLid)==Floor.Stone&&!OnLid(id,oldLid)&&
                Surface(id,Vector3.right*2.1f)==Floor.Loam&&StreetIndex.Recording(id)==44;
        }else if(id!=9&&id!=count&&id!=StreetIndex.Moor&&id!=StreetIndex.Futuro)ok&=Surface(id,new Vector3(-.63f,0,5))==Floor.Steel;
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
