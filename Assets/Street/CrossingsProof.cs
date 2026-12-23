using UnityEngine;
using System.Collections;

public partial class Walk
{
    // Run the actual controller and menu on the standalone player's graphics device.
    IEnumerator CheckCrossings(string path){
        bool ok=Worlds==19&&StreetIndex.Total==Worlds&&worldNames.Length==Worlds;
        for(int k=0;k<12;k++){
            ok&=TravelSlot(k,false)==k+1&&TravelSlot(k,true)==(k<StreetIndex.ExtraCount?13+k:0);
        }
        for(int w=1;w<=Worlds;w++){
            ok&=PickZone(Zone(w).center)==w;
            foreach(int dir in new[]{-1,1}){
                int next=VerticalCard(w,dir);
                ok&=next>=1&&next<=Worlds&&MenuRow(next)==(MenuRow(w)+dir+3)%3;
            }
        }
        Debug.Log("SLOTS CHECK "+ok+" slots="+Worlds);
        void Click(int target)=>Press(PickZone(Zone(target).center));
        void Shot(string file)=>Snap(path,file,Screen.width);
        var position=transform.position;
        int here=World;
        var rotation=eye.transform.rotation;
        OpenSettings();
        yield return null;
        Shot("Current");
        Click(2);
        yield return null;
        Shot("Settings");
        Snap(path,"Small",960);
        ok&=selected==2 && World==here && position==transform.position && rotation==eye.transform.rotation;
        foreach(bool silent in new[]{true,false}){
            Click(audioButton);
            var sources=sound.GetComponents<AudioSource>();
            foreach(var s in sources)ok&=s.mute==silent;
            Debug.Log("MUTE CHECK "+ok+" sources="+sources.Length+" silent="+silent);
        }
        Click(backButton);ok&=World==here&&!settingsOpen;
        OpenSettings();Click(2);Click(goButton);
        ok&=World==2&&position==transform.position&&rotation==eye.transform.rotation&&!settingsOpen;
        Debug.Log("MENU CHECK "+ok+" world="+World);
        for(int w=1;w<=Worlds;w++){
            OpenSettings();Click(w);Click(goButton);
            ok&=World==w;
            int season=w<StreetIndex.FirstExtra?0:1+StreetIndex.Style(w);
            ok&=Shader.GetGlobalFloat("_Season")==season;
            ok&=Shader.GetGlobalTexture("_NearMass")==laneOcclusion[w-1]&&
                 Shader.GetGlobalTexture("_FarMass")==courtOcclusion[w-1]&&
                 Shader.GetGlobalTexture("_Opposite")==streetGlass[w-1];
            foreach(int fps in new[]{20,30,60,120}){
                float dt=1f/fps;
                Place(start,0,0);
                for(int i=0;i<fps/2;i++)Advance(Vector3.zero,false,false,dt);
                float baseY=transform.position.y,peak=0;
                for(int i=0;i<fps;i++){
                    Advance(Vector3.zero,false,i==0||i==fps/4||i==fps/3,dt);
                    peak=Mathf.Max(peak,transform.position.y-baseY);
                }
                bool pass=peak>.6f&&peak<.68f&&body.isGrounded&&!jumping&&Mathf.Abs(transform.position.y-baseY)<.04f;
                Debug.Log($"JUMP world={w} fps={fps} height={peak:F3} pass={pass}");
                ok&=pass;
            }
            Place(new Vector3(-.56f,-.072f*50+.025f,50),0,9);
            for(int i=0;i<69;i++)Advance(Vector3.forward,true,i==18,1f/60);
            ok&=body.isGrounded&&!jumping&&transform.position.z>51.3f&&transform.position.z<51.8f;
            if(w==Worlds){
                OpenSettings();Click(1);
                yield return null;
                Shot("AlongTheRail");
                Click(backButton);
            }
        }
        Place(start,0,0);
        for(int i=0;i<55;i++)Advance(Vector3.forward,true,i==42,1f/60);
        var midair=transform.position;
        var rise=gravity;
        OpenSettings();Click(1);
        for(int i=0;i<16;i++)Advance(Vector3.right,false,true,1f/60);
        ok&=midair==transform.position && rise==gravity && jumping && rise>0;
        Click(goButton);
        ok&=midair==transform.position && World==1 && jumping;
        for(int i=0;i<45;i++)Advance(Vector3.forward,true,false,1f/60);
        ok&=transform.position.z>midair.z+2.25f&&body.isGrounded&&!jumping;
        Debug.Log($"CROSSINGS CHECK {ok} end={transform.position} grounded={body.isGrounded}");
        Application.Quit(ok?0:3);
    }
}
