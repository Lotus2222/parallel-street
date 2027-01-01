using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Walk {
    // -streetProof <folder> -streetSoldier. Exercise the same pointer handlers
    // as B, including cancellation, release over an occupied slot and removal.
    IEnumerator SoldierProof(string path){
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;
        PrepareMaskFixture();
        int errors=0;
        void Check(bool ok,string note){
            Debug.Log("SOLDIER "+(ok?"PASS ":"FAIL ")+note);
            if(!ok)errors++;
        }
        void Grab(int from,int to,bool capture=false){
            Vector2 a=CellBox(from).center,b=to<0?new Vector2(621,76):CellBox(to).center;
            InventoryPointer(a,true,true,false);
            InventoryPointer(b,false,true,false);
            if(capture)Snap(path,"Drag",1600);
            InventoryPointer(b,false,false,true);
        }
        const float dt=1f/60;
        double now=21;
        void Move(V direction,int steps,bool run=false,bool crouch=false,bool leap=false){
            for(int i=0;i<steps;i++){
                var old=transform.position;
                Advance(direction,run,leap&&i==0,dt,crouch);
                SoldierPose((transform.position-old)/dt,dt);
                now+=dt;
                WristKeys(now,0,false);HandleCargoKeys(dt,false,false,false,false);WristFrame(now,dt);
            }
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-soleFilm")>=0){
            Time.captureFramerate=30;
            const int width=1280,h=720;
            var film=RenderTexture.GetTemporary(width,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var shot=new Texture2D(width,h,TextureFormat.RGB24,false);
            var active=RenderTexture.active;
            eye.targetTexture=film;
            DirectTravel(4);ClearPassage();Place(new V(.63f,-.072f*23+.02f,23),0,81);
            Move(V.zero,45);
            for(int frame=0;frame<300;frame++){
                if(frame==155){
                    SetParcel(Receiver,Where.Left);SetParcel(Magazine,Where.Hand);RefreshCargo();FinishHandling();
                    Move(V.zero,48);
                }
                if(frame==225){
                    cargo=NewCargo();RefreshCargo();CancelHandling();
                    DirectTravel(StreetIndex.Portico);ClearPassage();
                    float sunny=Q.LookRotation(SunAngle(StreetIndex.Portico)*V.forward).eulerAngles.y;
                    Place(new V(1.05f,-.072f*16+.02f,16),sunny-28,32);Move(V.zero,52);
                }
                var direction=frame>=14&&frame<76?V.forward:frame>=94&&frame<127?V.back:
                    frame>=240&&frame<275?V.forward:V.zero;
                if(frame<225)pitch=Mathf.SmoothStep(75,86,frame/29f);
                eye.transform.localRotation=Q.Euler(pitch,yaw,0);
                Move(direction,2,false,frame>=172&&frame<204,frame==132);
                yield return null;
                eye.Render();RenderTexture.active=film;
                shot.ReadPixels(new Rect(0,0,width,h),0,0,false);
                File.WriteAllBytes(Path.Combine(path,"Step"+frame.ToString("D3")+".jpg"),shot.EncodeToJPG(96));
                RenderTexture.active=active;
            }
            eye.targetTexture=null;RenderTexture.ReleaseTemporary(film);Destroy(shot);
            Debug.Log("SOLE FILM 300");Application.Quit();yield break;
        }
        void Record(RenderTexture rt,string name){
            var last=RenderTexture.active;RenderTexture.active=rt;
            var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
            tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();
            if(name=="Reflected"){
                var pixels=tex.GetPixels32();
                int lo=255,hi=0;
                for(int i=0;i<pixels.Length;i+=173){lo=Mathf.Min(lo,pixels[i].g);hi=Mathf.Max(hi,pixels[i].g);}
                Check(hi-lo>30,"wet mirror contains scene colour");
            }
            File.WriteAllBytes(Path.Combine(path,name+".png"),tex.EncodeToPNG());
            RenderTexture.active=last;Destroy(tex);
        }
        Check((eye.cullingMask&SoldierBit)==0&&soldierShadow.shadowCastingMode==ShadowCastingMode.ShadowsOnly&&
            soldierMirror.shadowCastingMode==ShadowCastingMode.Off,"eye isolated from both skins");
        Check(soldierMirror.sharedMesh==uniforms[0]&&uniforms[1].boneWeights.Length==uniforms[1].vertexCount,"both meshes bound");
        Check((eye.cullingMask&LegsBit)!=0&&legs[0].enabled&&!legs[1].enabled&&
            legs[0].bones.Length==9&&legs[0].bones[4]!=soldierMirror.bones[6]&&legs[0].shadowCastingMode==ShadowCastingMode.Off&&
            (StreetReflection.Layers(eye.cullingMask)&LegsBit)==0,"independent nine-joint lower body, no double casting");
        DirectTravel(StreetIndex.Bastion);ClearPassage();Place(start,angle.y,angle.x);
        OpenInventory();
        Check(studioImage&&studioSkins[0]&&studioSkins[1]&&maskArt&&gloveArt,"live studio and slot images");
        Snap(path,"Empty",1600);CloseSettings(false);
        var home=respirator.item.position;
        V at=home-V.forward*.81f;at.y=-.072f*at.z+.024f;
        var look=Q.LookRotation(home-(at+V.up*height)).eulerAngles;
        Place(at,look.y,Mathf.DeltaAngle(0,look.x));Physics.SyncTransforms();
        Move(V.zero,8);
        Check(LooseItemKeys(true,false)&&CarryingMask,"pick up in Bastion");
        for(int i=0;i<45;i++){AdvanceMask(dt);WristFrame(now+=dt,dt);}
        OpenInventory();
        Grab(RightCell,0);Check(AtCell(0)==FilterSlot,"hand to pack");
        Grab(0,-1);Check(AtCell(0)==FilterSlot&&!MaskWorn,"cancel outside");
        Snap(path,"Inventory",1920);Snap(path,"Small",960);Snap(path,"Classic",1024,768);
        InventoryPointer(CellBox(FaceCell).center,true,true,false);
        InventoryPointer(CellBox(FaceCell).center,false,false,true);
        Check(!MaskWorn&&AtCell(0)==FilterSlot,"click does not assign");
        Grab(0,FaceCell,true);
        Check(MaskWorn&&inventoryOpen&&!legs[0].enabled&&legs[1].enabled&&soldierMirror.enabled&&soldierShadow.enabled&&
              !mirrors[0].enabled&&!shadows[0].enabled&&AtCell(0)<0&&AtCell(FaceCell)==FilterSlot&&
              soldierShadow.sharedMesh==uniforms[1]&&soldierMirror.sharedMesh==uniforms[1]&&
              !respirator.item.gameObject.activeSelf&&maskAmount==0&&offAmount==0,"instant swap, no loose prop");
        yield return null;PaintPortrait(0);Snap(path,"Equipped",1920);
        var helmet=studioSkins[1].bones[2];var feet=studioSkins[1].bones[6];
        var before=helmet.position;var sole=feet.position;
        yield return null;PaintPortrait(.91f);Snap(path,"Breathe",1920);
        Check((helmet.position-before).magnitude>.003f&&(feet.position-sole).magnitude<.0001f,"breathing with planted boots");
        Grab(FaceCell,7);Check(!MaskWorn&&AtCell(7)==FilterSlot&&soldierMirror.sharedMesh==uniforms[0]&&
            soldierShadow.sharedMesh==uniforms[0],"reverse drag");
        InventoryPointer(featuredItem.center,true,true,false);
        InventoryPointer(CellBox(LeftCell).center,false,false,true);
        Check(LeftItem==FilterSlot,"drag large preview into hand");Grab(LeftCell,FaceCell);
        Check(MaskWorn&&LeftItem<0,"equip directly from left");
        CloseSettings(false);
        DirectTravel(4);ClearPassage();Check(!MaskWorn&&maskPiece.world==StreetIndex.Bastion&&
            maskPiece.place==Where.Pavement,"no bypass of basket");
        Place(new V(.6f,-.072f*24+.02f,24),0,84);Move(V.zero,25);yield return null;
        Snap(path,"WetStreet",1600);
        var reflection=Shader.GetGlobalTexture("_WetImage") as RenderTexture;
        Check(reflection&&reflection.IsCreated(),"wet pavement mirror");
        if(reflection)Record(reflection,"Reflected");
        Check(!waterActive&&fieldHands&&fieldHands.gameObject.activeSelf,"no standing splash, wrists linked");
        Move(V.forward,28);yield return null;Snap(path,"Stride",1440);
        Move(V.forward,23);yield return null;Snap(path,"Splash",1600);
        Check((legs[0].bones[4].position-soldierMirror.bones[6].position).magnitude<.001f&&
              (legs[0].bones[8].position-soldierMirror.bones[13].position).magnitude<.001f,
            "both ankles agree with real projection to 1mm");
        Check(waterActive&&waterNext>=2,"alternating wet footfalls");
        Move(V.forward,9);yield return null;Snap(path,"Next",1360);
        Move(V.zero,76);Check(!waterActive,"water settles");
        Move(V.back,38);yield return null;Snap(path,"Reverse",1280);
        Check(waterActive,"backwards footfall");
        Move(V.zero,72);
        Move(V.zero,13,false,false,true);Check(jumping&&!waterActive,"no airborne splash");
        Move(V.zero,28);yield return null;Snap(path,"Land",1280);
        Check(waterActive&&!jumping,"landing in puddle");
        SetParcel(Receiver,Where.Left);SetParcel(Magazine,Where.Hand);RefreshCargo();FinishHandling();
        Move(V.zero,55);yield return null;
        Snap(path,"WetCarry",1600);
        Check(LeftItem==Receiver&&Held==Magazine&&fieldSlots[StreetSidearm.Frame]&&fieldSlots[StreetSidearm.Mag]&&
            fieldSlots[StreetSidearm.Frame].gameObject.activeInHierarchy&&fieldSlots[StreetSidearm.Mag].gameObject.activeInHierarchy,
            "left receiver and right magazine share the active wrist pose");
        Move(V.zero,32,false,true);yield return null;Snap(path,"WetLow",1280);
        Move(V.zero,32);
        var localEye=eye.transform.localPosition;var rotation=eye.transform.localRotation;
        int mask=eye.cullingMask;
        eye.cullingMask=StreetReflection.Layers(mask);
        eye.transform.localPosition=new V(.67f,1.23f,3.9f);
        eye.transform.LookAt(transform.position+V.down*.1f);
        wrist.Show(false);
        yield return null;Snap(path,"WetSide",1600);
        eye.transform.localPosition=localEye;eye.transform.localRotation=rotation;eye.cullingMask=mask;
        wrist.Show(true);
        cargo=NewCargo();RefreshCargo();CancelHandling();
        yield return null;
        DirectTravel(1);ClearPassage();
        float turn=Q.LookRotation(SunAngle(1)*V.forward).eulerAngles.y;
        Place(new V(0,-.072f*12+.02f,12),turn,55);Move(V.zero,20);yield return null;
        Snap(path,"Shadow",1600);
        Check(!waterActive,"dry world cleared splashes");
        Place(new V(.36f,-.072f*12+.02f,12),turn+22,85);Move(V.zero,20);yield return null;
        Snap(path,"Boots",1440);
        Place(new V(-1,-.072f*5+.02f,5),turn,53);Move(V.zero,20);yield return null;
        Snap(path,"Daylight",1600);
        DirectTravel(StreetIndex.Portico);ClearPassage();
        float arcade=Q.LookRotation(SunAngle(StreetIndex.Portico)*V.forward).eulerAngles.y;
        Place(new V(1.05f,-.072f*16+.02f,16),arcade-27,32);Move(V.zero,20);yield return null;Snap(path,"Arcade",1360);
        Place(new V(1.05f,-.072f*16+.02f,16),arcade-32,29);SetParcel(Receiver,Where.Left);SetParcel(Magazine,Where.Hand);RefreshCargo();FinishHandling();
        Move(V.zero,55);yield return null;Snap(path,"Orange",1600);
        cargo=NewCargo();RefreshCargo();CancelHandling();
        DirectTravel(1);ClearPassage();
        var cam=new GameObject("Uniform proof").AddComponent<Camera>();
        cam.enabled=false;cam.cullingMask=SoldierBit;cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.23f,.275f,.32f);cam.fieldOfView=34;
        cam.targetTexture=RenderTexture.GetTemporary(600,900,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        void Observe(string label){
            V centre=transform.position+V.up*.91f;
            cam.transform.position=centre+soldierRoot.rotation*new V(1.87f,.28f,2.94f);
            cam.transform.LookAt(centre);cam.Render();Record(cam.targetTexture,label);
        }
        Place(new V(0,-.072f*12+.02f,12),0,0);Move(V.zero,24);yield return null;Observe("Idle");
        SetParcel(Receiver,Where.Left);SetParcel(Magazine,Where.Hand);RefreshCargo();FinishHandling();
        Move(V.zero,48);yield return null;Observe("Carry");
        Place(new V(0,-.072f*12+.02f,12),turn+22,48);Move(V.zero,20);yield return null;Snap(path,"SunCarry",1600);
        cargo=NewCargo();RefreshCargo();CancelHandling();
        Place(new V(0,-.072f*12+.02f,12),0,0);Move(V.zero,47);
        Move(V.forward,26);yield return null;Observe("Walk");
        Move(V.zero,6);Check(velocity.magnitude<.01f,"ground stop in 100 ms");
        Move(V.right,13);yield return null;Observe("Strafe");Move(V.left,5);
        Check(velocity.x<0,"counter-strafe");
        Move(V.forward,24,true);yield return null;Observe("Run");
        Move(V.zero,32,false,true);yield return null;Observe("Crouch");
        Move(V.zero,35);Move(V.forward,11,false,false,true);yield return null;Observe("Jump");
        Check(jumping,"jump");Move(V.zero,51);Check(!jumping,"touchdown");
        MoveEntry(FilterSlot,Where.Pack);AssignItem(FilterSlot,Where.Worn);yield return null;Observe("Covered");
        DirectTravel(4);ClearPassage();
        Place(new V(.6f,-.072f*23+.02f,23),0,86);Move(V.zero,30);
        int contacts=0,anchorError=0;float gap=0,drift=0;
        var viewJoints=legs[0].bones;var fieldJoints=soldierMirror.bones;
        for(int frame=0;frame<195;frame++){
            int last=sound.ShoeContacts;
            Move(frame<92?V.forward:frame<114?V.zero:V.back,1,frame>=38&&frame<86);
            for(int i=0;i<2;i++){
                var a=viewJoints[i==0?8:4];
                var b=fieldJoints[i==0?13:6];
                drift=Mathf.Max(drift,(a.position-b.position).magnitude);
            }
            if(last!=sound.ShoeContacts){
                contacts++;
                int foot=sound.FootPhase>=Mathf.PI?0:1;
                gap=Mathf.Max(gap,Mathf.Min(padHeels[foot].w,padToes[foot].w));
                if(!soldierRig.strike[foot])anchorError++;
            }
        }
        Debug.Log($"BOOT CONTACTS {contacts} gap {gap:F4} drift {drift:F6} unmatched {anchorError}");
        Check(contacts>5&&drift<.001f&&gap<.01f&&anchorError==0,"walk/run/reverse contacts match wrists, sound and both ankle rigs");
        // A squat at maximum pitch with the alternate uniform must keep
        // the same foot anchors even with the wide-angle lens.
        MoveEntry(FilterSlot,Where.Pack);AssignItem(FilterSlot,Where.Worn);
        Place(new V(.6f,-.072f*24+.02f,24),180,87);Move(V.zero,45,false,true);
        float originalFov=eye.fieldOfView;eye.fieldOfView=85;
        yield return null;Snap(path,"Wide",1280);eye.fieldOfView=originalFov;
        Check(legs[1].enabled&&!legs[0].enabled&&
            (legs[1].bones[4].position-soldierMirror.bones[6].position).magnitude<.001f,"masked legs during deep crouch");
        var target=cam.targetTexture;cam.targetTexture=null;RenderTexture.ReleaseTemporary(target);Destroy(cam.gameObject);
        Debug.Log("SOLDIER CHECK errors="+errors);Application.Quit(errors==0?0:2);
    }
}
