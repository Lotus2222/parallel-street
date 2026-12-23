using UnityEngine;

// The guide beam, every bogie and the moving cars share this curve.
// The chord through the two bogie seats determines each rigid car's bearing.
public sealed class Skyrail : MonoBehaviour
{
    public Transform[] cars=new Transform[3];
    public static Vector3 Point(float x){
        return new Vector3(x,-4.815f+.459f*Mathf.Sin(.0471f*x),79.6f+4.413f*Mathf.Sin(.0492f*x+.59f)+.021f*x);
    }
    public const float Period=20.54f;
    public static float Centre(float t)=>9.72f*(Mathf.Repeat(t+Period*.5f,Period)-Period*.5f);
    void OnEnable(){Pose(Time.timeSinceLevelLoad);}
    void Update(){Pose(Time.timeSinceLevelLoad);}
    public void Pose(float t){
        float x=Centre(t);
        for(int i=0;i<cars.Length;i++){
            float at=x+(1-i)*9.766f;
            Vectors(at,out Vector3 a,out Vector3 b);
            Transform body=cars[i];
            body.position=(a+b)*.5f;
            body.rotation=Quaternion.FromToRotation(Vector3.right,b-a);
        }
    }
    static void Vectors(float at,out Vector3 a,out Vector3 b){
        a=Point(at-3.31f);b=Point(at+3.31f);
    }
}
