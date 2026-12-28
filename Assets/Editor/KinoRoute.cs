using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static void LastTrolley(Transform root){
        Folder("25a   Cinema service",root);
        const float y=courtLevel;
        const int carbon=0x403943,cream=0xedd8a2,blue=0x297581,green=0x384e59;
        Begin("Two contact wires");
        for(int j=0;j<=15;j++){
            float x=SignalTrolley.first+SignalTrolley.span*j;
            V v=new V(x,y-.119f,Bend(x)+3.61f);
            V head=v+V.up*6.32f;
            Tube(v,head+V.up*.37f,.122f,0x697680,metal,10,.074f,true);
            Tube(v,v+V.up*.862f,.168f,green,worn,10);
            Tube(head,head-V.forward*4.24f,.058f,green,metal);
            Tube(head-V.up*1.198f,head-V.forward*3.93f,.039f,green,metal);
            for(int s=-1;s<=1;s+=2){
                V pivot=SignalTrolley.WireAt(x,s);
                Tube(pivot,pivot+V.up*.286f,.064f,carbon,metal,8);
                Tube(pivot+V.up*.066f,pivot+V.up*.228f,.109f,cream,panel);
                if(j==15)continue;
                for(int k=0;k<8;k++){
                    float t=x+SignalTrolley.span*k/8;
                    Tube(SignalTrolley.WireAt(t,s),SignalTrolley.WireAt(t+SignalTrolley.span/8,s),.022f,carbon,metal,6);
                }
            }
        }
        Finish(false);
        // A shallow shelter on the opposite pavement; its location follows the bend.
        float at=SignalTrolley.stop;
        float yaw=-Atan2(Bend(at+3)-Bend(at-3),6)*Rad2Deg;
        Begin("Stop for the evening show",at,y+.131f,Bend(at)+3.656f,yaw);
        B(0,1.192f,.688f,7.319f,2.431f,.106f,0x3e515c,metal);
        for(int k=-2;k<=2;k++){
            float x=k*1.413f;
            B(x,1.179f,.617f,1.31f,2.189f,.044f,0x4e6975,reflecting);
            if(Abs(k)==2)PrintFace(new V(x,1.238f,.581f),V.back,1.189f,1.956f,k>0?1:2,true);
        }
        for(int s=-1;s<=1;s+=2){
            B(3.557f*s,1.27f,-.593f,.103f,2.72f,.116f,green,worn);
            B(1.51f*s,.261f,.166f,.136f,.544f,.468f,carbon,worn);
        }
        B(0,.554f,.178f,3.963f,.108f,.512f,0xa6714a,worn);
        B(0,2.461f,.092f,7.663f,.251f,1.989f,green,worn);
        B(0,2.634f,.106f,7.841f,.16f,2.211f,cream,worn);
        B(0,2.311f,-.623f,3.478f,.085f,.198f,0xffc689,luminous);
        B(-4.513f,1.953f,-.595f,.102f,3.926f,.108f,green,metal);
        B(-4.513f,3.559f,-.595f,1.91f,.627f,.161f,0x2f4556,metal);
        PrintFace(new V(-4.513f,3.559f,-.688f),V.back,1.825f,.572f,12,true);
        Finish();

        // Keep the tyres and collectors as separate children of the sprung body.
        Begin("Route 7");solid=false;
        var bus=group;
        const int rubber=0x211e28;
        B(0,.896f,0,10.866f,.932f,2.409f,blue,worn);
        B(0,1.369f,0,10.976f,.217f,2.467f,cream,panel);
        B(0,1.536f,0,10.97f,.129f,2.47f,0xb44b37,worn);
        B(0,2.148f,0,10.879f,1.151f,2.304f,carbon,metal);
        B(0,2.783f,0,10.908f,.254f,2.428f,cream,worn);
        Orbital.Tray(0,2.934f,0,10.961f,.276f,2.516f,.341f,0xc5b697,panel,.111f);
        B(.111f,3.105f,0,3.394f,.279f,1.405f,green,metal);
        for(int end=-1;end<=1;end+=2){
            float x=end*3.65f;
            B(x,3.097f,0,1.216f,.084f,1.311f,0x8b8478,metal);
            B(x,3.152f,0,1.09f,.091f,1.204f,0xcebb9f,panel);
            for(int i=-3;i<=3;i++)
                B(x+.133f*i,3.196f,0,.039f,.06f,1.126f,0xb3a690,metal);
        }
        for(int i=-6;i<=6;i++)B(.097f+i*.237f,3.256f,0,.087f,.065f,1.24f,0x8a837c,metal);
        for(int s=-1;s<=1;s+=2){
            B(0,.63f,1.219f*s,10.881f,.067f,.059f,0xbec694,metal);
            for(int j=0;j<10;j++){
                float x=(j-4.5f)*1.062f;
                if(s>0&&(j==0||j==4||j==9)){
                    B(x,1.571f,1.214f,1.04f,2.275f,.075f,carbon,metal);
                    for(int k=-1;k<=1;k+=2){
                        B(x+.246f*k,1.62f,1.254f,.443f,2.086f,.064f,cream,panel);
                        B(x+.246f*k,2.021f,1.299f,.323f,.967f,.05f,0x694d41,metal);
                    }
                    continue;
                }
                B(x,2.133f,1.18f*s,.953f,1.029f,.083f,j==0||j==9?0x4b525b:j%3==2?0xd68647:0xffc276,j==0||j==9?reflecting:lighted);
                B(x,2.379f,1.228f*s,.953f,.069f,.048f,carbon,metal);
                B(x+.509f,2.151f,1.205f*s,.077f,1.123f,.091f,cream,worn);
                if(j!=0)B(x-.136f,1.736f,1.236f*s,.361f,.238f,.042f,0x79514a,metal);
            }
            B(s*5.446f,2.123f,0,.154f,1.027f,2.169f,0x31465b,reflecting);
            B(s*5.514f,2.11f,0,.079f,1.261f,.071f,cream,worn);
            B(s*5.471f,.59f,0,.146f,.23f,2.445f,rubber,metal);
            for(int h=-1;h<=1;h+=2){
                V pos=new V(s*5.456f,.957f,h*.864f);
                Tube(pos-V.right*.084f*s,pos+V.right*.079f*s,.195f,carbon,metal,12,-1,true);
                Tube(pos+V.right*.079f*s,pos+V.right*.119f*s,.144f,s<0?0xffe7ad:0xff5233,luminous,14,-1,true);
            }
            B(s*5.492f,2.716f,0,.102f,.413f,1.893f,green,metal);
            PrintFace(new V(s*5.556f,2.716f,0),V.right*s,1.776f,.358f,12,true);
        }
        PrintFace(new V(-2.68f,2.105f,-1.261f),V.back,.748f,.732f,13,true);
        for(int j=-2;j<=2;j++)B(4.524f,.988f+j*.068f,-1.226f,1.196f,.042f,.047f,carbon,metal);
        B(0,.374f,0,9.993f,.227f,1.949f,carbon,metal);
        // A close contact patch on the lane, separate from the static courtyard shadow bake.
        B(0,.011f,0,10.836f,.013f,2.294f,0x292332,laneSurface);
        Finish(false);
        var controller=bus.gameObject.AddComponent<SignalTrolley>();
        controller.wheels=new Transform[4];
        controller.booms=new Transform[2];controller.shoes=new Transform[2];
        for(int i=0;i<4;i++){
            int s=(i%2)*2-1;
            Begin("Route 7 tyres "+i,i<2?-2.93f:2.93f,.512f,1.179f*s);
            group.SetParent(bus,false);solid=false;
            Tube(V.back*.177f,V.forward*.177f,.512f,rubber,metal,26,-1,true);
            Tube(V.forward*(s*.179f),V.forward*(s*.203f),.279f,0x948475,worn,18,-1,true);
            Tube(V.forward*(s*.201f),V.forward*(s*.238f),.156f,green,metal,14,-1,true);
            for(int k=0;k<7;k++){
                V p=new V(.209f*Cos(k*PI*2/7),.209f*Sin(k*PI*2/7),s*.198f);
                Tube(p,p+V.forward*(s*.029f),.026f,rubber,metal,6,-1,true);
            }
            Finish(false);
            controller.wheels[i]=group;
        }
        for(int j=0;j<2;j++){
            int s=j*2-1;
            Begin("Route 7 contact pole "+j,0,3.296f,.335f*s);
            group.SetParent(bus,false);solid=false;
            Tube(V.zero,V.up*SignalTrolley.poleLength,.051f,carbon,metal,8,.033f,true);
            Tube(V.zero,V.up*.642f,.117f,0x584d44,metal,8);
            Finish(false);controller.booms[j]=group;
            Begin("Route 7 slider "+j);
            group.SetParent(bus,false);solid=false;
            B(0,0,0,.348f,.115f,.079f,0x39353c,metal);
            Finish(false);controller.shoes[j]=group;
        }
        controller.Animate(13.63f);
    }
}
