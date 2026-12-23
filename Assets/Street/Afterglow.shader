Shader "Lane/Afterglow"{
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Pass{
   Blend One One ZWrite Off Cull Off
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma vertex vert
   #pragma fragment frag
   struct vx{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 col:COLOR;};
   vx vert(appdata_full v){
    vx a;
    float3 p=UnityObjectToViewPos(float3(0,0,0));
    p.xy+=v.vertex.xy;p.z+=.2;
    a.pos=mul(UNITY_MATRIX_P,float4(p,1));
    a.uv=v.texcoord.xy*2.-1.;a.col=v.color.rgb;return a;
   }
   float4 frag(vx i):SV_Target{
    float d=length(i.uv);
    return float4(i.col*(.77*exp(-10*d)+.211*exp(-3.9*d))*saturate(1-d),1);
   }
   ENDCG
  }
 }
}
