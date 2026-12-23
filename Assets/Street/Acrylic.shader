Shader "Lane/Acrylic"{
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent"}
  Blend SrcAlpha OneMinusSrcAlpha
  Cull Off ZWrite Off
  Pass{
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   struct data{float4 vertex:POSITION;float3 normal:NORMAL;};
   struct interp{float4 pos:SV_POSITION;float3 wp:TEXCOORD0;float3 norm:TEXCOORD1;};
   interp vert(data i){
    interp o;o.pos=UnityObjectToClipPos(i.vertex);o.wp=mul(unity_ObjectToWorld,i.vertex).xyz;
    o.norm=UnityObjectToWorldNormal(i.normal);return o;
   }
   float4 frag(interp i):SV_Target{
    float3 view=normalize(_WorldSpaceCameraPos-i.wp),N=normalize(i.norm);
    float fres=pow(1.-abs(dot(N,view)),2.6);
    float3 R=reflect(-view,N);
    float sky=smoothstep(.036,.354,R.y);
    float reflection=smoothstep(.263,.293,R.y)*(1.-smoothstep(.318,.351,R.y));
    float3 colour=lerp(float3(.107,.302,.319),float3(.491,.842,.862),sky)+reflection*.293;
    return float4(colour,.058+.28*fres+sky*.069);
   }
   ENDCG
  }
 }
}
