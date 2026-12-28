using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public sealed partial class HollowBody {
    // Offset the diagonally opposed hand and toe by a few frames. The
    // support stroke consumes ground travel instead of swinging through it.
    static V Pad(int i,bool front,float phase,float run){
        int s=2*i-1;
        float u=Repeat(phase/tau+.5f*i+(front?.54f:0),1);
        float stride=Lerp(1.34f,2.32f,run);
        float swing=Lerp(.414f,.568f,run);
        float half=stride*.5f*(1-swing);
        float f=Clamp01(u/swing),arc=Sin(f*PI);
        float z=u<swing?Lerp(-half,half,Ease(0,1,f)):half-stride*(u-swing);
        float lift=arc*arc*(front?.206f:.163f);
        return P(s*((front?.371f:.227f)+arc*.082f),lift+(front?.088f:.114f),z+(front?.523f:-.438f));
    }

    // Hang from a folded spine. The shell, lower jaw and both hands have
    // independent targets. No billboard or camera scaling is used.
    public void Invert(V mask,V ahead,V gaze,float weight,float close,float snap,float side,float t,float space){
        Q frame=Q.LookRotation(-ahead,V.down);
        V face=P(0,1.76f,.59f);
        root.SetPositionAndRotation(mask-frame*face,frame);
        float sway=Sin(t*2.31f)*.036f;
        float bend=Lerp(59,29,space)+sway*37+7*snap;
        Q upper=Q.Euler(bend,side*6,-side*10);
        Q middle=Q.Euler(bend+17,-9*side,side*14);
        Q waist=Q.Euler(bend+23,-5*side,side*18);
        V n=face-Q.Euler(7-14*weight,side*6,0)*(H-rest[neck]);
        V chest=n-upper*(rest[neck]-rest[ribs]);
        V belt=chest-middle*(rest[ribs]-rest[spine]);
        V hips=belt-waist*(rest[spine]-rest[pelvis]);
        Joint(pelvis,hips,waist);Joint(spine,belt,middle);Joint(ribs,chest,upper);
        Joint(neck,n,Q.FromToRotation(H-rest[neck],face-n));
        V target=root.InverseTransformPoint(gaze)-face;
        Q look=Q.LookRotation(target.normalized,V.up);
        float roll=side*(17-32*Ease(.55f,.98f,weight)+13*snap)+sway*41;
        Q head=Q.Slerp(Q.Euler(28,side*17,0),look,.48f+.52f*weight)*Q.Euler(-3-11*close,0,roll);
        Joint(skull,face,head);
        V hinge=face+head*(rest[jaw]-H);
        float aperture=6+3*Sin(23*t)+14*weight+29*close-23*snap;
        Joint(jaw,hinge,head*Q.Euler(aperture,0,0));
        for(int i=0;i<2;i++){
            int s=i*2-1;
            V ha=hips+waist*(rest[hip[i]]-rest[pelvis]);
            V foot=ha+P(.216f*s,-.24f-.364f*space,.24f+s*.109f);
            V leg=Articulate(ha,foot,P(1.06f*s,.03f,-.32f),.473f,.473f,out V ankleAt);
            Joint(hip[i],ha,Down(leg-ha));Joint(knee[i],leg,Down(ankleAt-leg));
            Joint(ankle[i],ankleAt,Q.Euler(63,s*35,s*12));
            Joint(flap[i],hips+waist*(rest[flap[i]]-rest[pelvis]),Q.Euler(41+space*13+s*9,0,s*43));
            V shoulder=chest+upper*(rest[arm[i]]-rest[ribs]);
            float catchUp=Ease(.56f+.111f*s,.966f+.025f*s,weight);
            V spread=shoulder+P(s*.162f,.09f+.135f*s,.27f);
            V grip=root.InverseTransformPoint(gaze)+P(s*(.243f-.036f*close),.132f+.034f*s,-.234f+.114f*close);
            V hand=V.Lerp(spread,grip,catchUp);
            V pole=P((.53f-.165f*s)*s,-1.01f+.14f*s,-.12f);
            V joint=Articulate(shoulder,hand,pole,.514f,.571f,out V end);
            Joint(arm[i],shoulder,Down(joint-shoulder));Joint(elbow[i],joint,Down(end-joint));
            Q wristQ=Q.LookRotation(P(-s,-.012f,.03f),P(0,-.58f,-.75f));
            Joint(wrist[i],end,Q.Slerp(Down(end-joint),wristQ,catchUp));
            PoseDigits(i,s,new Action{time=t,extend=catchUp,stare=1,capture=close,force=snap});
        }
        Contact(0,0);
    }
}
