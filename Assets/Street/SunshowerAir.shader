Shader "Lane/SunshowerAir"{
 Properties{_MainTex("Source",2D)="white"{}}
 SubShader{
  Cull Off ZTest Always ZWrite Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #define SS_SHADOW_MAP
  #include "ShowerCommon.cginc"
  sampler2D _MainTex,_AirVolume;
  float4 _MainTex_TexelSize,_AirVolume_TexelSize;
  UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
  float3 _SSRight,_SSUp,_SSAhead,_SSEye;
  float2 depthUV(float2 uv){
    #if UNITY_UV_STARTS_AT_TOP
      if(_MainTex_TexelSize.y<0)uv.y=1.-uv.y;
    #endif
    return uv;
  }
  float SSDepth(float2 uv){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));}
  ENDCG
  Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment march
   #pragma target 4.0
   // Integrate only up to the nearest opaque surface. Sun visibility is a
   // projection of the actual buildings, gate and leaf silhouettes.
   float4 march(v2f_img i):SV_Target{
     float2 uv=depthUV(i.uv);
     float3 view=_SSAhead+_SSRight*(2.*uv.x-1.)+_SSUp*(2.*uv.y-1.);
     float depth=SSDepth(uv);
     float3 dir=normalize(view);
     float end=min(49.,depth*length(view)),delta=end/42.;
     float jitter=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))));
     float sun=0.;
     float3 p=_SSEye+dir*(delta*jitter);
     [loop]for(int j=0;j<42;j++){
        float h=p.y+p.z*.072;
        float f=ssOpen(p);
        float air=(1.-smoothstep(5.,22.,h))*smoothstep(-1.,.43,h);
        air*=1.-smoothstep(50.,63.,p.z);
        float dapple=.135+.865*smoothstep(.36,.68,ssNoise(float2(p.x+.742*p.y,p.z+2.019*p.y)*.675+_Time.y*.016));
        sun+=f*air*dapple*(1.-.013*j*delta);
        p+=dir*delta;
     }
     float phase=.79+.48*pow(abs(dot(dir,_ShowerSun)),6.);
     float light=1.-exp(-sun*delta*.128*phase);
     // Distinct, wind-advected low cloud banks in the valley.
     float mist=0.;
     if(depth>8.){
        float reach=min(depth*length(view),157.);
        float stepSize=reach/23.;
        float2 drift=float2(.37,.094)*_Time.y;
        [loop]for(int k=0;k<23;k++){
           float3 w=_SSEye+dir*((k+jitter)*stepSize);
           float2 q=(w.xz-drift)*float2(.041,.072)+w.y*.057;
           float a=.72*ssNoise(q)+.28*ssNoise(2.53*q+drift*.091);
           float bank=exp(-abs(w.y+6.5+a*11.)*.281)*smoothstep(55.,78.,w.z);
           float trail=exp(-abs(w.y-1.87+a*9.)*.89)*smoothstep(62.,102.,w.z);
           float cloud=smoothstep(27.,43.,w.z)*(1.-smoothstep(51.,63.,w.z))*smoothstep(2.4,11.,abs(w.x))*
                       exp(-abs(w.y+2.7)*.461);
           mist+=smoothstep(.305,.716,a)*(.061*bank+.109*cloud+.043*trail);
        }
        mist=1.-exp(-mist*stepSize);
     }
     return float4(light,mist,0,min(depth,150.));
   }
   ENDCG
  }
  Pass {
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment combine
   #pragma target 4.0
   float4 combine(v2f_img i):SV_Target{
     float2 uv=i.uv;
     float3 c=tex2D(_MainTex,uv).rgb;
     float depth=min(150.,SSDepth(depthUV(uv)));
     float2 sum=0.;float total=0.;
     [unroll]for(int x=-1;x<=1;x++)[unroll]for(int y=-1;y<=1;y++){
        float4 s=tex2D(_AirVolume,uv+float2(x,y)*_AirVolume_TexelSize.xy*.925);
        float w=(3.-x*x-y*y)/(.21+abs(s.a-depth));
        sum+=w*s.rg;total+=w;
     }
     sum/=total;
     c=lerp(c,float3(.865,.903,.919),sum.y*.806);
     // A narrow shaft stays honey coloured. Dense mist tends to warm white.
     float3 scatter=lerp(float3(1.066,.838,.47),float3(1.017,.888,.678),smoothstep(.22,.76,sum.x));
     c+=scatter*sum.x*(1.-c*.91);
     return float4(c,1.);
   }
   ENDCG
  }
 }
}
