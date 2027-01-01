using UnityEngine;
using static UnityEngine.Mathf;

// Derived motion curves, adapted to the anchor's proportions, in metres.
// CMU Graphics Lab Motion Capture Database (NSF EIA-0196217).
// 09_01 running, 16_08 deceleration, 02_06 lifting. BVH conversion by
// Bruce Hahne, https://github.com/una-dinosauria/cmu-mocap/tree/master/data
// Each key is ankle travel, clearance, wrist travel and wrist height.
// Sample the gait by distance. Head, spine and claws are independently driven.
public static class BellowsGait {
    static readonly Vector4[] loop={
        new Vector4(0.1336f,0.0967f,0.1141f,-0.5598f),
        new Vector4(0.0375f,0.0971f,0.2442f,-0.5426f),
        new Vector4(-0.0639f,0.0976f,0.3722f,-0.5203f),
        new Vector4(-0.1311f,0.1003f,0.4332f,-0.5016f),
        new Vector4(-0.2380f,0.1138f,0.4951f,-0.4736f),
        new Vector4(-0.3388f,0.1391f,0.5226f,-0.4472f),
        new Vector4(-0.4270f,0.1678f,0.5289f,-0.4289f),
        new Vector4(-0.4766f,0.1873f,0.5297f,-0.4195f),
        new Vector4(-0.5416f,0.2162f,0.5177f,-0.4140f),
        new Vector4(-0.6022f,0.2551f,0.4985f,-0.4129f),
        new Vector4(-0.6578f,0.3004f,0.4797f,-0.4197f),
        new Vector4(-0.6876f,0.3341f,0.4592f,-0.4279f),
        new Vector4(-0.7168f,0.3869f,0.4247f,-0.4483f),
        new Vector4(-0.7129f,0.4343f,0.3840f,-0.4765f),
        new Vector4(-0.6814f,0.4770f,0.3472f,-0.5093f),
        new Vector4(-0.6450f,0.5037f,0.3213f,-0.5318f),
        new Vector4(-0.5776f,0.5298f,0.2221f,-0.5809f),
        new Vector4(-0.4821f,0.5368f,0.1437f,-0.6043f),
        new Vector4(-0.3892f,0.5259f,0.0615f,-0.6165f),
        new Vector4(-0.3304f,0.5085f,0.0132f,-0.6205f),
        new Vector4(-0.2522f,0.4711f,-0.0422f,-0.6173f),
        new Vector4(-0.1795f,0.4234f,-0.0849f,-0.6081f),
        new Vector4(-0.0991f,0.3671f,-0.1200f,-0.5989f),
        new Vector4(-0.0429f,0.3290f,-0.1450f,-0.5907f),
        new Vector4(0.0581f,0.2715f,-0.1774f,-0.5814f),
        new Vector4(0.1577f,0.2228f,-0.1987f,-0.5708f),
        new Vector4(0.2612f,0.1860f,-0.2010f,-0.5631f),
        new Vector4(0.3173f,0.1684f,-0.1906f,-0.5607f),
        new Vector4(0.3594f,0.1484f,-0.1597f,-0.5641f),
        new Vector4(0.3511f,0.1312f,-0.1089f,-0.5687f),
        new Vector4(0.3005f,0.1075f,-0.0389f,-0.5697f),
        new Vector4(0.2373f,0.1007f,0.0276f,-0.5658f)
    };
    static readonly float[] height={-0.0217f,-0.0378f,-0.0466f,-0.0480f,-0.0423f,-0.0306f,-0.0158f,-0.0058f,0.0079f,0.0207f,0.0288f,0.0300f,0.0254f,0.0184f,0.0038f,-0.0056f,-0.0217f,-0.0378f,-0.0466f,-0.0480f,-0.0423f,-0.0306f,-0.0158f,-0.0058f,0.0079f,0.0207f,0.0288f,0.0300f,0.0254f,0.0184f,0.0038f,-0.0056f};
    static readonly Vector4[][] plant={
        new[]{new Vector4(-0.0992f,0.2559f,0.6361f,-0.4097f),
        new Vector4(0.0144f,0.2127f,0.6209f,-0.4629f),
        new Vector4(0.1871f,0.1523f,0.5268f,-0.5451f),
        new Vector4(0.3419f,0.1180f,0.4263f,-0.5805f),
        new Vector4(0.4759f,0.1007f,0.3337f,-0.5936f),
        new Vector4(0.5666f,0.0979f,0.2524f,-0.5948f),
        new Vector4(0.5749f,0.0960f,0.1791f,-0.5903f),
        new Vector4(0.5402f,0.0960f,0.1423f,-0.5934f),
        new Vector4(0.4931f,0.0960f,0.1340f,-0.6056f),
        new Vector4(0.4286f,0.0960f,0.1804f,-0.6342f),
        new Vector4(0.3586f,0.0960f,0.2670f,-0.6722f),
        new Vector4(0.3084f,0.0960f,0.3130f,-0.6925f),
        new Vector4(0.2607f,0.0960f,0.3453f,-0.7024f),
        new Vector4(0.2201f,0.0960f,0.3762f,-0.7045f),
        new Vector4(0.1766f,0.1021f,0.3916f,-0.7092f),
        new Vector4(0.1408f,0.1078f,0.4157f,-0.7048f),
        new Vector4(0.1041f,0.1111f,0.4485f,-0.6912f),
        new Vector4(0.0718f,0.1133f,0.4849f,-0.6755f),
        new Vector4(0.0305f,0.1136f,0.5170f,-0.6536f),
        new Vector4(0.0030f,0.1149f,0.5326f,-0.6389f),
        new Vector4(-0.0221f,0.1158f,0.5408f,-0.6324f)},
        new[]{new Vector4(0.3013f,0.0960f,0.2489f,-0.4107f),
        new Vector4(0.2104f,0.0960f,0.3604f,-0.4171f),
        new Vector4(0.0889f,0.1015f,0.5270f,-0.4066f),
        new Vector4(0.0032f,0.1051f,0.5940f,-0.3665f),
        new Vector4(-0.1014f,0.1085f,0.6291f,-0.3248f),
        new Vector4(-0.1894f,0.1138f,0.6455f,-0.2951f),
        new Vector4(-0.2947f,0.1340f,0.6704f,-0.2723f),
        new Vector4(-0.3432f,0.1616f,0.6919f,-0.2700f),
        new Vector4(-0.3590f,0.1904f,0.6994f,-0.2867f),
        new Vector4(-0.3462f,0.2179f,0.7093f,-0.3383f),
        new Vector4(-0.2895f,0.2333f,0.7324f,-0.4386f),
        new Vector4(-0.2292f,0.2302f,0.7090f,-0.5215f),
        new Vector4(-0.1567f,0.2140f,0.6579f,-0.5953f),
        new Vector4(-0.0820f,0.1907f,0.5730f,-0.6585f),
        new Vector4(0.0314f,0.1546f,0.4504f,-0.7112f),
        new Vector4(0.1022f,0.1344f,0.3439f,-0.7408f),
        new Vector4(0.1513f,0.1232f,0.2395f,-0.7500f),
        new Vector4(0.1786f,0.1182f,0.1425f,-0.7500f),
        new Vector4(0.1727f,0.1148f,0.0425f,-0.7500f),
        new Vector4(0.1417f,0.1121f,-0.0136f,-0.7500f),
        new Vector4(0.1146f,0.1122f,-0.0448f,-0.7500f)}
    };
    static readonly float[] stand={0.1280f,0.0736f,0.0583f,0.0812f,0.1356f,0.2103f,0.3000f,0.3988f,0.4872f,0.5838f,0.6696f,0.7455f,0.8095f,0.8647f,0.9095f,0.9461f,0.9734f,0.9891f,0.9966f,0.9996f,0.9976f};
    static Vector4 Curve(Vector4 a,Vector4 b,Vector4 c,Vector4 d,float t){
        return b+.5f*t*(c-a+t*(2*a-5*b+4*c-d+t*(3*(b-c)+d-a)));
    }
    public static Vector4 Limbs(float phase,int leg,float brake){
        float f=Repeat(phase*16/PI+(leg==0?16:0),32);
        int k=FloorToInt(f);
        var running=Curve(loop[(k+31)%32],loop[k],loop[(k+1)%32],loop[(k+2)%32],f-k);
        float v=Clamp01(brake)*20;
        var keys=plant[leg];
        int j=Min(19,FloorToInt(v));
        var stop=Curve(keys[Max(0,j-1)],keys[j],keys[j+1],keys[Min(20,j+2)],v-j);
        return Vector4.Lerp(running,stop,SmoothStep(0,1,brake));
    }
    public static float Bob(float phase){
        float f=Repeat(phase*16/PI,32);int i=FloorToInt(f);
        return Lerp(height[i],height[(i+1)%32],f-i);
    }
    public static float Lift(float k){
        float f=Clamp01(k)*20;int i=Min(19,FloorToInt(f));
        return Lerp(stand[i],stand[i+1],f-i);
    }
}
