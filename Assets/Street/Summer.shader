Shader "Lane/Summer" {
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
   #include "GridLight.cginc"
  struct MeshData {float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR; float2 kind:TEXCOORD0;};
  float _Season,_Rime,_Trio,_Undertow,_Noon;
  void wind(inout MeshData v){
   if(v.kind.x==181)v.vertex.y+=.28*sin(_Time.y*.51+v.vertex.z*.087);
   if(v.kind.x==182)v.vertex.y+=.046*sin(_Time.y*1.83+v.vertex.x*3.);
   if(v.kind.x==175||v.kind.x==168||v.kind.x==176){
    float3 arm=v.vertex.xyz-(v.vertex.z>2.?float3(2.286,.659,5.18):float3(1.436,.66,0.));
    float a=.093*sin(_Noon*1.47)+.047*sin(_Noon*2.037+.2);
    v.vertex.xy+=float2(arm.x*(cos(a)-1.)-arm.y*sin(a),arm.y*(cos(a)-1.)+arm.x*sin(a));
   }
   if(_Season>9.5&&_Season<10.5&&v.kind.x==5){v.vertex.xyz=float3(0,-180,0);return;}
   if(_Trio>.5 && v.kind.x==5 && abs(v.vertex.x)<2.78 && v.vertex.y+v.vertex.z*.072<.3 && v.kind.y<.28){v.vertex.xyz=float3(0,-80,0);return;}
   if(_Rime>.5 && v.kind.x==5){v.vertex.xyz=float3(0,-80,0);return;}
   if(v.kind.x==102){
    float sway=sin(_Time.y*2.06+v.vertex.x*2.891+v.vertex.z*.635)*.031
                +sin(_Time.y*1.379+v.vertex.x*.964+v.vertex.z*.818)*.069;
    v.vertex.xz+=sway*v.kind.y*float2(1,.474);
   }else if(v.kind.x==103){
    v.vertex.z+=v.kind.y*sin(11.72*_Time.y+v.vertex.x*12.9);
   }else if(v.kind.x==52 && v.kind.y>2){
    float seed=v.kind.y;
    float t=frac(_Time.y*(.094+seed*.009)+seed);
    v.vertex.xyz+=float3(sin(seed*13.+t*11.)*.316,4.7*(1.-t),sin(seed+t*7.)*.321+t*.583);
   }else if (v.kind.x>4.9 && v.kind.x<5.1 || v.kind.x==8 || v.kind.x==52){
    float3 wp=mul(unity_ObjectToWorld,v.vertex).xyz;
    float t=_Time.y;
    float w=sin(t*1.12+wp.z*.65+wp.x*.37)*.016+sin(t*2.13+wp.x*2.53+wp.y*1.8)*.009;
    v.vertex.z+=w*v.kind.y;
    v.vertex.x+=w*.35*v.kind.y;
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
   float _TerraceLight;
   struct v2f {float4 pos:SV_POSITION; float3 wp:TEXCOORD0; float3 n:TEXCOORD1; float4 col:COLOR; float2 kind:TEXCOORD2; SHADOW_COORDS(3) float4 projected:TEXCOORD4;};
   v2f vert(MeshData v) {
    wind(v);
    v2f o; o.pos=UnityObjectToClipPos(v.vertex); o.wp=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.projected=ComputeScreenPos(o.pos);
    o.n=UnityObjectToWorldNormal(v.normal); o.col=v.color; o.kind=v.kind; TRANSFER_SHADOW(o);
    return o;
   }
   float h(float2 p){
    float3 p3=frac(p.xyx*.1031); p3+=dot(p3,p3.yzx+33.33);return frac((p3.x+p3.y)*p3.z);
   }
   float n(float2 p){
    float2 u=floor(p),f=frac(p); f=f*f*(3.-2.*f);
    return lerp(lerp(h(u),h(u+float2(1,0)),f.x),lerp(h(u+float2(0,1)),h(u+1),f.x),f.y);
   }
   float gridLine(float a,float w) {float b=abs(frac(a+.5)-.5);float da=max(.001,fwidth(a));return (1-smoothstep(w*.5,w*.5+da,b))*saturate(1-da*1.4);}
   #include "Twilight.cginc"
   #include "Harbour.cginc"
   #include "Pedregal.cginc"
   #include "Coal.cginc"
   #include "Bakelite.cginc"
   #include "Clearwater.cginc"
   #include "Winter.cginc"
   float _CourtLevel;
   #include "Fontana.cginc"
   #include "Trio.cginc"
   #include "Unlisted.cginc"
   #include "Finish.cginc"
   sampler2D _ParisPrint, _StreetPrint;
   #include "Eight.cginc"
   #include "Pump.cginc"
   #include "Canalside.cginc"
   float4 shadeStreet(v2f i) {
    float3 p=i.wp, N=normalize(i.n);
    int k=(int)(i.kind.x+.2);
    float3 toEye=_WorldSpaceCameraPos-p; float d=length(toEye);float3 E=toEye/max(.01,d);
    if(k!=5 && dot(E,N)<0) N=-N;
    float3 L=normalize(_WorldSpaceLightPos0.xyz);
    float dif=saturate(dot(N,L)); float sh=SHADOW_ATTENUATION(i);
    float3 base=i.col.rgb;
    if(k==230||k==231){
      float2 label=float2((i.kind.x-k)*1.6,i.kind.y);
      base=tex2D(_StreetPrint,label).rgb;
      k=_LaneDusk>.5?(k==231?237:236):(_Rainport>.5?(k==231?231:31):(_Orbit>.5?70:141));
    }
    if(k==200)base*=tex2D(_ParisPrint,float2((i.kind.x-200.)/.75,i.kind.y)).rgb;
    float2 uv=abs(N.y)>.65?p.xz:float2(abs(N.x)>.65?p.z:p.x,p.y);
    float2 dirtuv=p.xz+float2(p.y*.54,p.y*.72);
    float grain=(h(floor(uv*245))-.5)*saturate(1-d*.065);
    float low=n(uv*1.35)*.46+n(uv*5.8)*.33+n(uv*24)*.21-.5;
    float ground=p.y+p.z*.072;
    float4 result=float4(base,1.);
    [branch]if(_Season>.5)result=seasonLight(p,N,E,L,base,uv,i.projected.xy/i.projected.w,d,low,grain,ground,sh,k);
    else if(_Undertow>.5)result=unlistedLight(p,N,E,L,base,uv,d,low,grain,ground,sh,k);
    else if(_Trio>.5){
     result=trioLight(p,N,E,L,base,uv,i.projected.xy/i.projected.w,d,low,grain,ground,sh,k);
    }
    else if(_Rime>.5)result=winter(p,N,E,L,base,uv,d,low,grain,ground,sh,k);
    else if(_Aero>.5){
     if(k==96)result=float4(inlet(p,E,i.projected.xy/i.projected.w,d),1.);
     else result=clearwater(p,N,E,L,base,uv,d,low,grain,ground,sh,k);
    }
    else if(_Orbit>.5)result=tomorrow(p,N,E,L,base,uv,d,low,grain,ground,sh,k);
    else if(_Clockhaven>.5)result=coal(p,N,E,L,base,uv,i.projected.xy/i.projected.w,d,low,grain,ground,sh,k);
    else if(_Rainport>.5)result=harbour(p,N,E,base,uv,i.projected.xy/i.projected.w,d,low,grain,ground,k);
    else if(_Jacaranda>.5)result=highland(p,N,E,L,base,uv,i.projected.xy/i.projected.w,d,low,grain,ground,sh,k);
    else {
     float ao=1;
     if(k==26){
      float stand=.61*n(p.xz*.33)+.39*n(p.xz*.93);
      float dry=smoothstep(.46,.78,stand+.31*low);
      base*=lerp(float3(.725,.838,.94),float3(1.168,1.047,.91),dry);
      base*=1.+.32*low+.235*(stand-.5);
     }
     if(k==27){
      float2 slab=uv/float2(1.55,1.08);
      float seam=max(gridLine(slab.x,.013),gridLine(slab.y,.018));
      base*=1.+.116*low+.097*(h(floor(slab))-.5)-.215*seam;
     }
     if(k==28){
      float bend=80.33+1.88*sin(p.x*.094-.58)+.045*p.x;
      float edge=abs(p.z-bend);
      float tar=n(float2(p.x*.31,(p.z-bend)*2.27));
      base*=.945+.16*low+.137*(tar-.5)-.224*smoothstep(1.79,2.44,edge+.195*low);
      float2 patch=abs(float2(p.x+5.67,p.z-bend-1.39))+.125*low;
      base*=1.-.112*(1.-smoothstep(.01,.092,max(patch.x-1.69,patch.y-.54)));
     }
     if(k==29){
      float runoff=n(uv*float2(6.1,.72));
      base*=.96+.178*low+.104*(runoff-.5)-.094*gridLine(uv.x/2.19,.012);
     }
     if(k==9 || k==11){
      // Casting pattern in metre units. Cut off small details as the
      // pixel footprint grows, especially along the receding balcony lips.
      float2 st=uv+float2(.18,.27);
      float2 panel=st/float2(1.8,.9);
      float2 fp=fwidth(uv);
      float close=saturate(1.-max(fp.x,fp.y)*26.);
      float2 pin=(abs(frac(panel)-.5)-float2(.308,.288))*float2(1.8,.9);
      float hole=length(pin);
      float lip=smoothstep(.023,.017,hole);
      float core=smoothstep(.018,.012,hole);
      float seam=max(gridLine(panel.x,.0028),gridLine(panel.y,.005));
      float pour=h(floor(panel))-.5;
      float plank=0;
      if(k==9){
       float2 board=st*float2(.55556,6.666667);
       float timber=n(uv*float2(2.,113.)+low*.32)-.5;
       plank=.052*(h(floor(board))-.5)+.078*timber*close-.061*gridLine(board.y,.019);
      }
      float run=n(uv*float2(11.,.71))*.64+n(uv*float2(43.,1.92))*.36;
      float rain=smoothstep(.52,.87,run)*(.45+.55*n(uv*1.39));
      float rough=n(uv*68.)-.5;
      float pinholes=smoothstep(.82,.94,h(floor(uv*172.)))*smoothstep(.23,.43,rough+.19);
      float mottling=low*.224+grain*.119+rough*.112*close+.054*pour-.19*rain;
      base*=1+mottling+plank-.115*seam+(.075*lip-.52*core-.236*pinholes)*close;
      float stain=1.-smoothstep(.02,.64,ground+low*.31+run*.09);
      base*=lerp(float3(1,1,1),float3(.641,.683,.589),stain);
      ao*=.72+.28*smoothstep(0.,.65,ground);
     }
     if(k==10){
      float2 clay=uv/float2(.245,.078);
      clay.x+=.5*fmod(floor(clay.y),2.);
      float mortar=max(gridLine(clay.x,.032),gridLine(clay.y,.107));
      base*=1.+.214*(h(floor(clay))-.5)+low*.173+grain*.132;
      base=lerp(base,float3(.69,.62,.53),mortar*.61);
      ao*=.75+.25*smoothstep(.01,.52,ground+low*.06);
     }
     if(k==1) {
      float edge=smoothstep(1.38,2.2,abs(p.x)+n(p.xz*3.7)*.15);
      float tar=(n(p.xz*float2(5,.33))-.5);
      float2 lane=p.xz+low*.055;
      float repair=smoothstep(.048,.018,abs(lane.x-1.648+.043*tar))*smoothstep(0.,.2,n(float2(1.2,p.z*.41))-.39);
      float patch=max(0.,smoothstep(.012,-.006,max(abs(lane.x-1.25)-.43,abs(lane.y-8.56)-1.9)));
      base*=1+grain*.125+low*.215+tar*.084+(n(p.xz*82)-.5)*.127-.089*repair-.062*patch;
      base*=1+.086*(n(uv*.58)-.5);
      base=lerp(base,float3(.63,.586,.497),edge*(.26+low*.4));
      ao-=.10*smoothstep(1.84,2.1,abs(p.x));
     }
     if(k==0||k==2||k==7){
      base*=1+low*.10+grain*.038;
      float drip=n(float2(uv.x*26,uv.y*1.1))-.5;
      float stain=smoothstep(.36,.02,ground+drip*.134);
      base=lerp(base,base*float3(.807,.864,.819),stain*(.74+.51*low));
      base*=1+drip*.032;
      if(k==2){
       float g=max(gridLine(p.y/.205,.021),gridLine((uv.x/.416)+.5*fmod(floor(p.y/.205),2),.018));
       base*=1-g*.135;
       base*=1+(h(floor(uv/float2(.416,.205)))-.5)*.047;
       base*=1+low*.13;
      }
      if(k==7){
       base*=1-gridLine(p.y/.117,.065)*.32-.15*gridLine(uv.x*5,.05);
      }
      ao*=.71+.29*smoothstep(0.,.57,ground+drip*.07);
     }
     if(_LaneDusk>.5)result=eveningLight(p,N,E,L,base,uv,d,low,grain,ground,ao,sh,k);
     else {
      float3 amb=float3(.576,.69,.822)+float3(.10,.09,.047)*N.y;
      amb+=float3(.115,.063,.012)*saturate(-N.y);
      float3 sun=float3(.812,.654,.453)*pow(dif,.84)*sh;
      if(_TerraceLight>.5 && k!=6){
       float depth=smoothstep(2.96,6.16,abs(p.x));
       float under=saturate(.72-depth*.143-.27*N.y);
       amb*=lerp(float3(.963,.913,.865),float3(.662,.627,.59),depth*under);
       amb-=.095*saturate(-N.y);
       sun*=float3(1.164,1.101,.967);
      }
      if(k==5){
       float thru=saturate(dot(-E,L));
       sun=float3(.60,.56,.275)*(.26+.72*dif)*sh;
       amb=float3(.585,.668,.726)+float3(.12,.10,.055)*N.y;
       base+=float3(.16,.143,.014)*thru*thru*sh;
      }
      float3 c=base*(amb+sun)*ao;
      if(k==12)c=base;
      if(k==3){
       float3 r=reflect(-E,N);
       float sky=smoothstep(-.16,.5,r.y+.105*(n(r.xz*7.5)-.5));
       float fres=1-saturate(dot(N,E));
       c=base*(.77+.24*sh)+(.22+.31*fres)*lerp(float3(.085,.134,.155),float3(.49,.704,.87),sky);
       c+=float3(.046,.053,.052)*n(r.xz*6.5);
       float opposite=n(floor(r.xz*6.7)+27.)*.4;
       float skyline=smoothstep(opposite-.025,opposite+.015,r.y);
       c=lerp(c,c*float3(.76,.82,.9),.51-.5*skyline);
       c+=.087*float3(.865,.932,1.)*skyline;
       c+=pow(saturate(dot(L,r)),48)*.55*sh;
      }
      if(k==4)c+=pow(saturate(dot(normalize(L+E),N)),19)*sh*.22;
      if(k==8)c*=1+sin(uv.x*32+p.y*3)*.033;
      if(_TerraceLight>.5 && k==3)c*=1.-.247*smoothstep(2.96,6.16,abs(p.x));
      if(k==6){
        float sideLight=saturate(dot(N,normalize(float3(.88,.51,-.45))));
        float variation=.93+.085*n(uv*float2(.61,.188))+.023*n(uv*2.39);
        c=base*(float3(.567,.65,.747)+float3(.53,.451,.346)*sideLight+.18*N.y)*variation;
        c*=.793+.207*smoothstep(-22,4,p.y);
        if(base.r<.434 && p.z<321)c+=float3(.06,.082,.124)*saturate(.77+N.y*.2);
        if(p.z>70) c=lerp(c, float3(.666,.781,.849),.225*(1.-smoothstep(-9,21,p.y)));
       }
      // Distant estate. The deep slots are actual geometry. They stay
      // legible in the haze even beyond the real-time shadow cascades.
      if(k==13){
        float exposed=saturate(dot(N,normalize(float3(.63,.85,-.534))));
        float lightwell=.878+.116*n(uv*float2(.42,.18))+.057*n(uv*float2(3.4,1.9));
        lightwell-=.079*max(gridLine(uv.x/2.45,.021),gridLine(uv.y/1.5,.026));
        c=base*(float3(.466,.538,.631)+float3(.995,.795,.56)*exposed+.126*N.y)*lightwell;
        c*=.783+.217*smoothstep(-16,14,p.y);
        c+=float3(.034,.053,.071)*saturate(1.-base.r*2.4);
      }
      // Atmospheric distance is deliberately stronger below the ridge.
      float haze=1-exp(-max(0,d-6)*.00425-max(0,d-80)*.00035);
      if(k==13)haze=1-exp(-max(0,d-12)*.00224-max(0,d-189)*.00473-.235*(1.-smoothstep(-18,12,p.y)));
      float back=saturate(dot(-E,L));
      float3 air=lerp(float3(.708,.835,.941),float3(.976,.903,.737),pow(back,3.));
      if(k==13)air=lerp(float3(.527,.661,.758),float3(.743,.844,.935),smoothstep(-19,24,p.y));
      c=lerp(c,air,haze);
      if(_TerraceLight>.5){
       c=lerp(c,float3(.992,.828,.619),haze*.092);
       c=(c-.42)*1.066+.42;
      }
      c+=float3(.048,.037,.016)*pow(back,6);
      c=lerp(c,float3(dot(c,float3(.3,.58,.12)),dot(c,float3(.3,.58,.12)),dot(c,float3(.3,.58,.12))),-.064);
      c=min(c,.923)+.077*(1-exp(-11*max(0,c-.923)));
      result=float4(c,1);
     }
    }
    return result;
   }
   float4 frag(v2f i):SV_Target {
    [branch] if(_Season>10.5){
     if(_BelowStreet>5.5)clip(i.wp.y-_CourtLevel-.016);
     [branch] if(i.kind.x>149.5 && i.kind.x<150.5){
      float2 uv=i.projected.xy/max(i.projected.w,.0001);
      return float4(midnightCanal(i.wp,uv,normalize(_WorldSpaceCameraPos-i.wp)),1.);
     }
     return canalNight(i);
    }
    [branch] if(_Season>9.5)return inShaft(i);
    if(_Season>.5&&_BelowStreet>5.5)clip(i.wp.y-_CourtLevel-.03);
    if(_Trio>.5&&_BelowStreet>5.5)clip(i.wp.y-_CourtLevel-.006);
    if(_Aero>.5&&_BelowStreet>4.5)clip(i.wp.y+9.354);
    float4 colour=shadeStreet(i);
    colour=finishSurface(i,colour);
    [branch] if(_StreetFeed.y>0.){
        int lampKind=(int)(i.kind.x+.2);
        // These are emitter materials. In particular, ordinary window
        // glass, printed posters, the player and the sky are never scaled.
        bool lit=lampKind==12||lampKind==16||lampKind==17||lampKind==19||
            lampKind==21||lampKind==23||lampKind==36||lampKind==38||lampKind==43||
            lampKind==63||lampKind==64||lampKind==73||lampKind==74||lampKind==100||
            lampKind==123||lampKind==130||lampKind==145||lampKind==154||lampKind==231;
        if(lit)colour.rgb*=Fixture(i.wp);
    }
    return colour;
   }
   ENDCG
  }
  Pass {
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   struct v2f {V2F_SHADOW_CASTER;float3 reveal:TEXCOORD1;};
   v2f vert(MeshData v) {wind(v); v2f o;o.reveal=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(v2f i):SV_Target {SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
