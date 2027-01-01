Shader "Street/Personal effects" {
 SubShader {
 Tags {"RenderType"="Opaque" "Queue"="Geometry+2"}
 Pass {
 Tags {"LightMode"="ForwardBase"}
 Cull Off
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fwdbase
 #include "UnityCG.cginc"
 #include "Lighting.cginc"
 #include "AutoLight.cginc"
 #include "Assets/Street/SidearmSurface.cginc"
 float _Film,_Wet;
 struct Vin {float4 vertex:POSITION;float3 n:NORMAL;float4 color:COLOR;float2 uv:TEXCOORD0;};
 struct Data {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 p:TEXCOORD1;float4 c:COLOR;float3 xyz:TEXCOORD3;float2 uv:TEXCOORD4;SHADOW_COORDS(2)};
 Data vert(Vin v){
    Data o;o.pos=UnityObjectToClipPos(v.vertex);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.n=UnityObjectToWorldNormal(v.n);o.c=v.color;o.xyz=v.vertex.xyz;o.uv=v.uv;TRANSFER_SHADOW(o)
    return o;
 }
 half4 frag(Data i):SV_Target{
    float3 n=normalize(i.n),v=normalize(_WorldSpaceCameraPos-i.p),l=normalize(_WorldSpaceLightPos0.xyz);
    float lit=SHADOW_ATTENUATION(i)*saturate(dot(n,l));
    float3 sky=.38+.2*saturate(n.y)+.14*_LightColor0.rgb;
    float edge=pow(1.-saturate(abs(dot(n,v))),4);
    float spec=pow(saturate(dot(n,normalize(l+v))),52.);
    float3 base=fieldFinish(i.c.rgb,i.uv,i.xyz,i.c.a);
    float3 color=base*(sky+.49*lit*_LightColor0.rgb)+i.c.a*(.32*spec+.18*edge+.074*max(0.,n.y));
    color=burnish(color,base,i.xyz,n,reflect(-v,n),sky,_LightColor0.rgb,sky,i.c.a,_Wet);
    color*=1-.13*_Wet;
    color+=.046*_Wet*pow(max(0.,reflect(-v,n).y),3.);
    color=lerp(color,dot(color,float3(.28,.6,.12)).xxx,_Film);
    return half4(color,1);
 }
 ENDCG
 }
 UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
