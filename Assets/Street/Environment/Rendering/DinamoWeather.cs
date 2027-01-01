using UnityEngine;
using static UnityEngine.Mathf;

public partial class Walk {
    internal DinamoWeather ponente;
    internal bool DinamoRunning=>!proof&&!previewVeil&&!settingsOpen&&!falling&&Application.isFocused&&World==StreetIndex.Futuro;
    internal Transform DinamoRoot=>Street(StreetIndex.Futuro).transform;
}

// A dry crosswind passes the power hall. One light gap travels from the
// chimneys to the eastern viaduct; the sunlit air outlasts the gust.
// Menu thumbnails and travel freeze the clock rather than drawing a new sky.
[DisallowMultipleComponent]
public sealed class DinamoWeather:MonoBehaviour {
    Walk walk;
    Mesh cityMesh;
    readonly System.Random local=new System.Random();
    float clock,until,crosswind,duration,speed;
    bool passing;
    public float Shade{get;private set;}
    public float Air{get;private set;}
    public float Center{get;private set;}=-91;
    public float Wind{get;private set;}
    public int StructureFaces=>cityMesh?(int)cityMesh.GetIndexCount(0)/3:0;
    internal Mesh Structures=>cityMesh;
    float Draw(float a,float b)=>Lerp(a,b,(float)local.NextDouble());
    void Awake(){
        walk=FindAnyObjectByType<Walk>();
        if(!walk){enabled=false;return;}
        walk.ponente=this;
        until=Draw(8,16);
        cityMesh=DinamoWorks.Build();
        var works=new GameObject("Officine e gallerie");
        works.transform.SetParent(walk.DinamoRoot,true);
        works.AddComponent<MeshFilter>().sharedMesh=cityMesh;
        works.AddComponent<MeshRenderer>().sharedMaterial=walk.dinamoSkin;
    }
    void OnEnable(){if(walk)Apply();}
    void OnDestroy(){if(cityMesh)Destroy(cityMesh);}
    internal void Turn(){
        passing=!passing;
        if(passing){
            duration=until=Draw(16,24);
            speed=Draw(.77f,1);
        }else until=Draw(29,58);
    }
    void Update(){
        if(!walk||!walk.DinamoRunning)return;
        if(Input.GetKeyDown(KeyCode.T))Turn();
        Advance(Min(.1f,Time.deltaTime));
    }
    internal void Advance(float dt){
        until-=dt;if(until<=0)Turn();
        clock+=dt;
        float p=passing?1-until/duration:1;
        Wind=MoveTowards(Wind,passing?speed:.065f,dt*(passing?.49f:.13f));
        // Return the gap to the west only once the previous shadow is gone.
        if(!passing&&Shade<=0)Center=-91;
        if(passing)Center=MoveTowards(Center,Lerp(-91,87,p),dt*14);
        Shade=MoveTowards(Shade,passing&&p>.06f?1:0,dt*(passing?.25f:.22f));
        Air=MoveTowards(Air,passing&&p>.28f?1:0,dt*(passing?.135f:.061f));
        crosswind+=dt*(.16f+Wind*.84f);
        Apply();
    }
    internal void Sample(float time,float shade,float wind,float center,float air,float travel){
        clock=time;Shade=shade;Wind=wind;Center=center;Air=air;crosswind=travel;
        Apply();
    }
    void Apply(){
        float gust=Wind*(.81f+.12f*Sin(clock*1.73f)+.07f*Sin(clock*3.56f+.83f));
        Shader.SetGlobalVector("_Front303",new Vector4(Shade,gust,Center,Air));
        Shader.SetGlobalVector("_Clock303",new Vector4(clock,crosswind,0,0));
    }
}
