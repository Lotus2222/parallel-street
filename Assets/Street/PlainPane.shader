Shader "Lane/PlainPane" {
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Pass{
   Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct pane { float4 pos:SV_POSITION;float3 p:TEXCOORD0; };
   pane vert(float4 vertex:POSITION){
    pane o;
    o.pos=UnityObjectToClipPos(vertex);
    o.p=mul(unity_ObjectToWorld,vertex).xyz;
    return o;
   }
   float4 frag(pane i):SV_Target {
    float3 p=i.p;
    float3 r=reflect(normalize(p-_WorldSpaceCameraPos),float3(1,0,0));
    // Parallax of the unlit windows opposite, and of the two sodium bulbs.
    float3 q=p+r*((4.07-p.x)/max(.08,r.x));
    float2 bay=abs(frac(float2((q.z-4.57)/2.312,(q.y-1.49)/2.905)+.5)-.5);
    float paneMask=(1.-smoothstep(.28,.32,bay.x))*(1.-smoothstep(.249,.285,bay.y));
    float3 tint=lerp(float3(.174,.211,.23),float3(.052,.086,.127),paneMask);
    tint=lerp(tint,float3(.216,.286,.348),smoothstep(13.,16.,q.y));
    float d1=length(r-normalize(float3(-1.77,5.99,-4.21)-p));
    float d2=length(r-normalize(float3(1.76,5.01,9.4)-p));
    float d=min(d1,d2);
    tint+=float3(1.,.645,.307)*(.72*exp2(-120.*d)+.29*exp2(-14.*d));
    float frost=saturate(.135+.48*pow(1.-saturate(r.x),3.)+.16*exp2(-36.*d));
    return float4(tint,frost);
   }
   ENDCG
  }
 }
}