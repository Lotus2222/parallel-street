Shader "Street/Clockwork thought" {
 Properties {
  _MainTex("Ink",2D)="white"{}
  _Amount("Opacity",Range(0,1))=1
 }
 SubShader {
  Tags {"Queue"="Transparent+10" "RenderType"="Transparent" "IgnoreProjector"="True"}
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float4 _MainTex_ST;
   float _Amount;
   struct Pixel { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
   Pixel vert(appdata_full v){
     Pixel o;
     o.pos=UnityObjectToClipPos(v.vertex);
     o.color=v.color;
     o.uv=TRANSFORM_TEX(v.texcoord,_MainTex);
     return o;
   }
   half4 frag(Pixel i):SV_Target{
     half4 c=tex2D(_MainTex,i.uv)*i.color;
     return half4(c.rgb,c.a*_Amount);
   }
   ENDCG
  }
 }
}
