using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Walk {
    public void TriptychViews(string directory,int width){
        int previous=World;
        QualitySettings.antiAliasing=4;
        QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
        QualitySettings.shadowDistance=66;
        QualitySettings.shadowCascades=4;
        QualitySettings.shadowCascade4Split=new V(.095f,.258f,.55f);
        GetComponent<CharacterController>().enabled=false;
        eye.GetComponent<Contact>().player=this;
        void View(string name,float x,float z,float yaw,float pitch,float fov=56){
            transform.position=new V(x,-.072f*z+.025f,z);
            eye.transform.localPosition=V.up*height;
            eye.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
            eye.fieldOfView=fov;
            Physics.SyncTransforms();
            Snap(directory,EarthCode(World)+"-"+name,width);
        }
        ShowWorld(5);
        View("Gate",.12f,-10.4f,179,1);
        View("Arrival",start.x,start.z,angle.y,angle.x);
        View("Door",-1.36f,1.75f,39,-8);
        View("Tiles",.36f,3.2f,58,-5,58);
        View("Court",.6f,5.2f,-106,0);
        View("House",-.85f,21.5f,56,-7);
        View("Stair",1.25f,33,-51,6);
        View("Fountain",-.82f,37,-67,14);
        View("Sun",.91f,36,-69,-7,61);
        View("Landing",-1.24f,22,66,-8,61);
        View("Valley",.05f,50,0,0);
        ShowWorld(14);
        View("Arrival",start.x,start.z,angle.y,angle.x);
        View("Door",0,3.6f,90,0,64);
        View("Wall",.2f,7.5f,-110,0);
        View("Walk",-.42f,12,5,-5);
        View("Court",-.16f,22,54,-6);
        View("Return",0,37,179,-6);
        View("Apse",0,50,0,9,62);
        View("Cloister",0,51.42f,0,-3,55);
        View("Dome",0,50,9,-11,56);
        View("Horizon",0,51.45f,-11,4,38);
        OpalViews(directory,width);
        ShowWorld(previous);
        Debug.Log("TRIPTYCH photographed 5, 14, 25");
    }
}
