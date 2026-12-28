Shader "Lane/RidgeAir"{
 Properties{_MainTex("Source",2D)="white"{}}
 SubShader{
  Cull Off ZTest Always ZWrite Off
  CGINCLUDE
  #include "UnityCG.cginc"
  sampler2D _MainTex,_Clouds;
  float4 _MainTex_TexelSize,_Clouds_TexelSize;
  UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
  float3 _BasisX,_BasisY,_BasisZ,_Eye;
  float2 depthUV(float2 uv){
    #if UNITY_UV_STARTS_AT_TOP
      if(_MainTex_TexelSize.y<0)uv.y=1.-uv.y;
    #endif
    return uv;
  }
  float depthAt(float2 uv){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));}
  float h(float2 p){
    float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);
  }
  float n(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);
    return lerp(lerp(h(i),h(i+float2(1,0)),f.x),lerp(h(i+float2(0,1)),h(i+1),f.x),f.y);
  }
  // Smoke originates at the two incense burners inside the hall. Integrate
  // between the entrance and the altar, terminating on the first solid.
  float incense(float2 coords,float phase){
    float y=coords.y;
    float t=_Time.y;
    float f=phase+3.47*y-1.29*t;
    float d=coords.x-.115*y-.088*y*sin(f)-.063*sin(1.71*f)*saturate(y*3.);
    float turb=n(float2(6.41*d+phase,y*3.94-.691*t));
    d+=y*.187*(turb-.5);
    float width=.019+.137*y;
    float a=d/max(.01,width);
    float b=(d+.078*sin(2.44*f)*y)/(.046+width*.37);
    float thread=.621*exp(-a*a)+.324*exp(-b*b);
    return thread*(.36+.64*turb)*smoothstep(-.01,.156,y)*(1.-smoothstep(.41,2.69,y));
  }
  float hallSmoke(float3 dir,float reach){
    float a=(6.201-_Eye.x)/max(.001,dir.x);
    float b=min(reach,(7.369-_Eye.x)/max(.001,dir.x));
    if(b<a||abs(_Eye.z+dir.z*a-23.6)>4.7)return 0.;
    float haze=0.;
    [unroll]for(int i=0;i<6;i++){
        float3 p=_Eye+dir*lerp(a,b,(i+.5)/6.);
        float y=p.y-.018;
        float r=(p.x-6.64+.074*y)/(.102+.119*max(0.,y));
        haze+=incense(float2(abs(p.z-23.6)-1.504,y),p.z>23.6?7.8:.963)*exp(-r*r);
    }
    return saturate(haze*.143*(b-a));
  }
  ENDCG
  Pass{
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment march
   #pragma target 4.0
   float4 march(v2f_img i):SV_Target{
     float2 uv=depthUV(i.uv);
     float3 view=_BasisZ+_BasisX*(2.*uv.x-1.)+_BasisY*(2.*uv.y-1.);
     float depth=depthAt(uv);
     float3 dir=normalize(view);
     float reach=min(243.,depth*length(view)),density=0.,bright=0.;
     [branch]if(reach>9.&&dir.y<.364){
       float jitter=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))));
       float dt=(reach-9.)/32.;
       float2 drift=_Time.y*float2(.956,.241);
       [loop]for(int k=0;k<32;k++){
          float3 p=_Eye+dir*(9.+(k+jitter)*dt);
          if(p.y>24.)break;
          float2 q=(p.xz-drift)*float2(.034,.057)+float2(.029,.012)*p.y;
          float a=.538*n(q)+.283*n(q*2.73+drift*.014)+.179*n(q*6.534+p.y*.072);
          float valley=1.-smoothstep(-8.,7.,p.y+53.-a*44.);
          float near=smoothstep(51.,72.,length(float2(p.x*1.632,p.z)));
          float rift=exp(-abs(p.y+17.-a*29.)*.287)*smoothstep(107.,188.,p.z);
          float layer=near*(.129*valley+.043*rift*smoothstep(.522,.728,a));
          float opacity=(1.-density)*(1.-exp(-dt*layer));
          bright+=opacity*saturate(.732+.021*p.y+.884*a);
          density+=opacity;
          if(density>.993)break;
       }
     }
     float3 src=tex2D(_MainTex,i.uv).rgb;
     if(dir.x>.17&&abs(_Eye.z-23.6)<19.){
         float curl=hallSmoke(dir,reach);
         density+=curl;
         bright+=.56*curl;
     }
     float3 nearLamp=(_Eye+depth*view-float3(5.147,-.243,23.6))*float3(1.,3.,.375);
     float hot=saturate((src.g-.579)*3.)*saturate(2.-dot(nearLamp,nearLamp));
     return float4(density,bright,saturate((dot(src,float3(.27,.61,.12))-.738)*3.83)+hot*7.,min(depth,250.));
   }
   ENDCG
  }
  Pass{
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment combine
   #pragma target 4.0
   float4 combine(v2f_img i):SV_Target{
     float2 uv=i.uv;
     float3 c=tex2D(_MainTex,uv).rgb;
     float depth=min(250.,depthAt(depthUV(uv)));
     float2 sum=0.;float total=0.,glow=0.;
     [unroll]for(int x=-1;x<=1;x++)[unroll]for(int y=-1;y<=1;y++){
        float4 s=tex2D(_Clouds,uv+float2(x,y)*_Clouds_TexelSize.xy*.947);
        float w=(3.-x*x-y*y)/(.243+abs(s.a-depth));
        sum+=w*s.rg;total+=w;glow+=s.b;
     }
     sum/=total;
     c=c*(1.-sum.x)+float3(.438,.474,.569)*sum.x+float3(.497,.386,.261)*sum.y;
     c+=float3(.013,.008,.003)*glow*(1.-c*.89);
     if(abs(_Eye.z-23.6)<17.){
        float aura=0.;
        [unroll]for(int j=0;j<12;j++){
            float2 arm=float2(cos(j*2.4),sin(j*2.4))*(1.704+j*.481);
            aura+=max(0.,tex2D(_Clouds,uv+arm*_Clouds_TexelSize.xy).b-1.);
        }
        c+=float3(.017,.006,.001)*aura*(1.-c);
     }
     return float4(c,1.);
   }
   ENDCG
  }
 }
}
