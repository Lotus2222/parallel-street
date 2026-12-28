Shader "Lane/Bharata"{
 Properties {
    [HideInInspector] _TankView("Pool",2D)="black"{}
    [HideInInspector] _TankReady("Reflection ready",Float)=0
 }
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  struct InputBA{float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 tag:TEXCOORD0;};
  ENDCG
  Pass{
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.0
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "AutoLight.cginc"
   struct ViewBA{
     float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 normal:TEXCOORD1;
     float4 c:COLOR;float k:TEXCOORD2;SHADOW_COORDS(3)
     float4 screen:TEXCOORD4;
   };
   ViewBA vert(InputBA v){
     ViewBA o;
     o.pos=UnityObjectToClipPos(v.vertex);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
     o.normal=UnityObjectToWorldNormal(v.normal);o.k=v.tag.x;o.c=v.color;
     TRANSFER_SHADOW(o);
     o.screen=ComputeScreenPos(o.pos);
     return o;
   }
   Texture2D _FellCrag,_FellCragN,_FellBark,_FellHeather,_HFTimber,_FellSlabs,_FellMasonry;
   SamplerState sampler_FellCrag;
   sampler2D _TankView;
   float _TankReady;
   float3 _PallavaSun;
   #define TEX(map,q) map.Sample(sampler_FellCrag,q).rgb
   float hashBA(float2 q){
       float3 a=frac(q.xyx*float3(.1093,.1271,.1049));a+=dot(a,a.zxy+46.13);
       return frac((a.x+a.z)*a.y);
   }
   float stoneLine(float2 q){
       float2 edge=.5-abs(frac(q)-.5);
       float2 v=1.-smoothstep(.005,.019+fwidth(q),edge);
       return max(v.x,v.y);
   }
   float3 tank(float3 p,float3 v,float2 st){
       float t=_Time.y;
       float2 a=TEX(_FellCragN,p.xz*float2(.119,.286)+t*float2(.013,-.017)).rg-.5;
       float2 b=TEX(_FellCragN,p.zx*float2(.471,.283)+t*float2(.016,.022)).rg-.5;
       float2 wave=a+b*.47;
       float d=length(_WorldSpaceCameraPos-p);
       float2 move=wave*float2(.036,.064)*saturate(14./d);
       float3 reflection=tex2D(_TankView,clamp(st+move,.002,.998)).rgb;
       float shine=pow(saturate(dot(reflect(-_PallavaSun,normalize(float3(wave.x*.48,1.,wave.y*.48))),v)),89.);
       float green=.48+.42*wave.x+.14*sin(2.53*p.z+wave.y*3.+t*.33);
       float3 water=lerp(float3(.063,.327,.304),float3(.152,.636,.582),green);
       float edge=min(14.98-abs(p.x),7.644-abs(p.z-63.34));
       water*=.764+.236*smoothstep(-.22,.71,edge);
       float fres=.17+.54*pow(1.-saturate(v.y),2.);
       return lerp(water,reflection*float3(.874,.987,1.),fres*_TankReady)+shine*.55;
   }
   float4 frag(ViewBA i):SV_Target{
     float3 p=i.p;
     int k=int(i.k+.1);
     float3 V=_WorldSpaceCameraPos-p;
     float dist=length(V);V/=max(.001,dist);
     if(k==818)return float4(tank(p,V,i.screen.xy/i.screen.w),1);
     float3 N=normalize(i.normal);
     if(dot(N,V)<0.)N=-N;
     float h=p.y+.072*p.z;
     float3 L=_PallavaSun;
     bool lane=(k==0||k==1)&&abs(h)<.16;
     float2 q=(lane||abs(N.y)>.64)?p.xz:(abs(N.z)>abs(N.x)?p.xy:p.zy);
     float3 crag=TEX(_FellCrag,q*.58);
     float3 hue=i.c.rgb;
     float rock=crag.r-.452;
     float patina=.393*rock+.242*(TEX(_FellCrag,q*3.38).r-.394);
     float shine=0.;
     float3 sky=float3(.527,.594,.667);
     float warm=.144;
     float occlusion=1.;
     if(lane||k==825){
        float2 g=p.xz+rock*.022;
        float2 slab=g*float2(1.071,1.687);
        slab.x+=floor(slab.y)*.5;
        float joints=stoneLine(slab)*(1.-smoothstep(11.,32.,dist));
        float variation=hashBA(floor(slab))-.5;
        float sand=smoothstep(1.37,3.11,abs(p.x)+.37*sin(g.y*2.658)+rock*.93);
        if(!lane)sand=.122;
        float3 m=TEX(_FellSlabs,g*.318);
        hue=lerp(float3(.739,.558,.376)+.192*variation-.197*joints+(m.r-.432)*.348,
                float3(.743,.385,.195)+patina*.623,sand);
        hue+=.218*patina;
        occlusion=1.-.19*sand;
        if(lane){
          // White rice flour kolam on the inclined stones beneath the threshold.
          float2 a=(p.xz-float2(1.678,3.386))*float2(1.08,1.);
          float r=length(a);
          float w=atan2(a.y,a.x);
          float curve=min(abs(r-(.512+.14*sin(8.*w))),abs(r-(.394+.129*cos(8.*w))));
          float dots=length(float2(.691-r,.714*(frac(w*2.546479+.5)-.5)));
          float ink=min(curve,min(abs(r-.157),min(abs(r-.734),dots)));
          hue=lerp(hue,float3(.993,.894,.72),.843*(1.-smoothstep(.006,.016,ink+rock*.015)));
        }
     }else if(k==800||k==801||k==802||k==804||k==808){
        float m=TEX(_FellMasonry,q*.44).r;
        float scale=k==802?.45:(k==800?.84:1.);
        hue*=1.+scale*(.76*patina+.18*(m-.45));
        if(k==802)hue*=.898+.102*smoothstep(0.,3.,h);
        if(k==800||k==801){
            float2 bump=TEX(_FellCragN,q*.92).xy-.5;
            N=normalize(N+.229*(abs(N.y)>.64?float3(bump.x,0.,bump.y):
                       abs(N.x)>.64?float3(0.,bump.y,bump.x):float3(bump,0.)));
        }
        if(k==800){
            sky+=float3(.061,.028,-.034);warm=.071;
            float2 blocks=q*float2(.77,2.16);
            blocks.x+=floor(blocks.y)*.5;
            hue*=1.+.132*(hashBA(floor(blocks))-.5)-.086*stoneLine(blocks)*(1.-smoothstep(15.,41.,dist));
            if(length(p.xz-float2(6.8,22.68))<1.43)sky+=float3(.143,.113,.083);
        }
     }else if(k==803||k==812){
        float timber=TEX(_HFTimber,q*float2(1.12,.48)).r;
        float bark=TEX(_FellBark,q*float2(1.014,.42)).g;
        hue*=.94+.591*(timber-.352)+.462*(bark-.369)+patina*.293;
     }else if(k==806||k==810){
        float3 r=reflect(-V,N);
        float contour=.677+.197*sin(8.227*r.y+.3)+.142*sin(21.3*r.y);
        hue*=contour+.26*patina;
        sky=float3(.76,.602,.396);
        shine=.057+.743*pow(saturate(dot(r,L)),39.)+.49*pow(saturate(dot(r,normalize(float3(-.416,.465,.872)))),14.)+.123*pow(saturate(1.-dot(V,N)),3.);
     }else if(k==807){
        float2 u=(abs(N.x)>.69?p.zy:p.zx);
        float warp=.023*sin(u.x*283.)*saturate(1.-fwidth(u.x)*53.)+.022*sin(u.y*176.)*saturate(1.-fwidth(u.y)*34.);
        float fringe=abs(frac(u.x*.652+.5)-.5);
        float stripe=1.-smoothstep(.026,.046,fringe);
        float thread=abs(frac(u.y*5.5)-.5)+abs(frac(u.x*5.5)-.5);
        float print=(1.-smoothstep(.018,.045,abs(thread-.29)))*step(fringe,.16);
        hue=lerp(hue,float3(1.,.817,.417),(.728*stripe+.417*print)*(1.-smoothstep(5.,19.,dist)));
        hue+=warp*(1.-smoothstep(3.,11.,dist))+.277*patina;
        sky+=float3(.241,.166,.104);
     }else if(k==809){
        hue*=.942+.063*sin(p.y*244.)*saturate(1.-fwidth(p.y)*48.)+.041*cos(157.*q.x)*saturate(1.-fwidth(q.x)*31.)+patina*.6;
     }else if(k>=813&&k<=815){
        float moss=TEX(_FellHeather,p.xz*.5+p.y*.46).g;
        hue*=.917+.563*(moss-.322)+.346*patina;
        sky+=k==814?float3(.321,.237,.177):float3(.028,.083,-.063);
        if(k==815)hue*=.791+.331*saturate(.5+N.y*.5);
     }else if(k==816||k==817||k==821){
        hue*=.934+1.497*patina+.594*(TEX(_FellCrag,q*.135).r-.361);
        if(k==816){
            float3 seams=TEX(_FellCragN,q*.233);
            N=normalize(N+(seams-.511)*.268);
        }
        if(k==817)hue*=.777+.644*TEX(_FellHeather,p.xz*.071).g;
     }else if(k==819)return float4(.27,.629+.11*sin(p.y*48.+_Time.y*5.),.591,1.);
     else if(k==811)return float4(float3(1.28,1.06,.49)*Fixture(p),1.);
     else if(k==820)return float4(float3(1.,.924,.725)*Fixture(p),1.);
     else if(k==3)hue=lerp(hue,float3(.303,.452,.492),.107);
     else hue*=1.+.451*patina;
     float nl=dot(N,L);
     float sun=saturate((nl+warm)/(1.+warm));
     if(k==813||k==814||k==807)sun=.34+.66*abs(nl);
     float shadow=SHADOW_ATTENUATION(i);
     float up=.82+.18*N.y;
     if(dist<32.&&!lane&&k!=825)occlusion*=.727+.273*smoothstep(-.137,.324,h);
     if(k<700&&!lane)sky+=float3(.117,.12,.11);
     if(lane)sky+=float3(.017,.026,.01);
     float3 color=hue*(sky*up*occlusion+float3(.751,.608,.461)*sun*shadow);
     color+=float3(.037,.019,.011)+shine*float3(1.,.837,.489);
     color-=.56*max(color-.895,0.);
     float fog=1.-exp(-.0031*max(0.,dist-11.));
     float3 haze=lerp(float3(.884,.791,.639),float3(.723,.812,.831),smoothstep(39.,128.,dist));
     if(k==817)fog=max(.477,fog);
     return float4(lerp(color,haze,fog),1.);
   }
   ENDCG
  }
  Pass{
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.0
   #pragma multi_compile_shadowcaster
   struct ShadowBA{V2F_SHADOW_CASTER;float3 p:TEXCOORD1;};
   ShadowBA vert(InputBA v){
     ShadowBA o;o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
     TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;
   }
   float4 frag(ShadowBA i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
