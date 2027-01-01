using UnityEngine;
using System.Collections;

public partial class Walk
{
    // Run the actual controller and menu on the standalone player's graphics device.
    IEnumerator CheckCrossings(string path){
        bool ok=Worlds>=StreetIndex.Sunshower&&StreetIndex.Catalogue(StreetIndex.Sunshower)==35&&StreetIndex.Catalogue(StreetIndex.Sunrise)==34&&StreetIndex.Catalogue(StreetIndex.Futuro)==31&&StreetIndex.Catalogue(StreetIndex.Moor)==33&&StreetIndex.Catalogue(StreetIndex.Portico)==26&&StreetIndex.Catalogue(StreetIndex.Haifeng)==32&&StreetIndex.Catalogue(StreetIndex.Zone)==30&&StreetIndex.Catalogue(StreetIndex.Empire)==29&&StreetIndex.Total==Worlds&&earthCodes.Length==Worlds;
        var addresses=new System.Collections.Generic.HashSet<string>();
        bool named=StreetIndex.At(2)==3&&StreetIndex.At(Worlds)==StreetIndex.Spore&&EarthCode(StreetIndex.Spore)=="earth-1967"&&EarthCode(3)=="earth-1922"&&EarthCode(8)=="earth-2000"&&
                   EarthCode(StreetIndex.Portico)=="earth-156"&&MenuSubtitle!=UnlistedAddress;
        foreach(var code in earthCodes){
            named&=System.Text.RegularExpressions.Regex.IsMatch(code,@"\Aearth-[0-9]+\z")&&
                   code!=UnlistedAddress&&addresses.Add(code);
        }
        ok&=named&&!addresses.Contains("earth-317");
        int lastCard=StreetIndex.At(Worlds);
        ok&=StreetIndex.Step(1)==3&&StreetIndex.Step(3,-1)==1&&
            StreetIndex.Step(StreetIndex.Matera)==lastCard&&StreetIndex.Step(lastCard)==1&&
            StreetIndex.Step(1,-1)==lastCard&&StreetIndex.Step(lastCard,-1)==StreetIndex.Matera;
        for(int rank=2;rank<Worlds;rank++)
            ok&=StreetIndex.At(rank)==rank+1&&StreetIndex.Position(rank+1)==rank;
        Debug.Log($"EARTH CHECK {named} unique={addresses.Count}");
        for(int k=0;k<10;k++){
            ok&=TravelSlot(k,false)==0&&TravelSlot(k,true)==0;
            ok&=KeyName(1+k)==string.Empty&&KeyName(13+k)==string.Empty;
        }
        for(int k=10;k<12;k++){
            string key=k==10?"−":"=";
            ok&=TravelSlot(k,false)==k+1&&TravelSlot(k,true)==13+k;
            ok&=KeyName(1+k)==key&&KeyName(13+k)=="Ctrl + "+key;
        }
        for(int w=1;w<=Worlds;w++){
            RevealCard(w);
            ok&=PickZone(Zone(w).center)==w;
            foreach(int dir in new[]{-1,1}){
                int next=VerticalCard(w,dir);
                ok&=next>=1&&next<=Worlds&&VerticalCard(next,-dir)==w&&((StreetIndex.Position(w)-1)%columns==(StreetIndex.Position(next)-1)%columns);
            }
        }
        for(int w=1;w<=Worlds;w++)ok&=VerticalCard(StreetIndex.At(w),1)==StreetIndex.At(w+columns<=Worlds?w+columns:1+(w-1)%columns);
        ok&=Zone(lastCard).yMax<=cardWindow.yMax&&cardWindow.yMax<Zone(goButton).yMin;
        ok&=PickZone(Zone(1).center)!=1&&PickZone(track.center)==scrollBar;
        ok&=TravelSlot(12,true)==25&&TravelSlot(12,false)==0&&KeyName(25)=="Ctrl + [";
        ok&=TravelSlot(17,true)==StreetIndex.Gorge&&TravelSlot(17,false)==0&&KeyName(StreetIndex.Gorge)=="Ctrl + '"&&EarthCode(StreetIndex.Gorge)=="earth-175";
        ok&=TravelSlot(18,true)==StreetIndex.Arles&&TravelSlot(18,false)==0&&KeyName(StreetIndex.Arles)=="Ctrl + ,"&&EarthCode(StreetIndex.Arles)=="earth-1888";
        ok&=TravelSlot(19,true)==StreetIndex.Matera&&TravelSlot(19,false)==0&&KeyName(StreetIndex.Matera)=="Ctrl + ."&&EarthCode(StreetIndex.Matera)=="earth-1964";
        ok&=TravelSlot(16,true)==StreetIndex.Expressionism&&TravelSlot(16,false)==0&&KeyName(StreetIndex.Expressionism)=="Ctrl + ;"&&EarthCode(StreetIndex.Expressionism)=="earth-1920";
        ok&=TravelSlot(15,true)==StreetIndex.Shambhala&&TravelSlot(15,false)==0&&KeyName(StreetIndex.Shambhala)=="Ctrl + /"&&EarthCode(StreetIndex.Shambhala)=="earth-108";
        ok&=TravelSlot(14,true)==StreetIndex.Sunshower&&TravelSlot(14,false)==0&&KeyName(StreetIndex.Sunshower)=="Ctrl + \\"&&EarthCode(StreetIndex.Sunshower)=="earth-42";
        ok&=TravelSlot(13,true)==26&&TravelSlot(13,false)==0&&KeyName(26)=="Ctrl + ]"&&EarthCode(26)=="earth-1872";
        Debug.Log("SLOTS CHECK "+ok+" slots="+Worlds);
        void Click(int target){
            if(target>=1&&target<=Worlds)RevealCard(target);
            var point=Zone(target).center;
            PickerInput(point,0,true,true,false,1/60f);
            PickerInput(point,0,false,false,true,1/60f);
        }
        void Shot(string file)=>Snap(path,file,Screen.width);
        var position=transform.position;
        int here=World;
        var rotation=eye.transform.rotation;
        OpenSettings();
        yield return null;
        Shot("Current");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetPickerFilm")>=0){
            yield return PickerFilm(path);
            Application.Quit();yield break;
        }
        ok&=PickZone(Zone(here).center)==here;
        SetScroll(0);
        var top=Zone(1).center;
        PickerInput(top,-1,false,false,false,1/60f);
        ok&=menuScroll>0&&menuScroll<RowPitch&&selected==here;
        Snap(path,"Partial",1440);
        for(int i=0;i<36;i++)PickerInput(top,0,false,false,false,1/60f);
        ok&=menuScroll==RowPitch&&PickZone(top)==StreetIndex.At(columns+1)&&PickZone(Zone(1).center)!=1;
        var grip=new Vector2(track.center.x,ThumbTop+ThumbHeight*.42f);
        PickerInput(grip,0,true,true,false,1/60f);
        ok&=Mathf.Abs(menuScroll-RowPitch)<.01f;
        PickerInput(new Vector2(grip.x,track.yMax+80),0,false,true,false,1/60f);
        ok&=menuScroll==ScrollLimit&&PickZone(Zone(lastCard).center)==lastCard;
        PickerInput(new Vector2(top.x,track.yMax+80),0,false,false,true,1/60f);
        ok&=selected==here&&mouseDown==-1;
        Snap(path,"Bottom",1440);
        Snap(path,"Wide",2100,900);
        Snap(path,"Classic",1280,960);
        var startTrack=new Vector2(track.center.x,track.y+2);
        PickerInput(startTrack,0,true,true,false,1/60f);
        PickerInput(startTrack,0,false,false,true,1/60f);
        ok&=menuScroll==0&&selected==here;
        SetScroll(CardHeight*.55f);
        ok&=PickZone(new Vector2(top.x,cardWindow.yMin-1))!=1
            &&PickZone(new Vector2(top.x,cardWindow.yMin+12))==1
            &&PickZone(new Vector2(top.x,cardWindow.yMax+1))!=StreetIndex.At(visibleRows*columns+1);
        Snap(path,"Clipped",1440);
        Press(lastCard);
        ok&=selected==lastCard&&menuScroll==ScrollLimit;
        Press(1);
        ok&=selected==1&&menuScroll==0;
        Debug.Log("SCROLL CHECK "+ok+" cards="+Worlds+" limit="+ScrollLimit);
        Click(8);
        yield return null;
        Snap(path,EarthCode(selected),960);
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
            ok&=World==w&&MenuSubtitle==earthCodes[StreetIndex.Position(w)-1];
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
    IEnumerator PickerFilm(string path){
        const float dt=1/60f;
        float grab=0;
        for(int i=0;i<324;i++){
            Vector2 p=cardWindow.center;
            if(i==38)grab=ThumbTop+ThumbHeight*.5f;
            if(i>=38&&i<=112)
                p=new Vector2(track.center.x,Mathf.SmoothStep(grab,track.y+ThumbHeight*.5f,(i-38)/74f));
            if(i==241||i==242)p=Zone(StreetIndex.At(Worlds)).center;
            float wheel=i==143||i==160||i==177||i==194||i==211?-1:0;
            PickerInput(p,wheel,i==38||i==241,(i>=38&&i<112)||i==241,i==112||i==242,dt);
            Snap(path,"Scroll"+i.ToString("D3"),1280);
            yield return null;
        }
        Debug.Log($"PICKER FILM selected={selected} scroll={menuScroll} playing={World}");
        CloseSettings(false);
    }
}
