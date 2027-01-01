using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Walk {
    bool onStool;
    float seatedTime;
    V seatedFrom;
    static readonly V stool=new V(1.965f,-.072f*50.546f+.021f,50.546f);
    bool NearStool=>World==StreetIndex.Haifeng && (transform.position-stool).sqrMagnitude<8.65f && body && body.isGrounded;
    void LeaveStool(){
        if(!onStool)return;
        onStool=false;
        eye.transform.localPosition=V.up*height;
    }
    void StreetCorner(V raw,bool run,bool jump,bool sit,float dt,bool crouch=false){
        if(onStool){
            if(sit||jump||raw.sqrMagnitude>.003f||World!=StreetIndex.Haifeng)LeaveStool();
            else{
                float t=Mathf.SmoothStep(0,1,(Time.unscaledTime-seatedTime)*2.3f);
                eye.transform.localPosition=V.Lerp(seatedFrom,stool-transform.position+V.up*1.129f,t);
                return;
            }
        }else if(sit&&NearStool){
            V before=eye.transform.position;
            Place(new V(1.183f,-.072f*50.546f+.009f,50.546f),-7.5f,-1f);
            seatedFrom=before-transform.position;
            eye.transform.localPosition=seatedFrom;
            velocity=V.zero;
            onStool=true;seatedTime=Time.unscaledTime;
            return;
        }
        Advance(raw,run,jump,dt,crouch);
    }
}
