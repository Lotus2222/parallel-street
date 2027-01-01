using UnityEngine;

public partial class Walk
{
    void TrioProof(string path){
        for(int w=10;w<=12;w++){
            Switch(w);
            void Photo(string label,float x,float z,float yaw,float pitch,float lens=56,int width=1600){
                Place(new Vector3(x,-.072f*z+.025f,z),yaw,pitch);
                eye.fieldOfView=lens;Snap(path,label+w,width);
            }
            Photo("Front",-.61f,-1.14f,2,-4,62,1920);
            Photo("Left",.72f,.69f,-47,-6,58,1920);
            Photo("Detail",.38f,2.97f,-72,w==12?-13:1,51,1920);
            Photo("Doorway",-.631f,1.02f,44,-1,54,1920);
            Photo("Middle",-.21f,12.17f,3,-4);
            Photo("Balcony",-.75f,13.2f,43,-12);
            Photo("Patio",1.18f,23.05f,-41,-7);
            Photo("Approach",-.44f,31.39f,0,-4,55,1920);
            Photo("End",.21f,42.72f,-1,-4,59,1920);
            Photo("Edge",-.44f,51.48f,0,w==11?-9:-2,w==11?67:62,1920);
            Photo("Vista",.066f,51.49f,0,w==11?-7.4f:w==10?-3.12f:1.01f,w==11?72:w==10?65:55,1920);
            Photo("Garden",.1f,51.45f,-1,10.6f,58,1920);
            Photo("Square",.17f,51.49f,0,3,52,1920);
            Photo("Crown",.22f,51.29f,0,w==11?-13:-6,42,1920);
            Photo("Down",.18f,51.49f,0,32,61,1920);
            Photo("West",-2.61f,51.45f,-55,18);
            Photo("East",2.621f,51.45f,51,17);
            Photo("Reverse",.11f,50.8f,180,-4);
            Photo("Rear",-.26f,-6.19f,176,-5);
        }
    }
    void TrioJourney(float t,float k,ref float x,ref float z,ref float look,ref float tilt){
        float Ease(float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        float first=Ease(.27f,1.89f)-Ease(2.16f,4.49f);
        float home=Ease(4.57f,6.76f)-Ease(7.03f,9.44f);
        float walk=Ease(9.06f,11.06f)-Ease(11.34f,14.316f);
        float overlook=Ease(14.57f,17.441f)-Ease(17.72f,21.44f);
        float end=Ease(17.75f,21.67f);
        x+=.782f*first-.591f*home+.616f*walk-.31f*end;
        z+=3.982f*Mathf.SmoothStep(0,1,k);
        look+=(World==12?-39:-44)*first+29*home-21*walk+(World==12?-8:3)*overlook-2.22f*end;
        tilt+=(World==10?2:World==11?-13:-5)*first-4*home-2*walk+10*overlook+(World==11?-9:World==10?-1:2)*end;
        eye.fieldOfView=56+5*first+(World==11?14.2f:World==12?3.4f:8.4f)*Ease(15.25f,21.54f);
    }
}
