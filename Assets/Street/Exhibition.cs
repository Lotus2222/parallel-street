using UnityEngine;

// Both views share a clock, including the overview tiles in the travel menu.
// Wrapping takes place behind the two buildings that screen each terminus.
public sealed class Exhibition : MonoBehaviour {
    public Transform tram,liner,rotor,beacon;
    void OnEnable()=>Pose(Time.timeSinceLevelLoad);
    void Update()=>Pose(Time.timeSinceLevelLoad);
    public void Pose(float t){
        if(tram){
            float x=Mathf.Repeat(6.35f*t+62,156)-78;
            tram.localPosition=new Vector3(x,-8.395f,76.4f);
        }
        if(rotor)rotor.localRotation=Quaternion.Euler(0,19+17*t,0);
        if(beacon)beacon.localRotation=Quaternion.Euler(0,7.2f*t-19,0);
        if(liner){
            // Between the fair and the downtown skyline, beyond the camera
            // clip distance before returning for another crossing.
            float x=614-Mathf.Repeat(561+11.54f*t,1228);
            liner.localPosition=new Vector3(x,36.52f+.027f*x,158);
            liner.localRotation=Quaternion.Euler(0,0,1.55f);
        }
    }
}
