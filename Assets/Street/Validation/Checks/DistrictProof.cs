using System.Collections;
using UnityEngine;
public partial class Walk {
    // Fixed street-level cameras for checking the return flights, façades and views from both ends.
    IEnumerator DistrictProof(string path){
        void Still(string label,float x,float z,float heading,float tilt,float fov=61,int pixels=1640){
            Place(new Vector3(x,-z*.072f+.025f,z),heading,tilt);
            eye.fieldOfView=fov;
            Snap(path,label,pixels);
        }
        foreach(int w in new[]{2,4,7,StreetIndex.Orchard}){
            DirectTravel(w);
            yield return null;
            if(World!=w)throw new System.Exception("Street switch failed");
            if(w==2) {
                for(int i=0;i<2;i++){
                    float z=i==0?1.87f:26.11f;
                    float s=i==0?-1:1;
                    Still("Start"+i,0,z-3.1f,s*21,-16,65);
                    Still("Steps"+i,-s*1.89f,z+2.72f,s*90,-23,71);
                    Still("Under"+i,s*.97f,z+5.68f,s*123,-46,82);
                    Still("Turn"+i,-s*.98f,z+1.73f,s*61,-39,58);
                    Still("Back"+i,-s*.95f,z+9.57f,s*146,-9,61);
                }
            }else{
                string tag=w==4?"Rain":w==7?"Orbit":"Solar";
                Still(tag+"Lane",-.56f,-1.14f,1.34f,-5,61,1920);
                Still(tag+"Door",-.65f,2.08f,55,-5,62);
                Still(tag+"Shop",.74f,1.96f,-58,-5,67);
                if(w==StreetIndex.Orchard){
                    Still("Seeds",.34f,4.265f,-58,-6,58);
                    Still("Market",-.165f,17.36f,65,-3,58);
                }
                if(w==7)Still("Tickets",.51f,13.42f,-63,-4,57);
                Still(tag+"Middle",-.18f,17.14f,4,-13,67);
                Still(tag+"Bridge",0,32.3f,0,-4,58);
                Still(tag+"View",0,51.47f,0,-7,69,1920);
                if(w==4)Still("Launch",-.9f,51.46f,-13,8,47);
                Still(tag+"Low",-.65f,51.47f,24,21,64);
                Still(tag+"Return",.49f,49.1f,178,-7,69);
                Still(tag+"Left",.27f,51.4f,-45,-8,68);
                Still(tag+"Roof",.31f,8.73f,-17,-49,75);
            }
            Debug.Log("DISTRICT CHECK "+w);
        }
        Application.Quit();
    }
}
