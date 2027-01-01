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
   #include "Dawn.cginc"
   float _Season,_SporeCity,_BloomVeil;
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
   #include "Midday.cginc"
   #include "OpalSky.cginc"
   #include "FellSky.cginc"
   #include "ShowerSky.cginc"
   #include "WoodcutSky.cginc"
   #include "GorgeSky.cginc"
   #include "ArlesSky.cginc"
   #include "RidgeSky.cginc"
   float4 frag(v2f i):SV_Target{
    float3 v=normalize(i.dir);
    float sun=pow(saturate(dot(v,normalize(float3(.73,1,.51)))),6);
    float up=max(v.y,0);
    if(_SporeCity>.5){
     float3 c=lerp(float3(.91,.94,.76),float3(.18,.70,.72),sqrt(up));
     float r=cloud(v.xz/(up+.19)*1.42); c+=.38*(r-.39);
     c+=.58*float3(1,.88,.56)*pow(saturate(dot(v,normalize(float3(.61,1,-.34)))),12);
     return float4(lerp(c,lerp(float3(.99,.65,.29),float3(.1,.8,.87),smoothstep(.18,.72,r)),_BloomVeil),1);}
    if(_Undertow>.5)return float4(overhead(v,up),1.);
    if(abs(_Season-1.)<.25){
     // Coal smoke over the plain against the low light of the furnaces.
     float2 p=v.xz/(up+.155)*float2(1.43,3.2)+float2(_Time.y*.002,3.);
     float overcast=cloud(p);
     float plume=exp2(-3.7*length(v-float3(.309,.067,.946)));
     float3 c=lerp(_High,_Haze,exp2(-9*up));
     c+=float3(.032,.037,.048)*(overcast-.46)*1.85;
     c+=float3(.174,.085,.028)*plume*exp2(-up*6.)*(.48+overcast);
     // A cold patch of thinner cloud behind the village relay.
     float town=exp2(-5.2*length(v-normalize(float3(-1.,.25,.075))));
     float scud=cloud(1.48*p.yx+overcast*.93);
     float3 veil=float3(.254,.252,.228)*town*(.52+.8*scud+.36*overcast);
     c+=veil+float3(.054,.031,.013)*exp2(-up*8.)*saturate(-v.x);
     // Keep a thin band of haze behind the skyline. The moon and stars retain their own intensities.
     c*=lerp(.86,.70,smoothstep(.015,.36,up));
     float3 lunar=normalize(float3(-1.,.604,-.38));
     float radius=length(v-lunar);
     float dark=length(v-normalize(lunar+float3(.002,.005,.0018)));
     float crescent=(1.-smoothstep(.007,.0085,radius))*smoothstep(.0071,.0085,dark);
     c+=float3(.83,.72,.48)*(crescent+.34*exp2(-143.*radius)+.085*exp2(-24.*radius));
     float2 grid=v.xz/(1.+up)*127.;
     float m=h(floor(grid));
     c+=.45*smoothstep(.991,1.,m)*(1.-smoothstep(.02,.083,length(frac(grid)-.5)))
         *smoothstep(.13,.67,up)*(1.-smoothstep(.37,.61,overcast));
     return float4(c+.003*(h(i.pos.xy)-.5),1.);
    }
    if(abs(_Season-23.)<.25){
     // Last light in the Gravina. A low layer of thin cloud catches a
     // little of the light from town, leaving the higher vault clear.
     float west=saturate(.54+.46*dot(v,normalize(float3(.32,.09,1.))));
     float2 q=v.xz/(up+.29)*float2(1.34,3.98)+float2(2.91-_Time.y*.0012,8.33);
     float sheet=cloud(q);
     float wisp=cloud(q*float2(1.26,2.7)+.34*sheet);
     float layer=smoothstep(.34,.72,.65*sheet+.35*wisp)*smoothstep(.012,.15,up)*(1.-smoothstep(.25,.64,up));
     float3 sky=lerp(float3(.142,.263,.646),_High,pow(smoothstep(.01,1.07,up),.79));
     sky+=float3(.066,.081,.122)*west*exp(-abs(up-.17)*3.3);
     sky+=float3(.019,.007,.004)*west*exp(-up*9.);
     sky=lerp(sky,float3(.166,.234,.519)+.096*(sheet-.5),.178*layer);
     // A stereographic projection keeps the stars fixed through a full turn.
     float2 cells=v.xz/(1.+up)*126.;
     float2 cell=floor(cells);
     float mag=h(cell);
     float2 offset=.24+.52*float2(h(cell+9.73),h(cell-15.32));
     float distanceToStar=length(frac(cells)-offset);
     float core=1.-smoothstep(.016,.105,distanceToStar);
     float stars=smoothstep(.985,1.,mag)*core*smoothstep(.19,.61,up)*(1.-layer);
     sky+=float3(.51,.55,.59)*stars;
     return float4(sky+(h(i.pos.xy)-.5)*.004,1.);
    }
    if(abs(_Season-19.)<.25)return float4(ridgeSky(v),1.);
    if(abs(_Season-21.)<.25)return float4(gorgeSky(v),1.);
    if(abs(_Season-22.)<.25)return float4(arlesSky(v),1.);
    if(abs(_Season-20.)<.25)return float4(woodcutSky(v),1.);
    if(abs(_Season-18.)<.25)return float4(showerSky(v),1.);
    if(abs(_Season-13.)<.25){
     // No time input. The narrow strip above the railway is the last yellow.
     // Low-frequency colour follows the viewing direction without a longitude seam.
     float m=n(v.xz*3.4+v.y*float2(1.6,5.1))-.5;
     float haze=n(v.xy*5.3+v.z*float2(-2.6,2.8))-.5;
     float key=pow(saturate(dot(v,normalize(float3(.61,.042,.79)))),3.);
     float y=v.y+.011*m+.005*haze-.029*key;
     float3 horizon=lerp(float3(.989,.751,.321),float3(1.,.89,.54),key);
     float3 sky=lerp(horizon,float3(.58,.623,.341),smoothstep(-.014,.153,y));
     sky=lerp(sky,float3(.12,.358,.285),smoothstep(.062,.289,y));
     sky=lerp(sky,float3(.035,.172,.19),smoothstep(.198,.544,y));
     sky=lerp(sky,float3(.039,.092,.13),smoothstep(.474,.962,y));
     float scumble=.021*m+.012*haze;
     return float4(sky+float3(1.,.99,.723)*scumble,1.);
    }
    if(abs(_Season-17.)<.25)return float4(sunriseSky(v,_BelowStreet),1.);
    if(abs(_Season-16.)<.25)return float4(opalSky(v),1.);
    if(_Season>14.5)return float4(fellSky(v),1.);
    if(_Season>13.5){
     // Higher cloud is still lit over the post office. A darker, lower
     // layer travels across it in the onshore breeze.
     float3 light=normalize(float3(.137,.348,1.));
     float forwardGlow=pow(saturate(dot(light,v)),4.);
     float spread=length((v-light)*float3(.82,1.54,.82));
     float west=smoothstep(-.71,.94,v.z+.153*v.x);
     float t=_Time.y;
     float2 high=v.xz/(.21+up)*float2(1.11,2.54)+float2(8.345-.0022*t,5.212-.00061*t);
     float2 low=v.xz/(.182+up)*float2(1.66,2.18)+float2(12.06-.0062*t,7.085-.0013*t);
     float sheet=cloud(high);
     float curls=cloud(low*2.12+sheet);
     float shelf=cloud(low+.24*curls);
     float edge=cloud(low+float2(.035,.09));
     float veil=.69*shelf+.19*curls+.12*sheet+.109*smoothstep(.09,.64,up);
     float gap=.162*forwardGlow*exp(-spread*2.1);
     float frame=smoothstep(.36,.659,veil-gap)*smoothstep(.014,.209,up);
     float3 horizon=lerp(float3(.582,.673,.705),float3(1.,.748,.511),west);
     float3 dusk=lerp(horizon,float3(.363,.516,.61),smoothstep(.045,.491,up+.24*(sheet-.5)));
     dusk=lerp(dusk,float3(.21,.33,.437),smoothstep(.442,.973,up));
     dusk+=float3(.386,.229,.099)*forwardGlow*exp(-spread*1.8);
     float rim=saturate(.36+3.2*(edge-shelf)+.61*(.56-veil));
     float3 rain=lerp(float3(.213,.3,.38),float3(.491,.579,.634),rim);
     rain+=float3(.496,.235,.10)*forwardGlow*(.41+.59*rim)*exp(-abs(up-.308)*4.3);
     rain+=.076*(curls-.41);
     float3 sky=lerp(dusk,rain,frame);
     float opening=1.-smoothstep(.393,.647,veil-gap);
     float lining=4.*frame*(1.-frame);
     sky+=float3(.256,.134,.039)*lining*forwardGlow;
     sky+=float3(1.,.773,.467)*(.61*exp(-spread*9.)+.34*exp(-spread*35.))*(.29+.71*opening);
     sky+=float3(1.,.881,.623)*opening*(1.-smoothstep(.012,.028,distance(v,light)));
     return float4(sky+.004*(h(i.pos.xy)-.5),1.);
    }
    if(_Season>11.5){
     float2 sheet=v.xz/(.185+up)+_Time.y*float2(.00053,.00021);
     float4 nimb=float4(cloud(sheet*.88),cloud(sheet*2.78+18.),cloud(sheet*5.18),cloud(sheet*10.56));
     float light=saturate(dot(v,normalize(float3(.557,.54,.47))));
     float gauze=dot(nimb,float4(.52,.3,.135,.045));
     float3 vapour=lerp(float3(.402,.473,.48),float3(.841,.844,.79),smoothstep(.284,.722,gauze+.105*light));
     vapour+=float3(.184,.157,.103)*pow(light,5.)*(.67+.64*nimb.y);
     return float4(lerp(float3(.772,.791,.736),vapour,smoothstep(.025,.35,up)),1.);
    }
    if(_Season>10.5)return float4(midday(v,i.pos.xy),1.);
    if(_Season>9.5)return float4(lerp(float3(.03,.047,.054),_Haze,saturate(.56+.38*v.y)),1.);
    if(_Season>.5){
     int s=(int)(_Season+.2);
     float2 q=v.xz/(up+.115)*float2(1.68,s==1?6.9:s==8?1.91:3.31)+s*24.19;
     q.x+=_Time.y*(s==4?.016:.003);
     float a=cloud(q),b=cloud(q+.084);
     float3 sky=lerp(_Haze,_High,1.-exp(-up*3.4));
     float c=smoothstep(s==4?.27:.455,s==4?.74:.64,a);
     float3 vapor=s==4?float3(.79,.84,.85):s==8?float3(.84,.87,.7):float3(1.,.955,.864);
     sky=lerp(sky,vapor*(.79+.24*saturate(.56+4.*(a-b))),c*smoothstep(.008,.112,up));
     if(s==2){
       float l=saturate(dot(v,normalize(float3(-.64,.93,-.79))));
       float2 hq=v.xz/(up+.217)*float2(1.64,2.81)+18.67;
       float waft=cloud(hq+float2(.0018*_Time.y,0.));
       sky=lerp(float3(.813,.819,.717),float3(.414,.509,.531),1.-exp(-up*2.4));
       sky=lerp(sky,float3(.889,.871,.761),smoothstep(.393,.813,waft+.082*a)*.61);
       sky+=float3(.251,.211,.118)*pow(l,8.);
     }
     float sunDist=distance(v,normalize(float3(-.14,.22,1.)));
     if(s==9){
       float light=pow(saturate(dot(v,normalize(float3(.37,.78,1.)))),8.);
       float overcast=smoothstep(.30,.628,a+.127*(cloud(q*.47)-.45));
       sky=lerp(lerp(_Haze,_High,1.-exp(-up*3.93)),.866+.115*saturate(.5+3.*(a-b)),overcast*smoothstep(.055,.25,up))+.17*light;
     }
     if(s==7){
       float bloom=pow(saturate(dot(v,normalize(float3(-.365,1.,-.542)))),8.);
       sky+=float3(.35,.302,.177)*bloom;
       sky+=float3(.063,.072,.047)*pow(saturate(1.-abs(v.y-.27)),5.);
     }
     if(s==8){
       float sun=pow(saturate(dot(v,normalize(float3(-.476,.86,-.627)))),9.);
       float veil=cloud(v.xz/(up+.14)*float2(1.,5.7)+_Time.y*.00091+11.2);
       sky=lerp(float3(.997,.9,.755),float3(.229,.533,.758),1.-exp(-up*4.24));
       sky=lerp(sky,float3(.985,.967,.921),.47*smoothstep(.507,.814,.79*veil+.21*a)*smoothstep(.04,.249,up));
       sky+=float3(.516,.388,.209)*sun;
     }
     if(s==1)sky+=float3(.39,.26,.079)*exp(-3.*sunDist);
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
     float3 sky=lerp(float3(.167,.302,.372),float3(.013,.028,.071),smoothstep(.085,.82,up));
     sky*=.48+.85*smoothstep(.23,.76,.63*f+.37*g);
     sky+=float3(.143,.165,.178)*pow(saturate(dot(v,normalize(float3(-.28,.26,1.)))),12.);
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
     float3 sky=lerp(coral,float3(.247,.293,.565),smoothstep(.107,.482,up));
     sky=lerp(sky,float3(.061,.105,.27),smoothstep(.351,.918,up));
     float band=smoothstep(.416,.626,lerp(f,wisps,.43))*smoothstep(.07,.198,up);
     float3 hue=lerp(float3(.984,.535,.417),float3(.265,.244,.465),smoothstep(.129,.453,up)+.13*(f-.5));
     sky=lerp(sky,hue,band*.78)+float3(.239,.135,.089)*smoothstep(.46,.66,wisps)*band;
     sky+=.084*float3(1.,.652,.34)*exp(-pow(abs(up-.137)*16.,2.))*west;
     // Copper lining along the undersides, a second colder bank to the east.
     float veil=cloud(q*float2(.487,2.14)+float2(.68,1.23));
     float rim=smoothstep(.34,.5,veil)*(1.-smoothstep(.50,.59,veil));
     sky+=float3(.218,.118,.056)*rim*west*exp(-abs(up-.173)*8.);
     sky=lerp(sky,float3(.269,.242,.44),smoothstep(.477,.738,veil)*smoothstep(.165,.54,up)*.55);
     float2 stars=v.xz/(.86+up)*341;
     float pin=h(floor(stars));
     float star=1.-smoothstep(.04,.269,length(frac(stars)-.5));
     sky+=step(.986,pin)*star*.48*smoothstep(.256,.76,up)*(1.-band);
     float3 moon=normalize(float3(.082,.398,1));
     float md=distance(v,moon);
     float crescent=(1-smoothstep(.016,.0176,md))*smoothstep(.0164,.0187,distance(v,normalize(moon+float3(-.008,.003,0))));
     sky+=float3(.82,.703,.56)*(crescent*.935+exp(-41*md)*.142);
     float transit=frac(_Time.y/201.+.478)*6.283185;
     float3 satellite=normalize(float3(sin(transit),.384+.193*sin(transit+.57),-cos(transit)));
     float arc=distance(v,satellite);
     sky+=float3(.862,.793,.642)*(1.-smoothstep(.00046,.0026,arc)+exp(-257.*arc)*.31)*(1.-band*.81);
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