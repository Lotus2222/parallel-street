using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

// One physical object. The street renderer owns the resting end of the
// gesture. The wrist renderer takes over only once the fingers have closed.
internal sealed class ParcelReach {
    internal readonly V center,pivot;
    internal readonly bool lifting,basket;
    readonly Transform item;
    readonly Q rest;
    internal ParcelReach(Transform item,V pivot,bool lifting,bool basket){
        this.item=item;this.pivot=pivot;this.lifting=lifting;this.basket=basket;
        center=item.TransformPoint(pivot);
        rest=item.localScale.z<0?item.rotation*Q.Euler(0,180,0):item.rotation;
    }
    internal static Q StreetRotation(Q q)=>new Q(-q.x,-q.y,q.z,q.w)*Q.Euler(0,180,0);
    internal static Q Grasp(bool basket,bool magazine)=>magazine?Q.Euler(4,18,57):Q.Euler(-7,32,basket?29:38);
    const float Contact=.5f,Transfer=.354f;
    internal const float Seated=.648f;
    internal bool InStreet(float phase)=>lifting?phase<Contact:phase>=Transfer;
    internal void PresentLoose(Camera eye,float phase,LooseModel prop,V p,Q q){
        bool street=InStreet(phase);
        if(item.gameObject.activeSelf!=street)item.gameObject.SetActive(street);
        if(!street)return;
        float t=SmoothStep(0,1,lifting?InverseLerp(.242f,Contact,phase):InverseLerp(Seated,Transfer,phase));
        float lens=94/15.7f*Min(1,eye.aspect/1.24f);
        float depth=(94-p.z)*.01f*eye.projectionMatrix.m11/lens;
        V hand=eye.transform.TransformPoint(p.x*.01f,p.y*.01f,depth);
        V arc=V.up*(4*t*(1-t)*(basket?.114f:.043f));
        Q face=eye.transform.rotation*new Q(-q.x,-q.y,q.z,q.w)*Q.Euler(0,180,0);
        item.localScale=V.one*prop.scale;
        item.SetPositionAndRotation(V.Lerp(center,hand,t)+arc,Q.Slerp(rest,face,t));
    }
    internal void Present(Camera eye,float phase,bool magazine,ref V p,Q q){
        // The rig's Z points back towards the eye. Turn the symmetrical
        // street mesh around its up axis to keep its native positive scale.
        bool street=InStreet(phase);
        if(item.gameObject.activeSelf!=street)item.gameObject.SetActive(street);
        if(!street)return;
        float t=SmoothStep(0,1,lifting?InverseLerp(.282f,Contact,phase):InverseLerp(Seated,Transfer,phase));
        V anchor=p+q*pivot;
        float framing=94/15.7f*Min(1,eye.aspect/1.24f);
        float z=(94-anchor.z)*.01f*eye.projectionMatrix.m11/framing;
        var camera=eye.transform;
        V hand=camera.TransformPoint(anchor.x*.01f,anchor.y*.01f,z);
        Q pose=camera.rotation*StreetRotation(q);
        // Clear the basket rim before moving towards the player. A short
        // cushioned settle at the bottom keeps the metal from popping in.
        float arc=4*t*(1-t);
        float clearance=basket?(lifting?.115f:.103f):.034f;
        V target=V.Lerp(center,hand,t)+V.up*(arc*clearance);
        Q orientation=Q.Slerp(rest,pose,t);
        item.localScale=V.one*.01f;
        item.SetPositionAndRotation(target-orientation*(pivot*.01f),orientation);
        // Follow the actual grip as the object clears the rim. The world
        // camera and the arms use different perspective projections.
        V grip=magazine?new V(0,-6.86f,0):new V(0,-6.49f,1.24f);
        V at=eye.WorldToViewportPoint(item.TransformPoint(grip));
        if(at.z<=0)return;
        V palm=p+q*grip;
        float h=(94-palm.z)/framing;
        float lead=SmoothStep(0,1,lifting?InverseLerp(.08f,.292f,phase):InverseLerp(.811f,.637f,phase));
        p.x+=(Clamp((2*at.x-1)*h*eye.aspect,-14,17)-palm.x)*lead;
        p.y+=(Clamp((2*at.y-1)*h,-18,9)-palm.y)*lead;
    }
}

internal sealed partial class WristRig {
    void ReachPose(ParcelReach path,float phase,bool magazine,ref V p,ref Q q){
        // Aim the palm at the projected item. Bound the extension so a
        // distant pickup or a moving camera cannot stretch the forearm.
        V view=eye.WorldToViewportPoint(path.center);
        float depth=path.basket?-14:-18;
        float h=(94-depth)*15.7f/94/Min(1,eye.aspect/1.24f);
        float side=Clamp((view.x*2-1)*h*eye.aspect,-13,15);
        float y=view.z>0?Clamp((view.y*2-1)*h,-18,6):-18;
        if(!path.lifting){
            SetDownPose(path,phase,magazine,Pt(side,y,depth),ref p,ref q);
            return;
        }
        float lift=Ease(.47f,1,phase);
        float extend=1-Ease(.12f,.414f,phase);
        float bank=4*lift*(1-lift);
        V center=Pt(side,y,depth)+Pt(4.7f,-3.3f,6.3f)*extend;
        Q reach=Q.Euler(0,-side*.55f,0)*ParcelReach.Grasp(path.basket,magazine);
        V home=p+q*path.pivot;
        center=V.Lerp(center,home,lift)+Pt(-1.33f,2.55f,-1.52f)*bank;
        q=Q.Slerp(reach,q,lift)*Q.Euler(5*bank,-6*bank,-8*extend);
        p=center-q*path.pivot;
        path.Present(eye,phase,magazine,ref p,q);
    }
    // Let the support hand peel away before the forearm rolls. The basket
    // requires a higher arc, while an X placement follows the lower sightline.
    void SetDownPose(ParcelReach path,float u,bool magazine,V goal,ref V p,ref Q q){
        float lead=Ease(.015f,.153f,u)*(1-Ease(.155f,.328f,u));
        float send=Ease(.089f,.407f,u);
        float roll=Ease(.131f,.449f,u);
        float lower=Ease(.376f,.647f,u);
        float arc=4*send*(1-send);
        V home=p+q*path.pivot;
        V center=V.Lerp(home,goal,send);
        center+=Pt(.85f,.42f,1.7f)*lead;
        center+=Pt(-.52f,path.basket?2.34f:.28f,-1.06f)*arc;
        center+=Pt(.08f,path.basket?1.95f:.5f,0)*send*(1-lower);
        Q palm=Q.Euler(0,-goal.x*.55f,0)*ParcelReach.Grasp(path.basket,magazine);
        q=Q.Slerp(q,palm,roll)*Q.Euler(-3.6f*lead-3.2f*lower,4.1f*arc,4.34f*lead+7.8f*lower);
        // The palm follows the weight down, then clears the grip sideways
        // before the elbow draws it back towards the body.
        float peel=Ease(.634f,.82f,u),back=Ease(.73f,.981f,u);
        center+=Pt(3.82f,path.basket?2.96f:1.93f,1.69f)*peel+Pt(1.82f,-2.4f,5.2f)*back;
        q*=Q.Euler(9.13f*peel,-7.3f*back,-16.5f*peel);
        p=center-q*path.pivot;
        path.Present(eye,u,magazine,ref p,q);
    }
    void ReleaseFingers(float u){
        // Relax the support thumb and distal joints first. The middle
        // finger remains curled until the floor takes the weight.
        for(int digit=0;digit<5;digit++){
            float start=digit switch {0=>.469f,1=>.601f,2=>.567f,3=>.533f,_=>.505f};
            for(int joint=0;joint<3;joint++){
                int k=4+digit*3+joint;
                if(support>.001f){
                    float left=Ease(.008f,.154f,u)*(digit==4?.35f:joint==0?.26f:.53f);
                    contactPose[k].rot=Q.Slerp(contactPose[k].rot,Q.identity,left);
                }
                float offset=(2-joint)*.017f;
                float open=Ease(start+offset,start+.137f+offset,u);
                float relax=Ease(.735f,.937f,u);
                float range=digit==4?.42f:joint==0?.37f:joint==1?.65f:.7f;
                ref var finger=ref contactPose[right+k];
                finger.rot=Q.Slerp(finger.rot,Q.identity,open*range*(1-.38f*relax));
            }
        }
    }
    void OpenGrip(float phase){
        // Middle and ring fingers lead. The thumb opposes last, then peels
        // away first when placing. Preserve the solver's joint lengths.
        for(int digit=0;digit<5;digit++){
            float start=digit==4?.265f:digit==0?.225f:.151f+.022f*digit;
            for(int joint=0;joint<3;joint++){
                int i=right+4+digit*3+joint;
                float close=Ease(start+.018f*joint,start+.20f+.018f*joint,phase);
                float open=digit==4?.46f:joint==0?.43f:.18f;
                contactPose[i].rot=Q.Slerp(Q.identity,contactPose[i].rot,Lerp(open,1,close));
            }
        }
    }
}
