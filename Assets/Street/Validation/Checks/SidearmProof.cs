using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    static void SaveAudition(string path,string title,float[] mix,short channels=1){
        const int hz=44100;
        float peak=0;
        foreach(float s in mix)peak=Max(peak,Abs(s));
        Debug.Log($"PISTOL AUDIO {title} peak={peak:F3}");
        using(var w=new System.IO.BinaryWriter(System.IO.File.Create(System.IO.Path.Combine(path,title+".wav")))){
            w.Write(0x46464952);w.Write(36+mix.Length*2);w.Write(0x45564157);
            w.Write(0x20746d66);w.Write(16);w.Write((short)1);w.Write(channels);
            w.Write(hz);w.Write(hz*2*channels);w.Write((short)(2*channels));w.Write((short)16);
            w.Write(0x61746164);w.Write(mix.Length*2);
            foreach(float v in mix)w.Write((short)(v*.88f/Max(.84f,peak)*32767));
        }
    }
    // Offline audition uses the exact original clips and animation beats.
    void Audition(string path){
        const int hz=44100;
        float[] mix=new float[hz*5/2];
        void At(Clack cue,float time,float gain){
            var clip=mechanics[(int)cue];var samples=new float[clip.samples];
            clip.GetData(samples,0);
            int offset=RoundToInt(hz*time);
            for(int i=0;i<samples.Length&&i+offset<mix.Length;i++)mix[i+offset]+=samples[i]*gain;
        }
        void Save(string title){
            SaveAudition(path,title,mix);
            System.Array.Clear(mix,0,mix.Length);
        }
        At(Clack.Glove,0,.4f);
        foreach(var beat in loadBeats)At(beat.cue,beat.time*AssemblyBeat.Seconds,beat.level);
        Save("Latch");
        foreach(var room in new[]{Clack.Street,Clack.Inside,Clack.Tunnel}){
            At(Clack.Fire,.083f,.91f);At(room,.099f,.32f);At(room,.099f+(room==Clack.Tunnel?.038f:.013f),.218f);
            At(Clack.Forward,.115f,.31f);At(Clack.Brass,.477f,.127f);Save("Echo"+room);
        }
        At(Clack.Fire,.08f,.91f);At(Clack.Street,.096f,.32f);At(Clack.Lock,.105f,.405f);
        At(Clack.Brass,.517f,.127f);At(Clack.Dry,.969f,.73f);Save("Dry");
    }
    IEnumerator SidearmProof(string path){
        int errors=0;
        void Check(bool ok,string label){
            Debug.Log("PISTOL "+(ok?"PASS ":"FAIL ")+label);
            if(!ok)errors++;
        }
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;Physics.SyncTransforms();
        Check(cargo!=null&&bicycle&&wrist!=null,"load model and anchor");
        Check(cargo!=null&&Held<0&&!cargo.Complete&&cargo.rounds==Capacity&&cargo.stains.Count==0&&
              cargo.parts[0].world==3&&cargo.parts[1].world==4&&
              cargo.parts[0].place==Where.Pavement&&cargo.parts[1].place==Where.Pavement,"clean application launch");
        Check(reports[0]&&reports[4]&&reports[0]!=reports[4]&&reports[3].samples==59535,"five field reports");
        foreach(var beat in loadBeats)
            Check(mechanics[(int)beat.cue].samples==21168,"mechanical take "+beat.cue);
        Audition(path);
        bool motion=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetHandlingFrames")>=0;
        double now=30;const float dt=1f/60;
        void Frames(int n,bool aim=false){
            for(int j=0;j<n;j++){
                now+=dt;WristKeys(now,0,false);
                HandleCargoKeys(dt,false,false,false,aim);
                if(Stunned)TickVeil(dt);
                WristFrame(now,dt);
                if(action==Manipulation.Join || (aimWeight>0&&aimWeight<1) || fireTime<.187f)
                    wrist.Survey("motion"+action+manipulationTime.ToString("F3")+"/"+aimWeight.ToString("F2"));
            }
        }
        void Shot(string name){
            wrist.Survey(name);Snap(path,name,1152);Debug.Log($"PISTOL FRAME {name} status={Held} world={World} pose={action} t={manipulationTime:F2}");
        }
        void Look(V pt){
            eye.transform.rotation=Q.LookRotation(pt-eye.transform.position);
            yaw=eye.transform.localEulerAngles.y;pitch=DeltaAngle(0,eye.transform.localEulerAngles.x);
        }
        void Middle()=>HandleCargoKeys(dt,true,false,false,false);
        void Fire()=>HandleCargoKeys(dt,false,false,true,true);
        void Bike(float distance=.9f){
            V p=BasketCenter+V.left*distance;
            p.y=VeilGround(p.z);Place(p,90,42);Look(BasketCenter);Physics.SyncTransforms();
        }
        void Route(int id){DirectTravel(id);ClearPassage();Frames(27);}
        void LookAtItem(int id){
            V t=ParcelCenter(id);V from=t+V.back*1.07f+V.left*Sign(t.x)*.52f;
            from.y=VeilGround(from.z);Place(from,0,52);Look(t);Frames(11);
            Check(LookForParcel()==id,"can reach part "+id);
        }
        Route(3);
        V partPoint=ParcelCenter(Receiver);
        void FaceReceiver(float distance){
            V p=partPoint-V.forward*distance;p.y=VeilGround(p.z);
            Place(p,0,0);Look(partPoint);Physics.SyncTransforms();
        }
        FaceReceiver(5.2f);
        Check(PartVisible(Receiver)&&LookForParcel()<0,"visible five metres away, out of reach");
        Middle();
        Check(Held==EmptyHand&&action==Manipulation.None&&!TakeOrJoin(Receiver),"no distant pickup");
        FaceReceiver(1.62f);
        Check(PartVisible(Receiver)&&LookForParcel()<0,"just outside 1.60 m");
        FaceReceiver(1.58f);
        Check(LookForParcel()==Receiver,"just inside 1.60 m");
        V origin=eye.transform.position;
        var screen=eye.ViewportPointToRay(new V(.961f,.5f,0));
        eye.transform.rotation=Q.FromToRotation(screen.direction,(partPoint-origin).normalized)*eye.transform.rotation;
        Check(eye.WorldToViewportPoint(partPoint).x>.93f&&LookForParcel()==Receiver,"receiver at screen edge");
        Look(origin*2-partPoint);Check(LookForParcel()<0,"no pickup behind player");
        Look(partPoint);
        var obstruction=new GameObject("Occlusion test");
        obstruction.transform.position=V.Lerp(origin,partPoint,.5f);
        var block=obstruction.AddComponent<BoxCollider>();block.size=V.one*.66f;
        Physics.SyncTransforms();Check(LookForParcel()<0,"no interaction through wall");
        obstruction.SetActive(false);Destroy(obstruction);Physics.SyncTransforms();
        LookAtItem(Receiver);Shot("Find");
        eye.transform.rotation=Q.FromToRotation(eye.ViewportPointToRay(new V(.82f,.68f,0)).direction,
            (partPoint-eye.transform.position).normalized)*eye.transform.rotation;
        Middle();Check(Held==Receiver,"middle click away from centre within reach");Frames(15);Shot("Pick");Frames(18);Check(wrist.MarkVisible,"frame grants centre mark");
        Check(Held==Receiver&&!ArmReady,"unassembled");
        Fire();Check(cargo.rounds==Capacity&&fireTime>1,"cannot fire frame");
        Bike(1.47f);Middle();
        Check(BasketVisible()&&LookForParcel()<0&&Held==Receiver&&!TakeOrJoin(BasketTarget),"cannot stow past 1.45 m");
        Bike(1.43f);Check(LookForParcel()==BasketTarget,"basket just inside 1.45 m");
        Bike();Frames(32);Shot("Frame");Middle();Frames(31);Shot("InBasket");Check(!wrist.MarkVisible,"no mark with basket");
        Check(Held<0&&cargo.parts[0].place==Where.Basket,"stow");
        Bike(1.47f);Middle();
        Check(BasketVisible()&&LookForParcel()<0&&Held==EmptyHand&&!TakeOrJoin(Receiver),"cannot take from a distant basket");
        ToggleWrist();Frames(32);WristKeys(now,1,false);Check(preview==4,"empty hand can dial");
        ToggleWrist();Frames(32);
        Route(4);Bike();Frames(16);Shot("Carried");
        Check(parcels[0].gameObject.activeInHierarchy&&LookForParcel()==Receiver,"cross in basket");
        LookAtItem(Magazine);Shot("Loose");Middle();Frames(32);
        Check(Held==Magazine&&!cargo.Complete,"take magazine");
        Place(start,angle.y,angle.x);Frames(20);Shot("Magazine");Check(!wrist.MarkVisible,"no mark with loose magazine");
        WristKeys(now,0,true);Frames(4);Check(Held==Magazine,"pending press retains hand");
        ResetTravel();Frames(40);Check(Held==Magazine,"cancelled press retains hand");
        DirectTravel(4);Check(Held==Magazine,"same street retains hand");
        Bike(1.47f);Look(ParcelCenter(0));Middle();
        Check(Held==Magazine&&!cargo.Complete&&cargo.parts[0].place==Where.Basket,"cannot assemble from a distant basket");
        Bike();Look(ParcelCenter(0));Middle();
        Check(ArmReady&&action==Manipulation.Join,"assemble from basket");
        Place(start,angle.y,angle.x);
        Frames(RoundToInt(AssemblyBeat.HandOff/dt));
        int loadStart=emitter;
        int duration=RoundToInt(AssemblyBeat.Seconds/dt);
        for(int n=0;n<=duration+4;n++){
            if(n>0)Frames(1);
            if(motion&&n%2==0)Snap(path,"Load"+(n/2).ToString("D2"),768);
            switch(RoundToInt(n*103f/duration)){
                case 17:Shot("Offer");break;
                case 26:Shot("Align");break;
                case 32:Shot("Guided");break;
                case 40:Shot("Insert");break;
                case 46:Shot("Seat");break;
                case 57:Shot("Transfer");break;
                case 69:Shot("Hold");break;
                case 79:Shot("Rack");break;
                case 87:Shot("Release");break;
            }
        }
        Check(emitter-loadStart==loadBeats.Length,"each mechanical contact fired exactly once");
        Frames(16);
        Shot("Low");Frames(35,true);Shot("Aim");
        ToggleWrist();Frames(38);Fire();Shot("Watch");Check(!wrist.MarkVisible,"watch hides centre mark");Check(cargo.rounds==Capacity&&wristRaised,"watch blocks shooting");ToggleWrist();
        Frames(35);Fire();Frames(1,true);Shot("Ignition");Frames(1,true);Shot("Muzzle");Frames(4,true);Shot("Case");Frames(6,true);Shot("Haze");Frames(14);
        Check(cargo.rounds==Capacity-1,"one press one round");
        HandleCargoKeys(dt,false,true,false,false);Frames(35);
        Check(Held<0&&cargo.Complete&&cargo.parts[0].place==Where.Pavement,"set down assembled");
        Look(ParcelCenter(0));Shot("Drop");Middle();Frames(31);
        Check(ArmReady,"recover with X");
        Bike();Middle();Frames(30);
        Check(cargo.Complete&&Held<0,"transport as one unit");
        Route(18);Bike();Middle();Place(start,0,0);Frames(57);Shot("Monochrome");
        Check(ArmReady&&cargo.rounds==7,"retrieve in print street");
        Bike();Middle();Frames(31);yield return null;
        SetPassage(3,0,426);Bike();Middle();Frames(32);
        Check(ArmReady&&cargo.rounds==7,"retrieve in hunt street");
        V spot=new V(-.25f,VeilGround(-2),-2);
        Place(spot,0,0);quiet=Grace+2;nightAge=485;noticed=4;afterTravel=0;
        PlaceWatcher(5.34f);BeginRun();chase=Chase.Drive;
        for(int j=0;j<7;j++)TickVeil(dt);
        Look(puppet.Chest);Frames(18,true);yield return null;
        Shot("Rush");
        Check(ShotPath(new Ray(eye.transform.position,eye.transform.forward),out _),"skin trace");
        Check(!ShotPath(new Ray(eye.transform.position,V.up),out _),"off target");
        Fire();Frames(4,true);Shot("Hit");Check(Stunned&&strikes==1&&cargo.stains.Count>0,"stagger and ink");
        Frames(15,true);Look(puppet.Chest);yield return null;
        Fire();Frames(44,true);Look(puppet.Chest);Shot("Down");
        Check(Stunned&&collapse>.87f&&chapter!=Beat.Torn,"two-hit collapse");
        Frames(101,true);Shot("Rising");Frames(53,true);
        Check(!Stunned&&chapter==Beat.Rush,"recovery");
        Look(puppet.Chest);yield return null;Fire();Frames(17,true);Look(puppet.Chest);yield return null;
        Fire();Frames(20,true);Shot("Scatter");
        Check(ruptured,"sustained hits scatter");
        Frames(30,true);Look(puppet.Chest);Frames(20,true);Shot("LastLook");
        Check(Stunned&&tenant.gameObject.activeInHierarchy&&collapse>.9f,"remains in sight after sustained hits");
        Frames(110,true);Shot("Erode");
        Check(Stunned&&tenant.gameObject.activeInHierarchy&&puppet.LastPose.erode>.2f,"progressive darkening while watched");
        Frames(94);Look(spot+V.forward*5.28f+V.down*.35f);Shot("Pool");
        Check(returning&&chapter==Beat.Wait&&!tenant.gameObject.activeSelf,"back to observation");
        V savedEye=eye.transform.localEulerAngles;
        Look(eye.transform.position+new V(0,.04f,1));
        float sleep=timer;
        for(int k=0;k<740&&chapter!=Beat.Watch;k++){
            if(timer<.24f||chapter!=Beat.Wait){
                if(k%2==0){VeilRender();if(k%12==0)yield return null;}
            }
            TickVeil(.05f);
        }
        Debug.Log($"PISTOL RETURN waited={sleep:F2} phase={chapter} at={visitor.foot} site={visitor.place}");
        if(chapter==Beat.Watch){Look(puppet.Face);Frames(1);Shot("WatchAgain");}
        Check(chapter==Beat.Watch&&intent==Intent.Observe,"revived as watcher "+chapter+" "+intent);
        VeilWait(70);returning=false;
        eye.transform.localEulerAngles=savedEye;
        int traces=cargo.stains.Count;
        Check(traces>0&&cargo.rounds==3&&cargo.Complete&&cargo.Hand==Receiver,"current game retains state");
        Look(eye.transform.position+V.forward*5);
        for(int j=0;j<3;j++){Fire();Frames(17,true);}
        Shot("Locked");Check(wrist.SightCant<.001f,"lockback remains level");Fire();Frames(24);Shot("Empty");Frames(35);
        Check(cargo.rounds==0,"slide lock");
        var restarted=NewCargo();
        Check(restarted.Hand==EmptyHand&&restarted.rounds==Capacity&&!restarted.Complete&&
              restarted.parts[Receiver].world==3&&restarted.parts[Magazine].world==4&&
              restarted.parts[Receiver].place==Where.Pavement&&restarted.parts[Magazine].place==Where.Pavement&&
              restarted.stains.Count==0&&cargo.stains.Count==traces,"new game restores both parts, eight rounds and clean streets");
        V old=transform.position;
        passageProof=true;WristKeys(now,0,true);Frames(6);
        Snap(path,"Unlink",1152);
        Frames(6);Snap(path,"GripKey",1152);
        Check(wrist.ShowsItem&&Held==Receiver,"kept until contact");
        Frames(2);Snap(path,"Unbound",1152);
        Check(Held<0&&World==4&&cargo.parts[0].world==3&&V.Distance(cargo.parts[0].point,old)<.62f,"drop at actual departure");
        Check(departingView?.parcel!=null&&!wrist.ShowsItem,"one departing item");
        V landed=ParcelCenter(0);
        for(int j=0;j<9;j++){
            Frames(3);
            Snap(path,"Leave"+j,1152);
        }
        Check(V.Distance(landed,ParcelCenter(0))<.001f&&cargo.rounds==0,"outgoing render leaves item state unchanged");
        Frames(45);passageProof=false;
        Check(!parcels[0].gameObject.activeInHierarchy&&cargo.stains.Count==traces,"old street retains objects");
        Route(3);Look(ParcelCenter(0));Middle();Frames(29);
        Check(ArmReady&&cargo.rounds==0&&!TakeOrJoin(1),"no duplicated ammunition");
        Route(11);Check(Refuge(World)&&!tenant.gameObject.activeSelf,"refuge");
        Check(!ShotPath(new Ray(eye.transform.position,eye.transform.forward),out _),"safe shot immunity");
        // A second independent fixture exercises the reverse collection order.
        cargo=NewCargo();RefreshCargo();
        Route(4);LookAtItem(1);Middle();Frames(32);Bike();Middle();Frames(30);
        Check(Held<0&&cargo.parts[1].place==Where.Basket,"loose magazine rides alone");
        Route(3);LookAtItem(0);Middle();Frames(29);Bike();
        Look(bicycle.TransformPoint(new V(.73f,.93f,-.084f)));Middle();Frames(34);
        Check(Held<0&&cargo.parts[0].place==Where.Basket&&cargo.parts[1].place==Where.Basket,"both slots occupied");
        Shot("Pair");Look(ParcelCenter(0));Middle();Frames(31);
        Check(Held==Receiver,"pick exact basket slot");
        Look(ParcelCenter(1));Middle();Frames(duration+6);
        Check(ArmReady&&cargo.rounds==Capacity,"assemble in reverse order");
        Bike();Middle();Frames(31);
        for(int j=1;j<=Worlds;j++){
            DirectTravel(j);Physics.SyncTransforms();
            if(LookForParcel()!=0){
                Debug.Log($"CARGO BLOCK {j} actual {World} pos={eye.transform.position} basket={BasketVisible()} tr={parcels[0].gameObject.activeInHierarchy}");
                foreach(var h in Physics.Linecast(eye.transform.position,ParcelCenter(0))?
                    Physics.RaycastAll(eye.transform.position,(ParcelCenter(0)-eye.transform.position).normalized,V.Distance(eye.transform.position,ParcelCenter(0))):
                    System.Array.Empty<RaycastHit>())
                    Debug.Log($"CARGO BLOCK collider={h.collider} root={h.transform.root.name} parent={h.transform.parent}");
            }
            Check(parcels[0].gameObject.activeInHierarchy&&LookForParcel()==0&&cargo.rounds==Capacity&&
                  cargo.Complete&&cargo.stains.Count==0,"neutral basket in "+j);
        }
        DirectTravel(3);Bike();Middle();Frames(32);
        Check(ArmReady,"recover after full circuit");
        int saved=World;
        ToggleWrist();Frames(32);
        Check(wristRaised&&wrist.CanDial,"F reads the watch with pistol");
        WristKeys(now,1,false);Frames(9);Check(preview==0,"E blocked with pistol");
        WristKeys(now,-1,false);Frames(20);Check(preview==0,"Q blocked with pistol");
        ToggleWrist();Frames(36);
        Check(Held==Receiver&&World==saved&&!wristRaised,"preview cancellation");
        Check(!TakeOrJoin(0)&&!TakeOrJoin(1),"no second pickup");
        Shot("Steel");
        Place(start,angle.y,angle.x);Frames(35);Shot("Side");
        Frames(4,true);Shot("Support");Frames(4,true);Shot("Brace");Frames(16,true);Shot("Iron");Check(wrist.SightDrift<.01f&&wrist.MarkVisible,"sights clear centre mark");
        Check(wrist.SightCant<.001f,"rear dots level and post on firing line");
        for(int i=0;i<sightNames.Length;i++){
            LensChange(sightRow,0,i);Frames(3,true);Shot("Mark"+i);
            Check(wrist.MarkVisible==(i!=noSight),"selected sight "+i);
        }
        LensChange(sightRow,0,0);
        Check(wrist.modelContact<.385f,"articulated grip tracking "+wrist.modelContact);
        Frames(30);HandleCargoKeys(dt,false,true,false,false);Frames(34);
        Look(ParcelCenter(Receiver));Frames(5);Middle();Frames(31);
        Bike();Middle();Frames(31);
        SetPassage(3,0,628);Bike();Middle();Frames(29);
        WatchWindow();
        for(int j=0;j<110&&(chapter==Beat.Ready||peeking);j++)CantusFrame();
        if(visitor.window&&chapter==Beat.Watch){
            Look(puppet.Crown);eye.fieldOfView=32;VeilRender();Frames(27,true);yield return null;Shot("Window");
            Ray ray=new Ray(eye.transform.position,eye.transform.forward);
            bool skinHit=puppet.Trace(ray,out var at);
            V normal=visitor.normal;
            float dist=V.Dot(visitor.foot-ray.origin,normal)/V.Dot(ray.direction,normal);
            Debug.Log($"PISTOL GLASS skin={skinHit} glass={AtGlass(at)} active={tenant.gameObject.activeInHierarchy} at={at} dir={normal} bounds={puppet.surface.bounds} visible={Glimpse(visitor)} local={room.InverseTransformPoint(ray.GetPoint(dist))} d={dist}");
            foreach(var h in Physics.RaycastAll(ray,dist+.09f))Debug.Log($"PISTOL FRONT {h.transform.name} {h.distance} vs {dist}");
            Check(ShotPath(ray,out _),"window trace");
            float beforeHit=tenant.position.y;
            Fire();Frames(6,true);Shot("Jolt");Check(Stunned&&perched,"hit watcher through visible opening");
            Frames(28,true);Shot("Withdraw");
            Check(Stunned&&perched&&tenant.gameObject.activeSelf&&tenant.position.y<beforeHit-.05f,"watcher retreats behind sill");
            Frames(66,true);Check(!Stunned&&chapter==Beat.Wait&&!tenant.gameObject.activeSelf,"watcher out of sight before release");
        }
        Check(wrist.maxJointChange<.01f&&wrist.maxLengthError<.005f,$"joint lengths {wrist.maxLengthError:F5}cm and wrist limits {wrist.maxJointChange:F4}deg");
        Check(wrist.maxShift<.66f&&wrist.probesTaken>1000000&&wrist.maxResidual<.045f,"contact envelope");
        Debug.Log($"PISTOL FIT probes={wrist.probesTaken} residual={wrist.maxResidual:F4}cm pad={wrist.maxShift:F4}cm");
        Debug.Log("PISTOL STATS stains="+traces+" sounds="+emitter);
        Debug.Log("PISTOL CHECK errors="+errors);
        Application.Quit(errors==0?0:1);
    }
}
