Shader "Street/EARTH-1 glove projection" {
 Properties {
    _MainTex ("Glove", 2D) = "white" {}
 }
 SubShader {
    Tags { "RenderType"="Opaque" "Queue"="Geometry+2" "DisableBatching"="True" }
    Cull Off
    CGINCLUDE
    #include "UnityCG.cginc"
    struct InputGlove {
        float4 vertex:POSITION;
        float3 normal:NORMAL;
        float2 uv:TEXCOORD0;
        float4 bone:TEXCOORD1;
    };
    float4x4 _Joint[64];
    float3 _LeftShift, _RightShift;
    float _RightRoot;
    sampler2D _MainTex;
    void articulate(inout InputGlove v){
        uint2 index=(uint2)round(v.bone.xy*255.);
        float4x4 joint=lerp(_Joint[index.x],_Joint[index.y],v.bone.z);
        v.vertex=mul(joint,v.vertex);
        v.vertex.xyz+=index.x<_RightRoot?_LeftShift:_RightShift;
        v.normal=mul((float3x3)joint,v.normal);
    }
    ENDCG
    Pass {
        Tags { "LightMode"="ForwardBase" }
        CGPROGRAM
        #pragma target 4.0
        #pragma vertex glove
        #pragma fragment shade
        struct Pixel { float4 clip:SV_POSITION;float3 normal:TEXCOORD0;float2 uv:TEXCOORD1; };
        Pixel glove(InputGlove v){
            articulate(v);
            Pixel o;
            o.clip=UnityObjectToClipPos(v.vertex);
            o.normal=UnityObjectToWorldNormal(v.normal);
            o.uv=v.uv-float2(10,0);
            return o;
        }
        half4 shade(Pixel i):SV_Target{
            half3 n=normalize(i.normal);
            half3 light=normalize(_WorldSpaceLightPos0.xyz+float3(-.17,.38,.12));
            half3 ink=tex2D(_MainTex,i.uv).rgb;
            half trim=smoothstep(.08,.35,ink.r-ink.b);
            return half4(ink*lerp(1.25,1.,trim)*(.62+.15*n.y+.48*saturate(dot(n,light))),1.);
        }
        ENDCG
    }
    Pass {
        Tags { "LightMode"="ShadowCaster" }
        CGPROGRAM
        #pragma target 4.0
        #pragma vertex cast
        #pragma fragment depth
        #pragma multi_compile_shadowcaster
        struct CastGlove { V2F_SHADOW_CASTER; };
        CastGlove cast(InputGlove v){
            articulate(v);
            CastGlove o;
            TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
            return o;
        }
        float4 depth(CastGlove i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
        ENDCG
    }
 }
}
