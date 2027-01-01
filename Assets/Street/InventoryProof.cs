using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Walk {
    // Run legacy inventory and transport scenarios through the drag gesture.
    void SelectCell(int cell){
        if(chosen<0)return;
        var from=CellBox(CellOf(chosen)).center;
        var to=CellBox(cell).center;
        InventoryPointer(from,true,true,false);
        InventoryPointer(to,false,true,false);
        InventoryPointer(to,false,false,true);
    }
    void ToggleWear(){
        if(chosen!=FilterSlot)return;
        int cell=FaceCell;
        if(MaskWorn){cell=0;while(cell<BagSize&&AtCell(cell)>=0)cell++;}
        SelectCell(cell);CloseSettings(false);
    }
    IEnumerator InventoryProof(string path){
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;
        PrepareMaskFixture();
        int failed=0;double now=30;const float dt=1f/60;
        void Check(bool value,string label){
            if(!value)failed++;
            Debug.Log("INVENTORY "+(value?"PASS ":"FAIL ")+label);
        }
        void Step(int n,bool use=false){
            for(int i=0;i<n;i++){
                now+=dt;WristKeys(now,0,false);BreatheSpores(dt);
                HandleCargoKeys(dt,use&&i==0,false,false,false);
                StepStance(false,dt);eye.transform.localPosition=V.up*(height-stanceDrop);
                WristFrame(now,dt);
            }
        }
        void Observe(V target){
            var pos=target-V.forward*.86f;
            pos.y=-.072f*pos.z+.024f;Place(pos,0,0);
            eye.transform.rotation=Q.LookRotation(target-eye.transform.position);
            yaw=eye.transform.localEulerAngles.y;pitch=Mathf.DeltaAngle(0,eye.transform.localEulerAngles.x);
            Physics.SyncTransforms();Step(23);
        }
        bool movie=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetGripFilm")>=0;
        int frame=0;
        if(movie)Time.captureFramerate=30;
        IEnumerator Film(int count,bool use=false){
            if(!movie){if(!inventoryOpen)Step(2*count,use);yield break;}
            for(int i=0;i<count;i++){
                if(!inventoryOpen)Step(2,use&&i==0);
                Snap(path,"Grip"+(frame++).ToString("D4"),1440);yield return null;
            }
        }
        OpenInventory();
        Check(inventoryOpen&&settingsOpen&&IconFor(0)&&IconFor(1)&&IconFor(2)&&IconFor(3),"four slot icons");
        Check(chosen<0&&!AssignItem(FilterSlot,Where.Hand),"empty + no remote pickup");
        Snap(path,"Empty",1440);CloseSettings(false);
        Check(!settingsOpen&&!inventoryOpen&&!IconFor(0),"release");yield return null;
        DirectTravel(StreetIndex.Bastion);ClearPassage();Observe(respirator.item.position);
        yield return Film(11);yield return Film(32,true);
        Check(CarryingMask&&!inventoryOpen,"lift");
        Observe(BasketCenter);OpenInventory();yield return Film(22);
        SelectCell(3);Check(AtCell(3)==FilterSlot,"move to pack");yield return Film(16);
        SelectCell(LeftCell);Check(LeftItem==FilterSlot,"choose left");
        Snap(path,"Equipment",1600);yield return Film(23);CloseSettings(false);
        yield return Film(38);Snap(path,"Left",1600);
        Step(1,true);yield return Film(29);
        Check(MaskInBasket,"left hand stow");yield return null;
        OpenInventory();Check(chosen<0&&CellOf(FilterSlot)<0,"no basket in inventory");CloseSettings(false);
        DirectTravel(StreetIndex.Spore);ClearPassage();Step(27);
        Check(MaskInBasket&&CellOf(FilterSlot)<0,"manual retrieval required");
        Observe(BasketCenter);Step(40,true);
        Check(CarryingMask,"recover mask from bicycle");
        Place(new V(0,-3.68f,51.42f),0,6);Step(22);
        OpenInventory();Snap(path,"Delivered",1600);yield return Film(37);ToggleWear();
        Check(MaskWorn&&!inventoryOpen,"equip by drag");
        Place(new V(0,-3.68f,51.42f),0,6);yield return Film(223);
        OpenInventory();Snap(path,"Seal",1600);Check(VeilAmount<.001f,"filtered");
        ToggleWear();Step(40);
        Check(maskPiece.place==Where.Pack&&!MaskWorn,"remove");
        OpenInventory();Check(!AssignItem(FilterSlot,Where.Basket),"no distant stow");CloseSettings(false);
        OpenInventory();ToggleWear();Check(MaskWorn&&!BikeAccess,"wear delivered mask at slope");
        OpenInventory();ToggleWear();Observe(BasketCenter);OpenInventory();SelectCell(RightCell);CloseSettings(false);Step(40);
        Step(33,true);Check(MaskInBasket,"restow");yield return null;
        DirectTravel(cargo.parts[0].world);ClearPassage();Observe(ParcelCenter(0));Step(65,true);
        Check(Held==Receiver,"take receiver");
        Observe(BasketCenter);Step(77,true);
        Check(Held==EmptyHand&&MaskInBasket&&Entry(Receiver).place==Where.Basket,"two parcels");
        DirectTravel(cargo.parts[1].world);ClearPassage();Observe(ParcelCenter(1));Step(75,true);
        Check(Held==Magazine,"take magazine");
        Observe(BasketCenter);OpenInventory();AssignItem(Magazine,Where.Left);CloseSettings(false);
        Check(TakeOrJoin(Receiver),"retrieve receiver");Step(64);
        OpenInventory();AssignItem(Receiver,Where.Pack);CloseSettings(false);Step(42,true);
        OpenInventory();AssignItem(FilterSlot,Where.Pack,0);AssignItem(Receiver,Where.Hand);
        Snap(path,"Full",1600);Snap(path,"Small",960);
        CloseSettings(false);Step(42);Snap(path,"Both",1600);
        Check(LeftItem==Magazine&&Held==Receiver,"magazine in left with gun in right");
        OpenInventory();AssignItem(Receiver,Where.Left);
        Check(LeftItem==Receiver&&Entry(Magazine).place==Where.Pack,"safe swap");
        AssignItem(FilterSlot,Where.Hand);CloseSettings(false);Step(60);Snap(path,"Swap",1600);
        OpenInventory();AssignItem(Magazine,Where.Hand);CloseSettings(false);Step(24);Step(77,true);
        OpenInventory();AssignItem(Receiver,Where.Hand);CloseSettings(false);Step(24);Step(185,true);
        Check(ArmReady&&CellOf(Magazine)==-1&&cargo.rounds==Capacity,"assembly and no duplicate");
        OpenInventory();AssignItem(FilterSlot,Where.Left);Snap(path,"Joined",1600);
        CloseSettings(false);Step(28);Snap(path,"Armed",1600);
        OpenInventory();AssignItem(Receiver,Where.Left);CloseSettings(false);Step(25);Snap(path,"CompleteLeft",1600);
        DirectTravel(StreetIndex.Spore);ClearPassage();Step(30);
        Check(LeftItem<0&&Held<0&&Entry(Receiver).place==Where.Pavement&&maskPiece.place==Where.Pavement,"only basket crosses");
        Debug.Log("INVENTORY CHECK errors="+failed);
        Application.Quit(failed==0?0:2);
    }
}
