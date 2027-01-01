using UnityEngine;

public partial class Walk
{
    const float AeroBackStop=-12.44f;
    void Advance(Vector3 raw,bool run,bool jump,float dt,bool crouch=false){
        if(settingsOpen||dt<=0)return;
        bool grounded=body.isGrounded&&!jumping;
        StepStance(crouch,dt);
        run&=!LowStance;
        float rate=LowStance?SneakSpeed:run?1.88f:1;
        Vector3 wish=Quaternion.Euler(0,yaw,0)*Vector3.ClampMagnitude(raw,1)*(speed*rate);
        // Fast ground stops and counter-strafes, limited steering in the air.
        // Keep the street's walk / sprint / sneak caps and footstep distances.
        float acceleration=!grounded?4.6f:wish.sqrMagnitude<.001f?24:
            Vector3.Dot(velocity,wish)<0?34:19;
        velocity=Vector3.MoveTowards(velocity,wish,dt*acceleration);
        if(grounded&&jump){gravity=4.8f;jumping=true;grounded=false;}
        // Integrate the arc at the midpoint to keep the jump height stable
        // at different frame rates. Ground contact follows the downhill grade.
        float up=grounded?-2:gravity-9*dt;
        gravity=grounded?-2:Mathf.Max(-12,gravity-18*dt);
        var old=transform.position;
        var motion=(velocity+Vector3.up*Mathf.Max(-12,up))*dt;
        if(World==StreetIndex.Haifeng)motion=SlideHF(old,motion,wish,dt);
        if(World==8&&motion.z<0)motion.z=Mathf.Max(motion.z,Mathf.Min(0,AeroBackStop-old.z));
        var flags=body.Move(motion);
        if((flags&CollisionFlags.Above)!=0)gravity=Mathf.Min(0,gravity);
        float travelled=Vector3.ProjectOnPlane(transform.position-old,Vector3.up).magnitude;
        if((flags&CollisionFlags.Below)!=0){
            if(jumping&&gravity<=0){jumping=false;sound.Land();}
            else if(!jumping&&wish.sqrMagnitude>.0001f)sound.Track(travelled,run,LowStance);
        }else travelled=0;
        step+=travelled*(LowStance?5.62f:run?3.64f:4.21f);
        groundSpeed=travelled/Mathf.Max(.0001f,dt*speed);
        pace=Mathf.Lerp(pace,Mathf.Clamp01(groundSpeed),dt*8);
        // No extra head motion when walking through the long arcades.
        float bob=World==StreetIndex.Portico?0f:Mathf.Sin(2*step)*.010f*pace*(Lens.bob*.01f);
        eye.transform.localPosition=Vector3.up*(height-stanceDrop+bob*(LowStance?.42f:1));
        if(undertow&&undertow.activeSelf)WalkLoop(wish.z,dt);
    }
}
