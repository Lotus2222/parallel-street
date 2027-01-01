using UnityEngine;

public partial class SummerSound
{
    enum Floor { Asphalt, Concrete, Wet, Snow, Stone, Boards, Tile, Loam, Gravel, Steel, Cork, Brick }
    static readonly Floor[] floors={
        Floor.Asphalt, Floor.Loam, Floor.Asphalt, Floor.Wet, Floor.Brick,
        Floor.Stone, Floor.Concrete, Floor.Tile, Floor.Snow, Floor.Stone,
        Floor.Tile, Floor.Concrete, Floor.Brick, Floor.Stone,
        Floor.Asphalt, Floor.Brick, Floor.Asphalt, Floor.Stone, Floor.Steel, Floor.Stone, Floor.Gravel,
        Floor.Stone, Floor.Asphalt, Floor.Stone, Floor.Stone, // Portico, Haifeng, Moor, Futuro
        Floor.Wet, // Impression Sunrise
        Floor.Wet, // Sunshower
        Floor.Stone, // Shambhala
        Floor.Stone, // German Expressionism
        Floor.Concrete, // Three Gorges
        Floor.Stone, // Arles
        Floor.Stone, // Matera
        Floor.Cork // Undertow
    };
    // A cover is a specific target. Rails, drains and metal decking are
    // steel too, but cannot supply the single missed step onto a lid.
    internal static bool OnLid(int id,Vector3 at){
        if(id==StreetIndex.Spore||id==StreetIndex.Moor||id==StreetIndex.Futuro||id==9||id==count)return false;
        float x=at.x,z=at.z;
        return (x+.63f)*(x+.63f)+(z-5)*(z-5)<.129f||
               (x-.76f)*(x-.76f)+(z-19)*(z-19)<.103f||
               (x+.4f)*(x+.4f)+(z-39)*(z-39)<.141f;
    }
    static Floor Surface(int id,Vector3 at){
        float x=at.x,z=at.z;
        if(id==StreetIndex.Spore)return Mathf.Abs(x)<1.52f?Floor.Stone:Floor.Loam;
        if(id==StreetIndex.Moor){
            if(Mathf.Abs(x)<2.04f)
                return z>=FellGround.BridgeStart&&z<=FellGround.BridgeEnd?Floor.Wet:Floor.Stone;
            return Floor.Loam;
        }
        if(id==9)return Floor.Snow;
        if(id==count)return Floor.Cork;
        if(id==StreetIndex.Futuro)return z>=46.5f?Floor.Steel:Mathf.Abs(x)>2.33f?Floor.Gravel:Floor.Stone;
        if(OnLid(id,at))return Floor.Steel;
        if(id==StreetIndex.Gorge)return z>45.5f?Floor.Wet:z>26?Floor.Stone:Floor.Concrete;
        if(id==StreetIndex.Bastion)return Mathf.Abs(x+.16f*Mathf.Sin(.61f*z))<1.43f?Floor.Asphalt:Floor.Gravel;
        if(id==StreetIndex.Sunshower)return Floor.Wet;
        if(id==StreetIndex.Shambhala||id==StreetIndex.Pomegranate)return Floor.Stone;
        float drain=Mathf.Repeat(z+15+(x<0?0:4),9);
        if(Mathf.Abs(x)>2.05f&&Mathf.Abs(x)<2.32f&&drain>.06f&&drain<.57f)return Floor.Steel;
        if(id==StreetIndex.Zone){
            float center=MarshTrack.Axis(z);
            if(MarshTrack.Rail(x,z))return Floor.Steel;
            if(Mathf.Abs(x)>2.28f)return Floor.Loam;
            if(Mathf.Abs(x-center)<1.05f&&MarshTrack.Sleepers(z))return Floor.Boards;
            if(MarshTrack.Wet(x,z))return Floor.Wet;
            return Floor.Gravel;
        }
        if(id==StreetIndex.Plain)return Mathf.Abs(x)>2.02f?Floor.Concrete:Floor.Asphalt;
        if(id==StreetIndex.Haifeng)return Mathf.Abs(x)>2.32f?Floor.Concrete:Floor.Asphalt;
        if(id==StreetIndex.Shaft)return z>=38.5f||Mathf.Abs(x)>1.66f?Floor.Steel:Floor.Concrete;
        if((id==StreetIndex.Empire||id==StreetIndex.Paris)&&Mathf.Abs(x)>2.33f)return Floor.Concrete;
        if(id==StreetIndex.Sunrise)return Mathf.Abs(x)>2.32f?Floor.Stone:Floor.Wet;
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
    public int ShoeContacts{get;private set;}
    internal AudioSource LastShoe=>shoes[(next-1)%shoes.Length];
    internal static float CaseGain(int world,Vector3 pos){
        return Surface(world,pos) switch {
            Floor.Snow or Floor.Loam or Floor.Cork=>.14f,
            Floor.Gravel=>.38f,Floor.Wet=>.76f,
            Floor.Tile or Floor.Steel=>1.13f,
            Floor.Boards=>.61f,_=>1
        };
    }
    public int ShoeVariant{get;private set;}
    public bool ShoeRunning{get;private set;}
    internal void CaptureFoot(System.Action<string,float,float,float> marker){
        var shoe=LastShoe;
        marker(shoe.clip.name,shoe.pitch,shoe.volume,shoe.panStereo);
    }
    // Zero at heel contact, one full turn per pair of steps. Keep fractional
    // progress when the player changes pace between two contacts.
    float interval;
    internal float FootPhase=>Mathf.PI*((next&1)+(interval>0?distance/interval:0));
    float Interval(bool fast,bool sneak)=>(sneak?.586f:fast?1.055f:.785f)*(next%2==0?1:.973f);
    public void Track(float travel,bool fast,bool sneak=false){
        if(travel<=.0002f)return;
        float stride=Interval(fast,sneak);
        if(interval>0&&stride!=interval)distance*=stride/interval;
        interval=stride;
        distance+=travel;
        if(distance<interval)return;
        distance%=interval;
        Foot(fast,false,sneak);
        interval=Interval(fast,sneak);
        ShoeContacts++;ShoeVariant=sampleId;ShoeRunning=fast;
    }
    float StepGain(bool fast,bool land)=>.255f*Steps*Steps*(land?1.35f:fast?1.09f:.86f);
    void Foot(bool fast,bool land,bool sneak=false){
        int side=next%2;
        if(land)sampleId=last[2]==6?7:6;
        else{
            int k=rng.Next(3)*2+side;
            sampleId=k==last[side]?(k+2+2*rng.Next(2))%6:k;
        }
        last[land?2:side]=sampleId;
        var floor=Surface(world,transform.position);
        if(world==StreetIndex.Zone&&floor==Floor.Wet){
            Vector3 p=transform.position+ears.right*(land?0:side==0?-.083f:.083f);
            Shader.SetGlobalVector(side==0?"_MarshLeft":"_MarshRight",
                new Vector4(p.x,p.z,Time.timeSinceLevelLoad,land?1.26f:fast?1.13f:1));
        }
        lastClip=soles[(int)floor,sampleId];
        float weight=sneak?.28f:1;
        lastGain=StepGain(fast,land)*weight*(.906f+.143f*(float)rng.NextDouble());
        var shoe=shoes[next++%shoes.Length];
        shoe.Stop();shoe.clip=lastClip;
        shoe.panStereo=land?0:side==0?-.094f:.094f;
        shoe.pitch=(land?.94f:fast?1.073f:1)*(.976f+.048f*(float)rng.NextDouble());
        if(world==StreetIndex.Gorge)lastGain*=1+.32f*Mathf.Clamp01(2.5f-Mathf.Abs(transform.position.z-14.5f));
        shoe.volume=lastGain;shoe.Play();
        if(Steps>0)duck=Mathf.Max(duck,weight);
    }
}
