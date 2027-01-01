Shader "Street/Respirator" {
 Properties{
   [HideInInspector] _EyeLegs("Legs",Float)=0
   [HideInInspector] _MirrorBody("Body",Float)=0
   [HideInInspector] _Studio("Studio",Float)=0
   [HideInInspector] _Filament("Filament",Float)=0
   _MainTex("Base",2D)="white"{}
   [Normal] _BumpMap("Normals",2D)="bump"{}
   _Metal("Metal & smoothness",2D)="black"{}
 }
 SubShader {
 Tags {"RenderType"="Opaque" "Queue"="Geometry+2"}
 // The road and the oblique tank mirrors have opposite winding conventions.
 Cull Off
 CGINCLUDE
 #include "UnityCG.cginc"
 #include "Lighting.cginc"
 struct Vert { float4 vertex:POSITION; float3 normal:NORMAL; float4 tangent:TANGENT; float2 uv:TEXCOORD0; };
 struct Pixel { float4 clip:SV_POSITION; float3 n:TEXCOORD0; float3 toEye:TEXCOORD1; float2 uv:TEXCOORD2; float4 t:TEXCOORD3; float4 lightDir:TEXCOORD4; };
 sampler2D _MainTex,_BumpMap,_Metal;
 float4x4 _Grip;
 float4 _Framing,_StreetClimate,_GripClimate,_GripSun,_GripSky,_GripKey;
 half _MirrorBody, _Studio, _Filament, _EyeLegs, _Rainport;
 float softbox(float3 ray,float3 axis,float focus) {
    return pow(saturate(dot(ray,normalize(axis))),focus);
 }
 half4 finishMask(Pixel i):SV_Target{
   half3 tint=tex2D(_MainTex,i.uv).rgb;
   half4 map=tex2D(_Metal,i.uv);
   float3 n=normalize(i.n),t=normalize(i.t.xyz),b=cross(n,t)*i.t.w;
   float3 detail=UnpackNormal(tex2D(_BumpMap,i.uv));
   n=normalize(n*detail.z+t*detail.x+b*detail.y);
   float3 v=normalize(i.toEye), l=normalize(i.lightDir.xyz+.0001);
   // Preserve the dark cloth and warm skin. The albedo's blue-grey
   // lacquer and the hardware have different specular widths.
   float steel=smoothstep(.006,.045,tint.b-tint.r)*smoothstep(.095,.28,tint.b);
   float metal=saturate(max(steel*.84,map.r*1.46));
   float smooth=saturate(.16+.65*map.a+.18*metal);
   float3 r=reflect(-v,n);
   float rim=pow(1.-saturate(abs(dot(n,v))),3.);
   float3 key=normalize(lerp(l,float3(.64,.86,.56),_Studio));
   float ndl=saturate(dot(n,key));
   float sky=saturate(.5+.5*n.y);
   float3 base=tint*(.49+.31*sky+.49*ndl);
   float strength=lerp(.48,1.,_Studio);
   float3 upper=float3(.77,.88,1.)*softbox(r,float3(.36,.82,.56),lerp(7.,29.,smooth));
   float3 strip=float3(1.,.85,.64)*softbox(r,float3(-.85,.35,.18),lerp(11.,46.,smooth));
   float3 edgeLight=float3(.56,.75,1.)*softbox(r,float3(.49,.4,-.85),14.);
   float3 env=upper*.63+strip*.77+edgeLight*.79;
   base+=env*strength*(.092+metal*.69+map.r*.27)*(.61+.54*smooth);
   base+=float3(.89,.93,1.)*pow(saturate(dot(n,normalize(v+key))),lerp(24.,140.,smooth))*(.051+.31*metal);
   base+=float3(.66,.82,1.)*(.064+.21*metal)*rim*strength;
   base+=_Studio*float3(.40,.53,.82)*pow(saturate(dot(n,normalize(float3(-.9,.39,-.62)))),4.)*(.14+.21*metal);
   // Pick out the hot amber winding, leaving the bronze casing unlit.
   float coil=smoothstep(.43,.92,tint.r)*smoothstep(.17,.54,tint.g)*(1-smoothstep(.33,.72,tint.b));
   base+=_Filament*coil*float3(.74,.36,.085);
   if(_StreetClimate.w>.5&&_Studio<.5){
      float grip=i.lightDir.w;
      float4 climate=lerp(_StreetClimate,_GripClimate,grip);
      float3 fill=lerp(float3(.90,.93,1.),_GripSky.rgb,grip);
      float3 sun=lerp(_LightColor0.rgb,_GripKey.rgb,grip);
      base*=.19+.53*fill+(.16+.28*ndl)*sun;
      base*=1-.13*climate.z;
      base+=climate.z*(.046*pow(max(0.,r.y),3.)+.067*rim);
      base+=grip*_GripSun.w*float3(.46,.6,.82)*sky;
      float y=dot(base,float3(.272,.63,.098));
      float plate=lerp(y,smoothstep(.03,.85,y),.48);
      base=lerp(base,lerp(float3(.056,.045,.092),float3(.942,.902,.724),plate),climate.y*.92);
      if(climate.x>.001){
         float d=saturate((y-.39)*1.145+.395);
         d=lerp(d,d*d*(3-2*d),.31);
         float3 emulsion=frac(float3(i.clip.xy,floor(_Time.y*24.))*.1031);
         emulsion+=dot(emulsion,emulsion.yzx+33.33);
         float grain=frac((emulsion.x+emulsion.y)*emulsion.z)-.5;
         float2 uv=i.clip.xy/_ScreenParams.xy-.5;
         float grey=(.026+.962*d+grain*(.013+.128*d*(1-d)))*(1-.165*dot(uv,uv));
         base=lerp(base,grey.xxx,climate.x);
      }
   }
   base*=lerp(1.,lerp(float3(.92,.94,.97),float3(.55,.66,.79),_Rainport),_EyeLegs);
   return half4(base,1.-_MirrorBody);
 }
 ENDCG
 Pass {
 Tags {"LightMode"="ForwardBase"}
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex street
 #pragma fragment finishMask
 Pixel street(Vert v){
   Pixel o;
   o.clip=UnityObjectToClipPos(v.vertex);
   o.n=UnityObjectToWorldNormal(v.normal);
   o.t=float4(UnityObjectToWorldDir(v.tangent.xyz),v.tangent.w*unity_WorldTransformParams.w);
   o.toEye=WorldSpaceViewDir(v.vertex);o.uv=v.uv;
   o.lightDir=float4(_WorldSpaceLightPos0.xyz+float3(-.17,.38,.12),0);
   return o;
 }
 ENDCG
 }
 Pass {
 Tags {"LightMode"="RespiratorGrip"}
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex grip
 #pragma fragment finishMask
 Pixel grip(Vert v){
   Pixel o;
   float3 p=mul(_Grip,v.vertex).xyz;
   float d=94.-p.z;
   float z=max(.01,(d-45.)*.052);
   #if defined(UNITY_REVERSED_Z)
    z=d-z;
   #endif
   o.clip=float4(p.xy*float2(_Framing.x,_ProjectionParams.x)*_Framing.y,z,d);
   o.toEye=float3(0,0,94)-p;
   o.n=mul((float3x3)_Grip,v.normal);
   o.t=float4(mul((float3x3)_Grip,v.tangent.xyz),v.tangent.w);
   o.uv=v.uv;o.lightDir=float4(_GripSun.xyz,1);
   return o;
 }
 ENDCG
 }
 Pass {
 Tags {"LightMode"="ShadowCaster"}
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex shadowVert
 #pragma fragment shadowFrag
 #pragma multi_compile_shadowcaster
 struct Cast { V2F_SHADOW_CASTER; };
 Cast shadowVert(Vert v){Cast o;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
 float4 shadowFrag(Cast i):SV_Target {SHADOW_CASTER_FRAGMENT(i)}
 ENDCG
 }
 Pass {
 Tags {"LightMode"="EquipmentPortrait"}
 CGPROGRAM
 #pragma target 3.5
 #pragma vertex portrait
 #pragma fragment finishMask
 float4x4 _Portrait;
 Pixel portrait(Vert v){
   Pixel o;
   float4 p=mul(unity_ObjectToWorld,v.vertex);
   o.clip=mul(_Portrait,p);o.toEye=-p.xyz;
   o.n=UnityObjectToWorldNormal(v.normal);
   o.t=float4(UnityObjectToWorldDir(v.tangent.xyz),v.tangent.w);
   o.uv=v.uv;o.lightDir=float4(.64,.86,.56,0);
   return o;
 }
 ENDCG
 }
 }
}
