#ifndef ARLES_LIGHT_INCLUDED
#define ARLES_LIGHT_INCLUDED
sampler2D _ArlesLight;
float3 lanternDrift(float2 source){
    float t=_Time.y, a=dot(source,float2(.61,.83));
    float x=.74*sin(1.16*t+a)+.26*sin(.57*t-a);
    float z=.63*cos(.97*t-a)+.37*sin(1.43*t+a);
    return float3(x,z,.65*sin(1.37*t+a)+.35*x);
}
float2 arlesRotate(float2 v,float a){
    float s,c;sincos(a,s,c);
    return float2(c*v.x-s*v.y,s*v.x+c*v.y);
}
// Every source has a local, continuous orbit, like the two speeds in the
// sky. Rotate the brush and its sampling footprint together. The centre
// and the stone beneath it stay put, even when seen at a grazing angle.
float3 lightOrbit(float2 d,float seed,float speed){
    float t=_Time.y*speed;
    float r=length(d);
    float outer=seed+t,inner=2.36*seed+1.56*t;
    float2 a=.5+.482*arlesRotate(d,outer);
    float2 b=.5+.448*arlesRotate(d,inner);
    float4 u=tex2Dgrad(_ArlesLight,a,ddx(a),ddy(a));
    float4 v=tex2Dgrad(_ArlesLight,b,ddx(b),ddy(b));
    float4 q=lerp(u,v,.19+.56*(1.-smoothstep(.18,.73,r)));
    float curl=cos(2.*(seed+t)+r*17.+q.g*1.34);
    float deposit=q.r+.42*(q.b-.49)+.36*(q.a-.42)+.05*curl;
    return float3(smoothstep(.235,.79,deposit),q.g,q.b-.49);
}
#endif