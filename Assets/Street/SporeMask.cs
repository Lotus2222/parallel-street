using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    Respirator respirator;
    LooseModel relay;
    Parcel maskPiece,corePiece;
    int offDisplay=-1,maskArrival;
    float offAmount,maskAmount,hintTimer;
    string maskHint;
    public bool MaskWorn=>maskPiece?.place==Where.Worn;
    bool CarryingMask=>maskPiece?.place==Where.Hand;
    bool CarryingCore=>corePiece?.place==Where.Hand;
    bool CoreHeld=>CarryingCore||corePiece?.place==Where.Left;
    bool InForest=>World==StreetIndex.Spore;
    bool MaskInBasket=>maskPiece?.place==Where.Basket;
    bool CoreInBasket=>corePiece?.place==Where.Basket;
    bool HasOtherLoad=>cargo.parts[0].place==Where.Basket||cargo.parts[1].place==Where.Basket;
    int RightLoose=>CarryingMask?FilterSlot:CarryingCore?CoreSlot:EmptyHand;
    bool HasThrowable=>Held>=0||RightLoose>=0||LeftItem>=FilterSlot;
    LooseModel Loose(int id)=>id==FilterSlot?respirator:relay;
    void PrepareMask(){
        respirator=new Respirator();
        relay=new LooseModel("Clockwork/Relay","Clockwork • relay",1);
        relay.finish.SetFloat("_Filament",.84f);
        parcels[FilterSlot]=respirator.item;parcels[CoreSlot]=relay.item;
        maskPiece=new Parcel{place=Where.Absent};
        corePiece=new Parcel{place=Where.Absent};
    }
    void SetLooseLight(int world){
        if(respirator==null)return;
        var climate=new Vector4(world==StreetIndex.Paris?1:0,world==StreetIndex.Expressionism?1:0,
            world==4||world==StreetIndex.Gorge||world==StreetIndex.Moor||world==StreetIndex.Sunshower?1:0,1);
        respirator.finish.SetVector("_StreetClimate",climate);
        relay.finish.SetVector("_StreetClimate",climate);
    }
    void SpawnLoose(int id,int world,V point){
        var piece=Entry(id);
        if(piece.place!=Where.Absent)return;
        piece.home=piece.world=world;
        piece.point=point;piece.normal=new V(0,1,.072f).normalized;
        piece.yaw=id==FilterSlot?17:-22;
        piece.place=Where.Pavement;
        RestLoose();
    }
    void SpawnCore(int world,V point)=>SpawnLoose(CoreSlot,world,point);
    void ConsumeCore(){
        if(!CoreHeld)return;
        MoveEntry(CoreSlot,Where.Installed);
        maskHint=null;
    }
    // The reward is the only automatic handover. Travel never calls this.
    void GrantMask(V point){
        if(maskPiece.place!=Where.Absent)return;
        int cell=FreePackCell();
        if(cell<0){SpawnLoose(FilterSlot,World,point);return;}
        maskPiece.home=World;
        MoveEntry(FilterSlot,Where.Pack,cell);
    }

    static Q LooseRotation(Parcel p)=>Q.FromToRotation(V.up,p.normal)*Q.Euler(-90,180+p.yaw,0);
    void RestLoose(){
        if(respirator==null)return;
        for(int id=FilterSlot;id<ItemCount;id++){
            var piece=Entry(id);var prop=Loose(id);var tr=prop.item;
            if(piece.place==Where.Flight||piece.place==Where.Installed)continue;
            bool bike=piece.place==Where.Basket;
            if(!bike&&piece.place!=Where.Pavement){tr.gameObject.SetActive(false);continue;}
            tr.SetParent(bike?bicycle:Street(piece.world).transform,false);
            tr.localScale=V.one*prop.scale;
            var box=prop.mesh.bounds;
            float clearance=id==FilterSlot?.0453f:prop.scale*(box.extents.z-box.center.z);
            if(bike){
                // Gun and magazine share the bottom. Reserve opposite halves
                // of the upper tray when mask and relay travel together.
                float side=MaskInBasket&&CoreInBasket?(id==FilterSlot?-.076f:.094f):0;
                tr.localPosition=new V(.641f,(HasOtherLoad?.806f:.766f)+clearance,side);
                tr.localRotation=Q.Euler(-90,90,0);
            }else{
                tr.SetPositionAndRotation(piece.point+piece.normal*clearance,LooseRotation(piece));
            }
            tr.gameObject.SetActive(true);
        }
    }
    void DepartMask(){
        if(respirator==null)return;
        // Left hand and pack have already been emptied by DepartPack.
        // An equipped mask is left where it was worn, including in the forest.
        for(int id=FilterSlot;id<ItemCount;id++){
            var piece=Entry(id);
            if(piece.place!=Where.Hand&&piece.place!=Where.Worn)continue;
            GroundNearFeet(piece,true,piece.place==Where.Worn?.27f:0);
            MoveEntry(id,Where.Pavement);
        }
        offDisplay=-1;offAmount=maskAmount=0;maskHint=null;maskArrival=0;
    }
    int LookForLoose(){
        if(respirator==null||Held>=0||RightLoose>=0)return EmptyHand;
        V camera=eye.transform.position;
        float Focus(V p)=>V.Dot((p-camera).normalized,eye.transform.forward);
        int best=EmptyHand;
        float score=-1;
        for(int id=FilterSlot;id<ItemCount;id++){
            if(!CanRetrieve(id))continue;
            bool basket=Entry(id).place==Where.Basket;
            V p=ParcelCenter(id);
            if(basket?!BasketVisible():!CargoVisible(p))continue;
            float f=Focus(p);
            if(f>score){best=id;score=f;}
        }
        if(best<0)return best;
        int gun=LookForParcel();
        return gun>=0&&gun<FilterSlot&&Focus(ParcelCenter(gun))>score?EmptyHand:best;
    }
    bool MaskUnderSight()=>LookForLoose()==FilterSlot;
    bool LooseItemKeys(bool use,bool put,bool toss=false){
        if(respirator==null||Held!=EmptyHand)return false;
        int right=RightLoose,left=LeftItem;
        int id=right>=0?right:left;
        if(id>=FilterSlot&&toss){HandleItem(Manipulation.Toss,id,id==left);return true;}
        if(id>=0&&put){PlaceLoose(id,false);return true;}
        if(right>=0){
            if(use&&BikeAccess)PlaceLoose(right,true);
            else if(use)AddressMerchant();
            return true;
        }
        if(!use)return false;
        int pick=LookForLoose();
        if(pick>=0){
            bool bike=Entry(pick).place==Where.Basket;
            MoveEntry(pick,Where.Hand);BendForPickup(bike);
            HandleItem(bike?Manipulation.Unstow:Manipulation.Lift,pick);
            return true;
        }
        if(left>=0&&BikeAccess&&LookForParcel()<0){
            PlaceLoose(left,true);return true;
        }
        return false;
    }
    void PlaceLoose(int id,bool bike){
        bool left=Entry(id).place==Where.Left;
        if(!bike)GroundNearFeet(Entry(id),false);
        MoveEntry(id,bike?Where.Basket:Where.Pavement);
        if(id>=FilterSlot)HandleItem(bike?Manipulation.Stow:Manipulation.Drop,id,left);
        else ClickAt(bike?Clack.Wire:Clack.Glove,bike?BasketCenter:Entry(id).point,.31f);
    }
    void AdvanceMask(float dt){
        if(respirator==null)return;
        maskHint=null;
        if(maskArrival!=World){maskArrival=World;hintTimer=7;}
        int left=LeftItem;
        bool show=!StowForWatch&&(action==Manipulation.None||handlingId==left)&&aimWeight<.03f&&fireTime>.24f;
        if(left!=offDisplay&&(left>=0||offAmount<=0||offDisplay==Held||offDisplay==RightLoose)){
            offAmount=0;offDisplay=left;
        }
        offAmount=MoveTowards(offAmount,show&&left>=0?1:0,dt*6.8f);
        maskAmount=MoveTowards(maskAmount,RightLoose>=0&&!StowForWatch?1:0,dt*6.8f);
        if(StowForWatch)return;
        hintTimer=Max(0,hintTimer-dt);
        if(action!=Manipulation.None||Held>=0)return;
        int pick=LookForLoose();
        if(pick>=0){
            maskHint=(Entry(pick).place==Where.Basket?"E   取出":"E   拾取")+EntryName(pick);
            return;
        }
        if((RightLoose>=0||left>=FilterSlot)&&BikeAccess){
            maskHint="E   放进车篮";return;
        }
        if(StoryReminder())return;
        if(hintTimer<=0||MaskWorn)return;
        if(InForest&&Owned(FilterSlot))maskHint="B   装备磁吸面罩";
        else if(MaskInBasket&&InForest)maskHint="磁吸面罩在车篮里";
        else if(maskPiece.place==Where.Pack)maskHint="B   磁吸面罩";
        else if(InForest&&maskPiece.place==Where.Pavement&&maskPiece.world!=World)
            maskHint="磁吸面罩留在 "+EarthCode(maskPiece.world);
    }
    void DrawMaskHint(){
        float width=Clamp(maskHint.Length*17+46,165,582);
        var r=new Rect(540-width/2,35,width,40);
        Glass(r,9,Tint(ink,.78f));
        Label(r,maskHint,17,ivory,TextAnchor.MiddleCenter);
    }
}
