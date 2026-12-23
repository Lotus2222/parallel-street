Shader "Lane/Letterpress"{
 Properties{_MainTex ("Image",2D)="white"{}}
 SubShader{
  Pass{
   Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float _Glyph;
   struct outputData{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
   outputData vert(appdata_full v){
    outputData o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.color=v.color;
    return o;
   }
   fixed4 frag(outputData i):SV_Target{
    fixed4 tex=tex2D(_MainTex,i.uv);
    if(_Glyph>.5)tex.rgb=1;
    return i.color*tex;
   }
   ENDCG
  }
 }
}
