using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Walk {
    IEnumerator DongmenProof(string path){
        int w=StreetIndex.Haifeng;DirectTravel(w);Physics.SyncTransforms();yield return null;
        bool ok=World==w&&StreetIndex.Catalogue(w)==32&&StreetIndex.Recording(w)==32&&
            TravelSlot(10,true)==w&&KeyName(w)=="Ctrl + −"&&sound.Audible(w);
        ok&=hfPrint.width==8192&&hfPrint.height==4096;
        bool loaded=hfContact&&hfContact.height==4096&&hfSurfaces.Length==SummerMaps.Length;
        for(int i=0;i<SummerMaps.Length;i++){
            string label=System.IO.Path.GetFileNameWithoutExtension(SummerMaps[i]);
            var tex=Shader.GetGlobalTexture("_"+label);
            int size=label=="HFOrange"?1024:label=="HFLabels"?4096:2048;
            bool bound=tex&&tex==hfSurfaces[i]&&tex.width==size&&(label!="HFOrange"||tex.height==1536);
            loaded&=bound;
            if(!bound)Debug.LogError("Missing "+label+" at "+size);
        }
        ok&=loaded;
        Debug.Log($"HF TYPE CHECKED {ok} {hfPrint.width}x{hfPrint.height} {hfPrint.format} maps={loaded}");
        foreach(var r in sharedStreet)ok&=r&&r.sharedMaterial==hfSkin;
        var place=Street(w);
        int live=0,parked=0;
        foreach(var node in place.GetComponentsInChildren<Transform>(true)){
            string s=node.name;
            if(s.Contains("Road traffic")||s.Contains("Spokes")||s.Contains("seller")||
               s.Contains("Waiting")||s.Contains("Morning paper")||s.Contains("Palm fan")||s.StartsWith("HF   Pavement ")&&!s.Contains("trees and lamps"))live++;
            if(s.StartsWith("HF   Post office parking ")||s.StartsWith("HF   Parked "))parked++;
        }
        ok&=live==0&&parked==19&&place.GetComponentsInChildren<MonoBehaviour>(true).Length==0&&
            place.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length==0;
        Debug.Log($"EMPTY STREET {ok} peopleAndTraffic={live} parked={parked}");
        void View(string name,float x,float z,float a,float b,float f=56,int px=2304){
            Place(new V(x,-.072f*z+.025f,z),a,b);eye.fieldOfView=f;Snap(path,name,px);
        }
        // Keep weathered print close-ups at a standing, accessible viewpoint.
        View("Orange",-.829f,4.581f,-72,-4,47);
        View("OrangeDetail",-1.536f,5.521f,-90,-7.9f,35);
        View("OrangeCounter",-1.338f,4.364f,-67,-5.4f,33);
        View("TypeMetal",-.313f,15.411f,-71,-21,54);
        View("PhotoSign",.35f,2.017f,63,-21,55);
        View("OldPhone",.21f,1.167f,-26,-22,41);
        View("RoadSign",-.134f,47.654f,-24,-13,36);
        View("Windows",.162f,1.529f,66,-5,62);
        View("NormalWindow",start.x,start.z,angle.y,angle.x,56,1440);
        bool sloped=Shader.GetGlobalTexture("_WetImage") is RenderTexture lane&&lane.IsCreated();
        View("DampLane",.19f,-1.738f,-1,8,64);
        View("AfterRain",-.44f,45.78f,5,-7,66);
        View("Light",.702f,48.39f,-3,9,61);
        View("Weather",.047f,47.137f,3,-18,66);
        View("Gutter",-.22f,6.912f,-24,27,59);
        View("Evening",-.42f,51.37f,4,-8,58);
        bool flat=Shader.GetGlobalTexture("_WaterImage") is RenderTexture street&&street.IsCreated();
        ok&=sloped&&flat&&Shader.GetGlobalFloat("_BelowStreet")==0&&Shader.GetGlobalFloat("_Season")==14;
        Debug.Log($"EVENING WEATHER slope={sloped} crossing={flat} state={ok}");
        View("FrontDesk",.093f,4.021f,-96,4,49);
        View("StudioDoor",1.38f,3.64f,112,1,56);
        View("Mirror",-.894f,15.607f,-61,2,51);
        View("AtCounter",1.886f,9.942f,91,5,61);
        View("Lane",start.x,start.z,angle.y,angle.x,56);
        View("Telephone",.746f,.857f,-49,-4,63);
        View("DoorDetail",1.23f,-4.64f,69,-7,51);
        View("StoolSide",.018f,16.519f,-87,11,63);
        View("Pole",.014f,47.321f,109,4,59);
        View("Door",-.947f,-6.12f,59,-6,56);
        View("Moped",.61f,-.616f,-37,10,56);
        View("Ice",.18f,4.43f,-95,4,66);
        View("Studio",-.964f,.95f,57,-2,64);
        View("Rice",.61f,6.889f,-42,-2,66);
        View("Stall",-.12f,9.806f,-70,4,54);
        View("Discs",-.943f,6.581f,48,-5,61);
        View("CD",2.36f,10.011f,82,6,51);
        View("Haircut",.74f,12.32f,-36,-4,55);
        View("Barber",1.556f,16.437f,-83,-6,57);
        View("Middle",.41f,20.91f,-1,-5,60);
        View("Above",1.14f,20.6f,-46,-38,67);
        View("Dance",.14f,24.17f,-35,-8,61);
        View("Type",-.62f,7.50f,71,-6,64);
        View("Downhill",-.441f,34.53f,1,1.43f,49);
        View("Dongmen",-.934f,43.642f,3,-2,58);
        View("Corners",-.031f,46.21f,1,-3,64);
        View("Still",.149f,46.53f,3,-2,61);
        View("News",-.308f,50.92f,6,-4,34);
        View("Wall",1.275f,9.747f,81,-6,69);
        View("Xiaomi",.64f,46.882f,-54,1,59);
        View("Steamer",-1.481f,49.268f,-88,19,45);
        View("Exchange",-.847f,47.18f,36,3,61);
        View("Umbrella",-.811f,48.562f,46,7,53);
        View("Fan",1.008f,48.682f,60,23,37);
        View("Teacup",.052f,49.289f,69,13,43);
        View("Mail",1.417f,50.442f,86,31,39);
        View("Home",.514f,45.521f,12,-3,52);
        View("County",-.24f,46.79f,5,-2,61);
        View("Summer",-.38f,47.684f,15,-1,62);
        View("Awning",-.883f,49.441f,38,3,52);
        View("Market",-.24f,47.553f,-9,-1,60);
        View("Square",-.536f,50.533f,-9,-3,60);
        View("Crosswalk",-.264f,51.472f,1,-3.8f,60);
        View("Post",.14f,51.42f,4,-6,46);
        View("Zebra",.14f,51.42f,1,4,52);
        View("Avenue",-.58f,51.517f,-4,-3,55);
        View("Street",-.928f,51.369f,-41,-5,61);
        View("West",.258f,51.436f,-73,-3,61);
        View("East",.06f,51.446f,68,-5,64);
        View("Back",.197f,51.52f,181,-4,69);
        View("WayHome",-.613f,27.873f,178,-7,62);
        View("Top",.18f,-7.43f,183,-9,59);
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();yield return null;Snap(path,"Menu",1920);
        ok&=PickZone(Zone(w).center)==w;
        RevealCard(StreetIndex.Moor);
        ok&=selected==w&&PickZone(Zone(StreetIndex.Moor).center)==StreetIndex.Moor;
        Press(StreetIndex.Portico);Press(goButton);
        ok&=!InHaifeng&&World==StreetIndex.Portico&&sharedStreet[0].sharedMaterial==porticoSkin;
        OpenSettings();Press(w);Press(goButton);
        ok&=World==w&&sound.Audible(w)&&sharedStreet[0].sharedMaterial==hfSkin;
        yield return null;
        Place(start,0,0);
        for(int i=0;i<940;i++)Advance(V.forward,true,i==418,1f/60);
        ok&=transform.position.z>51.3f&&transform.position.z<51.8f&&body.isGrounded;
        Debug.Log($"WALK TO THE POST OFFICE {ok} end={transform.position}");
        StreetCorner(V.zero,false,false,true,.016f);
        seatedTime-=1;StreetCorner(V.zero,false,false,false,.016f);
        eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
        ok&=onStool&&Mathf.Abs(eye.transform.position.y-stool.y-1.129f)<.012f;
        Snap(path,"Sit",2304);
        eye.transform.localRotation=Quaternion.Euler(24,104,0);
        Snap(path,"Letter",2304);
        eye.transform.localRotation=Quaternion.Euler(22,116,0);
        Snap(path,"EmptyStool",2304);
        Switch(StreetIndex.Portico);ok&=!onStool;Switch(w);
        for(int k=0;k<18;k++)Advance(V.zero,false,false,1f/60);
        StreetCorner(V.zero,false,false,true,.016f);ok&=onStool;
        StreetCorner(V.forward,false,false,false,.016f);ok&=!onStool;
        ok&=CheckSideTravel();
        Debug.Log($"DONGMEN CHECK {ok} worlds={Worlds} seat={eye.transform.localPosition.y} skin={sharedStreet[0].sharedMaterial.name}");
        Application.Quit(ok?0:3);
    }
}
