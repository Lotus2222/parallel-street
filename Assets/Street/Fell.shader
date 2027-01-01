Shader "Lane/Fell"{
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  float4 _FellWeather;
  struct MeshData{float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 kind:TEXCOORD0;};
  void moveFell(inout MeshData v){
    int k=(int)(v.kind.x+.3);
    float t=_FellWeather.x,s=_FellWeather.y,w=v.kind.y;
    float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
    if(k==415||k==416||k==417||k==421){
        float gust=sin(1.83*t+p.x*.239+p.z*.093)+.48*sin(3.52*t+p.y*.634+p.x*.41)+.244*sin(7.2*t+p.z*.327);
        float speed=(.12+.88*s)*(.831+.411*gust);
        float3 offset=float3(-1.,-.22,.173+.16*sin(2.61*t+p.x*.34));
        if(k==416){
            float bend=saturate(speed)*w;
            offset=float3(-bend,-bend*(.249+.338*speed),bend*.194);
        }else if(k==421)offset*=speed*.041;
        else{
            offset*=speed*saturate(w*.71)*(.623+.14*gust);
            if(k==417&&w<.001)offset=0;
        }
        v.vertex.xyz+=mul((float3x3)unity_WorldToObject,offset);
    }
    if(k==418||k==419){
        v.vertex.y+=.46*s+.018*sin(t*2.9+p.x*1.77+p.z*.58)+.012*cos(t*1.853-p.x*2.37+p.z*3.07);
        if(k==419){
            float a=frac(t*(1.47+frac(w))+w);
            v.vertex.y+=a*(1.-a)*1.36-.162;
            v.vertex.x+=a*.66;
        }
    }
  }
  ENDCG
  Pass{
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.0
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "AutoLight.cginc"
   struct v2f{float4 pos:SV_POSITION;float3 wp:TEXCOORD0;float3 n:TEXCOORD1;float4 col:COLOR;float2 kind:TEXCOORD2;SHADOW_COORDS(3) float4 projected:TEXCOORD4;};
   v2f vert(MeshData v){
     moveFell(v);v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.wp=mul(unity_ObjectToWorld,v.vertex).xyz;
     o.projected=ComputeScreenPos(o.pos);o.n=UnityObjectToWorldNormal(v.normal);o.col=v.color;o.kind=v.kind;
     TRANSFER_SHADOW(o);return o;
   }
   float _Aero,_Clockhaven,_LaneDusk,_Orbit,_Rainport,_Rime,_Season,_Trio;
   float4 _FellViews;
   float _BelowStreet;
   Texture2D _FellBark,_FellBarkN;
   Texture2D _FellCourses,_FellMasonry,_FellCoursesN,_FellMasonryN,_FellHeather,_FellHeatherN;
   Texture2D _FellSlabs,_FellSlabsN,_FellSlabsARM,_FellCrag,_FellCragN,_HFTimber;
   Texture2D _WetImage,_WaterImage;
   SamplerState sampler_FellSlabs,sampler_WetImage,sampler_WaterImage;
   #define MAP(tex,st) tex.Sample(sampler_FellSlabs,st).rgb
   float hashF(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
   float noiseF(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);
    return lerp(lerp(hashF(i),hashF(i+float2(1,0)),f.x),lerp(hashF(i+float2(0,1)),hashF(i+1),f.x),f.y);
   }
   float n(float2 p){return noiseF(p);}
   #include "Finish.cginc"
   #include "StreetFootWater.cginc"
   float fb(float2 p){
      float f=noiseF(p)*.534;
      p=mul(float2x2(1.77,1.16,-1.16,1.77),p);
      f+=noiseF(p)*.292+.134*noiseF(p*2.131)+.072*noiseF(p*4.35);
      return f;
   }
   float bulb(float3 p,float3 N,float3 c){
      float3 l=c-p;
      float d2=dot(l,l);
      return Fixture(c)*saturate((.53+.47*dot(N,normalize(l)))*6.6/(2.6+d2)-.068);
   }
   float3 lamps(float3 p,float3 N){
      float b=bulb(p,N,float3(-2.69,3.052,3.11))+bulb(p,N,float3(2.92,2.59,9.69));
      b+=bulb(p,N,float3(3.16,.95,32.76))+bulb(p,N,float3(-2.91,.326,41.56));
      b+=.516*bulb(p,N,float3(-3.12,1.778,1.3))+.438*bulb(p,N,float3(2.91,2.17,2.57));
      return float3(.747,.354,.112)*b;
   }
   float2 rings(float2 uv,float t){
      float2 cell=floor(uv);
      float u=hashF(cell);float age=t*(1.77+.73*u)+u*91.;
      float2 q=frac(uv)-.248-.5*float2(hashF(cell+floor(age)),hashF(cell.yx+floor(age)+7.6));
      float rad=length(q),d=rad-.44*frac(age);
      float line0=exp(-1646.*d*d)-.57*exp(-1472.*(d+.063)*(d+.063));
      return q/max(.001,rad)*line0*saturate(1.-frac(age));
   }
   float3 WaterShade(float3 p,float3 eye,float2 uv,float t,float storm,float dist){
      float2 q=p.xz-float2(t*(1.58+.47*storm),.19*sin(t));
      float a=fb(q*float2(1.66,4.57));
      float b=fb((q+float2(t*.66,.37))*float2(1.52,3.26)+a*.78);
      float2 delta=float2(a,b)-.493;
      delta+=.136*rings(q*1.76,t)*storm;
      float foam=smoothstep(.671,.871,b*.52+a*.467+.047*sin(q.y*20));
      // River boils up around the drowned masonry, with broken ribbons
      // of foam stretching downstream from each side of the scour hole.
      float2 lee=(p.xz-float2(1.7,55.7))*float2(.166,.336);
      float breaking=(1.-smoothstep(.51,1.21,length(lee)))*(.54+.46*storm);
      float rip=fb(q*float2(3.48,13.71)+float2(t*1.48,a*1.72));
      foam=max(foam,breaking*smoothstep(.467,.743,.44*b+.42*rip+.14*a));
      float3 image=float3(.421,.486,.538);
      if(_FellViews.y>.5)image=_WaterImage.SampleLevel(sampler_WaterImage,clamp(uv+delta*float2(.116,.243),.002,.998),1.65+delta.x).rgb;
      float3 c=lerp(float3(.159,.199,.203),image,.283+.552*pow(1.-abs(eye.y),2.2));
      c+=.159*delta.y+.117*delta.x;
      return lerp(c,float3(.763,.794,.78),foam*.76);
   }
   float4 frag(v2f i):SV_Target{
      float3 p=i.wp,E=_WorldSpaceCameraPos-p;
      float d=max(.001,length(E));E/=d;
      float3 N=normalize(i.n);if(dot(N,E)<0)N=-N;
      float3 L=normalize(_WorldSpaceLightPos0.xyz);
      float3 raw=i.col.rgb;
      float t=_FellWeather.x,s=_FellWeather.y,flash=_FellWeather.z;
      int k=(int)(i.kind.x+.251);
      if(_BelowStreet>8.5)clip(_BelowStreet>9.5?p.y+8.051-.46*s:p.y+p.z*.072-.019);
      bool cliff=k==411||k==422;
      bool land=k==410;
      bool paving=k==413;
      float2 screen=i.projected.xy/max(.001,i.projected.w);
      float2 plane=abs(N.y)>.682?p.xz:float2(abs(N.x)>.641?p.z:p.x,p.y);
      float3 Tx=abs(N.y)>.682?float3(1,0,0):abs(N.x)>.641?float3(0,0,1):float3(1,0,0);
      float3 Ty=abs(N.y)>.682?float3(0,0,1):float3(0,1,0);
      float grit=tex2D(_Aggregate,plane*.538).b-.5;
      float patchy=noiseF(plane*1.48)-.5;
      float grain=noiseF(plane*9.1)-.5;
      float wet=0.,rough=.63;
      float spec=.037;
      float3 reflectance=0;
      float2 bump=0;
      float baseY=p.y+.072*min(p.z,60.);
      float up=saturate(N.y);
      float shadeTop=.671+.329*saturate(N.y);
      [branch]if(k==401||k==402){
         float2 st=plane*(k==401?.109:.334);
         st+=.007*float2(noiseF(st*6.5),noiseF(st*4.91));
         float3 atlas=k==401?MAP(_FellMasonry,st):MAP(_FellCourses,st);
         float l=dot(atlas,float3(.27,.57,.16))*(k==401?2.94:1.63);
         raw*=max(.186,l)*(.92+.174*patchy+.138*grit);
         bump=(k==401?MAP(_FellMasonryN,st):MAP(_FellCoursesN,st)).rg*2.-1.;
         bump*=.684;
         float streak=fb(plane*float2(14.,.667));
         float foot=1.-smoothstep(.012,1.32,baseY+patchy*.26);
         float growth=smoothstep(.656,.771,fb(plane*.83)+.18*foot+.15*patchy+.254*grit);
         raw*=1.-.204*streak-.176*foot;
         raw=lerp(raw,raw*float3(.625,.775,.432),growth);
         spec=.087;
      }else if(k==403||k==411||k==422){
         float2 st=plane*(k==403?.728:k==422?.0178:.133);
         float3 crag=MAP(_FellCrag,st);
         float l=dot(crag,float3(.288,.612,.1))*2.871;
         float3 coarse=MAP(_FellMasonry,st*.416);
         float b=dot(coarse,float3(.31,.58,.11))*2.74;
         float a=fb(st*.707+.14*coarse);
         raw*=clamp(.62*l+.38*b,.36,1.71)*(.766+.474*a+.167*grit+.23*grain);
         float mossy=smoothstep(.632,.797,a+.191*up+.173*patchy+.341*grit);
         raw*=lerp(float3(1,1,1),float3(.658,.69,.443),mossy*(k==422?.15:.91));
         bump=(2.*MAP(_FellCragN,st).rg-1.)*(k==403?.463:.94);
         if(cliff){
            float folds=fb(plane*float2(.088,.031)+p.y*.013);
            raw*=.64+.638*folds;
            if(k==422)raw+=.155*smoothstep(61.,108.,p.y)*smoothstep(.267,.71,up+.59*folds-.245);
         }
      }else if(k==404){
         float2 a=plane*float2(3.27,4.16);
         a.x+=floor(a.y)*.514;
         float2 edge=abs(frac(a+.5)-.5);
         float edge0=1.-smoothstep(.006,.044,min(edge.x,edge.y));
         raw*=.87+.23*hashF(floor(a))-.26*edge0+.17*grit;
         raw*=.513+1.326*MAP(_FellMasonry,plane*.21).g;
         spec=.19;
      }else if(k==414||k==415){
         float2 st=plane*float2(.603,.312);
         float3 barkAlbedo=MAP(_FellBark,st);
         raw=lerp(raw,barkAlbedo,.66)*(.851+.18*patchy+.146*grain);
         bump=(MAP(_FellBarkN,st).rg*2.-1.)*.623;
         raw*=1.-.174*saturate(1.-baseY);
      }else if(k==405){
         float3 wood=MAP(_HFTimber,plane*float2(.875,.447));
         raw*=clamp(.418+wood*float3(2.08,2.73,3.48),.46,1.43);
         raw*=.952+.14*grain+.155*grit;
         if(k==415)raw+=.013;
      }else if(land){
         float2 st=p.xz*.204;
         float3 a=MAP(_FellHeather,st);
         float l=dot(a,float3(.33,.55,.12))*2.82;
         float moor=fb(p.xz*.089+.133*l);
         raw=lerp(float3(.292,.264,.181),float3(.467,.481,.293),moor);
         raw*=clamp(.381+.563*l+.333*patchy+.182*grit,.35,1.61);
         raw*=.671+.473*moor;
         raw=lerp(raw,float3(.263,.232,.191)*l,smoothstep(.29,.63,1.-up));
         raw*=.78+.22*smoothstep(-8.,-5.,p.y);
         bump=(MAP(_FellHeatherN,st).rg*2.-1.)*.8;
      }else if(k==412){
         float2 st=p.xz*.477;
         float l=MAP(_FellMasonry,st).g;
         raw*=.377+1.49*l+.146*patchy+.158*grit;
         bump=(MAP(_FellMasonryN,st).rg*2.-1.)*.326;
      }else if(paving){
         float2 st=p.xz*.342;
         st+=.017*float2(noiseF(st*2.),noiseF(st*3.18));
         float3 arm=MAP(_FellSlabsARM,st);
         float3 stone=MAP(_FellSlabs,st);
         float l=dot(stone,float3(.292,.593,.115));
         raw=lerp(stone,l.xxx,.615)*(.66+.071*grain+.138*patchy+.087*grit);
         float x=abs(p.x);
         if(p.z<39.)clip(2.284-x+.234*patchy+.134*grain+.083*grit);
         float verge=smoothstep(1.412,2.39,x+.41*patchy+.192*grain)*(1.-smoothstep(38.,42.,p.z));
         float mud=fb(p.xz*float2(3.13,1.43));
         raw=lerp(raw,float3(.273,.229,.154)*(.419+.77*mud+.45*grit),verge);
         raw*=1.-.088*smoothstep(18.,27.,p.z);
         rough=arm.g;
         float grooves=.217*exp(-7.*abs(x-1.743+.127*patchy));
         float puddle=fb(p.xz*float2(.924,.615))+.078*grain+.054*grit+.063*(1.-l)+grooves;
         wet=smoothstep(.532,.649,puddle)*(.438+.562*s);
         raw*=1.-.32*wet;
         bump=(MAP(_FellSlabsN,st).rg*2.-1.)*.52*(1.-.9*wet);
         spec=.09+.17*wet;
      }else if(k==406||k==4){
         raw*=.976+.162*grit+.144*grain;
         raw=lerp(raw,float3(.34,.208,.129),.724*smoothstep(.32,.53,grain+grit));
         spec=.223;
      }else if(k==416||k==417||k==421){
         raw*=.938+.251*grain+.16*grit;
         spec=.027;
      }
      N=normalize(N+Tx*bump.x+Ty*bump.y);
      float3 R=reflect(-E,N);
      float shadow=SHADOW_ATTENUATION(i);
      float valley=fb(p.xz*.018+float2(-t*.035,0.));
      float sh=lerp(.27,.84,smoothstep(.27,.735,valley));
      float exposure=saturate(dot(N,L))*(.52+.48*shadow)*sh;
      float3 sky=lerp(float3(.341,.373,.414),float3(.681,.727,.778),saturate(.52+.48*N.y));
      sky*=1.-.115*s;
      float3 key=float3(.478,.388,.238)*exposure*(1.-.265*s);
      float3 lightning=flash*float3(.433,.592,.806)*(.763+.63*saturate(dot(N,L)));
      float3 indirect=sky+key+lightning;
      if(d<68.&&abs(p.x)<14.&&p.z<51.)indirect+=lamps(p,N);
      float ao=d<127.&&_HasBakes>.5?obstruction(p,N):0.;
      if(k==416||k==417||k==421)indirect+=.118+.138*abs(dot(N,L));
      float3 c=raw*indirect*(1.-.86*ao);
      float fres=pow(saturate(1.-dot(E,N)),3.);
      c+=spec*(.57*fres+.482*pow(saturate(dot(R,L)),21.)*shadow)*(1.-ao);
      if(k==407){
          float3 image=streetReflection(p,R,1.367);
          c=lerp(c,image,.263+.29*fres);
          c+=.056*max(0.,R.y);
      }else if(k==408||k==420){
          float light=k==420?1.165:.633+.189*noiseF(plane*3.3)+.081*cos(plane.x*28.)+.096*patchy;
          c=(raw*light+float3(.039,.021,.008)*sin(t*4.+p.x))*Fixture(p);
      }else if(k==423)c=raw*(.781+.158*shadow);
      [branch]if(paving&&_BelowStreet<.5&&_Survey<.5){
          float2 r=rings(p.xz*2.14,t)*s*(1.-smoothstep(3.,12.,d));
          float2 flows=float2(noiseF(p.xz*float2(22,3.3)-float2(0,t*1.91)),noiseF(p.xz*float2(26,1.83)-float2(0,t*1.12)))-.5;
          float4 tread=treadWater(p,smoothstep(.10,.83,wet)*s,24.);
          float2 jog=float2(.012,.039)*(r+(1.-wet*.83)*(bump+.36*flows)+.056*flows)+tread.xy;
          float3 image=streetReflection(p,R,2.7);
          if(_FellViews.x>.5&&p.z<61.)image=_WetImage.SampleLevel(sampler_WetImage,clamp(screen+jog,.002,.998),2.71+rough*.54-2.393*wet).rgb;
          c=lerp(c,image,(.061+.094*fres+wet*(.306+.379*fres))*(.667+.333*s));
          c=treadSheen(c+.154*length(r)*wet,tread);
      }
      if(k==418)c=WaterShade(p,E,screen,t,s,d)+.2*lightning;
      if(k==419)c=raw*(.633+.277*frac(i.kind.y*.62));
      if(k==427)c=float3(.375,.442,.491);
      // Cool folds of fog collect along the bottom. Higher crags preserve
      // their edge against the small patch of lit western sky.
      float view=saturate(dot(-E,normalize(float3(-.19,.166,1))));
      float high=saturate((p.y-6.)*.021);
      float drift=fb(p.xz*.035+p.y*.073+float2(t*.041,0));
      float lowFog=exp(-abs(p.y+2.-drift*8.)*.093)*smoothstep(12.,89.,d);
      float3 mist=lerp(float3(.599,.677,.736),float3(.868,.764,.641),pow(view,5.46));
      mist+=.168*lightning;
      float density=.00264+.00052*s+.00212*lowFog+.00138*drift;
      float promontory=(1.-smoothstep(18.,31.,abs(p.x+20.)))*(1.-smoothstep(13.,24.,abs(p.z-164.)));
      density*=1.-.355*promontory*smoothstep(3.,23.,p.y);
      if(k==422)density+=.00104;
      float haze=1.-exp(-max(0.,d-2.)*density*(1.-.35*high));
      haze+=.122*lowFog*(drift+.26);
      c=lerp(c,mist,saturate(haze));
      return float4(c,1.);
   }
   ENDCG
  }
  Pass{
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   struct v2f{V2F_SHADOW_CASTER; float3 reveal:TEXCOORD1;};
   v2f vert(MeshData v){moveFell(v);v2f o;o.reveal=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(v2f i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
