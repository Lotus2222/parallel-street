using UnityEngine;
using System.Collections;

public partial class Walk {
    IEnumerator CheckShaft(string path){
        DirectTravel(StreetIndex.Shaft);
        bool ok=InShaft&&shaftPrint&&Shader.GetGlobalTexture("_ShaftPrint")==shaftPrint;
        yield return null;
        void View(string n,float x,float z,float yaw,float tilt,float f=56){
            Place(new Vector3(x,-.072f*z+.025f,z),yaw,tilt);
            eye.fieldOfView=f;Snap(path,n,1920);
        }
        View("Alley",-.56f,-1.14f,1.34f,-3);
        View("Door",-.12f,1.098f,42,4);
        View("Shop",.7f,-1.19f,-49,3,64);
        View("Fan",.2f,-6.128f,179,-9,63);
        View("Overhead",-.1f,9.1f,37,-56,69);
        View("Homes",.25f,14.57f,-42,-2,64);
        View("Valves",-.34f,21.353f,53,-4,62);
        View("Passage",-.44f,27.19f,1,-4,64);
        View("Mouth",.15f,37.2f,0,-4,57);
        View("Deck",-.26f,43.1f,0,-6,60);
        View("Basin",0,51.43f,0,-7,62);
        View("Gauge",.53f,51.32f,10,-16,43);
        View("Crown",1.24f,51.43f,4,-51,69);
        View("Lower",-.84f,51.43f,-1,28,62);
        View("Pit",2.36f,51.43f,-36,32,61);
        View("West",.34f,51.43f,-58,4,64);
        View("East",1.42f,51.43f,65,-18,61);
        View("Return",-.36f,50.335f,178,-9,60);
        DirectTravel(StreetIndex.Paris);
        yield return null;
        DirectTravel(StreetIndex.Shaft);
        yield return null;
        float limit=Time.realtimeSinceStartup+18;
        while(Time.realtimeSinceStartup<limit){
            float t=Shader.GetGlobalFloat("_ReliefTime");
            if(t>11.92f&&t<12.625f)break;
            yield return null;
        }
        ok&=Time.realtimeSinceStartup<limit;
        View("Relief",.53f,51.32f,10,-16,43);
        var machines=Street(StreetIndex.Shaft).GetComponentsInChildren<ShaftMachine>();
        ok&=machines.Length==3;
        foreach(var m in machines){
            var t=m.transform;
            float start=t.localPosition.y;
            Quaternion angle=t.localRotation;
            bool changed=false;
            float end=Time.realtimeSinceStartup+1;
            do{
                yield return null;
                changed=(m.rotor||m.needle)?Quaternion.Angle(t.localRotation,angle)>.004f:Mathf.Abs(start-t.localPosition.y)>.00001f;
            }while(!changed&&Time.realtimeSinceStartup<end);
            ok&=changed;
        }
        Debug.Log("SHAFT CHECK "+ok);
        Application.Quit(ok?0:7);
    }
}
