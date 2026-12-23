using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;

public static partial class BuildLane
{
    static partial class Aero
    {
        // A pair of hinged wings with separate forewings and hindwings.
        static void Swallowtail(V p,int id,float scale){
            Begin("AQ swallowtail "+id,p.x,p.y,p.z);
            Transform body=group;
            motion.bodies.Add(body);motion.rests.Add(p);
            Tube(new V(0,0,-.052f)*scale,new V(0,0,.044f)*scale,.006f*scale,0x251711,0,7,.011f*scale,true);
            Pod(new V(0,0,.043f)*scale,.012f*scale,.011f*scale,.013f*scale,0x241a14,0,8);
            for(int s=-1;s<=1;s+=2)Tube(new V(0,.004f,.044f)*scale,new V(.012f*s,.029f,.083f)*scale,.0012f*scale,0x241811,0,4);
            Done(false);
            for(int s=-1;s<=1;s+=2){
                Begin("AQ wing "+id+" "+s);
                group.SetParent(body,false);group.localPosition=V.zero;
                motion.wings.Add(group);
                V P(float x,float y)=>new V(s*x,.006f,y)*scale;
                void Fan(params V[] outline){
                    for(int i=1;i<outline.Length-1;i++){
                        V o=outline[0],a=outline[i],b=outline[i+1];
                        Face(o,a,b,0x251d25,daisy);
                        V inner=V.Lerp(o,(a+b)/2,.187f);
                        V inset=V.up*.0011f*scale;
                        V x=V.Lerp(o,V.Lerp(a,b,.072f),.78f),y=V.Lerp(o,V.Lerp(a,b,.928f),.761f);
                        for(int k=-1;k<=1;k+=2)Face(inner+inset*k,x+inset*k,y+inset*k,i%2==0?0xffcb0f:0xff9b05,daisy);
                        V pt=V.Lerp(o,(a+b)/2,.912f);
                        Pod(pt,.0031f*scale,.0019f*scale,.0039f*scale,white,daisy,6);
                    }
                }
                Fan(P(.003f,.009f),P(.013f,.036f),P(.051f,.072f),P(.107f,.104f),P(.115f,.099f),P(.102f,.058f),P(.095f,.024f),P(.083f,.012f),P(.054f,-.011f),P(.014f,-.017f));
                Fan(P(.002f,-.011f),P(.069f,.011f),P(.086f,-.012f),P(.078f,-.041f),P(.062f,-.059f),P(.044f,-.062f),P(.022f,-.053f),P(.007f,-.034f));
                Face(P(.067f,-.049f),P(.077f,-.092f),P(.048f,-.057f),0x301821,daisy);
                Done(false);
            }
        }
    }
}
