using UnityEngine;

// Offline camera passes and validation read the exact imported player clips.
// Only a proof run requests managed arrays.
public partial class SummerSound
{
    static float[] Mono(AudioClip clip,int start=0,int size=0){
        int n=size==0?clip.samples:size;
        float[] x=new float[n*clip.channels];
        if(!clip.GetData(x,start))throw new System.Exception("Cannot read "+clip.name);
        if(clip.channels==1)return x;
        float[] dst=new float[n];
        for(int j=0;j<n;j++)dst[j]=(x[j*2]+x[j*2+1])*.5f;
        return dst;
    }
    static void Overlay(float[] mix,int at,AudioClip clip,float gain){
        var x=Mono(clip);
        for(int j=0;j<x.Length&&j+at<mix.Length;j++)mix[j+at]+=x[j]*gain;
    }
    public void Export(string path,bool atRail=false){
        var mix=Mono(atmos[world-1],0,seconds*rate);
        var flow=world==StreetIndex.Sunshower?Mono(runoff.clip):null;
        float[] song=world==StreetIndex.Paris&&!atRail?Mono(radio.clip):null;
        var dyn=world==StreetIndex.Bastion?Mono(dynamo.clip):null;
        var tin=world==StreetIndex.Bastion?Mono(sheet.clip):null;
        int n=0;
        var take=new System.Random(1960);
        int[] previous={-1,-1};
        for(int j=0;j<mix.Length;j++){
            float t=j/(float)rate;
            float pos=atRail?51.52f-Walk.start.z:world==count?TapeDistance(t):TourDistance(t);
            if(!atRail&&world>=4)pos+=3.98f*Mathf.SmoothStep(0,1,pos/48.65f);
            float z=Walk.start.z+pos;
            mix[j]*=BedGain(world,z);
            if(dyn!=null){
                var pos79=new Vector3(Walk.start.x,1.595f-.072f*z,z);
                mix[j]+=dyn[j%dyn.Length]*FortGain(dynamoPoint-pos79,.088f)+tin[j%tin.Length]*FortGain(sheetPoint-pos79,.23f);
            }
            if(flow!=null)mix[j]+=flow[j%flow.Length]*Air*Air*(.035f+.061f*Mathf.SmoothStep(0,1,(z-31)/20));
            if(song!=null&&j<song.Length)mix[j]+=song[j]*RadioLevel((cafe-new Vector3(Walk.start.x,1.595f-.072f*z,z)).magnitude);
        }
        if(world==StreetIndex.Shambhala&&!atRail){
            Overlay(mix,(int)(rate*3.63f),ridgeBell.clip,.057f*Air*Air);
            Overlay(mix,(int)(rate*13.89f),ridgeBell.clip,.042f*Air*Air);
        }
        if(flow!=null&&!atRail)Overlay(mix,(int)(rate*4.2f),furin.clip,.051f*Air*Air);
        if(!atRail)for(int j=0;j<mix.Length;j++){
            float t=j/(float)rate;
            float pos=world==count?TapeDistance(t):TourDistance(t);
            if(world>=4)pos+=3.98f*Mathf.SmoothStep(0,1,pos/48.65f);
            if(pos<(n+1)*.831f)continue;
            var at=Walk.start+Vector3.forward*pos;
            int id=n%6;
            float volume=StepGain(false,false);
            if(world==StreetIndex.Paris){
                int foot=n%2;
                id=take.Next(3)*2+foot;
                if(id==previous[foot])id=(id+2+2*take.Next(2))%6;
                previous[foot]=id;
                volume*=.906f+.143f*(float)take.NextDouble();
            }
            n++;
            Overlay(mix,j,soles[(int)Surface(world,at),id],volume);
        }
        WriteWave(mix,path);
    }
}
