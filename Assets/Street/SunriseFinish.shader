Shader "Lane/SunriseFinish"{
 Properties{_MainTex("Colour",2D)="white"{}}
 SubShader{
  Cull Off ZWrite Off ZTest Always
  CGINCLUDE
  #include "UnityCG.cginc"
  sampler2D _MainTex,_Tensor;
  float4 _MainTex_TexelSize;
  UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
  float luminance(float3 rgb){return dot(rgb,float3(.257,.641,.102));}
  float3 rgbAt(float2 st){return tex2Dlod(_MainTex,float4(st,0,0)).rgb;}
  float rangeAt(float2 st){
   #if UNITY_UV_STARTS_AT_TOP
    if(_MainTex_TexelSize.y<0)st.y=1.-st.y;
   #endif
   return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture,float4(st,0.,0.)));
  }
  float4 tensor(v2f_img i):SV_Target{
   float2 p=i.uv;
   float2 du=float2(_MainTex_TexelSize.x*1.32,0);
   float2 dv=float2(0,abs(_MainTex_TexelSize.y)*1.32);
   float3 x=rgbAt(p+du)-rgbAt(p-du),y=rgbAt(p+dv)-rgbAt(p-dv);
   return float4(dot(x,x),dot(y,y),dot(x,y),1);
  }
  float4 blur(float2 p,float2 d){
   float3 q=rgbAt(p)*.294;
   q+=.264*(rgbAt(p+d*1.29)+rgbAt(p-d*1.29));
   q+=.089*(rgbAt(p+d*3.13)+rgbAt(p-d*3.13));
   return float4(q,1);
  }
  float4 leftRight(v2f_img i):SV_Target{return blur(i.uv,float2(_MainTex_TexelSize.x,0));}
  float4 upDown(v2f_img i):SV_Target{return blur(i.uv,float2(0,_MainTex_TexelSize.y));}
  // Overlapping circular sectors are stretched along the tangent of the
  // smoothed colour structure tensor. Reject samples across a depth break.
  float4 kuwahara(v2f_img i):SV_Target{
    float2 p=i.uv;
    float3 centre=rgbAt(p);
    float z=rangeAt(p);
    float3 q=tex2D(_Tensor,p).rgb;
    float disc=length(float2(q.x-q.y,2.*q.z));
    float coherent=saturate(disc/(q.x+q.y+.0017));
    float2 direction=float2(q.x-q.y,2.*q.z);
    float angle=.5*atan2(direction.y,direction.x+1.e-7);
    float2 normal=float2(cos(angle),sin(angle)),tangent=float2(-normal.y,normal.x);
    float2 px=abs(_MainTex_TexelSize.xy);
    float r=clamp(.00348/px.y,1.35,6.8)*(.63+.54*smoothstep(4.,49.,z));
    tangent*=r*(1.13+.94*coherent);
    normal*=r*(1.-.53*coherent);
    float4 sum=0.;
    float l=luminance(centre);
    float protect=1.;
    [unroll]for(int quadrant=0;quadrant<4;quadrant++){
       float s=quadrant<2?1.:-1.,t=quadrant%2==0?1.:-1.;
       float2 along=tangent*s,across=normal*t;
       float3 colour=centre*.92;
       float3 moments=float3(l,l*l,1)*.92;
       [unroll]for(int k=0;k<5;k++){
          float2 arm=k==0?along:k==1?across:k==2?(along+across)*.68:k==3?along*.52+across*.1:across*.47-along*.12;
          float2 uv=saturate(p+arm*px);
          float dz=abs(rangeAt(uv)-z);
          float weight=1.-smoothstep(.024+.013*z,.053+.068*z,dz);
          protect=min(protect,.52+.48*weight);
          float3 c=rgbAt(uv);
          float y=luminance(c);
          colour+=weight*c;
          moments+=weight*float3(y,y*y,1);
       }
       float inv=1./moments.z;
       float variance=max(0.,moments.y*inv-pow(abs(moments.x*inv),2.));
       float select=1./(1.+variance*variance*1970000.);
       sum+=float4(colour*inv,1.)*select;
    }
    float3 finish=sum.rgb/max(.000001,sum.a);
    float mixAmount=(.31+.30*smoothstep(3.,24.,z))*protect;
    mixAmount*=1.-.66*smoothstep(.079,.38,q.x+q.y);
    finish=lerp(centre,finish,mixAmount);
    finish+=.00185*sin(finish*198.);
    return float4(finish,1.);
  }
  ENDCG
  Pass{
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert_img
   #pragma fragment tensor
   ENDCG
  }
  Pass{
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert_img
   #pragma fragment leftRight
   ENDCG
  }
  Pass{
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert_img
   #pragma fragment upDown
   ENDCG
  }
  Pass{
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert_img
   #pragma fragment kuwahara
   ENDCG
  }
 }
}
