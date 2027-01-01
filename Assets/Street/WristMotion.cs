using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

internal sealed partial class WristRig {
    // Both gloves have the same local bind. Pull the tips into the palm,
    // gather the fingers, then oppose the thumb across the index and middle.
    readonly Q[] fist=new Q[15];
    void PrepareFist(){
        for(int i=0;i<4;i++){
            int k=i*3;
            fist[k]=Q.AngleAxis(5.8f,V.up)*clips[2][4+k].rot*Q.AngleAxis(4.4f-2.9f*i,V.forward);
            fist[k+1]=Q.AngleAxis(5.3f,V.up)*clips[2][5+k].rot;
            fist[k+2]=Q.AngleAxis(2.3f,V.up)*clips[2][6+k].rot;
        }
        // Saddle opposition is oblique. Both distal joints bend towards
        // the fingers, keeping the pad underneath the red switch.
        fist[12]=Q.AngleAxis(47.08f,Pt(.259f,.299f,.055f).normalized);
        fist[13]=Q.AngleAxis(28.86f,Pt(.063f,.077f,.228f).normalized);
        fist[14]=Q.AngleAxis(39.80f,Pt(.050f,-.008f,.337f).normalized);
    }
    // Keep the original, asymmetric resting pose through the walk. Each
    // heel strike loads both hands. Only a sprint drives the full arm swing.
    void SwingArms(float beat,float comfort){
        Blend(0,Repeat(clock/4.027f,1),1);
        poses[0].pos.y-=1.94f;
        poses[right].pos.y-=1.94f;
        if(walk<.0001f)return;
        V l=poses[0].pos,r=poses[right].pos;
        float swing=.30f+.70f*comfort;
        float stroll=Max(0,walk-run);
        float reach=Cos(beat-.15f)*swing,trail=Sin(beat-.15f)*swing;
        float bend=Cos(beat-.32f)*swing;
        float drop=Cos(beat*2-.72f)*swing;
        V inertia=Pt(-1.08f*arm.lag.x-.29f*arm.drive.x,-.51f*arm.lag.z,1.43f*arm.lag.z)*comfort;
        Blend(2,Repeat(.25f+beat/(2*PI),1),run);
        void Arm(int root,float side,V idle){
            float f=-side*reach,e=-side*bend;
            V step=Pt(.32f*trail-side*.16f*f,.18f*e-.31f*drop,-.97f*f);
            V bent=Pt(side*(20.26f-2.34f*f)+.56f*trail,-17.53f+2.36f*e-.30f*drop,4.71f-8.63f*f);
            poses[root].pos=V.Lerp(idle,bent,run)+step*stroll+inertia*(.49f*stroll+run);
            poses[root+2].rot*=Q.AngleAxis(6.4f*run*trail,V.forward);
            poses[root+3].rot*=Q.AngleAxis((.86f*e-.49f*drop)*stroll,V.up);
            // Keep the thumb free. The pads yield slightly after the wrist
            // and the outer fingers curve a little further than the index.
            for(int j=0;j<fist.Length;j++){
                ref Pose finger=ref poses[root+4+j];
                int digit=j/3,joint=j%3;
                float delay=.38f+.09f*digit+.13f*joint;
                float flex=1-.31f*side*Sin(beat-delay)*swing;
                float ease=digit==4?.012f:.034f+.014f*digit;
                finger.rot=Q.Slerp(finger.rot,fist[j],run+stroll*ease*flex);
            }
            if(comfort<1&&run>0){
                for(int j=root;j<=root+3;j++)
                    poses[j].rot=Q.Slerp(poses[j].rot,clips[2][j].rot,run*(1-swing));
            }
        }
        Arm(0,-1,l);Arm(right,1,r);
    }

    void PoseFist(int root,int side,PunchMotion punch){
        float t=punch.age;
        float weight=SmoothStep(0,1,punch.guard);
        bool lead=side==punch.side;
        float extend=Ease(.057f,PunchMotion.Contact,t)*(1-Ease(punch.hit?.214f:.18f,PunchMotion.Recover,t));
        float drive=lead?extend:0;
        float draw=lead?Ease(0,.079f,t)*(1-Ease(.079f,.163f,t)):0;
        float shock=lead&&punch.hit?Ease(PunchMotion.Contact,.187f,t)*(1-Ease(.214f,.278f,t)):0;
        float width=Clamp(eye.aspect/1.78f,.66f,1.18f);
        V guard=Pt(side*15.9f*width,-16.07f,7.1f);
        V heel=V.Lerp(guard,Pt(side*3.54f,-5.1f,-14.8f),drive);
        heel+=Pt(-side*.94f,2.09f,2.45f)*draw+Pt(side*.48f,-.6f,2.86f)*shock;
        if(!lead)heel+=Pt(side*1.34f,-.87f,3.92f)*extend;
        // A small outside arc on the way back, with the elbow leading.
        if(lead&&t>PunchMotion.Contact)heel+=Pt(side*1.52f,-.65f,.92f)*(4*drive*(1-drive));
        // Pronation about the forearm. Local +X points along the knuckles,
        // +Z is the back of the glove. The right glove mirrors local Y.
        V axis=V.Lerp(Pt(-side*.46f,.59f,-.67f),Pt(-side*.31f,.43f,-.85f),drive).normalized;
        V back=Pt(side*Lerp(1.37f,.29f,drive),1,0);
        Q rotation=Q.LookRotation(V.ProjectOnPlane(back,axis),V.Cross(back,axis));
        poses[root]=Pose.Mix(poses[root],new Pose{pos=heel,rot=rotation},weight);
        // Keep the wrist straight at contact, close the fingers before
        // extension and keep the thumb outside the folded index finger.
        for(int j=root+2;j<=root+18;j++){
            Q target=j<=root+3?Q.identity:fist[j-root-4];
            float curl=j<=root+3?weight:j<root+16?Ease(0,.72f,punch.guard):Ease(.17f,.94f,punch.guard);
            poses[j].rot=Q.Slerp(poses[j].rot,target,curl);
        }
    }
}
