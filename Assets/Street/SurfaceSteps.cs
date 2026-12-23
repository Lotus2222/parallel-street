using UnityEngine;

public partial class SummerSound
{
    enum Floor { Asphalt, Concrete, Wet, Snow, Stone, Boards, Tile, Loam, Gravel, Steel, Cork, Brick }
    static readonly Floor[] floors={
        Floor.Asphalt, Floor.Concrete, Floor.Asphalt, Floor.Wet, Floor.Brick,
        Floor.Stone, Floor.Concrete, Floor.Tile, Floor.Snow, Floor.Stone,
        Floor.Tile, Floor.Concrete, Floor.Brick, Floor.Tile,
        Floor.Asphalt, Floor.Brick, Floor.Loam, Floor.Stone, Floor.Steel, Floor.Cork
    };
    static Floor Surface(int id,Vector3 at){
        float x=at.x,z=at.z;
        if(id==9)return Floor.Snow;
        if(id==count)return Floor.Cork;
        bool disc=(x+.63f)*(x+.63f)+(z-5)*(z-5)<.129f||
                  (x-.76f)*(x-.76f)+(z-19)*(z-19)<.103f||
                  (x+.4f)*(x+.4f)+(z-39)*(z-39)<.141f;
        if(disc)return Floor.Steel;
        float drain=Mathf.Repeat(z+15+(x<0?0:4),9);
        if(Mathf.Abs(x)>2.05f&&Mathf.Abs(x)<2.32f&&drain>.06f&&drain<.57f)return Floor.Steel;
        if(id==StreetIndex.Shaft)return z>=38.5f||Mathf.Abs(x)>1.66f?Floor.Steel:Floor.Concrete;
        if(id==StreetIndex.Paris&&Mathf.Abs(x)>2.33f)return Floor.Concrete;
        if(id==StreetIndex.Forest)return Mathf.Abs(x)<.72f?Floor.Gravel:Floor.Loam;
        if(id==StreetIndex.Orchard&&z>28&&z<32)return Floor.Boards;
        return floors[id-1];
    }
    readonly AudioClip[,] soles=new AudioClip[12,8];
    readonly System.Random rng=new System.Random(7482);
    readonly int[] last={-1,-1,-1};
    int next,sampleId;
    float distance,lastGain;
    AudioClip lastClip;
    void LoadSoles(){
        for(int f=0;f<12;f++)for(int j=0;j<8;j++)soles[f,j]=Sample("S"+f.ToString("00")+"_"+j);
    }
    public void Land(){
        distance=0;
        Foot(false,true);
    }
    public void Track(float travel,bool fast){
        if(travel<=.0002f)return;
        distance+=travel;
        float interval=(fast?1.055f:.785f)*(next%2==0?1:.973f);
        if(distance<interval)return;
        distance%=interval;
        Foot(fast,false);
    }
    float StepGain(bool fast,bool land)=>.255f*Steps*Steps*(land?1.35f:fast?1.09f:.86f);
    void Foot(bool fast,bool land){
        int side=next%2;
        if(land)sampleId=last[2]==6?7:6;
        else{
            int k=rng.Next(3)*2+side;
            sampleId=k==last[side]?(k+2+2*rng.Next(2))%6:k;
        }
        last[land?2:side]=sampleId;
        var floor=Surface(world,transform.position);
        lastClip=soles[(int)floor,sampleId];
        lastGain=StepGain(fast,land)*(.906f+.143f*(float)rng.NextDouble());
        var shoe=shoes[next++%shoes.Length];
        shoe.Stop();shoe.clip=lastClip;
        shoe.panStereo=land?0:side==0?-.094f:.094f;
        shoe.pitch=(land?.94f:fast?1.073f:1)*(.976f+.048f*(float)rng.NextDouble());
        shoe.volume=lastGain;shoe.Play();
        if(Steps>0)duck=1;
    }
}
