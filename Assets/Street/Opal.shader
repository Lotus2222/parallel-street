Shader "Lane/Opal" {
 SubShader {
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  struct MeshData {float4 vertex:POSITION;float3 normal:NORMAL;fixed4 color:COLOR;float2 kind:TEXCOORD0;};
  void wind(inout MeshData v){
    if(v.kind.x>=410. && v.kind.x<415.){
        float phase=unity_ObjectToWorld[0][3]*.17+_Time.y*.21;
        v.vertex.xyz+=float3(1.63*sin(.39*phase),.54*cos(phase),.32*sin(phase));
    }
  }
  ENDCG
  Pass{
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "AutoLight.cginc"
   struct v2f {float4 pos:SV_POSITION;float3 wp:TEXCOORD0;float3 n:TEXCOORD1;float4 col:COLOR;float2 kind:TEXCOORD2;SHADOW_COORDS(3)};
   v2f vert(MeshData v){
     wind(v);v2f o;o.pos=UnityObjectToClipPos(v.vertex);
     o.wp=mul(unity_ObjectToWorld,v.vertex).xyz;o.col=v.color;o.kind=v.kind;
     o.n=UnityObjectToWorldNormal(v.normal);
     TRANSFER_SHADOW(o);return o;
   }
   float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
   float n(float2 p){float2 u=floor(p),f=frac(p);f=f*f*(3.-2.*f);
     return lerp(lerp(hash(u),hash(u+float2(1,0)),f.x),lerp(hash(u+float2(0,1)),hash(u+1),f.x),f.y);}
   float trace(float u,float w){
     float a=max(fwidth(u),.00001);
     return (1.-smoothstep(w-a*.45,w+a*.55,abs(frac(u+.5)-.5)))*(1.-smoothstep(.25,.63,a));
   }
   float stamp(float u,float radius,float w){
     float a=max(.00001,fwidth(u));
     return 1.-smoothstep(w-.47*a,w+.47*a,abs(u-radius));
   }
   float3 etch(float3 colour,float coverage){return lerp(colour,float3(.189,.217,.32),saturate(coverage));}
   float4 frag(v2f i):SV_Target{
     float3 p=i.wp,raw=i.col.xyz;
     float3 view=_WorldSpaceCameraPos-p;
     float dist=max(.012,length(view));
     float3 E=view/dist,N=normalize(i.n);
     if(dot(N,E)<0.)N=-N;
     float3 L=normalize(_WorldSpaceLightPos0.xyz);
     float3 R=reflect(-E,N);
     float sun=SHADOW_ATTENUATION(i);
     int k=(int)(i.kind.x+.2);
     if(k>=410 && k<415)k-=10;
     float2 uv=abs(N.y)>.62?p.xz:float2(abs(N.x)>.68?p.z:p.x,p.y);
     float nd=dot(N,L);
     float grain=n(uv*13.)-.5;
     float fade=1.-smoothstep(6.,30.,dist);
     float bright=smoothstep(.008,.055,nd);
     float3 c=raw;
     float under=0.;
     if(k==420){
       float ripple=p.z*1.09+p.x*.79+.71*sin(p.x*.39+p.z*.54)+.13*n(p.xz*1.22);
       float sand=n(p.xz*.113)+.25*n(p.xz*.39);
       float3 coral=float3(.962,.551,.392);
       float3 butter=float3(1.,.854,.588);
       float ridge=.6*sand+.57*nd;
       c=lerp(coral,butter,smoothstep(.216,.99,ridge));
       float bed=smoothstep(.24,.48,sand)*(1.-smoothstep(.59,.81,sand));
       c+=.051*trace(ripple,.044)*fade*bed;
       c-=.053*trace(ripple+.083,.026)*fade*bed;
       c-=.123*smoothstep(.91,.97,n(p.xz*8.11))*fade;
       c+=.039*grain*fade;
       float a=abs(p.x),z=p.z;
       // The exposed entry stone grows out of the same triangular bed as the sand.
       // The etched lines end at the chipped edge of each stone.
       float margin=max(a-2.94,max(z-52.,-14.-z));
       float beach=smoothstep(-.163,.049,margin+.24*(n(p.xz*2.4)-.6)+.118*sin(2.8*z)
           +.87*smoothstep(.38,.89,n(p.xz*.84))+.243*sin(1.26*z));
       float2 st=p.xz*float2(.318,.625);
       float slab=hash(floor(st+.5))-.5;
       float3 rock=float3(.984,.825,.645)+slab*.034+grain*.02;
       float ink=max(trace(st.x+.5,.0026),trace(st.y+.5,.0045));
       float belt=stamp(a,1.872,.079);
       rock=lerp(rock,float3(.294,.684,.687),belt);
       ink=max(ink,stamp(a,1.701,.013)+stamp(a,2.036,.016));
       ink=max(ink,stamp(a,1.875,.066)*trace(z*2.5,.049));
       rock=lerp(rock,float3(.923,.439,.252),stamp(a,2.276,.087)*step(.42,frac(z*.625)));
       rock=etch(rock,ink*.648);
       if(z>=46.5){
           float2 at=p.xz-float2(0,49.72);
           float d=length(at),a0=atan2(at.y,at.x);
           float3 plate=lerp(float3(.406,.683,.673),float3(.72,.811,.703),.38+slab*.14+.023*grain);
           float cut=stamp(d,2.2,.034)+stamp(d,1.832,.048)+stamp(d,.742,.018)+stamp(d,.592,.034);
           cut+=trace(24.*a0/UNITY_PI,.045)*stamp(d,2.,.137);
           cut+=trace(4.*a0/UNITY_PI,.005)*stamp(d,1.28,.52);
           // Long and short halves of each pointer use separate enamel colours.
           float2 ray=abs(at);
           float u=max(ray.x,ray.y),v=min(ray.x,ray.y);
           float arrow=max(abs(u-.974)*.309+v-.209,.313-u);
           float aa=max(.002,fwidth(arrow));
           float3 tint=at.y>abs(at.x)?float3(.923,.325,.20):float3(.976,.886,.698);
           float side=u==ray.y?at.x*sign(at.y):-at.y*sign(at.x);
           tint=lerp(tint,float3(.208,.319,.448),.76*smoothstep(-aa,aa,side));
           plate=lerp(plate,tint,1.-smoothstep(-aa,aa,arrow));
           cut+=stamp(arrow,0.,.011)+stamp(d,1.73,.009);
           plate=lerp(plate,float3(1.,.751,.355),stamp(d,1.621,.061)+stamp(d,.332,.078));
           plate=lerp(plate,float3(.918,.325,.216),1.-smoothstep(.118,.135,d));
           rock=etch(plate,cut*.78+.34*ink);
       }
       c=lerp(rock,c,beach);
       under=1.;
     }else if(k==421){
       float level=p.y*.48+n(p.xz*.043)*.53;
       c=lerp(raw,float3(.835,.411,.303),.16*trace(level,.038)+.25*trace(level*.317,.04));
       c+=.024*grain;
       c-=.073*trace(level*2.14,.073)*smoothstep(.25,.61,n(p.xz*.173));
     }else if(k==422){
       return float4(lerp(raw,float3(1.,.831,.785),.536),1.);
     }else if(k==403||k==144){
       float3 glint=lerp(float3(.145,.355,.444),float3(.699,.914,.906),smoothstep(-.15,.32,R.y));
       c=lerp(raw,glint,k==144?.65:.275);
       if(k==144){
           float high=saturate((p.y+.072*p.z-1.04)*.7);
           c*=.76+.41*high;
           // Broad reflected dunes under a pair of thin, broken sky streaks.
           float horizon=R.y-.036+.028*sin(R.z*27.)+.052*sin(R.z*8.);
           float edge=max(.001,fwidth(horizon));
           c=lerp(c,float3(.968,.581,.389),.235*(1.-smoothstep(-edge,edge,horizon))*high);
           float stroke=R.y+.47*R.z;
           float marks=stamp(stroke,.376,.038)+.83*stamp(stroke,.454,.009);
           c+=float3(.235,.242,.219)*marks*(.37+.63*high);
           c+=float3(.136,.209,.173)*stamp(R.y,.178,.017)
             +float3(.087,.155,.132)*stamp(R.y,.252,.046);
       }
       c+=float3(.29,.24,.17)*smoothstep(.971,.991,dot(R,L));
     }else if(k==404){
       return float4(lerp(raw*.41,raw*1.12+.07,Fixture(p)),1.);
     }else{
       float ink=.069*trace(uv.x*9.1+uv.y*14.8,.039)*fade;
       c=etch(c,ink*(1.-bright));
       c+=grain*.022*fade;
     }
     // Narrow panel lips and silt streaks at the foot of the engine.
     if(k==400&&p.z>89.&&abs(N.y)<.62){
        float uvx=abs(N.x)>.8?p.z:p.x;
        float silt=n(float2(uvx*1.79,p.y*.053));
        c=lerp(c,float3(.964,.592,.331),smoothstep(.54,.89,silt)*.42*(1.-smoothstep(-5.,18.,p.y)));
        float joint=trace(p.y*.321,.011)*step(.53,n(p.xz*.13));
        c=etch(c,.43*joint);
     }
     float power=bright*smoothstep(.38,.62,sun);
     float3 warm=c*float3(1.061,1.036,.997)*(.915+.105*saturate(nd))+.011;
     float3 cold=c*float3(.586,.659,.817)+float3(.058,.077,.129);
     cold=lerp(cold,float3(.947,.609,.567),under*.387);
     // Print hatching breaks at the lit edge. Keep smooth glass and ink separate.
     float hatch=trace((uv.x*.52+uv.y)*14.+.083*grain,.055);
     float crosshatch=trace((uv.x*.37-uv.y)*16.,.048);
     float shadow=smoothstep(.06,.79,-nd);
     float paper=k==144?.17:k==403?.53:1.;
     cold=etch(cold,(hatch*.156+crosshatch*.132*shadow)*fade*paper);
     c=lerp(cold,warm,power);
     c=lerp(c,float3(.239,.205,.294),.34*(1.-smoothstep(.019,.077,dot(N,E)))*(1.-under));
     float3 air=lerp(float3(1.,.841,.764),float3(.786,.766,.928),smoothstep(80.,291.,dist));
     float mist=max(0.,dist-12.);
     float m=1.-exp(-mist*.00192-max(0.,mist-166.)*.0059);
     if(k==420||k==421)m+=.21*smoothstep(187.,412.,dist);
     return float4(lerp(c,air,saturate(m)),1);
   }
   ENDCG
  }
  Pass{
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   struct v2f {V2F_SHADOW_CASTER;};
   v2f vert(MeshData v){wind(v);v2f o;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(v2f i):SV_Target {SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
