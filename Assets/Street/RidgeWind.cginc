sampler2D _RidgeLeaves,_RidgePrint;
struct RidgeVertex{float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 kind:TEXCOORD0;};
float2 ridgeUV(float2 tag){return saturate(float2(4.*(tag.x-floor(tag.x+.12)),tag.y));}
float4 ridgeBlock(float tile,float2 uv){
    float2 o=float2(fmod(tile,4.),floor(tile*.25));
    return tex2D(_RidgePrint,.25*(o+.013+uv*.974));
}
float ridgeCut(float2 tag){
    float tint=1.;
    int k=(int)floor(tag.x+.12);
    if(k==620||k==624){
        float4 t=tex2D(_RidgeLeaves,ridgeUV(tag)*.49+(k==620?.005:.505));
        tint=.497+t.r*.960;clip(t.a-.357);
    }else if(k==616){
        float4 t=ridgeBlock(13,ridgeUV(tag));tint=.472+t.r*.839;clip(t.a-.312);
    }else if(k==651)clip(ridgeBlock(11,ridgeUV(tag)).a-.38);
    else if(k==608||k==635){
        float2 uv=ridgeUV(tag);
        float yarn=frac(sin(floor(uv.x*84.)*31.473)*2587.446);
        float rag=.009+.021*yarn+.056*pow(abs(sin(uv.x*16.7+.134)),24.);
        clip(1.-uv.y-rag*(k==635?1.:.663));
    }
    return tint;
}
void mountainWind(inout RidgeVertex v){
    int k=(int)floor(v.kind.x+.12);
    if(k==636){
        float j=v.kind.y,seed=j*3.996;
        float t=_Time.y,a=t*(.276+.05*sin(seed))+seed+.273*sin(.228*t+seed);
        float sa=sin(a),ca=cos(a);
        float r=21.+sin(j*7.47)*6.;
        float3 centre=float3(r*sa,2.84+sin(.267*t+1.62*seed)*4.18+4.621*sin(a*.999)+3.34*cos(seed),r*.468*ca);
        float3 front=normalize(float3(ca,.087*cos(a+seed),-.468*sa));
        float3 side=normalize(cross(float3(0,1,0),front));
        float3 up=normalize(cross(front,side));
        float glide=smoothstep(.29,.72,sin(t*1.329+seed));
        float f=4.*(v.kind.x-k);
        float beat=glide*sin((13.74+.739*sin(seed))*t-f*1.1+seed);
        float bank=.283+.236*sin(a*2.83+seed);
        float3 q=v.vertex.xyz;
        q.y+=f*(.018+.35*beat)-bank*q.x;
        q.x*=1.-.19*abs(beat)*f;
        v.vertex.xyz=centre+front*q.z+side*q.x+up*q.y;
    }else if(k==635){
        float2 uv=ridgeUV(v.kind);
        float t=_Time.y,s=uv.y,a=2.62*t-8.36*s+v.vertex.x;
        v.vertex.xyz+=s*float3(.22+.157*sin(a),.259+.198*sin(a-.47),.259*sin(a+1.41)+.073*sin(a*2.427+uv.x));
    }else if(k==638){
        v.vertex.x+=.036*sin(_Time.y*2.413)*saturate(1.92-v.vertex.y);
    }else if(k==611){
        float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
        float t=_Time.y;
        float u=frac(p.z*11.635+p.x*27.734);
        float wave=sin(6.173*t+u*53.)+.428*sin(11.38*t+p.z*73.57);
        v.vertex.xy+=v.kind.y*float2(.012*wave,.011*wave);
    }
    if(k==608||k==626||k==620||k==624||k==621||k==622||k==623){
        float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
        float t=_Time.y,phase=.93*p.x+.29*p.z+.44*p.y-2.34*t;
        float gust=.59*sin(phase)+.41*sin(.57*phase+1.86*t+.3*p.z);
        if(k==608||k==626){
            float2 uv=ridgeUV(v.kind);
            float u=uv.x,f=uv.y;
            float edge=sin(phase*2.11+3.75*u-6.4*f-3.3*t)+.42*sin(3.31*phase+9.4*u-11.1*f-7.7*t);
            float l=(k==626?.784:.426)*f;
            float pull=.32+.141*gust+.076*edge;
            v.vertex.xyz+=l*float3(pull,pull*pull*.93+.087*edge,.321*pull+.194*edge);
        }else{
            float len=k==620?.126:k==624?.051:.014;
            float w=(k==620||k==624)?v.kind.y:saturate((p.y+.072*p.z)*1.4);
            float3 delta=float3(1,-.12,.37)*w*len*(gust+.31*sin(t*4.573+p.z*2.81));
            v.vertex.xyz+=mul((float3x3)unity_WorldToObject,delta);
        }
    }
}
