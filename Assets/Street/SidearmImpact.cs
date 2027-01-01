using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public sealed partial class HollowBody {
    Mesh baked;
    int[] faces;
    readonly List<V> posed=new List<V>();
    public void FreeTrace(){if(baked)Object.Destroy(baked);}
    // Test the current skin, not the upright navigation capsule. In particular
    // a shot through the gap between an arm and a rib must miss.
    public bool Trace(Ray ray,out V impact){
        impact=default;
        if(!surface.bounds.IntersectRay(ray))return false;
        if(!baked){baked=new Mesh{indexFormat=mesh.indexFormat};baked.MarkDynamic();faces=mesh.triangles;}
        surface.BakeMesh(baked);baked.GetVertices(posed);
        var ro=root.InverseTransformPoint(ray.origin);
        var rd=root.InverseTransformVector(ray.direction);
        float near=105;
        for(int i=0;i<faces.Length;i+=3){
            V p=posed[faces[i]],u=posed[faces[i+1]]-p,v=posed[faces[i+2]]-p;
            V h=V.Cross(rd,v);float a=V.Dot(u,h);
            if(Abs(a)<.00000003f)continue;
            V r=ro-p;float x=V.Dot(r,h)/a;
            if(x<0||x>1)continue;
            V q=V.Cross(r,u);float y=V.Dot(rd,q)/a;
            if(y<0||x+y>1)continue;
            float d=V.Dot(v,q)/a;if(d>.02f&&d<near)near=d;
        }
        if(near>=105)return false;
        impact=ray.GetPoint(near);return true;
    }
}

public partial class Walk {
    float injuryTime,injuryDuration,hitGap,hitDirection,highHit,collapse,previousFold,woundAge;
    bool collapsing,ruptured,returning,perched;
    int strikes;
    HollowBody.Action hitPose;
    V hurtStart,hurtLand;
    Flight interruptedArc;
    float interruptedAt,injuryReach,unseenWound;
    readonly Plane[] injuryPlanes=new Plane[6];
    Q hurtFacing;
    bool reLand;
    bool Stunned=>injuryDuration>0;
    bool ShotPath(Ray ray,out V impact){
        impact=default;
        if(!tenant||!tenant.gameObject.activeInHierarchy||chapter==Beat.Torn||Refuge(World)||
            chapter==Beat.Wait||chapter==Beat.Ready||ruptured||!puppet.Trace(ray,out impact))return false;
        float d=V.Distance(impact,ray.origin);
        bool seenThroughPane=false;
        if(visitor.window){
            float facing=V.Dot(ray.origin-visitor.foot,visitor.normal),toward=-V.Dot(ray.direction,visitor.normal);
            if(toward<.001f||facing<.23f)return false;
            d=facing/toward;
            V pane=room.InverseTransformPoint(ray.GetPoint(d));
            if(Abs(pane.x)>=visitor.span*.5f-.025f||pane.y<.022f||pane.y>visitor.rise-.019f)return false;
            if(AlignedDepth){
                seenThroughPane=AtGlass(impact);
                if(!seenThroughPane)return false;
            }
        }
        foreach(var h in Physics.RaycastAll(ray,Max(.001f,d-.034f),Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){
            // The common "Street" boundary keeps the controller on the
            // roadway. Real depth at the opening decides visibility beyond it.
            if(seenThroughPane&&h.transform.name=="Street")continue;
            if(h.transform!=transform&&!h.transform.IsChildOf(tenant)&&h.transform!=tenant)return false;
        }
        return true;
    }
    StreetPock scars;
    void ResolveImpact(Ray ray){
        // Test the same centre ray against the visible street even in an empty
        // or safe world. A struck body absorbs the shot before the far wall.
        int slot=World;
        bool awake=!Refuge(slot)&&quiet>=Grace&&tenant;
        V point=default;
        bool bodyHit=awake&&ShotPath(ray,out point);
        float limit=bodyHit?V.Distance(ray.origin,point):105f;
        if(TryStreetSurface(ray,limit,out var face)){
            // The window shader exposes the watcher through a cutout in an
            // otherwise solid facade. ShotPath already verified the opening.
            bool aperture=bodyHit&&visitor.window&&
                Abs(V.Dot(face.point-visitor.foot,visitor.normal))<.09f;
            if(!aperture||face.kind==SurfaceKind.Glass){
                scars??=new StreetPock(id=>Street(id).transform);
                scars.Add(slot,face,ray.direction);
                SoundImpact(face);
            }
            if(!aperture)bodyHit=false;
        }
        if(!awake)return;
        if(!bodyHit){
            // Sound can betray a player to an existing watcher. It never
            // changes the appearance clock, grace period or encounter count.
            if(!Stunned&&chapter==Beat.Watch&&tenant.gameObject.activeSelf){
                trail=transform.position;remembered=true;encountered=true;turnAmount=0;
                if(!visitor.window&&!visitor.overhead&&!peeking&&MayHunt&&ClearLane(visitor.foot)&&
                   Flat(tenant.position-transform.position).magnitude<19&&Dice(0,1)<.56f)BeginRun();
            }
            return;
        }
        if(woundAge>5.6f)strikes=0;
        bool pair=strikes>0&&hitGap<=1.35f;
        ++strikes;hitGap=woundAge=0;
        ruptured=strikes>=4;
        Stagger(point,pair);
        ClickAt(ruptured?Clack.Crash:Clack.Ink,point,.87f);
        Spill(point,ray.direction,ruptured);
    }
    void Stagger(V point,bool pair,bool fist=false){
        V local=tenant.InverseTransformPoint(point);
        bool again=Stunned;
        // A follow-up round interrupts the pose on screen, including a
        // half-finished fall. Never start the old running stride again.
        hitPose=puppet.LastPose;
        hurtStart=tenant.position;hurtFacing=tenant.rotation;
        injuryReach=hookReach;unseenWound=0;
        if(!again){
            hurtLand=hurtStart;
            reLand=airborne;
            perched=visitor.window||visitor.overhead||chapter==Beat.Soffit||chapter==Beat.Hook||beyondRail||peeking||inRecess||emerging;
            if(reLand){
                interruptedArc=flight;
                interruptedAt=Clamp01((flightTime-launchAt)/Max(.01f,flight.time));
                hurtLand=flight.to;perched=false;visitor.window=visitor.overhead=false;
            }
            ClearFlight();
        }
        hitDirection=Abs(local.x)<.063f?(strikes%2==0?1:-1):Sign(local.x);
        highHit=InverseLerp(1.37f,1.85f,local.y);
        previousFold=collapse;
        collapsing=!perched&&(pair||collapse>.25f||reLand||ruptured);
        injuryTime=0;
        injuryDuration=fist?.51f:visitor.window?1.42f:chapter==Beat.Hook?1.66f:
                       ruptured?4.24f:collapsing?3.12f:.79f;
        sound.StopPursuit();
        if(shell)shell.enabled=false;
    }
    void ClearWounds(){
        if(veilSkin)veilSkin.SetFloat("_Scattered",0);
        injuryDuration=injuryTime=collapse=previousFold=hitGap=woundAge=0;
        strikes=0;ruptured=collapsing=reLand=perched=false;
        interruptedArc=default;interruptedAt=injuryReach=unseenWound=0;
    }
    void WoundedWindow(ref HollowBody.Action a,float t){
        // Withdraw from the actual pose, even halfway through a side peek.
        // The jamb and sill mask the retreat; keep the glazing in place.
        float pull=Ease(.24f,1.31f,t);
        float side=jambWindow?rimSign:-hitDirection;
        V inside=room.TransformPoint(paneOffset+side*(jambWindow?.79f:.29f),
            Min(paneFloor-1.57f,-2.55f),-1.12f);
        tenant.position=V.Lerp(hurtStart,inside,pull);
        a.leanOut*=1-pull;
        a.tilt*=1-pull;
        a.duck=Lerp(a.duck,1,Ease(.13f,.94f,t));
        a.avert=Lerp(a.avert,side*.87f,Ease(.075f,.57f,t));
        a.turn+=side*a.side*.52f*pull;
    }
    void WoundedHook(float t,float recoil){
        // Invert uses a different skeletal solve. Feeding it the last
        // upright walking pose for even one frame flips the entire body.
        float away=Ease(.12f,1.24f,t);
        hookReach=injuryReach*(1-away);
        V mask=MaskOnHook(hookReach);
        mask+=V.up*(.47f*away+.115f*recoil)+hookRight*(.079f*hitDirection*recoil);
        mask+=hookForward*(Max(0,V.Dot(eye.transform.position-hookEar,hookForward))*away);
        ShowHook(mask,eye.transform.position,0,Max(0,recoil));
        veilSkin.SetFloat("_Scattered",Ease(.62f,1.58f,t));
    }
    void InjuryStep(float dt){
        bodyClock+=dt;injuryTime+=dt;
        float t=injuryTime;
        var a=hitPose;a.time+=t;
        float halt=Ease(.015f,.314f,t);
        float lash=Ease(0,.061f,t)*(1-Ease(.074f,.305f,t));
        float recoil=lash-.24f*Ease(.11f,.207f,t)*(1-Ease(.207f,.421f,t));
        // Catch the fall with the hands. A broken pursuit gets one last
        // attempt to look up, then the arm gives way under its weight.
        float stand=ruptured?0:Ease(2.08f,3.03f,t);
        float weight=collapsing?Ease(.112f,.586f,t):0;
        collapse=Max(weight,previousFold)*(1-stand);
        a.phase+=1.23f*(1-Exp(-7.1f*t))*a.run;
        a.run*=1-halt;
        a.force*=1-halt;a.capture*=1-halt;a.extend*=1-halt;
        a.raise*=1-halt;a.dive*=1-halt;a.call*=1-halt;
        a.impact=recoil;a.woundSide=hitDirection;a.highHit=highHit;
        a.fallen=collapse;
        if(!perched){
            a.fold=Max(.53f*halt,a.fold);a.tuck*=1-halt;
            a.coil=Max(a.coil*(1-halt),Ease(.08f,.38f,t)*(1-Ease(.4f,.73f,t)));
            a.crawl=Max(collapse,a.crawl*(1-halt));a.climbPhase+=.63f*halt;
            a.look=eye.transform.position;
            if(ruptured){
                a.lastLook=Ease(.67f,1.19f,t)*(1-Ease(1.34f,1.81f,t));
                a.slack=Ease(1.37f,1.94f,t);
            }
        }
        if(reLand){
            // Retain the surveyed arc past railings instead of interpolating
            // directly through the parapet to the landing spot.
            interruptedAt=Min(1,interruptedAt+dt/Max(.01f,interruptedArc.time));
            tenant.position=visitor.foot=interruptedArc.At(interruptedAt);
            tenant.rotation=Q.Slerp(hurtFacing,Q.LookRotation(Direction(transform.position-hurtLand)),Ease(0,.33f,t));
            a.aloft=interruptedAt<1;
            if(!a.aloft)reLand=false;
        }else if(!perched)a.aloft=false;
        if(visitor.window)WoundedWindow(ref a,t);
        if(chapter==Beat.Hook)WoundedHook(t,recoil);
        else{
            if(ruptured&&!visitor.window){
                // The stain advances over the resting skin, not abstract
                // screen-space noise. The contact shadow dies with it.
                a.erode=Ease(1.80f,4.13f,t);
                veilSkin.SetFloat("_Scattered",a.erode);
            }
            puppet.Perform(a);
        }
        if(ruptured&&!perched&&t>1.6f){
            // A glimpse of an empty street on turning back is allowed only
            // after the whole skinned body really cleared the view.
            GeometryUtility.CalculateFrustumPlanes(eye,injuryPlanes);
            bool visible=GeometryUtility.TestPlanesAABB(injuryPlanes,puppet.surface.bounds);
            unseenWound=visible?0:unseenWound+dt;
        }
        if(t<injuryDuration&&unseenWound<.24f)return;
        if(visitor.window){
            vacantPane=visitor;vacantRoom=true;RememberPane();
        }
        if(ruptured||visitor.window||chapter==Beat.Hook){
            returning=ruptured;
            VeilWait(ruptured?Dice(19,28):Dice(3.1f,6.1f));return;
        }
        injuryDuration=collapse=0;
        if(chapter==Beat.Soffit){skitterBack=true;return;}
        if(perched||visitor.foot.z>51.9f||(!MayHunt&&chapter!=Beat.Rush&&chapter!=Beat.Leap)||!ClearLane(visitor.foot)){
            // Reuse the encounter's real exit route. The body must reach
            // cover or leave the view before the director can put it away.
            Leave();return;
        }
        DropCover();ClearOverhang();
        if(shell)shell.enabled=true;
        BeginRun();
    }
    bool ReturnToWatch(){
        intent=Intent.Observe;
        if(TryVistaPane(true)||TryJamb(true))return true;
        // Some streets have no suitable high windows. Fall back to the
        // standard survey without selecting another attack.
        return false;
    }
}
