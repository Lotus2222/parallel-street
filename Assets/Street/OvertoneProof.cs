using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;
using Unity.Collections;

public partial class Walk {
    void ReceiverView(int slot,float move){
        if(slot==8){
            float z=Lerp(1.38f,2.58f,move),x=Lerp(-.57f,-1.42f,move);
            Place(new V(x,-.072f*z+.025f,z),-54,4);
            eye.transform.rotation=Quaternion.LookRotation(sound.DisplayCenter-eye.transform.position);
            eye.fieldOfView=Lerp(49,39,move);
        }else if(slot==StreetIndex.Paris){
            float z=Lerp(.78f,2.47f,move),x=Lerp(-.52f,-1.29f,move);
            Place(new V(x,-.072f*z+.025f,z),Lerp(-39,-63,move),Lerp(9,15,move));
            eye.fieldOfView=Lerp(57,41,move);
        }else if(slot==3){
            float z=8.72f;
            Place(new V(.86f,-.072f*z+.025f,z),Lerp(-39,43,move),-6+8*move);
            eye.fieldOfView=61;
        }else{
            float z=Lerp(41,47,move);
            Place(new V(.24f,-.072f*z+.025f,z),Lerp(-18,6,move),Lerp(0,-3,move));
            eye.fieldOfView=Lerp(62,54,move);
        }
    }
    IEnumerator OvertoneCheck(string folder){
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetProspect")>=0){
            yield return LookOver(folder);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetBuildings")>=0){
            foreach(int street in new[]{7,12,8,30}){
                DirectTravel(street);
                yield return null;
                void Lens(string name,float x,float z,float a,float b,float fov=62){
                    Place(new V(x,-.072f*z+.025f,z),a,b);
                    eye.fieldOfView=fov;Snap(folder,street+name,1568);
                }
                if(street==8){
                    Lens("Side",-2.34f,1.72f,-19,6,49);
                    Lens("Edge",-.71f,3.99f,-97,4,48);
                    continue;
                }
                Lens("Gate",-.42f,-1.14f,2,-6);
                Lens("Door",-.58f,1.61f,64,-1,58);
                Lens("Work",.52f,9.3f,-43,-6);
                Lens("Bridge",-.31f,15,7,-14,68);
                Lens("East",-.76f,24.04f,48,-5);
                Lens("Return",.84f,39.2f,-164,-12);
                Lens("Deck",.04f,40.5f,0,-5);
                Lens("Plaza",.04f,51.5f,0,street==7?-9:-2,66);
                Lens("West",-.14f,50.4f,-37,-5,67);
                Lens("Back",.68f,51.41f,177,-9);
            }
            yield return MeridianPoses(folder);
            Debug.Log("BUILDINGS CHECK True");Application.Quit(0);yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetHearing")>=0){
            yield return Hearing(folder);yield break;
        }
        bool ok=true;
        void Check(bool condition,string label){
            if(!condition){ok=false;Debug.LogError("SCORE FAIL "+label);}
        }
        int behind=0,approaches=0;
        for(int w=1;w<=Worlds;w++){
            DirectTravel(w);
            quiet=0;nightAge=pressure=0;
            sound.AdvanceScore(7);
            Check(sound.StreetSilent,"no incidents on arrival "+w);
            bool calm=w<18||w==23||w==25||w==26||w==27||w==28||w==30;
            float bed=sound.StreetLevel;
            Check(bed>0&&sound.ScoreTest(calm,false),"opening "+w);
            quiet=119;sound.AdvanceScore(.5f);
            Check(sound.ScoreTest(calm,false),"prelude "+w);
            quiet=Grace;nightAge=HuntAge+100;pressure=6;
            sound.AdvanceScore(13);
            Check(sound.SoundDistrict(w),"sources "+w);
            if(w!=11)Check(sound.CheckPassing(ref behind,ref approaches),"reply "+w);
            Check(sound.ScoreTest(w==11,w!=11)&&Abs(bed-sound.StreetLevel)<.00001f,"late "+w);
        }
        Debug.Log($"DISTRICT crossing delays={behind} approaching trios={approaches}");
        Check(behind>=10&&approaches>=5,"sound transitions");
        Debug.Log("SCORE ROUTES "+Worlds+" ok="+ok);
        DirectTravel(8);quiet=0;nightAge=pressure=0;
        ReceiverView(8,.92f);
        yield return null;
        sound.AdvanceScore(5);
        Check(sound.DisplayCenter.sqrMagnitude>1,"screen found");
        Snap(folder,"Clear",1440);
        quiet=Grace;nightAge=StalkAge;pressure=0;sound.AdvanceScore(6);
        Check(sound.Transitional,"both tracks overlap");
        aero.GetComponent<Brook>().SetTime(Time.timeSinceLevelLoad);
        Snap(folder,"Tuning",1440);
        nightAge=HuntAge+100;pressure=6;sound.AdvanceScore(11);
        var aquarium=aero.GetComponent<Brook>();
        aquarium.SetTime(Time.timeSinceLevelLoad);
        for(int k=0;k<3;k++){
            var fish=aquarium.fish[k];
            float z=fish.parent.parent.InverseTransformPoint(fish.position).z;
            Check(z>.303f&&z<.344f&&fish.parent.localScale.z<.06f,"fish behind glass");
        }
        Snap(folder,"Snow",1440);
        Check(sound.SignalTest(false),"snow and monitor noise");
        Check(sound.Directions(),"spatial points");
        trailing=true;sound.AdvanceScore(.42f);
        Check(sound.GivesWay,"quiet for steps");
        trailing=false;sound.AdvanceScore(2);
        Check(!sound.GivesWay,"recovers");
        DirectTravel(StreetIndex.Paris);
        ReceiverView(StreetIndex.Paris,1);
        yield return null;
        sound.AdvanceScore(2.2f);
        Check(sound.SignalTest(true)&&aquarium.channelLoss==0,"Paris radio");
        Snap(folder,"Radio",1440);
        Place(new V(0,-1.42f,20),0,0);
        sound.AdvanceScore(.75f);
        Check(sound.FarReceiver,"radio out of earshot");
        sound.ToggleMute();Check(sound.SpatialMute,"mute");
        sound.ToggleMute();Check(!sound.SpatialMute,"unmute");
        sound.SetLevel(true,0);sound.AdvanceScore(.25f);
        Check(sound.ScoreOff,"air slider zero");sound.SetLevel(true,.45f);
        DirectTravel(11);sound.AdvanceScore(8);
        Check(sound.ScoreTest(true,false),"refuge");
        DirectTravel(8);nightAge=HuntAge+100;quiet=Grace;
        sound.AdvanceScore(10);quiet=0;nightAge=0;sound.AdvanceScore(.1f);
        Check(sound.ClearNight,"death");
        quiet=Grace;nightAge=HuntAge+100;sound.AdvanceScore(10);
        for(int k=0;k<10;k++)TapTab(40+k*.18);
        TickFall(1.8f);sound.AdvanceScore(1);
        Check(World==Unlisted&&sound.StreetSilent&&sound.ScoreTest(false,false),"unlisted");
        Debug.Log("OVERTONE CHECK "+ok);
        Application.Quit(ok?0:24);
    }

    IEnumerator Hearing(string folder){
        const int width=1152,height=648,fps=30;
        bool tour=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetMeridian")>=0;
        int duration=tour?64:50;
        Time.captureFramerate=fps;
        sound.enabled=false;eye.enabled=false;
        int rate=AudioSettings.outputSampleRate;
        Debug.Log($"SCORE CAPTURE {rate} {AudioSettings.speakerMode} renderer {AudioRenderer.Start()}");
        var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var frame=new Texture2D(width,height,TextureFormat.RGB24,false);
        var saved=RenderTexture.active;
        int written=0;
        using(var mix=new BinaryWriter(File.Create(Path.Combine(folder,"Street.f32")))){
            for(int i=0;i<duration*fps;i++){
                if(tour)MeridianScene(i/(float)fps);
                else{
                    int slot=i<8*fps?StreetIndex.Sunrise:i<21*fps?StreetIndex.Paris:i<36*fps?8:3;
                    float t=i/(float)fps-(slot==3?36:slot==8?21:slot==StreetIndex.Paris?8:0);
                    if(World!=slot){
                        if(slot!=3){quiet=0;nightAge=pressure=0;}
                        DirectTravel(slot);
                    }
                    if(slot!=StreetIndex.Sunrise&&t>2.15f){quiet=Grace;nightAge=HuntAge+100;pressure=5;}
                    ReceiverView(slot,SmoothStep(0,1,t/(slot==3?14:slot==8?15:slot==StreetIndex.Paris?13:8)));
                }
                sound.AdvanceScore(1f/fps);
                yield return null;
                eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
                frame.ReadPixels(new Rect(0,0,width,height),0,0,false);
                File.WriteAllBytes(Path.Combine(folder,i.ToString("0000")+".jpg"),frame.EncodeToJPG(94));
                RenderTexture.active=saved;eye.targetTexture=null;
                int n=AudioRenderer.GetSampleCountForCaptureFrame();
                if(n<=0){Debug.LogError("SCORE FAIL no capture samples");Application.Quit(38);yield break;}
                using(var pcm=new NativeArray<float>(n*2,Allocator.Temp)){
                    if(!AudioRenderer.Render(pcm)){Debug.LogError("SCORE FAIL renderer");Application.Quit(39);yield break;}
                    for(int k=0;k<pcm.Length;k++)mix.Write(pcm[k]);
                    written+=n;
                }
                if(i%90==0)Debug.Log($"SCORE FRAME {i} samples={written}");
            }
        }
        AudioRenderer.Stop();Destroy(frame);RenderTexture.ReleaseTemporary(rt);
        bool ok=Abs(written-duration*rate)<rate*.1f;
        Debug.Log($"SCORE MOVIE CHECK {ok} samples={written} rate={rate}");
        Application.Quit(ok?0:25);
    }
}

public partial class SummerSound {
    internal V DisplayCenter=>monitor;
    internal float StreetLevel=>decks[active].volume;
    internal bool SpatialMute=>incident.mute&&System.Array.TrueForAll(room,a=>a.source.mute);
    internal bool StreetSilent=>lastSeat==-1&&System.Array.TrueForAll(room,a=>a.source.volume==0);
    internal bool SoundDistrict(int slot){
        if(slot==11)return StreetSilent&&venues[slot]==null;
        if(venues[slot]==null||venues[slot].Length<5)return false;
        int count=events,peak=0;
        for(int j=0;j<680;j++){
            StreetVoices(.05f,false);
            int live=0;
            foreach(var v in room)if(v.index>=0){
                live++;
                if(v.source.clip==null||(v.source.transform.position-venues[slot][v.index].p).sqrMagnitude>.0002f)return false;
            }
            peak=Max(peak,live);
        }
        Debug.Log($"DISTRICT {slot} events={events-count} concurrent={peak} seats={venues[slot].Length}");
        return events>count&&peak>0;
    }
    internal bool CheckPassing(ref int behind,ref int approaches){
        var set=venues[world];
        V here=transform.position;
        bool valid=true;
        StopStreet();
        // Walk downhill, wait, walk back. Validate real delays and measure
        // decreasing range on all three sounds, including edge-of-street cases.
        int before=events,pending=-1;
        float gap=0;
        for(int j=0;j<1480;j++){
            float z=Min(50,-9+.2f*Min(j,1479-j));
            transform.position=new V(0,-.072f*z+.025f,z);
            int reserved=incoming;
            StreetVoices(.05f,false);
            if(passed>=0){
                if(pending<0){pending=passed;gap=0;}
                gap+=.05f;
            }
            if(events==before)continue;
            if(pending>=0){
                if(lastSeat!=pending||gap<.44f||gap>1.6f)valid=false;
                pending=-1;behind++;
            }
            if(reserved>=0&&stillFor>1.5f){
                if(lastSeat!=reserved||V.Distance(ears.position,set[lastSeat].p)>=V.Distance(ears.position,set[penultimate].p))valid=false;
                if(incoming<0)approaches++;
            }
            before=events;
        }
        transform.position=here;
        StopStreet();
        return valid;
    }
    internal bool ScoreOff=>System.Array.TrueForAll(room,a=>a.source.volume==0)&&nocturne.volume==0&&receiver.volume==0&&incident.volume==0&&melodies[lead].volume==0;
    internal bool ClearNight=>nocturne.volume==0&&signalDrop==0&&incident.clip==null&&receiver.volume==0;
    internal bool GivesWay=>listen<.4f;
    internal bool Transitional=>melodies[lead].volume>.0001f&&nocturne.volume>.0001f;
    internal bool FarReceiver=>receiver.volume==0&&radio.volume==0;
    internal bool ScoreTest(bool calm,bool late){
        bool opening=Max(melodies[0].volume,melodies[1].volume)>.00003f;
        return opening==calm&&(late?nocturne.volume>.0001f:ClearNight);
    }
    internal bool SignalTest(bool paris){
        var block=new MaterialPropertyBlock();
        glass.GetPropertyBlock(block);
        Debug.Log($"SCORE SIGNAL world={world} loss={signalDrop:F2} level={receiver.volume:F5} pan={receiver.panStereo:F3} radio={radio.volume:F5} panel={block.GetVector(SnowId).x:F2}");
        return signalDrop>.74f&&receiver.volume>.001f&&
            (paris?block.GetVector(SnowId).x==0&&radio.volume<receiver.volume:block.GetVector(SnowId).x>.74f);
    }
    internal bool Directions(){
        int mask=0;
        for(int i=0;i<32;i++){
            int previous=previousNoise;
            CastNoise(1);
            mask|=1<<quadrant;
            if(previous==previousNoise||incident.spatialBlend!=1)return false;
        }
        V here=incident.transform.position;
        var before=transform.position;
        transform.position+=V.forward;Mix(.04f);
        bool held=(here-incident.transform.position).sqrMagnitude<.0001f;
        transform.position=before;
        Debug.Log($"SCORE SPACE quadrants={mask} held={held}");
        return mask==15&&held;
    }
    internal void AdvanceScore(float duration){
        for(float s=0;s<duration-.0001f;s+=.05f)Mix(Min(.05f,duration-s));
    }
}
