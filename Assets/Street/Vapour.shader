Shader "Lane/Vapour" {
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Blend SrcAlpha OneMinusSrcAlpha
  Cull Off ZWrite Off
  Pass{
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   float _Season;
   float4 _Front303,_Clock303;
   struct data{float4 vertex:POSITION;float3 plume:NORMAL;float2 uv:TEXCOORD0;float4 color:COLOR;};
   struct v2f{float4 pos:SV_POSITION;float3 q:TEXCOORD0;float4 col:COLOR;};
   float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
   float noise(float2 p){
    float2 a=floor(p),b=frac(p);b=b*b*(3.-2.*b);
    return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);
   }
   v2f vert(data v){
    v2f o;
    float2 corner=float2(v.uv.x==1||v.uv.x==2?1:-1,v.uv.x>1?1:-1);
    bool milano=abs(_Season-16.)<.25;
    float t=frac((milano?_Clock303.x:_Time.y)/v.plume.z+v.uv.y);
    float seed=v.uv.y*39.72+v.vertex.z;
    float w=v.plume.x*(.124+1.36*t);
    float3 p=v.vertex.xyz;
    p+=float3(w*(.43*sin(seed+5.*t)+2.36*t),v.plume.y*(t+t*(1.-t)*.6),.28*w*cos(seed+t*4.26));
    if(milano){
      p.x+=v.plume.y*t*t*_Front303.y*1.24;
      p.y-=v.plume.y*t*t*_Front303.y*.454;
      p.z+=w*t*_Front303.y*.32;
      float gap=1.-smoothstep(6.,15.,abs(p.x-.455*p.y-.31*(p.z-.853*p.y-94.)-_Front303.z));
      v.color.rgb=lerp(v.color.rgb,float3(.653,.744,.773),_Front303.x*(1.-gap));
      v.color.rgb+=_Front303.w*float3(.132,.082,.014);
    }
    float3 q=UnityObjectToViewPos(p);
    q.xy+=corner*w;
    o.pos=mul(UNITY_MATRIX_P,float4(q,1));
    o.q=float3(corner,seed);
    o.col=float4(v.color.rgb,v.color.a*sin(3.14159*t)*saturate(-q.z*.54));
    return o;
   }
   float4 frag(v2f i):SV_Target{
    float2 q=i.q.xy*2.41+i.q.z+(abs(_Season-16.)<.25?_Clock303.x:_Time.y)*float2(-.178,.297);
    float f=noise(q)*.507+noise(q*2.17)*.294+noise(q*4.283)*.153+noise(q*8.61)*.046;
    float opacity=saturate((.75-dot(i.q.xy,i.q.xy)+1.119*(f-.5))*1.07);
    return float4(i.col.rgb*(.92+.143*f),opacity*opacity*i.col.a);
   }
   ENDCG
  }
 }
}
