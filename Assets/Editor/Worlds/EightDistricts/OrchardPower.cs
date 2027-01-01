using UnityEngine;
using V=UnityEngine.Vector3;
using static BuildLane.Orbital;
using static UnityEngine.Mathf;

public static partial class BuildLane
{
    static partial class Trio
    {
        // The mast, service hatch and generator share a yaw. The blade assembly only
        // ever moves in this frame. Keep the rotating disc clear of every tower.
        static void Fans(){
            void Station(int id,float x,float z,float height,float yaw,float radius){
                const int enamel=0xfbf9ec;
                Begin("Orchards mast "+id,x,court,z,yaw);
                Transform mount=group;
                V shaft=V.up*height;
                Tube(V.zero,shaft,.894f,enamel,wall,24,.404f,true);
                Disc(V.up*.47f,1.36f,.954f,0x9cafa5,stone);
                for(int j=0;j<4;j++)Disc(V.up*(height*(.2f+j*.213f)),.825f-j*.101f,.095f,0xb9c7c2,rail);
                Tube(shaft-V.forward*1.48f,shaft+V.forward*1.94f,.738f,enamel,wall,24,.621f,true);
                B(0,height+.28f,.36f,1.322f,.884f,2.86f,0xe1e8e7,wall);
                for(int j=0;j<6;j++)B(0,height+.09f,.39f+j*.2f,1.457f,.488f,.082f,0x869fa2,rail);
                Tube(shaft-V.forward*1.773f,shaft-V.forward*1.344f,.458f,0x4a666b,rail,20);
                Finish(false);
                V rotor=shaft-V.forward*1.76f;
                V site=mount.TransformPoint(rotor);
                Begin("Orchards turbine "+id,site.x,site.y,site.z,yaw);
                group.SetParent(mount,false);
                group.localPosition=rotor;
                group.localRotation=Quaternion.identity;
                local=group.localToWorldMatrix;
                Pod(V.zero,.737f,.737f,.98f,enamel,wall,28);
                Tube(V.forward*.31f,V.forward*.438f,.687f,0x729798,rail,24);
                for(int b=0;b<3;b++){
                    float a=b*tau/3;
                    V u=At(Cos(a),Sin(a),0),v=At(-Sin(a),Cos(a),0);
                    Tube(u*.48f,u*(radius*.103f),.257f,enamel,wall,14,.226f);
                    // Closed, twisted airfoil sections from the bearing to the swept tip.
                    int first=pts.Count;
                    const int sides=12;
                    for(int k=0;k<=26;k++){
                        float t=k/26f,span=Lerp(.091f,1,t);
                        float chord=(.215f+.26f*SmoothStep(0,1,t*5))*(1-.945f*Pow(t,1.32f))*radius/11;
                        float thick=Lerp(.213f,.011f,Pow(t,.64f));
                        V centre=u*(span*radius)+v*(.165f*Sin(t*PI)-.205f*t*t)-V.forward*(.29f*t*t);
                        var twist=Quaternion.AngleAxis(31*Pow(1-t,2)-3,u);
                        int col=k>=24&&k<=25?0xe08a55:enamel;
                        for(int m=0;m<sides;m++){
                            float phi=m*tau/sides;
                            V r=twist*(v*(Cos(phi)*chord)+V.forward*(Sin(phi)*thick));
                            V n=twist*(v*(Cos(phi)*thick)+V.forward*(Sin(phi)*chord));
                            Pt(centre+r,n.normalized,col,wall);
                        }
                        if(k==0)continue;
                        for(int m=0;m<sides;m++){
                            int lo=first+(k-1)*sides,cur=lo+m,next=lo+(m+1)%sides;
                            Tri(cur,next,next+sides);Tri(cur,next+sides,cur+sides);
                            if(k==26)Face(centre,pts[cur+sides],pts[next+sides],enamel,wall);
                        }
                    }
                }
                Finish(false);
                var drive=group.gameObject.AddComponent<OrchardRotor>();
                drive.phase=id*73;drive.degreesPerSecond=-(22.6f+id*1.237f);
            }
            Station(-2,-101,174,45,-27,12.5f);
            Station(-1,-31,139,34,-14,10.6f);
            Station(0,6,148,51,10,14);
            Station(1,49,132,41,19,11.8f);
            Station(2,94,172,46,28,13);
        }
    }
}
