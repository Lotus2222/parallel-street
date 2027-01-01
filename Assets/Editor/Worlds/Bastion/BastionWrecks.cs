using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // Stripped shells, re-used in distant pockets at a lower level of detail.
            // +Z points towards the grille. A bare cab shows through on both sides.
            static void Wrecks(){
                void Pool(int type,int col,V[] poses,float[] angles){
                    bool truck=type==0,wreck=type==2,open=type==1;
                    Transform source=new GameObject("Fort - wreck "+type).transform;
                    source.SetParent(parent,false);
                    var lod=source.gameObject.AddComponent<LODGroup>();
                    LOD[] levels=new LOD[2];
                    for(int level=0;level<2;level++){
                        bool near=level==0;
                        Begin("Fort - coachwork "+type+"-"+level);
                        Slab(new V(0,.394f,0),1.977f,.326f,5.089f,coal,darkIron);
                        Slab(new V(0,.518f,0),2.078f,.153f,5.24f,col,enamel);
                        V a=new V(0,.977f,1.226f),b=new V(.045f,truck?1.931f:1.689f,.396f);
                        V c=new V(-.121f,wreck?1.219f:b.y-.061f,truck?-.607f:-1.19f);
                        V d=new V(0,1.029f,truck?-.68f:-1.77f);
                        V Side(V p,int s,float scale)=>p+X*s*scale;
                        for(int s=-1;s<=1;s+=2){
                            Beam(Side(a,s,1.017f),Side(b,s,.89f),.097f,col,enamel);
                            Beam(Side(c,s,.877f),Side(b,s,.89f),.127f,col,enamel);
                            Beam(Side(c,s,.877f),Side(d,s,1.024f),.173f,col,enamel);
                            if(!truck)Beam(new V(1.008f*s,1.021f,-.279f),V.Lerp(b,c,.429f)+X*s*.879f,.102f,iron);
                            for(int q=-1;q<=1;q+=2){
                                V hub=new V(1.019f*s,.476f,1.678f*q);
                                bool missing=(s==q&&wreck)||(open&&q==1&&s<0);
                                if(!missing){
                                    Tube(hub-X*s*.171f,hub+X*s*.161f,.489f,0x261f1b,tyre,near?20:9,-1,true);
                                    Tube(hub+X*s*.162f,hub+X*s*.179f,.286f,rust,steel,near?15:7,-1,true);
                                    if(near)Ring(hub+X*s*.191f,Z*.271f,Y*.271f,.033f,lime,steel,16);
                                }
                                Tube(hub-X*s*.161f,hub+X*s*.203f,.143f,coal,steel,9,-1,true);
                                V rail=new V(s*1.007f,1.019f,1.688f*q);
                                Slab(rail,.167f,.224f,1.876f,col,enamel,near?.061f:0);
                                Slab(rail-Y*.195f+Z*q*.746f,.234f,.396f,.395f,col,enamel);
                                if(near){
                                    V last=hub+X*s*.047f-Z*.537f;
                                    for(int j=1;j<=10;j++){
                                        V r=hub+X*s*.051f-Z*(.537f*Cos(PI*j/10))+Y*(.51f*Sin(PI*j/10));
                                        Beam(last,r,.081f,col,enamel);last=r;
                                    }
                                }
                            }
                            V door=new V(1.016f*s,.806f,.091f);
                            if(!(wreck&&s==1))Slab(door,.128f,.496f,1.808f,col,enamel);
                            if(near){
                                if(!(wreck&&s==1)){
                                    Slab(door+X*s*.072f-Y*.099f,.043f,.058f,1.839f,silver);
                                    Slab(door+X*s*.101f+Y*.135f-Z*.57f,.059f,.061f,.239f,coal);
                                    Beam(door+X*s*.076f-Z*.813f-Y*.224f,door+X*s*.076f-Z*.813f+Y*.233f,.023f,ink);
                                }
                                Slab(new V(s*.506f,.894f,-.246f),.76f,.825f,.255f,0x4b3427,tyre,.079f);
                                Slab(new V(.841f*s,.843f,-2.617f),.283f,.217f,.079f,0x8e1f12,paintMetal);
                                V spot=new V(.826f*s,.877f,2.611f);
                                Tube(spot-Z*.151f,spot+Z*.071f,.196f,silver,steel,16,-1,true);
                                Tube(spot,spot+Z*.092f,.164f,s<0&&open?ink:0xb8b197,paintMetal,16,-1,true);
                            }
                        }
                        PlainBox((b+c)*.5f+Y*.046f,X*.936f,Y*.058f,(b-c)*.516f,truck?ivory:col,enamel);
                        Slab(new V(0,.866f,2.512f),1.994f,.444f,.212f,col,enamel);
                        Slab(new V(0,.837f,2.636f),1.329f,.379f,.042f,ink,darkIron);
                        if(near)for(int i=0;i<5;i++)Slab(new V(0,.691f+i*.072f,2.671f),1.328f,.023f,.028f,silver);
                        Slab(new V(0,.789f,-2.522f),2.161f,.561f,.187f,col,enamel);
                        Slab(new V(0,.496f,-2.657f),2.278f,.183f,.163f,iron);
                        PlainBox(new V(-.057f,.461f,2.674f),X*1.129f+Y*.089f,Y*.107f,Z*.1f,silver,steel);
                        V hood=open?new V(.061f,.999f,1.158f):new V(0,.053f,1.452f);
                        PlainBox(a+Y*.053f+hood*.5f,X*.982f,Y*.064f,hood*.502f,col,enamel);
                        if(open){
                            Slab(new V(.027f,.719f,1.884f),1.527f,.351f,1.211f,coal);
                            Slab(new V(.044f,.887f,1.827f),.937f,.341f,.891f,rust);
                        }
                        if(truck){
                            Slab(new V(0,.897f,-.667f),2.024f,.753f,.127f,col,enamel);
                            if(near){
                                Tube(new V(.237f,.694f,-1.986f),new V(.237f,.893f,-1.986f),.561f,ink,tyre,18,-1,true);
                                Tube(new V(.237f,.714f,-1.986f),new V(.237f,.921f,-1.986f),.274f,rust,steel,14,-1,true);
                                for(int i=-2;i<=2;i++)Beam(new V(i*.317f,1.178f,-.627f),new V(i*.317f,1.873f,-.627f),.054f,rust);
                            }
                        }else Slab(new V(.041f,.978f,-2.104f),1.956f,.123f,.982f,col,enamel);
                        if(near){
                            Slab(new V(0,.982f,.861f),1.886f,.224f,.297f,ink,tyre);
                            Ring(new V(.491f,1.169f,.589f),X*.212f,Y*.166f-Z*.143f,.032f,ink,tyre,16);
                            if(open)Slab(new V(0,1.867f,-.31f),.707f,.229f,.246f,0xd5ac4c,enamel,.06f);
                        }
                        Finish(near);
                        group.SetParent(source,false);
                        levels[level]=new LOD(near?.082f:.007f,new Renderer[]{group.GetComponent<Renderer>()});
                    }
                    lod.SetLODs(levels);lod.RecalculateBounds();
                    for(int j=0;j<poses.Length;j++){
                        V p=poses[j];float x=p.x,z=p.z;
                        var model=j==0?source:Object.Instantiate(source,parent);
                        float h=Dune(x,z).y;
                        if(Abs(x-Spine(z))<6.98f)h=Max(h,Grade79(z)-.021f*x);
                        model.position=new V(x,h+p.y,z);
                        model.rotation=Quaternion.Euler(j==0?2.33f:-5.36f,angles[j],wreck?-12.843f:truck?5.63f:-4.25f);
                    }
                }
                Pool(0,0x358186,new[]{new V(-3.478f,-.238f,65.12f),new V(7.253f,-.62f,81.73f),new V(-9.347f,-.745f,104.3f)},new[]{125f,-86f,29f});
                Pool(1,0xcb8026,new[]{new V(4.41f,-.219f,68.614f),new V(-6.66f,-.651f,87.374f)},new[]{-116f,31f});
                Pool(2,0x863522,new[]{new V(-1.76f,-.242f,73.43f),new V(8.746f,-.541f,63.596f),new V(2.496f,-.56f,95.721f)},new[]{151f,-54f,-97f});
            }
        }
    }
}
