using UnityEngine;
using static UnityEngine.Mathf;

public partial class Walk {
    const float CrouchDepth=.54f,SneakSpeed=.45f;
    Vector3 standingCenter;
    float standingHeight,stanceDrop,crouchPhase;
    float pickupDepth,pickupTime;
    bool LowStance=>crouchPhase>0;
    static bool ControlHeld=>Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl);

    void ResetStance(){
        pickupDepth=pickupTime=crouchPhase=0;
        SetStanceDrop(0);
    }
    void SetStanceDrop(float drop){
        if(drop==stanceDrop)return;
        // Keep the bottom of the capsule fixed. Resize in the order that
        // avoids pushing either end into the floor or ceiling transiently.
        if(drop>stanceDrop)body.height=standingHeight-drop;
        body.center=standingCenter-Vector3.up*(drop*.5f);
        if(drop<stanceDrop)body.height=standingHeight-drop;
        stanceDrop=drop;
    }
    bool RoomToRise(float toDrop){
        // Sweep just the extra head volume, ignoring our own controller.
        var top=transform.position+standingCenter+Vector3.up*(standingHeight*.5f-body.radius);
        int hits=Physics.OverlapCapsuleNonAlloc(top-Vector3.up*stanceDrop,top-Vector3.up*toDrop,
            body.radius-.5f*body.skinWidth,overlaps,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        if(hits==overlaps.Length)return false;
        for(int i=0;i<hits;i++)if(overlaps[i]!=body)return false;
        return true;
    }
    void BendForPickup(bool basket){
        // Both loose parts use this gesture, including the first beat
        // of assembly when the other part is already in hand.
        if(onStool||jumping)return;
        pickupDepth=(basket?.17f:.38f)*ForcedMotion;
        pickupTime=0;
    }
    void StepStance(bool crouch,float dt){
        float bend=0;
        if(pickupDepth>0){
            pickupTime+=dt;
            // Settle at the grip transfer, then ease up with the object.
            if(pickupTime>=.56f)pickupDepth=0;
            else bend=pickupDepth*Ease(0,.21f,pickupTime)*(1-Ease(.265f,.56f,pickupTime));
        }
        float phase=MoveTowards(crouchPhase,crouch?1:0,dt/(crouch?.22f:.27f));
        float weight=SmoothStep(0,1,phase);
        float drop=CrouchDepth*weight+bend*(1-.72f*weight);
        if(drop<stanceDrop){
            // Wait under a low beam until the entire requested pose fits.
            if(!RoomToRise(crouch?CrouchDepth:0))return;
            drop=Max(drop,stanceDrop-dt*3.1f);
        }
        crouchPhase=phase;
        SetStanceDrop(drop);
    }
}
