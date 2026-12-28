using UnityEngine;
using V=UnityEngine.Vector3;
using System.Collections;
using static UnityEngine.Mathf;

public partial class Walk {
    // Render the same instant with and without the occupant. This catches
    // an optical false positive even when the centre-depth probe passed.
    int ChangedMask(){
        Color32[] Frame(){
            var prev=RenderTexture.active;var target=eye.targetTexture;
            var rt=RenderTexture.GetTemporary(1280,720,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var tx=new Texture2D(1280,720,TextureFormat.RGBA32,false);
            eye.targetTexture=rt;eye.Render();RenderTexture.active=rt;
            tx.ReadPixels(new Rect(0,0,1280,720),0,0,false);
            var pixels=tx.GetPixels32();Destroy(tx);
            eye.targetTexture=target;RenderTexture.active=prev;
            RenderTexture.ReleaseTemporary(rt);
            return pixels;
        }
        V point=eye.WorldToViewportPoint(puppet.Crown);
        int x=RoundToInt(point.x*1280),y=RoundToInt(point.y*720);
        var image=Frame();
        tenant.gameObject.SetActive(false);
        var empty=Frame();tenant.gameObject.SetActive(true);
        int count=0;
        for(int j=Max(0,y-22);j<=Min(719,y+22);j++)
        for(int i=Max(0,x-22);i<=Min(1279,x+22);i++){
            int k=j*1280+i;var c=image[k];var b=empty[k];
            if(Abs(c.r-b.r)+Abs(c.g-b.g)+Abs(c.b-b.b)>26)count++;
        }
        return count;
    }
    IEnumerator GridProof(string path){
        int errors=0;
        void Check(bool good,string label){
            if(!good)errors++;
            Debug.Log("GRID "+(good?"OK ":"FAIL ")+label);
        }
        veilTest=true;quiet=Grace;PrepareVeil();
        ReadLens("0|57,85,70,0,1,75,1,0|64,65,10,2,2,120,0,1");
        Check(Lens.flicker&&Lens.fov==57&&!profiles.gentle.flicker&&profiles.gentle.fov==64,"previous settings");
        ReadLens(null);
        SetPassage(3,0,611);
        var near=haunts[3].Find(s=>s.window&&Flat(s.foot-transform.position).magnitude<12);
        Check(near.window&&!PaneInRange(near),"close pane rejected");
        visitor=near;chapter=Beat.Ready;timer=.43f;Ready();
        Check(chapter==Beat.Wait&&!tenant.gameObject.activeSelf,"late approach cancels");
        WatchWindow();
        for(int j=0;j<110&&(chapter==Beat.Ready||peeking);j++)CantusFrame();
        bool pane=chapter==Beat.Watch&&visitor.window;
        Check(pane,"real first window "+visitor.foot);
        if(pane){
            eye.transform.rotation=Quaternion.LookRotation(puppet.Crown-eye.transform.position,V.up);
            eye.fieldOfView=32;
            int pixels=ChangedMask();Check(pixels>=25,"visible area "+pixels);
            Snap(path,"Window",1920);
            tenant.gameObject.SetActive(false);Snap(path,"Without",1920);
            tenant.gameObject.SetActive(true);foldAway=1;WatchPose();Snap(path,"Hidden",1920);
            foldAway=0;WatchPose();
            V p=visitor.foot+Direction(transform.position-visitor.foot)*13.9f;
            p.y=Ground.Height(p)+.02f;Place(p,0,-5);
            CantusFrame();Check(chapter==Beat.Leave,"withdraw on approach");
        }
        int attempts=0,ready=0,panes=0,distant=0,deck=0,farWindows=0,deckVisible=0,farSeen=0;
        float nearest=99;bool farShot=false;int clear=0;
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            for(int slot=0;slot<4;slot++){
                SetPassage(w,slot,1052+w*5+slot);nightAge=slot==0?6:137;noticed=slot==0?0:1;
                attempts++;
                if(!ChooseSite())continue;
                ready++;
                float distance=Flat(visitor.foot-transform.position).magnitude;
                bool far=distance>=farRange;
                if(far)distant++;
                if(visitor.window){
                    panes++;nearest=Min(nearest,distance);
                    if(far)farWindows++;
                }
                if(!far&&!beyondRail)continue;
                if(beyondRail)deck++;
                if(!visitor.window&&!beyondRail&&!leaningOut)continue;
                for(int f=0;f<111;f++){
                    if(chapter!=Beat.Ready&&chapter!=Beat.Watch)break;
                    CantusFrame();
                    if(visibleTime>.15f&&(!leaningOut||peekProgress>.98f))break;
                }
                yield return null;
                bool seen=visibleTime>.115f&&chapter==Beat.Watch&&tenant.gameObject.activeSelf;
                int pixels=seen&&far?ChangedMask():0;
                if(seen&&far){
                    farSeen++;
                    if(pixels>=9)clear++;
                    Debug.Log($"DISTANT {w}/{slot} {visitor.place} d={distance:F1} pixels={pixels} pos={visitor.foot}");
                }
                if(beyondRail){
                    Debug.Log($"GRID terrace {w}/{slot} {visitor.place} visible={seen} at {visitor.foot}");
                    if(seen){
                        deckVisible++;
                        if(deckVisible<=3)Snap(path,"Deck"+deckVisible,1920);
                    }
                }
                if(visitor.window&&seen&&!farShot&&pixels>=18&&distance>32&&visitor.foot.z>52){
                    farShot=true;Snap(path,"Distant",1920);
                    eye.transform.rotation=Quaternion.LookRotation(puppet.Crown-eye.transform.position,V.up);
                    eye.fieldOfView=32;Snap(path,"Look",1920);
                    Debug.Log($"GRID framed {w} distance={distance:F1}");
                }
            }
            yield return null;
        }
        Debug.Log($"GRID selections attempts={attempts} chosen={ready} panes={panes} nearest={nearest:F2} far={distant} farSeen={farSeen} drawn={clear} farPanes={farWindows} decks={deck} decksSeen={deckVisible}");
        Check(panes>=8&&nearest>=paneRange&&clear>=20,"far and close boundaries");
        int ledges=0,framed=0;
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            SetPassage(w,2,804+w);nightAge=104;noticed=1;
            V pos=new V(.16f,0,43);
            pos.y=Ground.Height(pos)+.016f;
            Place(pos,1,7);Physics.SyncTransforms();ClearView();VeilRender();
            if(!TryFarDeck()||!beyondRail)continue;
            ledges++;
            for(int i=0;i<90&&chapter==Beat.Watch&&unfold<1;i++)CantusFrame();
            yield return null;
            int area=ChangedMask();
            Debug.Log($"LEDGE {w} {visitor.place} over={overParapet} pixels={area} range={V.Distance(visitor.foot,pos):F1}");
            if(area>=9){
                framed++;
                if(framed<=3)Snap(path,"Parapet"+framed,1920);
            }
            Leave();for(int i=0;i<62&&chapter==Beat.Leave;i++)CantusFrame();
            yield return null;
        }
        Debug.Log($"GRID ledges={ledges} drawn={framed}");
        foreach(int id in new[]{3,4,19,20,23,24}){
            SetPassage(id,0,287);
            Snap(path,"Normal"+id,1440);
            Shader.SetGlobalVector(feedId,new Vector4(9,10,.85f,.51f));
            Snap(path,"Loss"+id,1440);
            RestoreCurrent();yield return null;
        }
        SetPassage(3,0,398);
        nightAge=HuntAge-1;TickCurrent(10);
        Check(lineWorld==0,"early stable");
        nightAge=HuntAge+70;
        int pulses=0;float last=0,peak=0;
        for(int i=0;i<2700;i++){
            TickCurrent(1f/30);
            float amp=Max(line.z,line.w);peak=Max(amp,peak);
            if(last==0&&amp>0)pulses++;
            last=amp;
        }
        Check(peak>.38f&&pulses>=2&&pulses<=14,$"irregular local loss count={pulses} peak={peak:F2}");
        profiles.comfort=true;TickCurrent(.05f);
        Check(lineWorld==0&&Shader.GetGlobalVector(feedId)==Vector4.zero,"comfort");
        profiles.comfort=false;
        foreach(int target in new[]{11,Unlisted}){
            SetPassage(3,0,154);
            for(int j=0;j<270&&line.y==0;j++)TickCurrent(.05f);
            Check(line.y>0,"late enabled");
            DirectTravel(target);TickCurrent(.1f);
            Check(lineWorld==0&&Shader.GetGlobalVector(feedId)==Vector4.zero,"safe "+target);
        }
        Debug.Log($"GRID CHECK errors={errors}");
        Application.Quit(errors==0?0:2);
    }
}
