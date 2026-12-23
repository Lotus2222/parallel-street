Shader "Lane/Smalt"{
 Properties{ _MainTex("First light",2D)="white"{} }
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Pass{
   Cull Off
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   sampler2D _MainTex;
   struct vx{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 world:TEXCOORD1;};
   vx vert(appdata_base v){
    vx a;a.pos=UnityObjectToClipPos(v.vertex);
    a.uv=v.texcoord.xy; a.world=mul(unity_ObjectToWorld,v.vertex).xyz;return a;
   }
   float4 frag(vx i):SV_Target{
    float2 uv=i.uv;
    float3 c=tex2D(_MainTex,uv).rgb;
    float3 e=normalize(_WorldSpaceCameraPos-i.world);
    float3 light=lerp(float3(.743,.658,.728),float3(.949,.821,.906),uv.y);
    float2 seam=abs(frac(uv*float2(4,6)+.5)-.5);
    float contact=min(min(uv.x,1-uv.x),min(uv.y,1-uv.y));
    light*=.79+.21*smoothstep(0.,.023,contact);
    float tile=dot(c,float3(.3,.63,.07));
    float sheen=pow(saturate(1.+e.z),3.)+.057*saturate((tile-.23)*1.96);
    c=c*light+float3(.278,.319,.582)*(.124+sheen);
    c*=1.-.098*(1.-smoothstep(0.,.004,min(seam.x,seam.y)));
    return float4(c,1);
   }
   ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
