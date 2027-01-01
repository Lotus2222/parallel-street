using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    // -streetProof <folder> -streetStory. No starting items or quest flags.
    IEnumerator CoreStoryProof(string path){
        PrepareHands();PrepareCargo();veilTest=true;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-storyFilm")>=0){
            yield return StoryFilm(path);yield break;
        }
        int errors=0,coughs=0,voices=0;
        void Check(bool ok,string note){
            if(!ok)errors++;
            Debug.Log("STORY "+(ok?"PASS ":"FAIL ")+note);
        }
        sound.onCue=(cue,p,v,pan)=>{voices++;if(cue==SummerSound.Cry.Cough)coughs++;};
        double now=30;
        const float dt=1f/60;
        void Go(int id){DirectTravel(id);ClearPassage();Physics.SyncTransforms();}
        void Step(int n,bool use=false){
            for(int i=0;i<n;i++){
                now+=dt;
                TickCoreStory(dt);
                WristKeys(now,0,false);
                HandleCargoKeys(dt,use&&i==0,false,false,false);
                StepStance(false,dt);eye.transform.localPosition=V.up*(height-stanceDrop);
                TickVeil(dt);WristFrame(now,dt);
                if(LocalMerchant)LocalMerchant.Step(dt);
            }
        }
        void View(V at,V target,float field=54){
            at.y=-.072f*at.z+.022f;
            Place(at,0,0);eye.fieldOfView=field;
            eye.transform.rotation=Q.LookRotation(target-eye.transform.position);
            yaw=eye.transform.localEulerAngles.y;pitch=DeltaAngle(0,eye.transform.localEulerAngles.x);
            Physics.SyncTransforms();Step(16);
        }
        void Basket()=>View(BasketCenter+V.left*.94f,BasketCenter);
        void PickCore(){
            var p=ParcelCenter(CoreSlot);
            View(p-V.forward*.91f,p);
            Step(54,true);
        }
        const int dust=StreetIndex.Bastion;
        Go(dust);
        V near=new V(-2.31f,0,3.93f),far=new V(-.94f,0,2.77f);
        View(far,dustTrader.SocketPoint+V.up*.36f);
        yield return null;
        Snap(path,"01_Sand",1600);
        View(near,dustTrader.SocketPoint);Step(36,true);
        Check(maskPiece.place==Where.Absent&&corePiece.place==Where.Absent&&
            !dustTrader.Ask()&&repairAge<0&&AtSocket(),"empty socket, no starting reward");
        Check(relay.mesh&&relay.mesh.vertexCount>5000&&relay.finish.mainTexture&&
            relay.finish.GetTexture("_Metal")&&relay.finish.GetTexture("_BumpMap"),"textured dynamo");
        Go(6);
        V balcony=new V(.66f,0,46.66f);
        View(balcony,balcony-V.forward*4+V.up);
        Go(3);
        for(int i=0;i<1900;i++){TickCoreStory(.1f);TickVeil(.1f);}
        Check(!steamSeen&&!steamDead&&quiet==0&&voices==0&&sound.Echoes==0&&!tenant,"190 s, unseen, no haunt");
        Go(6);View(balcony,brassTrader.Face-V.up*.43f,50);
        Step(67);yield return null;Snap(path,"02_Pride",1600);
        Check(steamSeen&&brassTrader.Sentence>=0,"actual sight and greeting");
        var rail=brassTrader.transform.position;
        View(new V(.1f,0,40),brassTrader.Face-V.up*.49f,41);Step(237);
        Check(V.Distance(brassTrader.transform.position,rail)>.5f,"patrol leaves the railing");
        yield return null;Snap(path,"03_Patrol",1600);
        Go(3);TickCoreStory(29.9f);TickVeil(.1f);Go(6);
        Check(steamAway==0&&!steamDead&&voices==0,"return resets 29.9 s");
        Go(4);TickCoreStory(18);Go(dust);TickCoreStory(12);TickVeil(.1f);
        Check(!steamDead&&quiet==0&&corePiece.place==Where.Absent&&voices==0,"exactly 30 s still safe");
        TickCoreStory(.01f);
        Check(steamDead&&coughs==1&&voices==1&&quiet==60&&omen==1&&!tenant&&
            corePiece.place==Where.Pavement&&corePiece.world==6,"one cough at death, core remains in steam");
        Go(6);View(new V(-.06f,0,48.37f),rail+V.up*.08f,52);
        yield return null;
        Snap(path,"04_Wreck",1600);
        Check(!brassTrader.Ask()&&relay.item.gameObject.activeInHierarchy,"dismembered and silent");
        PickCore();Check(CarryingCore&&TossKey(true,false,false,0),"lift core");
        View(new V(-.12f,0,48.4f),rail+V.up*.59f);Snap(path,"05_Core",1600);
        Go(dust);Step(16);
        Check(corePiece.place==Where.Pavement&&corePiece.world==6&&!Owned(CoreSlot),"hand cannot cross");
        Go(6);PickCore();
        Check(CarryingCore,"recover at departure");
        AssignItem(CoreSlot,Where.Pack);Go(3);
        Check(corePiece.place==Where.Pavement&&corePiece.world==6,"pack cannot cross");
        Go(6);PickCore();AssignItem(CoreSlot,Where.Left);Go(3);
        Check(corePiece.place==Where.Pavement&&corePiece.world==6,"left hand cannot cross");
        Go(6);PickCore();Basket();Step(65,true);
        Check(CoreInBasket&&relay.item.parent==bicycle,"stow relay");
        Go(StreetIndex.Paris);Basket();
        Check(CoreInBasket&&!Owned(CoreSlot)&&relay.finish.GetVector("_StreetClimate").x==1,"basket in monochrome");
        Go(dust);Basket();Snap(path,"06_Basket",1600);
        View(near,dustTrader.SocketPoint);Step(40,true);
        Check(CoreInBasket&&repairAge<0,"no remote installation from basket");
        Basket();Step(59,true);Check(CarryingCore,"manual retrieval at cafe");
        View(near,dustTrader.SocketPoint,45);
        yield return null;Snap(path,"07_Socket",1600);
        Step(92,true);
        Check(corePiece.place==Where.Installed&&!CoreHeld&&relay.item.parent==dustTrader.Port&&
            relay.item.gameObject.activeSelf&&maskPiece.place==Where.Absent,"seated, no early gift");
        yield return null;Snap(path,"08_Seated",1600);
        float saved=repairAge;
        Go(4);Step(100);Go(dust);
        Check(repairAge==saved&&maskPiece.place==Where.Absent,"repair survives leaving");
        View(far,dustTrader.transform.position+V.up*.81f,39);Step(129);
        yield return null;Snap(path,"09_Reboot",1600);
        Check(0<repairAge&&repairAge<SeatTime+BootTime&&maskPiece.place==Where.Absent,"powered partway");
        Step(165);yield return null;Snap(path,"10_Rise",1600);
        Step(148);
        yield return null;Snap(path,"11_Gift",1600);
        Check(maskPiece.place==Where.Pack&&dustTrader.Sentence==4&&relay.item.gameObject.activeInHierarchy,"mask handover and drawing");
        Check(TossKey(true,false,false,0)==false&&AssignItem(FilterSlot,Where.Hand),"equip real award");
        Basket();Step(60,true);
        Go(StreetIndex.Spore);Step(30);Go(6);Go(dust);Step(90);
        Check(MaskInBasket&&!Owned(FilterSlot)&&corePiece.place==Where.Installed&&
            !brassTrader.Ask()&&coughs==1,"no duplicate, no forced retrieval or second cough");
        Check(quiet>60&&quiet<120&&!tenant,"only warnings during following minute");
        for(int n=0;n<1300&&quiet<120;n++)TickVeil(.05f);
        Check(quiet>=120&&chapter==Beat.Wait&&voices==2&&coughs==1,"normal director follows the prelude");
        SetPassage(6,1,711);ClearPassage();PlaceWatcher(4.3f);
        Check(puppet.mesh.name=="EARTH-1 Bellows"&&puppet.surface.sharedMesh.vertexCount>100000,"updated anchor mesh");
        eye.transform.LookAt(puppet.Face-V.up*.61f);eye.fieldOfView=40;
        yield return null;Snap(path,"12_Bellows",1600);
        Debug.Log("STORY CHECK errors="+errors);
        Application.Quit(errors==0?0:2);
    }
}
