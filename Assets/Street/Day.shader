Shader "Lane/Day"{
 SubShader{
  Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
  Cull Off ZWrite Off
  Pass{
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   float _Season;
   float3 _Haze,_High;
   float _Undertow,_LaneDusk, _TerraceLight, _Rainport, _Jacaranda, _Clockhaven, _Orbit, _Rime, _Trio;
   struct v2f {float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
   v2f vert(float4 v:POSITION){v2f o;o.pos=UnityObjectToClipPos(v);o.dir=v.xyz;return o;}
   float h(float2 p){
    float3 q=frac(p.xyx*.1031); q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);
   }
   float n(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);
    return lerp(lerp(h(i),h(i+float2(1,0)),f.x),lerp(h(i+float2(0,1)),h(i+1),f.x),f.y);
   }
   float cloud(float2 p){
    float c=0, a=.53;
    [unroll]for(int i=0;i<7;i++){c+=n(p)*a;p=mul(float2x2(1.64,-1.31,1.31,1.64),p)+19.52;a*=.49;}
    return c;
   }
   #include "Planetarium.cginc"
   #include "Cirrus.cginc"
   #include "Overhead.cginc"
   float4 frag(v2f i):SV_Target{
    float3 v=normalize(i.dir);
    float sun=pow(saturate(dot(v,normalize(float3(.73,1,.51)))),6);
    float up=max(v.y,0);
    if(_Undertow>.5)return float4(overhead(v,up),1.);
    if(_Season>9.5)return float4(lerp(float3(.03,.047,.054),_Haze,saturate(.56+.38*v.y)),1.);
    if(_Season>.5){
     int s=(int)(_Season+.2);
     float2 q=v.xz/(up+.115)*float2(s==2?.77:1.68,s==1?6.9:s==8?1.91:3.31)+s*24.19;
     q.x+=_Time.y*(s==4?.016:.003);
     float a=cloud(q),b=cloud(q+.084);
     float3 sky=lerp(_Haze,_High,1.-exp(-up*3.4));
     float c=smoothstep(s==4?.27:.455,s==4?.74:.64,a);
     float3 vapor=s==4?float3(.79,.84,.85):s==8?float3(.84,.87,.7):float3(1.,.955,.864);
     sky=lerp(sky,vapor*(.79+.24*saturate(.56+4.*(a-b))),c*smoothstep(.008,.112,up));
     float sunDist=distance(v,normalize(float3(s==2?.18:-.14,s==2?.295:.22,1.)));
     if(s==2){
       float r=.137;
       sky+=float3(.153,.11,.086)*exp(-sunDist*4.);
       sky=lerp(sky,float3(1.,.948,.788),1.-smoothstep(r,r+.002,sunDist));
       float2 st=v.xz/(up+.35)*154.;
       sky+=.68*step(.989,h(floor(st)))*(1.-smoothstep(.02,.236,length(frac(st)-.5)))*smoothstep(.3,.67,up);
     }
     if(s==9){
       float light=pow(saturate(dot(v,normalize(float3(.37,.78,1.)))),8.);
       float overcast=smoothstep(.30,.628,a+.127*(cloud(q*.47)-.45));
       sky=lerp(lerp(_Haze,_High,1.-exp(-up*3.93)),.866+.115*saturate(.5+3.*(a-b)),overcast*smoothstep(.055,.25,up))+.17*light;
     }
     if(s==1||s==8)sky+=float3(.39,.26,.079)*exp(-3.*sunDist);
     return float4(sky+.006*(h(i.pos.xy)-.5),1.);
    }
    if(_Trio>.5){
     float2 q=v.xz/(up+.17)*float2(1.98,4.34)+float2(19.76-_Time.y*.003,2.31);
     float f=cloud(q),g=cloud(q+.093);
     float3 sky;
     if(_Trio<1.5){
      sky=lerp(float3(1.,.825,.635),float3(.333,.585,.745),smoothstep(.04,.698,up+.183*(f-.5)));
      float c=smoothstep(.461,.661,f)*smoothstep(.016,.143,up);
      sky=lerp(sky,lerp(float3(.952,.819,.726),float3(1.,.961,.873),saturate(.51+3.*(f-g))),c);
      sky+=float3(.237,.147,.073)*pow(saturate(dot(v,normalize(float3(-.77,.37,.53)))),6.);
     }else if(_Trio<2.5){
      sky=lerp(float3(1.,.518,.244),float3(.483,.316,.421),smoothstep(-.005,.19,up+.034*(f-.56)));
      sky=lerp(sky,float3(.086,.142,.297),smoothstep(.086,.527,up+.136*(f-.5)));
      sky=lerp(sky,float3(.022,.046,.136),smoothstep(.48,1.,up));
      sky+=float3(.11,.053,.068)*smoothstep(.49,.69,f)*smoothstep(.06,.38,up);
      float2 star=v.xz/(up+.36)*264.;
      sky+=.529*step(.994,h(floor(star)))*(1.-smoothstep(0.,.264,length(frac(star)-.5)))*smoothstep(.27,.671,up);
     }else{
      sky=lerp(float3(.892,.946,.932),float3(.161,.557,.834),1.-exp(-3.72*up));
      sky=lerp(sky,float3(.093,.398,.689),smoothstep(.255,.973,up));
      float m=smoothstep(.551,.603,f-.177*up);
      sky=lerp(sky,float3(.986,.985,.945)*(.85+.198*saturate(.62+4.14*(f-g))),m*smoothstep(.018,.148,up));
     }
     return float4(sky+.006*(h(i.pos.xy)-.5),1.);
    }
    if(_Rime>.5){
     float2 q=v.xz/(up+.22)*float2(1.54,3.69)+float2(2.92-.004*_Time.y,9.91);
     float f=cloud(q),strata=cloud(q*2.21+.51*f);
     float a=smoothstep(.075,.887,up+.389*(f-.51));
     float3 sky=lerp(float3(.851,.856,.862),float3(.348,.462,.545),a);
     sky+=smoothstep(.05,.36,up)*(.19*(f-.49)+.116*(strata-.48));
     float delta=distance(v,normalize(float3(.775,.397,1.)));
     sky+=float3(.306,.222,.116)*exp(-3.51*delta);
     sky+=.114*exp(-14.6*delta)+.181*(1.-smoothstep(.022,.032,delta+.011*(strata-.5)));
     return float4(sky+(h(i.pos.xy)-.5)*.006,1);
    }
    if(_Aero>.5)return float4(morning(v,up)+(h(i.pos.xy)-.5)*.003,1);
    if(_Orbit>.5)return float4(orbitSky(v,up)+(h(i.pos.xy)-.5)*.005,1);
    if(_Clockhaven>.5){
     // A gap over the eastern roofs. The sun is still below the cloud shelf.
     float east=smoothstep(-.71,.95,v.z-.34*v.x);
     float3 pearl=lerp(float3(.481,.626,.686),float3(.966,.704,.443),east);
     float3 sky=lerp(pearl,float3(.283,.496,.595),smoothstep(.033,.423,up));
     sky=lerp(sky,float3(.121,.226,.304),smoothstep(.371,.98,up));
     float2 q=v.xz/(up+.16)*float2(1.89,4.65)+float2(3.25-_Time.y*.006,13.752);
     float f=cloud(q);
     float g=cloud(q*2.39+f*.78);
     float edge=.7*f+.3*g+.153*smoothstep(.38,.77,up);
     float3 cloudLight=lerp(float3(.991,.773,.511),float3(.182,.293,.379),smoothstep(.12,.495,up+.242*(edge-.49)));
     float3 overcast=lerp(sky,cloudLight,smoothstep(.352,.641,edge)*smoothstep(.104,.35,up));
     float3 rim=float3(1.,.694,.347)*.222*east*exp(-abs(up-.189+.098*(f-.5))*14.);
     float delta=distance(v,normalize(float3(-.182,.149,1.)));
     overcast+=rim*.39+.21*float3(1.,.53,.23)*exp(-8.3*delta);
     overcast+=float3(.46,.592,.456)*(1.-smoothstep(.034,.039,delta));
     return float4(overcast+.006*(h(i.pos.xy)-.5),1.);
    }
    if(_Jacaranda>.5){
     float back=saturate(dot(v,normalize(float3(.51,1,-.56))));
     float3 sky=lerp(float3(.98,.909,.792),float3(.129,.599,.865),1.-exp(-6.3*up));
     sky=lerp(sky,float3(.036,.282,.612),smoothstep(.165,.966,up));
     // A low bank of sunlit cumulus beyond the mountains. Leave the zenith clear.
     float2 q=v.xz/(up+.225)*float2(2.38,3.18)+float2(5.75-.0031*_Time.y,24.18);
     float f=cloud(q);
     float g=cloud(q+float2(.096,.099));
     float threshold=.534+.156*smoothstep(.187,.456,up)+.155*smoothstep(.851,.995,v.z);
     float cover=smoothstep(threshold-.032,threshold+.064,f)*smoothstep(.028,.14,up)*(1.-smoothstep(.30,.57,up));
     float shine=saturate(.74+2.9*(f-g)+.92*(up-.21));
     sky=lerp(sky,lerp(float3(.723,.782,.862),float3(1.024,1.012,.976),shine),cover);
     sky+=float3(.26,.162,.074)*pow(back,6)+.35*pow(back,58);
     return float4(sky+.005*(h(i.pos.xy)-.5),1);
    }
    if(_Rainport>.5){
     float2 q=v.xz/(up+.135)*float2(.84,1.41)+float2(4.37-_Time.y*.004,15.92);
     float f=cloud(q);
     float g=cloud(q*2.58+f*.71);
     float3 sky=lerp(float3(.20,.345,.374),float3(.011,.044,.081),smoothstep(.085,.82,up));
     sky*=.48+.85*smoothstep(.23,.76,.63*f+.37*g);
     sky+=float3(.117,.134,.117)*pow(saturate(dot(v,normalize(float3(-.28,.26,1.)))),12.);
     sky+=float3(.139,.062,.022)*pow(saturate(dot(v,normalize(float3(.87,.14,.61)))),10.);
     return float4(sky+.005*(h(i.pos.xy)-.5),1);
    }
    if(_LaneDusk>.5){
     // Thin strips of cirrus, still catching the sun below the horizon.
     float west=smoothstep(-.63,.95,v.z+.24*v.x);
     float2 q=v.xz/(up+.085)+float2(5.39-_Time.y*.0016,14.7);
     float f=cloud(q*float2(.68,1.72));
     float wisps=cloud(q*float2(.93,4.393)+.53*f);
     float3 gold=lerp(float3(.82,.524,.576),float3(1.,.731,.498),west);
     float3 coral=lerp(gold,float3(.891,.456,.541),smoothstep(.055,.238,up));
     float3 sky=lerp(coral,float3(.333,.343,.633),smoothstep(.11,.476,up));
     sky=lerp(sky,float3(.061,.105,.27),smoothstep(.351,.918,up));
     float band=smoothstep(.416,.626,lerp(f,wisps,.43))*smoothstep(.07,.198,up);
     float3 hue=lerp(float3(.984,.535,.417),float3(.265,.244,.465),smoothstep(.129,.453,up)+.13*(f-.5));
     sky=lerp(sky,hue,band*.78)+float3(.239,.135,.089)*smoothstep(.46,.66,wisps)*band;
     sky+=.084*float3(1.,.652,.34)*exp(-pow(abs(up-.137)*16.,2.))*west;
     float2 stars=v.xz/(.86+up)*341;
     float pin=h(floor(stars));
     float star=1.-smoothstep(.04,.269,length(frac(stars)-.5));
     sky+=step(.986,pin)*star*.48*smoothstep(.256,.76,up)*(1.-band);
     float3 moon=normalize(float3(.082,.398,1));
     float md=distance(v,moon);
     float crescent=(1-smoothstep(.016,.0176,md))*smoothstep(.0164,.0187,distance(v,normalize(moon+float3(-.008,.003,0))));
     sky+=float3(.82,.703,.56)*(crescent*.935+exp(-41*md)*.142);
     return float4(sky+(h(i.pos.xy)-.5)*.004,1);
    }
    if(_TerraceLight>.5){
     float2 q=v.xz/(up+.128)*float2(1.04,2.51)+float2(9.76-_Time.y*.0038,15.82);
     float f=cloud(q),g=cloud(q*2.18+f*.51);
     float coverage=smoothstep(.356,.598,.69*f+.31*g);
     float3 slate=lerp(float3(.766,.797,.824),float3(.196,.338,.456),smoothstep(.013,.682,up));
     float3 bank=lerp(float3(.948,.925,.868),float3(.436,.507,.604),smoothstep(.406,.716,f+.26*(g-.49)));
     float clear=smoothstep(.013,.216,up);
     return float4(lerp(float3(.974,.874,.725),lerp(slate,bank,coverage),clear),1);
    }
    float3 sky=lerp(float3(.91,.928,.917),float3(.20,.556,.849),1-exp(-up*3.05));
    sky+=float3(.32,.201,.103)*sun;
    float2 uv=(v.xz/(up+.085))*1.43+float2(6.81,3.21)+float2(-.002,0)*_Time.y;
    float f=cloud(uv)-.49;
    float a=smoothstep(-.039,.088,f)*smoothstep(-.009,.136,up);
    float lit=saturate(.66+(f+.49-cloud(uv+float2(.12,.044)))*2.5+f*.8);
    float3 cumulus=lerp(float3(.675,.786,.899),float3(1.,.997,.958),lit);
    sky=lerp(sky,cumulus,a*.92);
    return float4(sky,1);
   }
   ENDCG
  }
 }
}
