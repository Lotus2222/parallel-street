using UnityEngine;

public sealed class Balance:MonoBehaviour
{
    void Update(){
        float t=Time.timeSinceLevelLoad;
        transform.localRotation=Quaternion.Euler(0,14+19*Mathf.Sin(t*.231f)+11*Mathf.Sin(t*.463f),0);
    }
}
