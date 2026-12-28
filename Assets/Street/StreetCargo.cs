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
    enum Where { Pavement,Hand,Basket,InWell }
    sealed class Parcel {
        public int home,world;
        public Where place;
        public V point,normal;
        public float yaw;
    }
    sealed class InkSpot {
        public int street,seed;
        public V point,normal;
        public float size;
    }
    sealed class Cargo {
        public int rounds=Capacity;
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
    readonly Transform[] parcels=new Transform[2];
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
        sidearm=new StreetSidearm();
        droppedMetal=new Material(Resources.Load<Shader>("StreetParcel"));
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
    static V ParcelPivot(int j)=>j==0?new V(0,-4.79f,-5.03f):new V(0,-5.86f,0);
    V ParcelCenter(int j)=>parcels[j].TransformPoint(ParcelPivot(j));
    void RefreshCargo(){
        for(int j=0;j<2;j++){
            var tr=parcels[j];var p=cargo.parts[j];
            bool enteringBasket=p.place==Where.Basket&&action==Manipulation.Stow&&handlingId==j&&manipulationTime<.56f;
            tr.gameObject.SetActive(p.place!=Where.Hand&&!enteringBasket);
            if(p.place==Where.InWell){
                tr.SetParent(parcels[0],false);tr.localScale=V.one;tr.localPosition=A.Well;tr.localRotation=A.Cant;
                continue;
            }
            if(p.place==Where.Hand){tr.SetParent(null,false);continue;}
            bool stowed=p.place==Where.Basket;
            tr.SetParent(stowed?bicycle:Street(p.world).transform,false);
            tr.localScale=V.one*.01f;
            V n=stowed?V.up:p.normal;
            var q=(stowed?bicycle.rotation*Q.Euler(0,90,0):Q.FromToRotation(V.up,n)*Q.Euler(0,p.yaw,0))*Q.Euler(0,0,90);
            V plane=stowed?bicycle.TransformPoint(new V(0.641f,.75f,j==0?-.044f:.079f)):p.point;
            tr.SetPositionAndRotation(plane+n*(j==0?.0185f:.0142f)-q*(ParcelPivot(j)*.01f),q);
        }
        hardware[A.Round].gameObject.SetActive(cargo.rounds>0);
        hardware[A.Slide].localPosition=cargo.rounds==0?V.forward*3.55f:V.zero;
    }
    const int BasketTarget=2;
    // The camera lens and line of sight decide reach. Test the ends as
    // well as the middle so a part or the basket can straddle a screen edge.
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
    int LookForParcel(){
        V origin=eye.transform.position,axis=eye.transform.forward;
        float Focus(V point){
            V d=point-origin;
            return V.Dot(axis,d.normalized);
        }
        bool basket=BasketVisible();
        int pick=-1;float best=-1;
        for(int j=0;j<2;j++){
            var p=cargo.parts[j];
            if(p.place!=Where.Basket&&(p.place!=Where.Pavement||p.world!=World))continue;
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
        if(id==Receiver&&cargo.Complete)cargo.parts[Magazine].world=p.world;
    }
    void LayDown(bool crossing){
        int id=Held;if(id<0)return;
        var item=cargo.parts[id];
        V feet=transform.position,dir=Direction(eye.transform.forward);
        V pt=feet;V normal=V.up;
        for(int k=0;k<4;k++){
            V aim=feet+dir*((crossing?.22f:.77f)*(1-k/3f));
            V from=aim+V.up*.55f;
            if(Physics.Linecast(eye.transform.position,from,out var wall,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&wall.transform!=transform)continue;
            if(Physics.Raycast(from,V.down,out var floor,12,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)&&floor.normal.y>.6f&&floor.transform!=transform&&floor.transform!=tenant&&floor.transform!=bicycle){
                pt=floor.point;normal=floor.normal;break;
            }
        }
        item.point=pt+normal*.002f;item.normal=normal;item.yaw=yaw+17;
        SetParcel(id,Where.Pavement);RefreshCargo();
        if(!crossing)HandleItem(Manipulation.Drop,id);
    }
    void DepartCargo(){
        if(cargo==null)return;
        if(Held>=0)LayDown(true);
        CancelHandling();
    }
    bool TakeOrJoin(int pick){
        if(pick<0||pick>BasketTarget)return false;
        int id=Held;
        if(pick!=BasketTarget){
            var p=cargo.parts[pick];
            if(p.place!=Where.Basket&&(p.place!=Where.Pavement||p.world!=World))return false;
            if(id<0){
                bool fromBike=p.place==Where.Basket;
                SetParcel(pick,Where.Hand);HandleItem(fromBike?Manipulation.Unstow:Manipulation.Lift,pick);
            }else{
                if(id==pick||cargo.Complete)return false;
                SetParcel(Receiver,Where.Hand);SetParcel(Magazine,Where.InWell);
                HandleItem(Manipulation.Join,id);
            }
        }else{
            if(id<0)return false;
            SetParcel(id,Where.Basket);HandleItem(Manipulation.Stow,id);
        }
        RefreshCargo();return true;
    }
    void DisposeCargo(){
        foreach(var a in parcels)if(a)Destroy(a.gameObject);
        if(droppedMetal)Destroy(droppedMetal);
        scars?.Dispose();scars=null;
        sidearm?.Release();DisposeInk();ReleaseMechanics();
    }
}
