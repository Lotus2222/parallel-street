using UnityEngine;

// metres, along the existing downhill street. A narrow factory spur.
public static class MarshTrack {
    public const float Gauge=.658f, Pitch=.744f;
    public static float Axis(float z)=>-.378f-.343f*Mathf.Sin(.127f*z-.56f)-.19f*Mathf.Exp(-.044f*(z-39)*(z-39));
    public static bool HasTie(int j){
        float z=j*Pitch;
        return j>=-18&&j<64&&Mathf.Abs(z-5)>=.48f&&Mathf.Abs(z-19)>=.49f&&Mathf.Abs(z-39)>=.53f&&j!=2&&j!=45&&j!=59;
    }
    public static bool Sleepers(float z){
        int j=Mathf.RoundToInt(z/Pitch);
        return Mathf.Abs(z-j*Pitch)<.124f&&HasTie(j);
    }
    public static bool Rail(float x,float z){
        float offset=x-Axis(z);
        return z>=-14&&z<47.5f&&!(z>=44&&z<44.5f&&offset>0)&&Mathf.Abs(Mathf.Abs(offset)-Gauge)<.051f;
    }
    // The same depressions supply the wet footfall and the shader's shoreline.
    public static readonly Vector4[] Pools={
        new Vector4(.674f,1.97f,.91f,1.81f), new Vector4(-1.41f,3.47f,.501f,2.58f),
        new Vector4(.042f,9.98f,1.472f,3.283f), new Vector4(-.883f,15.1f,.934f,1.644f),
        new Vector4(1.374f,22.31f,.428f,3.576f), new Vector4(-.426f,27.22f,1.76f,3.121f),
        new Vector4(.81f,35.08f,.94f,2.627f), new Vector4(-.5f,42.81f,1.241f,2.135f),
        new Vector4(-.45f,-6.2f,1.41f,2.34f)
    };
    public static bool Wet(float x,float z){
        foreach(var p in Pools){
            float u=(x-p.x)/p.z,v=(z-p.y)/p.w;
            if(u*u+v*v<.92f)return true;
        }
        return false;
    }
}
