using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Walk {
    static readonly int revealBase=Shader.PropertyToID("_RevealBase"),revealPlane=Shader.PropertyToID("_RevealPlane");
    Transform room;
    bool vacantRoom;
    Site vacantPane;
    MaterialPropertyBlock indoors;
    float paneFloor,paneOffset,paneLean;
    bool jambWindow;
    float rimSign;
    ShaftMachine liftCarrier;
    int liftIndex;
    V liftSill;
    void BindLiftWindow(){
        if(Worlds<StreetIndex.Shaft)return;
        var panes=haunts[StreetIndex.Shaft];
        foreach(var m in Street(StreetIndex.Shaft).GetComponentsInChildren<ShaftMachine>(true)){
            if(m.rotor||m.needle)continue;
            // Hoist is surveyed at local y=0, even when this world is first
            // visited with the lift already in motion. Match its own mesh.
            var bounds=m.GetComponent<MeshFilter>().sharedMesh.bounds;
            for(int i=0;i<panes.Count;i++){
                if(!panes[i].window)continue;
                V local=m.transform.InverseTransformPoint(panes[i].foot);
                local.y+=m.transform.localPosition.y;
                if(!bounds.Contains(local))continue;
                liftCarrier=m;liftSill=local;liftIndex=i;
                m.LiftMoved+=FollowLift;
                FollowLift();
                return;
            }
        }
    }
    void FollowLift(){
        var panes=haunts[StreetIndex.Shaft];
        Site s=panes[liftIndex];
        V old=s.foot;
        s.foot=liftCarrier.transform.TransformPoint(liftSill);
        panes[liftIndex]=s;
        // Site is a value type. Carry the pending reveal and the empty
        // window too, retaining the selected pose and the original lean.
        if(vacantRoom&&vacantPane.foot==old)vacantPane.foot=s.foot;
        if(!visitor.window||visitor.foot!=old)return;
        visitor.foot=s.foot;
        if(!room||room.position!=old)return;
        V move=s.foot-old;
        room.position=s.foot;
        tenant.position+=move;
        if(Stunned)hurtStart+=move;
        SetAperture(s);
    }
    // Choose a standing spot at the back of the reveal once, at arrival.
    // The occupant stays put when the observer moves, giving real parallax.
    void SettleInRoom(){
        V eyeInRoom=room.InverseTransformPoint(eye.transform.position);
        V mask=room.InverseTransformPoint(puppet.Crown);
        float aimX=(visitor.flip?1:-1)*Min(.17f,visitor.span*.164f)*(1-Abs(paneLean)*3.9f);
        float aimY=visitor.pose==6?.30f:Min(visitor.rise*.59f,1.14f);
        if(jambWindow){
            aimX=rimSign*Max(.015f,Min(.67f,visitor.span*.5f-.236f));
            aimY=Min(.94f,visitor.rise*.52f);
        }else if(Abs(paneLean)<.23f)aimY=Min(Lerp(.46f,.82f,Ease(20,48,eyeInRoom.magnitude)),aimY);
        float scale=-mask.z/Max(1,eyeInRoom.z);
        paneOffset+=Clamp(aimX+(aimX-eyeInRoom.x)*scale-mask.x,-3.18f,3.18f);
        paneFloor+=Clamp(aimY+(aimY-eyeInRoom.y)*scale-mask.y,-.55f,.67f);
    }
    // At an oblique angle a face centred in the room sits behind the jamb.
    // Check the projected clear width, then lean from the far side of the opening.
    static bool CanPeer(Site s,V to){
        float normal=-V.Dot(to,s.normal);
        if(normal<1.55f)return false;
        float across=Abs(V.Dot(V.Cross(V.up,s.normal),to));
        return normal/to.magnitude>=.155f && s.span*normal/to.sqrMagnitude>.0093f &&
               .195f*across/normal<s.span-.205f && Abs(to.y)/normal<1.56f;
    }
    void ShutRoom(){
        vacantRoom=false;
        if(room)room.gameObject.SetActive(false);
    }
    void OpenRoom(Site s){
        vacantRoom=false;
        if(!s.window){ShutRoom();return;}
        if(!room){
            room=new GameObject("Upper room").transform;
            indoors=new MaterialPropertyBlock();
            indoors.SetFloat("_Indoors",1);
        }
        room.SetPositionAndRotation(s.foot,Quaternion.LookRotation(s.normal,V.up));
        V view=room.InverseTransformPoint(eye.transform.position);
        float w=s.span*.5f-.025f,h=s.rise-.041f;
        float tangent=view.x/Max(1,view.z);
        float edgeLean=SmoothStep(0,1,InverseLerp(.54f,2.7f,Abs(tangent)));
        float offset=Min(.24f,.33f*w)*(s.flip?1:-1)*(1-edgeLean);
        paneOffset=offset;
        paneLean=Clamp(.19f*tangent,-.24f,.24f);
        paneFloor=Clamp(-1.90f+.49f*Min(1.79f,h)-.28f*(view.y-.59f)/Max(1,view.z),-1.51f,-.64f);
        ActivateRoom(s);
    }
    void ActivateRoom(Site s){
        room.gameObject.SetActive(true);
        veilSkin.EnableKeyword("PANE_VIEW");
        SetAperture(s);
    }
    void SetAperture(Site s){
        var at=s.foot;
        indoors.SetVector(revealBase,new Vector4(at.x,at.y+.022f,at.z,s.span*.5f-.025f));
        indoors.SetVector(revealPlane,new Vector4(s.normal.x,s.normal.z,s.rise-.041f,0));
        puppet.surface.SetPropertyBlock(indoors);
    }
}
