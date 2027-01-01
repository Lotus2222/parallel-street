using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Plain {
        static void Conveyor(){
            Begin("PN Conveyor");
            const float z=38.25f;
            float y=G(z)+7.39f;
            V At(float x)=>new V(x,y,z);
            var bend=At(26);
            V east=new V(114,y,367),west=new V(-101,y,115);
            float[] cross={-26,-8.5f,8.5f,26};
            foreach(float x in cross)PipeRack.Pier(At(x),Z,true);
            for(int j=1;j<cross.Length;j++)
                PipeRack.Span(At(cross[j-1]),At(cross[j]),0,j==2);
            PipeRack.Access(At(8.5f));
            PipeRack.Transfer(bend);
            PipeRack.Transfer(At(-26));
            PipeRack.Run(bend,east,21);
            PipeRack.Run(At(-26),west,6);
            PipeRack.PumpHouse(west);
            Finish(false);
        }

        static class PipeRack {
            const int rust=0x825238,iron=0x343c43,web=0x758182,cap=0x53616a,
                      foot=0x676867,stone=0x9b9c91,rail=0xc18c3e,light=0xffbc69;
            const float width=.926f,depth=1.29f;
            static void BoxAt(V p,float x,float y,float z,int c,int k=Steel)
                =>PlainBox(p,X*(x*.5f),Y*(y*.5f),Z*(z*.5f),c,k);
            public static void Pier(V p,V across,bool near){
                float ground=p.z<55?G(p.z)-.47f:-5.34f;
                int k=near?Steel:Works;
                V low=new V(p.x,ground,p.z);
                for(int s=-1;s<=1;s+=2){
                    V d=across*(s*.807f);
                    Edge(low+d,p+d-Y*.23f,.467f,stone,k);
                    BoxAt(low+d+Y*.55f,.81f,1.4f,.81f,foot,k);
                    if(near){
                        BoxAt(low+d+Y*1.26f,.91f,.16f,.91f,stone);
                        BoxAt(p+d-Y*.157f,.642f,.178f,.643f,iron);
                        for(int i=0;i<3;i++)
                            BoxAt(low+d+Y*(2.36f+2.17f*i),.492f,.06f,.492f,foot);
                    }
                }
                V arm=p-Y*.433f;
                Edge(arm-across*1.427f,arm+across*1.427f,.46f,stone,k,.64f);
                Edge(arm-across*.807f-Y*3.81f,arm+across*.807f-Y*3.81f,.33f,foot,k);
            }
            public static void Run(V a,V b,int bays){
                V across=V.Cross((b-a).normalized,Y);
                for(int i=1;i<=bays;i++){
                    V p=V.Lerp(a,b,(i-1f)/bays),q=V.Lerp(a,b,(float)i/bays);
                    // The first field pier is beyond the far canal bank.
                    Pier(q,across,i<=3);
                    Span(p,q,i<=3?1:i<=9?2:3,i%5==2);
                }
            }

            // The service catwalk occupies the south edge of the upper chord.
            // All the lower webs are open, including directly above the street.
            public static void Span(V a,V b,int lod,bool lamps){
                int k=lod>1?Works:Steel;
                V t=(b-a).normalized,r=V.Cross(t,Y),h=Y*depth;
                int bays=CeilToInt(V.Distance(a,b)/(lod==3?4.5f:2.38f));
                V step=(b-a)/bays;
                float gauge=lod==0?.103f:lod==1?.122f:lod==2?.168f:.224f;
                for(int s=-1;s<=1;s+=2){
                    V d=r*(width*s);
                    Edge(a+d,b+d,.172f,iron,k);
                    Edge(a+d+h,b+d+h,.163f,cap,k);
                    if(lod==0){
                        Edge(a+d+Y*.078f,b+d+Y*.078f,.042f,web,k,.262f);
                        Edge(a+d+h-Y*.074f,b+d+h-Y*.074f,.049f,iron,k,.228f);
                    }
                    for(int j=0;j<bays;j++){
                        V start=a+d+step*j;
                        Edge(start,start+h,gauge,web,k);
                        Edge(start+h*(j%2),start+step+h*(1-j%2),gauge,(j%5==0)?rust:web,k);
                        if(lod==0){
                            V node=start+h*(j%2);
                            PlainBox(node,t*.144f,Y*.109f,r*.061f,cap,k);
                            Tube(node+r*.071f,node-r*.071f,.033f,iron,k,6,-1,true);
                        }
                    }
                }
                V bed=a+h+Y*.13f;
                PlainBox(bed+(b-a)*.5f,(b-a)*.5f,Y*.071f,r*1.046f,cap,k);
                V pipe=bed+r*.311f+Y*.431f;
                Tube(pipe,pipe+(b-a),.344f,web,k,lod==0?14:7,-1,true);
                if(lod<=1){
                    V supply=bed-r*.216f+Y*.275f;
                    Tube(supply,supply+(b-a),.117f,rust,k,8,-1,true);
                    V railBase=bed-r*1.029f;
                    for(int j=0;j<2;j++){
                        V end=railBase+Y*(.541f+.492f*j);
                        Edge(end,end+(b-a),.043f,j==0?cap:rail,k);
                    }
                    Edge(railBase+Y*.114f,railBase+Y*.114f+(b-a),.129f,rust,k,.068f);
                    for(int j=0;j<bays;j++){
                        V station=a+j*step;
                        Edge(station-r*width,station+r*width,.123f,iron,k);
                        Edge(station-r*width+h,station+r*width+h,.135f,web,k);
                        if(lod==0){
                            V span=r*(width*(j%2==0?1:-1));
                            Edge(station+span,station+step-span,.071f,cap,k);
                            Edge(station-r*width+h+step*.5f,station+r*width+h+step*.5f,.088f,iron,k);
                        }
                        V post=railBase+step*j;
                        Edge(post,post+Y*1.036f,.047f,cap,k);
                        if(j%2==0){
                            V collar=pipe+step*j+t*.21f;
                            Tube(collar-t*.089f,collar+t*.089f,.389f,cap,k,12,-1,true);
                            Edge(collar-Y*.331f-r*.43f,collar-Y*.331f+r*.43f,.118f,iron,k);
                        }
                    }
                }
                if(lamps){
                    V p=V.Lerp(a,b,.284f)+h-Y*.144f;
                    Edge(p-r*.56f,p+r*.56f,.171f,iron,k);
                    Edge(p-r*.443f-Y*.105f,p+r*.443f-Y*.105f,.123f,light,GoldLight);
                }
            }

            public static void Access(V p){
                V deck=p-Y*.21f-Z*1.47f;
                BoxAt(deck,2.418f,.154f,1.416f,cap);
                for(int s=-1;s<=1;s+=2){
                    V side=deck+X*(s*1.139f);
                    Edge(side-Z*.661f,side+Y*1.13f-Z*.661f,.053f,iron,Steel);
                    Edge(side+Y*1.13f-Z*.661f,side+Y*1.13f+Z*.619f,.049f,rail,Steel);
                    Edge(side-Z*.586f,deck+Z*.63f-Y*1.35f,.113f,web,Steel);
                    V hand=deck-Z*.661f+X*(s*.363f);
                    Edge(hand,hand+Y*1.132f,.054f,cap,Steel);
                    for(int j=0;j<2;j++){
                        V height=Y*(.671f+j*.46f);
                        Edge(hand+height,side+height-Z*.661f,.049f,rail,Steel);
                    }
                }
                V low=deck-Z*.695f-Y*6.62f;
                for(int s=-1;s<=1;s+=2){
                    V d=X*(s*.332f);
                    Edge(low+d,low+d+Y*7.76f,.058f,web,Steel);
                    for(int j=0;j<4;j++)
                        Edge(low+d+Y*(j*1.64f),low+d+Y*(j*1.64f)+Z*1.37f,.056f,iron,Steel);
                }
                for(int i=0;i<22;i++){
                    V rung=low+Y*(.15f+i*.301f);
                    Tube(rung-X*.34f,rung+X*.34f,.028f,rail,Steel,6);
                }
                // The cage opens onto the intermediate landing.
                for(int i=0;i<5;i++){
                    V origin=low+Y*(2.02f+i*1.1f);
                    V Rim(int j)=>origin+.433f*(X*Cos(j*PI/10)-Z*Sin(j*PI/10));
                    for(int j=0;j<10;j++){
                        Edge(Rim(j),Rim(j+1),.045f,cap,Steel);
                        if(i>0&&j%3==2)Edge(Rim(j),Rim(j)-Y*1.1f,.032f,cap,Steel);
                    }
                    Edge(Rim(0),origin+X*.30f,.047f,iron,Steel);
                    Edge(Rim(10),origin-X*.30f,.047f,iron,Steel);
                }
                BoxAt(deck+X*.9f+Y*.56f,.39f,.92f,.637f,iron);
                BoxAt(deck+X*.9f+Y*.57f-Z*.325f,.346f,.815f,.058f,web);
                BoxAt(deck+X*.89f+Y*1.13f-Z*.158f,.133f,.131f,.13f,light,GoldLight);
            }

            public static void Transfer(V p){
                BoxAt(p+Y*.987f,3.61f,2.196f,3.68f,cap);
                BoxAt(p+Y*2.211f,3.938f,.265f,3.921f,iron);
                for(int i=-2;i<=2;i++){
                    BoxAt(p+Y*.997f+X*(.764f*i)-Z*1.852f,.097f,2.211f,.1f,web);
                    BoxAt(p+Y*1.216f+X*(.762f*i)-Z*1.91f,.569f,.71f,.062f,i==0?rust:iron);
                }
            }
            public static void PumpHouse(V p){
                BoxAt(p-Y*3.19f,15,12.86f,9.1f,cap,Works);
                BoxAt(p+Y*3.31f,15.82f,.42f,9.69f,iron,Works);
                for(int j=-3;j<=3;j++)
                    BoxAt(p+X*(j*1.86f)-Z*4.62f+Y*.46f,1.26f,1.54f,.26f,j==2?light:iron,j==2?GoldLight:Works);
            }
        }
    }
}