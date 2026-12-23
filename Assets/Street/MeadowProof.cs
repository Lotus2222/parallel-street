using UnityEngine;

public partial class Walk
{
    void MeadowProof(string path){
        void Shot(string label,float x,float z,float turn,float tilt,float fov=56){
            Place(new Vector3(x,-.072f*z+.025f,z),turn,tilt);eye.fieldOfView=fov;
            Snap(path,label,1920);
        }
        Shot("Screen",-.69f,1.6f,-48,4,44);
        Shot("Swim",-1.78f,2.45f,-54,6,39);
        Shot("Blue",-.16f,.49f,42,-5);
        Shot("Porch",.89f,7.53f,-26,-5);
        Shot("Blossom",.56f,14.34f,-43,1);
        Shot("Landing",-.43f,19.61f,32,-4);
        Shot("Run",1.03f,25.56f,-37,1);
        Shot("Garden",-.39f,31.72f,38,-6);
        Shot("Gate",.86f,39.75f,-27,2);
        Shot("Back",-.14f,-5,179,-8);
        Shot("Hill",-.43f,51.48f,181,-8);
        Shot("Sky",-.52f,51.49f,-4,-14,58);
        Shot("Lake",.33f,51.48f,2,7,59);
        Shot("Island",-.36f,51.42f,-23,3,35);
        Shot("Horizon",.12f,51.44f,17,-1,42);
    }
    void MeadowJourney(float t,float k,ref float x,ref float z,ref float look,ref float tilt){
        float Ease(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        float portal=Ease(.24f,2.39f)-Ease(2.78f,5.33f);
        float grass=Ease(5.35f,6.94f)-Ease(7.14f,9.11f);
        float stream=Ease(9.17f,11.67f)-Ease(12.02f,14.66f);
        float trees=Ease(13.42f,15.21f)-Ease(15.37f,17.26f);
        x+=-.55f*portal+.293f*grass+.81f*stream-.48f*trees;
        look+=-45*portal+17*grass-31*stream+10*trees+6*Ease(18,21.91f);
        tilt+=9*portal-6*grass+6*stream-4*trees+6*Ease(15,18)-9*Ease(18.23f,21.87f);
        z+=3.986f*Mathf.SmoothStep(0,1,k);
        eye.fieldOfView=56-8*portal+5.6f*Ease(16.77f,21.33f);
        aero.GetComponent<Brook>().SetTime(t);
    }
}
