using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    // Keep movement, interaction and wrist projection in the same order as
    // Update and LateUpdate. Record a continuous take through both gestures.
    IEnumerator StanceProof(string path){
        bool film=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetStanceFilm")>=0;
        int errors=0;
        void Check(bool ok,string note){
            Debug.Log("STANCE "+(ok?"PASS ":"FAIL ")+note);
            if(!ok)errors++;
        }
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;
        DirectTravel(5);ClearPassage();Place(start,angle.y,angle.x);
        SetParcel(Receiver,Where.Hand);SetParcel(Magazine,Where.InWell);
        cargo.rounds=5;RefreshCargo();FinishHandling();Lens.sight=noSight;
        Physics.SyncTransforms();
        double now=30;
        float dt=1f/60;
        float EyeY()=>eye.transform.localPosition.y;
        float Sole()=>body.center.y-body.height*.5f;
        void Step(bool low=false,bool move=false,bool run=false,bool use=false,bool put=false,bool jump=false){
            now+=dt;WristKeys(now,0,false);
            StreetCorner(move?V.forward:V.zero,run,jump,false,dt,low);
            eye.transform.localRotation=Q.Euler(pitch,yaw,0);
            StreetLens(0,false,dt);
            HandleCargoKeys(dt,use,put,false,false);
            WristFrame(now,dt);
        }
        void Wait(int frames,bool low=false){
            for(int i=0;i<frames;i++)Step(low);
        }
        void AimAtItem(int item){
            V a=Q.LookRotation(ParcelCenter(item)-eye.transform.position).eulerAngles;
            yaw=a.y;pitch=DeltaAngle(0,a.x);
        }
        Wait(45);
        float full=body.height,sole=Sole(),walkZ=0,walkVolume=0,walkSpeed=0;
        int contacts=0;
        Check(Abs(EyeY()-height)<.002f&&body.isGrounded,"standing");
        yield return null;
        float saved=Time.captureDeltaTime;
        const int frames=390;
        int frame=0;
        float[] mix=null;
        if(film){
            Time.captureDeltaTime=dt;
            mix=new float[frames*2*44100/60];
            sampleCue=(source,delay)=>MixProofCue(mix,source,frame*dt+delay);
        }
        float dip=0,drift=0,placeDip=0;
        for(;frame<frames;frame++){
            int i=frame;
            int shoes=sound.ShoeContacts;
            float lookDown=SmoothStep(0,1,(i-215)/33f)*(1-SmoothStep(0,1,(i-331)/37f));
            pitch=Lerp(angle.x,62,lookDown);
            Step(low:i>=84&&i<189,move:i>=24&&i<168,run:i>=130&&i<168,use:i==301,put:i==249);
            if(film&&shoes!=sound.ShoeContacts)MixProofCue(mix,sound.LastShoe,i*dt);
            drift=Max(drift,Abs(Sole()-sole));
            if(i==39||i==126)walkZ=transform.position.z;
            if(i==82){
                walkSpeed=(transform.position.z-walkZ)/(43*dt);
                contacts=sound.ShoeContacts;
                if(contacts>0)walkVolume=sound.LastShoe.volume;
                Check(Abs(walkSpeed-speed)<.07f&&PlayerHearingRange(false,false)==23,
                    $"walk speed={walkSpeed:F3} m/s, shoe={walkVolume:F4}");
            }
            if(i==167){
                float v=(transform.position.z-walkZ)/(41*dt);
                float volume=sound.ShoeContacts>contacts?sound.LastShoe.volume:0;
                float range=PlayerHearingRange(false,false);
                Check(Abs(v/walkSpeed-.45f)<.025f&&!sound.ShoeRunning,$"Ctrl with Shift speed={v:F3} m/s");
                Check(volume>0&&volume<walkVolume*.55f&&range==10&&PlayerHearingRange(true,false)==35,
                    $"quiet shoe={volume:F4}, hearing={range:F2} m, loud still carries");
            }
            if(i==188)Check(Abs(EyeY()-1.055f)<.018f&&Abs(full-body.height-.54f)<.025f,
                $"crouch eye={EyeY():F3}, capsule={body.height:F3}");
            if(i==218)Check(Abs(EyeY()-height)<.01f&&Abs(body.height-full)<.002f,"released Ctrl restores standing");
            if(i>=249&&i<301)placeDip=Max(placeDip,height-EyeY());
            if(i==300)Check(Held==EmptyHand&&LookForParcel()==Receiver&&placeDip<.005f,"X places without a pickup dip");
            if(i==301)Check(action==Manipulation.Lift,"ground pickup");
            if(i>=301&&i<=345)dip=Max(dip,height-EyeY());
            if(film)Snap(path,"Stance"+i.ToString("D3"),1280);
            else if(i==16||i==150||i==188||i==300||i==312||i==344)
                Snap(path,"Frame"+i.ToString("D3"),1280);
            if(film||i%40==0)yield return null;
        }
        Time.captureDeltaTime=saved;
        sampleCue=null;
        if(film)SaveAudition(path,"Stance",mix,2);
        Check(drift<.001f,$"capsule base drift={drift:F6} m");
        Check(Abs(dip-.38f)<.005f&&Abs(EyeY()-height)<.003f&&ArmReady&&cargo.rounds==5,
            $"ground dip={dip:F3} m, ready again");

        // Test the overhead volume after Ctrl is released, including cases
        // where the standing capsule would overlap a newly loaded collider.
        Wait(36,true);
        float baseY=transform.position.y;
        Step(true,jump:true);Wait(14,true);
        Check(jumping&&transform.position.y>baseY+.45f&&Abs(EyeY()-1.055f)<.01f,"crouched jump");
        Wait(32,true);
        Check(!jumping&&body.isGrounded&&Abs(transform.position.y-baseY)<.025f,"crouched landing");
        var roof=new GameObject("Stance test lintel");
        roof.AddComponent<BoxCollider>().size=new V(2,.1f,2);
        roof.transform.position=transform.position+V.up*1.41f;
        Physics.SyncTransforms();Wait(40);
        Check(body.center.y+body.height*.5f<1.39f&&EyeY()<1.26f,"blocked by lintel");
        roof.SetActive(false);Destroy(roof);Physics.SyncTransforms();Wait(40);
        Check(Abs(body.height-full)<.002f&&Abs(EyeY()-height)<.003f,"stands when clear");
        yield return null;

        // Approach an actual placed item. Measure the full stroke from the
        // current eye position so the two crouches cannot stack unnoticed.
        void Pick(bool low,Manipulation expected,float depth,string label,int item=Receiver){
            AimAtItem(item);float before=EyeY(),peak=0;
            for(int i=0;i<RoundToInt(.8f/dt);i++){
                Step(low,use:i==0);
                if(i==0)Check(action==expected,label+" accepted");
                peak=Max(peak,before-EyeY());
                drift=Max(drift,Abs(Sole()-sole));
            }
            bool held=expected==Manipulation.Join||item==Receiver?ArmReady:Held==Magazine;
            Check(held&&Abs(peak-depth)<.005f&&Abs(EyeY()-before)<.006f,
                $"{label} dip={peak:F3} m, end={EyeY():F3} m");
        }
        dt=1f/30;
        Wait(20,true);Step(true,put:true);Wait(27,true);
        Pick(true,Manipulation.Lift,.1064f,"crouched pickup at 30 fps");
        Wait(20);
        DirectTravel(4);ClearPassage();
        V bike=BasketCenter+V.left*.9f;bike.y=VeilGround(bike.z);
        Place(bike,90,42);Physics.SyncTransforms();Wait(30);
        SetParcel(Receiver,Where.Basket);SetParcel(Magazine,Where.InWell);RefreshCargo();
        dt=1f/120;
        Pick(false,Manipulation.Unstow,.17f,"basket pickup at 120 fps");
        yield return null;

        dt=1f/60;Place(start,angle.y,61);Physics.SyncTransforms();Wait(30);
        Step(put:true);Wait(50);
        SetParcel(Magazine,Where.Hand);RefreshCargo();Wait(20);
        Pick(false,Manipulation.Join,.38f,"magazine first, pick up receiver");
        Wait(112);
        Check(action==Manipulation.None&&cargo.rounds==5&&ArmReady,"assembly completes");
        Step(put:true);Wait(50);
        int motion=Lens.motion;Lens.motion=2;
        Pick(false,Manipulation.Lift,0,"stable profile, no forced motion");
        Lens.motion=motion;
        Step(put:true);Wait(50);AimAtItem(Receiver);Step(use:true);Wait(8);
        Check(height-EyeY()>.08f&&!LowStance&&PlayerHearingRange(false,false)==23,
            "pickup alone does not grant stealth");
        ResetTravel();Wait(32);
        Check(Abs(height-EyeY())<.002f&&Abs(full-body.height)<.002f&&ArmReady,
            "interrupted pickup recovers");
        Step(put:true);Wait(50);
        SetParcel(Magazine,Where.Basket);RefreshCargo();
        Place(bike,90,42);Physics.SyncTransforms();Wait(24);
        Pick(false,Manipulation.Unstow,.17f,"magazine in basket",Magazine);
        Place(new V(0,VeilGround(8),8),0,60);Physics.SyncTransforms();Wait(24);
        Step(put:true);Wait(50);
        Pick(false,Manipulation.Lift,.38f,"loose magazine on pavement",Magazine);
        Step(put:true);Wait(50);
        SetParcel(Receiver,Where.Hand);RefreshCargo();Wait(15);
        Pick(false,Manipulation.Join,.38f,"receiver first, pick up magazine",Magazine);
        Wait(90);
        Check(ArmReady&&action==Manipulation.None&&cargo.rounds==5&&drift<.001f,
            "reverse assembly retains ammunition and capsule base");
        DirectTravel(14);ClearPassage();Place(start,angle.y,angle.x);Wait(36,true);
        DirectTravel(25);ClearPassage();Wait(12,true);
        Check(LowStance&&Abs(EyeY()-1.055f)<.002f&&World==25,"crouch persists across streets");
        Wait(32);
        Check(Abs(height-EyeY())<.002f&&Abs(full-body.height)<.002f,"full height after crossing");

        // Aim at the actual spawn, first on either side of the reach limit,
        // then approach it continuously. Only a fresh input may pick it up.
        DirectTravel(3);ClearPassage();cargo=NewCargo();RefreshCargo();
        V target=ParcelCenter(Receiver);
        void ApproachFrom(float distance){
            V feet=target-V.forward*distance;
            feet.y=VeilGround(feet.z);
            Place(feet,0,30);Physics.SyncTransforms();Wait(24);
            AimAtItem(Receiver);Step();
        }
        foreach(float metres in new[]{1.61f,1.59f}){
            ApproachFrom(metres);
            bool near=metres<1.6f;
            Check(PartVisible(Receiver)&&(LookForParcel()==Receiver)==near,$"standing at {metres:F2} m");
            Wait(25,true);AimAtItem(Receiver);Step(true);
            Check(PartVisible(Receiver)&&(LookForParcel()==Receiver)==near,$"crouched at {metres:F2} m");
        }
        Check(!WithinReach(transform.position+V.down,GroundReach)&&
            !WithinReach(transform.position+V.up*2,GroundReach),"no pickup across floor levels");
        ApproachFrom(3);
        bool record=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetReachFilm")>=0;
        const int approachFrames=264;
        if(record){
            Time.captureDeltaTime=dt;
            mix=new float[approachFrames*2*44100/60];
            sampleCue=(source,delay)=>MixProofCue(mix,source,frame*dt+delay);
        }
        float nearPitch=0,peakDrop=0;
        for(frame=0;frame<approachFrames;frame++){
            int shoes=sound.ShoeContacts;
            if(frame<=130){AimAtItem(Receiver);nearPitch=pitch;}
            if(frame>=203)pitch=Lerp(nearPitch,3,Ease(203,248,frame));
            Step(move:frame>=62&&frame<118,use:frame==19||frame==153);
            if(frame==41)Check(PartVisible(Receiver)&&Held==EmptyHand&&action==Manipulation.None
                &&Abs(EyeY()-height)<.002f,"visible at 3 m, no reach or bend");
            if(frame==150){
                float d=Flat(target-transform.position).magnitude;
                Check(Held==EmptyHand&&LookForParcel()==Receiver&&d<1.6f,$"walked up, still waiting for input at {d:F2} m");
            }
            if(frame>=153)peakDrop=Max(peakDrop,height-EyeY());
            if(record){
                if(shoes!=sound.ShoeContacts)MixProofCue(mix,sound.LastShoe,frame*dt);
                Snap(path,"Reach"+frame.ToString("D3"),1280);
            }
            if(record||frame%40==0)yield return null;
        }
        sampleCue=null;Time.captureDeltaTime=saved;
        if(record)SaveAudition(path,"Reach",mix,2);
        Check(Held==Receiver&&Abs(peakDrop-.38f)<.005f&&Abs(EyeY()-height)<.003f,
            "fresh pickup within reach and full recovery");
        Debug.Log("STANCE CHECK errors="+errors);
        Application.Quit(errors==0?0:4);
    }
}
