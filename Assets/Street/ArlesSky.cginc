#ifndef ARLES_STARS
#define ARLES_STARS
sampler2D _ArlesNight, _ArlesStars, _ArlesTurn;
// Coordinates are azimuth and elevation, independent of the player's position.
// Turn in each eddy's own elliptical frame. The two halves of the motion map
// allow stars to stay planted while streams of pigment pass behind their rims.
float2 arlesSpin(float2 pos,float4 orbit,float t,out float cover){
    float2 d=pos-orbit.xy;
    d.x-=6.283185*round(d.x*.15915494);
    float size=max(.0001,abs(orbit.z));
    d.y/=max(.1,orbit.w);
    float r=length(d)/size;
    cover=1.-smoothstep(.54,.956,r);
    float a=sign(orbit.z)*t;
    float s,c;
    sincos(a,s,c);
    float2 change=float2(c*d.x-s*d.y,s*d.x+c*d.y)-d;
    return change*float2(.15915494,.63661977*orbit.w);
}
float3 arlesSky(float3 ray){
    float2 pos=float2(atan2(ray.x,ray.z),asin(clamp(ray.y,-.999999,.999999)));
    float2 uv=float2(.5+pos.x*.159154943,max(.001,pos.y*.63661977));
    float2 dx=ddx(uv),dy=ddy(uv);
    dx.x-=round(dx.x);dy.x-=round(dy.x);
    float2 coord=float2(uv.x,min(.499,uv.y*.5));
    float4 air=tex2Dlod(_ArlesTurn,float4(coord,0,0));
    float4 lamp=tex2Dlod(_ArlesTurn,float4(coord+float2(0,.5),0,0));
    float t=_Time.y;
    float speed=lerp(.247,.118,smoothstep(.14,.39,abs(air.z)));
    float mixAir,mixCore,mixStar;
    float2 wind=arlesSpin(pos,air,t*speed,mixAir);
    float2 inner=arlesSpin(pos,air,t*(speed+.084),mixCore);
    float2 halo=arlesSpin(pos,lamp,t*.165,mixStar);
    float2 axis=float2(1.,.249*cos(3.*pos.x+.6)+.312*cos(6.*pos.x-1.15)-.26*sin(10.*pos.x+.14));
    float2 stream=axis*float2(.0064,.0256)*smoothstep(0.,.15,pos.y);
    // The outer ribbons advect continuously. Cross-fade two phases, with zero
    // weight and zero slope at each wrap. The vortex eyes never reset.
    float phase=t*.21+.07*sin(3.*pos.x+pos.y*7.);
    float f=frac(phase),g=frac(phase+.5);
    float3 base=lerp(tex2Dgrad(_ArlesNight,uv+stream*(f-.5),dx,dy).rgb,
                     tex2Dgrad(_ArlesNight,uv+stream*(g-.5),dx,dy).rgb,.5+.5*cos(6.283185*f));
    float3 spiral=tex2Dgrad(_ArlesNight,uv+wind,dx,dy).rgb;
    float3 core=tex2Dgrad(_ArlesNight,uv+inner,dx,dy).rgb;
    float3 sky=lerp(base,lerp(spiral,core,.185),mixAir);
    float4 stars=tex2Dgrad(_ArlesStars,uv,dx,dy);
    float4 rings=tex2Dgrad(_ArlesStars,uv+halo,dx,dy);
    stars=lerp(stars,rings,.86*mixStar);
    sky=sky*(1.-stars.a)+stars.rgb;
    return lerp(sky,float3(.052,.087,.193),smoothstep(1.16,1.56,pos.y));
}
#endif