Shader "Street/Clockwork" {
 Properties {
  _MainTex("Enamel and leather",2D)="white"{}
  _Metal("Metal and polish",2D)="black"{}
  [Normal] _BumpMap("Tool marks",2D)="bump"{}
  _Lens("Glass",Color)=(1,.7,.3,1)
  _Pulse("Light, aperture",Vector)=(.3,1,0,0)
  _Weather("Sand, dead eye, socket, contacts",Vector)=(0,0,0,0)
 }
 SubShader {
  Tags {"Queue"="Geometry" "RenderType"="Opaque"}
  Pass {
   Tags {"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fwdbase nolightmap nodynlightmap novertexlight
   #include "UnityCG.cginc"
   #include "AutoLight.cginc"
   struct Pixel {
     float4 pos:SV_POSITION;
     float3 world:TEXCOORD0;float3 normal:TEXCOORD1;
     float4 tangent:TEXCOORD2;float4 uv:TEXCOORD3;
     SHADOW_COORDS(4)
     half4 tint:COLOR;
   };
   sampler2D _MainTex,_Metal,_BumpMap;
   half4 _Pulse,_Lens,_Weather;
   Pixel vert(appdata_full v){
     Pixel o;
     o.pos=UnityObjectToClipPos(v.vertex);
     o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
     o.normal=UnityObjectToWorldNormal(v.normal);
     o.tangent=float4(UnityObjectToWorldDir(v.tangent.xyz),v.tangent.w*unity_WorldTransformParams.w);
     o.uv=float4(v.texcoord.xy,v.texcoord1.xy);
     o.tint=v.color;
     TRANSFER_SHADOW(o)
     return o;
   }
   float lightBox(float3 r,float3 dir,float sharpness){
     return pow(saturate(dot(r,normalize(dir))),sharpness);
   }
   half4 frag(Pixel i):SV_Target{
     float2 uv=i.uv.xy;
     if(_Weather.z>.5){
       float3 N=normalize(i.normal),V=normalize(_WorldSpaceCameraPos-i.world);
       float3 L=normalize(_WorldSpaceLightPos0.xyz);
       float3 metal=i.tint.rgb*(.53+.67*saturate(dot(N,L))*SHADOW_ATTENUATION(i));
       metal+=.36*pow(saturate(dot(reflect(-V,N),L)),19);
       metal+=.12*pow(1-saturate(dot(V,N)),3);
       metal+=i.tint.rgb*(1-i.tint.a)*2.9*_Weather.w;
       return half4(metal,1);
     }
     float3 base=tex2D(_MainTex,uv).rgb;
     float4 m=tex2D(_Metal,uv);
     float3 n=normalize(i.normal),t=normalize(i.tangent.xyz);
     float3 detail=UnpackNormal(tex2D(_BumpMap,uv));
     n=normalize(n*detail.z+.78*(detail.x*t+detail.y*cross(n,t)*i.tangent.w));
     float3 l=normalize(_WorldSpaceLightPos0.xyz),v=normalize(_WorldSpaceCameraPos-i.world);
     float3 r=reflect(-v,n);
     float light=SHADOW_ATTENUATION(i);
     float ndl=saturate(dot(n,l))*(.14+.86*light);
     float sky=saturate(.47+n.y*.5);
     float metal=saturate(m.r*1.45);
     float rim=pow(1-saturate(dot(v,n)),3);
     float3 tint=lerp(float3(.51,.42,.34),float3(.72,.78,.86),sky);
     float3 col=base*(tint+float3(.49,.42,.32)*ndl+.075*saturate(dot(n,v)));
     float3 warm=float3(1,.77,.44),cool=float3(.59,.79,1);
     float3 refl=cool*lightBox(r,float3(.36,.77,.5),14)
               +warm*lightBox(r,float3(-.78,.24,-.45),24)
               +cool*.72*lightBox(r,float3(.68,.31,-.66),11);
     col+=(.055+metal*.32)*(.6+.8*m.a)*refl;
     col+=warm*lightBox(r,l,lerp(16,82,m.a))*light*(.12+.45*metal);
     col+=cool*(.055+metal*.145)*rim;
     // A reflective iris set into the original painted monocle. Its lamp
     // contracts briefly on each valve stroke and shutters between glances.
     float2 q=i.uv.zw;
     float d=length(q);
     if(_Weather.x>0){
       float grain=frac(sin(dot(floor(uv*836),float2(15.49,77.89)))*1921.43);
       float coat=saturate(.31+.54*n.y+.28*(grain-.5)+detail.x*.61+detail.y*.83);
       col=lerp(col*(1-.26*_Weather.x),float3(.66,.5,.32)*(.66+.3*grain),coat*_Weather.x);
     }
     col*=1-.89*_Weather.y*(1-smoothstep(.79,1.16,d));
     float iris=(1-smoothstep(.76,.95,d))*(1-smoothstep(_Pulse.y,_Pulse.y+.09,abs(q.y)));
     float ring=1-smoothstep(.035,.115,abs(d-.61));
     float spot=1-smoothstep(.06,.20,length(q-float2(-.16,.21)));
     col+=iris*(_Lens.rgb*(_Pulse.x*(.26+.69*ring+.63*(1-smoothstep(.06,.36,d))))+.36*spot);
     return half4(col,1);
   }
   ENDCG
  }
  Pass {
   Tags {"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vs
   #pragma fragment ps
   #pragma multi_compile_shadowcaster
   #include "UnityCG.cginc"
   struct Cast {V2F_SHADOW_CASTER;};
   Cast vs(appdata_base v){Cast o;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 ps(Cast i):SV_Target {SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
