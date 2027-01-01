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
        for(int k=0;k<=count;k++){
            float u=(float)k/count;
            V p=path.At(u);
            if(p.y<Ground.Height(p)-.026f||!AirRoom(p,u>.945f?.22f:.04f,u>.91f?.67f:.81f))return false;
        }
        // Only pay for swept physics queries once the static survey has
        // accepted the entire path, including the final span under a beam.
        V last=path.from;
        if(!Unoccupied(last,.42f))return false;
        for(int k=5;k<count+5;k+=5){
            V p=path.At(Min(k,count)/(float)count);
            if(!Sweep(last,p,.45f)||!Unoccupied(p,.42f))return false;
            last=p;
        }
        return true;
    }
    static Flight DropArc(V origin,V floor){
        float duration=(Sqrt(4.84f+2*18.8f*(origin.y-floor.y))-2.2f)/18.8f;
        return new Flight{kind=Passage.Drop,from=origin,to=floor,
            arch=18.8f*duration*duration/8f,time=duration};
    }
    // Under a low viaduct there may be no open sky at all. Work down
    // from a real, continuous soffit. Leave room for the tucked body
    // above the feet, then test the entire fall past the next crossbeam.
    bool UnderDeck(V ahead,V side,float moving,bool invited,out Flight way){
        way=default;
        if(InMoor)return false; // Underside uses the paved street grade.
        V player=transform.position;
        for(int j=0;j<9;j++){
            V origin=player+ahead*(3.07f-.36f*j);
            int col=FloorToInt((origin.x+6.4f)*5),row=FloorToInt((origin.z+14)*5);
            if(col<5||col>58||row<5||row>324)continue;
            float ceiling=Headroom.Underside(col,row);
            if(ceiling-player.y<5.86f||Abs(Headroom.Underside(col,row-2)-ceiling)>.26f||
               Abs(Headroom.Underside(col,row+2)-ceiling)>.26f)continue;
            origin.y=ceiling-2.36f;
            if(!HighEnough(origin)||!AirRoom(origin,.02f,.83f))continue;
            for(int k=0;k<6;k++){
                float distance=4.18f-.55f*(k/2)+moving*.75f;
                V floor=player+ahead*distance+side*(k%2==0?.37f:-.37f);
                if(!EntryFloor(ref floor)||origin.y-floor.y<3.98f||!invited&&!OnApproach(floor))continue;
                var path=DropArc(origin,floor);
                if(Flat(floor-origin).magnitude>path.time*6.2f||!ClearDrop(path))continue;
                way=path;return true;
            }
        }
        return false;
    }
    // A balcony lip has a solid band with open air just above it.
    // Check across its width so a lone cable or the edge of the baked
    // volume cannot masquerade as a parapet.
    bool DropLedge(V lip,V along){
        for(int i=0;i<3;i++){
            V p=lip+along*(i==0?0:i==1?.39f:-.39f);
            if(!Headroom.Open(p,.09f,.22f,1.61f)||Headroom.Open(p,.09f,-.42f,.18f))return false;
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
        if(UnderDeck(ahead,side*sign,moving,invited,out best))return true;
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
                for(int k=-1;k<6;k++){
                    V origin=floor+side*(flank*(3.81f-.677f*k))-ahead*(.46f+.33f*(k%3));
                    if(Abs(origin.x)>5.4f||origin.z< -12.8f||origin.z>50.75f)continue;
                    for(int j=0;j<11;j++){
                        float h=4.55f+.525f*j;
                        origin.y=floor.y+h;
                        if(!HighEnough(origin)||!AirRoom(origin,.02f,.83f))continue;
                        V lip=origin+side*(flank*1.24f);
                        bool wall=Abs(lip.x)<6.08f&&lip.z> -13.68f&&lip.z<51.68f&&
                            !Headroom.Open(lip,.26f,-.43f,1.88f);
                        bool ledge=wall&&DropLedge(lip,ahead)||DropLedge(origin+ahead*1.24f,side);
                        float score=(ledge?7:wall?2:0)+(i==0?.41f:0)-.38f*Abs(k)-.33f*Abs(h-6.65f)-.29f*n;
                        if(score<=bestScore)continue;
                        var path=DropArc(origin,floor);
                        if(Flat(floor-origin).magnitude>path.time*7.2f||!ClearDrop(path))continue;
                        bestScore=score;best=path;
                        if(ledge)return true;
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
