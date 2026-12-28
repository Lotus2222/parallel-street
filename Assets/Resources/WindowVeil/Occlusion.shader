Shader "Lane/Anchor/Contact" {
 SubShader {
 Tags {"Queue"="Transparent-90" "RenderType"="Transparent"}
 Pass {
 Cull Off ZWrite Off ZTest LEqual Offset -1,-1
 Blend SrcAlpha OneMinusSrcAlpha
 CGPROGRAM
 #include "UnityCG.cginc"
 #pragma vertex vert
 #pragma fragment frag
 float4 _ReleaseSphere,_ReleaseBand;
 struct output {float4 pos:SV_POSITION;float a:TEXCOORD0;float3 world:TEXCOORD1;};
 output vert(float4 p:POSITION,float4 c:COLOR){output o;o.pos=UnityObjectToClipPos(p);o.a=c.a;o.world=mul(unity_ObjectToWorld,p).xyz;return o;}
 float4 frag(output i):SV_Target{
    float a=i.a*i.a;
    if(_ReleaseSphere.w>0.){
        float gap=distance(i.world,_ReleaseSphere.xyz)-_ReleaseSphere.w;
        a*=smoothstep(-.56,.44,(_ReleaseBand.x+_ReleaseBand.y*gap)*_ReleaseBand.z);
    }
    return float4(.016,.014,.024,a);
 }
 ENDCG
 }
 }
}
