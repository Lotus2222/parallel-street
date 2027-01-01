using UnityEngine;
using System.Collections;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Walk {
    // The live game awards the mask after the repair. These isolated hand
    // and wardrobe tests use the same ground pickup without playing the quest.
    void PrepareMaskFixture(){
        if(!proof)return;
        SpawnLoose(FilterSlot,StreetIndex.Bastion,new V(1.21f,-.072f*2.58f+.006f,2.58f));
    }
    // Only placement and view are scripted. All ownership changes, timing,
    // range and sight checks go through the ordinary interaction path.
    IEnumerator MaskProof(string path){
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;
        PrepareMaskFixture();
        int failed=0;
        void Check(bool value,string note){
            if(!value)failed++;
            Debug.Log("MASK "+(value?"PASS ":"FAIL ")+note);
        }
        Check(respirator!=null&&respirator.finish.shader.isSupported,"mesh and two-pass shader");
        if(respirator==null){Application.Quit(2);yield break;}
        Check(respirator.mesh.uv.Length==respirator.mesh.vertexCount&&respirator.finish.mainTexture,"magnetic shell texture");
        double now=30;const float dt=1f/60;
        void Step(int n,bool use=false,bool put=false,bool toss=false){
            for(int i=0;i<n;i++){
                now+=dt;WristKeys(now,0,false);BreatheSpores(dt);
                HandleCargoKeys(dt,use&&i==0,put&&i==0,false,false,toss&&i==0);
                StepStance(false,dt);eye.transform.localPosition=V.up*(height-stanceDrop);
                WristFrame(now,dt);
            }
        }
        void Observe(V p,V target){
            p.y=-.072f*p.z+.024f;Place(p,0,0);
            eye.transform.rotation=Q.LookRotation(target-eye.transform.position);
            yaw=eye.transform.localEulerAngles.y;pitch=Mathf.DeltaAngle(0,eye.transform.localEulerAngles.x);
            Physics.SyncTransforms();Step(20);
        }
        DirectTravel(StreetIndex.Spore);ClearPassage();Step(25);
        OpenInventory();ToggleWear();Check(!MaskWorn&&chosen<0,"no distant items");CloseSettings(false);
        DirectTravel(StreetIndex.Bastion);ClearPassage();
        V home=respirator.item.position;
        Observe(start,home);Step(40,use:true);
        Check(!CarryingMask&&!MaskWorn,"out of range");
        Observe(home-V.forward*.81f,home);Snap(path,"01_Find",1600);
        Step(42,use:true);
        Check(CarryingMask&&!MaskWorn,"lift from Bastion");
        Observe(BasketCenter+V.left*.94f,BasketCenter);
        Snap(path,"02_Right",1600);yield return null;
        OpenInventory();ToggleWear();Check(MaskWorn,"magnetic fit outside forest");
        OpenInventory();SelectCell(RightCell);CloseSettings(false);Step(32);
        Check(CarryingMask&&!MaskWorn,"remove to hand");
        Step(50,use:true);
        Check(MaskInBasket&&respirator.item.parent==bicycle,"stow at bicycle");
        Snap(path,"03_Basket",1600);
        DirectTravel(StreetIndex.Spore);ClearPassage();Step(30);
        Check(MaskInBasket&&!Owned(FilterSlot)&&!MaskWorn,"same item stays in basket across worlds");
        Snap(path,"04_Arrival",1600);yield return null;
        Observe(BasketCenter+V.left*.94f,BasketCenter);Step(40,use:true);
        Check(CarryingMask&&!MaskWorn,"retrieve");
        OpenInventory();SelectCell(LeftCell);CloseSettings(false);Step(30);
        Check(LeftItem==FilterSlot&&offAmount==1,"left slot");
        Observe(new V(0,0,51.42f),new V(0,-3.7f,66));
        Step(240);Snap(path,"05_Left",1600);
        OpenInventory();Snap(path,"06_Equip",1600);ToggleWear();Step(2);
        Check(MaskWorn&&!respirator.item.gameObject.activeSelf&&VeilAmount>.95f,"fit from inventory");
        Step(202);Check(VeilAmount>.4f&&VeilAmount<.6f,"partial clearance");
        Snap(path,"07_Filter",1600);yield return null;
        Step(232);Check(VeilAmount<.001f,"fully filtered");
        Snap(path,"08_Clear",1600);yield return null;
        OpenInventory();ToggleWear();Step(3);
        Check(!MaskWorn&&maskPiece.place==Where.Pack&&VeilAmount<.2f,"remove");
        Step(287);Check(VeilAmount>.999f,"return to unfiltered state");
        Snap(path,"09_Unfiltered",1600);
        Observe(BasketCenter+V.left*.94f,BasketCenter);
        OpenInventory();SelectCell(RightCell);CloseSettings(false);Step(32);Step(50,use:true);
        Check(MaskInBasket,"return to basket");
        Step(38,use:true);OpenInventory();ToggleWear();Step(25);Check(MaskWorn,"wear from hand");
        DirectTravel(StreetIndex.Bastion);ClearPassage();Step(28);
        Check(!MaskWorn&&!MaskInBasket&&maskPiece.place==Where.Pavement&&maskPiece.world==StreetIndex.Spore,
              "leaving drops fitted mask on departure street");
        DirectTravel(StreetIndex.Spore);ClearPassage();
        Observe(respirator.item.position-V.forward*.86f,respirator.item.position);
        Step(45,use:true);
        Check(CarryingMask,"recover at departure");
        Observe(BasketCenter+V.left*.94f,BasketCenter);Step(50,use:true);
        DirectTravel(StreetIndex.Paris);ClearPassage();Observe(BasketCenter+V.left*.94f,BasketCenter);
        Step(45,use:true);Snap(path,"10_Monochrome",1440);
        Check(CarryingMask&&respirator.finish.GetVector("_GripClimate").x>.99f,"film in grip");
        Observe(new V(0,0,3),new V(0,.07f,4));Step(58,put:true);
        Check(maskPiece.place==Where.Pavement&&MaskUnderSight(),"X place and recover");
        Step(45,use:true);Check(CarryingMask,"recovered");
        Observe(new V(0,0,3),new V(0,1,10));
        Check(TossKey(true,false,false,0)&&!TossKey(true,true,false,0)&&!TossKey(true,false,true,0),"Q gate respects watch and travel");
        Step(18,toss:TossKey(true,false,false,0));
        Check(maskPiece.place==Where.Flight&&!CarryingMask,"Q releases mask");Snap(path,"11_Toss",1440);
        Step(155);
        Check(maskPiece.place==Where.Pavement&&maskPiece.point.z>5,"mask lands ahead");
        Observe(respirator.item.position-V.forward*.88f,respirator.item.position);Step(40,use:true);
        Check(CarryingMask,"recover tossed mask");
        DirectTravel(StreetIndex.Spore);ClearPassage();Step(22);
        Check(!MaskWorn&&maskPiece.world==StreetIndex.Paris&&!MaskUnderSight(),"unpacked item stays behind");
        Debug.Log($"MASK CHECK errors={failed} vertices={respirator.mesh.vertexCount}");
        Application.Quit(failed==0?0:2);
    }
}
