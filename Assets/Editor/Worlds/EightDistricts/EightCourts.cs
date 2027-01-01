using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        static void Neighbours(int i){
            for(int s=-1;s<=1;s+=2){
                // The kerb drops at the shared bike bay.
                int kerb=i==7?0x53492b:render[i];
                if(s<0)StreetSide(s,2.387f,-13.6f,51.81f,.087f,.134f,kerb,stone);
                else {
                    StreetSide(s,2.387f,-13.6f,3.36f,.087f,.134f,kerb,stone);
                    StreetSide(s,2.387f,5.78f,51.81f,.087f,.134f,kerb,stone);
                }
                for(int j=0;j<5;j++){
                    float z=-1.39f+j*11.83f+(s<0?-.84f:0);
                    V p=P(s*(i==0?2.94f:i==6?2.979f:3.116f),z);
                    if(i==0&&(j+s+1)%2==0){
                        V q=p+V.up*4.26f;
                        Tube(q,q+At(-s*.687f,.235f,0),.053f,trim[i]);
                        Pod(q+At(-s*.68f,.151f,0),.217f,.279f,.219f,porcelain,glow,10);
                    }
                    if(i==0){
                        Tube(p,p+V.up*7.68f,.125f,0x918976,stone,9,.077f);
                        for(int l=0;l<3;l++){
                            V last=p+At(0,6.3f+l*.282f,0);
                            for(int m=1;m<=14&&j<4;m++){
                                float u=m/14f;
                                V q=p+At(0,6.3f+l*.282f-u*.852f-Sin(u*PI)*(.82f+.174f*l),u*11.83f);
                                Tube(last,q,.014f,lead,rail,4);last=q;
                            }
                        }
                    }
                    if(i==1){
                        for(int k=0;k<4;k++){
                            float r=R(.19f,.772f);
                            float dx=R(.65f,2.14f),h=R(4.01f,9.36f),offset=R(-.5f,.5f);
                            Pod(p+At(-s*dx,h,offset+(k-1.5f)*2.65f),r,r,r,Pick(0xffb7b8,0xffdd89,0xb7ebea),181,20);
                        }
                        for(int k=0;k<2;k++){
                            V u=p+V.forward*(k-.5f)*.47f;
                            for(int m=0;m<2;m++){
                                V v=u+V.right*(s*.49f*m),foot=P(v.x,v.z);
                                Disc(foot+V.up*.024f,.082f,.08f,trim[i],rail,12);
                                Tube(foot,v+V.up*1.846f,.044f,paper,rail,10);
                            }
                            V bend=u+V.up*1.846f;
                            for(int m=1;m<=12;m++){
                                float t=m*PI/12;
                                V next=u+At(s*.245f*(1-Cos(t)),1.846f+.245f*Sin(t),0);
                                Tube(bend,next,.044f,paper,rail,10);bend=next;
                            }
                        }
                        for(int k=0;k<7;k++){
                            V rung=p+V.up*(.22f+k*.26f);
                            Tube(rung-V.forward*.235f,rung+V.forward*.235f,.028f,paper);
                        }
                    }
                    if(i==3){
                        B(p.x,p.y+1.27f,z,.356f,2.872f,1.337f,0x737977,rail);
                        for(int l=0;l<11;l++)B(p.x-.196f*s,p.y+1.497f+.072f*l,z,.071f,.042f,1.13f,lead,rail);
                        B(p.x-.193f*s,p.y+1.135f,z,.076f,.133f,1.36f,0xf09e28,glow);
                    }
                    if(i==7||i==6){
                        for(int l=-2;l<=2;l++){
                            V pt=p+At(.018f*s,-.0574f*l,l*.797f);
                            if(i==7){
                                Pod(pt,.716f,.366f,.761f,0x52652d,lawn,8);
                                for(int h=0;h<4;h++)Fungus(pt+At(R(-.56f,.56f),.162f,R(-.54f,.54f)),R(.21f,.634f),Pick(0xcf5629,0xdda232,0xab6238));
                            }else if(l%2==0){
                                int mix=(j*7+s*3+l+7)%5;
                                if(mix==1)continue;
                                GlazePot(pt,R(.72f,mix==2?1.43f:1.11f),mix==0?0x2b7474:mix==3?porcelain:terracotta,mix==4||mix==2);
                            }
                        }
                    }
                }
            }
            if(i==0){
                for(int k=0;k<7;k++){
                    float z=6.33f+.67f*k,x=-.86f;
                    for(int m=0;m<2;m++)Strip(x+m*.581f,x+m*.581f+.017f,z,z+.68f,.024f,0xf5e7a4);
                    Strip(x,x+.598f,z,z+.018f,.025f,paper);
                }
                Strip(-.86f,-.262f,11.02f,11.04f,.024f,paper);
                Pod(P(-1.845f,10.18f,.143f),.146f,.146f,.146f,terracotta,tiles,13);
            }
            if(i==3){
                for(int j=0;j<3;j++){
                    float z=5.5465f+11.83f*j,y=G(z)+6.153f;
                    B(0,y,z,12.38f,.379f,1.69f,lead,rail);
                    for(int s=-1;s<=1;s+=2){
                        B(0,y+.878f,z+s*.812f,11.981f,.119f,.094f,0xe79a32,rail);
                        for(int m=-6;m<=6;m++)B(m,y+.517f,z+s*.812f,.055f,.791f,.055f,lead,rail);
                    }
                    Tube(At(-6,y-.51f,z),At(6,y-.51f,z),.217f,0xa7a799,rail);
                }
            }
            for(int s=-1;s<=1;s+=2)for(int k=0;k<4;k++){
                float z=47.314f+1.143f*k;
                V p=P(s*3.455f,z);
                if(i==1)Pod(At(s*3.8f,G(49)+.614f,z),.36f,.387f,.362f,k%2==0?0xf1a8ae:0xffdb77,tiles,20);
                else if(i!=3)Bush(p+V.up*.496f,At(.401f,.392f,.686f),0x5a762d,186,1.54f);
            }
        }
        static void Courts(int i){
            // The base of the retaining wall meets a promenade and terraced beds.
            if(i!=1){
                B(0,.026f,55,120,.13f,6,render[i],path);
                B(0,.036f,83,6.71f,.15f,51,render[i],path);
                for(int s=-1;s<=1;s+=2)for(int j=0;j<6;j++){
                    float x=s*(6.75f+j*6.75f);
                    B(x,.216f,57.57f,5.47f,.382f,1.44f,trim[i],stone);
                    if(i!=3)Bush(At(x,.566f,57.59f),At(2.388f,.459f,.883f),0x546a35,148,1.719f);
                    B(x,.499f,54.71f,2.429f,.139f,.565f,0x825636,oak);
                    for(int u=-1;u<=1;u+=2)B(x+.902f*u,.28f,54.71f,.122f,.422f,.48f,lead,rail);
                }
            }
            if(i==1){
                for(int s=-1;s<=1;s+=2){
                    B(14*s,.18f,84,6,.59f,67,paper,tiles);
                    Tube(At(8.964f*s,.107f,52),At(8.964f*s,.107f,104),.036f,0xd99c88,rail);
                    for(int j=0;j<28;j++)Pod(At(8.964f*s,.116f,53+1.86f*j),.235f,.243f,.761f,j%3==0?0xff575b:paper,182,12);
                    for(int j=0;j<7;j++){
                        float x=s*13,z=59+j*8;
                        B(x,2.17f,z,.36f,4.6f,.521f,0xffa899,wall);
                        B(x-s*.921f,4.45f,z,2.47f,.219f,.532f,paper,wall);
                        B(x,.606f,z,.581f,.284f,.754f,0x5fa6ae,tiles);
                        B(x,3.988f,z,.39f,.157f,.552f,0xec7063,rail);
                        Edge(At(x,3.639f,z),At(x-s*.831f,4.392f,z),.079f,0xef8270,rail);
                    }
                }
                for(int j=-3;j<=3;j++){
                    float x=j*2.36f;
                    B(x,1.418f,78,2.32f,2.992f,3,paper,wall);
                    for(int k=0;k<7;k++){
                        float y=.21f+.411f*k;
                        B(x,y,70+k,2.346f,.442f,1,0xffd3c3,wall);
                        B(x,y+.234f,69.594f+k,2.293f,.029f,.149f,k==0?0xf38487:porcelain,tiles);
                    }
                    B(x,3.01f,78,2.316f,.21f,3,0xfa949e,wall);
                }
            }
            if(i==0){
                B(-10,.066f,70,13,.186f,20,0x83796b,path);
                for(int j=0;j<6;j++)B(-10,.181f,63+j*2.6f,11,.023f,.079f,paper,wall);
                SchoolCourt();
                B(0,.044f,84,102,.238f,7.274f,0x7f7765,wall);
                for(int s=-1;s<=1;s+=2){
                    for(int t=0;t<8;t++){
                        float x=s*(4.126f+t*5.23f);
                        B(x,.193f,84,2.642f,.031f,.115f,porcelain,wall);
                        Border(x,0,88.73f,4.56f,1.81f,.82f,0x5a642b);
                    }
                }
            }
            if(i==3)Viaduct();
            if(i==6)Allotments();
            if(i==7)Creek();
            if(i==0){
                for(int t=0;t<4;t++){
                    float z=62.59f+t*4.234f,x=-10.43f+t%2*.73f;
                    int c=new[]{0xc5ad81,0x5c6d6b,0x92362b,0xf1dcb3}[t];
                    Tray(x,.776f,z,4.57f,.739f,2.08f,.26f,c,rail);
                    Tray(x,.592f,z,4.68f,.18f,2.117f,.217f,lead,rail);
                    Tray(x-.2f,1.83f,z,2.119f,.104f,1.879f,.169f,c,rail);
                    for(int s=-1;s<=1;s+=2){
                        V a=At(x-.2f+s*1.041f,1.78f,z),b=At(x-.2f+s*(s<0?1.497f:1.806f),1.115f,z);
                        Quad(a-V.forward*.873f,b-V.forward*.972f,b+V.forward*.972f,a+V.forward*.873f,0x24343d,pane);
                        Quad(a+V.forward*.873f,b+V.forward*.972f,At(x-.2f,1.115f,z+.972f),At(x-.2f,1.78f,z+.873f),0x284250,pane);
                        Quad(a-V.forward*.873f,b-V.forward*.972f,At(x-.2f,1.115f,z-.972f),At(x-.2f,1.78f,z-.873f),0x284250,pane);
                        Edge(a-V.forward*.886f,b-V.forward*.984f,.071f,c,rail);
                        CirclePane(x+1.51f*s,.546f,z-1.104f,.394f,0x24252a,rail);
                        CirclePane(x+1.51f*s,.546f,z-1.159f,.216f,0x929187,rail);
                        B(x+.559f*s,.983f,z-1.052f,.231f,.052f,.047f,lead,rail);
                        B(x+2.284f,.93f,z+.626f*s,.046f,.207f,.531f,porcelain,glow);
                        B(x-2.284f,.889f,z+.657f*s,.058f,.242f,.512f,red,rail);
                    }
                    Edge(At(x-.2f,1.115f,z-.99f),At(x-.2f,1.78f,z-.886f),.071f,c,rail);
                    B(x+2.3f,.881f,z,.068f,.251f,.672f,lead,rail);
                    B(x+.991f,1.184f,z-1.042f,.31f,.164f,.25f,c,rail);
                }
            }
            if(i!=1&&i!=3)for(int s=-1;s<=1;s+=2)for(int row=0;row<2;row++)for(int k=0;k<4;k++){
                float x=s*((i==6?24:i==7?19:21)+row*10+R(-1.12f,1.12f));
                LowerTree(At(x,0,60.5f+row*2.61f+k*6.46f),R(5.73f,9.28f),Pick(0x61742c,0x476a38));
            }
        }
    }
}
