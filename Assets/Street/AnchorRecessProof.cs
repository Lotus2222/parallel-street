using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Walk {
    System.Collections.IEnumerator RecessCheck(System.Action<int> score){
        int waiting=0,sprang=0,failed=0,worlds=0,evaded=0;
        for(int w=1;w<=Worlds;w++){
            if(Refuge(w))continue;
            int before=waiting;
            for(int slot=0;slot<4;slot++){
                int seed=w*700+slot;
                SetPassage(w,slot,seed);
                if(!TryRecess())continue;
                waiting++;
                V still=visitor.foot;
                float from=initialGap;
                for(int k=0;k<49;k++){
                    if(depthAge>.13f)VeilRender();
                    TickVeil(1f/30);
                }
                bool held=inRecess&&visitor.foot==still&&shell.enabled;
                bool wasHidden=LowCover(still);
                int step=0;
                for(;step<198&&inRecess;step++){
                    Advance(V.forward,true,false,1f/30);
                    Physics.SyncTransforms();
                    if(step%4==0)VeilRender();
                    TickVeil(1f/30);
                }
                float d=V.Dot(still-transform.position,laneDirection);
                if(!held||!wasHidden||diving&&(from-d<2||flight.from!=still))failed++;
                if(diving)sprang++;
                Debug.Log($"RECESS {w} {slot} hidden={wasHidden} held={held} at {still} to {cornerJump.to} gap={from:F1}->{d:F2} wait={step} {flight.kind}");
                if(diving){
                    for(int t=0;t<180&&chapter!=Beat.Wait&&chapter!=Beat.Torn&&chapter!=Beat.Leave;t++){
                        if(t<14)Advance(V.forward,true,false,1f/30);
                        if(t%4==0&&chapter==Beat.Threat)VeilRender();
                        TickVeil(1f/30);
                        if(diving&&!AirRoom(visitor.foot,.22f))failed++;
                    }
                    if(chapter==Beat.Torn&&(airborne||Flat(visitor.foot-transform.position).magnitude>1.016f))failed++;
                }
                if(evaded==0&&step<198){
                    SetPassage(w,slot,seed);
                    if(!TryRecess())failed++;
                    else{
                        for(int t=0;t<35&&inRecess;t++){
                            Advance(V.back,true,false,1f/30);
                            TickVeil(1f/30);
                        }
                        if(inRecess||diving||chapter!=Beat.Leave)failed++;else evaded++;
                    }
                }
            }
            if(waiting>before)worlds++;
            yield return null;
        }
        Debug.Log($"PASSAGE recess={waiting}/{worlds} worlds triggered={sprang} retreat={evaded} errors={failed}");
        score(failed+(sprang<1||worlds<1?1:0));
    }
}
