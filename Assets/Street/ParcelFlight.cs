using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    // All four objects use the same street collisions and reachable fallback.
    struct ParcelFlight {
        public V center,speed,spin;
        public float age,nextImpact;
        public bool grounded;
    }
    readonly ParcelFlight[] flights=new ParcelFlight[ItemCount];
    readonly RaycastHit[] flightHits=new RaycastHit[16];
    static Q RestPose(Parcel p)=>Q.FromToRotation(V.up,p.normal)*Q.Euler(0,p.yaw,p.reverse?-90:90);

    bool SweepParcel(V start,V step,float radius,out RaycastHit hit){
        hit=default;
        float length=step.magnitude;
        if(length<.00001f)return false;
        int count=Physics.SphereCastNonAlloc(start,radius,step/length,flightHits,length,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        bool found=false;
        for(int i=0;i<count;i++){
            var h=flightHits[i];var t=h.transform;
            if(t.IsChildOf(transform)||(tenant&&t.IsChildOf(tenant)))continue;
            if(found&&h.distance>=hit.distance)continue;
            hit=h;found=true;
        }
        return found;
    }
    static float ContactRadius(int id)=>id==Receiver?.062f:id==Magazine?.036f:id==CoreSlot?.069f:.077f;
    void LaunchParcel(int id,bool eject){
        var tr=parcels[id];var view=eye.transform;
        // Keep a reachable fallback for gaps or open borders in a street.
        GroundNearFeet(Entry(id),false);
        if(id>=FilterSlot)MoveEntry(id,Where.Flight);
        else SetParcel(id,Where.Flight);
        tr.SetParent(Street(World).transform,false);
        wrist.ReleaseInStreet(eye,tr,id,!eject);
        tr.gameObject.SetActive(true);
        RefreshCargo();
        var f=new ParcelFlight{center=ParcelCenter(id)};
        V carry=body.enabled?V.ClampMagnitude(body.velocity,4)*.6f:V.zero;
        f.speed=carry+(eject?view.forward*1.26f-tr.up*1.43f:view.forward*5.1f+V.up*1.68f);
        f.spin=view.TransformDirection(eject?new V(203,-92,-141):new V(404,155,273));
        // A view model can extend through a wall. Sweep out from the eye
        // first, then simulate the free object from the near side.
        V outwards=f.center-view.position;
        if(SweepParcel(view.position,outwards,ContactRadius(id),out var wall))
            f.center=view.position+outwards.normalized*Max(0,wall.distance-.003f);
        flights[id]=f;
        ClickGun(eject?Clack.Transfer:Clack.Swing,eject?.46f:.28f);
    }
    void StepFlights(float dt,bool silent=false){
        for(int id=0;id<flights.Length;id++){
            var p=Entry(id);
            if(p.place!=Where.Flight)continue;
            var tr=parcels[id];var q=tr.rotation;
            ref var f=ref flights[id];
            bool landed=false;
            float remaining=dt;
            while(remaining>0&&!landed){
                float step=Min(remaining,1f/90);
                remaining-=step;f.age+=step;
                if(f.age>2.5f){landed=true;break;}
                f.speed+=V.down*(9.81f*step);
                q=Q.Euler(f.spin*step)*q;
                if(f.grounded)q=Q.RotateTowards(q,id>=FilterSlot?LooseRotation(p):RestPose(p)*Q.Euler(0,180,0),step*730);
                V delta=f.speed*step;
                if(!SweepParcel(f.center,delta,ContactRadius(id),out var hit)){
                    f.center+=delta;continue;
                }
                V n=hit.normal;
                f.center+=delta.normalized*hit.distance+n*.0015f;
                float speedIn=Max(0,-V.Dot(f.speed,n));
                bool floor=n.y>=.64f&&!hit.transform.IsChildOf(bicycle);
                if(!silent&&id==Magazine&&speedIn>.83f&&f.age>=f.nextImpact){
                    // Multiple sweeps against the same edge are one audible contact.
                    f.nextImpact=f.age+.065f;
                    float gain=f.grounded?Min(.095f,speedIn*.065f):Min(.36f,speedIn*.064f);
                    if(floor)gain*=MagazineFloorGain(hit.point);
                    ClickAt(f.grounded?Clack.MagBounce:Clack.MagDrop,hit.point,gain);
                }else if(!silent&&id>=FilterSlot&&speedIn>1.1f&&f.age>=f.nextImpact){
                    f.nextImpact=f.age+.065f;
                    ClickAt(id==CoreSlot?Clack.Brass:Clack.Thump,hit.point,Min(.34f,speedIn*.049f));
                }else if(!silent&&id==Receiver&&speedIn>1.1f)
                    ClickAt(Clack.Seat,hit.point,Min(.57f,speedIn*.093f));
                f.speed=V.ProjectOnPlane(f.speed,n)*.45f+n*(speedIn*(id==Magazine?.21f:.16f));
                f.spin*=.42f;
                if(!floor)continue;
                // Convert from the mirrored hand mesh to a face on the slope.
                // Rotate towards this contact over the short bounce.
                V axis=Q.Inverse(Q.FromToRotation(V.up,n))*(q*V.back);
                if(!f.grounded)p.reverse=V.Dot(q*V.right,n)>0;
                p.yaw=Atan2(axis.x,axis.z)*Rad2Deg;
                p.point=hit.point+n*.002f;p.normal=n;f.grounded=true;
                landed=speedIn<.83f&&f.speed.sqrMagnitude<.83f;
            }
            if(landed){
                p.place=Where.Pavement;RefreshCargo();
            }else{
                tr.SetPositionAndRotation(f.center-q*V.Scale(ParcelPivot(id),tr.localScale),q);
            }
        }
    }
}
