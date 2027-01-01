using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public sealed partial class HollowBody {
    readonly int[,] middleJoint=new int[2,5],endJoint=new int[2,5];
    static readonly string[] digits={"Thumb","Index","Middle","Ring","Little"};
    static readonly float[] lengths={.155f,.201f,.229f,.212f,.172f};
    static readonly float[] diameters={.0231f,.0181f,.0188f,.0177f,.0154f};
    // Each knuckle is wider than the shaft. The inner surface has a soft
    // pad, the back a tendon and the flexion line carries both skin weights.
    void Phalanx(int bone,int child,V baseAt,float length,float radius,bool terminal){
        const int n=14;
        float[] ratios={0,.068f,.149f,.225f,.31f,.57f,.71f,.82f,.915f,1};
        float[] widths=terminal?new[]{.89f,1.03f,1.04f,.94f,.84f,.92f,.89f,.77f,.59f,.05f}
                               :new[]{1.06f,1.17f,1.12f,.95f,.86f,.77f,.795f,.89f,.997f,.954f};
        for(int ring=0;ring<widths.Length;ring++){
            float t=ratios[ring],r=radius*widths[ring];
            float end=child<0?0:.48f*Ease(.77f,1,t);
            int color=ring==3?wire:ring==4?flesh:hide;
            for(int k=0;k<n;k++){
                float angle=k*tau/n,x=Cos(angle),z=Sin(angle);
                float pad=terminal?.51f*Ease(.27f,.72f,t):.14f;
                float depth=r*(z*(z<0?.89f:1.08f)+pad)+radius*.078f*Sin(3*angle);
                Point(baseAt+P(r*x,-length*t,depth),Bind(bone,child,end),
                    z>.53f&&ring>4?flesh:color,.96f+.13f*x-.12f*z);
            }
            if(ring>0)Join(n);
        }
    }
    // A bowed, flattened nail has two edges, a recessed quick and a chipped
    // tip. It travels with the distal joint, independent of the finger pad.
    void Talon(int bone,V at,float len,float radius,int j){
        const int n=12;
        for(int ring=0;ring<=9;ring++){
            float t=ring/9f,w=radius*(.71f+.21f*Sin(t*PI))*(1-.94f*Ease(.36f,1,t));
            float arc=t*t*t;
            V center=at+P(radius*(j-2)*.122f*t,-len*(.28f+.89f*t),radius*(-.72f+.82f*arc));
            for(int k=0;k<n;k++){
                float a=k*tau/n;
                Point(center+P(w*Cos(a),-.13f*radius*Sin(a)*t,w*(.29f*Sin(a)-.25f*Sin(a)*Sin(a))),
                      Bind(bone),ring<2?wire:ring<7?boot:flint,.87f+.18f*Sin(a));
            }
            if(ring>0)Join(n);
        }
    }
    void BuildHand(int i,int s,string side,int palm,V hand,bool packaged){
        if(!packaged){
        Egg(palm,hide,hand-Y(.069f),.074f,.096f,.034f,20,-5*s);
        Egg(palm,flesh,hand+P(-s*.037f,-.068f,.024f),.042f,.063f,.024f,16,-24*s);
        Egg(palm,hide,hand+P(s*.041f,-.085f,.016f),.032f,.064f,.021f,14,12*s);
        }
        for(int j=0;j<5;j++){
            bool thumb=j==0;
            float x=thumb?-.056f:(j-2.49f)*.0385f;
            V knuckle=hand+P(s*x,thumb?-.053f:-.148f+.0093f*Abs(j-2),thumb?.023f:.005f*Abs(j-2));
            float len=lengths[j]*(i==1?1.017f:1),r=diameters[j];
            float first=len*(thumb?.36f:.44f),second=len*(thumb?.33f:.307f),third=len-first-second;
            V pip=knuckle-Y(first),dip=pip-Y(second);
            string name=side+" "+digits[j];
            int a=fingers[i,j]=Bone(name+" base",knuckle,palm);
            int b=middleJoint[i,j]=Bone(name+" hinge",pip,a);
            int c=endJoint[i,j]=Bone(name+" tip",dip,b);
            if(packaged)continue;
            V baseTendon=hand+P(s*x*.38f,.028f,-.027f);
            Cord(palm,flint,.0054f,new[]{baseTendon,hand+P(s*x*.53f,-.039f,-.033f),
                hand+P(s*x*.83f,-.088f,-.031f),knuckle-Z(r*.75f)},.61f,8);
            Egg(palm,hide,knuckle+Y(.015f),r*1.12f,.036f,r*1.22f,12);
            Egg(a,hide,knuckle,r*1.1f,r*1.07f,r*1.14f,12);
            Phalanx(a,b,knuckle,first,r,false);
            Egg(b,flesh,pip,r*.94f,r*.96f,r,12);
            Phalanx(b,c,pip,second,r*.91f,false);
            Egg(c,hide,dip,r*.86f,r*.93f,r*.89f,12);
            Phalanx(c,-1,dip,third,r*.835f,true);
            Talon(c,dip,third,r*.835f,j);
        }
    }
    void PoseDigits(int i,int s,Action a){
        for(int j=0;j<5;j++){
            bool thumb=j==0;
            float f=j/4f;
            float wave=Sin(1.34f*a.time-1.16f*j+s*.73f);
            float tense=Clamp01(.17f+.095f*wave+.14f*f+.11f*a.creep+.16f*a.run+.15f*a.stare+.36f*a.tuck+.2f*a.skitter);
            if(a.run>0){
                float follow=Sin(a.phase+i*PI-.66f-.17f*j);
                tense=Lerp(tense,.49f+.221f*f+.096f*follow+.044f*s,a.run*(1-a.tuck)*(1-a.dive));
            }
            if(a.window)tense=.13f+.076f*wave+.067f*f;
            tense=Lerp(tense,.065f,a.extend);
            tense=Lerp(tense,.94f-.11f*f,Clamp01(a.capture+.28f*a.force));
            tense=Lerp(tense,.245f+.061f*wave,a.crawl);
            if(a.lastLook>0||a.slack>0){
                // Distal fingers claw at the pavement before losing tension.
                float flex=Clamp01(.56f*a.lastLook*(.35f+.65f*f));
                tense=Lerp(tense,.85f,flex);
                tense=Lerp(tense,.065f+.09f*f,a.slack);
            }
            float spread=thumb?-44+26*tense:(j-2.43f)*(5+6*a.extend+5*a.coil)*(1-.71f*tense);
            joints[fingers[i,j]].localRotation=Q.Euler(thumb?-32-21*tense:-3-27*tense,thumb?-s*42:s*(j-2)*2,spread*s);
            joints[middleJoint[i,j]].localRotation=Q.Euler(-5-(thumb?35:55)*tense,0,thumb?19*s:0);
            joints[endJoint[i,j]].localRotation=Q.Euler(-9-38*tense,0,thumb?s*11:0);
        }
    }
}
