Shader "Hidden/SunshowerDepth" {
 SubShader {
  Cull Off
  Pass {
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   #include "ShowerLeaves.cginc"
   float4x4 _ShowerProject;
   struct Output{float4 pos:SV_POSITION;float2 kind:TEXCOORD0;float d:TEXCOORD1;float3 world:TEXCOORD2;};
   Output vert(SSVertex v){
      Output o;o.pos=UnityObjectToClipPos(v.vertex);
      o.d=mul(_ShowerProject,mul(unity_ObjectToWorld,v.vertex)).z;
      o.kind=v.kind;
      o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
      return o;
   }
   float frag(Output i):SV_Target{
      // Resolve the dense, distant forest as diffuse transmission. In the
      // near grove, boughs cast through their individual needle clusters.
      clip(10.8-abs(i.world.x));
      float h=i.world.y+i.world.z*.072;
      clip(17.-h);
      if(i.kind.x>505.7&&i.kind.x<509.7)clip(ssLeaf(i.kind)-1.046);
      return i.d;
   }
   ENDCG
  }
 }
}
