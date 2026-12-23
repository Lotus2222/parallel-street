using UnityEngine;

// The crank pin and connecting rod are a single slider-crank. The brass
// wheel at the shop is driven by the same rhythm, but at watch scale.
public sealed class SteamTime : MonoBehaviour
{
    public Transform airship,propeller,wheel,rod,slide,pendulum,winding,clockHand;
    public const float Period=4.25f;
    float time;
    void OnEnable(){SetTime(time);}
    void Update(){time+=Time.deltaTime;SetTime(time);}
    public void SetTime(float t){
        float crank=2*Mathf.PI*t/Period;
        wheel.localRotation=Quaternion.Euler(0,0,crank*Mathf.Rad2Deg);
        Vector3 pin=wheel.localPosition+new Vector3(1.85f*Mathf.Cos(crank),1.85f*Mathf.Sin(crank),-.369f);
        float axle=wheel.localPosition.y;
        Vector3 end=new Vector3(pin.x+Mathf.Sqrt(6.72f*6.72f-(pin.y-axle)*(pin.y-axle)),axle,pin.z);
        rod.localPosition=pin;
        rod.localRotation=Quaternion.FromToRotation(Vector3.right,end-pin);
        slide.localPosition=end;
        pendulum.localRotation=Quaternion.Euler(0,90,14.5f*Mathf.Sin(t*3.14159f));
        winding.localRotation=Quaternion.Euler(0,90,-t*18);
        clockHand.localRotation=Quaternion.Euler(0,0,-6*(23+Mathf.Floor(t)));
        float travel=(t-3.5f)*.0145f;
        airship.position=new Vector3(5.8f+61.5f*Mathf.Sin(travel),34.58f+.622f*Mathf.Sin(t*.219f),114+10.9f*Mathf.Sin(travel)+18*Mathf.Cos(travel));
        // Follow the tangent through the turn at either end of the route.
        float heading=Mathf.Atan2(18*Mathf.Sin(travel)-10.9f*Mathf.Cos(travel),Mathf.Cos(travel)*61.5f)*Mathf.Rad2Deg;
        airship.rotation=Quaternion.Euler(0,heading,.76f*Mathf.Sin(t*.14f));
        propeller.localRotation=Quaternion.Euler(t*307,0,0);
    }
}
