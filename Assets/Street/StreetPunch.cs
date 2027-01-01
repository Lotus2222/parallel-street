using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

internal struct PunchMotion {
    internal const float Contact=.16f,Recover=.34f;
    internal int side;
    internal float age,guard;
    internal bool hit,cancelled;
}

public partial class Walk {
    PunchMotion punch;
    bool queuedPunch;
    void CancelPunch(float dt){
        queuedPunch=false;
        if(punch.side==0)return;
        punch.cancelled=true;
        punch.guard=MoveTowards(punch.guard,0,dt*8.5f);
        if(punch.guard<=0)punch=default;
    }
    void StepPunch(float dt,bool pressed){
        if(punch.cancelled){CancelPunch(dt);return;}
        // Buffer at most one follow-up, even on a rapid double click.
        if(pressed)queuedPunch=true;
        if(queuedPunch&&(punch.side==0||punch.age>=PunchMotion.Recover)){
            queuedPunch=false;
            punch=new PunchMotion{side=punch.side==1?-1:1,guard=punch.guard};
        }
        if(punch.side==0)return;
        float before=punch.age;
        punch.age+=dt;
        bool lift=punch.age<=PunchMotion.Recover||queuedPunch;
        punch.guard=MoveTowards(punch.guard,lift?1:0,dt*(lift?9.6f:5.9f));
        if(before<.062f&&punch.age>=.062f)
            ClickAt(Clack.Swing,eye.transform.TransformPoint(punch.side*.16f,-.12f,.48f),.28f);
        if(before<PunchMotion.Contact&&punch.age>=PunchMotion.Contact)
            punch.hit=PunchContact(new Ray(eye.transform.position,eye.transform.forward));
        if(punch.guard<=0)punch=default;
    }
    bool PunchContact(Ray ray){
        const float reach=1.32f;
        V point=default;
        bool close=tenant&&StreetBody&&!airborne&&quiet>=Grace&&afterTravel<=0&&
            puppet.surface.bounds.SqrDistance(ray.origin)<=reach*reach&&
            ShotPath(ray,out point)&&(point-ray.origin).sqrMagnitude<=reach*reach;
        // Use the visible surface, including glass. Fists leave no bullet
        // marks and cannot trigger a gunshot response beyond the wall.
        if(TryStreetSurface(ray,close?V.Distance(ray.origin,point):reach,out var face)){
            ClickAt(face.kind==SurfaceKind.Water?Clack.Splash:Clack.Thump,face.point,.46f);
            return true;
        }
        if(!close)return false;
        ClickAt(Clack.Thump,point,.67f);
        if(!Stunned)Stagger(point,pair:false,fist:true);
        return true;
    }
}
