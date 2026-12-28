Shader "Lane/QuaySmoke"{
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent"}
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  Pass{
   CGPROGRAM
   #include "UnityCG.cginc"
   #include "Dawn.cginc"
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   struct smoke {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 p:TEXCOORD1;float4 color:COLOR;};
   smoke vert(float4 vertex:POSITION,float2 loc:TEXCOORD0,float4 color:COLOR){
    smoke o;vertex.y+=sin(_Time.y*.23+vertex.x*.18+loc.x*2.)*.38*loc.x;
    o.pos=UnityObjectToClipPos(vertex);o.p=mul(unity_ObjectToWorld,vertex).xyz;o.uv=loc;o.color=color;return o;
   }
   float4 frag(smoke i):SV_Target{
    float2 uv=i.uv;
    float4 body=daub(uv*float2(.38,.072)-float2(_Time.y*.0045,0.)+i.p.z*.019);
    float4 thread=daub(uv*float2(1.23,.146)-float2(_Time.y*.011,0.));
    float feather=saturate(1.-abs(uv.y+body.r*.37+thread.b*.29));
    float fog=exp(-.019*distance(i.p,_WorldSpaceCameraPos));
    return float4(i.color.rgb+.059*thread.r,feather*feather*(1.-smoothstep(.11,1.,uv.x))*fog*(.621+.36*body.b));
   }
   ENDCG
  }
 }
}
