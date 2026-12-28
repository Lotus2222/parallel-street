Shader "Lane/Dinamo" {
 SubShader {
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  float4 _Front303,_Clock303,_Convogli303;
  struct MeshData {float4 vertex:POSITION;float3 normal:NORMAL;fixed4 color:COLOR;float2 kind:TEXCOORD0;};
  void sweep(inout MeshData v){
    if(v.kind.x==5.)v.vertex.xyz=float3(0,-98,0);
    if(v.kind.x==246.){
      float f=v.kind.y,w=_Front303.y,t=_Clock303.x+1.16*_Clock303.y;
      float curl=sin(t*3.52-abs(v.vertex.x)*2.7+v.vertex.z*.4);
      v.vertex.z+=f*((.17+.21*w)*curl+.079*sin(t*5.71+v.vertex.y*3.4)+w*.49);
      v.vertex.y+=f*w*(.32+.088*curl);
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
     sweep(v);v2f o;o.pos=UnityObjectToClipPos(v.vertex);
     o.wp=mul(unity_ObjectToWorld,v.vertex).xyz;o.col=v.color;o.kind=v.kind;
     o.n=UnityObjectToWorldNormal(v.normal);
     TRANSFER_SHADOW(o);return o;
   }
   float _Rainport,_LaneDusk,_Clockhaven,_Trio,_Aero,_Orbit,_Rime,_Season,_AirDay;
   sampler2D _DinamoPrint;
   float h(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
   float n(float2 p){float2 u=floor(p),f=frac(p);f=f*f*(3.-2.*f);
     return lerp(lerp(h(u),h(u+float2(1,0)),f.x),lerp(h(u+float2(0,1)),h(u+1),f.x),f.y);}
   #include "Finish.cginc"
   float lineAA(float u,float w){
     float t=abs(frac(u+.5)-.5);
     float a=max(fwidth(u),.0001);
     return (1.-smoothstep(w,w+a,t))*saturate(1.-1.8*a);
   }
   float4 frag(v2f i):SV_Target{
     float3 p=i.wp,raw=i.col.xyz;
     float3 v=_WorldSpaceCameraPos-p;
     float dist=max(.012,length(v));
     float3 E=v/dist,N=normalize(i.n);
     if(dot(N,E)<0.)N=-N;
     float3 L=normalize(_WorldSpaceLightPos0.xyz);
     float3 R=reflect(-E,N);
     float sun=SHADOW_ATTENUATION(i);
     float spec=saturate(dot(R,L));
     int k=(int)(i.kind.x+.2);
     float2 uv=abs(N.y)>.62?p.xz:float2(abs(N.x)>.68?p.z:p.x,p.y);
     float2 slab=uv*float2(.735,1.32);
     float grain=n(uv*4.1)-.5;
     float tooth=tex2D(_Aggregate,uv*.58).b-.5;
     float height=p.y+.072*p.z;
     // Parallel strokes in the light plane, common to platforms, flags and
     // passing cars. Each is anchored in world space and follows the sun.
     float2 field=p.xz-p.y*L.xz/max(.25,L.y);
     float front=_Front303.x,amber=_Front303.w;
     float plane=field.x-.31*(field.y-94.);
     float offset=plane-_Front303.z;
     float wave=1.-smoothstep(6.,15.,abs(offset));
     float echo=1.-smoothstep(1.,4.6,abs(offset+21.));
     float gap=saturate(wave+.72*echo);
     float lit=gap*front,cloud=front*(1.-gap);
     sun*=1.-cloud*.91;
     float up=N.y*.5+.5;
     float3 ambient=lerp(float3(.32,.305,.288),float3(.67,.794,.862),up);
     ambient*=lerp(1.,float3(.67,.762,.921),cloud);
     float3 dir=lerp(float3(.738,.558,.353),float3(1.03,.626,.248),amber)*saturate(dot(N,L))*sun;
     dir+=lit*float3(.361,.205,.067)*saturate(dot(N,L))*sun;
     float3 bounce=float3(.112,.069,.034)*(1.-smoothstep(.02,7.,height))*(1.-smoothstep(42.,62.,p.z));
     float3 c=0.;
     if(k==1||k==0&&N.y>.71&&height<.023){
       float road=(k==1);
       float2 s=p.xz*float2(road?1.65:1.31,road?2.41:1.42);
       s.x+=.5*floor(s.y);
       raw=road?float3(.737,.675,.563):float3(.812,.74,.604);
       float joint=max(lineAA(s.x,.006),lineAA(s.y,.007));
       float grit=h(floor(s))-.5;
       raw*=1.+grit*.098-.245*joint+.052*grain+.093*tooth;
       if(road){
         float side=abs(p.x);
         raw*=.93-.24*smoothstep(1.57,2.1,side+grain*.26);
         raw*=1.-.091*exp(-43.*pow(abs(side-.693),2.));
         float brass=1.-smoothstep(.011,.011+max(.001,fwidth(side)),abs(side-1.72));
         raw=lerp(raw,float3(.68,.36,.15),brass);
       }
     }
     if(k==141||k==140||k==147){
       float2 q=slab*float2(.58,.52);
       float skin=.047*(h(floor(q))-.5)-.097*max(lineAA(q.x,.002),lineAA(q.y,.003));
       float lip=saturate(.44+.89*(n(uv*float2(6.,.21))-.5));
       raw*=.995+skin+.093*tooth+.034*grain+.065*(n(uv*.41)-.5)-.08*lip*lip;
       if(k==140)raw*=.923+.12*(h(floor(slab*2.))-.5);
     }
     if(k==158){
       float2 q=uv*float2(4.3,12.);
       q.x+=.5*floor(q.y);
       raw*=.84+.26*h(floor(q));
       raw=lerp(raw,float3(.734,.634,.495),.57*max(lineAA(q.x,.012),lineAA(q.y,.029)));
     }
     if(k==142)raw*=.87+.18*n(uv*float2(37.,1.25))+.07*grain;
     if(k>=260&&k<276){
       float tile=k-260;
       float2 a=float2(i.kind.y,i.col.a);
       if(k==272||k==273)clip(.25-dot(a-.5,a-.5));
       float2 atlas=(float2(fmod(tile,4.),3.-floor(tile*.25))+.015625+.96875*saturate(a))*.25;
       raw=tex2D(_DinamoPrint,atlas).rgb;
       raw*=1.+.08*tooth+.021*grain;
       ambient+=.147;
     }
     c=raw*(ambient+dir+bounce);
     if(k==144||k==240||k==241){
       float3 projected=reflect(-E,normalize(N+float3(.008*grain,.006*tooth,0)));
       float skyline=smoothstep(-.53,.39,projected.y+.083*n(projected.xz*5.));
       float3 sheen=lerp(float3(.107,.237,.286),float3(.817,.939,.965),skyline);
       c=lerp(c,sheen,.107+.16*skyline);
       float a=saturate(R.y*.93+.316);
       float3 glassSky=lerp(float3(.28,.35,.359),float3(.635,.805,.868),a);
       if(k!=144){
         glassSky+=.19*max(0.,n(R.xz*7.)-.57);
         c=lerp(c,glassSky,(k==241?.39:.19)+.22*saturate(R.y));
         c+=.095*saturate(R.y*2.)+.64*pow(spec,95.)*sun;
       }else c+=.093*a;
     }
     if(k==242||k==243||k==246){
        float f=pow(1.-saturate(dot(N,E)),3.);
        c=raw*(ambient+dir*1.19+.155)+float3(.99,.786,.48)*sun*(.19*pow(spec,14.)+.48*pow(spec,60.));
        c+=f*.124;
     }
     if(k==145||k==194)c=raw*1.09;
     if(k==244)c=Fixture(p)*raw*(.98+.29*cloud+.021*sin(_Clock303.x*2.5));
     if(k>=247&&k<=249){
       int level=k-247;
       float x=level==0?_Convogli303.x:level==1?_Convogli303.y:_Convogli303.z;
       float offset=(i.kind.y-x)*(level==1?-1.:1.);
       float extent=level==0?27.2:level==1?32.64:21.76;
       float arrival=1.-smoothstep(0.,13.,offset-extent);
       float passage=smoothstep(-extent-1.75,-extent+.35,offset);
       float clear=smoothstep(-extent-7.,-extent-1.,offset);
       c=lerp(float3(.136,.168,.16),lerp(float3(.89,.174,.04),float3(1.15,.746,.281),passage),clear*arrival);
     }
     if(k==245)c=raw*(.57+dir+.22*up);
     if(k==239){
        float2 grid=uv*float2(3.8,1.45);
        c*=.57+.49*max(lineAA(grid.x,.139),lineAA(grid.y,.071));
        c+=.112*pow(spec,9.)*sun;
     }
     if(dist<154.)c=finishSurface(i,float4(c,1.)).rgb;
     c*=lerp(1.,float3(.78,.89,.985),cloud);
     if(k==240||k==241||k==144){
       c*=lerp(1.,float3(.57,.67,.77),cloud);
       float glow=step(.64,h(floor(p.xy*float2(.35,.276))));
       if(p.z>62.&&k==240&&abs(N.y)<.15)c=lerp(c,float3(.939,.592,.247),glow*.47*cloud);
     }
     // A narrow band of backlit factory haze. Integrate the part of each
     // sightline inside the moving opening, ending at actual scene depth.
     float3 eye=_WorldSpaceCameraPos;
     float2 projectedEye=eye.xz-eye.y*L.xz/max(.25,L.y);
     float start=projectedEye.x-.31*(projectedEye.y-94.)-_Front303.z;
     float slope=offset-start;
     float path=abs(clamp(offset,-7.,7.)-clamp(start,-7.,7.))/max(.025,abs(slope));
     if(abs(slope)<.025)path=1.-smoothstep(5.,8.,abs(offset));
     float shaft=front*min(1.,dist*.012)*path*smoothstep(-8.,5.,p.y);
     c+=shaft*float3(.159,.107,.042);
     c+=lit*(.28+.72*up)*float3(.097,.055,.008);
     float pit=(1.-smoothstep(-19.,-.7,p.y))*smoothstep(50.,60.,p.z);
     c*=lerp(1.,float3(.57,.638,.73),pit);
     float mist=max(0.,dist-7.);
     float dens=mist*_AirDay+.0051*max(0.,mist-62.)+.0046*max(0.,mist-116.)+.165*pit;
     float3 air=lerp(float3(.984,.789,.571),float3(.791,.848,.829),smoothstep(-14.,42.,p.y));
     air=lerp(air,float3(.413,.527,.603),.63*pit);
     dens+=mist*(.0011*front+.00135*amber);
     air=lerp(air,float3(.572,.686,.79),.54*cloud);
     air=lerp(air,float3(1.,.727,.406),amber*(.59-.36*cloud));
     c=lerp(c,air,1.-exp(-dens));
     c=min(c,.91)+.09*(1.-exp(-11.*max(0,c-.91)));
     return float4(c,1);
   }
   ENDCG
  }
  Pass{
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   struct v2f {V2F_SHADOW_CASTER;float3 reveal:TEXCOORD1;};
   v2f vert(MeshData v){sweep(v);v2f o;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);o.reveal=mul(unity_ObjectToWorld,v.vertex).xyz;return o;}
   float4 frag(v2f i):SV_Target {SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
