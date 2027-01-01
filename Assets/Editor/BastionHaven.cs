using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public static partial class BuildLane {
    static partial class Trio {
        public static partial class Bastion {
            // A salvaged fuselage is slung transversely across the upper floor.
            // Separate longitudinal stringers and frames carry the window openings.
            static void TubeHome(V p,float length,int tint,bool cargo){
                V star=p+X*(length*.5f),port=p-X*(length*.5f);
                const float r=1.464f;
                Tube(port,star,r,tint,enamel,36,-1,true);
                Tube(port-X*1.013f,port,r*.604f,0x977c60,enamel,28,r,true);
                Tube(port-X*1.41f,port-X, .68f,iron,steel,24,r*.603f,true);
                Tube(star,star+X*.807f,r,tint,enamel,28,r*.763f,true);
                for(int j=0;j<7;j++){
                    V q=V.Lerp(port,star,j/6f);
                    Tube(q-X*.034f,q+X*.034f,1.487f,j%3==0?iron:0x726454,steel,30,-1,true);
                }
                for(int j=0;j<3;j++){
                    float y=j==0?-.538f:j==1?-.796f:.932f;
                    float h=j==0?.217f:j==1?.063f:.089f;
                    V Rail(float t)=>p+Y*t+Z*(Sqrt(r*r-t*t)+.017f);
                    Quad(Rail(y-h)-X*length*.5f,Rail(y-h)+X*length*.5f,Rail(y+h)+X*length*.5f,Rail(y+h)-X*length*.5f,j==1?iron:rowan,paintMetal);
                }
                for(int j=0;j<6;j++){
                    V q=V.Lerp(port,star,(j+.5f)/6)+Z*1.472f+Y*.145f;
                    Tube(q-Z*.163f,q+Z*.064f,.35f,iron,steel,20,-1,true);
                    Tube(q+Z*.068f,q+Z*.086f,.297f,0x24343a,window,18,-1,true);
                    Ring(q+Z*.089f,X*.283f,Y*.283f,.022f,silver,steel,17);
                    for(int i=0;i<6;i++)Bolt(q+Arc79(i*PI/3)*.32f+Z*.081f,.022f);
                    if(cargo&&j%3==1)Beam(q-X*.26f+Y*.15f+Z*.128f,q+X*.308f-Y*.089f+Z*.128f,.139f,0x755434,plank);
                }
                for(int i=-1;i<=1;i+=2){
                    V rail=p+X*(i*length*.353f);
                    Ring(rail,Y*1.493f,Z*1.493f,.094f,coal,steel,23);
                    Beam(rail+Z*1.573f,rail+Z*1.57f-Y*1.589f,.117f,rust);
                    Beam(rail+Z*1.543f-Y*1.537f,rail+Z*.761f-Y*2.299f,.16f,rust);
                    Slab(rail-Y*1.491f,.328f,.319f,3.453f,coal);
                }
                Deck(p-Y*1.374f+Z*1.593f,length+.254f,1.415f,rust);
                Fence(port-Y*1.281f+Z*2.218f,star-Y*1.281f+Z*2.218f,.933f,iron,8);
                Text79(p+Y*.609f+Z*1.422f,cargo?"CARGO":"AIR",.209f,coal);
                Pipe(star+Y*1.081f,star+Y*2.207f,.155f,rust);
            }
        }
    }
}
