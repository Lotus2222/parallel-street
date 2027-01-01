using UnityEngine;

public partial class Walk
{
    void CheckStreetLoop(string path,System.Action<bool,string> check){
        int count=0;
        void Require(bool pass,string label){if(!pass)count++;check(pass,label);}
        void Begin(float x,float z,float direction){
            ResetTravel();
            Place(new Vector3(x,-.072f*z+.025f,z),direction,-3);
            for(int j=0;j<6;j++)Advance(Vector3.zero,false,false,1f/60);
        }
        Begin(0,51.51f,0);
        for(int j=0;j<9;j++)Advance(Vector3.forward,true,false,1f/60);
        for(int j=0;j<100;j++)Advance(Vector3.zero,false,false,1f/60);
        Require(crossing==0&&transform.position.z>51&&edgeHold==0,"idle at railing");
        for(int j=0;j<40;j++)Advance(Vector3.right,true,false,1f/60);
        Require(crossing==0&&transform.position.z>51,"slide at railing");
        for(int j=0;j<20;j++)Advance(Vector3.forward,false,false,1f/60);
        Require(crossing==1,"outward at rail");
        OpenSettings();CloseSettings(false);
        Require(World==Unlisted&&crossing==0&&Shader.GetGlobalFloat("_StreetBlink")==0,"menu during blink");
        for(int j=0;j<20;j++)Advance(Vector3.forward,false,false,1f/60);
        DirectTravel(3);
        Require(World==3&&crossing==0&&Shader.GetGlobalFloat("_StreetBlink")==0,"shortcut during blink");
        for(int j=0;j<60;j++)Advance(Vector3.forward,true,false,1f/60);
        Require(transform.position.z>51,"ordinary world should stop");
        for(int j=0;j<10;j++)TapTab(230+j*.18);
        TickFall(1.8f);
        int laps=0;
        foreach(int fps in new[]{20,30,60,120}){
            float dt=1f/fps;
            foreach(int dir in new[]{1,-1}){
                bool backwards=fps==30||fps==120;
                float facing=(dir==1)^backwards?0:180;
                bool run=fps>=60;
                Begin(-.45f,dir>0?50:-12,facing);
                int wraps=0;
                bool shot=false,pressed=false,inAir=false;
                Vector3 input=backwards?Vector3.back:Vector3.forward;
                for(int j=0;j<fps*65&&wraps<3;j++){
                    Vector3 prev=transform.position;
                    bool launch=wraps==1&&!pressed&&crossing!=0&&blinkTime<through;
                    if(launch)pressed=true;
                    if(fps==60&&dir>0&&wraps==0&&!shot&&crossing!=0&&blinkTime>=.085f){
                        Snap(path,"Eyelid",1280);shot=true;
                    }
                    Advance(input,run,launch,dt);
                    if(launch)Require(jumping,"jump as the eye closes");
                    var delta=transform.position-prev;
                    if(Mathf.Abs(delta.z)<1)continue;
                    Require(Mathf.Abs(delta.z+dir*lap)<.25f,"distance");
                    Require(Mathf.Abs(delta.y+.072f*delta.z)<.31f,"grade");
                    Require(Shader.GetGlobalFloat("_StreetBlink")>.99f,"hidden seam");
                    Require(yaw==facing&&pitch==-3&&velocity.z*dir>1.94f,"motion");
                    if(wraps==1)inAir=jumping&&transform.position.y+.072f*transform.position.z>.23f;
                    if(fps==60&&dir>0&&wraps==0)Snap(path,"Closed",1280);
                    wraps++;laps++;
                }
                for(int j=0;j<fps;j++)Advance(input,run,false,dt);
                Require(wraps==3&&inAir&&!jumping&&body.isGrounded&&World==Unlisted&&crossing==0,
                        "repeated walks "+fps+" dir "+dir+" seen="+wraps+" midair="+inAir);
                if(fps==60)Snap(path,dir>0?"Again":"Uphill",1600);
            }
        }
        Begin(0,51.5f,0);
        for(int i=0;i<9;i++)TapTab(271+i*.18);
        for(int j=0;j<20;j++)Advance(Vector3.forward,false,false,1f/60);
        TapTab(272.62);
        Require(falling&&crossing==0&&Shader.GetGlobalFloat("_StreetBlink")==0,"fall interrupts blink");
        TickFall(1.9f);
        Require(!falling&&World==Unlisted&&body.isGrounded,"land at edge after interrupt");
        Debug.Log("WALK LOOP CHECK "+(count==0)+" wraps="+laps);
    }
}
