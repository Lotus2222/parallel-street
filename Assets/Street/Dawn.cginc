#ifndef MATIN_PAINT
#define MATIN_PAINT
sampler2D _DawnPaint;
static const float2 harbourAxis=float2(-.35837,.93358);
static const float2 crossQuay=float2(.93358,.35837);
static const float3 dawnLight=float3(-.3568,.0936,.9295);
float4 daub(float2 uv){return tex2D(_DawnPaint,uv)-.5;}
float3 seaMist(float3 v){
    float towards=saturate(dot(v.xz,harbourAxis));
    float warm=towards*towards*towards;
    float3 under=lerp(float3(.486,.604,.673),float3(.602,.676,.709),warm);
    float3 over=lerp(float3(.615,.66,.728),float3(.772,.693,.683),warm);
    return lerp(under,over,smoothstep(-.08,.13,v.y));
}
float3 throughMist(float3 rgb,float3 p,float3 v,float d){
    // Integrate the exponential density along the ray. The highest masts
    // emerge through the denser strip of vapour just above the basin.
    float y0=max(0.,_WorldSpaceCameraPos.y+5.46);
    float y1=max(0.,p.y+5.46);
    float delta=(y1-y0)*.12;
    float layer=exp(-.12*y0)*(abs(delta)<.007?1.-delta*.5:(1.-exp(-delta))/(abs(delta)<.007?.007:delta));
    float falloff=max(0.,d-5.)*(.017+.017*layer);
    float2 uv=float2(dot(v.xz,crossQuay),v.y)*float2(.67,1.43);
    float4 f=daub(uv);
    float4 islands=daub(uv*3.42+.57);
    float3 haze=seaMist(v)+f.r*float3(.081,.065,.047)+f.b*float3(.058,-.006,-.043)
      +islands.r*float3(.052,.051,.049)+islands.b*float3(.033,.007,-.023);
    return lerp(haze,rgb,exp(-falloff*(1.+f.r*.22+islands.g*.15)));
}
float3 sunriseSky(float3 v,float reflection){
    float toward=saturate(dot(v,dawnLight));
    float2 uv=float2(atan2(v.x,v.z)*.159155,v.y);
    float2 broad=float2(uv.x*2.,uv.y*.68+sin(uv.x*6.283185)*.052);
    float4 cloud=daub(broad);
    float4 body=daub(float2(uv.x*6.,uv.y*1.83+.19*sin(uv.x*6.283185)));
    float4 fine=daub(float2(uv.x*17.,uv.y*4.36+.37*sin(uv.x*6.283185)));
    float fade=1.-smoothstep(.73,.98,v.y);
    float y=v.y+fade*(cloud.r*.078+.019*body.r);
    float band=exp(-abs(y-.146)*4.35);
    float3 fog=seaMist(v);
    float3 air=lerp(float3(.673,.72,.729),float3(.467,.615,.705),smoothstep(.1,.78,y));
    float3 c=lerp(fog,air,smoothstep(.015,.37,y));
    c=lerp(c,float3(.937,.746,.632),band*(.118+.417*pow(toward,7.)));
    c+=fade*(.36+.64*smoothstep(-.018,.198,v.y))*
        (float3(.125,.108,.083)*cloud.r+float3(.076,-.002,-.074)*cloud.b+
         float3(.092,.067,.046)*body.r+float3(.061,.014,-.057)*body.b+
         .067*body.g+.057*fine.r+.064*fine.a);
    // Pigment at the same value as its surround. No additive halo.
    float dist=length(v-dawnLight);
    float az=dist+.0014*body.g+.0019*fine.r;
    float edge=max(.00125,fwidth(dist)*.65);
    float sun=1.-smoothstep(.0235-edge,.0235+edge,az);
    float3 vermilion=float3(.942,.434,.227)+float3(.02,.072,.059)*fine.r+.036*fine.a;
    // The basin has its own streaks. Do not duplicate the disc in its mirror.
    return lerp(c,vermilion,reflection>11.5?0.:sun);
}
#endif
