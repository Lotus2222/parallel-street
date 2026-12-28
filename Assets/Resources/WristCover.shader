Shader "Hidden/Street/WristCover" {
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Cull Off ZTest LEqual ZWrite On
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma vertex vert
   #pragma fragment frag
   struct data {float4 pos:SV_POSITION;float depth:TEXCOORD0;};
   data vert(float4 p:POSITION){
    data o;o.pos=UnityObjectToClipPos(p);
    o.depth=-UnityObjectToViewPos(p).z/64.;return o;
   }
   float4 frag(data i):SV_Target{return i.depth.xxxx;}
   ENDCG
  }
 }
}
