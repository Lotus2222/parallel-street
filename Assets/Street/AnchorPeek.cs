using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Walk {
    bool leaningOut,foldingBack,secondPeek,recheckedPeek;
    float peekFold,peekTwist,peekRest;
    V hideAt,revealAt;
    float peekSide,peekProgress,peekWait,peekDurationOut,peekDeadline;
    // Find the edge of the actual depth obstruction. The exposed probe
    // is at mask height. The torso and feet remain on the covered side.
    bool TryJamb(bool distant=false){
        if(!AlignedDepth||Refuge(World)||afterTravel>0||quiet<Grace)return false;
        V player=transform.position;
        V facing=Direction(eye.transform.forward);
        if(Abs(facing.z)<.27f)return false;
        V along=V.forward*Sign(facing.z);
        int side=previousFlank!=0?-previousFlank:Dice(0,1)<.5f?-1:1;
        float nearest=distant?24f:noticed==0?17.37f:noticed==1?10.35f:7.61f;
        int bias=hauntRandom.Next(0,44);
        for(int i=0;i<63;i++){
            V line=player+along*(nearest+.272f*((i+bias)%63));
            if(line.z< -12.65f||line.z>50.6f)continue;
            for(int n=0;n<2;n++){
                int s=n==0?side:-side;
                V outwards=V.Cross(V.up,along)*s;
                for(int k=0;k<16;k++){
                    V from=line;from.x=outwards.x*(5.54f-.26f*k);
                    if(Ground.Space(from)<59||Ground.Space(from-outwards*.45f)<54)continue;
                    from.y=Ground.Height(from);
                    bool screened=Screened(from);
                    if(!screened&&(InSight(from+V.up*1.23f)||InSight(from+V.up*.76f)||InSight(from+V.up*1.69f)))continue;
                    if(!OnApproach(from)||!Unoccupied(from,.414f))continue;
                    V toward=Direction(player-from);
                    V right=V.Cross(V.up,toward);
                    float sign=Sign(V.Dot(-outwards,right));
                    for(int j=0;j<19;j++){
                        V p=from-outwards*(j*.105f);
                        if(Ground.Space(p)<55)break;
                        p.y=Ground.Height(p);
                        V around=p+right*(sign*.428f)+toward*.411f;
                        int mode=(bias+k+i)%3;
                        float height=mode==0?1.146f:mode==1?1.52f:1.747f;
                        var head=around+V.up*height;
                        var uv=eye.WorldToViewportPoint(head);
                        if(uv.z<6||uv.x<.062f||uv.x>.938f||uv.y<.12f||uv.y>.91f)continue;
                        if(Exposed(head,.088f)<3||InSight(p+V.up*Min(1.04f,height-.26f)))continue;
                        // At range the old single-depth edge could leave
                        // just a pixel of forehead through a gap in foliage.
                        if(uv.z>=23&&(!InSight(head-right*(sign*.104f))||
                            Exposed(head,.154f)<4||!InSight(head+V.up*.096f)))continue;
                        // Reject a pole which conceals only the belly button.
                        // The hip on the far side and the sternum must also
                        // stay occluded as the neck turns the corner.
                        V chest=p+toward*.19f+V.up*(height-.47f);
                        if(InSight(chest+right*(sign*.143f))||
                           InSight(p-right*(sign*.114f)+V.up*.716f))continue;
                        if(!screened&&InSight(from+toward*.22f+V.up*height))continue;
                        if(!LaneTo(from,p,54)||!Unoccupied(p,.418f))break;
                        if(Headroom!=null&&Abs(p.x)<5.5f&&(!Headroom.Open(p,.4f,.44f,1.91f)||!Headroom.Open(head,.152f,-.16f,.206f)))break;
                        visitor=Figure(from,7,"jamb",0);visitor.corner=true;
                        hideAt=from;revealAt=p;peekSide=sign;peekProgress=0;
                        peekWait=Dice(.28f,.74f);peekDurationOut=Dice(.89f,1.48f);
                        peekDeadline=peekWait+peekDurationOut+Dice(3.48f,6.12f);
                        peekFold=mode==0?.947f:mode==1?.436f:.13f;
                        peekTwist=mode==0?52:mode==1?18:35;
                        recheckedPeek=false;peekRest=0;
                        previousFlank=s;intent=Intent.Observe;
                        leaningOut=true;foldingBack=false;
                        Enter();
                        secondPeek=phaseChoice<.39f||bias%6==1;
                        return true;
                    }
                }
            }
        }
        return false;
    }
    void PoseAroundEdge(ref HollowBody.Action a){
        a.leanOut=peekSide*Ease(.15f,1,peekProgress);
        a.tilt=0;a.turn=.08f;a.fold=.13f+.49f*peekFold;
        a.duck=Lerp(.58f,peekFold,peekProgress);
        a.stare=.69f+.31f*peekProgress;a.cant=-peekSide*peekTwist*peekProgress;
        a.lateral=peekSide*(foldingBack?-1:1);
        a.creep=creepBlend;a.phase=paceLength*PI/.465f;
    }
    void LookAroundEdge(float dt,bool visible){
        if(!foldingBack&&(timer>peekDeadline||recognised&&timer>recognitionTime+1.16f||
           encountered&&Outside(visitor)&&lostFor>.63f))foldingBack=true;
        // Retract past the edge and peep back at a different height, still
        // one visit. Repeated glances cannot farm extra recognition.
        if(foldingBack&&secondPeek&&!recheckedPeek&&peekProgress<.075f&&!Outside(visitor)&&encountered){
            if(peekRest==0)peekRest=timer+.52f;
            if(timer>=peekRest){
                recheckedPeek=true;foldingBack=false;
                peekFold=peekFold>.57f?.18f:.92f;peekTwist=48;
                peekDeadline=timer+2.22f;recognitionTime=timer+.76f;
                peekDurationOut=.71f;
            }else{WatchPose();return;}
        }
        float rate=foldingBack?1.76f:1/peekDurationOut;
        if(timer>peekWait)peekProgress=MoveTowards(peekProgress,foldingBack?0:1,dt*rate);
        V from=visitor.foot;
        V to=V.Lerp(hideAt,revealAt,Ease(0,.84f,peekProgress));
        to.y=Ground.Height(to);
        float stride=Flat(to-from).magnitude;
        if(stride>.0001f){
            if(!LaneTo(from,to,53)||!Unoccupied(to,.41f)){Leave();return;}
            visitor.foot=to;paceLength+=stride;
        }
        creepBlend=MoveTowards(creepBlend,Min(1,stride/(dt*.85f)),dt*8);
        WatchPose();
        if(foldingBack&&peekProgress<=0){
            if(AlignedDepth&&!visible){NoteLocation();VeilWait(RestFromVisit());return;}
            Leave();return;
        }
        if(MayHunt&&visible&&Flat(visitor.foot-transform.position).magnitude<6.6f&&ClearLane(visitor.foot))
            StartGroundAttack(false);
    }
}
