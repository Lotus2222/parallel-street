using UnityEngine;

public partial class SummerSound {
    AudioSource dynamo,sheet;
    static readonly Vector3 dynamoPoint=new Vector3(3.85f,-.49f,15.18f),sheetPoint=new Vector3(-3.68f,2.27f,6.18f);
    void LoadBastion(){
        dynamo=Voice(true);dynamo.clip=Sample("FortDynamo");
        sheet=Voice(true);sheet.clip=Sample("FortTin");
    }
    void BastionSound(bool on){
        if(!on){dynamo.Stop();sheet.Stop();return;}
        MixBastion();dynamo.Play();sheet.Play();
    }
    float FortGain(Vector3 v,float gain)=>gain*Air*Air/(1+.042f*v.sqrMagnitude);
    void MixBastion(){
        void Pan(AudioSource a,Vector3 p,float volume){
            Vector3 d=p-ears.position;
            a.panStereo=.79f*Vector3.Dot(ears.right,d.normalized);
            a.volume=FortGain(d,volume);
        }
        Pan(dynamo,dynamoPoint,.088f);Pan(sheet,sheetPoint,.23f);
    }
}
