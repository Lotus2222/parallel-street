using UnityEngine;

// Pivot is the bearing at the nose of the nacelle, in its own local frame.
[DisallowMultipleComponent]
public sealed class OrchardRotor : MonoBehaviour {
    public float degreesPerSecond, phase;
    void OnEnable() => Pose();
    void Update() => Pose();
    void Pose(){
        float angle=(float)((Time.timeAsDouble*degreesPerSecond+phase)%360.0);
        transform.localRotation=Quaternion.AngleAxis(angle,Vector3.forward);
    }
}