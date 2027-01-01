using UnityEngine;
using System.Collections;

public partial class Walk
{
    IEnumerator CheckTaps(string path,bool movie){
        bool ok=true;
        void Require(bool condition,string what){
            if(!condition){Debug.LogError("TENTH TAP FAILED "+what);ok=false;}
        }
        void Frame(string name,float x,float z,float dir,float pitchDegrees,float lens=56){
            Place(new Vector3(x,-.072f*z+.027f,z),dir,pitchDegrees);
            eye.fieldOfView=lens;
            Snap(path,name,1920);
        }
        void Sequence(int count,double time,double gap=.205){
            for(int i=0;i<count;i++)TapTab(time+i*gap);
        }
        int initial=World;
        Place(start,angle.y,angle.x);
        for(int i=1;i<=9;i++){
            TapTab(.21*i);
            Require(!falling&&World==StreetIndex.Step(initial,i),"first nine "+i);
        }
        int source=World;
        if(movie){
            Time.captureFramerate=30;
            for(int frame=0;frame<24;frame++){
                Snap(path,"Drop"+frame.ToString("D3"),1600);
                yield return null;
            }
        }else Snap(path,"Before",1600);
        TapTab(2.10);
        Require(falling&&taps==0&&returnTo==source,"tenth tap");
        for(int i=0;i<48;i++){
            TickFall(1f/30);
            if(i==16)TapTab(2.62);
            if(movie){Snap(path,"Drop"+(24+i).ToString("D3"),1600);yield return null;}
            else if(i==18)Snap(path,"Falling",1600);
        }
        Require(World==Unlisted&&!falling&&body.isGrounded&&Shader.GetGlobalFloat("_FallMask")==0,"land");
        if(movie){
            sound.ExportDrop(System.IO.Path.Combine(path,"Drop.wav"));
            yield return Tour(path,false);
            Application.Quit(ok?0:4);yield break;
        }
        var landed=transform.position;
        TapTab(3.8);
        Require(TabTravelLocked&&World==Unlisted&&!falling&&taps==1&&transform.position==landed,"single Tab after landing");
        Sequence(9,4.61,.12);
        Require(!falling&&World==Unlisted&&taps==9&&transform.position==landed,"hidden timeout and nine taps");
        Snap(path,"Entry",1920);
        Frame("Receiver",-.647f,1.711f,-58,9,47);
        Frame("Tape",-1.174f,1.878f,-55,10,37);
        Frame("Fourteen",-.62f,2.03f,49,4,49);
        Frame("Bike",-.46f,2.31f,51,12,45);
        Frame("Lamps",-.24f,8.6f,0,-7,61);
        Frame("Faces",.49f,15.51f,-32,-3,58);
        Frame("Mid",.02f,24.1f,0,-4,58);
        Frame("Late",.19f,35.2f,1,-7,56);
        Frame("End",-.39f,44.19f,1,-7,62);
        Frame("Vista",0,51.48f,0,-6,61);
        Frame("Front",0,51.48f,0,0,59);
        Frame("Garden",0,51.48f,0,3,65);
        Frame("AtTheRail",-.56f,49.97f,0,-2,61);
        Frame("Stare",0,51.48f,0,-13,46);
        Frame("Up",.17f,51.48f,-3,-22,37);
        Frame("Door",.7f,51.48f,0,-5,34);
        Frame("Down",-.86f,51.48f,0,27,64);
        Frame("Foot",-.42f,51.48f,-2,62,66);
        Frame("West",-2.63f,51.48f,-63,12,59);
        Frame("East",2.63f,51.48f,63,14,59);
        Frame("Reverse",.18f,51.48f,179,-5,58);
        Frame("Behind",-.7f,-7,181,-3,53);
        Frame("Sky",0,38.1f,2,-61,67);

        // Escape cancels inside the secret without exposing the hidden card.
        Place(start,30,5);
        OpenSettings();
        yield return null;
        Require(Worlds==StreetIndex.Total&&selected==source&&World==Unlisted&&views.Length==Worlds,"list length");
        Require(MenuSubtitle=="earth-404","hidden address");
        Snap(path,"Menu",1600);
        for(int i=0;i<12;i++)TapTab(i*.2);
        Require(taps==0&&World==Unlisted,"Tab in settings");
        CloseSettings(false);
        Require(World==Unlisted,"cancel");
        TapTab(11);
        Require(World==Unlisted&&taps==1&&TabTravelLocked,"Tab after menu cancel");
        for(int j=0;j<4;j++){
            Sequence(9,15+4*j,.13);
            Require(!falling&&World==Unlisted&&taps==9,"hidden nine "+j);
            TapTab(16.17+4*j);
            Require(falling&&World==Unlisted&&taps==0,"repeated tenth "+j);
            TickFall(.54f);
            Require(eye.transform.localPosition.y>height+3&&World==Unlisted,"fall again "+j);
            if(j==1){OpenSettings();CloseSettings(false);}
            else TickFall(1.2f);
            Require(!falling&&body.isGrounded&&World==Unlisted&&returnTo==source,"same street "+j);
            Frame("Nesting"+(j+1),-.647f,1.711f,-58,9,47);
        }
        DirectTravel(source);
        Require(World==source&&!TabTravelLocked&&taps==0,"normal Tab re-enabled");
        Sequence(14,12,.54);Require(!falling&&taps==1,"slow taps");
        Sequence(9,24);TapTab(26.3);Require(taps==1&&!falling,"timeout");
        DirectTravel(4);Sequence(8,32);DirectTravel(3);TapTab(33.7);
        Require(taps==1&&!falling&&World==4,"number interposed");
        Sequence(8,36);OnApplicationFocus(false);TapTab(37.6);
        Require(taps==1&&!falling,"lost focus");
        Sequence(8,42);OpenSettings();CloseSettings(false);TapTab(43.55);
        Require(taps==1&&!falling,"menu reset");
        DirectTravel(1);Sequence(10,60,.5);
        Require(falling,"inclusive timing");
        OpenSettings();Require(World==Unlisted&&!falling,"Esc while falling");
        Press(12);CloseSettings(true);
        Require(World==12&&!settingsOpen&&MenuSubtitle!="earth-404","leave via menu");
        Place(new Vector3(.21f,-.072f*9+.02f,9),12,5);
        for(int i=0;i<25;i++)Advance(Vector3.zero,false,i==17,1f/60);
        Require(jumping,"jump before entry");
        var p=transform.position;
        Sequence(10,71);TickFall(1.8f);
        Require(World==Unlisted&&body.isGrounded&&!jumping&&Mathf.Abs(transform.position.z-p.z)<.02f&&yaw==12,"midair");
        for(int i=0;i<90;i++)Advance(Vector3.zero,false,i==1,1f/60);
        Require(body.isGrounded&&!jumping,"land again");
        DirectTravel(10);Require(World==10,"leave by number");
        for(int i=1;i<=Worlds;i++){
            DirectTravel(i);
            Place(start,angle.y,angle.x);
            Sequence(10,100+4*i);TickFall(1.8f);
            Require(World==Unlisted&&body.isGrounded&&returnTo==StreetIndex.Step(i,9),"entry from "+i);
            Sequence(11,102+4*i,.117);
            Require(World==Unlisted&&falling&&taps==0&&TabTravelLocked,"repeat from "+i);
            TickFall(1.8f);
            Require(World==Unlisted&&!falling&&taps==0&&returnTo==StreetIndex.Step(i,9),"locked from "+i);
        }
        Debug.Log("TAB LOCK CHECK "+ok+" origins="+Worlds);
        DirectTravel(1);Sequence(10,201);TickFall(1.8f);
        CheckStreetLoop(path,Require);
        ResetTravel();Place(start,0,0);
        for(int i=0;i<570;i++)body.Move(new Vector3(0,-.045f,.1f));
        Require(transform.position.z>51.3f&&transform.position.z<51.8f,"edge");
        for(int i=0;i<110;i++)body.Move(new Vector3(-.1f,-.045f,0));
        Require(transform.position.x< -2&&transform.position.x> -3,"left");
        for(int i=0;i<210;i++)body.Move(new Vector3(.1f,-.045f,0));
        Require(transform.position.x>2&&transform.position.x<3,"right");
        Debug.Log("TENTH TAP CHECK "+ok+" slots="+Worlds+" previous="+source);
        Application.Quit(ok?0:4);
    }
    void HiddenJourney(float t,float k,ref float x,ref float z,ref float look,ref float tilt){
        Shader.SetGlobalFloat("_Noon",t);
        float Ease(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        float screen=Ease(.16f,1.93f)-Ease(2.71f,4.41f);
        float bicycle=Ease(2.96f,4.89f)-Ease(5.24f,7.28f);
        float apartment=Ease(6.9f,8.74f)-Ease(9.22f,11.99f);
        float approach=Ease(11.5f,14.75f)-Ease(15.1f,16.21f);
        float down=Ease(15.17f,16.95f)-Ease(17.47f,20.56f);
        float end=Ease(18.1f,21.54f);
        x+=.13f*screen-.674f*bicycle+.612f*apartment-.37f*end;
        z+=3.982f*Mathf.SmoothStep(0,1,k);
        look-=43*screen-53*bicycle+29*apartment+11*down+1.2f*end;
        tilt+=12*screen+7*bicycle-3*apartment-7*approach+16*down-2*end;
        eye.fieldOfView=56-6*screen+3*apartment+7*down+4*end;
    }
}
