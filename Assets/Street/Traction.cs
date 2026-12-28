using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Coordinates in metres. Stations, cars, wires and tunnel mouths share this frame.
public static class Ferrovia {
    public const float Run=143;
    public static float Angle(int line)=>-Atan(line==0?.44f:line==1?-.3f:-.094f)*Rad2Deg;
    public static V Origin(int line)=>line==0?new V(0,-5.3f,74):line==1?new V(0,6.3f,91):new V(0,-13.3f,60);
    public static V Along(int line)=>Quaternion.Euler(0,Angle(line),0)*V.right;
    public static int Cars(int line)=>line==0?5:line==1?6:4;
    public static float Period(int line)=>line==0?11.5f:line==1?15.7f:19.4f;
    public static float Mouth(int line,int side)=>line==0?(side<0?33:39):line==1?(side<0?27:69):46;
    // A full train vanishes inside a covered cutting before the next cycle.
    public static float Abscissa(int line,float t){
        float half=Max(Mouth(line,-1),Mouth(line,1))+Cars(line)*5.6f+12;
        float clock=Repeat((t-(line==0?7.92f:line==1?7.67f:5.31f))/Period(line)+.5f,1)-.5f;
        return (line==1?-1:1)*2*half*clock;
    }
}

public sealed class Traction : MonoBehaviour {
    public enum Machine { Train, Lift, Post, Propeller }
    public Machine kind;
    public int index,stops;
    public Vector3 anchor;
    public float rise;
    public void Pose(float t){
        if(kind==Machine.Train){
            transform.localPosition=anchor+Ferrovia.Along(index)*Ferrovia.Abscissa(index,t);
            if(index==0)Shader.SetGlobalVector("_Convogli303",new Vector4(
                Ferrovia.Abscissa(0,t),Ferrovia.Abscissa(1,t),Ferrovia.Abscissa(2,t),0));
        }else if(kind==Machine.Lift){
            // Pause on each landing. Departure and braking are smooth, with a constant-speed cruise.
            float phase=Repeat(t+(index*3.7f),stops*5.6f)/2.8f;
            float n=Floor(phase),u=Clamp01((phase-n-.27f)/.73f);
            const float a=.2f;
            float f=(u<a?u*u/(2*a):u<1-a?u-.5f*a:1-a-(1-u)*(1-u)/(2*a))/(1-a);
            transform.localPosition=anchor+Vector3.up*(PingPong(n+f,stops)*rise);
        }else if(kind==Machine.Post){
            float q=(t-7.65f)*(2*PI/64);
            float s=Sin(q),c=Cos(q);
            transform.localPosition=anchor+new V(165*s,41*(1-c)+19*s*s,-141*c);
            V velocity=new V(165*c,41*s+38*s*c,141*s);
            // Local X is the nose, Z runs between the wingtips.
            transform.localRotation=Quaternion.LookRotation(V.Cross(velocity.normalized,V.up),V.up)
                *Quaternion.Euler(8+5*Sin(2*q),0,Asin(velocity.normalized.y)*Rad2Deg);
        }else transform.localRotation=Quaternion.Euler(t*1257f,0,0);
    }
    void OnEnable(){
        if(Application.isPlaying&&kind==Machine.Train&&index==0&&!GetComponent<DinamoWeather>())
            gameObject.AddComponent<DinamoWeather>();
        Pose(Time.timeSinceLevelLoad);
    }
    void Update(){Pose(Time.timeSinceLevelLoad);}
}
