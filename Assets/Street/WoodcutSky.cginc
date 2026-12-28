#ifndef STAGE_MOON
#define STAGE_MOON
// The backdrop is painted on viewing directions. The rim and dry brush
// strokes stay with the moon when the player turns or looks up.
float3 woodcutSky(float3 v){
    float3 lunar=normalize(float3(-.018,.359,1.));
    float3 across=normalize(cross(float3(0,1,0),lunar));
    float3 up=cross(lunar,across);
    float2 p=float2(dot(v,across),dot(v,up));
    float r=length(lunar-v),a=atan2(p.y,p.x);
    // Project the whole upper hemisphere onto one sheet so looking up or
    // turning back towards the stairs crosses no seam at the pole or rear.
    float2 dome=v.xz*rsqrt(max(.25,1.+v.y));
    float2 plane=float2(.196*dome.x,1.46-1.4*dome.y);
    float grain=(n(plane*float2(947,403))-.5)*.051;
    float dry=n(plane*float2(97,33))-.5;
    float brush=n(plane*float2(28,112)+dry*.36)-.5;
    float skyline=v.y+dry*.057+.12*v.x;
    float3 c=lerp(float3(.726,.647,.531),float3(.228,.249,.352),smoothstep(-.15,.57,skyline));
    c=lerp(c,float3(.097,.104,.179),smoothstep(.48,1.08,v.y));
    float aperture=abs(frac((a+.056*sin(a*4.)+.061*r)*2.22817)-.5);
    float cut=smoothstep(.41,.47,aperture);
    c+=float3(.224,.181,.107)*cut*(1.-smoothstep(.1,.56,r));
    float edge=r+.0028*brush+.0041*dry;
    float band=frac(edge*(26.+1.47*sin(3.*a))+.15*brush+.055*sin(8.*a));
    c+=float3(.43,.307,.094)*exp(-4.25*r)*(.85+.43*smoothstep(.66,.91,band));
    float2 sheet=float2(plane.x*12.,v.y*5.-v.x*1.47+abs(v.z)*.65);
    float fold=abs(frac(sheet.x)-.5);
    float streak=frac(sheet.y+.93*fold-.27*abs(frac(sheet.x*.5)-.5)+.029*dry);
    float ink=smoothstep(.68,.7,streak)*smoothstep(.19,.43,fold+.13*dry);
    c=lerp(c,c*float3(.56,.61,.73),ink*smoothstep(.1,.22,r));
    float2 star=plane*float2(106.,27.);
    float2 s=abs(frac(star)-.5);
    float t=s.x+s.y*.539;
    c+=.46*(1.-smoothstep(.013,.043,t))*step(.92,h(floor(star)))*smoothstep(.23,.51,v.y);
    c+=float3(1.,.96,.89)*(grain+.078*dry+.065*brush);
    float disk=1.-smoothstep(.066,.068,edge+.002*sin(7.*a));
    return lerp(c,float3(1.,.892,.612)+.06*dry+.035*brush,disk);
}
#endif
