using UnityEngine;
using static UnityEngine.Mathf;

public static class FellGround {
    public static float Ease(float a,float b,float x)=>SmoothStep(0,1,InverseLerp(a,b,x));
    public const float BridgeStart=41.8f, BridgeEnd=52f;
    public static float Stream(float x)=>52f+Ease(3,32,Abs(x))*(3.6f*Sin(x*.109f)+1.4f*Cos(x*.222f));
    public static float Level(float storm)=>-8.06f+.46f*storm;
    public static float Road(float z)=>-.072f*Min(60,z)+2.38f*Ease(61,88,z);
    public static float Slope(float x,float z){
        float lateral=Abs(x),near=Ease(2.15f,9.5f,lateral);
        float a=PerlinNoise(120+x*.064f,130+z*.064f)-.5f;
        float b=PerlinNoise(3+x*.15f,208+z*.15f)-.5f;
        float wild=Ease(12,46,lateral);
        float cliff=Ease(83,124,z);
        float elevation=Road(z)+near*(.12f+(.76f+4*wild)*a+.21f*b+wild*1.4f*Sin(z*.113f+x*.07f));
        float far=Ease(37,92,lateral)+Ease(-14,-55,z);
        elevation+=far*(4+13*a+2.1f*b);
        float bluffs=Ease(78,98,z+Sin(x*.26f)*2)*Ease(15,54,Abs(x));
        elevation+=bluffs*(4.7f+15*a);
        float cut=Ease(91,120,z+5*a+1.4f*b);
        elevation-=cut*(32+cliff*13);
        float bed=Abs(z-Stream(x));
        float scour=1-Ease(4,14,Abs(x));
        float gorge=1-Ease(4f+1.38f*scour+1.3f*b,9.3f+.47f*scour+.49f*a,bed);
        return Lerp(elevation,-9.22f+.72f*a+.51f*b,gorge);
    }
    public static float Feet(float x,float z)=>Abs(x)<2.62f&&z>=BridgeStart&&z<=BridgeEnd?Road(z):Slope(x,z);
    // Survey the church fields relative to their own grade. At the gorge
    // keep a single datum for the bridge, its broken edges and the bed below.
    public static float SurveyGrade(float x,float z)=>z>=BridgeStart?Road(z):Slope(x,z);
}
public partial class Walk {
    public bool InMoor=>World==StreetIndex.Moor;
    [HideInInspector]public Material moorSkin;
    [HideInInspector]public Texture2D[] fellMaps;
    [HideInInspector]public BoxCollider[] pavingColliders;
    [HideInInspector]public MeshRenderer streetPaving;
    public static readonly string[] FellMaps={"FellCourses","FellCoursesN","FellMasonry","FellMasonryN","FellCrag","FellCragN",
        "FellHeather","FellHeatherN","FellSlabs","FellSlabsN","FellSlabsARM","FellBark","FellBarkN","HFTimber"};
    public float Squall{get;private set;}=1;
    bool stormWanted=true,lightning=true;
    float frontTime,boltIn=9.7f,elapsed=50,boltYaw=-.105f,pealIn=-1;
    void FellAtmosphere(int world){
        bool here=world==StreetIndex.Moor;
        if(streetPaving)streetPaving.enabled=!here;
        if(!RecordingStreet&&pavingColliders!=null)foreach(var c in pavingColliders)if(c)c.enabled=!here;
        if(!here)return;
        if(fellMaps!=null)foreach(var t in fellMaps)if(t)Shader.SetGlobalTexture("_"+t.name,t);
        ShowFellWeather();
    }
    void ShowFellWeather(){
        float pulse=Exp(-elapsed*8.6f)+.64f*Exp(-Abs(elapsed-.172f)*22);
        Shader.SetGlobalVector("_FellWeather",new Vector4(frontTime,Squall,lightning?pulse*Squall:0,boltYaw));
        if(sound&&!RecordingStreet)sound.tempest=Squall;
    }
    void TickFell(){
        if(Input.GetKeyDown(KeyCode.T))stormWanted=!stormWanted;
        if(Input.GetKeyDown(KeyCode.L))lightning=!lightning;
        float dt=Min(.12f,Time.deltaTime);
        Squall=MoveTowards(Squall,stormWanted?1:0,dt*.31f);
        frontTime+=dt;elapsed+=dt;
        if(stormWanted){
            boltIn-=dt;
            if(boltIn<=0){
                boltYaw=Random.Range(-.53f,.71f);elapsed=0;
                pealIn=Random.Range(1.04f,3.55f);
                boltIn=Random.Range(16f,34f);
            }
        }
        if(pealIn>=0){
            pealIn-=dt;
            if(pealIn<0&&Squall>.42f)sound.Peal(.58f*Vector3.Dot(eye.transform.right,new Vector3(Sin(boltYaw),0,Cos(boltYaw))));
        }
        if(transform.position.y< -12)Place(start,angle.y,angle.x);
        ShowFellWeather();
    }
}
