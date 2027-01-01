Shader "Lane/Pomegranate"{
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  sampler2D _NarLoom,_NarLeaves;
  struct NarVertex{float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 kind:TEXCOORD0;};
  float2 narUV(float2 tag){return saturate(float2(4.*(tag.x-floor(tag.x+.12)),tag.y));}
  void moveNar(inout NarVertex v){
    int k=(int)floor(v.kind.x+.12);
    float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
    float t=_Time.y;
    if(k==910){
      v.vertex.x+=.027*sin(t*1.6+p.y*.79+p.z*1.1);
    }else if(k==913||k==927||(k>=920&&k<=923)){
      float v0=k==913?1.:v.kind.y;
      v.vertex.z+=.019*v0*v0*sin(t*.81+p.x*.78+p.z*.59);
    }else if(k==911)v.vertex.x+=.005*sin(t*8.1+p.x*11.);
  }
  float leaves(float2 tag){
    if(abs(tag.x-910.125)>.21)return 1.;
    float4 sprig=tex2D(_NarLeaves,.505+.49*narUV(tag));
    clip(sprig.a-.38);return .52+sprig.r*.925;
  }
  ENDCG
  Pass{
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "AutoLight.cginc"
   struct v2f{
     float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 normal:TEXCOORD1;
     float2 tag:TEXCOORD2;float4 col:COLOR;SHADOW_COORDS(3)
   };
   v2f vert(NarVertex v){
     moveNar(v);v2f o;o.pos=UnityObjectToClipPos(v.vertex);
     o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.normal=UnityObjectToWorldNormal(v.normal);
     o.col=v.color;o.tag=v.kind;TRANSFER_SHADOW(o);return o;
   }
   Texture2D _FellBark,_FellCrag,_HFTimber,_FellCragN,_FellSlabsN,_FellMasonry,_FellSlabsARM;
   SamplerState sampler_FellBark;
   #define MAP(tex,uv) tex.Sample(sampler_FellBark,uv).rgb
   float _BelowStreet;
   float3 _NarSun;
   float hashNar(float2 p){
      float3 f=frac(p.xyx*.1031);f+=dot(f,f.yzx+33.33);return frac((f.x+f.y)*f.z);
   }
   float wash(float2 p){
     float2 cell=floor(p),u=frac(p);u=u*u*(3.-2.*u);
     return lerp(lerp(hashNar(cell),hashNar(cell+float2(1,0)),u.x),
                 lerp(hashNar(cell+float2(0,1)),hashNar(cell+1.),u.x),u.y);
   }
   float filteredGrain(float2 st){
     float footprint=max(length(ddx(st)),length(ddy(st)));
     return (wash(st)-.5)*(1.-smoothstep(.29,1.66,footprint));
   }
   float3 mountain(float3 p,float3 V,float3 N,int k,float dist){
      float2 q=abs(V.z)>.66?p.xy:p.zy;
      q.x+=p.y*.27*N.x;
      float f=MAP(_FellCrag,q*float2(.024,.013)).r-.39;
      float g=MAP(_FellCrag,q*.089).r-.39;
      float a=smoothstep(-.19,.79,dot(N,_NarSun)+.85*f+.31*g);
      float3 shade=k==915?float3(.118,.153,.146):float3(.205,.259,.271);
      float bands=MAP(_FellCrag,q*float2(.037,.009)+float2(.131*f,.11*g)).g-.453;
      float ravine=wash(q*float2(.117,.028)+float2(.27*f,0.))-.5;
      float3 rock=lerp(shade,float3(.537,.533,.441),a)+.43*f+.232*g+.195*bands+.141*ravine;
      float snow=smoothstep(.889,1.27,N.y*.74+(p.y-66.)*.0082+f+.28*g);
      if(k==916)rock=lerp(rock,lerp(float3(.581,.633,.607),float3(.876,.863,.741),a),snow);
      float fog=(k==916?.457:k==917?.252:.143)+.394*(1.-smoothstep(-41.,68.,p.y));
      float3 haze=lerp(float3(.529,.584,.545),float3(.741,.764,.7),smoothstep(38.,304.,dist));
      return lerp(rock,haze,min(.896,fog));
   }
   float4 frag(v2f i):SV_Target{
     float3 p=i.world,V=_WorldSpaceCameraPos-p;
     float dist=length(V);V/=max(.001,dist);
     float h=p.y+.072*p.z;
     if(_BelowStreet>10.5)clip(h-.015);
     int k=(int)floor(i.tag.x+.12);
     if(k==936)k=920;
     float3 N=normalize(i.normal);
     if(dot(N,V)<0.)N=-N;
     if(k>=915&&k<=917){
       float3 F=normalize(cross(ddy(p),ddx(p)));
       N=normalize(N+.471*F*sign(dot(N,F)));
       return float4(mountain(p,V,N,k,dist),1.);
     }
     float3 albedo=i.col.rgb*leaves(i.tag);
     float2 uv=narUV(i.tag);
     bool floorPlane=abs(N.y)>.64;
     float2 q=floorPlane?p.xz:abs(N.x)>abs(N.z)?p.zy:p.xy;
     float a=MAP(_FellCrag,q*.48).r-.41;
     float b=MAP(_FellCrag,q*2.92).r-.413;
     float wear=MAP(_FellMasonry,q*.214).r-.47;
     float dust=MAP(_FellCrag,q*.124).r-.43;
     // Surface deposits at three real-world scales. Fade above the pixel
     // footprint so pores, hairline fissures and fibres do not sparkle.
     float chip=filteredGrain(q*116.73);
     float fleck=filteredGrain(q*341.91);
     float strat=filteredGrain(q*float2(6.83,23.19)+3.*a);
     float mottled=.5+filteredGrain(q*2.271)*.693+.52*a+.321*b;
     float sh=SHADOW_ATTENUATION(i);
     float3 fill=float3(.676,.704,.687);
     float gloss=0.,darken=1.,lit=0.;
     float2 normal=0.;
     bool mineral=k==900||k==901||k==902||k==903||k==919||k==918;
     float luma=dot(albedo,float3(.287,.626,.087));
     // Iron oxides, ashlar, pale lime and teal deposits at the base of the blocks.
     float salt=wash(q*.547+float2(dust,.31*a))+.193*wear;
     float streak=wash(q*float2(5.8,.23)+.273*strat);
     if(mineral){
       float t=saturate(.36*salt+.311*streak+.33*mottled);
       float cold=smoothstep(.231,.832,t+.15*wear);
       float3 grey=lerp(float3(1.016,.986,.856),float3(.847,.957,.935),cold);
       float level=.294+.628*luma;
       if(k==902)level=.105+luma*.725;
       if(k==903)level=.311+.482*luma;
       if(k==919)level=.123+.828*luma;
       albedo=level*grey;
     }
     if(k==900||k==918){
       // The joint follows the stone's broken lip and does not line up
       // vertically between rows. Estimate relief in the face plane.
       float2 st=q+float2(b*.021+a*.047+.008*chip,a*.036+b*.019+.006*chip);
       st.y+=.014*strat;
       float row=floor(st.y*1.63),offset=hashNar(float2(row,12.3));
       st=float2(st.x*(.729+.296*offset)+offset*7.,st.y*1.63);
       float2 f=frac(st);float2 e=min(f,1.-f)*float2(.845,.457);
       float d=min(e.x,e.y);
       float m=hashNar(floor(st));
       float shell=saturate(.44-1.879*chip-1.19*b);
       float edge=smoothstep(.002,.009+(.018+.029*shell)*max(0.,.5-a-b),d);
       float lip=(1.-smoothstep(.004,.027,d))*(f.y<.5?-.27:.29);
       float cut=lerp(.819+.104*chip+.083*fleck,1.,edge)+lip*.31*step(e.y,e.x);
       float discolor=smoothstep(.59,1.04,mottled+strat*.38+.223*m);
       albedo*=lerp(float3(.932,.885,.828),float3(1.045,1.053,1.047),discolor);
       float blocks=lerp(.926,1.097,m);
       albedo*=lerp(1.,cut,1.-smoothstep(21.,56.,dist))*blocks;
       albedo*=1.+a*.38+b*.31+wear*.32+dust*.37;
       float run=saturate(.3+.537*streak+.29*(salt-.5)+.523*a+.232*b);
       float weep=(1.-smoothstep(.12,1.4,h-.55*run))*.44+.174*smoothstep(.72,.93,streak);
       albedo*=lerp(1.,float3(.405,.556,.504),weep);
       albedo*=.892+.182*run;
       normal=MAP(_FellCragN,q*.641).rg-.5;
       normal+=float2(chip,st.y-floor(st.y)-.5)*float2(.151,.245);
       albedo*=1.+.163*strat;
       albedo*=1.-.089*(1.-smoothstep(.0,.061,d))*shell;
       if(k==918)darken=.29;
     }else if(k==903||k==902||k==901||k==919){
       float relief=MAP(_FellSlabsARM,q*.36).r;
       albedo*=.91+.524*a+.414*b+.37*wear+.317*dust+.108*relief;
       normal=MAP(_FellCragN,q*.862).rg-.5;
       if(k==903){
         albedo*=.92+relief*.144+.361*a;
         normal+=.376*(MAP(_FellSlabsN,q*.352).rg-.5);
         float rut=smoothstep(.52,.913,mottled+.286*chip+.197*strat+.122*abs(p.x));
         float moss=smoothstep(1.41,2.94,abs(p.x)+.468*a+.329*chip+.588*(salt-.39));
         albedo*=lerp(1.,float3(.81,.812,.747),rut);
         albedo*=lerp(1.,lerp(float3(.532,.639,.571),float3(.713,.768,.634),salt),moss);
         albedo+=float3(.036,.107,.112)*smoothstep(.497,.883,moss*(.83*streak+.724*chip+.265*strat));
         albedo*=1.+.198*strat+.078*chip;
         // Mineral veins and oxidised seams run through the worn flagstones.
         float seam=filteredGrain(q*float2(4.1,1.711)+float2(.53*a,.36*strat));
         float trace=1.-smoothstep(.004,.035,abs(seam+.266+.11*strat+.057*b));
         albedo*=1.-.197*trace;
       }
     }else if(k==924){
       albedo=luma*float3(.839,.896,.891)+.043;
       float2 st=q*float2(3.1,4.5);st.x+=.5*floor(st.y);
       float2 edge=abs(frac(st)-.5);
       albedo*=(.971+.47*a+.317*wear)*(1.-.411*smoothstep(.431,.48,max(edge.x,edge.y))*(1.-smoothstep(22.,53.,dist)));
     }else if(k==904||k==925){
       albedo=lerp(luma.xxx,albedo,.293);
       float3 board=k==904?MAP(_HFTimber,q*float2(1.08,.41)):MAP(_FellBark,q*.51);
       float grain=filteredGrain(q*float2(187.,8.37)+.991*a);
       float knot=filteredGrain(q*float2(39.41,3.13)+float2(2.11*strat,.106*a));
       albedo*=.66+1.067*board.r+.371*a+.416*grain+.319*knot+.211*fleck;
       albedo+=.109*smoothstep(.371,.656,grain+.29*knot+.39*a+.237*chip)*float3(1.,.63,.396);
     }else if(k>=920&&k<=923||k==926||k==927){
       if(k==923){
         albedo*=float3(.925,.893,.748);
         float stripe=abs(uv.x-.5);
         if(stripe>.394&&stripe<.445&&abs(stripe-.416)>.009)albedo*=float3(.626,.112,.156);
       }else{
         float tile=k==926?3.:k-920.;
         float2 atlas=float2((tile+.008+uv.x*.984)*.25,.007+.986*uv.y);
         if(k==927){atlas.y=lerp(.06,.916,frac(uv.x*4.));atlas.x=.004+.243*uv.y;}
         albedo*=tex2D(_NarLoom,atlas).rgb;
         if(k==926)albedo*=.841;
       }
       fill+=.054;
       if(k!=923&&k!=926){
         float dye=smoothstep(.06,.267,albedo.r-albedo.g);
         float loss=saturate(.078+.134*wash(q*8.)+.084*chip+.093*b);
         albedo=lerp(albedo,lerp(float3(.371,.316,.241),float3(.55,.475,.347),salt),loss);
         albedo*=lerp(float3(.97,1.,.924),float3(.872,1.064,1.153),dye);
       }
       albedo*=.986+.28*b+.121*a;
       float thread=(sin(uv.x*1870.)+cos(uv.y*2689.))*.072;
       float nap=filteredGrain(q*float2(516.,151.)+.69*chip);
       albedo*=1.+thread*(1.-smoothstep(.5,2.,dist))+.197*chip+.327*nap+.083*strat;
       albedo+=.146*pow(1.-saturate(dot(N,V)),3.)*float3(1.,.624,.421);
       if(k==923){
         float s=min(uv.x,1.-uv.x);
         float lace=smoothstep(.383,.426,abs(s-.5))*(1.-smoothstep(.471,.485,abs(s-.5)));
         albedo*=lerp(1.,float3(.64,.29,.18),lace*step(.69,abs(sin(uv.y*61.+330.*s))));
       }
     }else if(k==905||k==906||k==908){
       albedo*=1.024+.28*a+.25*b;
       gloss=k==905?.27:k==906?.42:.84;
       if(k==905){
         albedo=lerp(float3(.96,.913,.795)*luma,albedo,.63);
         float turned=filteredGrain(float2(q.x*1.446,p.y*202.+.552*strat));
         float glaze=saturate(.73+1.73*turned+.63*chip+.814*a);
         albedo*=.94+.285*turned+.244*chip+.206*fleck+.131*strat;
         albedo+=float3(.206,.091,.049)*smoothstep(.39,.593,fleck+.493*chip);
         gloss=.091+.23*glaze;
         normal=float2(.037*chip,.146*turned+.088*fleck);
       }else{
         float skin=MAP(_FellCrag,q*7.47).r-.42;
         float pit=smoothstep(.331,.577,fleck+chip*.49+.225*a);
         float blush=filteredGrain(q*18.72+chip*.329);
         albedo*=.963+.354*skin+.155*dust+.201*chip+.258*blush+.103*fleck;
         if(k==906){
           float yellow=smoothstep(.179,.64,blush+.661*a+.241*chip);
           albedo+=float3(.202,.119,.03)*yellow;
           albedo=lerp(albedo,float3(.979,.56,.196),.348*pit);
           normal=float2(chip*.068,fleck*.104);
         }else albedo*=float3(1.06,.818,.917);
         albedo.g+=.041*smoothstep(.0,.31,skin+a*.44);
         fill+=float3(.053,.019,.024);
         albedo*=float3(.858,.922,1.011);gloss=k==908?.594:.169;
       }
     }else if(k==16){
       albedo=lerp(albedo*.383,float3(.427,.427,.413),.744*smoothstep(-.29,.561,reflect(-V,N).y));
       gloss=.262;
     }else if(k==907||k==4){gloss=.349;albedo=lerp(luma.xxx,albedo,.561)*(.852+.581*a+.494*b);}
     else if(k==910){fill+=.047;albedo=lerp(luma.xxx,albedo,.59)*float3(.717,.949,.866)*(1.+.253*a);}
     else if(k==930||k==931){
       // Wool and linen have distinct grazing response.
       float yarn=filteredGrain(q*float2(462.,139.)+.761*strat);
       albedo*=.971+.211*strat+.294*yarn+.232*a+.153*chip;
       float sheen=pow(1.-saturate(dot(N,V)),3.3);
       albedo+=sheen*(k==931?.083:.052);
       if(k==930){
         float edge=smoothstep(-.202,1.,dot(N,normalize(float3(.5,.72,-.73))));
         albedo*=.666+.767*edge;
         albedo+=float3(.008,.016,.021)*edge;
         albedo+=.029*smoothstep(.29,.57,chip+.423*fleck+.654*b);
       }
     }else if(k==937){
       // Recessed ochre pigment and remnants of an illuminated vine border.
       float2 uvw=float2(p.z-3.15,p.y-2.83);
       float2 d=float2(abs(uvw.x)-1.354,uvw.y);
       float r=length(d),a0=atan2(d.y,d.x);
       float vine=1.-smoothstep(.001,.009,abs(r-.595+.032*sin(a0*29.)));
       albedo=lerp(albedo,float3(.89,.637,.286),vine);
       albedo*=.798+.83*a+.711*b+.583*chip+.415*strat+.421*wear;
       albedo*=1.-.451*smoothstep(.402,.883,r);
       albedo+=float3(.131,.086,.048)*step(.398,strat+b+.443*chip);
       fill+=float3(.032,.017,0.);
     }else if(k==934){
       // Edge of lane, patches of worn earth showing through the grass.
       albedo=lerp(float3(.379,.431,.387),float3(.768,.736,.581),salt+.72*b+1.233*chip+.582*fleck+.488*strat);
       albedo+=float3(.0,.153,.173)*smoothstep(.49,.83,streak+.42*strat);
       // Soft contact beneath the workbench and hanging cloth.
       float2 yard=p.xz+float2(4.646,-1.859);
       float2 feet=abs(yard)-float2(.235,.708);
       float penumbra=.438*exp(-dot(yard*float2(6.,1.31),yard));
       penumbra+=.279*exp(-48.*dot(feet,feet));
       float2 loom=yard-float2(.518,2.561);
       penumbra+=.564*exp(-dot(loom*float2(4.,2.4),loom));
       darken=1.-penumbra;
     }else if(k==935){
       albedo*=lerp(float3(.412,.513,.411),float3(.811,.847,.644),mottled+.362*chip);
     }
     if(k==900||k==901||k==902||k==903||k==918||k==919){
       float pore=smoothstep(.279,.533,-chip-.397*fleck-.328*b-.183*strat);
       float vein=1.-smoothstep(.019,.081,abs(strat+.671*a+.233*b+.056*chip+.182));
       float patina=1.-.281*pore+.181*fleck+.096*chip+.066*vein;
       albedo*=patina*(1.+.113*(mottled-.48));
       normal+=float2(chip+.31*fleck,fleck-.26*chip)*.156;
       if(k==919)albedo*=1.+.23*strat;
       if(k==900||k==919||k==901){
         float bloom=1.-smoothstep(.0,1.3,h+.39*strat+.29*a-.33*streak);
         float mineralSalt=smoothstep(.292,.951,salt+.51*a+.881*b+.829*chip+.351*strat);
         float deposit=bloom*saturate(.224+chip+2.3*mineralSalt-1.012)*smoothstep(.11,.84,mottled+.477*chip+.41*strat);
         deposit*=.57*(1.-smoothstep(49.,54.,p.z))*(floorPlane?.11:1.);
         albedo=lerp(albedo,albedo*float3(.531,.824,.816)+float3(.003,.14,.163),deposit);
         float base=1.-smoothstep(.016,.126,abs(.192-streak-.642*chip-.269*strat-.294*mottled));
         albedo*=1.-base*.203;
       }
       if(k==900){
         // Uneven limewash is chipped at damp joints and sun-exposed corners.
         float scale=smoothstep(.68,1.07,mottled+.33*chip+.29*strat+.427*wear+.173*streak);
         albedo=lerp(albedo,float3(.739,.745,.693)+.522*b+.421*chip,.374*scale);
         float lintel=1.-smoothstep(.0,.391,abs(h-2.568));
         if(abs(p.z-3.15)<2.76&&p.x<-5.79)albedo*=1.-lintel*.19;
       }
     }
     if(floorPlane)N=normalize(N+float3(normal.x,0,normal.y)*.721);
     else N=normalize(N+(abs(N.x)>abs(N.z)?float3(0,normal.y,normal.x):float3(normal.x,normal.y,0))*.53);
     float nl=saturate(dot(_NarSun,N));
     if(k==910)nl=.33+.67*abs(dot(_NarSun,N));
     float sky=.917+.083*N.y;
     float foot=lerp(.73,1.,smoothstep(-.027,.408,h));
     if(k==903||k==901||dist>39.)foot=1.;
     float direct=(.164+.836*sh)*(.167+.833*nl);
     // Broad skylight behind pale high cloud. Shelter beneath each span
     // interrupts the light on the lane and the walls at walking height.
     if(p.x>3.51&&p.x<8.45&&abs(p.z-23.)<2.31&&h<5.1){
       float shade=smoothstep(4.42,7.67,p.x)*(1.-smoothstep(1.79,2.312,abs(p.z-23.)));
       fill*=lerp(float3(1.,1.,1.),float3(.391,.336,.329),shade);
       direct*=1.-shade;
     }
     float span=min(abs(p.z-14.33),abs(p.z-33.82));
     float shadow=(1.-smoothstep(.36,2.85,span+.18*p.x))*(1.-smoothstep(2.,6.,h));
     float sunbreak=smoothstep(-.49,.86,.58*sin(.315*p.z+.35*p.x-.53*h)+.375*cos(.83*p.x+.41*h+.21*p.z));
     if(mineral||k==934||k==935){
       fill*=lerp(float3(.872,.882,.929),float3(1.193,1.134,1.09),sunbreak);
       fill*=1.-.318*shadow;
       direct*=1.-.877*shadow;
       if(k==903)fill*=1.-.186*smoothstep(1.15,3.31,abs(p.x));
     }
     float3 col=albedo*darken*(fill*sky*foot+direct*float3(.384,.346,.238));
     // Indirect skylight skims the rough surface even in the cast shadow.
     col*=1.+(.079*N.x+.041*N.y-.041*N.z);
     if(k==930)col*=.827;
     float3 r=reflect(-V,N);
     col+=gloss*(sh*pow(saturate(dot(r,_NarSun)),52.)+.213*pow(1.-saturate(dot(V,N)),4.)+.119*saturate(r.y));
     float3 delta=p-float3(5.821,.023,23.);
     float lamps=1.-smoothstep(.4,2.47,length(delta*float3(1.,.86,.83)));
     col+=lamps*albedo*float3(.164,.093,.041)*(.93+.07*sin(7.*_Time.y))*lerp(.35,1.,Fixture(p));
     if(k==911)col=float3(1.32,.906,.376)*lerp(.35,1.,Fixture(p));
     col+=float3(.006,.009,.011);
     col-=max(0.,col-.764)*.54;
     float fog=1.-exp(-max(0.,dist-5.)*.00557);
     float3 haze=lerp(float3(.462,.504,.451),float3(.711,.722,.653),smoothstep(51.,161.,dist));
     return float4(lerp(col,haze,min(.89,fog)),1.);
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
   struct v2f{V2F_SHADOW_CASTER;float2 tag:TEXCOORD2;};
   v2f vert(NarVertex v){
     moveNar(v);v2f o;o.tag=v.kind;
     TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;
   }
   float4 frag(v2f i):SV_Target{leaves(i.tag);SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
