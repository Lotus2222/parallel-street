Shader "Lane/Gorge" {
 Properties{
  _GorgePrint("Shop lettering",2D)="white"{}
  _GorgeMasonry("Masonry",2D)="white"{}
  _GorgeEnamel("Enamel",2D)="white"{}
  _GorgeWeeds("Weeds",2D)="white"{}
  _GorgeSpray("Red oxide",2D)="black"{}
  _GorgeMark("Paint centre",Vector)=(0,0,0,0)
  _GorgeType("Enamel lettering",2D)="black"{}
  [HideInInspector] _GorgeView("Pavement mirror",2D)="black"{}
  [HideInInspector] _GorgeReady("Pavement wet",Float)=0
 }
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  Pass{
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "UnityCG.cginc"
   #include "AutoLight.cginc"
   #include "StreetFootWater.cginc"
   struct Geo {float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 k:TEXCOORD0;};
   struct View {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 tag:TEXCOORD2;float4 screen:TEXCOORD4;float4 c:COLOR; SHADOW_COORDS(3)};
   View vert(Geo v){
    View o;o.pos=UnityObjectToClipPos(v.vertex);
    o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.n=UnityObjectToWorldNormal(v.normal);o.c=v.color;o.tag=v.k;o.screen=ComputeScreenPos(o.pos);
    TRANSFER_SHADOW(o);return o;
   }
   float4 _GorgeMark;
   sampler2D _GorgeSpray;
   sampler2D _GorgeType,_GorgeView;
   float _GorgeReady;
   float3 _GorgeSun;
   Texture2D _FellCrag,_FellCragN,_FellHeather,_FellMasonry,_FellSlabs,_FellBark;
   SamplerState sampler_FellCrag;
   #define ROCK(map,uv) map.Sample(sampler_FellCrag,uv).rgb
   float dice(float2 p){
    float3 a=frac(p.xyx*float3(.117,.129,.134));a+=dot(a,a.zxy+44.18);
    return frac((a.x+a.z)*a.y);
   }
   float wash(float2 p){
    float2 t=frac(p),q=floor(p);t=t*t*(3.-2.*t);
    return lerp(lerp(dice(q),dice(q+float2(1,0)),t.x),lerp(dice(q+float2(0,1)),dice(q+1.),t.x),t.y);
   }
   float joint(float2 p,float thickness){
    float2 dist=.5-abs(frac(p)-.5);
    float2 width=max(fwidth(p),.001);
    float2 s=(1.-smoothstep(thickness-width*.5,thickness+width*.66,dist))*(1.-smoothstep(.18,.64,width));
    return max(s.x,s.y);
   }
   sampler2D _GorgePrint,_GorgeWeeds;
   Texture2D _GorgeMasonry,_GorgeEnamel;
   SamplerState sampler_GorgeMasonry;
   // Shading in physical metres, not angular coordinates. All silhouettes,
   // fields, buildings, scars and the far bank are meshes in the mirror pass.
   float3 hazeRiver(float3 rgb,float3 p,float d){
       float2 v=p.xz;
       float mist=wash(v*.012+float2(_Time.y*.0016,p.y*.042))*.11;
       float veil=.106+.605*smoothstep(239.,483.,d)+mist;
       veil+=.078*exp(-abs(p.y-15.)*.04);
       return lerp(rgb,float3(.724,.793,.792),saturate(veil));
   }
   float3 gorgeFace(float3 p,float3 n,float d,float3 c){
       // Distance along the bank and distance uphill keep the local scale
       // through the bend, including the slopes parallel to the x axis.
       float2 shore=p.xz-float2(0.,46.);
       float2 q=float2(239.*atan2(shore.x,shore.y)+.157*p.y,p.y+.42*length(shore));
       float2 offset=ROCK(_FellHeather,q*.083).gr-.42;
       float band=wash(q*.048+offset*.64);
       float grove=wash(q*.158+band+.57*offset);
       float crown=wash(q*1.64+offset*.717);
       float detail=wash(q*3.27+offset*1.7)+.62*wash(q*5.01+offset*.573);
       float fleck=ROCK(_FellCrag,q*.368).g;
       float leaves=ROCK(_FellHeather,q*.166).g;
       float ravine=wash(q*.309+grove*.628);
       float furrow=sin(p.y*2.24+offset.x*.697+grove*1.33);
       float orchard=smoothstep(.52,.65,band+.084*ravine)*smoothstep(.34,.64,n.y);
       float density=saturate(.48*c.r+.38*ravine+.334*grove+.31*leaves+.319*crown+.34*detail+.487*fleck-1.003+.093*furrow*orchard);
       float3 canopy=lerp(float3(.067,.123,.087),float3(.367,.438,.281),density);
       canopy+=orchard*.024*float3(1.,1.,.66);
       float3 boulder=ROCK(_FellCrag,float2((p.x+p.z*.51)*.067,p.y*.126)).rgb;
       float crag=wash(q*float2(.453,.166)+.147*boulder.gb);
       float3 earth=lerp(float3(.15,.157,.122),float3(.574,.507,.394),saturate(.38*crag+.413*boulder.r+.29*fleck+.119*detail+.084*c.g));
       float stone=1.-smoothstep(.14,.33,abs(n.y)+crown*.142+grove*.136-.12);
       float exposure=saturate(max(stone*.655,c.g*(.78+.44*crown))+.36*(crag-.64));
       float beach=1.-smoothstep(-7.44,-4.46,p.y+grove*1.8+crown+leaves*.61-.68);
       float3 rgb=lerp(canopy,earth,max(beach,exposure));
       rgb*=.826+.184*c.r+.369*saturate(dot(n,normalize(float3(.54,.81,-.179))));
       rgb*=.717+.393*fleck+.16*detail-.161*smoothstep(.71,.83,grove);
       return hazeRiver(rgb,p,d);
   }
   float3 Bulb(float3 p,float3 source,float strength){
       float3 d=p-source;
       return float3(1.,.54,.198)*strength/(.43+dot(d,d)*2.73);
   }
   // Mirrored tiles keep the atlas gutters out of the footprint. Explicit
   // derivatives avoid a high mip stripe along each fold.
   float3 swatch(Texture2D tex,float2 q,float2 start){
       float2 f=1.-abs(frac(q*.5)*2.-1.);
       return tex.SampleGrad(sampler_GorgeMasonry,start+.006+f*.488,ddx(q)*.488,ddy(q)*.488).rgb;
   }
   float3 cement(float2 q){
       float3 a=swatch(_GorgeMasonry,q*float2(.36,.339),float2(.5,.5));
       float3 b=swatch(_GorgeMasonry,q*float2(-.248,.206)+.417,float2(.5,.5));
       return lerp(a,b,smoothstep(.27,.71,wash(q*.718)));
   }
   float4 frag(View i):SV_Target{
    float3 p=i.p,v=_WorldSpaceCameraPos-p,n=normalize(i.n);
    float d=length(v);v/=max(.01,d);if(dot(n,v)<0.)n=-n;
    int k=(int)floor(i.tag.x+.001);
    if(k==1210)return float4(gorgeFace(p,n,d,i.c.rgb),1);
    if(k==1211){
        float2 st=float2(frac(i.tag.x)*4.,i.tag.y);
        float4 leaf=tex2D(_GorgeWeeds,float2(.003+st.x*.493,.614+st.y*.382));
        clip(leaf.a-.32);
        return float4(hazeRiver(i.c.rgb*(.21+leaf.g*1.24+.213*st.y),p,d),1);
    }
    if(k==1212||k==1213){
        float3 city=i.c.rgb*(.607+.372*saturate(dot(n,float3(.736,.48,-.41)))+.097*wash(p.xy*1.72));
        city=lerp(city,float3(.46,.529,.482),.13+.12*wash(p.xz*.091));
        return float4(hazeRiver(city,p,d),1);
    }
    float3 c=i.c.rgb;
    float h=p.y+.072*p.z;
    bool top=abs(n.y)>.64;
    float2 q=top?p.xz:(abs(n.z)>abs(n.x)?p.xy:p.zy);
    float3 grit=ROCK(_FellCrag,q*.57);
    float3 pores=ROCK(_FellCrag,q*2.13);
    float rock=.83*(grit.r-.437)+.45*(pores.r-.431);
    float tide=smoothstep(-7.91,-7.53,p.y+.057*rock);
    float stain=wash(q*.361+grit.r*.163);
    float flakes=ROCK(_FellCrag,q*.172).g;
    float runoff=wash(q*float2(3.42,.26)+pores.rb*.28);
    float film=0,mirror=0;
    float3 puddle=0;
    float pit=wash(q*36.73)-.5;
    float efflorescence=wash(q*2.361+.77*grit.rg);
    float3 sky=float3(.748,.789,.785);
    float mask=1.;
    if(k==1019){
        // The skin is lit from both sides. Use two scales of irregular fading.
        float2 cloth=float2(p.x+p.z,i.tag.y);
        float fabric=wash(cloth*float2(8.4,4.1))*.089+wash(cloth*float2(2.17,.91))*.097;
        float drip=wash(float2(cloth.x*13.,i.tag.y*.91))*smoothstep(.83,1.57,i.tag.y);
        c*=.826+fabric-.101*drip;
        film=.043;
    }else if(k==1030){
        float4 leaf=tex2D(_GorgeWeeds,float2(frac(i.tag.x)*4.,i.tag.y));
        clip(leaf.a-.32);
        c*=leaf.rgb*float3(1.04,.983,.986);
        c=lerp(c,dot(c,float3(.27,.58,.15)).xxx,.097);
    }else if(k>=1100){
        int pic=k-1100;
        float2 localUV=.006+.988*float2(frac(i.tag.x)*4.,i.tag.y);
        float2 atlasUV=(float2(pic&3,1-(pic>>2))+localUV)*float2(.25,.5);
        c*=tex2D(_GorgePrint,atlasUV).rgb;
        c*=.937+.16*rock+.088*stain;
        if(pic<2){
            float tube=1.-.235*pow(abs(2.*localUV.y-1.),2.4)-.16*abs(2.*localUV.x-1.);
            c*=float3(1.29,1.225,1.113)*tube;
            return float4(c,1);
        }
    }else if(k==1046){
        float2 cell=q*float2(22.,22.);
        float grout=joint(cell,.044);
        float value=dice(floor(cell));
        c*=.922+.11*value+.16*rock+.11*stain-.192*max(0.,runoff-.317);
        c=lerp(c,float3(.36,.391,.402),.68*grout);
        film=.122;
    }else if(k==1048){
        float3 substrate=swatch(_GorgeMasonry,q*float2(.534,.407),float2(0,.5));
        float lightness=dot(substrate,float3(.48,.32,.20));
        c=lerp(c,float3(.593,.538,.403),.28)*(.28+1.94*lightness+.287*rock);
    }else if(k>=1050){
        int row=k-1050;
        float2 uv=float2(frac(i.tag.x)*4.,i.tag.y);
        uv=float2(((row&1)+uv.x)*.5,1.-(floor(row*.5)+1.-uv.y)*.125);
        float v1=tex2D(_GorgeType,uv).r;
        clip(v1-.43-.18*rock);
        c*=.93+.31*rock;
    }else if(k==1036||k==1039){
        float r=sin(atan2(p.z-228.,p.x+13.47)*3.);
        float collars=1.-smoothstep(.016,.137,abs(frac((p.y+.872)/4.25)-.5)*4.25);
        c*=1.-.147*collars;
        c*=.887+.139*saturate(3.*(.55+n.x));
        float band=wash(float2(n.x*4.62,p.y*2.3));
        c*=.893+.164*band+.046*r+.087*rock;
        c*=.54+.46*smoothstep(-7.42,-4.82,p.y+rock*.5);
        c*=.741+.267*saturate(n.x*.77+.55);
        c*=1.-.16*smoothstep(13.8,16.,p.y+band);
        return float4(lerp(c,float3(.629,.705,.673),.285),1);
    }else if(k==1026||k==1027){
        float2 st=q+float2(rock*.054+pit*.009,(flakes-.4)*.052+pit*.012);
        float2 cours=st*float2(.69,1.05);
        cours.y+=.124*sin(cours.y*1.031);
        cours.x+=dice(floor(cours.yy))*3.;
        cours.x*=.78+.53*dice(floor(cours.yy)+.14);
        float joints=joint(cours,.0068);
        if(k==1027)joints=0;
        float scar=wash(st*float2(.92,.83)+grit.gr*.236+rock*.31);
        joints*=.56+.44*smoothstep(.06,.45,scar);
        if(k==1026&&scar>.667){
            float crack=abs(wash(q*float2(.762,2.35)+grit.gb*.127+rock*.08)-.52);
            joints+=.69*(1.-smoothstep(.0,.015,crack));
        }
        float silt=wash(st*1.087+grit.rg*.39+rock*.14);
        float micro=ROCK(_FellSlabs,q*.373).r;
        float3 gritA=swatch(_GorgeMasonry,q*.466+float2(.25,.46),float2(0,0));
        float3 gritB=swatch(_GorgeMasonry,q.yx*.298-float2(.14,.137),float2(0,0));
        float3 gritC=lerp(gritA,gritB,smoothstep(.284,.68,stain+.4*rock));
        c*=.344+.155*dice(floor(cours))+1.52*gritC+.46*rock+.27*(flakes-.42)+.085*pit+.21*(micro-.47);
        c*=1.-joints*.46;
        float wet=smoothstep(.342,.631,silt*.54+stain*.266+flakes*.461+grit.r*.12);
        float damp=wet*(1.-smoothstep(2.86,3.83,abs(p.x)));
        c*=1.-.31*damp;
        c=lerp(c,float3(.254,.243,.174),saturate((efflorescence-.35)*.29+.26*rock));
        film=.10+.12*damp+.14*(1.-tide);
        if(k==1026&&_GorgeReady>.5&&n.y>.86){
            float2 uv=i.screen.xy/i.screen.w;
            float pool=smoothstep(.63,.776,.46*silt+.41*stain+.36*flakes+.13*rock-.13*joints+.016*pit);
            float2 ripple=ROCK(_FellCragN,q*.75).rg-.5;
            float4 tread=treadWater(p,pool,30.);
            puddle=tex2Dlod(_GorgeView,float4(clamp(uv+ripple*float2(.021,.067)*lerp(1.,.16,pool)+tread.xy,.002,.998),0,lerp(2.66,.74,pool))).rgb;
            c=treadSheen(c,tread);
            mirror=(.022+damp*.115+pool*.327)*(.294+.71*pow(1.-saturate(v.y),1.4));
            mirror*=1.-smoothstep(2.99,3.46,abs(p.x));
        }
        mask*=.52+.48*smoothstep(.07,1.54,3.58-abs(p.x));
        mask*=.719+.281*smoothstep(.925,3.103,abs(p.z-14.5));
    }else if(k==1021||k==1022){
        bool tile=k==1022;
        float3 face=tile?swatch(_GorgeEnamel,q*.401,float2(0,.5)):
                         swatch(_GorgeMasonry,q*float2(.566,.432),float2(0,.5));
        float3 tint=tile?c*1.26:c*float3(1.683,2.31,2.63);
        c=face*lerp(1.,tint,.52)*(.888+.214*stain+.372*rock+.08*pit);
        float rub=smoothstep(.667,.884,stain*.334+efflorescence*.62+rock*.79+.071*pit+.12*runoff);
        c=lerp(c,cement(q)*.766,rub*(tile?.36:.75));
        film=tile?.126:.02;
    }else if(k==16||k==3){
        float3 ray=reflect(-v,n);
        c=lerp(c,float3(.342,.444,.461),.146+.39*saturate(ray.y+.36));
        c+=.026*grit.r+.073*smoothstep(.46,.5,ray.y+.014*rock);
        film=.132;
    }else if(k==1023||k==1024||k==4||k==1037){
        float peel=smoothstep(.49,.734,rock*1.81+.243*stain+.454*flakes+.15*runoff+.17*pit);
        c=lerp(c,float3(.422,.227,.135)*(.85+rock*.85),peel*(k==1024?.34:.85));
        c*=.917+.91*rock+.13*pit;
        if(k==1037){
            float3 corr=swatch(_GorgeEnamel,q*.445,float2(.5,0));
            c=c*(.32+corr*1.52)+.21*corr;
        }
        film=k==1024?.076:.113;
    }else if(k==1025){
        c*=.64+.79*ROCK(_FellBark,q*float2(1.32,.21)).r+.19*rock;
    }else if(k==1041){
        float3 blocks=swatch(_GorgeEnamel,q*float2(.389,.466),float2(0,0));
        c=blocks*(.5+c*1.14)*(.94+.34*rock);
    }else if(k==1042){
        float3 detritus=swatch(_GorgeMasonry,q*.37,float2(.5,0));
        c=detritus*(.56+c*.95)*(.84+.51*rock+.177*stain);
    }else if(k==1044||k==8){
        c*=.803+.21*stain+.16*pores.g+rock*.41;
    }else if(k==1045){
        c*=.579+.12*stain+.281*rock;
    }else if(k==1034){
        c*=.75+.56*pores.g;
    }else{
        if(k==1020||k==1029){
           float3 wall=cement(q);
           c*=.128+wall*float3(1.469,1.51,1.591);
           c=lerp(c,wall*.94,.087);
        }
        c*=.975+.68*rock+.293*(flakes-.42)-.356*max(0.,runoff-.46)+.092*pit;
        float damp=saturate(.13+.53*stain+.49*runoff+.31*rock);
        float lo=1.-smoothstep(.0,.548+.46*stain,h);
        c*=1.-damp*lo*.436;
        c=lerp(c,float3(.264,.302,.188),lo*smoothstep(.54,.89,damp)*.56);
        if(k==1028){
            float2 uvCoat=q*.506+float2(rock*.011,stain*.058);
            float3 patina=swatch(_GorgeEnamel,uvCoat,float2(.5,.5));
            float2 edge=abs(frac(uvCoat+.5)-.5);
            float repair=1.-smoothstep(.009,.203,min(edge.x,edge.y)+.035*rock);
            patina=lerp(patina,swatch(_GorgeEnamel,uvCoat*.782+.335,float2(.5,.5)),max(repair,smoothstep(.52,.76,stain)));
            c=lerp(c*(.17+1.94*patina.g),patina,.57);
            c=lerp(c,c.g*float3(.904,.89,.803),.44*stain+.088);
            c=lerp(c,float3(.721,.674,.596),smoothstep(.69,.818,1.57*rock+.298*stain+.255*runoff+.131*pit));
            film=.071;
        }
        if(k==1029)c*=.852+.46*rock;
        if(k==1038)c*=.766+.24*abs(sin(24.*q.x));
    }
    if(k>=1020&&k<=1029&&!top){
        float streak=wash(q*float2(12.87,.907)+float2(grit.r*.187,rock*.535));
        float trailLo=wash(q*float2(4.241,.313)+grit.rg*.55);
        float foot=1.-smoothstep(.04,1.084+.235*stain,h);
        float under=1.-smoothstep(.0,.658,abs(frac((h-.37)/2.98)-.07)*3.42);
        float drip=saturate(1.57*streak+trailLo*.51+rock*1.4+.24*pit-.955);
        c*=1.-(.156+.306*foot+.149*under)*drip;
        c*=.899+.144*smoothstep(.112,.714,h);
        c=lerp(c,float3(.173,.228,.142),foot*max(0.,.34*efflorescence+.41*drip+.1*trailLo-.093));
        if(k==1022||k==1020||k==1028){
            float spall=smoothstep(.679,.819,efflorescence*.435+rock*1.44+trailLo*.29+.11*pit+.144*foot);
            c=lerp(c,float3(.296,.267,.211)*(.83+.62*rock),spall*.84);
        }
    }
    float3 spray=p-_GorgeMark.xyz;
    if(abs(spray.z)<.189 && abs(n.z)>.53 && k>=1020 && k<1050){
        float2 paintUV=float2(-spray.x,spray.y)*_GorgeMark.w+.5;
        paintUV.x+=.102*(paintUV.y-.5)+.006*sin(14.*paintUV.y+1.6);
        paintUV.y-=.046*(paintUV.x-.5)+.007*sin(13.*paintUV.x+1.4);
        float density=tex2D(_GorgeSpray,paintUV+grit.rg*.0035).r;
        float wear=saturate(.387+1.36*rock+.258*pit+.341*efflorescence-.334*stain);
        float3 red=float3(.609,.126,.066)*(.644+.69*c.r+.177*rock);
        c=lerp(c,red,saturate(density*1.14-.568*wear*wear));
    }
    float shadow=SHADOW_ATTENUATION(i);
    float cut=1.-smoothstep(21.,47.,p.z);
    float alley=cut*(1.-smoothstep(1.,13.,h));
    float open=1.-.21*alley;
    float recess=smoothstep(3.7,6.13,abs(p.x))*(1.-smoothstep(18.,42.,p.z));
    open*=1.-recess*.31;
    float up=saturate(n.y*.69+.41);
    float3 light=(float3(.582,.621,.636)+up*.219)*open;
    float warm=1.-smoothstep(-13.,-5.,p.z);
    float shade=smoothstep(-9.7,-3.73,p.z)*(1.-smoothstep(5.,10.64,p.z))*(1.-smoothstep(3.2,8.7,h));
    float blue=smoothstep(6.,11.6,p.z)*(1.-smoothstep(28.,41.,p.z));
    float grime=1.-.19*smoothstep(3.15,4.98,abs(p.x))*alley*(1.-smoothstep(2.94,3.98,h));
    light+=float3(.279,.264,.224)*(.192+.81*shadow)*(.32+.68*saturate(dot(n,_GorgeSun)));
    light*=lerp(1.,float3(1.18,1.087,.849),warm);
    light*=lerp(1.,float3(1.027,1.104,1.303),blue)*grime;
    light*=lerp(1.,float3(.419,.351,.255),shade);
    float3 lamp=p-float3(-3.18,2.13,-.96);
    lamp.y=sign(lamp.y)*max(0.,abs(lamp.y)-1.076);
    light+=float3(1.25,.869,.51)/(.541+2.31*dot(lamp,lamp));
    light+=Bulb(p,float3(-4.88,2.35,1.12),1.86)+Bulb(p,float3(5.12,2.35,4.55),2.31)
          +Bulb(p,float3(4.43,2.73,-4.55),1.73);
    c*=light*mask*(.56+.44*tide);
    if(k==1047)c=i.c.rgb*(1.53+.16*rock);
    if(k==1030)c*=1.19;
    if(k==1049){
        float streak=wash(q*float2(7.,1.64));
        c*=.94+.089*rock-.147*streak;
        c=lerp(c,float3(.49,.427,.359),.154+.093*stain);
    }
    if(k==1043)c=i.c.rgb*float3(1.085,1.035,.956)*(.94+.14*rock+.052*stain);
    if(k==1045)c*=.88;
    float eye=1.-saturate(dot(n,v));
    c=lerp(c,sky,film*(.089+pow(eye,2.73))*(.55+.45*shadow));
    if(k==1040)c=i.c.rgb*1.14;
    c=lerp(c,puddle*float3(.912,.928,.943),mirror*(1.-.69*shade));
    c=lerp(c,float3(.686,.749,.731),saturate((1.-exp2(-max(0.,d-7.)*.00435))*.98));
    return float4(c,1);
   }
   ENDCG
  }
  Pass{
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma target 4.0
   #pragma multi_compile_shadowcaster
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _GorgeWeeds;
   struct shadowGT {V2F_SHADOW_CASTER;float2 tag:TEXCOORD2;};
   shadowGT vert(appdata_base v){shadowGT o;o.tag=v.texcoord.xy;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(shadowGT i):SV_Target{clip(1049.99-i.tag.x);
       if((int)i.tag.x==1030)clip(tex2D(_GorgeWeeds,float2(frac(i.tag.x)*4.,i.tag.y)).a-.32);
       SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
