Shader "Lane/MateraHalo" {
 SubShader {
  Tags { "Queue"="Transparent+20" "RenderType"="Transparent" "DisableBatching"="True" }
  Pass {
   ZWrite Off Cull Off Blend One OneMinusSrcColor
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   #include "GridLight.cginc"
   struct Source {float4 p:POSITION; float4 c:COLOR; float2 u:TEXCOORD0;};
   struct Halo {float4 pos:SV_POSITION;float2 q:TEXCOORD0;float3 col:COLOR;};
   Halo vert(Source v){
      Halo o;
      float3 p=mul(unity_ObjectToWorld,v.p).xyz;
      float3 centre=UnityObjectToViewPos(v.p);
      float r=max(.01,abs(v.u.x));
      o.q=v.u/r;
      float farLamp=smoothstep(8.,37.,-centre.z);
      centre.xy+=v.u*(1.+farLamp*.39);
      centre.z+=min(r*.166,.201);
      o.pos=mul(UNITY_MATRIX_P,float4(centre,1));
      o.col=v.c.rgb*Fixture(p)*lerp(.283,.888,farLamp)*smoothstep(.05,.68,-centre.z);
      return o;
   }
   float4 frag(Halo i):SV_Target {
      float2 q=i.q;
      float r=length(q);
      float2 d=abs(float2(q.x+q.y,q.x-q.y))*.707;
      float spoke=abs(sin(atan2(q.y,q.x)*6.)) * r;
      float crossLight=exp(-spoke*24.)+.31*exp(-min(d.x,d.y)*110.);
      float halo=.397*exp(-4.83*r)+.376*exp(-14.*r)+.483*exp(-r*r*604.);
      halo+=.357*crossLight*exp(-3.66*r);
      return float4(min(.83,i.col*halo)*(1.-smoothstep(.60,1.,r)),0);
   }
   ENDCG
  }
 }
}
