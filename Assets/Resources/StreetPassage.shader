Shader "Hidden/Street/Passage" {
 Properties { _MainTex ("Street",2D)="black" {} }
 SubShader {
  Cull Off ZWrite Off ZTest Always
  CGINCLUDE
  #include "UnityCG.cginc"
  #pragma target 3.5
  sampler2D _MainTex,_Departure,_Carry;
  UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
  // Time, interrupted time, strength of the echo, light allowance.
  float4 _Wave,_RadialClock;
  float2 _HalfView;
  float3 _EyeFromBody;
  float _Comfort;

  // Reconstruct the displacement from the traveller's torso. Linear eye
  // depth alone would turn a sphere into a plane when looking down a street.
  // Store radius in alpha with a soft horizon so the same field spans
  // the nearby pavement, the roofs and the distant skyline.
  float rangeAt(float2 uv){
    float z=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));
    float3 ray=float3((2.*uv-1.)*_HalfView,1.);
    float metres=length(ray*z+_EyeFromBody);
    return metres/(metres+_RadialClock.z);
  }
  float4 other(v2f_img i):SV_Target{
    return float4(tex2D(_MainTex,i.uv).rgb,rangeAt(i.uv));
  }

  float4 crossWave(float4 a,float4 b,float t,float echo,float light){
    // If either street puts a wall in front of the sky, the wall receives
    // the wave. Both images remain at the current eye pose throughout.
    // On shared pavement prefer the unquantised depth. On different
    // geometry the nearer surface leads, including the departing actor.
    float r=lerp(b.a,min(a.a,b.a),smoothstep(.002,.014,abs(a.a-b.a)));
    float at=_RadialClock.x+_RadialClock.y*r;
    float s=t-at;
    float3 lum=float3(.26,.64,.10);
    float gap=abs(dot(b.rgb-a.rgb,lum));
    float horizon=smoothstep(.80,.99,r);
    // Three outward fronts. The second brings back a little of the
    // departing street, the last completes the exchange. A wide, bright
    // sky, rapid presses and reduced motion favour a gentler overlap.
    float first=smoothstep(-min(at,.064),.066,s);
    float second=smoothstep(.079,.211,s);
    float third=smoothstep(.214,.382,s);
    float pulse=echo*(1.-.57*smoothstep(.31,.85,gap))*(1.-.83*horizon);
    float mixIn=.5+.17*pulse;
    float k=mixIn*first-.342*pulse*second+(.5+.172*pulse)*third;
    float steady=smoothstep(-min(at,.064),.407,s);
    k=lerp(steady,k,.26+.74*echo*(1.-horizon));
    float nearer=clamp((a.a-b.a)*1.65,-1.,1.);
    k=saturate(k+.065*nearer*4.*k*(1.-k));
    float overlap=4.*k*(1.-k);
    float3 color=lerp(a.rgb,b.rgb,k)+.057*overlap*abs(a.rgb-b.rgb);

    // Keep the crests thin even on a shallow floor at high resolution.
    // Only abrupt depth breaks, the sky and hard luminance cuts need
    // attenuation. Each crest has a dimmer, wider shoulder.
    float slope=fwidth(at);
    float footprint=1.-smoothstep(.008,.043,slope);
    float3 offset=s-float3(0,.144,.298);
    float3 core=exp2(-offset*offset*float3(57000.,47000.,61000.));
    float3 wash=exp2(-offset*offset*float3(3800.,3000.,3600.));
    float3 glints=(core+.28*wash)*float3(.228,.155,.216);
    float sheen=dot(glints,float3(.62+.38*echo,echo,1.));
    sheen*=light*(.76+.24*overlap)*(.3+.7*footprint)*(1.-horizon);
    sheen*=lerp(.62,1.,smoothstep(.03,.56,dot(color,lum)))*smoothstep(0.,.046,t);
    color=lerp(color,float3(.94,.985,1.),sheen);
    return float4(color,lerp(a.a,b.a,k));
  }
  float4 ripple(v2f_img i):SV_Target{
    float2 uv=i.uv;
    float4 old=tex2D(_Departure,uv);
    float4 now=float4(tex2D(_MainTex,uv).rgb,rangeAt(uv));
    float light=_Wave.w*lerp(.42,1.,_Comfort);
    if(_Wave.y<1.)old=crossWave(tex2D(_Carry,uv),old,_Wave.y,0.,light*.25);
    return float4(crossWave(old,now,_Wave.x,_Wave.z,light).rgb,1.);
  }
  ENDCG
  Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment other
   ENDCG
  }
  Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment ripple
   ENDCG
  }
 }
}
