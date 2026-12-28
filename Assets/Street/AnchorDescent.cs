using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Walk {
    // Only the falling part of this motion can ever enter the camera.
    // The actor is already moving down on frame one, with no pose held
    // in the air and no reverse leap when leaving the street.
    float nextDescent;
    bool HighEnough(V from){
        V view=eye.transform.InverseTransformPoint(from);
        float top=Tan(eye.fieldOfView*Deg2Rad*.5f);
        return view.y>(view.z+1.03f)*top+.51f;
    }
    bool ClearDrop(Flight path){
        float fall=path.from.y-path.to.y;
        if(Headroom==null||fall<3.98f||fall>10.15f||!HighEnough(path.from)||
           path.arch*4>=fall||path.time<.44f||path.time>1.06f||
           Ground.Space(path.to)<73||Abs(path.to.y-Ground.Height(path.to))>.025f)return false;
        // Check the whole tucked silhouette, including the side the
        // trailing leg occupies. Recheck moving colliders along the arc.
        int count=CeilToInt((fall+Flat(path.to-path.from).magnitude)*10);
        V last=path.from;
        for(int k=0;k<=count;k++){
            float u=(float)k/count;
            V p=path.At(u);
            if(p.y<Ground.Height(p)-.026f||!AirRoom(p,u>.945f?.22f:.04f,u>.91f?.67f:.81f))return false;
            if(k%5==0||k==count){
                if(!Sweep(last,p,.45f)||!Unoccupied(p,.42f))return false;
                last=p;
            }
        }
        return true;
    }
    bool DescentPath(out Flight best,bool invited){
        best=default;
        if(Refuge(World)||quiet<Grace||afterTravel>0||!AlignedDepth||Headroom==null||eye.transform.forward.y>.55f)return false;
        if(invited?(!StudyingPane||paneAttention<paneThreshold):!MayHunt)return false;
        V player=transform.position;
        V ahead=Direction(eye.transform.forward);
        V side=V.Cross(V.up,ahead);
        float moving=Clamp(V.Dot(velocity,ahead),0,4.3f);
        float offset=Dice(-.48f,.78f);
        int sign=previousFlank!=0?-previousFlank:Dice(0,1)<.5f?-1:1;
        float bestScore=-999;
        for(int n=0;n<(HoldingEnd?29:19);n++){
            float range=5.35f+offset+moving*.95f+(n%2==1?-1:1)*((n+1)/2)*.52f;
            if(n>=13)range=7.6f+.325f*(n-13);
            if(range<3.74f+moving*.71f)continue;
            V floor=player+ahead*range;
            if(Abs(ahead.z)>.71f)floor.x=Clamp(floor.x,-1.1f,1.1f);
            floor+=side*(sign*(n%3-1)*.59f);
            if(!EntryFloor(ref floor)||!invited&&!OnApproach(floor))continue;
            for(int i=0;i<2;i++){
                int flank=i==0?sign:-sign;
                for(int k=0;k<6;k++){
                    V origin=floor+side*(flank*(3.81f-.677f*k))-ahead*(.46f+.33f*(k%3));
                    if(Abs(origin.x)>5.4f||origin.z< -12.8f||origin.z>50.75f)continue;
                    for(int j=0;j<5;j++){
                        float h=5.6f+1.05f*j;
                        origin.y=floor.y+h;
                        if(!HighEnough(origin)||!AirRoom(origin,.02f,.83f))continue;
                        // A projection beside masonry is preferable to the
                        // open sky. Narrow streets can still use a straight fall.
                        bool edge=Abs(origin.x)<4.73f&&!Headroom.Open(origin+side*flank*1.14f,.39f,-.24f,1.94f);
                        float score=(edge?3:0)+(i==0?.41f:0)-.38f*k-.42f*j-.29f*n;
                        if(score<=bestScore)continue;
                        float duration=(Sqrt(4.84f+2*18.8f*h)-2.2f)/18.8f;
                        var path=new Flight{kind=Passage.Drop,from=origin,to=floor,
                            arch=18.8f*duration*duration/8f,time=duration};
                        if(!ClearDrop(path))continue;
                        bestScore=score;best=path;
                        if(edge)return true;
                    }
                }
            }
            if(n>=2&&best.kind!=Passage.None)break;
        }
        return best.kind==Passage.Drop;
    }
    bool TryDrop(bool invited=false){
        if(nextDescent>nightAge||!DescentPath(out var route,invited))return false;
        int side=V.Dot(route.from-route.to,eye.transform.right)>0?1:-1;
        intent=Intent.Ambush;
        visitor=Figure(route.from,15,invited?"pane descent":"descent",0);
        visitor.flip=side>0;
        flight=route;lastEntrance=Passage.Drop;previousFlank=side;
        tiltInAir=side;launchAt=flightTime=0;
        nextDescent=nightAge+Dice(30,53);
        Enter();nearLast=true;
        return true;
    }
    void DropPose(ref HollowBody.Action a,float u){
        float load=Ease(.52f,.94f,u);
        float tuck=1-Ease(.61f,1,u);
        a.coil=.36f*load;
        a.aloft=u<1;
        a.tuck=.82f*tuck;
        a.dive=.58f*(1-Ease(.38f,.93f,u));
        a.bank=tiltInAir*.5f*tuck;
        a.turn=tiltInAir*.27f*(1-load);a.stare=1;
        a.fold=.28f*load;a.call=.19f*load;
        a.cant=tiltInAir*15*(1-load);
    }
    // Do not warp a moving actor to street level if a transient blocker
    // cuts the arc. Withdraw the attempt without delivering a hit.
    void BreakDescent(){
        NoteLocation();VeilWait(Dice(12,23));
    }
}