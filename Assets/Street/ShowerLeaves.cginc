#ifndef SUNSHOWER_BOTANY
#define SUNSHOWER_BOTANY
sampler2D _ShowerLeaves;
struct SSVertex {float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 kind:TEXCOORD0;};
float2 ssLeafCoord(float2 tag){
    int index=(int)floor(tag.x+.37)-506;
    return (float2(index&1,index>>1)+saturate(float2((tag.x-506.-index)*4,tag.y))*.988+.006)*.5;
}
// Fold a single sepal profile across the two diagonals of a floret. The
// same cut is used by the light and colour passes, down to the centre bud.
float2 ssPetal(float2 tag){
    float2 q=abs(float2(frac(tag.x)*8.-1.,tag.y*2.-1.));
    return float2(max(q.x,q.y),min(q.x,q.y));
}
float2 ssBlade(float2 tag){return float2(abs(frac(tag.x)*8.-1.),tag.y-2.);}
float ssLeaf(float2 tag){
    float tint=1.;
    [branch]if(tag.x>=505.75&&tag.x<509.65){
        float4 t=tex2D(_ShowerLeaves,ssLeafCoord(tag));
        tint=.497+t.r*.956;
        clip(t.a-.378);
    }else if(tag.x>=510.98&&tag.x<511.4){
        float2 s=ssPetal(tag);
        float2 d=float2((s.x-.537)*2.21,s.y*(2.68-.619*s.x));
        float w=1.-dot(d,d);
        clip(max(.162-s.x,w));
        tint=.62+.416*s.x+.089*cos(s.y*16.);
    }else if(tag.x>=509.99&&tag.x<510.45&&tag.y>=1.98){
        float2 q=ssBlade(tag);
        float shape=pow(saturate(sin(3.14159*pow(abs(q.y),.841))),.716);
        clip(shape-q.x-.048*frac(q.y*18.+q.x*.67));
        float vein=abs(frac(q.y*7.-q.x*1.29-q.x*q.x*.387)-.5);
        tint=.796+.29*q.y+.147*smoothstep(.08,.36,vein)+.238*(1.-smoothstep(.008,.057,q.x));
    }
    return tint;
}
void ssWind(inout SSVertex v){
    if(v.kind.x>=506&&v.kind.x<510){
        float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
        float g=sin(_Time.y*1.36+dot(p,float3(.5,.34,.263)))+.36*sin(_Time.y*3.06+p.y*.81+p.x*1.76);
        float w=v.kind.y*g*(v.kind.x<507?.108:.061);
        v.vertex.xyz+=float3(w,-abs(w)*.28,w*.31);
    }else if(v.kind.x>=525.&&v.kind.x<525.4){
        float w=v.kind.y*v.kind.y;
        v.vertex.z+=w*(.029*sin(v.vertex.x*5.4+_Time.y*1.92)+.013*sin(v.vertex.x*14.-_Time.y*3.1));
        v.vertex.x+=w*.017*sin(v.vertex.x*3.+_Time.y*1.7);
    }else if(abs(v.kind.x-530.)<.1){
        float t=_Time.y;
        v.vertex.x+=v.kind.y*(.048*sin(3.*t)+.014*sin(7.*t));
        v.vertex.z+=v.kind.y*.056*sin(2.6*t);
    }
}
#endif
