// Fold the pool into angular sectors so each impact ring starts at the real
// terminus of its jet. Distances are in fountain units, with no screen-space drift.
float impactDistance(float r,float angle,float radius,float period,float offset){
 float a=frac(angle*5./period-offset+.5)-.5;
 return length(float2(r-radius,a*1.256637*radius*period));
}
float3 basinLight(float3 p,float2 screen,float fresnel,float3 stoneColour,float low){
 float2 rel=(p.xz-float2(0,73.9))/1.264;
 float r=length(rel),theta=atan2(rel.y,rel.x)/6.2831853;
 float time=_Time.y;
 float2 q=p.xz*float2(3.916,4.04);
 float a=n(q+float2(time*.719,time*.408));
 float b=n(q.yx*.731+float2(-time*.57,time*.369));
 float c=n(q*2.1+time*.48);
 float2 ripple=float2(a-.5,b-.5);
 float distanceToHit;
 if(p.z<50.){
  distanceToHit=length(float2(abs(p.z-3.86)-1.071,p.x+2.668));
 }else if(p.y< -6.){
  distanceToHit=min(impactDistance(r,theta,4.821,1.,0.),min(
            impactDistance(r,theta,3.53,1.,.25),impactDistance(r,theta,3.18,1.,.75)));
 }else if(p.y< -3.){
  distanceToHit=impactDistance(r,theta,1.833,.5,0.);
 }else distanceToHit=r*.68;
 float ringDistance=distanceToHit+.033*(a-b);
 float rings=sin(38.*ringDistance-9.73*time)*(1.-smoothstep(.14,.97,distanceToHit));
 float bubbles=(1.-smoothstep(.02,.323,ringDistance))*(.47+.31*a+.33*c);
 float caustic=pow(saturate(1.-abs(.96-a-b)*5.),3.);
 float2 offset=ripple*float2(.017,.044)+float2(.003,.011)*rings;
 float2 st=clamp(screen+offset,.002,.998);
 float3 body=stoneColour*(.747+.212*b+.11*low)+float3(.099,.094,.044)*caustic;
 float3 sky=float3(.732,.78,.794);
 if(abs(p.y-_CourtLevel)<.018&&p.z>60.&&_BelowStreet<.5)
    sky=tex2Dlod(_WaterImage,float4(st,0,.43+abs(ripple.y)*1.7)).rgb;
 float3 col=lerp(body,sky,.305+.372*fresnel);
 if(p.z>60.&&p.y< -6.){
   // Contact at the pedestal and in the shadow of the overhanging coping.
   col*=.679+.321*smoothstep(1.42,2.903,r);
   col*=1.-.292*smoothstep(4.964,5.238,r);
   col+=float3(.049,.044,.035)*smoothstep(5.141,5.23,r);
  }
 col+=float3(.59,.53,.42)*smoothstep(.74,.894,a*.42+b*.36+c*.22+.102*rings);
 col+=.063*rings+.038*(b-a);
 return lerp(col,float3(.878,.91,.873),saturate(bubbles));
}
