using System.Collections;
using UnityEngine;

public partial class Walk {
    void PorticoSet(string path,PorticoTrain train,bool quick){
        int width=quick?1280:1920;
        void View(string label,float x,float z,float turn,float pitch,float fov=56,float t=0,int w=0){
            transform.position=new Vector3(x,-.072f*z+.025f,z);
            eye.transform.localPosition=Vector3.up*height;
            eye.transform.localRotation=Quaternion.Euler(pitch,turn,0);
            eye.fieldOfView=fov;
            train.Pose(t);
            Snap(path,label,quick?width:w==0?width:w);
        }
        View("Lane",start.x,start.z,angle.y,angle.x);
        View("Fourteen",-.692f,1.534f,48,1,65);
        View("Arches",.868f,2.48f,-19,-7,66);
        View("Crossing",-.79f,6.927f,5,3,63);
        View("Wagon",-1.26f,7.88f,51,1.7f,60);
        View("Sun",.562f,13.38f,-7,3.9f,61);
        View("Ball",.65f,20.12f,-16,7,58);
        View("Bend",.035f,27.26f,-1,-3,61);
        View("Return",.58f,29.81f,178,-4,59);
        View("End",-.88f,36.63f,3,-3,60);
        View("Terrace",.05f,44.683f,0,-2,57);
        View("Piazza",-.22f,51.47f,0,4.59f,58,-.073f,2560);
        View("Ora",1.22f,51.51f,-.98f,3.08f,61,-.029f,2560);
        View("Passage",-.225f,51.52f,1,4.0f,44,.14f,2304);
        View("Clock",.04f,51.53f,21,1,34,1.26f);
        View("Torch",-.03f,51.412f,-14,-8,39,-1.68f);
        View("Shadow",.52f,51.525f,2,16,42,.4f);
        View("Left",-.72f,51.47f,-62,2,67);
        View("Right",.45f,51.41f,59,2,67);
        View("Below",-.29f,51.54f,1,37,63);
        View("Back",.15f,50.16f,179,-5,60);
        // Overlapping stationary views from the same spot for checking surface registration.
        View("LookUp",1.25f,49.65f,184.5f,-14.75f,56);
        View("LookLeft",1.25f,49.65f,174.5f,-14.75f,56);
        View("Gate",-.33f,-4.29f,179,-7,64);
        if(!quick){
            View("Arrival",.25f,51.525f,-.5f,4.8f,47,-1.41f);
            View("Passing",.25f,51.525f,-.5f,4.8f,47,.224f);
            View("Leaving",.25f,51.525f,-.5f,4.8f,47,2.22f);
            View("Empty",.25f,51.525f,-.5f,4.8f,47,10.6f);
        }
    }
#if UNITY_EDITOR
    public void StudyPortico(string path,PorticoTrain train){
        Atmosphere(StreetIndex.Portico);
        PorticoSet(path,train,true);
    }
#endif
    IEnumerator PorticoProof(string path){
        yield return null;
        int id=StreetIndex.Portico;
        var train=Street(id).GetComponentInChildren<PorticoTrain>();
        bool valid=World==id&&Worlds==StreetIndex.Total&&StreetIndex.Catalogue(World)==26&&
            TravelSlot(9,true)==World&&KeyName(World)=="Ctrl + 0"&&sound.Audible(id);
        foreach(var r in sharedStreet)valid&=r&&r.sharedMaterial==porticoSkin;
        var loc=train.engine.position;
        yield return new WaitForSeconds(.23f);
        valid&=train.engine.position.x-loc.x>1.35f;
        train.held=true;train.Pose(0);
        var at=train.engine.position;train.Pose(46);
        valid&=Vector3.Distance(at,train.engine.position)<.001f;
        body.enabled=false;
        PorticoSet(path,train,false);
        Place(start,angle.y,angle.x);eye.fieldOfView=56;train.Pose(0);
        OpenSettings();yield return null;
        Snap(path,"Menu",1920);Snap(path,"Small",960);
        int below=id+columns<=Worlds?id+columns:1+(id-1)%columns;
        valid&=PickZone(Zone(id).center)==id&&VerticalCard(id,1)==below;
        Press(StreetIndex.Zone);Press(goButton);
        valid&=InZone&&sharedStreet[0].sharedMaterial==zoneSkin;
        DirectTravel(StreetIndex.Empire);
        valid&=InEmpire&&sharedStreet[0].sharedMaterial==usualSkin;
        OpenSettings();Press(id);Press(goButton);
        valid&=World==id&&sharedStreet[0].sharedMaterial==porticoSkin;
        Place(start,0,0);
        float eyeDeviation=0;
        for(int i=0;i<974;i++){
            Advance(Vector3.forward,i>=90,i==126,1f/60);
            eyeDeviation=Mathf.Max(eyeDeviation,Mathf.Abs(eye.transform.localPosition.y-height));
        }
        Debug.Log("PORTICO eye offset during walk, run and jump = "+eyeDeviation);
        valid&=eyeDeviation<.00001f;
        valid&=body.isGrounded&&transform.position.z>51.3f&&transform.position.z<51.8f;
        Debug.Log("PORTICO CHECK "+valid+" catalogue="+StreetIndex.Catalogue(World)+" worlds="+Worlds+" at="+transform.position);
        Application.Quit(valid?0:3);
    }
}
