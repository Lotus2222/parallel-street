#ifndef BHARATA_SUNRISE
#define BHARATA_SUNRISE
float3 _PallavaSun;
float3 bharataSky(float3 v){
    float height=max(.001,v.y);
    float horizon=smoothstep(-.08,.32,v.y);
    float3 sky=lerp(float3(1.,.833,.652),float3(.519,.783,.847),horizon);
    sky=lerp(sky,float3(.192,.527,.759),smoothstep(.21,1.04,height));
    float2 uv=v.xz/(height+.082)*float2(1.74,2.97);
    float veil=cloud(uv*.779+float2(_Time.y*.005,2.54));
    float stratus=cloud(uv*float2(.751,4.671)+.3*veil);
    float w=smoothstep(.548,.809,veil+.195*(stratus-.412))*smoothstep(-.036,.175,height);
    float beam=saturate(dot(v,_PallavaSun));
    sky=lerp(sky,float3(1.,.947,.847),w*.81);
    sky+=float3(.419,.288,.115)*pow(beam,7.);
    sky+=float3(.51,.42,.33)*pow(beam,118.);
    sky+=float3(.551,.489,.43)*smoothstep(.99936,.99961,beam);
    return saturate(sky);
}
#endif
