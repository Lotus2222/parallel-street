using UnityEngine;
using static UnityEngine.Mathf;

public partial class Walk {
    // A short drop in a distribution line, sometimes followed by the other
    // side. This clock and random stream are independent of encounter rolls.
    static readonly int feedId=Shader.PropertyToID("_StreetFeed");
    readonly System.Random lineRandom=new System.Random();
    float supplyWait,lineAge,lineZ,runLength,delayAcross,duration,depthLoss;
    bool feedLeft,secondDip;
    int lineWorld;
    Vector4 line;
    float FeedRoll(float min,float max)=>Lerp(min,max,(float)lineRandom.NextDouble());

    void RestoreCurrent(){
        lineWorld=0;lineAge=supplyWait=0;line=Vector4.zero;
        Shader.SetGlobalVector(feedId,line);
    }
    bool GridActive=>Lens.flicker&&!Refuge(World)&&quiet>=Grace&&nightAge>=HuntAge&&
        !settingsOpen&&!previewVeil&&!falling&&chapter!=Beat.Torn;
    void Fault(float amount){
        // Lock to street coordinates for this whole event, including
        // during a fast turn. An outage cannot follow the player's head.
        float z=eye.transform.position.z+Sign(eye.transform.forward.z)*FeedRoll(6,24);
        if(z>54)z=FeedRoll(57,83);
        lineZ=Clamp(z,-10,86);runLength=FeedRoll(6.4f,12.2f);
        depthLoss=FeedRoll(.51f,.74f)+.17f*amount;
        duration=FeedRoll(.93f,1.79f);
        feedLeft=FeedRoll(0,1)<.5f;
        secondDip=FeedRoll(0,1)<.24f+.39f*amount;
        delayAcross=FeedRoll(0,1)<.27f+.32f*amount?FeedRoll(.39f,.82f):-1;
        lineAge=0;
    }
    static float Sag(float t,float length){
        return Ease(0,.154f,t)*(1-Ease(length*.49f,length,t));
    }
    void TickCurrent(float dt){
        if(!GridActive){if(lineWorld!=0)RestoreCurrent();return;}
        if(lineWorld!=World){
            RestoreCurrent();lineWorld=World;
            supplyWait=FeedRoll(3.2f,8.4f);
        }
        float amount=Clamp01(.69f*Ease(HuntAge,HuntAge+110,nightAge)+.31f*pressure/5f);
        if(supplyWait>0){
            supplyWait=Max(0,supplyWait-dt);
            if(supplyWait>0)return;
            Fault(amount);
        }
        lineAge+=dt;
        float a=Sag(lineAge,duration);
        if(secondDip){
            a*=1-.67f*Ease(.19f,.38f,lineAge)*(1-Ease(.45f,.71f,lineAge));
        }
        float b=delayAcross<0?0:Sag(lineAge-delayAcross,duration*.91f)*.81f;
        if(lineAge>duration+Max(0,delayAcross)){
            supplyWait=Lerp(FeedRoll(13,24),FeedRoll(5.7f,13.6f),amount);
            if(FeedRoll(0,1)<.18f)supplyWait+=FeedRoll(5,13);
            line=Vector4.zero;
        }else{
            line=new Vector4(lineZ,runLength,(feedLeft?a:b)*depthLoss,(feedLeft?b:a)*depthLoss);
        }
        Shader.SetGlobalVector(feedId,line);
    }
}
