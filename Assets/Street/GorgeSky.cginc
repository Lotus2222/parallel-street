// High, luminous overcast, with a little moving vapour lower in the valley.
float3 gorgeSky(float3 v){
    float2 q=v.xz/(max(v.y,.0)+.21);
    float f=cloud(q*1.21+float2(12.1,_Time.y*.0016));
    float g=cloud(q*3.53+float2(-_Time.y*.0023,2.51));
    float tone=smoothstep(.285,.756,f*.68+g*.35)*smoothstep(.719,1.,v.y);
    return lerp(float3(.865,.893,.885),float3(.701,.774,.811),tone);
}
