using UnityEngine;

[DefaultExecutionOrder(-10)]
public sealed class ShaftMachine : MonoBehaviour {
    public bool rotor,needle;
    internal event System.Action LiftMoved;
    void OnEnable(){
        if(!rotor&&!needle)MoveLift();
    }
    void MoveLift(){
        Vector3 p=transform.localPosition;
        p.y=-3.5f+17.5f*Mathf.Sin(.122f*Time.time);
        transform.localPosition=p;
        LiftMoved?.Invoke();
    }
    void Update(){
        if(rotor)transform.localRotation=Quaternion.AngleAxis(-Time.time*37,Vector3.forward);
        else if(needle){
            // A slow charge and a short drop drive both the hand and the two steam ports.
            float t=Mathf.Repeat(Time.time+8,15);
            float pressure=Mathf.SmoothStep(0,1,t/10.4f)-Mathf.SmoothStep(0,1,(t-10.4f)/2.1f);
            float angle=153-114*pressure+.32f*Mathf.Sin(21.5f*t);
            transform.localRotation=Quaternion.AngleAxis(angle,Vector3.forward);
            Shader.SetGlobalFloat("_ReliefTime",t);
        }
        else MoveLift();
    }
}
