using UnityEngine;
using System.Collections;

public partial class Walk {
    IEnumerator ParisProof(string path){
        DirectTravel(StreetIndex.Paris);
        bool ok=World==StreetIndex.Paris&&parisPrint&&Shader.GetGlobalTexture("_ParisPrint")==parisPrint;
        yield return null;
        void View(string n,float x,float z,float yaw,float tilt,float f=56){
            Place(new Vector3(x,-.072f*z+.025f,z),yaw,tilt);
            eye.fieldOfView=f;Snap(path,n,1920);
        }
        View("Debut",-.56f,-1.14f,1.34f,-3);
        View("Terrasse",.665f,-1.08f,-47,1,62);
        View("Velo",-.11f,1.098f,42,4);
        View("Cafe",-1.159f,2.509f,-52,19,51);
        View("LeJour",-1.726f,3.127f,-56,34,34);
        View("Studio",-.863f,8.683f,39,-15,66);
        View("Hotel",-.34f,12.08f,6,-16,62);
        View("Retour",1.276f,7.942f,-150,-12,72);
        View("Passage",-.44f,27.19f,1,-4,64);
        View("Matin",.32f,39.82f,1,-6,57);
        View("Toits",0,51.43f,0,-5,53);
        View("Panorama",0,51.43f,0,-8,34);
        View("Gauche",-.86f,51.43f,-39,12,65);
        View("Droite",1.72f,51.43f,54,-5,65);
        View("Boulevard",1.64f,51.43f,0,32,67);
        View("Publicite",2.18f,51.39f,-115,-21,67);
        View("Plaque",1.21f,3.406f,88,-15,64);
        View("Square",-.42f,51.43f,1,9,54);
        View("Pente",-.36f,50.335f,178,-9,60);
        View("Ciel",-.356f,17.92f,34,-53,74);
        var car=FindAnyObjectByType<Boulevard>();
        if(car){
            float startX=car.transform.position.x;
            for(int j=0;j<8;j++)yield return null;
            ok&=Mathf.Abs(car.transform.position.x-startX)>.005f;
        }else ok=false;
        Debug.Log("PARIS CHECK "+ok);
        Application.Quit(ok?0:7);
    }
    void ParisJourney(float t,float k,ref float x,ref float z,ref float yaw,ref float tilt){
        float E(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        float terrace=E(.14f,2.4f)-E(2.63f,4.78f);
        float cinema=E(3.21f,5.18f)-E(5.62f,7.985f);
        float shop=E(7.385f,9.535f)-E(10.035f,12.526f);
        float bend=E(12.2f,14.891f)-E(14.911f,17.556f);
        float view=E(17.75f,21.205f);
        x=Walk.start.x+.74f*terrace-.33f*cinema+.85f*shop+.62f*E(12,19);
        z+=3.98f*Mathf.SmoothStep(0,1,k);
        yaw=1.34f-39*terrace+32*cinema-21*shop+12*bend;
        tilt=-3f+11*terrace-12*cinema-1*shop-5*bend+6.5f*view;
        eye.fieldOfView=56+5*cinema-4*view;
    }
}
