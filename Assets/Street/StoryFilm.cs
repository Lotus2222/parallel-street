using System.Collections;
using System.IO;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    // Staged camera cuts. E, Q, voice, equipment, and power still go through
    // the game. Capture the one-shots on simulation time rather than GPU time.
    IEnumerator StoryFilm(string path){
        const int fps=24, total=32*fps, rate=24000;
        const float dt=1f/fps;
        const int dust=StreetIndex.Bastion;
        Time.captureFramerate=fps;
        hauntRandom=new System.Random(1706);
        int frame=0;
        var track=new float[2*total*(rate/fps)];
        void Record(AudioClip clip,float gain,float pan,float pitch=1,float delay=0){
            if(!clip||clip.channels!=1)return;
            var a=new float[clip.samples];
            if(!clip.GetData(a,0))return;
            int k=2*(frame*(rate/fps)+RoundToInt(rate*delay));
            for(double p=0;p<a.Length-1&&k<track.Length-1;p+=pitch*clip.frequency/rate){
                float v=Lerp(a[(int)p],a[(int)p+1],(float)(p-(int)p))*gain;
                track[k++]+=v*(1-Max(0,pan));track[k++]+=v*(1+Min(0,pan));
            }
        }
        sampleCue=(a,d)=>Record(a.clip,a.volume*.67f,0,a.pitch,d);
        sound.onCue=(cue,p,v,pan)=>Debug.Log($"STORY SFX {frame} {cue} {p:F4} {v:F4}");
        void Go(int id){DirectTravel(id);ClearPassage();Physics.SyncTransforms();}
        void Aim(V p,V target,float fov){
            p.y=-.072f*p.z+.022f;
            if((p-transform.position).sqrMagnitude>.000001f)Place(p,0,0);
            eye.fieldOfView=fov;
            eye.transform.rotation=Q.LookRotation(target-eye.transform.position);
            yaw=eye.transform.localEulerAngles.y;pitch=DeltaAngle(0,eye.transform.localEulerAngles.x);
            Physics.SyncTransforms();
        }
        void Basket()=>Aim(BasketCenter+V.left*1.02f,BasketCenter,48);
        void Tick(bool use=false,bool toss=false){
            double now=30+frame*dt;
            int before=LocalMerchant?LocalMerchant.Sentence:-1;
            TickCoreStory(dt);
            WristKeys(now,0,false);
            HandleCargoKeys(dt,use,false,false,false,TossKey(toss,false,false,0));
            StepStance(false,dt);
            eye.transform.localPosition=V.up*(height-stanceDrop);
            TickVeil(dt);WristFrame(now,dt);
            var npc=LocalMerchant;
            if(!npc)return;
            npc.Step(dt);
            if(npc.Sentence!=before&&npc.Sentence>=0)Record(npc.CurrentClip,npc.Gain,npc.Pan);
        }
        var rail=brassTrader.transform.position;
        var near=new V(-2.3f,0,3.91f);
        var far=new V(-1.07f,0,2.92f);
        var port=dustTrader.SocketPoint;
        var chest=dustTrader.transform.position+V.up*.92f;
        Go(6);
        Aim(new V(.24f,0,42),rail+V.up,33);
        for(int i=0;i<65;i++)Tick();
        for(;frame<total;frame++){
            float sec=frame*dt;
            bool press=false,throwMask=false;
            if(frame<4*fps){
                Aim(new V(.24f,0,42),brassTrader.transform.position+V.up*1.01f,Lerp(30,42,Ease(0,4,sec)));
            }else if(frame<6*fps){
                var t=brassTrader.transform;
                Aim(t.position+t.forward*2.56f,t.position+V.up*1.19f,49);
                press=frame==4*fps+3;
            }else if(frame<8*fps){
                if(frame==6*fps){
                    Go(dust);Aim(far,port+V.up*.26f,44);
                    TickCoreStory(29.51f);
                }
            }else if(frame<11*fps){
                if(frame==8*fps)Go(6);
                var fallen=brassTrader.DropPoint;
                V a=V.Lerp(new V(-.32f,0,47.94f),fallen+new V(.43f,0,-1.15f),Ease(8.37f,9.52f,sec));
                Aim(a,V.Lerp(rail,fallen+V.up*.03f,Ease(8.52f,9.62f,sec)),54);
                press=frame==9*fps+12;
            }else if(frame<15*fps){
                if(frame==11*fps||frame==13*fps){
                    if(frame==13*fps)Go(dust);
                    Basket();
                }
                press=frame==11*fps+8||frame==13*fps+11;
            }else if(frame<26*fps){
                float lift=Ease(18.8f,22.4f,sec);
                Aim(V.Lerp(near,far,lift),V.Lerp(port+V.up*.14f,chest,lift),Lerp(52,44,lift));
                press=frame==15*fps+12;
            }else if(frame<30*fps){
                if(frame==26*fps){
                    AssignItem(FilterSlot,Where.Hand);Basket();
                }
                if(frame==27*fps){Go(StreetIndex.Paris);Basket();}
                if(frame==28*fps)Aim(new V(.44f,0,5),new V(0,.26f,11),57);
                press=frame==26*fps+2||frame==27*fps+5;
                throwMask=frame==28*fps+9;
            }else if(frame==30*fps){
                if(!steamDead||corePiece.place!=Where.Installed||maskPiece.world!=StreetIndex.Paris||
                    maskPiece.place!=Where.Pavement&&maskPiece.place!=Where.Flight){
                    Debug.LogError($"STORY FAIL film core={corePiece.place} mask={maskPiece.place} street={maskPiece.world}");
                    Application.Quit(2);yield break;
                }
                PrepareVeil();SetPassage(6,1,711);ClearPassage();PlaceWatcher(4.3f);
                eye.transform.LookAt(puppet.Face-V.up*.63f);eye.fieldOfView=39;
            }
            if(frame<30*fps)Tick(press,throwMask);
            else{
                bodyClock+=dt;WatchPose();eye.fieldOfView=Lerp(39,28,Ease(30,32,sec));
                WristFrame(30+sec,dt);
            }
            // Each skinned pose must reach Unity's animation pass.
            yield return null;
            Snap(path,"Story"+frame.ToString("0000"),1280);
        }
        var raw=new byte[track.Length*4];
        System.Buffer.BlockCopy(track,0,raw,0,raw.Length);
        File.WriteAllBytes(Path.Combine(path,"Story.f32"),raw);
        Debug.Log("STORY FILM frames="+frame);Application.Quit(0);
    }
}
