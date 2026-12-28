Shader "Lane/Tempera" {
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Cull Off
  Pass {
   Tags { "LightMode"="ForwardBase" }
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "UnityCG.cginc"
   #include "AutoLight.cginc"
   struct In { float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR; float2 kind:TEXCOORD0; };
   struct Surface { float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; float3 paint:COLOR; float kind:TEXCOORD2; SHADOW_COORDS(3) };
   Surface vert(In v){
      Surface o;
      o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
      o.pos=UnityObjectToClipPos(v.vertex);
      o.paint=v.color.rgb; o.kind=v.kind.x;
      o.n=UnityObjectToWorldNormal(v.normal);
      TRANSFER_SHADOW(o);
      return o;
   }
   float seeds(float2 p){
      float3 a=frac(p.xyx*float3(.1031,.1030,.0973)); a+=dot(a,a.yzx+33.33);
      return frac((a.x+a.y)*a.z);
   }
   float pigment(float2 p){
      float2 a=floor(p), f=frac(p);
      f=f*f*(3.-2.*f);
      return lerp(lerp(seeds(a),seeds(a+float2(1,0)),f.x),
                  lerp(seeds(a+float2(0,1)),seeds(a+1.),f.x),f.y);
   }
   // Fade details smaller than a pixel on receding faces.
   float fleck(float2 q){
      float footprint=max(length(ddx(q)),length(ddy(q)));
      return (pigment(q)-.5)*(1.-smoothstep(.28,.98,footprint));
   }
   float seam(float edge,float width){
      float d=max(.0003,fwidth(edge));
      return (1.-smoothstep(width,width+d,abs(frac(edge+.5)-.5)))*saturate(width*3./d);
   }
   float4 frag(Surface i, float facing:VFACE):SV_Target{
      float3 p=i.p, n=normalize(i.n)*(facing>0.?1.:-1.);
      float3 view=_WorldSpaceCameraPos-p;
      float dist=length(view);
      int k=(int)(i.kind+.5);
      if(k==5)discard;
      float3 c=i.paint;
      // The moving train, smoke, metalwork and clock retain untextured colour.
      float wash=0.;
      float3 L=normalize(_WorldSpaceLightPos0.xyz);
      float nd=dot(n,L);
      float sun=smoothstep(-.055,.142,nd);
      float cast=smoothstep(.29,.72,SHADOW_ATTENUATION(i));
      float light=sun*cast;
      bool foot=k==1||k==0||k==265;
      if(foot){
         if(k!=265){
            c=k==1?float3(.894,.578,.236):float3(.919,.649,.318)*(.88+.13*c.r);
            if(k==0&&abs(p.x)<2.34)c+=float3(.07,.083,.084);
            float2 uv=p.xz/float2(1.,2.4);
            float mortar=max(seam(uv.x,.0022),seam(uv.y,.0014));
            c*=1.-mortar*.115*(1.-smoothstep(3.,17.,dist));
            c+=.022*(seeds(floor(uv))-.5);
         }
         float2 slab=p.xz+float2(19.8,-7.4);
         wash=.023*fleck(slab*.53)+.016*fleck(slab*3.4)+.018*fleck(slab*25.);
      }else if(k==262){
         // Upright door panels have vertical grain confined to the joinery.
         float2 panel=float2(abs(n.z)>abs(n.x)?p.x:p.z,p.y);
         wash=.027*fleck(panel*float2(24.,1.7));
      }
      if(k==263||k==264||k==268){
         light=0.;
      }
      if(k==260||k==261||k==266){
         float2 face=abs(n.y)>.73?p.xz:abs(n.z)>abs(n.x)?p.xy:p.zy;
         float2 q=face+float2(8.34,-3.71)*(c.r-c.b);
         float dust=fleck(q*5.7);
         float height=p.y+.072*p.z;
         float ankle=(1.-smoothstep(-.11,.44,height+.24*dust))*(1.-step(52.,p.z));
         c*=1.-.15*ankle;
         float lime=step(.6,c.g);
         wash=(k==261)?.018*fleck(q*1.3)+.013*fleck(q*17.)
            :lerp(.044,.026,lime)*fleck(q*.63)+.018*dust+.012*fleck(q*35.);
      }
      float up=saturate(n.y);
      float warm=.10+.57*up+.25*n.x+.21*n.z;
      float3 bounce=float3(.064,.069,.081)+c*float3(.254,.257,.304);
      if(foot)bounce=float3(.061,.093,.107)+c*float3(.133,.157,.161);
      float3 bright=c*(.839+.175*saturate(nd)+.131*up);
      float3 result=lerp(bounce*(.84+.21*warm),bright,light);
      if(k==260&&n.x<-.9)result=lerp(result,c*float3(.41,.358,.323)+float3(.046,.035,.04),.72);
      if(k==263)result=c*(.67+.16*warm+.18*up);
      if(k==264)result=c*(.79+.15*n.y);
      if(k==268)result=c;
      if(k==267)result=c*(.743+.31*sun+.06*up);
      if(k==269)result=c*(.77+.18*saturate(nd)+.10*n.y);
      if(k==270)result=c*(.95+.054*saturate(nd));
      if(k==271)result=lerp(c*float3(.31,.34,.37)+.053,bright,sun);
      if(k==272)result=lerp(c*float3(.47,.45,.426)+.065,bright,sun);
      if(k==273)result=c*(.77+.24*saturate(nd));
      if(k==275)result=float3(.146,.137,.112);
      if(k==190||k==191||k==192||k==193||k==194||k==274){
         float rim=pow(saturate(1.-dot(n,view/dist)),3.);
         result=lerp(c*(.54+up*.18)+.034,c*(.69+.42*max(0.,nd)),light);
         result+=float3(.36,.31,.197)*rim*(k==191?.6:.26);
         if(k==190)result*=float3(.82,1.39,1.12);
      }
      if(k==4&&p.y+.072*p.z<.08)result=lerp(result,float3(.41,.282,.142),.23);
      // Uneven colour inside each plane, keeping the boundaries dry and legible.
      result+=float3(1.,.903,.728)*wash*(.34+.79*result);
      float haze=saturate((dist-30.)*.0011);
      if(k==269||k==270)haze*=.42;
      result=lerp(result,float3(.842,.651,.353),min(.34,haze));
      return float4(result,1.);
   }
   ENDCG
  }
  Pass {
   Tags { "LightMode"="ShadowCaster" }
   ZWrite On ZTest LEqual
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   #include "UnityCG.cginc"
   struct shadowOut { V2F_SHADOW_CASTER; float kind:TEXCOORD1; float3 reveal:TEXCOORD2; };
   shadowOut vert(appdata_base v){
     shadowOut o; o.reveal=mul(unity_ObjectToWorld,v.vertex).xyz; o.kind=v.texcoord.x;
     if(abs(v.texcoord.x-274.)<.01&&v.vertex.y>1.5&&unity_ObjectToWorld._m23>70.)o.kind=5.;
     TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
     return o;
   }
   float4 frag(shadowOut i):SV_Target {  if(abs(i.kind-5.)<.01)discard; SHADOW_CASTER_FRAGMENT(i) }
   ENDCG
  }
 }
}
