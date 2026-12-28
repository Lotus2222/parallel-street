Shader "Hidden/WindowVeil/Sight" {
 Properties{_MainTex("Scene",2D)="white"{}}
 SubShader{
 Cull Off ZWrite Off ZTest Always
 Pass{
 CGPROGRAM
 #include "UnityCG.cginc"
 #pragma vertex vert_img
 #pragma fragment frag
 #pragma target 3.5
 UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
 float frag(v2f_img i):SV_Target{
    return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,i.uv));
 }
 ENDCG
 }
 Pass{
 CGPROGRAM
 #include "UnityCG.cginc"
 #pragma vertex vert_img
 #pragma fragment frag
 sampler2D _MainTex;
 float _Cut;
 float4 frag(v2f_img i):SV_Target{
   float darkness=smoothstep(1.77,2.22,_Cut);
   return float4(tex2D(_MainTex,i.uv).rgb*(1.-darkness),1.);
 }
 ENDCG
 }
 }
}