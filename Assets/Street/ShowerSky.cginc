#include "ShowerCommon.cginc"
float3 showerSky(float3 ray){
    float up=max(0,ray.y);
    float2 sheet=ray.xz/(.194+up)+float2(.0027,.0012)*_Time.y;
    float a=ssCloud(sheet*1.28+13.4),b=ssCloud(sheet*2.6+35.3);
    float bank=smoothstep(-.47,.18,ray.x+.63*(a-.5));
    float h=smoothstep(.014,.582,up);
    float3 blue=lerp(float3(.936,.93,.874),float3(.332,.539,.713),sqrt(h));
    float billow=smoothstep(.451,.633,a+.176*b-.067+.191*bank);
    float rim=smoothstep(.298,.714,b);
    float3 white=lerp(float3(.76,.816,.865),float3(1.05,1.01,.903),smoothstep(.383,.639,a+.14*rim));
    float3 storm=lerp(float3(.254,.344,.478),float3(.718,.791,.853),saturate(.36*rim+1.96*(a-.26)));
    float3 c=lerp(blue,lerp(white,storm,bank),billow);
    c=lerp(c,float3(.542,.645,.709),.51*bank);
    float s=saturate(dot(ray,_ShowerSun));
    c+=float3(1.,.844,.603)*(.224*pow(s,6.)+.359*pow(s,83.)+1.86*pow(s,1610.));
    c=lerp(float3(.927,.918,.822),c,smoothstep(-.071,.174,ray.y));
    return ssBow(c,ray,500.);
}
