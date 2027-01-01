using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public sealed partial class HollowBody {
    const int hemCount=38;
    readonly V[,] hem=new V[2,hemCount];
    void Side(int i,int s,bool packaged){
        var side=i==0?"L":"R";
        var a=P(.104f*s,1.043f,0);var b=P(.104f*s,.57f,0);var c=P(.104f*s,.097f,0);
        int thigh=hip[i]=Bone(side+" leg",a,pelvis);
        int shin=knee[i]=Bone(side+" shin",b,thigh);
        int foot=ankle[i]=Bone(side+" foot",c,shin);
        int rag=flap[i]=Bone(side+" split coat",P(s*.088f,1.163f,-.019f),pelvis);
        var shoulder=P(.249f*s,1.689f,-.005f);
        var hing=shoulder-Y(.514f);var hand=hing-Y(.571f);
        int up=arm[i]=Bone(side+" humerus",shoulder,ribs);
        int low=elbow[i]=Bone(side+" radius",hing,up);
        int palm=wrist[i]=Bone(side+" palm",hand,low);
        BuildHand(i,s,side,palm,hand,packaged);
        if(packaged)return;
        Barrel(thigh,shin,a+Y(.068f),b,boot,.099f,new[]{.4f,.82f,1,1.04f,1,.88f,.75f,.66f,.61f,.57f},1.16f);
        Egg(shin,wire,b,.065f,.073f,.071f);
        Egg(shin,hide,b+Z(.047f),.046f,.052f,.037f);
        Barrel(shin,foot,b,c,flint,.067f,new[]{.82f,.94f,1,.96f,.87f,.79f,.65f,.53f,.47f,.58f},1.17f);
        Cord(shin,hide,.016f,new[]{b+Z(.043f),b+P(.019f*s,-.159f,.064f),c+P(0,.143f,.029f),c+Z(.022f)},.56f);
        for(int j=0;j<3;j++){
            V band=b-Y(.072f+j*.021f);
            Link(shin,j==1?rust:soot,band,band-Y(.012f),.076f,1,20);
        }
        Egg(foot,boot,c+P(0,-.035f,.054f),.067f,.063f,.137f,18);
        Egg(foot,wire,c+P(0,-.062f,.119f),.079f,.039f,.089f,16);
        for(int j=-2;j<=2;j++){
            V toe=c+P(.029f*j,-.075f,.166f);
            Link(foot,hide,toe,toe+P(j*.011f,-.017f,.071f-.011f*Abs(j)),.019f,.21f);
        }
        // Uneven weight and fluting keep the divided apron separate from the legs.
        for(int j=0;j<16;j++){
            float f=j/15f;
            for(int k=0;k<hemCount;k++){
                float angle=k*tau/hemCount;
                float fold=.012f*Cos(8*angle-2*f)+.007f*Sin(13*angle+f);
                float bottom=.47f+.104f*Cos(angle)+.035f*Sin(7*angle)+.07f*s-.055f*Cos(3*angle);
                V p=P(s*(.109f+.029f*(1-f))+(.104f+fold)*Sin(angle),
                    Lerp(bottom,1.143f,f),-.016f+(.15f+fold+.043f*(1-f))*Cos(angle)-.103f*(1-f)*(1-f));
                if(j==0)hem[i,k]=p-rest[rag];
                Point(p,Bind(rag,pelvis,SmoothStep(0,1,InverseLerp(.71f,1,f))),j==0?wire:soot,.98f+fold*12);
            }
            if(j>0)Join(hemCount);
        }
        Egg(up,soot,shoulder,.117f,.131f,.141f,18,s*13);
        // Calcified roots where the black mantle has grown over the harness.
        for(int j=0;j<(s==1?7:4);j++){
            float f=j/6f;
            V p=shoulder+P(s*(.006f+.077f*f),.065f-.096f*f,.074f-.154f*f);
            V ridge=p+P(s*(.038f+.019f*Cos(4*j)),.077f+.033f*Cos(j*7.45f),-.013f);
            Cord(up,j%3==0?flesh:flint,.029f,new[]{p,ridge,ridge+P(.02f*s,.039f,-.044f)},.035f,12);
        }
        Barrel(up,low,shoulder+Y(.057f),hing,hide,.071f,new[]{.46f,1,1.15f,1.04f,.86f,.79f,.74f,.59f,.56f,.72f},1.12f);
        // Asymmetric shoulder scales and tiny seam fasteners.
        for(int j=0;j<(i==0?4:3);j++){
            V p=shoulder+P(s*(.034f-.005f*j),.025f-j*.044f,-.021f);
            Egg(up,j%2==0?boot:wire,p,.116f-j*.012f,.086f,.15f-.011f*j,16,s*21);
            Egg(up,brass,p+P(.065f*s,0,.103f-.01f*j),.011f,.011f,.009f,8);
        }
        for(int j=0;j<3;j++){
            V q=V.Lerp(shoulder,hing,.36f+.043f*j);
            Link(up,j==1?rust:wire,q,q-Y(.019f),.076f,1,18);
        }
        Egg(low,flint,hing,.057f,.067f,.066f);
        Egg(low,rust,hing+X(.041f*s),.023f,.035f,.035f);
        Barrel(low,palm,hing,hand,hide,.069f,new[]{.74f,.98f,1.04f,.98f,.79f,.73f,.64f,.56f,.49f,.465f,.55f},1.09f);
        for(int k=0;k<5;k++){
            float angle=k*tau/5;
            V d=P(Cos(angle),0,Sin(angle));
            Cord(low,k==1?wire:k%2==0?flesh:hide,.0095f,new[]{hing+d*.04f,hing-Y(.142f)+d*.071f,
                hing-Y(.304f)+d*.053f,hand+Y(.047f)+d*.031f,hand+d*.032f},.5f,7);
        }
        for(int j=0;j<2;j++)Link(low,j==1?rust:soot,hand+Y(.043f+j*.03f),hand+Y(.068f+j*.031f),.042f,1,16);
    }
}
