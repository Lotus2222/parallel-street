using UnityEngine;
using V=UnityEngine.Vector3;
using Cry=SummerSound.Cry;
using static UnityEngine.Mathf;

public partial class Walk {
    // The actor occupies the recess before the player arrives. The only
    // timer here abandons a failed stakeout; distance releases the jump.
    bool inRecess,leavingLow;
    Flight cornerJump;
    float initialGap,tripDistance,cornerFocus,cornerPatience;
    V laneDirection;
    bool LowCover(V p){
        if(!AlignedDepth)return false;
        V to=Direction(eye.transform.position-p);
        V across=V.Cross(V.up,to);
        // Check the low, braced silhouette, not just the pavement behind
        // a post. Don't pop a tucked shoulder into a gap in a balustrade.
        if(InSight(p+V.up*.78f)||InSight(p+V.up*1.19f))return false;
        for(int i=-2;i<=2;i++){
            V row=p+across*(.265f*i);
            for(int j=0;j<7;j++){
                V pt=row+V.up*(.076f+.212f*j);
                if(InSight(pt+to*.43f)||InSight(pt-to*.38f))return false;
            }
        }
        return true;
    }
    // A pillar or the end of a wall can be diagonally between the player
    // and the hiding place. Check the approach from the player's lane,
    // including when the camera is turned away from that side of the street.
    bool RecessShelter(V p,V ahead,float gap){
        V approach=(transform.position-p)/gap;
        for(int i=0;i<5;i++){
            float reach=1.04f+i*.69f;
            if(Ground.Space(p+approach*reach)<36||Ground.Space(p-ahead*reach)<31)return true;
        }
        return false;
    }
    // Some bays are separated from the road by an unbroken shop front.
    // Discard those cheaply before the full arc test and physics sweeps.
    bool OpenMouth(Flight path){
        for(int k=1;k<6;k++)
            if(!Headroom.Open(path.At(k/6f),.54f,.32f,1.97f))return false;
        return true;
    }
    // Lateral and forward offsets from the player's projected track.
    static readonly Vector2[] recessOffsets={
        new Vector2(.16f,-.75f),new Vector2(0,0),new Vector2(.48f,-1.37f),
        new Vector2(-.16f,.49f),new Vector2(-.48f,1.08f),new Vector2(.93f,-.31f),
        new Vector2(.93f,.84f),new Vector2(.93f,1.52f),new Vector2(-.19f,-1.86f)
    };
    bool RecessJump(V p,V ahead,V side,out Flight jump){
        jump=default;
        float track=Clamp(transform.position.x,-.66f,.66f);
        // Check the direct cut and both diagonals. A wider mouth may open
        // just beyond the hiding place, or only onto the near traffic lane.
        foreach(var offset in recessOffsets){
            V to=p+ahead*offset.y;
            to.x=Clamp(track+side.x*offset.x,-1.05f,1.05f);
            float dist=Flat(p-to).magnitude;
            if(dist<1.56f||dist>5.92f||Ground.Space(to)<73)continue;
            to.y=Ground.Height(to);
            var path=new Flight{kind=Passage.Crouch,from=p,to=to,
                arch=Clamp(.084f*dist,.27f,.49f),time=Clamp(dist/8.12f,.32f,.62f)};
            if(!OpenMouth(path)||!EntryFloor(ref to,false)||!SafeArc(path))continue;
            jump=path;return true;
        }
        return false;
    }
    bool TryRecess(){
        if(!MayHunt||!AlignedDepth||Headroom==null)return false;
        // Someone glancing down a side street can still walk into the trap.
        float stride=Abs(velocity.z)>1.16f?velocity.z:eye.transform.forward.z;
        if(Abs(stride)<.49f)return false;
        V ahead=V.forward*Sign(stride);
        V player=transform.position;
        int first=previousFlank!=0?-previousFlank:Dice(0,1)<.5f?1:-1;
        // Search each surveyed 20 cm row, starting farther ahead when
        // running. Keep a short fallback for the last corner before a bend.
        int start=(int)Dice(0,36)+(Abs(velocity.z)>2.6f?22:0);
        float origin=Round(player.z*5)*.2f;
        for(int j=0;j<98;j++){
            float range=j<86?9.3f+(j+start)%86*.2f:9.1f-(j-86)*.2f;
            V line=player;line.z=origin+ahead.z*range;
            if(line.z< -12.31f||line.z>50.49f)continue;
            range=Abs(line.z-player.z);
            for(int f=0;f<2;f++){
                int flank=f==0?first:-first;
                V side=V.Cross(V.up,ahead)*flank;
                for(int k=0;k<=20;k++){
                    V p=line;p.x=side.x*(5.5f-.2f*k);
                    if(Abs(player.x-p.x)<1.43f||Ground.Space(p)<61||
                       Ground.Space(p-side*.53f)<43||!RecessShelter(p,ahead,range))continue;
                    p.y=Ground.Height(p);
                    if(!OnApproach(p)||!AirRoom(p,.22f)||!LowCover(p)||
                       !RecessJump(p,ahead,side,out var path))continue;
                    cornerJump=path;laneDirection=ahead;initialGap=range;
                    tripDistance=Dice(3.54f,4.43f);
                    cornerPatience=Dice(15,23);cornerFocus=0;inRecess=true;
                    intent=Intent.Ambush;visitor=Figure(p,15,"recess",0);
                    visitor.flip=flank>0;visitor.corner=true;
                    previousFlank=flank;lastEntrance=Passage.Crouch;
                    Enter();nearLast=true;return true;
                }
            }
        }
        return false;
    }
    void HoldRecess(){
        anchorDirection=Direction(cornerJump.to-cornerJump.from);
        var a=Gesture(visitor,bodyClock);
        a.coil=.935f+.012f*Sin(bodyClock*1.47f);
        a.fold=.79f;a.tilt=.43f;a.study=true;
        a.stare=.62f+.38f*Ease(.1f,.52f,cornerFocus);
        a.cant=previousFlank*18*Ease(.08f,.54f,cornerFocus);
        puppet.Perform(a);
    }
    void ListenInRecess(float dt){
        V p=visitor.foot;
        float gap=V.Dot(p-transform.position,laneDirection);
        float closing=Max(0,V.Dot(velocity,laneDirection));
        float offset=V.Dot(cornerJump.to-p,laneDirection);
        float threshold=Min(initialGap-2.12f,Max(3.75f,
            tripDistance+closing*(.49f*cornerJump.time+.083f)-offset));
        if(!MayHunt||gap<1.24f||gap>initialGap+2.24f||timer>cornerPatience||
           Flat(transform.position-p).sqrMagnitude>(initialGap+3.5f)*(initialGap+3.5f)){
            Leave();return;
        }
        V ray=puppet.Face-eye.transform.position;
        bool looking=AlignedDepth&&V.Dot(eye.transform.forward,ray.normalized)>.984f&&
                     Exposed(puppet.Face-ray.normalized*.19f,.098f)>=3;
        cornerFocus=looking?cornerFocus+dt:Max(0,cornerFocus-dt*2);
        HoldRecess();
        if(Guarded&&timer>2.84f&&ClearLane(p)){
            ChargeWithoutCall();return;
        }
        // If it was spotted too soon, let the player spoil the trap.
        if(cornerFocus>.75f&&closing<.26f&&gap>threshold+1.25f){Leave();return;}
        if(gap>threshold||initialGap-gap<2.1f)return;
        if(Outside(visitor)&&V.Dot(eye.transform.forward,laneDirection)<.12f){Leave();return;}
        // Recheck the original takeoff and landing against vehicles and
        // the current lane. The point behind the corner cannot move.
        if(!SafeArc(cornerJump)||!ClearLane(cornerJump.to)||
           Flat(cornerJump.to-transform.position).sqrMagnitude<8.41f){
            // A player cutting across the mouth can get inside the arc.
            // Turn on them from this very spot instead of abandoning a clear lane.
            if(ClearLane(visitor.foot))StartGroundAttack(false);else Leave();
            return;
        }
        flight=cornerJump;inRecess=false;flightTime=0;
        launchAt=cornerFocus>.21f?.31f:Dice(.17f,.29f);
        tiltInAir=previousFlank;timer=0;
        sound.Utter(Cry.Bellows,puppet.Face,Dice(.93f,1.11f));
        PoseFlight(0);
    }
}
