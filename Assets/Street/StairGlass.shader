Shader "Lane/StairGlass"{
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent"}
  ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
  Pass{
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma vertex vert
   #pragma fragment frag
   struct v2f{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;};
   v2f vert(float4 vertex:POSITION,float3 normal:NORMAL){
    v2f o;o.pos=UnityObjectToClipPos(vertex);o.p=mul(unity_ObjectToWorld,vertex).xyz;o.n=UnityObjectToWorldNormal(normal);return o;
   }
   float4 frag(v2f i):SV_Target{
    float3 d=normalize(i.p-_WorldSpaceCameraPos);
    float3 r=reflect(d,i.n);
    float2 q=i.p.zy+5.86*r.zy/max(.32,abs(r.x));
    float2 st=frac(q/float2(1.12,3.1));
    float shade=step(.071,st.x)*step(.24,st.y)*step(st.y,.72);
    float3 sky=lerp(lerp(float3(.793,.819,.769),float3(.245,.394,.469),shade),float3(.39,.732,.93),smoothstep(6.,6.3,q.y));
    return float4(sky,.235+.487*pow(1.-abs(dot(i.n,d)),3.));
   }
   ENDCG
  }
 }
}
