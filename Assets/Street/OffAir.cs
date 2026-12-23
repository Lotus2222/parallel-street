using UnityEngine;
public partial class SummerSound
{
    public int Footfall=>next;
    public float[] LoopTrack(){
        var buf=Mono(atmos[count-1],0,seconds*rate);
        for(int i=0;i<buf.Length;i++)buf[i]*=BedGain(count,40);
        return buf;
    }
    public void TrackDrop(float[] mix,int frame,int fps)=>Overlay(mix,frame*rate/fps,drop.clip,.31f*Air);
    public void TrackSole(float[] mix,int frame,int fps,bool run,float z){
        if(lastClip)Overlay(mix,frame*rate/fps,lastClip,lastGain);
    }
    public void EndTrack(float[] mix,string path)=>WriteWave(mix,path);
    public void ExportDrop(string path){
        var mix=Mono(atmos[count-1],0,rate*24/10);
        for(int i=0;i<mix.Length;i++)mix[i]*=BedGain(count,4);
        TrackDrop(mix,8,10);
        Overlay(mix,rate*227/100,soles[(int)Floor.Cork,6],StepGain(false,true));
        for(int i=0;i<rate/8;i++)mix[mix.Length-1-i]*=i/(rate/8f);
        WriteWave(mix,path);
    }
}