using UnityEngine;

public partial class Walk
{
    void WinterProof(string path){
        void Shot(string label,float x,float z,float turn,float tilt,float fov=56){
            Place(new Vector3(x,-.072f*z+.025f,z),turn,tilt);eye.fieldOfView=fov;
            Snap(path,label,1920);
        }
        Shot("Fourteen",-.66f,.96f,41,1,53);
        Shot("Steps",-.65f,2.73f,1,32);
        Shot("Windows",.44f,2.8f,-39,-12);
        Shot("Heat",.19f,11.79f,29,1);
        Shot("Porch",.42f,18.65f,-32,-9);
        Shot("Side",-.55f,24.34f,27,-7);
        Shot("Pass",.46f,34.9f,-5,-7);
        Shot("Gap",.43f,40.5f,4,-7);
        Shot("Back",-.14f,-5,179,-8);
        Shot("Hill",-.43f,51.48f,181,-8);
        Shot("Sky",-.52f,51.49f,-4,-14,58);
        Shot("Works",-.61f,51.45f,-3,-9,49);
        Shot("Fins",.61f,51.27f,-12,-16.8f,38);
        Shot("Stacks",-.34f,51.48f,25,-3,48);
        Shot("Road",.36f,51.51f,1.2f,9,59);
        Shot("Ridge",-.36f,51.51f,-6,-10.8f,63);
        Shot("Light",.35f,46.7f,-4,-9.55f,60);
        Shot("Chimney",-.5f,51.35f,4,-12,66);
        Shot("Front",-.71f,-.37f,2,-3,58);
        Shot("Gate",-1.2f,15.32f,52,-7,59);
    }
    void WinterJourney(float t,float k,ref float x,ref float z,ref float look,ref float tilt){
        float Ease(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        float bike=Ease(.52f,2.82f)-Ease(3.05f,5.65f);
        float walls=Ease(5.59f,7.12f)-Ease(7.3f,9.6f);
        float pipe=Ease(8.41f,10.2f)-Ease(10.73f,12.86f);
        float yard=Ease(14.7f,17.58f)-Ease(17.8f,20.99f);
        x+=-.26f*bike+.49f*walls-.642f*pipe-.41f*Ease(14,20);
        look+=57*bike-17*walls+24*pipe+7*yard-6*Ease(17.8f,21.96f);
        tilt+=13*bike-6*walls+7*pipe-4*Ease(11.66f,14.92f)+14*yard-7*Ease(18.64f,21.76f);
        z+=3.986f*Mathf.SmoothStep(0,1,k);
        eye.fieldOfView=56-4*bike+6.7f*Ease(14.6f,19.35f);
    }
}
