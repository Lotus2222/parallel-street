Shader "Hidden/Street/Boot contact" {
 SubShader {
  Tags {"Queue"="Transparent-40" "RenderType"="Transparent" "DisableBatching"="True" "IgnoreProjector"="True"}
  Cull Off ZTest LEqual ZWrite Off ColorMask RGB
  Blend DstColor Zero
  Pass {
   CGPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
   float4 _PadHeels[2],_PadToes[2],_PadNormals[2];
   struct Interpolator {
       float4 pos:SV_POSITION;
       float4 screen:TEXCOORD0;
       float4 pad:TEXCOORD1;
       float3 axis:TEXCOORD2;
       float3 normal:TEXCOORD3;
       float3 ray:TEXCOORD4;
       float2 height:TEXCOORD5;
   };
   Interpolator vert(float4 v:POSITION){
       Interpolator o;
       int j=(int)v.z;
       float4 a=_PadHeels[j],b=_PadToes[j];
       float3 n=_PadNormals[j].xyz;
       float3 axis=normalize(b.xyz-a.xyz);
       float3 centre=.5*(a.xyz+b.xyz);
       float span=.5*length(b.xyz-a.xyz);
       float3 p=centre+cross(n,axis)*(.233*v.x)+axis*((span+.233)*v.y)+n*.012;
       o.pos=UnityWorldToClipPos(p);
       o.screen=ComputeScreenPos(o.pos);
       o.pad=float4(centre,span);
       o.axis=axis;
       o.normal=n;
       o.ray=p-_WorldSpaceCameraPos;
       o.height=float2(a.w,b.w);
       return o;
   }
   half4 frag(Interpolator i):SV_Target{
       // Use the opaque receiver's actual depth. Edges over an open step
       // or a drop have no receiver; geometry above the tread stays clean.
       float scene=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture,UNITY_PROJ_COORD(i.screen)));
       float3 delta=(_WorldSpaceCameraPos-i.pad.xyz)+i.ray*(scene/max(.001,i.screen.w));
       float off=dot(i.normal,delta);
       float receiver=smoothstep(-.042,-.012,off)*(1.-smoothstep(.003,.010,off));
       float along=dot(i.axis,delta);
       float across=dot(cross(i.normal,i.axis),delta);
       float t=saturate(.5+.5*along/max(.001,i.pad.w));
       float gap=lerp(i.height.x,i.height.y,t);
       float pressure=1.-smoothstep(.008,.115,gap);
       float radius=.061+.010*t-.008*sin(3.14159*t);
       float d=max(0.,length(float2(across,max(0.,abs(along)-i.pad.w)))-radius);
       float rim=d/(.024+.37*gap);
       float spread=d/(.064+.29*gap);
       float occlusion=receiver*pressure*(.255*exp2(-rim*rim)+.137*exp2(-spread*spread));
       return half4(1.-occlusion,1.-occlusion,1.-occlusion,1.);
   }
   ENDCG
  }
 }
}
