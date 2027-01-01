Shader "Lane/PlainMist" {
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass{
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   struct a{float4 pos:POSITION; float2 uv:TEXCOORD0;float4 col:COLOR;};
   struct o{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;float3 p:TEXCOORD1;};
   o vert(a i){
    o j;j.uv=i.uv;j.col=i.col;
    i.pos.x+=i.uv.y*3.*sin(_Time.y*.16+i.pos.y*.068);
    j.p=mul(unity_ObjectToWorld,i.pos).xyz;j.pos=UnityObjectToClipPos(i.pos);return j;
   }
   float h(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.z)*a.y);}
   float n(float2 p){
    float2 a=floor(p),f=frac(p);f=f*f*(3.-2.*f);
    return lerp(lerp(h(a),h(a+float2(1,0)),f.x),lerp(h(a+float2(0,1)),h(a+1),f.x),f.y);
   }
   float4 frag(o j):SV_Target{
    float2 p=j.p.xy*.103-_Time.y*float2(.042,.152);
    float gas=.55*n(p)+.29*n(p*2.3)+.16*n(p*5.2);
    float u=abs(j.uv.x-.5)*2.;
    float f=(1.-smoothstep(.08,.99,u))*smoothstep(.005,.07,j.uv.y)*(1.-smoothstep(.34,.99,j.uv.y));
    return float4(j.col.rgb*(.69+.13*gas),j.col.a*f*(.56+.97*gas));
   }
   ENDCG
  }
 }
}