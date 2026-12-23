Shader "Lane/Contact"{
 Properties { _MainTex ("Color", 2D) = "white" {} }
 SubShader{
  Cull Off ZWrite Off ZTest Always
  Pass{
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma vertex vert_img
   #pragma fragment frag
   #pragma target 3.5
   float _Season;
   sampler2D _MainTex;float4 _MainTex_TexelSize;
   float _LaneDusk,_Undertow,_FallMask,_StreetBlink;
   float _Rainport, _Jacaranda, _Clockhaven, _Orbit, _Aero, _Rime, _Trio;
   sampler2D _Veil,_Halo;
   UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
   float depth(float2 uv){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));}
   float3 viewP(float2 uv,float d,float2 viewScale){
    return float3((uv-.5)*viewScale,1)*d;
   }
   float3 deltaNear(float2 uv,float2 off,float3 p,float2 vs){
    float3 a=viewP(uv+off,depth(uv+off),vs)-p;
    float3 b=p-viewP(uv-off,depth(uv-off),vs);
    return dot(a,a)<dot(b,b)?a:b;
   }
   float4 frag(v2f_img i):SV_Target{
    float2 uv=i.uv;
    float3 col=tex2D(_MainTex,uv).rgb;
    #if UNITY_UV_STARTS_AT_TOP
      if(_MainTex_TexelSize.y<0)uv.y=1.-uv.y;
    #endif
    float d=depth(uv);
    float court=max(max(saturate(_Trio),max(_LaneDusk,_Jacaranda)),max(_Clockhaven,max(_Rime,max(_Orbit,_Aero))))*smoothstep(34.,51.,_WorldSpaceCameraPos.z);
    if(d<44.+court*47.){
     float2 vs=2./float2(unity_CameraProjection._m00,abs(unity_CameraProjection._m11));
     float2 px=abs(_MainTex_TexelSize.xy);
     float3 p=viewP(uv,d,vs);
     float3 N=normalize(cross(deltaNear(uv,float2(0,px.y),p,vs),deltaNear(uv,float2(px.x,0),p,vs)));
     float reach=.42+.53*court*smoothstep(29.,67.,d);
     float2 stepSize=reach/(d*vs);
     float2 v=float2(1,0);
     float sum=0;
     [unroll] for(int j=0;j<16;j++){
      float2 q=saturate(uv+v*(stepSize*(.045+.91*pow(j/16.,1.63))+px*1.35));
      float3 vv=viewP(q,depth(q),vs)-p;
      float l=max(.0001,length(vv));
      sum+=saturate((dot(vv,N)-.0035)/l-.062)*saturate(1.-l*(.748/reach));
      v=mul(float2x2(-.73737,-.67549,.67549,-.73737),v);
     }
     float weight=1.-smoothstep(25.,44.,d);
     weight=max(weight,court*.88*(1.-smoothstep(55.,91.,d)));
     col*=1.-.73*saturate(sum*.16)*weight;
    }
    float2 x=uv-.5;
    if(_Trio>.5){
     float3 sheen=tex2D(_Veil,i.uv).rgb*.14+tex2D(_Halo,i.uv).rgb*.18;
     if(abs(_Trio-2.)<.3){
      col+=sheen*float3(1.42,1.18,.86)*(1.-col);
      col=col*(1.09-.221*dot(x,x))-.017;
     }else if(_Trio<1.5){
      col+=.54*max(0.,sheen-.061)*(1.-col)*float3(1.,.92,.75);
      col=col*1.039-.017;
     }else col+=.213*max(0.,sheen-.056)*(1.-col);
     col+=.009*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }
    if(_Rime>.5){
     float3 haze=tex2D(_Veil,i.uv).rgb*.114+tex2D(_Halo,i.uv).rgb*.143;
     col+=haze*(1.-col)*float3(1.,.94,.89);
     col=(col-.34)*1.049+.34;
     col+=.013*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }
    if(_Aero>.5){
     float3 bloom=tex2D(_Veil,i.uv).rgb*.059+tex2D(_Halo,i.uv).rgb*.093;
     col+=max(bloom-.046,0.)*(1.-col);
     col=col*1.018-.009;
    }
    if(_Orbit>.5){
     col=col*float3(1.024,1.013,.996)+float3(.009,.012,.013);
     col+=.011*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }
    if(_Clockhaven>.5){
     float3 glow=tex2D(_Veil,i.uv).rgb*.183+tex2D(_Halo,i.uv).rgb*.244;
     col+=glow*(1.-.984*col);
     col=col*(1.07-.286*dot(x,x))-.019;
     col+=.013*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }
    if(_Rainport>.5){
     col+=tex2D(_Veil,i.uv).rgb*.59+tex2D(_Halo,i.uv).rgb*.49;
     float dust=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))));
     col+=(dust-.5)*.013;
     col*=1.024-.461*dot(x,x);
    }
    if(_Undertow>.5){
     // A displaced chroma edge and a faint, coarse grain, leaving the menus clean.
     float2 spread=(.0016+.002*dot(x,x))*(i.uv-.5);
     float3 refCol=tex2D(_MainTex,i.uv).rgb;
     col.r+=(tex2D(_MainTex,i.uv+spread).r-refCol.r)*.75;
     col.b+=(tex2D(_MainTex,i.uv-spread).b-refCol.b)*.75;
     float2 pixel=floor(i.uv*float2(800,450));
     float grit=frac(52.982*frac(dot(pixel+floor(_Time.y*10.),float2(.06711,.005837))));
     float blocks=frac(52.982*frac(dot(floor(pixel/8.),float2(.06711,.005837))));
     col=(col-.34)*1.085+.346;
     col=col*(1.051-.503*dot(x,x))+.035*(grit-.5)+.012*(blocks-.5);
     if(_StreetBlink>.0001){
      float opening=lerp(.71,-.112,_StreetBlink);
      float curve=x.x*x.x;
      float lid=abs(x.y+.037*curve)+curve*.281;
      float shut=smoothstep(opening-.087,opening+.026,lid);
      float3 dark=float3(.013,.01,.023)+grit*.009;
      col=lerp(col,dark,shut);
     }
    }
    if(_FallMask>.001){
     float2 tear=float2(.018*sin(i.uv.y*67.)+.045*sin(i.uv.y*14.),.048)*_FallMask;
     float3 slip=tex2D(_MainTex,i.uv+tear).rgb;
     col=lerp(col,slip,.48*_FallMask);
     col=lerp(col,float3(.018,.015,.054),saturate(_FallMask*1.12));
    }
    col*=1.016-.158*dot(x,x);
    if(_Season>9.5){
     float3 lamp=tex2D(_Veil,i.uv).rgb*.235+tex2D(_Halo,i.uv).rgb*.267;
     col+=lamp*float3(.837,.873,.839)*(1.-col);
     col=col*(1.126-.457*dot(x,x))-.012;
     col+=.018*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }else if(_Season>8.5){
     // A short toe and soft shoulder. Change the grain, never the camera cadence.
     float Y=dot(col,float3(.272,.63,.098));
     float density=saturate((Y-.39)*1.145+.395);
     density=lerp(density,density*density*(3.-2.*density),.31);
     float3 emulsion=frac(float3(i.pos.xy,floor(_Time.y*24.))*.1031);
     emulsion+=dot(emulsion,emulsion.yzx+33.33);
     float grain=frac((emulsion.x+emulsion.y)*emulsion.z)-.5;
     float print=.026+.962*density+grain*(.013+.128*density*(1.-density));
     col=print*(1.0-.165*dot(x,x));
    }
    return float4(col,1);
   }
   ENDCG
  }
 }
}
