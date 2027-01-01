using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    // Exercise the live input handler, wrist poses and street colliders.
    IEnumerator GunKeysProof(string path){
        bool record=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetHandlingFrames")>=0;
        bool closeup=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetSetDown")>=0;
        int errors=0;
        void Check(bool ok,string note){
            Debug.Log("HANDLING "+(ok?"PASS ":"FAIL ")+note);
            if(!ok)errors++;
        }
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;
        DirectTravel(4);ClearPassage();Place(start,angle.y,angle.x);
        Physics.SyncTransforms();
        SetParcel(Receiver,Where.Hand);SetParcel(Magazine,Where.InWell);
        cargo.rounds=5;RefreshCargo();FinishHandling();fireTime=5;quiet=0;
        double now=30;
        float dt=1f/60;
        void Step(bool use=false,bool put=false,bool fire=false,bool aim=false,bool toss=false,bool eject=false,bool examine=false){
            now+=dt;WristKeys(now,0,false);
            HandleCargoKeys(dt,use,put,fire,aim,toss,eject,examine);
            WristFrame(now,dt);
        }
        void WaitFrames(int count){for(int i=0;i<count;i++)Step();}
        Q forward=eye.transform.rotation;
        void Look(Q q){
            eye.transform.rotation=q;
            yaw=eye.transform.localEulerAngles.y;pitch=DeltaAngle(0,eye.transform.localEulerAngles.x);
        }
        Q At(int id)=>Q.LookRotation(ParcelCenter(id)-eye.transform.position);
        bool OnGround(int id)=>cargo.parts[id].place==Where.Pavement&&cargo.parts[id].world==World;
        WaitFrames(64);
        Check(TossKey(true,false,false,0)&&!TossKey(true,true,false,0)&&!TossKey(true,false,true,0)
            &&!TossKey(true,false,false,11),"Q exclusive of F, Tab and direct travel");
        ToggleWrist();WaitFrames(30);WristKeys(now,-1,false);
        Check(!TossKey(true,false,false,0)&&ArmReady,"raised wrist keeps pistol");
        ToggleWrist();WaitFrames(36);
        float gap=0;int samples=0;
        yield return null;
        float saved=Time.captureDeltaTime;
        if(closeup){
            Time.captureDeltaTime=dt;
            V approach=BasketCenter+V.left*.9f;approach.y=VeilGround(approach.z);
            Place(approach,90,42);Look(Q.LookRotation(BasketCenter-eye.transform.position));Physics.SyncTransforms();
            WaitFrames(26);
            for(int i=0;i<318;i++){
                if(i==124){
                    Place(start,angle.y,61);Physics.SyncTransforms();WaitFrames(18);
                }
                if(i>=228)Look(Q.Slerp(Q.Euler(61,angle.y,0),forward,SmoothStep(0,1,(i-228)/31f)));
                Step(use:i==18||i==75||i==199,put:i==142,examine:i==257);
                Snap(path,"SetDown"+i.ToString("D3"),1280);
                yield return null;
            }
            Time.captureDeltaTime=saved;Application.Quit();yield break;
        }
        if(record)Time.captureDeltaTime=1f/30;
        Q from=forward;
        // Capture the cues emitted by actual contacts, including their pitch
        // and level. Keep a second take without the magazine release latch.
        var ejectMix=new float[2*44100*5/4];
        var dropMix=new float[2*44100*3/4];
        double ejectAt=0,dropAt=0;
        int hits=0,bounces=0,rings=0;
        float hitGain=0,bounceGain=0;
        void Listen(AudioSource a,float delay){
            if(a.clip==mechanics[(int)Clack.MagDrop]){
                if(hits++==0){dropAt=now;hitGain=a.volume;}
            }else if(a.clip==mechanics[(int)Clack.MagBounce]){
                bounces++;bounceGain=Max(bounceGain,a.volume);
            }else if(a.clip==mechanics[(int)Clack.Ring])rings++;
            if(ejectAt>0){
                MixProofCue(ejectMix,a,(float)(now-ejectAt)+delay);
                if(hits>0)MixProofCue(dropMix,a,.06f+(float)(now-dropAt)+delay);
            }
        }
        float CheckSound(string key){
            sampleCue=null;
            Check(hits==1&&rings==0&&hitGain>bounceGain,
                $"{key} magazine contacts={hits} rings={rings} bounces={bounces} levels={hitGain:F3}/{bounceGain:F3}");
            hits=bounces=rings=0;bounceGain=0;
            return hitGain;
        }
        float ejected=0;
        const int recover=568;
        for(int i=0;i<recover+47;i++){
            if(i==151){ejectAt=now;sampleCue=Listen;}
            if(i>=173&&i<222)Look(Q.Slerp(forward,At(Magazine),SmoothStep(0,1,(i-173)/40f)));
            if(i==222||i==recover)from=eye.transform.rotation;
            if(i>=222&&i<256)Look(Q.Slerp(from,forward,SmoothStep(0,1,(i-222)/33f)));
            // Follow the throw, try once from the launch point, then walk
            // the actual controller to the settling gun before trying again.
            bool walk=i>431&&i<recover&&Flat(ParcelCenter(Receiver)-transform.position).magnitude>1.22f;
            Advance(walk?V.forward:V.zero,false,false,dt);
            if(i>=381&&i<recover)Look(Q.Slerp(forward,At(Receiver),SmoothStep(0,1,(i-381)/29f)));
            if(i>=recover)Look(Q.Slerp(from,forward,SmoothStep(0,1,(i-recover)/32f)));
            Step(use:i==222||i==431||i==recover,toss:i==360,eject:i==151,examine:i==10);
            if(action==Manipulation.Examine&&manipulationTime>=.23f&&manipulationTime<=.77f){
                gap=Max(gap,wrist.TriggerPadGap);samples++;
            }
            switch(i){
                case 52:Check(action==Manipulation.Examine&&ArmReady,"inspect loaded pistol");Snap(path,"Examine",1440);break;
                case 100:Snap(path,"Reverse",1440);break;
                case 145:
                    Check(action==Manipulation.None&&cargo.rounds==5,"inspection returns to ready");
                    Check(samples>60&&gap<.03f,$"inspection index contact {samples} frames, max gap {gap:F4} cm");break;
                case 168:Snap(path,"Eject",1440);break;
                case 171:Check(Held==Receiver&&!cargo.Complete&&!TakeOrJoin(Magazine)&&cargo.parts[Magazine].place==Where.Flight,"release magazine once");break;
                case 219:
                    ejected=CheckSound("R");ejectAt=0;
                    SaveAudition(path,"MagEject",ejectMix,2);
                    SaveAudition(path,"MagDrop",dropMix,2);
                    Check(flights[Magazine].grounded&&cargo.rounds==5&&LookForParcel()==Magazine,"recoverable magazine "+ParcelCenter(Magazine));
                    Snap(path,"Ground",1440);break;
                case 223:Check(ArmReady&&action==Manipulation.Join,"pick up magazine and reload");break;
                case 350:Check(ArmReady&&cargo.rounds==5&&action==Manipulation.None,"retain rounds");break;
                case 377:
                    Check(Held<0&&cargo.Complete&&cargo.parts[Receiver].place==Where.Flight&&parcels[Magazine].parent==parcels[Receiver],"throw assembled pistol");
                    Snap(path,"Toss",1440);break;
                case 431:
                    Check(flights[Receiver].grounded&&ParcelCenter(Receiver).z-start.z>2&&PartVisible(Receiver)&&
                        Held==EmptyHand&&LookForParcel()<0,"visible landing outside reach "+ParcelCenter(Receiver));
                    Snap(path,"Landed",1440);break;
                case recover-1:Check(LookForParcel()==Receiver,"walk into reach of landing");break;
                case recover+1:Check(ArmReady&&action==Manipulation.Lift&&cargo.rounds==5,"retrieve intact pistol");break;
            }
            if(record&&i%2==0)Snap(path,"Carry"+(i/2).ToString("D3"),1280);
            if(i%(record?2:24)==0)yield return null;
        }
        Time.captureDeltaTime=saved;
        V bike=BasketCenter+V.left*.9f;bike.y=VeilGround(bike.z);
        Place(bike,90,42);Look(Q.LookRotation(BasketCenter-eye.transform.position));Physics.SyncTransforms();
        WaitFrames(20);
        var previous=V.zero;
        for(int pass=0;pass<3;pass++){
            Step(use:true);
            Check(action==Manipulation.Stow&&reach!=null&&!parcels[0].gameObject.activeSelf,"start placement "+pass);
            for(int frame=2;frame<=46;frame++){
                Step();
                if(pass==0&&(frame==6||frame==14||frame==20||frame==24||frame==29||frame==33||frame==38))
                    Snap(path,"Stow"+frame,1152);
                if(pass==0&&frame%3==0)wrist.Survey("motion stow");
                if(frame==29)Check(!wrist.ShowsItem&&parcels[0].gameObject.activeSelf&&
                    V.Distance(ParcelCenter(Receiver),bicycle.TransformPoint(cargo.parts[0].basketSeat))<.02f,"seat before finger release");
            }
            V seat=cargo.parts[0].basketSeat;
            Check((seat-previous).magnitude>.002f&&cargo.parts[0].place==Where.Basket&&
                parcels[0].gameObject.activeInHierarchy&&reach==null,"distinct basket seat "+seat.ToString("F3"));
            previous=seat;
            V rest=ParcelCenter(Receiver);RefreshCargo();
            Check(V.Distance(rest,ParcelCenter(Receiver))<.0001f&&LookForParcel()==Receiver,"stable seat "+pass);
            Snap(path,"Basket"+pass,1152);Step(use:true);
            Check(reach!=null&&parcels[0].gameObject.activeSelf&&!wrist.ShowsItem,"start pickup "+pass);
            for(int frame=2;frame<=31;frame++){
                Step();
                if(pass==0&&(frame==7||frame==10||frame==12||frame==14||frame==15||frame==21))Snap(path,"Lift"+frame,1152);
            }
            Check(ArmReady&&cargo.rounds==5&&wrist.ShowsItem&&!parcels[0].gameObject.activeSelf,"grip after pickup "+pass);
            yield return null;
        }
        Place(start,angle.y,angle.x);Look(forward);Physics.SyncTransforms();WaitFrames(15);
        Step(examine:true);WaitFrames(12);Step(examine:true);
        Check(action==Manipulation.None,"second V cancels");
        Step(examine:true);WaitFrames(12);Step(aim:true);
        Check(action==Manipulation.None&&aimWeight>0,"aim cancels");
        Step(examine:true);WaitFrames(12);Step(fire:true);
        Check(action==Manipulation.None&&cargo.rounds==4,"fire interrupts exactly once");WaitFrames(22);
        Step(toss:true);WaitFrames(4);ResetTravel();WaitFrames(35);
        Check(ArmReady&&action==Manipulation.None,"reset before release");
        Step(eject:true);WaitFrames(5);WristKeys(now,0,true);WaitFrames(5);
        Check(action==Manipulation.None&&ArmReady&&!TossKey(true,false,false,0),"pending travel blocks Q and cancels ejection");
        ResetTravel();WaitFrames(35);
        Look(Q.Euler(61,angle.y,0));
        Step(put:true);WaitFrames(15);Snap(path,"Lower",1152);wrist.Survey("motion lower");
        WaitFrames(9);Snap(path,"Place",1152);WaitFrames(8);Snap(path,"Return",1152);
        Check(OnGround(Receiver)&&V.Distance(ParcelCenter(Receiver),transform.position)<1,"X sets down close");
        Look(At(Receiver));Step(use:true);Look(forward);WaitFrames(32);
        Check(ArmReady&&action==Manipulation.None,"prompt pickup during empty return");
        Check(wrist.maxJointChange<.01f&&wrist.maxLengthError<.005f,"placement joint limits");
        var wall=new GameObject("Flight test wall");
        wall.AddComponent<BoxCollider>().size=new V(4,4,.02f);
        wall.transform.position=eye.transform.position+V.forward*.83f;
        Physics.SyncTransforms();
        dt=1f/16;Step(toss:true);WaitFrames(32);
        Check(OnGround(Receiver)&&ParcelCenter(Receiver).z<wall.transform.position.z,"thin wall at 16 fps");
        wall.SetActive(false);Destroy(wall);
        Look(At(Receiver));Step(use:true);WaitFrames(10);Look(forward);
        // Verify both the live wrist mesh and the pose used when setting it down.
        void CheckSlide(bool locked,string shot){
            RefreshCargo();
            float hand=wrist.SlideTravel,street=hardware[StreetSidearm.Slide].localPosition.z;
            Check(Held==Receiver&&wrist.ShowsItem&&cargo.rounds==0&&cargo.slideLocked==locked&&
                Abs(hand-(locked?1:0))<.01f&&Abs(street-(locked?3.55f:0))<.01f,
                $"{shot} hand={hand:F3} street={street:F3}");
            Snap(path,shot,1280);
        }
        cargo.rounds=1;Step(fire:true);WaitFrames(6);
        CheckSlide(true,"SlideLastRound");
        sampleCue=Listen;Step(eject:true);WaitFrames(24);
        CheckSound("R empty");
        Check(Held==Receiver&&OnGround(Magazine)&&cargo.rounds==0,"empty ejection");
        CheckSlide(false,"SlideReleased");
        Step(eject:true);Step(fire:true);
        Check(action==Manipulation.None&&cargo.rounds==0&&!cargo.slideLocked,"no duplicate magazine or ghost shot");
        Look(At(Magazine));Step(use:true);Look(forward);
        float maxTravel=wrist.SlideTravel;
        for(int i=0;i<38;i++){Step();maxTravel=Max(maxTravel,wrist.SlideTravel);}
        Check(ArmReady&&action==Manipulation.None&&maxTravel<.01f,"empty reload stays forward throughout");
        CheckSlide(false,"SlideReloaded");
        Step(fire:true);WaitFrames(16);
        CheckSlide(true,"SlideDry");
        Step(eject:true);WaitFrames(24);
        Step(put:true);WaitFrames(10);Look(At(Magazine));Step(use:true);WaitFrames(10);Look(forward);
        Step(examine:true);WaitFrames(10);
        Check(action==Manipulation.Examine&&Held==Magazine,"inspect loose magazine");
        Snap(path,"Magazine",1280);
        Step(toss:true);WaitFrames(5);Check(cargo.parts[Magazine].place==Where.Flight,"throw loose magazine");
        sampleCue=Listen;DirectTravel(3);ClearPassage();sampleCue=null;
        Check(hits+bounces+rings==0,"no delayed contact across streets");
        Check(cargo.parts[Magazine].place==Where.Pavement&&cargo.parts[Magazine].world==4&&Held<0,"land in source street");
        DirectTravel(4);ClearPassage();Physics.SyncTransforms();WaitFrames(20);
        Look(At(Magazine));
        Check(PartVisible(Magazine)&&LookForParcel()!=Magazine&&!TakeOrJoin(Magazine),"loose magazine beyond reach after travel");
        V nearMagazine=ParcelCenter(Magazine)+V.back*1.1f;
        nearMagazine.y=VeilGround(nearMagazine.z);
        Place(nearMagazine,0,0);Physics.SyncTransforms();
        Look(At(Magazine));Step(use:true);WaitFrames(10);
        Check(Held==Magazine&&cargo.rounds==0,"recover after travel");
        ToggleWrist();WaitFrames(17);WristKeys(now,-1,false);
        Check(!TossKey(true,false,false,0)&&Held==Magazine&&preview==3,"Q on watch only selects previous street");
        ToggleWrist();WaitFrames(20);
        sampleCue=Listen;Step(put:true);WaitFrames(16);
        Check(CheckSound("X")<ejected&&OnGround(Magazine),"set-down quieter than ejection");
        Look(At(Magazine));Step(use:true);WaitFrames(12);Look(forward);
        sampleCue=Listen;Step(toss:true);WaitFrames(48);
        CheckSound("Q");
        Debug.Log("HANDLING CHECK errors="+errors);
        Application.Quit(errors==0?0:4);
    }
}
