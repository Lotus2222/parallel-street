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
    bool TryRecess(){
        if(!MayHunt||!AlignedDepth||Headroom==null)return false;
        // Someone glancing down a side street can still walk into the trap.
        float stride=Abs(velocity.z)>1.16f?velocity.z:eye.transform.forward.z;
        if(Abs(stride)<.49f)return false;
        V ahead=V.forward*Sign(stride);
        V player=transform.position;
        int first=previousFlank!=0?-previousFlank:Dice(0,1)<.5f?1:-1;
        int start=(int)Dice(0,19);
        for(int j=0;j<39;j++){
            float range=j<26?9.32f+(j+start)%26*.394f:j<32?7.61f+.283f*(j-26):19.59f+.376f*(j-32);
            V line=player+ahead*range;
            if(line.z< -12.31f||line.z>50.49f)continue;
            for(int f=0;f<2;f++){
                int flank=f==0?first:-first;
                V side=V.Cross(V.up,ahead)*flank;
                for(int k=0;k<15;k++){
                    V p=line; p.x=side.x*(5.54f-.262f*k);
                    if(Abs(player.x-p.x)<1.43f||Ground.Space(p)<67)continue;
                    // A recess must have an actual inside corner on the
                    // approach side, with room to throw its weight inwards.
                    if(Ground.Space(p-ahead*1.31f)>34&&Ground.Space(p-ahead*2.05f)>30)continue;
                    if(Ground.Space(p-side*.65f)<57)continue;
                    p.y=Ground.Height(p);
                    if(!LowCover(p)||!OnApproach(p)||!AirRoom(p,.22f))continue;
                    for(int n=0;n<4;n++){
                        V to=line-ahead*(1.37f-.62f*n);
                        to.x=Clamp(player.x,-.66f,.66f)+side.x*(.48f-.32f*n);
                        float dist=Flat(p-to).magnitude;
                        if(dist<1.56f||dist>5.92f||!EntryFloor(ref to,false))continue;
                        var path=new Flight{kind=Passage.Crouch,from=p,to=to,
                            arch=Clamp(.084f*dist,.27f,.49f),time=Clamp(dist/8.12f,.32f,.62f)};
                        if(!SafeArc(path))continue;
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
