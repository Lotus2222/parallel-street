using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Walk {
    // Once per street, find the shoulders of actual recesses in the baked
    // collision field. Recheck them against moving geometry and depth at use.
    void FindCorners(FloorStrip map,List<Site> fit){
        for(int side=-1;side<=1;side+=2){
            float last=-40;
            for(float z=-12.1f;z<50.5f;z+=.4f){
                if(z-last<2.25f)continue;
                for(float x=4.22f;x>1.21f;x-=.18f){
                    var p=new V(side*x,0,z);
                    if(map.Space(p)<68||map.Space(p+V.right*side*.83f)>33)continue;
                    int behind=map.Space(p-V.forward*1.57f),ahead=map.Space(p+V.forward*1.57f);
                    if(Min(behind,ahead)>24||Max(behind,ahead)<50)continue;
                    if(map.Space(p-side*V.right*.53f)<56)continue;
                    p.y=map.Height(p);
                    bool occupied=false;
                    foreach(var existing in fit){
                        if(!existing.window&&(existing.foot-p).sqrMagnitude<1.22f){occupied=true;break;}
                    }
                    if(occupied)break;
                    var s=Figure(p,behind<ahead?8:7,"recess",3.24f);
                    s.corner=true;
                    fit.Add(s);last=z;break;
                }
            }
        }
    }
    // Only allow a visible approach to start from behind *real* geometry.
    // Test a box larger than the bent figure against a recent depth image.
    V depthEye,depthDirection;
    bool AlignedDepth=>Snapshot&&depthAge<.16f&&(depthEye-eye.transform.position).sqrMagnitude<.05f
        &&V.Dot(depthDirection,eye.transform.forward)>.9994f;
    bool BehindCover(V at){
        if(!AlignedDepth)return false;
        V front=Direction(eye.transform.position-at);
        V right=V.Cross(V.up,front);
        var near=at+front*.64f;
        if(InSight(near+V.up*1.45f)||InSight(near+V.up*.29f))return false;
        for(int row=0;row<=9;row++)for(int col=-3;col<=3;col++)
            if(InSight(near+right*(col*.215f)+V.up*(.04f+row*.257f)))return false;
        return true;
    }
    V coverGoal;
    bool emerging,peeking;
    float coverTime,foldAway,exposureLock,heardFor,peekDuration,retreatFrom;
    bool blindCall;
    string lastPlace;
    int lastSide;
    void DropCover(){
        emerging=peeking=blindCall=false;
        retreatFrom=0;
        coverTime=foldAway=exposureLock=heardFor=0;
    }
    bool FindScreen(V at,out V shelter){
        shelter=at;
        if(!AlignedDepth||Ground.Space(at)<58)return false;
        V forward=Direction(at-eye.transform.position);
        V across=V.Cross(V.up,forward)*(at.x<0?-1:1);
        for(int step=0;step<8;step++){
            float distance=.92f+.52f*step;
            for(int j=0;j<9;j++){
                float heading=(j==0?0:((j+1)/2)*(j%2==0?-1:1)*24);
                V p=at+Q.AngleAxis(heading,V.up)*across*distance;
                if(Ground.Space(p)<70||Flat(p-transform.position).sqrMagnitude<36)continue;
                p.y=Ground.Height(p);
                if(!BehindCover(p)||!LaneTo(at,p,58)||!Unoccupied(p,.45f))continue;
                shelter=p;return true;
            }
        }
        return false;
    }
    bool StepOut(){
        if(!AlignedDepth)return false;
        if(!visitor.window&&visitor.foot.z<51&&StartFromCover(visitor))return true;
        // The high-scoring point may be in full sunlight. Probe another
        // opening in the same distance band before falling back behind.
        int attempts=0;
        bool attack=intent>=Intent.Far;
        float min=noticed==0?22:noticed==1?15:noticed==2?9.4f:nearLast?11.6f:7.05f;
        float reach=Flat(visitor.foot-transform.position).magnitude;
        foreach(var s in haunts[World]){
            if(s.window||s.overhead||s.foot==visitor.foot||s.foot.z>50.85f||s.foot.z< -12.75f)continue;
            float d=Flat(s.foot-transform.position).magnitude;
            if(d<min||Abs(d-reach)>(attack?3.6f:6.8f)||!CanReach(s))continue;
            if(lastMap==World&&Flat(s.foot-lastFoot).sqrMagnitude<9)continue;
            var view=eye.WorldToViewportPoint(s.Look);
            if(view.z<0||view.x<.04f||view.x>.96f||view.y<.09f||view.y>.94f)continue;
            if(!Glimpse(s)||!Unoccupied(s.foot,.42f)||attack&&!ClearLane(s.foot))continue;
            if(StartFromCover(s))return true;
            if(++attempts==6)break;
        }
        // Long arcades often have no authored event exactly opposite an
        // opening. Test a few approaches parallel to the pavement seams.
        if(Abs(eye.transform.forward.z)>.62f){
            float sign=Sign(eye.transform.forward.z);
            for(int j=0;j<12;j++){
                float d=reach+(j%2==1?-1:1)*(j/2)*.82f;
                if(d<min)continue;
                for(int n=-1;n<=1;n+=2){
                    V p=new V(n*1.68f,0,transform.position.z+sign*d);
                    if(Ground.Space(p)<70||p.z>50.7f||p.z< -12.7f)continue;
                    p.y=Ground.Height(p);
                    V view=eye.WorldToViewportPoint(p+V.up*1.4f);
                    if(view.z<=0||view.x<.04f||view.x>.96f||view.y<.1f||view.y>.9f)continue;
                    if(!InSight(p+V.up*1.43f)||!Unoccupied(p,.43f)||attack&&!ClearLane(p))continue;
                    if(lastMap==World&&Flat(p-lastFoot).sqrMagnitude<9)continue;
                    var edge=Figure(p,attack?13:8,"side passage",1);
                    if(StartFromCover(edge))return true;
                }
            }
        }
        return false;
    }
    bool StartFromCover(Site site){
        var goal=site.foot;
        if(!CanReach(site)||!FindScreen(goal,out var hidden)||!LaneTo(hidden,goal,58))return false;
        visitor=site;
        visitor.foot=hidden;
        fromEdge=true;edgeOrigin=hidden;
        coverGoal=goal;
        emerging=true;coverTime=0;
        Enter();
        return true;
    }
    // At a column the shortest line of sight may be too narrow for the
    // shoulders. Walk out through a free bay before committing to a rush.
    bool FindExit(out V exit){
        V at=visitor.foot;
        exit=at;
        if(visitor.window||visitor.overhead||at.z>50.9f||at.z< -12.85f||Ground.Space(at)<58)return false;
        V across=Abs(at.x)>.8f?V.right*-Sign(at.x):Direction(transform.position-at);
        for(int j=1;j<=7;j++)for(int i=0;i<11;i++){
            float yaw=i==0?0:(i%2==1?1:-1)*((i+1)/2)*22;
            V p=at+Q.AngleAxis(yaw,V.up)*across*(j*.61f);
            if(Ground.Space(p)<68||Flat(p-transform.position).sqrMagnitude<10.24f)continue;
            p.y=Ground.Height(p);
            if(!LaneTo(at,p,57)||!ClearLane(p))continue;
            exit=p;return true;
        }
        return false;
    }
    // Reserve an unseen window only if it can be viewed from the pavement.
    bool SideWindow(){
        if(intent>=Intent.Far||lastPlace=="pane"||lastPlace=="canal")return false;
        var cam=eye.transform;
        float best=-99;
        Site pick=default;
        foreach(var s in haunts[World]){
            if(!s.window||!Outside(s))continue;
            V to=HeadAt(s)-cam.position;
            float range=to.magnitude;
            if(!PaneInRange(s)||range>51)continue;
            if(!CanReach(s))continue;
            if(!CanPeer(s,to)||to.y<.14f||to.y>range*.65f)continue;
            if(lastMap==World&&Flat(s.foot-lastFoot).sqrMagnitude<9)continue;
            float score=DotView(cam,to)+V.Dot(-to.normalized,s.normal)*2+Dice(0,2)-Abs(to.y-3.2f)*.18f-.07f*Abs(range-31);
            if(score<=best)continue;
            best=score;pick=s;
        }
        if(!pick.window)return false;
        visitor=pick;return true;
    }
    static float DotView(Transform cam,V to)=>V.Dot(cam.forward,to.normalized)*1.5f+Abs(V.Dot(cam.right,to.normalized));
    void Emerge(float dt){
        coverTime+=dt;
        float remaining=Flat(coverGoal-visitor.foot).magnitude;
        bool attack=chapter==Beat.Threat;
        float stride=Min(remaining,dt*(attack?3.6f:fromEdge?1.64f:1.12f)*Ease(0,.16f,coverTime));
        if(remaining<.06f||coverTime>5.7f||stride>0&&!March(coverGoal,stride,visitor.place!="alley")){
            emerging=false;timer=0;
            if(attack&&!ClearLane(visitor.foot)){Leave();return;}
            if(!attack)WatchPose();else Poise();
            return;
        }
        var dir=Direction(coverGoal-visitor.foot);
        var toward=Direction(eye.transform.position-visitor.foot);
        var travel=YawBlend(toward,dir,.88f*Ease(0,.85f,remaining));
        anchorDirection=Direction(V.RotateTowards(anchorDirection,travel,8.5f*dt,0));
        var a=Gesture(visitor,bodyClock);
        float weight=Ease(0,.13f,coverTime)*Ease(0,.42f,remaining);
        a.creep=attack?0:weight;a.run=attack?weight*.85f:0;
        a.phase=paceLength*(attack?2*PI/3.39f:PI/.465f);a.fold=.55f;a.duck=.57f;
        a.tilt=.38f*V.Dot(dir,tenant.right)*a.side;
        a.study=true;a.stare=.8f;puppet.Perform(a);
    }
}
