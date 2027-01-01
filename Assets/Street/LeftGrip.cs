using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
using A=StreetSidearm;

internal sealed partial class WristRig {
    // Left-hand carry shares the original prop, contact surfaces and glove
    // bind lengths. The caller owns the part palette and the equip clock.
    Matrix4x4 LeftPropSocket(int id,float raised,float beat,float comfort){
        bool mag=id==1;
        float down=1-SmoothStep(0,1,raised);
        float depth=mag?104f:106f;
        float scale=depth/(94f/15.7f*Min(1f,eye.aspect/1.24f));
        float stride=walk*comfort;
        // Frame the object around its physical centre, not the catch or
        // bore. Lower the entire grip below frame before releasing the fingers.
        V centre=Pt(-.5f*scale*Min(eye.aspect,2.22f),-.48f*scale,94-depth);
        centre+=Pt(-1.24f,-(12f+.68f*scale),2.06f)*down;
        centre+=Pt(.31f*Cos(beat),-.28f*Cos(2*beat-.42f),.34f*Sin(beat))*stride;
        centre.y+=.091f*Sin(2.06f*clock)*comfort;
        var tilt=mag?Pt(27.5f,-31,-23.5f):Pt(3.7f,-22,-7.5f);
        tilt+=Pt(-9.5f,-3.1f,-5.8f)*down+Pt(-.98f*Cos(2*beat),.67f*Sin(beat),.83f*Cos(beat))*stride;
        Q q=Q.Euler(tilt);
        V p=centre-q*(mag?Pt(0,-5.86f,0):Pt(0,-4.79f,-5.03f));
        support=Ease(.001f,.28f,raised);

        // Reflect the right-hand carrying grip about the centre of the prop.
        // Both gloves share the same digit-local axes. The left root already
        // has positive scale, so the reflection belongs in the palm basis.
        V palm=p+q*(mag?Pt(0,-6.86f,0):Pt(0,-6.49f,1.24f));
        Q axis=mag?q:q*A.Cant*Q.AngleAxis(-1.4f,V.forward)*Q.AngleAxis(11.8f,V.right);
        V heel=mag?Pt(1.65f,-.48f,7.48f):Pt(.75f,-.72f,7.46f);
        V anchor=palm+axis*Pt(-heel.x,heel.y,heel.z);
        Q cup=Q.AngleAxis(mag?-8.6f:-13.9f,V.up);
        Q neutral=axis*Q.Euler(180,90,0)*cup;
        V lower=ArmDirection(false,anchor,neutral);
        Q sleeve=Q.FromToRotation(neutral*V.left,lower)*neutral;
        Q wrist=Q.Inverse(sleeve)*neutral;
        contactPose[0]=new Pose{pos=anchor,rot=sleeve};
        contactPose[1]=new Pose{rot=Q.identity};
        contactPose[2]=new Pose{pos=V.left*16,rot=Q.identity};
        contactPose[3]=new Pose{pos=wrist*(-(V)nodes[3].bind.GetColumn(3)),rot=wrist};
        // Carry only. The index finger lies along the outside of the frame,
        // independent of any trigger animation on the other hand.
        for(int j=0;j<5;j++)Digit(4+j*3,mag?HandCarry(j):Strong(j,0),heel,cup,0);
        return Socket(p,q);
    }
}
