using UnityEngine;

public partial class Walk
{
    // One lap is 40 pairs of floor tiles. Translate by the same grade as
    // the street so that even a jump keeps its height relative to the ground.
    const float lap=40f*1.32f;
    const float eyeClosed=.18f, through=.225f, reopen=.27f, blinkEnd=.484f;
    float edgeHold,blinkTime;
    int crossing;

    void ResetTravel(){
        InterruptHandling();ClearPassage();ResetTaps();ResetHands();
        ClearBlink();
    }
    void ClearBlink(){
        edgeHold=blinkTime=0;
        if(crossing!=0)Shader.SetGlobalFloat("_StreetBlink",0);
        crossing=0;
    }
    void WalkLoop(float forward,float dt){
        if(crossing==0){
            // Stopping to look at the yard or sliding along the railing
            // must not wrap the street. Require sustained outward input.
            float z=transform.position.z;
            int dir=z>=51.45f&&forward>.24f?1:z<=-13.48f&&forward<-.24f?-1:0;
            if(dir==0){edgeHold=0;return;}
            edgeHold+=dt;
            if(edgeHold<.25f)return;
            crossing=dir;
        }
        float past=blinkTime;
        blinkTime+=dt;
        float close=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,eyeClosed,blinkTime));
        float open=Mathf.SmoothStep(0,1,Mathf.InverseLerp(reopen,blinkEnd,blinkTime));
        Shader.SetGlobalFloat("_StreetBlink",close-open);
        if(past<through&&blinkTime>=through){
            float dz=-crossing*lap;
            var destination=transform.position+new Vector3(0,-.072f*dz,dz);
            bool grounded=body.isGrounded&&!jumping;
            body.enabled=false;
            transform.position=destination;
            body.enabled=true;
            if(grounded)body.Move(Vector3.down*.07f);
        }
        if(blinkTime>=blinkEnd)ClearBlink();
    }
}
