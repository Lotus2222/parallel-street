Shader "Lane/ArlesHalo" {
 SubShader {
   Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "DisableBatching"="True"}
   Cull Off ZWrite Off ZTest LEqual
   Blend One OneMinusSrcAlpha
   Pass {
     CGPROGRAM
     #pragma target 4.0
     #pragma vertex vert
     #pragma fragment frag
     #include "UnityCG.cginc"
     #include "GridLight.cginc"
     #include "ArlesLight.cginc"
     struct Source {float4 vertex:POSITION;float4 corner:COLOR;float2 kind:TEXCOORD0;};
     struct Paint {float4 pos:SV_POSITION;float2 d:TEXCOORD0;float3 lamp:TEXCOORD1;};
     Paint vert(Source v){
        Paint o;
        o.d=2.*v.corner.rg-1.;
        float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
        p.xy-=o.d*.002;
        float radius=abs(v.kind.y);
        bool free=v.kind.y>0.;
        float3 drift=lanternDrift(p.xz);
        float power=Fixture(p);
        if(free)p.xz+=drift.xy*float2(.035,.022)*.455;
        float3 camera=mul(UNITY_MATRIX_V,float4(p,1)).xyz;
        camera.xy+=o.d*radius;
        o.pos=mul(UNITY_MATRIX_P,float4(camera,1));
        o.lamp=float3(dot(p.xz,float2(1.43,.87)),power*smoothstep(.5,1.55,-camera.z),
                      p.z>70.?2.:free?1.:0.);
        return o;
     }
     float4 frag(Paint i):SV_Target{
        float r=length(i.d);
        float3 brush=lightOrbit(i.d,i.lamp.x,.235+.042*cos(i.lamp.x));
        float veil=smoothstep(.135,.34,r)*(1.-smoothstep(.37,.99,r));
        float3 lemon=lerp(float3(.99,.43,.18),float3(1.,.95,.53),saturate(.26+brush.y));
        float3 border=lerp(float3(.41,.41,.73),float3(.94,.53,.45),brush.y);
        float3 warm=lerp(lemon,border,smoothstep(.45,.94,r));
        float alpha=(.045+.45*brush.x)*veil;
        alpha*=i.lamp.y*(i.lamp.z>1.5?1.45:i.lamp.z>.5?1.11:.85);
        return float4(warm*(1.+brush.z*.44)*alpha,alpha);
     }
     ENDCG
   }
 }
}