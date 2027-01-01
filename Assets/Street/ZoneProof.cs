using UnityEngine;
using System.Collections;

public partial class Walk {
    IEnumerator ZoneProof(string path){
        DirectTravel(StreetIndex.Zone);
        yield return null;
        bool valid=World==StreetIndex.Zone&&Worlds==StreetIndex.Total&&StreetIndex.Catalogue(World)==30&&StreetIndex.Recording(World)==30
            &&StreetIndex.Recording(Worlds+1)==21&&TravelSlot(8,true)==0&&KeyName(World)==string.Empty;
        foreach(var r in sharedStreet)valid&=r&&r.sharedMaterial==zoneSkin;
        void View(string title,float x,float z,float yaw,float pitch,float lens=58,int width=1920){
            Place(new Vector3(x,-.072f*z+.025f,z),yaw,pitch);
            eye.fieldOfView=lens;
            Snap(path,title,width);
        }
        Snap(path,"Start",1920);
        View("Alley",.48f,-1.77f,-2,2);
        View("Bicycle",-.52f,1.427f,46,3,66);
        View("Stones",.63f,3.57f,-26,28,64);
        View("Cable",.926f,2.21f,-33,-24,67);
        View("Siding",-.22f,7.313f,2,4,57);
        View("Threshold",-.69f,11.42f,-9,2,66);
        View("Pole",.573f,16.84f,-34,-10);
        View("Window",-.8f,15.62f,-51,-8,69);
        View("Back",.12f,28.26f,178,-4);
        View("Rail",.71f,25.82f,-5,6);
        View("Meadow",-.837f,33.48f,4,-3);
        View("Landing",.284f,42.58f,-1,-4);
        View("Twilight",-.58f,47.51f,2,-4,60);
        View("Basin",-.12f,51.43f,1,-4,64,2304);
        View("Mill",.06f,51.47f,5,-3,49,2304);
        View("Intake",.67f,51.43f,21,2,38);
        View("Dam",-.48f,51.45f,-13,5,32);
        View("Marsh",.054f,51.52f,-21,6,54);
        View("Left",-1.15f,51.459f,-65,7,64);
        View("Right",.78f,51.43f,64,7,61);
        View("Below",-.016f,51.415f,-8,28,69);
        View("Uphill",-.13f,49.31f,181,-5,63);
        View("Gate",.07f,-6.71f,179,-8,60);
        Place(new Vector3(.317f,-.695f,10),1,74);
        sound.Track(.91f,false);
        Vector4 mark=Shader.GetGlobalVector("_MarshLeft")+Shader.GetGlobalVector("_MarshRight");
        valid&=mark.w>0&&Mathf.Abs(mark.y-10)<.01f;
        yield return new WaitForSeconds(.38f);
        Snap(path,"Ripples",1920);
        Place(start,angle.y,angle.x);eye.fieldOfView=56;
        OpenSettings();yield return null;
        Snap(path,"Menu",1920);Snap(path,"Small",960);
        valid&=PickZone(Zone(StreetIndex.Zone).center)==StreetIndex.Zone;
        int finalCard=StreetIndex.At(Worlds);
        RevealCard(finalCard);
        var last=Zone(finalCard);
        valid&=selected==StreetIndex.Zone&&PickZone(last.center)==finalCard&&
            PickZone(last.center+Vector2.right*last.width)==-1&&PickZone(Zone(1).center)!=1;
        Press(StreetIndex.Empire);Press(goButton);
        valid&=World==StreetIndex.Empire&&sharedStreet[0].sharedMaterial==usualSkin;
        valid&=Shader.GetGlobalVector("_MarshLeft")==Vector4.zero&&Shader.GetGlobalVector("_MarshRight")==Vector4.zero;
        OpenSettings();Press(21);Press(goButton);
        valid&=World==StreetIndex.Zone&&sharedStreet[0].sharedMaterial==zoneSkin;
        yield return null;
        Snap(path,"Return",1280);
        Debug.Log("ZONE CHECK "+valid+" worlds="+Worlds+" catalogue="+StreetIndex.Catalogue(World));
        Application.Quit(valid?0:3);
    }
}
