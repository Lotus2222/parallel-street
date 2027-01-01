using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Walk {
    // Run in an isolated proof player. Use a separate preference key
    // to check serialization across two launches without touching a save.
    IEnumerator LensProof(string path,string[] args){
        int errors=0;
        void Check(bool ok,string what){
            if(!ok)errors++;
            Debug.Log($"LENS {(ok?"PASS":"FAIL")} {what}");
        }
        string key=lensPref+".test."+System.IO.Path.GetFileName(path);
        string before=PlayerPrefs.GetString(lensPref,"");
        void Click(int id,float fraction=.5f){
            var zone=LensZone(id);
            var p=new Vector2(zone.x+zone.width*fraction,zone.center.y);
            Check(LensHit(p)==id,$"hit {id}");
            LensInput(p,true,true,false);LensInput(p,false,false,true);
        }
        if(System.Array.IndexOf(args,"-lensRead")>=0){
            string saved=PlayerPrefs.GetString(key,"");
            ReadLens(saved);
            Check(profiles.comfort&&Lens.flicker&&Lens.dot&&Lens.fov==59&&Lens.motion==2&&Lens.sensitivity==80&&Lens.bob==0&&Lens.zoom==1,"reload comfort");
            Check(profiles.normal.sight==4&&Lens.sight==2,"reload both gun reticles");
            Check(profiles.normal.gunVolume==110&&Lens.gunVolume==145,"reload both gun volumes");
            Check(profiles.normal.fov==68&&profiles.normal.limit==120&&!profiles.normal.sync,"reload standard");
            Check(Abs(eye.fieldOfView-59)<.01f&&QualitySettings.vSyncCount==1,"loaded lens applied");
            if(PlayerPrefs.HasKey(key)){PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
        }else{
            bool write=System.Array.IndexOf(args,"-lensWrite")>=0;
            Check(!profiles.comfort&&Lens.flicker&&!Lens.dot&&Application.targetFrameRate==90&&QualitySettings.vSyncCount==0&&eye.fieldOfView==56,"existing defaults");
            int here=World;var origin=transform.position;var angleBefore=eye.transform.rotation;
            OpenSettings();yield return null;
            Snap(path,"Menu",1600,1000);
            Press(3);
            // Browsing past the selection must survive a round trip to F2.
            RevealCard(Worlds);
            float scrollBeforeLens=menuScroll;
            Check(scrollBeforeLens>0&&PickZone(Zone(Worlds).center)==Worlds,"browse to final row");
            Press(PickZone(Zone(lensButton).center));yield return null;
            Check(lensPage&&settingsOpen&&!lensOnly&&World==here&&selected==3,"nested lens");
            Snap(path,"Classic",1600,1000);
            Check(Lens.sight==0,"precision reticle default");
            var legacy=LensProfile.Defaults(false);
            legacy.Decode("58,100,50,0,0,90,1,0,0");
            Check(legacy.sight==0&&legacy.dot&&!legacy.flicker&&legacy.fov==58,"old lens save");
            legacy.Decode("59,85,55,0,1,90,1,0,0,3");
            Check(legacy.gunVolume==125&&legacy.sight==3&&legacy.fov==59,"old reticle save adopts default gun volume");
            Check(Lens.gunVolume==125&&profiles.gentle.gunVolume==125,"default gun volume");
            Vector2 gain=new Vector2(minBar,LensZone(gunVolumeRow).center.y);
            Check(LensHit(gain)==gunVolumeRow,"gun slider target");
            LensInput(gain,true,true,false);Check(Lens.gunVolume==0,"mute gun");
            gain.x=maxBar;LensInput(gain,false,true,false);Check(Lens.gunVolume==150,"gun volume ceiling");
            gain.x=Lerp(minBar,maxBar,2f/3);
            LensInput(gain,false,false,true);
            Check(Lens.gunVolume==100&&Lens.bob==100&&mouseDown==-1,"original gain independent of bob");
            LensChange(gunVolumeRow,1);LensChange(gunVolumeRow,1);
            Check(Lens.gunVolume==110,"keyboard gun gain");
            for(int n=0;n<sightNames.Length;n++){
                Click(sightRow,(n+.5f)/sightNames.Length);
                Check(Lens.sight==n,"choose reticle "+n);
                Snap(path,"Sight"+n,1600,1000);
            }
            LensChange(sightRow,-1);Check(Lens.sight==4,"previous shape");
            Snap(path,"Small",960);
            Click(capRow,.93f);
            Check(Lens.limit==120&&Application.targetFrameRate==120,"frame cap");
            Click(syncRow);Click(capRow,.08f);
            Check(QualitySettings.vSyncCount==1&&Application.targetFrameRate==-1&&Lens.limit==120,"preserve cap when synced");
            Click(syncRow);
            Check(QualitySettings.vSyncCount==0&&Application.targetFrameRate==120,"resume cap");
            Click(zoomRow,.972f);StreetLens(0,true,.15f);
            Check(eye.fieldOfView==56&&Lens.zoom==2,"disable zoom");
            Click(motionRow,.72f);Check(ForcedMotion>.1f&&ForcedMotion<.4f,"reduced movement");
            Vector2 point=new Vector2(minBar,LensZone(fovRow).center.y);
            LensInput(point,true,true,false);Check(Lens.fov==34,"slider lower bound");
            point.x=1156;LensInput(point,false,true,false);LensInput(point,false,false,true);
            Check(Lens.fov==76&&mouseDown==-1,"slider upper bound");
            RangeSet(fovRow,68);Click(profileRow);
            Check(profiles.comfort&&!Lens.flicker&&Lens.dot&&Lens.bob==0&&Lens.fov==62&&ForcedMotion==0&&Lens.sync,"comfort");
            Check(Abs(LensSpeed/lookSensitivity-.8f)<.001f,"look speed");
            yield return null;
            Snap(path,"Comfort",1920,1080);
            Snap(path,"Wide",2520,1080);
            Snap(path,"Screen",3200,2000);
            Check(LensHit(LensPreviewRect().center)==previewZoom,"click preview image");
            float z=EaseLens(62,62,true,.09f);
            Check(z>50&&z<62,"gradual zoom");
            sampleFovAngle=EaseLens(62,62,true,2);
            Snap(path,"Zoom",1600,1000);
            Click(zoomRow,.51f);Click(dotRow);Check(!Lens.dot&&Lens.zoom==0,"independent edits");
            Click(resetLens);Check(Lens.dot&&Lens.zoom==1&&profiles.normal.fov==68,"reset only active profile");
            Check(Lens.gunVolume==125&&profiles.normal.gunVolume==110,"inactive gun volume preserved");
            lensFocus=syncRow;FocusLens(1);Check(lensFocus==gunVolumeRow,"keyboard skips synced limit");
            LensChange(lensFocus,1);Check(Lens.gunVolume==130,"comfort gun gain");
            Snap(path,"GunVolume",960);
            RangeSet(gunVolumeRow,145);
            FocusLens(1);Check(lensFocus==sightRow,"reticle follows gun slider");
            Check(Lens.sight==0&&profiles.normal.sight==4,"reset active shape");
            LensChange(sightRow,-1);Check(Lens.sight==noSight,"wrap to disabled");
            Click(sightRow,.412f);Check(Lens.sight==2,"comfort ring");
            FocusLens(1);Check(lensFocus==profileRow,"return to start");
            FocusLens(1);LensChange(lensFocus,-1);Check(Lens.fov==61,"keyboard adjustment");
            Click(flickerRow);
            Check(Lens.flicker,"flicker override");
            RangeSet(fovRow,59);Click(backButton);
            Check(!lensPage&&settingsOpen&&selected==3&&World==here&&!lensSample,"back without travel");
            Check(Abs(menuScroll-scrollBeforeLens)<.01f&&PickZone(Zone(Worlds).center)==Worlds,
                "restore scrolled world list after lens settings");
            Press(backButton);
            Check(!settingsOpen&&World==here&&transform.position==origin&&eye.transform.rotation==angleBefore&&!backdrop,"no travel on close");
            Snap(path,"Reference",1600,1000);
            OpenSettings(true);ShowLens(true);yield return null;
            Snap(path,"Shortcut",1280,800);
            Click(profileRow);Check(!profiles.comfort&&Lens.fov==68&&Lens.limit==120&&Lens.zoom==2,"previous profile");
            Click(profileRow);Check(Lens.fov==59&&Lens.dot&&Lens.sync,"return to custom comfort");
            var savedGain=new LensProfile();savedGain.Decode(Lens.Encode());
            Check(savedGain.gunVolume==145&&profiles.normal.gunVolume==110,"independent gain roundtrip");
            Click(goButton);Check(!settingsOpen&&!lensPage&&World==here&&!lensSample,"done without travel");
            if(write){
                Check(!PlayerPrefs.HasKey(key),"clean test key");
                if(!PlayerPrefs.HasKey(key)){PlayerPrefs.SetString(key,profiles.Encode());PlayerPrefs.Save();}
            }
            StreetLens(2,false,.5f);
            Check(targetFov==53&&Lens.fov==59,"temporary wheel");
            DirectTravel(3);Place(start,angle.y,angle.x);Physics.SyncTransforms();
            bool steady=true;float excursion=0;
            for(int j=0;j<75;j++){
                Advance(V.forward,j>=30,false,1f/30);
                steady&=Abs(eye.transform.localPosition.y-height)<.00001f;
            }
            Check(steady&&targetFov==59&&World==3,"still walking and running");
            LensChange(profileRow,-1);
            for(int j=0;j<40;j++){
                Advance(V.forward,false,false,1f/30);
                excursion=Max(excursion,Abs(eye.transform.localPosition.y-height));
            }
            Check(excursion>.002f,"standard bob remains");
            LensChange(profileRow,1);
            for(int j=0;j<10;j++)TapTab(100+j*.18);
            Check(falling,"tenth tap starts");
            bool stable=true;float initial=initialLens;
            int descending=0;
            var facing=eye.transform.localRotation;
            for(int i=0;i<48;i++){
                float previous=eye.transform.localPosition.y;
                TickFall(1f/30);
                float y=eye.transform.localPosition.y;
                if(passedCut&&previous>y+.012f&&y>height)descending++;
                stable&=Abs(eye.fieldOfView-initial)<.01f&&Quaternion.Angle(facing,eye.transform.localRotation)<.1f;
            }
            Check(descending>=20,"visible descent without camera shake");
            Check(stable&&World==Unlisted&&!falling&&Abs(eye.transform.localPosition.y-height)<.001f,"stable hidden landing");
            OpenSettings(true);ShowLens(true);LeaveLens();
            Check(!settingsOpen&&World==Unlisted,"direct page in refuge");
            veilTest=true;quiet=Grace;PrepareVeil();
            for(int n=0;n<2;n++){
                if(n==0){SetPassage(3,1,352);PlaceWatcher(5.7f);BeginRun();}
                else ReachStop(3,false);
                SetBaseLens();
                for(int j=0;j<185&&chapter!=Beat.Torn;j++)CantusFrame();
                Check(chapter==Beat.Torn&&hookGrip==(n==1),"capture variant "+n);
                float heldLens=eye.fieldOfView;var fixedEye=eye.transform.rotation;
                float delta=0,shift=0;
                for(int j=0;j<65&&chapter==Beat.Torn;j++){
                    CantusFrame();
                    delta=Max(delta,Quaternion.Angle(fixedEye,eye.transform.rotation));
                    shift=Max(shift,V.Distance(gripStart,eye.transform.position));
                    if(j==22){yield return null;Snap(path,"Still"+n,1280);}
                }
                Check(delta<.1f&&shift<.004f&&Abs(eye.fieldOfView-heldLens)<.02f,$"steady capture angle={delta:F3} displacement={shift:F4}");
                for(int j=0;j<15&&chapter==Beat.Torn;j++)CantusFrame();
                Check(chapter==Beat.Wait&&targetFov==59&&eye.fieldOfView==59&&quiet==0,"profile on restart");
            }
        }
        Check(before==PlayerPrefs.GetString(lensPref,""),"test did not modify player settings");
        Debug.Log($"LENS CHECK errors={errors}");
        Application.Quit(errors==0?0:2);
    }
}
