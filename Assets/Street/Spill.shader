Shader "Lane/Spill"{
 Properties{_MainTex("Night",2D)="black"{}}
 SubShader{
  ZWrite Off ZTest Always Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  sampler2D _MainTex;
  float4 _MainTex_TexelSize;
  float3 bright(float2 uv){
   float3 c=tex2D(_MainTex,uv).rgb;
   return c*smoothstep(.48,.94,max(c.r,max(c.g,c.b)));
  }
  float4 lights(v2f_img i):SV_Target{
   float2 d=_MainTex_TexelSize.xy;
   return float4(.25*(bright(i.uv+d)+bright(i.uv-d)+bright(i.uv+d*float2(1,-1))+bright(i.uv+d*float2(-1,1))),1);
  }
  float4 soften(v2f_img i):SV_Target{
   float2 d=1.36*_MainTex_TexelSize.xy;
   float3 c=tex2D(_MainTex,i.uv).rgb*4.;
   [unroll]for(int j=0;j<8;j++){
    float2 v=float2(cos(j*.785398),sin(j*.785398))*d;
    c+=tex2D(_MainTex,i.uv+v).rgb*2.+tex2D(_MainTex,i.uv+v*2.1).rgb;
   }
   return float4(c/28.,1);
  }
  ENDCG
  Pass{
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment lights
   ENDCG
  }
  Pass{
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment soften
   ENDCG
  }
 }
}
