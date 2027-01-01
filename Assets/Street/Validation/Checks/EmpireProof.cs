using UnityEngine;
using System.Collections;

public partial class Walk {
    IEnumerator EmpireProof(string path){
        DirectTravel(StreetIndex.Empire);
        bool ok=World==StreetIndex.Empire && Worlds==StreetIndex.Total && StreetIndex.Catalogue(World)==29 && StreetIndex.Recording(World)==29;
        yield return null;
        void View(string name,float x,float z,float heading,float tilt,float fov=56,int width=1920){
            Place(new Vector3(x,-.072f*z+.025f,z),heading,tilt);
            eye.fieldOfView=fov;
            Snap(path,name,width);
        }
        Snap(path,"Arrival",1920);
        View("Lane",-.56f,-1.14f,1.34f,-3);
        View("Bicycle",-.93f,1.27f,43,-3,68);
        View("Entrance",-.17f,4.57f,89,-4,61);
        View("Lamp",.83f,4.39f,-44,-8,63);
        View("Crossing",-.23f,13.3f,5,-4,57);
        View("Garden",-.7f,18.6f,81,-6,66);
        View("Walk",.21f,32.31f,1,-6,64);
        View("Rail",.5f,41.3f,0,-4,59);
        View("Uphill",-.43f,17.34f,180,-6,58);
        View("Canal",0,51.46f,0,-4,57);
        View("Reflection",0,51.45f,-.35f,1,42);
        View("Evening",-.23f,48.2f,-4,-4,64);
        View("Down",0,51.45f,1,24,67);
        View("Sky",.24f,51.45f,0,-45,76);
        View("Right",.65f,51.38f,54,5,65);
        View("Left",-.65f,51.38f,-54,5,65);
        View("Bridge",.43f,51.49f,72,4,44);
        View("Towpath",-.27f,51.44f,-74,4,48);
        View("Facade",-.06f,51.47f,-1,2,32);
        View("Summer",-.28f,51.43f,-1,-6,61,2304);
        View("Banks",.23f,51.46f,0,-5,48,2048);
        View("Back",.03f,49.6f,179,-8,63);
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();yield return null;
        Snap(path,"Menu",1920); Snap(path,"Small",960); Snap(path,"Square",1280,960);Snap(path,"Wide",2100,900);
        ok&=PickZone(Zone(3).center)!=3;
        RevealCard(3);
        Press(PickZone(Zone(3).center)); Snap(path,"Selected",1440);
        ok&=selected==3 && World==StreetIndex.Empire;
        CloseSettings(false); DirectTravel(1); OpenSettings();
        Press(StreetIndex.Empire); Snap(path,"Bright",1440);
        ok&=PickZone(Zone(StreetIndex.Empire).center)==StreetIndex.Empire;
        Press(goButton);ok&=World==StreetIndex.Empire && !settingsOpen;
        Debug.Log("EMPIRE CHECK "+ok+" worlds="+Worlds+" catalogue="+StreetIndex.Catalogue(World));
        Application.Quit(ok?0:3);
    }
}
