using UnityEngine;

// Both the wire supports and the vehicle use the same centreline in world metres.
public sealed class SignalTrolley:MonoBehaviour {
    public Transform[] booms;
    public Transform[] wheels;
    public Transform[] shoes;
    public const float curb=-15.66f, stop=-6.42f, poleLength=5.893f;
    public const float span=15f, first=-117f;
    public static float Road(float x)=>80.33f+1.88f*Mathf.Sin(x*.094f-.58f)+.045f*x;
    static Vector3 WireNode(int index,int s){
        float x=first+span*.125f*index,t=(index%8)*.125f;
        return new Vector3(x,curb+5.948f-.384f*t*(1-t),Road(x)+.51f+.326f*s);
    }
    public static Vector3 WireAt(float x,int s){
        float t=(x-first)*8/span;
        int index=Mathf.FloorToInt(t);
        return Vector3.Lerp(WireNode(index,s),WireNode(index+1,s),t-index);
    }

    // Continuous braking and departure, then a return outside the view past the trees.
    const float speed=6.27f;
    float elapsed=13.63f;
    public float ContactError{get;private set;}
    public static float Position(float t){
        t=Mathf.Repeat(t,42)-3;
        if(t<11)return stop+speed*(13-t);
        if(t<15)return stop+.125f*speed*(15-t)*(15-t);
        if(t<21)return stop;
        if(t<25)return stop-.125f*speed*(t-21)*(t-21);
        return stop-speed*(t-23);
    }
    void OnEnable(){Animate(elapsed);}
    void Update(){
        elapsed+=Time.deltaTime;
        Animate(elapsed);
    }
    public void Animate(float time){
        if(booms==null||booms.Length!=2||!booms[0])return;
        float x=Position(time);
        // The front and rear wheel contact patches straddle the curve.
        float a=Road(x-2.93f),b=Road(x+2.93f);
        transform.SetPositionAndRotation(new Vector3(x,curb,.5f*(a+b)+.51f),
            Quaternion.Euler(0,-Mathf.Atan2(b-a,5.86f)*Mathf.Rad2Deg,0));
        Shader.SetGlobalVector("_RouteHeadlamp",transform.TransformPoint(new Vector3(-6.99f,.98f,0)));
        ContactError=0;
        for(int j=0;j<2;j++){
            Transform t=booms[j];
            Vector3 p=t.position;
            float lo=p.x,hi=lo+poleLength;
            int s=j*2-1;
            for(int k=0;k<12;k++){
                float u=.5f*(lo+hi);
                if((WireAt(u,s)-p).sqrMagnitude<poleLength*poleLength)lo=u;else hi=u;
            }
            Vector3 tip=WireAt(.5f*(lo+hi),s);
            t.rotation=Quaternion.FromToRotation(Vector3.up,tip-p);
            shoes[j].position=tip;
            ContactError=Mathf.Max(ContactError,Vector3.Distance(t.TransformPoint(Vector3.up*poleLength),tip));
        }
        for(int j=0;j<wheels.Length;j++)wheels[j].localRotation=Quaternion.Euler(0,0,-x* Mathf.Rad2Deg/.512f);
    }
}
