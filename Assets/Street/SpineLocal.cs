using UnityEngine;

// The end of the train clears the portal before wrapping to the opposite bore.
[DisallowMultipleComponent]
public sealed class SpineLocal : MonoBehaviour {
    public const float halfRun=101, cycle=19;
    public bool returning;
    double entered;
    bool started;
    void OnEnable(){
        // Menu thumbnails temporarily disable this root. Resume in phase.
        if(!started){entered=Time.timeAsDouble;started=true;}
        Move();
    }
    void Update()=>Move();
    void Move(){
        float t=(float)(((Time.timeAsDouble-entered)/cycle+(returning?.905:.405))%1);
        var p=transform.localPosition;
        p.x=(returning?1:-1)*(1-2*t)*halfRun;
        transform.localPosition=p;
    }
}