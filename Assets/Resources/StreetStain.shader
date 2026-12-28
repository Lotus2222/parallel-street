Shader "Street/Residue" {
 SubShader {
 Tags { "Queue"="Geometry+17" "RenderType"="Opaque" }
 Pass {
  Offset -1,-1
  Cull Off
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  struct Out {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 p:TEXCOORD1;};
  Out vert(float4 p:POSITION,float3 n:NORMAL){
    Out o;o.pos=UnityObjectToClipPos(p);o.n=UnityObjectToWorldNormal(n);o.p=mul(unity_ObjectToWorld,p).xyz;return o;
  }
  float4 frag(Out i):SV_Target{
    float3 v=normalize(_WorldSpaceCameraPos-i.p);
    float3 n=normalize(i.n+.023*sin(i.p.zxy*244.));
    float rim=pow(1-saturate(abs(dot(n,v))),4);
    float shine=pow(saturate(dot(n,normalize(v+normalize(_WorldSpaceLightPos0.xyz)))),61);
    return float4(float3(.018,.012,.022)+float3(.109,.114,.138)*(rim+1.3*shine),1);
  }
  ENDCG
 }
 }
}
