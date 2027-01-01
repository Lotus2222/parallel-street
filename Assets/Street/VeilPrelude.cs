using UnityEngine;
using V=UnityEngine.Vector3;
using Cry=SummerSound.Cry;
using static UnityEngine.Mathf;

public partial class Walk {
    // Before the reveal there is one short sound behind the listener. Its
    // timing, surface and pitch are independent of the player's own shoes.
    int omen,preludeFeet;
    float firstSound,secondSound,footAt;
    bool firstCry;
    V preludeSource;
    void ResetPrelude(){
        preludeSource=default;omen=preludeFeet=0;firstSound=secondSound=footAt=0;
    }
    // Enter the existing minute of warnings at the instant of the murder.
    // A later capture still uses the normal quiet recovery and random cues.
    void BeginMerchantPrelude(){
        ResetPrelude();
        quiet=firstSound=60;
        firstCry=false;
        footAt=Dice(64,72);preludeFeet=hauntRandom.Next(2,4);
        secondSound=Dice(100,111);
        Prelude();
    }
    void Prelude(){
        if(quiet<60)return;
        if(firstSound==0){
            firstSound=Dice(76,88);secondSound=Dice(100,111);
            firstCry=Dice(0,1)<.4f;
            footAt=Dice(64,72);preludeFeet=hauntRandom.Next(2,4);
        }
        V ahead=Direction(eye.transform.forward);
        if(preludeFeet>0&&quiet>=footAt){
            if(preludeSource==default)
                preludeSource=transform.position-ahead*Dice(5.2f,7.2f)+V.Cross(V.up,ahead)*(Dice(0,1)<.5f?-1:1);
            V d=Flat(preludeSource-transform.position);
            if(d.magnitude<2.3f||d.magnitude>11||V.Dot(d.normalized,ahead)>.28f)preludeFeet=0;
            else{
                sound.EchoStep(preludeSource,hauntRandom.Next(0,4),Dice(.75f,.88f));
                preludeSource-=d.normalized*.47f;
                preludeFeet--;footAt=(float)quiet+Dice(.45f,.94f);
            }
        }
        if(omen>1||quiet<(omen==0?firstSound:secondSound))return;
        bool distant=(omen++==0)==firstCry;
        V across=V.Cross(V.up,ahead)*(Dice(0,1)<.5f?-1:1);
        V at=eye.transform.position+(distant?
            (ahead+across*Dice(.45f,1.6f)).normalized*Dice(36,49)+V.up*6:
            across*Dice(5.8f,9.7f)-ahead*Dice(1,5)+V.up*.44f);
        sound.Utter(distant?Cry.Across:Cry.Cough,at,Dice(.8f,.95f));
    }
}
