Shader "Lane/MeridianGlass" {
 SubShader {
  Tags {"Queue"="Transparent-10" "RenderType"="Transparent" "DisableBatching"="True"}
  Pass {
   Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct Vertex {float4 v:POSITION;float3 n:NORMAL;float2 tag:TEXCOORD0;};
   struct View {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float style:TEXCOORD2;};
   View vert(Vertex v){
    View o;o.pos=UnityObjectToClipPos(v.v);o.p=mul(unity_ObjectToWorld,v.v).xyz;
    o.n=UnityObjectToWorldNormal(v.n);o.style=v.tag.x;return o;
   }
   float4 frag(View i):SV_Target{
    float3 v=normalize(_WorldSpaceCameraPos-i.p),r=reflect(-v,i.n);
    float f=pow(1.-saturate(abs(dot(v,i.n))),3.);
    float2 street=float2(i.p.z+r.z*8./max(.38,abs(r.x)),i.p.y+r.y*8.);
    float2 q=street*float2(.58,.33);
    float2 edge=abs(frac(q)-.5);
    float bars=smoothstep(.422,.472,edge.y)+.65*smoothstep(.453,.5,edge.x);
    float roof=smoothstep(8.,8.17,street.y+1.6*sin(floor(street.x*.091)*17.13));
    float3 cloud=lerp(float3(.77,.884,.91),float3(.147,.369,.49),saturate(1.4*r.y));
    float3 reflected=lerp(float3(.13,.255,.302)+.24*bars,cloud,roof);
    float3 tint=i.style<100.?float3(.107,.448,.5):float3(.225,.357,.373);
    float alpha=.32+.47*f+.12*roof;
    return float4(lerp(tint,reflected,.52+.45*f),alpha);
   }
   ENDCG
  }
 }
}
