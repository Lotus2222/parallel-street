using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using A=StreetSidearm;

internal struct RespiratorPose {
    internal Respirator model;
    internal LooseModel relay;
    internal int right,moving;
    internal bool left;
    internal LooseModel Prop(int id)=>id==Walk.CoreSlot?relay:model;
}

internal sealed partial class WristRig {
    int looseVisible;

    // Targets in centimetres around the cheek magnet. The four fingers curl
    // behind the rim and the thumb rests on the outer plate.
    static GripPath MaskDigit(int j){
        switch(j){
            case 0:return new GripPath(Pt(2.05f,2.08f,-4.16f),Pt(-.38f,1.98f,-3.94f),Pt(-1.86f,1.92f,-1.95f));
            case 1:return new GripPath(Pt(1.86f,.41f,-4.73f),Pt(-.61f,.43f,-3.96f),Pt(-2.06f,.44f,-1.57f));
            case 2:return new GripPath(Pt(1.44f,-1.73f,-3.8f),Pt(-.99f,-1.79f,-2.94f),Pt(-2.07f,-1.82f,-.79f));
            case 3:return new GripPath(Pt(1.02f,-3.16f,-2.69f),Pt(-.86f,-3.24f,-2.16f),Pt(-2.16f,-3.21f,-.37f));
            default:return new GripPath(Pt(.44f,3.19f,3.27f),Pt(-1.41f,2.28f,2.26f),Pt(-1.86f,1.39f,.35f));
        }
    }

    void MaskHand(bool main,V bar,Q bank,float raised){
        int root=main?right:0;
        float side=main?1:-1;
        Q axis=bank*Q.Euler(main?8:10,side*(main?17:20),side*2);
        V heel=main?Pt(2.87f,-.08f,8.16f):Pt(2.96f,-.26f,8.29f);
        V anchor=bar+axis*Pt(side*heel.x,heel.y,heel.z)+bank*Pt(side*.56f,0,0);
        Q cup=Q.AngleAxis(main?-3.5f:-4.2f,V.up);
        Q palm=axis*(main?Q.Euler(0,90,0):Q.Euler(180,90,0))*cup;
        V lower=Pt(side*.19f,-.68f,.71f).normalized;
        Q shaft=Q.FromToRotation(palm*V.left,lower)*palm;
        Q wrist=Q.Inverse(shaft)*palm;
        // Only the right glove carries the WR03 reflection in the root.
        if(main)wrist=new Q(-wrist.x,wrist.y,-wrist.z,wrist.w);
        contactPose[root]=new Pose{pos=anchor,rot=shaft};
        contactPose[root+1]=new Pose{rot=Q.identity};
        contactPose[root+2]=new Pose{pos=-(V)nodes[root+2].bind.GetColumn(3),rot=Q.identity};
        contactPose[root+3]=new Pose{pos=wrist*(-(V)nodes[root+3].bind.GetColumn(3)),rot=wrist};
        for(int j=0;j<5;j++)Digit(root+4+j*3,MaskDigit(j),heel,cup,0);
        // Blend to the walking glove only below the lower edge of the view.
        float weight=Ease(0,.24f,raised);
        if(main)grab=weight;else support=weight;
    }

    int HoldLoose(int id,bool main,float raised,float beat,float comfort){
        bool reaching=arm.reach!=null&&arm.mask.moving==id;
        if(reaching)raised=1;
        if(id<Walk.FilterSlot||raised<=0)return 0;
        var prop=arm.mask.Prop(id);
        if(prop==null)return 0;
        float side=main?1:-1;
        float lens=94/15.7f*Min(1,eye.aspect/1.24f);
        float depth=121*Clamp(1.56f/eye.aspect,1,1.22f);
        float half=depth/lens;
        float lower=1-SmoothStep(0,1,raised);
        float step=walk*comfort;
        V p=Pt(side*(.515f*half*eye.aspect+1.35f*lower),-.615f*half-(.61f*half+13)*lower,94-depth);
        p+=Pt(.32f*Cos(beat),.24f*Sin(2*beat),.22f*Sin(beat))*step;
        p.y+=.085f*Sin(1.83f*clock)*comfort;
        Q bank=Q.AngleAxis(side*(4.5f*lower+.68f*step*Sin(beat)),V.forward);
        Q rotation=bank*Q.Euler(-8,-side*17,-side*7);
        bool street=false;
        if(reaching){
            var path=arm.reach;
            var view=eye.WorldToViewportPoint(path.center);
            float u=arm.move;
            float send=path.lifting?1-Ease(.44f,1,u):Ease(.035f,.406f,u);
            float peel=path.lifting?1-Ease(.01f,.276f,u):Ease(.627f,1,u);
            float h=135/lens;
            var end=Pt(Clamp((2*view.x-1)*eye.aspect*h,-14,14),Clamp((2*view.y-1)*h,-16,5),-41);
            p=V.Lerp(p,end,send)+Pt(side*5.1f,-6.33f,4.7f)*peel;
            p.y+=send*(1-send)*(path.basket?9:4);
            rotation*=Q.Euler(-12*send,-side*8*send,side*8*peel);
            raised=1-peel;
            path.PresentLoose(eye,u,prop,p,rotation);
            street=path.InStreet(u);
        }else if(arm.action==Manipulation.Toss&&arm.mask.moving==id){
            float draw=Ease(0,.19f,arm.move),send=Ease(.15f,.46f,arm.move);
            p+=Pt(side*1.3f,-3,8)*draw+Pt(-side*9.5f,11,-32)*send;
            rotation*=Q.Euler(-12*draw+32*send,side*7*send,side*9*send);
        }
        var finish=prop.finish;
        prop.grip=Socket(p,rotation);
        finish.SetMatrix("_Grip",prop.grip*Matrix4x4.Scale(V.one*(100*prop.scale)));
        finish.SetVector("_Framing",new Vector4(1/eye.aspect,lens,0,0));
        // Support the bottom lip from below. The palm stays behind the
        // cheek valve and the wrist exits through the lower frame edge.
        V lip=id==Walk.CoreSlot?Pt(side*4.96f,-3.77f,-.46f):Pt(side*6.02f,-3.28f,-1.55f);
        MaskHand(main,p+rotation*lip,bank*Q.AngleAxis(-side*35,V.forward),raised);
        return street?0:1<<id;
    }

    // A magazine in one hand and its receiver in the other occupy disjoint
    // slots of the existing joint palette. Preserve the dominant gun's
    // slide, trigger, sights and recoil whenever it is present.
    int CornerItems(int parts,float beat,float comfort,out int loose){
        float left=arm.offhand>=0?Clamp01(arm.offRaise):0;
        int primary=arm.mask.right,other=arm.offhand;
        if(arm.reach!=null&&arm.mask.moving>=Walk.FilterSlot){
            if(arm.mask.left)other=arm.mask.moving;
            else primary=arm.mask.moving;
        }
        loose=HoldLoose(primary,true,arm.maskRaise,beat,comfort)|
              HoldLoose(other,false,left,beat,comfort);
        if(left<=0||arm.action==Manipulation.Join)return parts;
        if(arm.model==null||arm.offhand>=Walk.FilterSlot)return parts;
        bool frame=arm.offhand==0,mag=arm.offhand==1||frame&&arm.joined;
        if((frame&&(parts&(1<<A.Frame))!=0)||(mag&&(parts&(1<<A.Mag))!=0))return parts;
        var socket=LeftPropSocket(arm.offhand,left,beat,comfort);
        if(frame){
            mount=socket;
            skin[A.Slot+A.Frame]=skin[A.Slot+A.Trigger]=skin[A.Slot+A.Hammer]=socket;
            skin[A.Slot+A.Slide]=arm.slideLocked?socket*Matrix4x4.Translate(V.forward*3.55f):socket;
            parts|=(1<<A.Frame)|(1<<A.Slide)|(1<<A.Trigger)|(1<<A.Hammer);
            material.SetVector("_Pin",Vector4.zero);
        }
        if(mag){
            skin[A.Slot+A.Mag]=skin[A.Slot+A.Round]=frame?socket*Socket(A.Well,A.Cant):socket;
            parts|=1<<A.Mag;
            if(arm.rounds>0&&(!frame||!arm.slideLocked))parts|=1<<A.Round;
        }
        return parts;
    }
}
