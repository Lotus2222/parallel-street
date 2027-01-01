Shader "Lane/Sunshower"{
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  #include "ShowerLeaves.cginc"
  ENDCG
  Pass{
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "AutoLight.cginc"
   #define SS_SHADOW_MAP
   #include "ShowerCommon.cginc"
   #include "ShowerIndigo.cginc"
   #include "StreetFootWater.cginc"
   struct v2f{
      float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 normal:TEXCOORD1;
      float2 tag:TEXCOORD2;float4 col:COLOR;float4 screen:TEXCOORD3;SHADOW_COORDS(4)
   };
   v2f vert(SSVertex v){
      ssWind(v);v2f o;o.pos=UnityObjectToClipPos(v.vertex);
      o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.normal=UnityObjectToWorldNormal(v.normal);
      o.col=v.color;o.tag=v.kind;o.screen=ComputeScreenPos(o.pos);TRANSFER_SHADOW(o);return o;
   }
   Texture2D _FellBark,_FellBarkN,_FellCrag,_FellCragN,_HFTimber,_FellHeather,_FellSlabsN,_FellMasonry,_FellSlabsARM;
   Texture2D _WetImage;
   SamplerState sampler_FellBark,sampler_WetImage;
   #define SS_MAP(tex,uv) tex.Sample(sampler_FellBark,uv).rgb
   float _BelowStreet,_Survey;
   float3 ssRipples(float2 p,float t){
       float2 id=floor(p);
       float r=ssHash(id);
       float tick=t*(1.18+r*1.32)+r*53., f=frac(tick);
       float h=ssHash(id+floor(tick)*17.41);
       float2 d=frac(p)-.5-.41*(frac(float2(h*75.4,h*138.3))-.5);
       float z=length(d);
       float a=(z-(.19+.113*h)*sqrt(f))*(90.+18.*h);
       float pulse=exp(-a*a*.092)*smoothstep(0.,.067,f)*(1.-f)*(1.-f*.69);
       float2 n=d/max(z,.0001);
       float shine=saturate(.35-.72*n.y+.13*n.x);
       return float3(n*sin(a)*pulse,pulse*shine*cos(a-.22));
   }
   float3 ssFog(float3 c,float3 p,float3 ray,float dist){
       float horizon=saturate(ray.y+.1);
       float veil=1.-exp(-max(0.,dist-1.)*.0062);
       float3 light=lerp(float3(.497,.589,.614),float3(.739,.793,.842),smoothstep(72.,322.,dist));
       float sun=pow(saturate(dot(ray,_ShowerSun)),5.);
       light=lerp(light,float3(.976,.892,.734),.737*sun);
       if(dist>47.){
           float fog=ssNoise(p.xz*.073+p.y*.037-float2(.058,.014)*_Time.y);
           veil+=.196*smoothstep(56.,123.,dist)*saturate((3.-p.y)*.063)*fog;
       }
       c=lerp(c,light,min(.922,veil));
       return dist>31.?ssBow(c,ray,dist):c;
   }
   float4 frag(v2f i):SV_Target{
     float3 p=i.world,N=normalize(i.normal),V=_WorldSpaceCameraPos-p;
     float dist=length(V);V/=max(.001,dist);
     float grade=p.y+.072*p.z;
     if(_BelowStreet>10.5)clip(grade-.015);
     int k=(int)(i.tag.x+.001);
     bool plant=k>=506&&k<=511;
     float t=_Time.y;
     float3 raw=i.col.rgb*ssLeaf(i.tag);
     if(!plant&&dot(N,V)<0)N=-N;
     float3 L=_ShowerSun;
     float sunlight=SHADOW_ATTENUATION(i);
     if(dist<65.){
        float3 q=p+L*.066;
        float filtered=.36*ssOpen(q)+.16*(ssOpen(q+float3(.043,0,0))+ssOpen(q-float3(.043,0,0))+
                              ssOpen(q+float3(0,.038,0))+ssOpen(q-float3(0,.038,0)));
        sunlight=max(sunlight,filtered*.87);
     }
     else sunlight*=.64;
     float2 plane=abs(N.y)>.62?p.xz:float2(abs(N.x)>.56?p.z:p.x,p.y);
     float2 screen=i.screen.xy/max(.001,i.screen.w);
     float speck=ssNoise(plane*11.7);
     float spec=.083;
     float3 shine=float3(1,.888,.734);
     float2 bump=0.;
     float wet=0.;
     float pool=0.;
     float3 glint=0.;
     [branch]if(k==503){
         // Wet sugi. Project the two faces in world space and blend around
         // the trunk instead of switching planes halfway around a bevel.
         float planeX=smoothstep(.26,.91,abs(N.x));
         float2 drift=float2(ssNoise(p.xz*1.51+p.y*.39),ssNoise(p.zx*1.64-p.y*.57))-.5;
         float2 run=p.xz+drift*.121;
         float2 uvZ=float2(run.x*.496,p.y*.194);
         float2 uvX=float2(run.y*.496+.374,p.y*.194);
         float3 bark=lerp(SS_MAP(_FellBark,uvZ),SS_MAP(_FellBark,uvX),planeX);
         float2 nZ=SS_MAP(_FellBarkN,uvZ).rg-.5;
         float2 nX=SS_MAP(_FellBarkN,uvX).rg-.5;
         float2 fibre=float2(dot(run,float2(.846,.576)),p.y);
         float ridge=ssNoise(fibre*float2(17.,1.46))*.62+ssNoise(fibre*float2(42.,3.7))*.38;
         float fine=ssNoise(fibre*float2(108.,9.12)+ridge*1.31);
         float detail=1.-smoothstep(8.,24.,dist);
         // Narrow longitudinal splits vary in width around older strips.
         float2 r=run*float2(9.71,12.32)+float2(.34,-.27)*ridge;
         float split=lerp(ssNoise(float2(r.x,p.y*.91)),ssNoise(float2(r.y,p.y*.94)),planeX);
         float phase=split+.134*(fine-.5)+.287*(ridge-.5);
         float cleft=(1.-smoothstep(.012,.125,abs(phase-.32)))*detail;
         float edge=(1.-smoothstep(.0,.115,abs(phase-.208)))*detail;
         float grain=dot(bark,float3(.316,.568,.116));
         float raised=smoothstep(.29,.604,grain+.046*(fine-.5));
         float foot=1.-smoothstep(.35,3.88,abs(grade));
         float stain=ssNoise(p.xz*3.73+p.y*.77);
         float growth=smoothstep(.547,.776,.37*stain+.21*grain+.128*speck+.426*foot);
         // Warm heartwood survives at the torn ridges. Deep grooves hold water.
         float3 wood=float3(1.,.683,.483)*raw.r;
         wood*=(.273+1.313*grain+.237*(ridge-.5)+.126*(fine-.5))*(1.-.446*cleft);
         wood*=1.-.127*foot-.096*stain;
         wood+=float3(.043,.04,.036)*(raised+edge);
         raw=lerp(wood,float3(.181,.207,.116)*(.414+.906*grain+.23*speck),growth*.713);
         float3 normalDetail=lerp(float3(nZ.x,nZ.y,0),float3(0,nX.y,nX.x),planeX);
         N=normalize(N+normalDetail*1.34);
         spec=(.034+.139*raised+.081*edge)*(1.-.71*growth)*(1.-.72*cleft);
         // Sky caught by wet, raised fibres even on the unlit side.
         float sheen=.013+.049*pow(1.-saturate(dot(N,V)),2.);
         raw+=float3(.877,.951,1.)*sheen*(.31+raised+edge)*saturate(.66+.92*N.y)*(1.-growth);
     }else if(k==501||k==513||k==515||k==526||k==527){
         float2 uv=plane*float2(1.17,.62);
         float3 grain=SS_MAP(_HFTimber,uv);
         float wob=ssNoise(uv*float2(12.,1.7))+.46*ssNoise(uv*float2(44.,9.));
         float streak=ssNoise(uv*float2(179.,7.)+wob*1.94);
         float fibre=ssNoise(uv*float2(376.,9.)+wob*3.1);
         raw*=(k==501||k==526)?.328+1.31*grain+.413*streak+.265*fibre:.69+.31*grain+.22*streak+.164*fibre;
         if(k==526)raw*=.78+.275*wob+.131*sin(uv.x*261.+wob*12.);
         if(k==513)raw*=.86+.172*ssNoise(uv*float2(37.,2.5))+.126*speck;
         if(k==527)raw*=.93+.177*ssNoise(uv*float2(61.,1.7));
         bump=float2((fibre-.5)*.117,(streak-.5)*.042);
         spec=k==513?.215:.103;
     }else if(k==500||k==505||k==521||k==517||k==523||k==529){
         float2 uv=plane*.723;
         float3 base=SS_MAP(_FellCrag,uv);
         float3 map=SS_MAP(_FellCragN,uv);
         if(k==517){
             float stone=frac(i.tag.x)*4.;
             float2 q=plane*float2(.92,.81)+float2(8.4,2.6)*stone;
             float3 chip=SS_MAP(_FellCrag,q*2.119);
             float2 fine=SS_MAP(_FellCragN,q*2.119).rg-.5;
             float grit=ssNoise(q*122.);
             float aggregate=SS_MAP(_FellMasonry,q*2.62).g;
             float wear=saturate(2.72*(aggregate-.29)+.79*(grit-.5));
             float edge=1.-smoothstep(.054,.38,i.tag.y);
             float deep=.59*ssNoise(p.xz*1.134)+.265*ssNoise(p.xz*4.15)+.145*speck;
             float height=grade-.0062+(chip.g-.41)*.021+(grit-.5)*.005+(wear-.47)*.006;
             pool=smoothstep(.343,.673,deep-height*14.1);
             wet=.151+.822*pool;
             raw*=.399+.64*base+.42*chip;
             raw*=.704+.304*grit+.381*wear-.287*wet;
             float patina=smoothstep(.23,.66,edge*(speck*.76+.302)+.32*(grit-.5)+.244*(abs(p.x)-1.22));
             raw=lerp(raw,float3(.278,.35,.114)*(.397+.631*grit+.433*wear+.27*speck),patina*.85);
             raw*=1.-.152*edge;
             float vein=abs(frac(q.x+q.y*1.64+.39*ssNoise(q*6.)+.07*ssNoise(q*39.)+.013*grit)-.5);
             float fault=(1.-smoothstep(.002,.008,vein))*saturate(1.-.22*dist)*smoothstep(.52,.68,speck*.41+stone*.7);
             raw*=1.-.487*fault;
             bump=((map.rg-.5)*.472+fine*.348+float2(.69-stone,.32-stone)*.033)*(1.-.92*pool);
             spec=.185+.387*wet;
         }else if(k==523){
             raw*=.36+.57*base.g+.35*speck;
         }else if(k==529){
             raw*=.658+.57*base.g+.22*ssNoise(plane*247.)+.127*speck;
             bump=(map.rg-.5)*.225;
         }else if(k==500){
             float grit=ssNoise(plane*149.);
             float moss=smoothstep(.56,.763,ssNoise(plane*2.4)*.46+.19*speck+.21*base.g+.17*max(0,N.y)+.139*grit);
             raw*=.333+.966*base+.264*grit;
             raw=lerp(raw,float3(.318,.417,.132)*(.21+speck*.51+base.g*.43+.52*grit),moss);
             bump=(map.rg-.5)*.623;
             wet=.28*(1.-moss);
         }else{
             float3 m=SS_MAP(_FellHeather,plane*.833);
             raw*=.367+m.g*1.27+speck*.31;
             bump=(map.rg-.5)*.686;
         }
     }else if(k==502){
         float course=frac((p.y-.086*ssNoise(plane*.8))*9.);
         raw*=.86+.185*speck+.117*ssNoise(plane*47.);
         if(N.y>.5)raw*=.793+.25*smoothstep(.0,.14,course);
         spec=.326;
     }else if(k==522){
         raw*=.62+.63*ssNoise(plane*94.);
         spec=.43;
     }else if(k==514||k==4){
         raw*=.74+.39*speck;spec=.47;
     }else if(k==519){
         raw*=.72+.41*ssNoise(plane*.35)+.182*ssNoise(plane*1.6);
     }
     float3 rip=0.;
     [branch]if((k==517||k==500||k==518)&&N.y>.52&&dist<24.){
         rip=(ssRipples(p.xz*1.487,t)+.76*ssRipples(p.zx*2.91+35.,t*1.16).yxz+
              .83*ssRipples(p.xz*2.17-19.,t*.811))*(1.-smoothstep(5.,19.,dist));
         rip*=k==518?.66:k==500?.16:lerp(.086,1.,pool);
         bump+=rip.xy*.168;
     }
     if(k==518){
         float2 f=p.xz*float2(17.,4.2)-float2(.26,7.4)*t;
         float n=ssNoise(f),m=ssNoise(f*2.13+t*.511);
         float lace=ssNoise(f*float2(4.5,2.7)+m*1.71);
         float aerate=smoothstep(.591,.86,lace*.51+m*.36+.128*n+.126*ssNoise(p.xz*13.));
         bump+=float2(n-.5,m-.5)*.49+(lace-.5)*.133;
         glint+=float3(.71,.865,.906)*(.438*aerate+smoothstep(.65,.856,.63*n+.37*m)*.352);
         raw*=.535+.41*m+1.32*SS_MAP(_FellMasonry,p.xz*1.93+bump*.037).g;wet=.809;
     }
     N=normalize(N+(abs(N.y)>.62?float3(bump.x,0,bump.y):abs(N.x)>.56?float3(0,bump.y,bump.x):float3(bump.x,bump.y,0)));
     float diff=max(0,dot(N,L));
     float open=saturate(.67+.35*N.y)*(.78+.22*smoothstep(-.06,1.88,grade));
     float3 amb=float3(.656,.746,.819)*open+float3(.089,.091,.071);
     if(k==521||k==505||k==523)raw*=float3(.923,.852,.93);
     if(k==500||k==517||k==521){
         float moss=smoothstep(.054,.21,raw.g-raw.b);
         raw=lerp(raw,dot(raw,float3(.265,.638,.097)).xxx*float3(.972,1.027,.903),moss*.266);
     }
     if(k==513)raw*=float3(.853,.898,1.008);
     if(plant){
         float green=saturate((raw.g-raw.r)*8.);
         raw*=lerp(float3(.863,.791,.832),float3(.69,.617,.701),green);
         if(k==507)raw*=lerp(float3(.899,.924,1.022),float3(1.,.979,1.),green);
         raw.b+=.032*green;
         float back=pow(saturate(dot(-V,L)),3.);
         diff=.43+.58*abs(dot(N,L))+.38*back;
         amb*=.82;
         spec=.14;
     }
     float3 c=raw*(amb+float3(1.316,1.176,.882)*diff*sunlight);
     float fres=pow(saturate(1.-dot(N,V)),3.);
     if(dist<21.&&abs(p.x)<6.7&&grade<3.6&&k!=512)c+=ssPaperLight(p,grade,N)*(.114+raw*1.56);
     c+=shine*spec*sunlight*pow(saturate(dot(N,normalize(V+L))),49.);
     c+=float3(.097,.133,.158)*spec*fres;
     if(k==16){
         float paper=ssNoise(plane*float2(4.2,2.4))*.143+.051*speck+.102*ssNoise(plane*float2(193.,93.));
         float warm=.121*sin(2.4*plane.x+.49*plane.y)+.06*sin(plane.x*6.7-plane.y*3.);
         c=raw*(.467+paper+warm+.322*sunlight*diff)+float3(.103,.053,.029);
     }
     if(k==512){
         float soft=pow(saturate(abs(dot(N,V))),.59);
         c=raw*(.729+.444*soft+.094*sin(p.y*242.)+.059*ssNoise(plane*198.))+.032;
         c+=soft*float3(.055,.082,.097);
         c*=lerp(.22,1.,Fixture(p));
     }
     if(k==524)c=raw*(.79+.25*N.y+.148*speck+.18*sunlight)+shine*pow(saturate(N.y+.31),8.)*.428;
     if(k==525)c=ssNoren(i.tag,p,N,V,raw);
     if(k==530)c=raw*(.84+.113*speck);
     if(k==516)c=raw*(.75+.43*sunlight);
     if(k==511){
         float2 petal=ssPetal(i.tag);
         float r=length(petal);
         c+=raw*(.309+.129*petal.x);
         c+=float3(.246,.225,.256)*smoothstep(.62,1.06,r);
         c=lerp(c,float3(1.,.93,.7),1.-smoothstep(.064,.166,r));
     }
     if(k==519){
         float2 q=float2(p.x+.21*p.y,p.y);
         float fold=.54*ssNoise(q*float2(.137,.047))+.31*ssNoise(q*.35)+.15*ssNoise(q*1.21);
         c=raw*(.54+.27*N.y+1.33*fold)+float3(.13,.148,.123)*smoothstep(.51,.812,fold);
     }
     if(k==520){
         float r=ssNoise(p.xz*.164+t*.024+p.y*.234);
         float wind=ssNoise(p.xz*float2(1.6,9.5)+float2(-t*.887,0.));
         c=lerp(float3(.116,.32,.294),float3(.728,.811,.771),r)+.13*wind;
         c+=shine*.34*smoothstep(.577,.827,r)*smoothstep(.54,.88,wind);
     }
     if(p.z>67.&&(k==505||k==500||plant))c=lerp(c,c*.721+float3(.019,.06,.044),smoothstep(67.,98.,p.z));
     [branch]if((k==517||k==518||k==500)&&N.y>.53&&abs(p.x)<3.58&&abs(grade)<.16&&_BelowStreet<.5&&_Survey<.5){
         float4 tread=treadWater(p,.12+.88*wet,27.);
         float2 jog=bump*.081+float2(N.x,N.z-.072)*.019+tread.xy;
         float3 reflected=_WetImage.SampleLevel(sampler_WetImage,clamp(screen+jog,.003,.997),3.73-wet*3.12).rgb;
         float coat=(.064+.473*wet+fres*(.188+.401*wet))*smoothstep(.52,.95,N.y);
         float bounce=dot(reflected,float3(.265,.638,.097));
         c=lerp(c,lerp(bounce.xxx,reflected,.824)*(.89+.095*wet),min(.807,coat));
         c=treadSheen(c+rip.z*float3(.223,.243,.269)+glint,tread);
     }
     // Ease bright sunlit leaves and paper shades into the display range.
     float3 over=max(c-.737,0.);
     c-=over*over/(over+.287);
     return float4(ssFog(c,p,-V,dist),1.);
   }
   ENDCG
  }
  Pass{
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma multi_compile_shadowcaster
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.0
   struct v2f{V2F_SHADOW_CASTER; float3 world:TEXCOORD1;float2 tag:TEXCOORD2;};
   v2f vert(SSVertex v){
       ssWind(v);v2f o;o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.tag=v.kind;
       TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;
   }
   float4 frag(v2f i):SV_Target{ssLeaf(i.tag);SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
