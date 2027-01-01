using UnityEngine;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using A=StreetSidearm;

public partial class Walk {
    // One record per object for this run. InWell is a reference to the frame,
    // never an additional magazine. Rounds belong to the magazine alone.
    const int EmptyHand=-1,Receiver=0,Magazine=1,Capacity=8;
    enum Where { Pavement,Hand,Basket,InWell,Flight,Pack,Left,Worn,Absent,Installed }
    sealed class Parcel {
        public int home,world;
        public Where place;
        public V point,normal;
        public float yaw;
        public bool reverse;
        public V basketSeat;
        public float basketYaw;
    }
    sealed class InkSpot {
        public int street,seed;
        public V point,normal;
        public float size;
    }
    sealed class Cargo {
        public int rounds=Capacity;
        // The follower does not lock the slide just by seating an empty magazine.
        public bool slideLocked;
        public Parcel[] parts;
        public List<InkSpot> stains=new List<InkSpot>();
        public int Hand=>parts[0].place==Where.Hand?0:parts[1].place==Where.Hand?1:EmptyHand;
        public bool Complete=>parts[1].place==Where.InWell;
    }
    // Lives on the player for one game. Opening the executable always starts
    // with unassembled parts, a full magazine and clean streets. No prefs.
    Cargo cargo;
    Transform bicycle;
    StreetSidearm sidearm;
    Material droppedMetal;
    readonly Transform[] parcels=new Transform[ItemCount];
    readonly Transform[] hardware=new Transform[A.Flash];
    int Held=>cargo?.Hand??EmptyHand;
    V BasketCenter=>bicycle.TransformPoint(new V(.641f,.86f,0));
    bool ArmReady=>cargo!=null&&Held==Receiver&&cargo.Complete;
    static Cargo NewCargo(){
        Parcel PlacePart(int w,float x,float z,float az)=>new Parcel{home=w,world=w,point=new V(x,-.072f*z+.006f,z),
            normal=new V(0,1,.072f).normalized,yaw=az};
        return new Cargo {parts=new[]{PlacePart(3,1.47f,2.56f,31),PlacePart(4,-1.61f,2.14f,-26)}};
    }
    void PrepareCargo(){
        if(cargo!=null||wrist==null)return;
        bicycle=GameObject.Find("01   Slope/Bicycle")?.transform;
        if(!bicycle){Debug.LogError("Missing neutral anchor");return;}
        cargo=NewCargo();
        PrepareMask();
        sidearm=new StreetSidearm();
        droppedMetal=new Material(Resources.Load<Shader>("StreetParcel"));
        StreetSidearm.ApplyFinish(droppedMetal);
        SetParcelLight(World);
        for(int j=0;j<2;j++)parcels[j]=new GameObject(j==0?"Receiver":"Magazine").transform;
        for(int j=0;j<hardware.Length;j++){
            var tr=hardware[j]=new GameObject(sidearm.parts[j].name).transform;
            tr.SetParent(parcels[j==A.Mag||j==A.Round?1:0],false);
            tr.gameObject.AddComponent<MeshFilter>().sharedMesh=sidearm.parts[j];
            var r=tr.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=droppedMetal;
        }
        RefreshCargo();
        PrepareMechanics();
    }
    static V ParcelPivot(int j)=>j==Receiver?new V(0,-4.79f,-5.03f):j==Magazine?new V(0,-5.86f,0):V.zero;
    V ParcelCenter(int j)=>parcels[j].TransformPoint(ParcelPivot(j));
    void RefreshCargo(){
        for(int j=0;j<2;j++){
            var tr=parcels[j];var p=cargo.parts[j];
            if(p.place==Where.Flight)continue;
            bool carried=p.place==Where.Hand||p.place==Where.Pack||p.place==Where.Left;
            tr.gameObject.SetActive(!carried);
            if(p.place==Where.InWell){
                tr.SetParent(parcels[0],false);tr.localScale=V.one;tr.localPosition=A.Well;tr.localRotation=A.Cant;
                continue;
            }
            if(carried){tr.SetParent(null,false);continue;}
            bool stowed=p.place==Where.Basket;
            tr.SetParent(stowed?bicycle:Street(p.world).transform,false);
            tr.localScale=V.one*.01f;
            V n=stowed?V.up:p.normal;
            var q=stowed?bicycle.rotation*Q.Euler(0,p.basketYaw,p.reverse?-90:90):RestPose(p);
            V plane=stowed?bicycle.TransformPoint(p.basketSeat):p.point;
            tr.SetPositionAndRotation(plane+n*(j==0?.0185f:.0142f)-q*(ParcelPivot(j)*.01f),q);
        }
        hardware[A.Round].gameObject.SetActive(cargo.rounds>0);
        hardware[A.Slide].localPosition=cargo.slideLocked?V.forward*3.55f:V.zero;
        RestLoose();
    }
    const int BasketTarget=ItemCount;
    int basketVisits;
    void SeatInBasket(int id){
        // Project the sight line onto the mouth. Keep this choice in bicycle
        // space across scene changes, including refreshes of the other part.
        V origin=bicycle.InverseTransformPoint(eye.transform.position);
        V dir=bicycle.InverseTransformDirection(eye.transform.forward);
        V aim=dir.y<-.025f?origin+dir*((.93f-origin.y)/dir.y):new V(.641f,.93f,0);
        float x=Clamp((aim.x-.641f)/.156f,-1,1),z=Clamp(aim.z/.156f,-1,1);
        float pulse=++basketVisits*2.399963f;
        bool gun=id==Receiver,both=gun&&cargo.Complete;
        float turn=(both?37:gun?7:10)*(.76f*Sin(pulse)+.24f*x);
        // Bound the rotated footprint on the narrow bottom of the basket.
        // Loose parts share two non-overlapping lanes. A joined gun uses both.
        float length=gun?.104f:.061f,width=gun?.071f:.023f;
        float sine=Abs(Sin(turn*Deg2Rad)),cosine=Cos(turn*Deg2Rad);
        float room=.135f-length*cosine-width*sine;
        float side=length*sine+width*cosine;
        float lo=(gun?-.135f:.058f)+side,hi=(both||!gun?.135f:.052f)-side;
        float dx=room*Clamp(.68f*x+.57f*Cos(pulse),-1,1);
        float dz=Lerp(lo,hi,.5f+.28f*z+.211f*Sin(pulse+.8f));
        var part=cargo.parts[id];
        part.basketSeat=new V(.641f+dx,.75f,dz);
        // Rest on the nearer face, without spinning the wrist through a
        // half turn on its way to the basket.
        Q grip=eye.transform.rotation*ParcelReach.StreetRotation(ParcelReach.Grasp(true,!gun));
        Q facing=bicycle.rotation*Q.Euler(0,90+turn,0);
        part.basketYaw=90+turn+(V.Dot(grip*V.forward,facing*V.forward)<0?180:0);
        part.reverse=V.Dot(grip*V.right,V.up)<0;
    }
    // Measure from the feet. Leaning, crouching or changing FOV must not
    // extend the player's reach. Allow for a slope but not another floor.
    const float GroundReach=1.6f,BasketReach=1.45f;
    bool WithinReach(V target,float radius){
        V d=target-transform.position;
        return d.y>=-.5f&&d.y<=1.55f&&d.x*d.x+d.z*d.z<=radius*radius;
    }
    bool BasketInReach=>bicycle.gameObject.activeInHierarchy&&WithinReach(BasketCenter,BasketReach);
    // Test the ends as well as the middle so a nearby part can straddle
    // a screen edge without requiring pixel-perfect aim.
    bool CargoVisible(V p){
        var view=eye.WorldToViewportPoint(p);
        if(view.z<eye.nearClipPlane||view.z>eye.farClipPlane||
           view.x<0||view.x>1||view.y<0||view.y>1)return false;
        V origin=eye.transform.position,d=p-origin;
        // The bicycle has one solid hit box around its wire frame. Ignore
        // that hit but keep testing for walls on either side of the bike.
        foreach(var h in Physics.RaycastAll(origin,d.normalized,d.magnitude-.002f,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){
            var t=h.transform;
            if(t==bicycle||t==transform||t==tenant)continue;
            // In Haifeng a tall invisible pedestrian boundary cuts through
            // the bicycle. Only the basket may cross this movement constraint.
            if((p-BasketCenter).sqrMagnitude<.16f&&h.collider is MeshCollider&&
               t.name=="HF   Walkway 1")continue;
            return false;
        }
        return true;
    }
    bool PartVisible(int j){
        var tr=parcels[j];
        if(!tr.gameObject.activeInHierarchy)return false;
        if(CargoVisible(ParcelCenter(j)))return true;
        if(j==Magazine)
            return CargoVisible(tr.TransformPoint(new V(0,-.42f,0)))||
                   CargoVisible(tr.TransformPoint(new V(0,-11.43f,0)));
        return CargoVisible(tr.TransformPoint(new V(0,.22f,-14.87f)))||
               CargoVisible(tr.TransformPoint(new V(0,.23f,3.92f)))||
               CargoVisible(tr.TransformPoint(new V(0,-10.94f,2.16f)));
    }
    bool BasketVisible(){
        if(!bicycle.gameObject.activeInHierarchy)return false;
        if(CargoVisible(BasketCenter))return true;
        // Match the top rim and floor in Roadster.Basket.
        for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2)
            if(CargoVisible(bicycle.TransformPoint(new V(.641f+s*.184f,.974f,k*.184f)))||
               CargoVisible(bicycle.TransformPoint(new V(.641f+s*.139f,.746f,k*.139f))))return true;
        return false;
    }
    bool CanRetrieve(int id){
        var p=Entry(id);
        // Accept the first bounce, but never take an item out of a hand
        // or straight back out of the well before it has hit the ground.
        if(p.place==Where.Basket)return BasketInReach;
        return p.world==World&&(p.place==Where.Pavement||p.place==Where.Flight&&flights[id].grounded)
            &&WithinReach(ParcelCenter(id),GroundReach);
    }
    int LookForParcel(){
        V origin=eye.transform.position,axis=eye.transform.forward;
        float Focus(V point){
            V d=point-origin;
            return V.Dot(axis,d.normalized);
        }
        bool basket=BasketInReach&&BasketVisible();
        int pick=-1;float best=-1;
        for(int j=0;j<2;j++){
            var p=cargo.parts[j];
            if(!CanRetrieve(j))continue;
            // The wire basket is also an interaction target. A parcel
            // can be lower than its rim, especially against a raised curb.
            if(!(p.place==Where.Basket&&basket)&&!PartVisible(j))continue;
            float f=Focus(ParcelCenter(j));
            if(f>best){pick=j;best=f;}
        }
        if(Held<0||!basket)return pick;
        if(pick<0)return BasketTarget;
        if(cargo.parts[pick].place!=Where.Basket)
            return Focus(BasketCenter)>best?BasketTarget:pick;

        // With the other part in the basket the usual action is to join
        // them. Aim specifically at the unoccupied half to stow separately.
        float Miss(V point)=>V.Cross(point-origin,axis).sqrMagnitude;
        if(Miss(BasketCenter)<.035f*.035f||Miss(ParcelCenter(pick))<.049f*.049f)return pick;
        float side=Held==Receiver?-1:1;
        V empty=bicycle.TransformPoint(new V(.641f,.93f,side*.09f));
        V occupied=bicycle.TransformPoint(new V(.641f,.93f,-side*.09f));
        return Miss(empty)<.133f*.133f&&Miss(empty)<Miss(occupied)?BasketTarget:pick;
    }
    void SetParcel(int id,Where place){
        var p=cargo.parts[id];p.place=place;p.world=World;
        // The handoff commits only when the magazine actually leaves the well.
        if(id==Magazine&&place!=Where.InWell)cargo.slideLocked=false;
        if(place==Where.Basket)SeatInBasket(id);
        if(id==Receiver&&cargo.Complete)cargo.parts[Magazine].world=p.world;
    }
    void GroundNearFeet(Parcel item,bool crossing,float offset=0){
        V feet=transform.position,dir=Direction(eye.transform.forward);
        V pt=feet;V normal=V.up;
        for(int k=0;k<4;k++){
            V aim=feet+dir*((crossing?.22f+offset:.77f)*(1-k/3f));
            V from=aim+V.up*.55f;
            if(Physics.Linecast(eye.transform.position,from,out var wall,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&wall.transform!=transform)continue;
            if(Physics.Raycast(from,V.down,out var floor,12,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&floor.normal.y>.6f&&floor.transform!=transform&&floor.transform!=tenant&&floor.transform!=bicycle){
                pt=floor.point;normal=floor.normal;break;
            }
        }
        item.point=pt+normal*.002f;item.normal=normal;item.yaw=yaw+17;item.reverse=false;
    }
    void LayDown(bool crossing){
        int id=Held;if(id<0)return;
        GroundNearFeet(cargo.parts[id],crossing);
        SetParcel(id,Where.Pavement);RefreshCargo();
        if(!crossing)HandleItem(Manipulation.Drop,id);
    }
    // The only physical item already belongs at the old location. Temporarily
    // move that same mesh for the old camera alone, then restore it even if
    // rendering is interrupted. No second pickup or carried image is created.
    sealed class ReleasedParcel {
        readonly Transform item;
        readonly V start,end,scale,drift,speed;
        readonly Q pose,rest,spin;
        public ReleasedParcel(Walk player,int id){
            item=player.parcels[id];
            end=item.position;rest=item.rotation;scale=item.localScale;
            var camera=player.eye;
            player.wrist.ReleaseInStreet(camera,item,id);
            start=item.position;pose=item.rotation;
            speed=player.body.enabled?V.ClampMagnitude(player.body.velocity,4):V.zero;
            speed.y=0;
            drift=camera.transform.TransformDirection(.012f,.086f,.44f);
            spin=Q.Euler(-14,-63,34);
            Restore();
        }
        public void Present(float seconds){
            float t=Clamp01(seconds/.81f);
            float fall=t*t;
            // Carry the player's initial horizontal momentum as the hand
            // opens. Do not let a sprint immediately overtake the object.
            float settle=SmoothStep(0,1,InverseLerp(.36f,.84f,t));
            V p=V.Lerp(start,end,fall)+drift*(t*(1-t)*2.4f)+speed*seconds*(1-settle);
            item.SetPositionAndRotation(p,Q.Slerp(pose*Q.Slerp(Q.identity,spin,t),rest,fall*fall));
            item.localScale=new V(scale.x,scale.y,-scale.z);
        }
        public void Restore(){
            item.SetPositionAndRotation(end,rest);
            item.localScale=scale;
        }
    }
    ReleasedParcel DepartCargo(){
        if(cargo==null)return null;
        DepartPack();
        DepartMask();
        // Finish throws against the old street before replacing its colliders.
        StepFlights(3,true);
        ReleasedParcel outgoing=null;
        if(Held>=0){
            int id=Held;
            LayDown(true);
            if(LivePassage&&!falling&&!settingsOpen&&wrist!=null&&wrist.ShowsItem)
                outgoing=new ReleasedParcel(this,id);
        }
        CancelHandling();
        return outgoing;
    }
    bool TakeOrJoin(int pick){
        if(pick<0||(pick>=FilterSlot&&pick!=BasketTarget)||RightLoose>=0)return false;
        int id=Held;
        if(pick!=BasketTarget){
            var p=cargo.parts[pick];
            if(!CanRetrieve(pick))return false;
            bool fromBike=p.place==Where.Basket;
            if(id<0){
                SetParcel(pick,Where.Hand);HandleItem(fromBike?Manipulation.Unstow:Manipulation.Lift,pick);
            }else{
                if(id==pick||cargo.Complete)return false;
                SetParcel(Receiver,Where.Hand);SetParcel(Magazine,Where.InWell);
                HandleItem(Manipulation.Join,id);
            }
            BendForPickup(fromBike);
        }else{
            if(id<0||!BasketInReach)return false;
            SetParcel(id,Where.Basket);RefreshCargo();HandleItem(Manipulation.Stow,id);
            return true;
        }
        RefreshCargo();return true;
    }
    void DisposeCargo(){
        respirator?.Release();respirator=null;
        relay?.Release();relay=null;
        for(int i=0;i<FilterSlot;i++)if(parcels[i])Destroy(parcels[i].gameObject);
        if(droppedMetal)Destroy(droppedMetal);
        scars?.Dispose();scars=null;
        sidearm?.Release();DisposeInk();ReleaseMechanics();
    }
}
