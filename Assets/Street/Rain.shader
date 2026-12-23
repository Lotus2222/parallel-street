Shader "Lane/Rain"{
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Pass{
   Blend SrcAlpha OneMinusSrcAlpha Cull Off ZWrite Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #include "UnityCG.cginc"
   struct pixel{float4 pos:SV_POSITION;float4 col:COLOR;float2 uv:TEXCOORD0;};
   pixel vert(appdata_full v){
    float3 p=v.vertex.xyz;
    float2 uv=v.texcoord.xy;
    bool bay=p.z>52.35;
    float height=bay?37.:22.;
    float speed=7.7+v.color.g*4.1;
    float t=frac(v.color.r+.246*p.y-_Time.y*(speed/height));
    float fall=height*t;
    p.y=fall-(bay?12.23:.072*p.z);
    float3 eye=_WorldSpaceCameraPos;
    float d=distance(p,eye);
    float nearFade=smoothstep(.81,2.69,d);
    float draw=nearFade*(1.-smoothstep(12.,bay?51.:28.,d));
    if(!bay && abs(p.x)>2.56 && fall<3.18)draw=0;
    float3 axis=float3(.077+.034*sin(_Time.y*1.57+p.z*.29),-1.,.044);
    p+=axis*((height-fall)*.58+uv.y*speed*.018);
    p.x-=height*.022;
    float3 side=normalize(cross(axis,eye-p));
    p+=uv.x*side*min(.046,max(.0021,d*.00084));
    float red=1.-smoothstep(0.,4.,abs(p.z-7.45)+abs(p.x+1.89)*.64);
    float white=1.-smoothstep(0.,4.,abs(p.z-15.)+abs(p.x-2.)*.64);
    float3 col=lerp(float3(.51,.765,.845),float3(1.,.406,.286),red);
    col+=white*float3(.19,.28,.21);
    pixel o;
    o.pos=UnityWorldToClipPos(p);
    o.col=float4(col,draw*(.103+.27*v.color.b*v.color.b)*(.94+red+white));
    o.uv=uv;return o;
   }
   float4 frag(pixel i):SV_Target{
    return float4(i.col.rgb,i.col.a*(1.-abs(i.uv.x))*(1.-abs(i.uv.y*2.-1.)));
   }
   ENDCG
  }
 }
}
