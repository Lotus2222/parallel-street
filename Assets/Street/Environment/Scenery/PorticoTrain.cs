using UnityEngine;

// The engine travels past twice in a 46 second field recording.
// Exhaust keeps its own world positions when the engine leaves the stage.
public sealed class PorticoTrain : MonoBehaviour {
    public Transform engine,rod;
    public Transform[] steam;
    const float period=23, speed=7.6f, spacing=.282f;
    public bool held;
    float clock;
    public void Pose(float seconds){
        float t=Mathf.Repeat(seconds+11.92f,period);
        float x=(t-10.971f)*speed;
        Vector3 offset=new Vector3(x,-6.87f,118);
        engine.localPosition=offset;
        float theta=t*speed/.836f;
        rod.localPosition=offset+new Vector3(Mathf.Sin(theta),Mathf.Cos(theta),0)*.391f;
        for(int i=0;i<steam.Length;i++){
            float age=Mathf.Repeat(seconds+i*spacing,steam.Length*spacing);
            float u=age/(steam.Length*spacing);
            float w=(.497f+1.84f*Mathf.Sqrt(u))*(1f-Mathf.SmoothStep(0,1,(u-.45f)/.5f));
            float lift=3.67f*(1-Mathf.Exp(-age*.962f))+.57f*age;
            Vector3 at=offset+new Vector3(-1.415f-age*3.01f,4.91f+lift+.241f*Mathf.Sin(i*5.74f+age)*Mathf.Min(1,age),Mathf.Sin(i*4.12f+.54f*age)*.867f);
            steam[i].localPosition=at;
            steam[i].localScale=new Vector3(w*1.59f+.005f,w+.005f,w+.005f);
        }
    }
    void Update(){if(!held)Pose(clock+=Time.deltaTime);}
}
