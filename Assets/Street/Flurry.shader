Shader "Lane/Flurry" {
 SubShader{
  Tags{"Queue"="Transparent+10" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Blend SrcAlpha OneMinusSrcAlpha
  Cull Off ZWrite Off ZTest LEqual
  Pass{
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   struct flake {float4 vertex:POSITION;float2 uv:TEXCOORD0;};
   struct v2f {float4 pos:SV_POSITION;float3 q:TEXCOORD0;};
   v2f vert(flake v){
    v2f o;
    float farLayer=step(4.,v.uv.x),c=v.uv.x-4.*farLayer;
    float2 corner=float2(c==1.||c==2.?1.:-1.,c>1.?1.:-1.);
    float seed=v.uv.y,phase=seed*31.8;
    float t=_Time.y;
    float scale=14.+farLayer*35.;
    float3 p=v.vertex.xyz;
    p+=float3((.32+.31*seed)*t+.38*sin(t*1.24+phase)+1.7*sin(t*.39),
               -(1.38-.61*seed)*t+.047*cos(2.3*t+phase),
               .22*t+.29*sin(phase+1.34*t));
    float3 delta=(frac((p-_WorldSpaceCameraPos)/scale+.5)-.5)*scale;
    float d=length(delta);
    float size=(.005+.013*seed*seed)*(1.+.74*farLayer);
    float4 view=mul(UNITY_MATRIX_V,float4(_WorldSpaceCameraPos+delta,1));
    float opacity=(.55+.41*frac(seed*4.3))*(1.-smoothstep(.35,.5,d/scale))
                  *smoothstep(.26+.151*farLayer,1.+2.8*farLayer,d);
    float rad=max(size,d*.00142);
    view.xy+=corner*float2(rad,rad*1.29)+float2(-.31*corner.y*rad,0);
    o.pos=mul(UNITY_MATRIX_P,view);
    o.q=float3(corner,opacity*min(1.,size/rad));
    return o;
   }
   float4 frag(v2f i):SV_Target{
    return float4(.974,.989,1.,i.q.z*(1.-smoothstep(.044,1.,dot(i.q.xy,i.q.xy))));
   }
   ENDCG
  }
 }
}
