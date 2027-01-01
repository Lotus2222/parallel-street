using System.Collections;
using UnityEngine;

// Run with -streetProof <folder> -streetRain. Add -streetHandlingFrames
// for continuous 30 Hz capture using the regular first-person camera.
public partial class Walk {
    IEnumerator WristRainProof(string path){
        int errors=0;
        void Check(bool ok,string label){
            Debug.Log("RAIN "+(ok?"PASS ":"FAIL ")+label);
            if(!ok)errors++;
        }
        bool record=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-streetHandlingFrames")>=0;
        PrepareHands();PrepareCargo();PrepareVeil();veilTest=true;
        DirectTravel(4);ClearPassage();Place(start,angle.y,angle.x);
        Physics.SyncTransforms();ToggleWrist();
        double time=30;
        const float dt=1f/60;
        void Frame(int turn=0,bool fire=false,bool aim=false){
            time+=dt;WristKeys(time,turn,false);
            HandleCargoKeys(dt,false,false,fire,aim);
            WristFrame(time,dt);
        }
        for(int j=0;j<100;j++)Frame();
        yield return null;
        float saved=Time.captureDeltaTime;
        if(record)Time.captureDeltaTime=1f/30;
        for(int i=0;i<360;i++){
            if(i==141)ToggleWrist();
            if(i==157){
                SetParcel(Receiver,Where.Hand);SetParcel(Magazine,Where.InWell);
                RefreshCargo();FinishHandling();fireTime=5;quiet=0;
                HandleItem(Manipulation.Join,Receiver);
            }
            Frame(i==58?1:0,i==324,i>=297);
            if(i==51)Snap(path,"Glass",1920);
            if(i==88)Snap(path,"Gloves",1920);
            if(i==203)Snap(path,"Slide",1920);
            if(i==320)Snap(path,"Sights",1920);
            if(i==328)Snap(path,"Recoil",1920);
            if(record&&i%2==0)Snap(path,"Contact"+(i/2).ToString("D3"),1920);
            if(i%(record?2:18)==0)yield return null;
        }
        Time.captureDeltaTime=saved;
        Check(wrist.gloveHits>0&&wrist.glassHits>0&&wrist.metalHits>0,
            $"glove={wrist.gloveHits} glass={wrist.glassHits} hardware={wrist.metalHits}");
        Check(wrist.unions>0&&wrist.runoff>0,$"mergers={wrist.unions} detached={wrist.runoff}");
        Check(wrist.clothUnions>0,$"cloth mergers={wrist.clothUnions} detached={wrist.clothRunoff}");
        // Force a new shelter trace under a solid canopy in the same street.
        var canopy=GameObject.CreatePrimitive(PrimitiveType.Cube);
        canopy.GetComponent<Renderer>().sharedMaterial=streetPaving.sharedMaterial;
        canopy.transform.position=eye.transform.position+Vector3.up*3+Vector3.forward*3;
        canopy.transform.localScale=new Vector3(8,.2f,8);
        Place(start+Vector3.forward*3,angle.y,angle.x);
        for(int i=0;i<12;i++)Frame();
        yield return null;
        int Count()=>wrist.gloveHits+wrist.glassHits+wrist.metalHits;
        int before=Count();
        for(int i=0;i<90;i++)Frame();
        Check(wrist.RainOpenness==0&&before==Count()&&wrist.Moisture>0,
            $"shelter exposure={wrist.RainOpenness:F2} hits={Count()-before} damp={wrist.Moisture:F2}");
        Destroy(canopy);
        DirectTravel(1);ClearPassage();
        for(int i=0;i<1080;i++)Frame();
        Check(wrist.Dry,"no active beads, trails or spray after drying");
        Debug.Log("RAIN CHECK errors="+errors);
        yield return null;
        Application.Quit(errors==0?0:4);
    }
}
