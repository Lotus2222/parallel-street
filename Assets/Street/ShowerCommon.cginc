#ifndef SUNSHOWER_COMMON
#define SUNSHOWER_COMMON
float3 _ShowerSun;
float ssHash(float2 p){
    float3 q=frac(p.xyx*.1031);
    q+=dot(q,q.yzx+33.33);
    return frac((q.x+q.y)*q.z);
}
float ssNoise(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);
    return lerp(lerp(ssHash(i),ssHash(i+float2(1,0)),f.x),lerp(ssHash(i+float2(0,1)),ssHash(i+1),f.x),f.y);
}
float ssCloud(float2 p){
    float sum=0.,k=.53;
    [unroll]for(int i=0;i<5;i++){
        sum+=ssNoise(p)*k;
        p=mul(float2x2(1.46,1.37,-1.37,1.46),p)+45.6;k*=.5;
    }
    return sum;
}
// Dispersion around the antisolar axis. Alexander's band lies between
// the primary bow's red edge and the reversed colours of the secondary.
float3 ssBow(float3 sky,float3 ray,float dist){
    float ang=degrees(acos(clamp(dot(ray,-_ShowerSun),-.99999,.99999)));
    float sunlit=smoothstep(31.,85.,dist)*smoothstep(-.071,.075,ray.y);
    float3 outer=(ang-float3(42.06,41.16,40.26))/float3(.736,.72,.753);
    float3 inner=(ang-float3(50.89,52.11,53.44))/float3(.88,.82,.953);
    float second=smoothstep(.36,.97,sin(.118*_Time.y+.63));
    sky*=1.+sunlit*(.036-.092*smoothstep(41.7,43.2,ang))*(1.-smoothstep(49.21,51.6,ang));
    float3 light=exp(-outer*outer)+.32*second*exp(-inner*inner);
    // Smooth spectral shoulders keep the two bows translucent against bright cloud.
    float band=saturate(1.34*max(light.x,max(light.y,light.z)));
    return lerp(sky,sky*.812+.443*light,.453*sunlit*band);
}
#ifdef SS_SHADOW_MAP
float4x4 _ShowerProject;
sampler2D _ShowerDepth;
float ssOpen(float3 p){
    float3 q=mul(_ShowerProject,float4(p,1)).xyz;
    float z=tex2Dlod(_ShowerDepth,float4(q.xy,0,0)).r;
    return smoothstep(-.001,.0015,z-q.z);
}
#endif
#endif
