Shader "Lane/ShaftMist" {
 SubShader{
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Pass{
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float _ReliefTime;
   struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float2 cloud:TEXCOORD1;};
   v2f vert(float4 vertex:POSITION,float3 attr:NORMAL,float2 uv:TEXCOORD0){
    float seed=attr.x*31.+attr.y*2.;
    float travel=(_ReliefTime-10.4-attr.x*1.65)/2.45;
    float t=saturate(travel);
    float3 p=vertex.xyz;
    p.y+=t*(4.87+sin(seed)*.64);
    p.x+=attr.y*(2.98*t*t+.48*t*sin(seed*3.));
    p.z-=t*(.86+.55*sin(seed*2.));
    float radius=(.17+1.73*t)*(.96+.26*sin(seed*9.));
    float4 v=mul(UNITY_MATRIX_V,float4(p,1));
    v.xy+=uv*radius;
    v2f o;
    o.pos=mul(UNITY_MATRIX_P,v);
    o.uv=uv;
    o.cloud=float2(.19*smoothstep(0.,.11,t)*(1.-smoothstep(.22,1.,t)),seed);
    return o;
   }
   float hash(float2 p){float3 q=frac(p.xyx*float3(.117,.103,.091));q+=dot(q,q.yzx+19.23);return frac((q.x+q.y)*q.z);}
   float noise(float2 p){
    float2 u=floor(p),f=frac(p);f=f*f*(3.-2.*f);
    return lerp(lerp(hash(u),hash(u+float2(1,0)),f.x),lerp(hash(u+float2(0,1)),hash(u+1),f.x),f.y);
   }
   float4 frag(v2f i):SV_Target{
    float2 p=i.uv*2.46+i.cloud.y;
    float d=saturate(1.-dot(i.uv,i.uv));
    float f=noise(p)*.67+.33*noise(p*3.);
    return float4(.716,.762,.725,d*d*i.cloud.x*(.28+f*1.14));
   }
   ENDCG
  }
 }
}
