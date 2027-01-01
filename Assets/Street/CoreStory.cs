using UnityEngine;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Walk {
    const float SeatTime=.68f, BootTime=7.2f;
    bool steamSeen,steamDead,coreFound;
    double steamAway;
    float repairAge=-1, giftTime;
    V entryPoint;
    Q entryAngle;

    bool FirstSight(V target){
        var p=eye.WorldToViewportPoint(target);
        return p.z>eye.nearClipPlane&&p.z<=12&&p.x>.02f&&p.x<.98f&&
               p.y>.02f&&p.y<.98f&&brassTrader.Visible(target);
    }
    void TickCoreStory(float dt){
        if(dt<=0)return;
        if(!brassTrader||cargo==null||settingsOpen||inventoryOpen||falling||previewVeil)return;
        if(!steamDead){
            if(InSteam){
                steamAway=0;
                if(!steamSeen&&MerchantLive(brassTrader))
                    steamSeen=FirstSight(brassTrader.Face)||FirstSight(brassTrader.transform.position+V.up);
                return;
            }
            if(!steamSeen)return;
            steamAway+=dt;
            if(steamAway<=30)return;
            steamDead=true;
            brassTrader.ApplyStory(true,-1);
            SpawnCore(6,brassTrader.DropPoint);
            BeginMerchantPrelude();
            return;
        }
        if(repairAge<0){
            if(Owned(CoreSlot))coreFound=true;
            return;
        }
        if(!dustTrader||!MerchantLive(dustTrader))return;
        if(repairAge>=SeatTime+BootTime){
            giftTime=Max(0,giftTime-dt);
            return;
        }
        AdvanceRepair(dt);
    }
    bool AtSocket(){
        if(!dustTrader||!MerchantLive(dustTrader)||repairAge>=0)return false;
        var socket=dustTrader.SocketPoint;
        if(!WithinReach(socket,1.87f))return false;
        var aim=socket-eye.transform.position;
        return V.Dot(aim.normalized,eye.transform.forward)>.919f&&dustTrader.Visible(socket);
    }
    bool InstallCore(){
        if(!steamDead||!CoreHeld||!AtSocket())return false;
        // Transfer the same object from the wrist renderer to the empty bay.
        var port=dustTrader.Port;
        var start=eye.transform.TransformPoint(new V(CarryingCore?.15f:-.15f,-.12f,.46f));
        entryPoint=port.InverseTransformPoint(start);
        entryAngle=Q.Inverse(port.rotation)*eye.transform.rotation*Q.Euler(12,180,22);
        ConsumeCore();
        relay.item.SetParent(port,false);
        relay.item.localScale=V.one;
        relay.item.gameObject.SetActive(true);
        repairAge=0;
        AdvanceRepair(0);
        return true;
    }
    void AdvanceRepair(float dt){
        const float end=SeatTime+BootTime;
        float previous=repairAge;
        repairAge=Min(end,previous+dt);
        var port=dustTrader.Port;
        // Keep the last gesture for the player's return if they walked off.
        if(repairAge>=end&&(V.Distance(transform.position,dustTrader.transform.position)>4.3f||
            V.Dot(eye.transform.forward,(dustTrader.Face-eye.transform.position).normalized)<.42f)){
            repairAge=end-.001f;
        }
        float u=Clamp01(repairAge/SeatTime);
        float move=SmoothStep(0,1,Clamp01(u/.78f));
        float lockIn=SmoothStep(0,1,InverseLerp(.74f,1,u));
        relay.item.localPosition=V.Lerp(entryPoint,V.forward*.126f,move)
            +V.up*(.096f*Sin(PI*move))-V.forward*(.096f*lockIn);
        relay.item.localRotation=Q.Slerp(entryAngle,Q.Euler(0,0,-25),move)*Q.Euler(0,0,25*lockIn);
        float power=Clamp01((repairAge-SeatTime)/BootTime);
        dustTrader.ApplyStory(true,power);
        void Cue(float fraction,Clack id,float volume){
            float beat=SeatTime+BootTime*fraction;
            if(previous<beat&&repairAge>=beat)ClickAt(id,port.position,volume);
        }
        Cue(0,Clack.Seat,.56f);Cue(.06f,Clack.Dry,.23f);Cue(.17f,Clack.Wire,.24f);
        Cue(.43f,Clack.Lock,.31f);Cue(.58f,Clack.Soil,.62f);Cue(.71f,Clack.Soil,.41f);
        Cue(.91f,Clack.Forward,.28f);
        float spark=Max(0,1-Abs(power-.067f)*28)+Max(0,1-Abs(power-.17f)*28);
        relay.finish.SetFloat("_Filament",1-lockIn+spark+1.45f*SmoothStep(0,1,InverseLerp(.22f,.71f,power)));
        if(repairAge<end)return;
        var ground=dustTrader.transform.position+dustTrader.transform.forward*1.25f;
        ground.y=-.072f*ground.z+.006f;
        GrantMask(ground);
        dustTrader.Thank();
        giftTime=7;
    }
    bool StoryReminder(){
        if(AtSocket()){
            maskHint=CoreHeld?"E   安装机械核心":CoreInBasket?"机械核心在车篮里":
                Owned(CoreSlot)?"B   将机械核心拿在手里":"胸口缺了一枚机械核心";
        }else if(giftTime>0&&World==StreetIndex.Bastion&&maskPiece.place==Where.Pack)
            maskHint="行商送给你一副磁吸面罩    B   查看";
        else if(hintTimer>0&&CoreInBasket)
            maskHint=World==StreetIndex.Bastion?"机械核心在车篮里":"车篮已装好机械核心";
        else if(hintTimer>0&&Owned(CoreSlot))
            maskHint=World==StreetIndex.Bastion?"把核心装进咖啡车旁的行商胸口":"跨街前，把机械核心放进车篮";
        else if(hintTimer>0&&coreFound&&corePiece.place==Where.Pavement&&corePiece.world!=World)
            maskHint="机械核心留在 "+EarthCode(corePiece.world);
        else return false;
        return true;
    }
}
