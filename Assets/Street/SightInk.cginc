// Shared analytical profiles for the settings swatches, street preview
// and the live camera overlay. The reticle is centred between physical
// pixels and has no texture filtering or subpixel movement with the weapon.
#ifndef PARALLEL_SIGHT_INCLUDED
#define PARALLEL_SIGHT_INCLUDED
float guideSegment(float2 p,float2 a,float2 b){
 float2 v=b-a;
 return length(p-a-v*saturate(dot(p-a,v)/dot(v,v)));
}
float guideShape(float2 p,float style,float spread){
 float2 d=abs(p);
 float radius=length(p);
 if(style<.5){
  float gap=3.54+spread;
  float h=guideSegment(d,float2(gap,0),float2(gap+5.86,0));
  float v=guideSegment(d,float2(0,gap),float2(0,gap+4.76));
  return min(h,v)-.72;
 }
 if(style<1.5)return radius-1.86;
 if(style<2.5)return min(abs(radius-6.08-spread*.55)-.68,radius-1.25);
 if(style<3.5){
  float gap=4.05+spread;
  float h=guideSegment(d,float2(gap,0),float2(gap+5.76,0));
  float v=guideSegment(p,float2(0,-gap),float2(0,-gap-5.14));
  return min(min(h,v)-.85,radius-1.19);
 }
 if(style<4.5){
  return guideSegment(float2(d.x,p.y),float2(0,-.35),float2(7.14,-6.54))-.97;
 }
 return min(abs(radius-7.08),guideSegment(p,float2(-4.8,-4.8),float2(4.8,4.8)))-.77;
}
float4 guideInk(float2 p,float style,float spread,float4 colour,float shadow){
 float sd=guideShape(p,style,spread);
 float aa=max(.26,.54*abs(ddx(p.x)));
 float ink=1-smoothstep(-aa,aa,sd);
 float shade=(1-smoothstep(-.22,1.17+aa,sd))*shadow*.59;
 float alpha=ink+shade*(1-ink);
 float3 paint=lerp(float3(.014,.022,.028),colour.rgb,ink/max(.001,alpha));
 return float4(paint,alpha*colour.a);
}
#endif
