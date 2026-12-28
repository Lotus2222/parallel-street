Shader "Lane/Haifeng" {
 SubShader {
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  struct MeshData {float4 vertex:POSITION;float3 normal:NORMAL;fixed4 color:COLOR;float2 kind:TEXCOORD0;};
  void breeze(inout MeshData v){
    if(v.kind.x==222.){
      float phase=v.kind.y;
      float t=frac(_Time.y*(.262+.211*phase)+phase*7.71)*3.54;
      float distance=v.color.a*(255./64.);
      float fall=4.905*t*t;
      v.vertex.y-=min(distance,fall);
      v.vertex.x+=.039*t*t;
      v.kind.y=distance-fall;
    }
    if(v.kind.x==5. || v.kind.x==218.){
      float3 p=v.vertex.xyz;
      float wind=.66*sin(.91*_Time.y+p.x+p.z)+.28*sin(2.74*_Time.y+p.z*.77)+.32*sin(1.63*_Time.y+p.y*2.);
      float f=v.kind.x==5.?.024*saturate(p.y*.65+.34):.033*v.kind.y;
      v.vertex.xz+=f*float2(wind,wind*.53);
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
   struct v2f {float4 pos:SV_POSITION;float3 wp:TEXCOORD0;float3 n:TEXCOORD1;float4 col:COLOR;float2 kind:TEXCOORD2;SHADOW_COORDS(3) float4 projected:TEXCOORD4;};
   v2f vert(MeshData v){
     breeze(v);v2f o;o.pos=UnityObjectToClipPos(v.vertex);
     o.projected=ComputeScreenPos(o.pos);o.wp=mul(unity_ObjectToWorld,v.vertex).xyz;o.col=v.color;o.kind=v.kind;
     o.n=UnityObjectToWorldNormal(v.normal);
     TRANSFER_SHADOW(o);return o;
   }
   float _Rainport,_LaneDusk,_Clockhaven,_Trio,_Aero,_Orbit,_Rime,_Season,_AirDay;
   Texture2D _HFPrint, _HFLabels;
   SamplerState sampler_HFPrint;
   sampler2D _HFContact,_HFRoad,_HFRoadN,_HFRoadARM,_HFTimber;
   Texture2D _HFCement,_HFCementN,_HFLime,_HFLimeN;
   SamplerState sampler_HFCement;
   float h(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
   float n(float2 p){float2 u=floor(p),f=frac(p);f=f*f*(3.-2.*f);
     return lerp(lerp(h(u),h(u+float2(1,0)),f.x),lerp(h(u+float2(0,1)),h(u+1),f.x),f.y);}
   #include "Finish.cginc"
   #include "HaifengRain.cginc"
   #include "HaifengSigns.cginc"
   float seam(float x,float w){
     float a=max(.001,fwidth(x));
     return (1.-smoothstep(w,w+a,abs(frac(x+.5)-.5)))*saturate(1.-a*1.9);
   }
   float4 frag(v2f i):SV_Target{
     float3 p=i.wp,raw=i.col.rgb,toEye=_WorldSpaceCameraPos-p;
     float dist=max(.001,length(toEye));
     float3 E=toEye/dist,N=normalize(i.n);
     if(dot(N,E)<0)N=-N;
     float3 L=normalize(_WorldSpaceLightPos0.xyz),R=reflect(-E,N);
     float sun=SHADOW_ATTENUATION(i),lit=sun*saturate(dot(N,L));
     float gloss=saturate(dot(R,L)),up=.5+.5*N.y;
     int k=(int)(i.kind.x+.15);
     float2 uv=abs(N.y)>.54?p.xz:float2(abs(N.x)>.65?p.z:p.x,p.y);
     float tooth=tex2D(_Aggregate,uv*.84).b-.5;
     float grain=n(uv*3.73)-.5;
     float low=n(uv*.77)-.5;
     float level=p.y+min(52.,p.z)*.072;
     if(_BelowStreet>6.5){
        clip((_BelowStreet>7.5?p.y+3.757:p.y+p.z*.072)-.024);
        if(k==1||k==214||k==222)discard;
     }
     if(k==222){
        clip(i.kind.y);clip(11.5-dist);
        return float4(.688,.777,.815,1.);
     }
     float3 indirect=lerp(float3(.276,.254,.232),float3(.467,.573,.683),up);
     indirect+=float3(.056,.042,.029)*(1.-smoothstep(.3,5.,level));
     float3 direct=float3(.61,.363,.154)*lit;
     // Project the surveyed materials in metres. The slope is shared with the controller.
     float wet=0.,rough=.91,shine=0.;
     
     float2 relief=0.;
     bool ground=(k==1||k==214||(k==0&&level<.06&&up>.94));
     [branch] if(ground){
        float border=abs(p.x);
        float2 st=mul(float2x2(.96,-.28,.28,.96),p.xz)*.221;
        float3 stones=tex2D(_HFRoad,st).rgb;
        float3 arm=tex2D(_HFRoadARM,st).rgb;
        rough=arm.g;
        float ruts=exp(-15.*pow(abs(border-.79-.055*low),2.));
        float rain=.432*n(uv*float2(.813,.427))+.317*n(uv*float2(1.65,1.07)+7.76)
                 +.251*n(uv*float2(2.84,2.07))+.134*grain+.061*tooth+.081*(arm.r-.65);
        if(k==214)rain+=.034;
        float road=k==1?1.-smoothstep(1.74,2.16,border):1.;
        if(k==1){
           raw=float3(.464,.447,.418);
           raw*=1.-.093*ruts-.18*(1.-road);
           rain+=.138*(1.-road)+.054*ruts-.03*(1.-smoothstep(.01,.41,border));
        }
        float mark=smoothstep(.42,.66,raw.r);
        float flake=mark*smoothstep(.41,.71,grain+.85*tooth+.67*(.57-arm.r));
        raw=lerp(raw,float3(.362,.349,.318),flake*.94);
        raw*=lerp(1.,clamp(stones/float3(.353,.353,.334),.42,1.79),.68-mark*.37);
        raw*=.874+.166*arm.r+.114*low+.075*tooth;
        wet=smoothstep(.472,.667,rain);
        raw*=.856-.267*wet-.089*rain+.12*mark;
        float2 b=tex2D(_HFRoadN,st).rg*2.-1.;
        relief=mul(float2x2(.96,.28,-.28,.96),b)*(.54-.46*wet);
        shine=.038+.092*wet;
     }
     [branch] if(k==141||k==140||k==212||k==213||k==158||k==216||k==0&&!ground){
        bool tile=k==212||k==213||k==158;
        float2 tc=uv*.307;
        float3 cement=_HFCement.Sample(sampler_HFCement,tc).rgb;
        float2 bump=_HFCementN.Sample(sampler_HFCement,tc).rg*2.-1.;
        float3 lime=_HFLime.Sample(sampler_HFCement,uv*.256).rgb;
        float2 flint=_HFLimeN.Sample(sampler_HFCement,uv*.256).rg*2.-1.;
        float streak=n(uv*float2(9.33,.54))*.6+n(uv*float2(31.,1.52))*.4;
        float mold=smoothstep(.33,.655,.4*streak+.39*low+.31*grain+.21*tooth+.132);
        float foot=(1.-smoothstep(.07,1.07,level+.25*grain))*(1.-smoothstep(.65,1.,up));
        float old=k==216?1.:k==141?.82:k==140?.245:.13;
        float3 body=lerp(clamp(cement/float3(.55,.525,.435),.5,1.6),clamp(lime/float3(.459,.424,.361),.4,1.6),old);
        raw*=lerp(1.,body,tile?.57:.92);
        raw*=.984+.063*tooth+.067*grain+.089*low-.167*foot;
        relief=lerp(bump,flint,old)*(tile?.29:.52);
        if(tile){
           float2 a=uv*(k==212?float2(4.23,13.2):k==213?float2(9.5,9.5):float2(4.2,13.8));
           if(k==158)a.x+=.5*floor(a.y);
           float joint=max(seam(a.x,.012),seam(a.y,.024));
           float tileTone=h(floor(a))-.5;
           raw*=.984+.138*tileTone;
           float3 mortar=k==158?float3(.722,.652,.554):lerp(raw*.58,float3(.28,.255,.215),.25);
           raw=lerp(raw,mortar,joint*.87);
           relief+=float2(.035*tileTone,.031*(h(floor(a)+.54)-.5));
           float2 edge=frac(a+.5)-.5;
           relief-=sign(edge)*(1.-smoothstep(.013,.067,abs(edge)))*.21*saturate(1.-fwidth(a)*4.);
           shine=(1.-joint)*(k==158?.021:.126);
        }
        float wear=tile?.38:k==216?1.:.74;
        float chips=smoothstep(.436,.507,.39*grain+.48*low+.34*tooth+.287*streak+.184*foot+.39*(.48-lime.r));
        raw=lerp(raw,cement*.79,chips*.83*wear);
        float soaked=smoothstep(.24,.91,streak+.162*tooth+.177*grain);
        raw*=1.-wear*(.325*mold+.126*streak*streak)-(.103*soaked+.141*foot);
        shine+=.057*soaked;
        raw=lerp(raw,raw*float3(.52,.61,.418),wear*.76*foot*mold);
     }
     if(k==142){
        float2 a=uv*float2(.83,.49);
        float3 wood=tex2D(_HFTimber,a).rgb;
        raw*=clamp(.343+.64*wood/float3(.26,.188,.13),.48,1.52);
        raw*=.928+.142*n(uv*float2(31.,1.05))+.114*grain;
     }
     if(k==217){
        float2 a=uv*float2(3.,13.5);
        float wave=frac(a.y);
        raw*=.966+.121*grain+.11*low+.071*tooth-.367*seam(a.y,.038);
        raw*=1.-.29*smoothstep(.47,.84,n(a*float2(3.,.117))+.29*tooth)*saturate(1.3-level);
        relief.y=.33*cos(6.283*wave)*saturate(1.-fwidth(a.y)*2.);
        shine=.146;
     }
     if(k==218||k==215){
        raw*=.947+.094*tooth+.098*grain+.058*low;
        indirect+=.108;
     }
     float3 tangentB=abs(N.y)>.54?float3(0,0,1):float3(0,1,0);
     float3 tangentA=abs(N.y)<=.54&&abs(N.x)>.65?float3(0,0,1):float3(1,0,0);
     N=normalize(N+tangentA*relief.x+tangentB*relief.y);
     R=reflect(-E,N);
     gloss=saturate(dot(R,L));
     lit=sun*saturate(dot(N,L));
     direct=float3(.61,.363,.154)*lit;
     if(k==223)raw=paintedFrame(raw,uv,tooth,low+.5);
     if(k==224){
        // Warm light transmitted through the curved PET shoulder and foot.
        indirect+=float3(.265,.208,.098);
        shine=.254;
     }
     [branch] if(k==397){
        raw=bottleSleeve(saturate(float2(i.kind.y,1.-i.col.a)));
        indirect+=.24;
        shine=.17;
     }else if(k==396){
        float2 a=saturate(float2(i.kind.y,1.-i.col.a));
        raw=orangePrint(a,i.col.rg*float2(255./18.,255./80.),i.col.b,p,N,E,tooth);
        indirect+=float3(.342,.326,.309);
        direct*=.221;
     }else if(k>=300){
        // Same packing as Tools/ShopType.py. Atlas origin at top left.
        float tile=k-300;
        float2 a=saturate(float2(i.kind.y,1.-i.col.a));
        float2 size,corner;
        if(tile<16.){
           size=float2(2048,384);
           corner=float2(fmod(tile,4.),floor(tile*.25))*size;
        }else if(tile<32.){
           size=float2(512,1024);
           corner=float2((tile-16.)*512.,1536.);
        }else{
           size=float2(1024,384);
           corner=float2(fmod(tile,8.),floor((tile-32.)*.125))*size+float2(0,2560);
        }
        float2 tex=(corner+(.009+.982*a)*size)/float2(8192.,4096.);
        tex.y=1.-tex.y;
        if(tile>=64.){
           float2 st=(float2(fmod(tile,8.),floor((tile-64.)/8.))+.013+.974*a)/float2(8.,4.);
           st.y=1.-st.y;
           raw=_HFLabels.SampleGrad(sampler_HFPrint,st,ddx(st)*.87,ddy(st)*.87).rgb;
        }else raw=_HFPrint.SampleGrad(sampler_HFPrint,tex,ddx(tex)*.837,ddy(tex)*.837).rgb;
        raw*=.995+.042*tooth+.035*grain+.041*low;
        raw*=1.-.118*smoothstep(.53,.705,grain+.68*low+.442*tooth);
        int id=k-300;
        bool lantern=tile>=16.&&tile<32.;
        bool fascia=tile<16.||tile==44.||tile==45.||tile==47.||tile==62.;
        bool outdoor=id<=47||id==60||id==61||id==62||id==63||id==88||id==89||id==94||id==95;
        float2 panelSize=max(.041,i.col.rg*float2(255./18.,255./80.));
        outdoor=outdoor&&id!=46&&(id!=61||panelSize.x>.52);
        indirect+=lantern?float3(.558,.426,.285):fascia?float3(.343,.25,.157):float3(.218,.168,.129);
        if(id>=70&&id<=81){
           // The shelf above shades the printed tops. Keep small type crisp.
           indirect*=.84+.092*a.y;
           raw*=1.-.127*pow(abs(a.x*2.-1.),4.);
        }
        [branch] if(outdoor)agedSign(raw,indirect,id,a,panelSize,i.col.b,tooth,p);
        direct*=.37;
     }
     float3 spill=eveningSpill(p,level,N,k);
     float3 c=raw*(indirect+direct+spill*(k>=300?.422:1.));
     if(k==5)c=raw*(.487+.292*up+lit*.27)+raw*float3(.414,.208,.034)*pow(saturate(-dot(E,L)),2.);
     if(k==220){
        c+=.24*sun*pow(gloss,38.)+.083*pow(1.-saturate(dot(E,N)),4.);
        float fleck=smoothstep(.56,.678,tooth+.244*grain+.294*low);
        c*=1.-.202*fleck;
        c+=.035*pow(1.-saturate(dot(E,N)),2.);
     }
     if(k==145)c=Fixture(p)*(level>3.28?raw*float3(1.63,1.18,.826):(level>1.81?raw*1.114:raw*.533));
     if(k==144&&abs(N.y)<.2){
        float axis=abs(N.x)>.57?p.z:p.x;
        float centre=abs(N.x)>.57?(axis+10.66)/3.455:(axis+1.33)/2.667;
        float window=h(float2(floor(centre),floor((level-.59)*.327)+sign(p.x)*11.));
        float curtain=.93+.059*cos(36.3*axis+2.7*window);
        if(level>4.03&&window>.718&&i.kind.y>2.)
           c=lerp(c,float3(.872,.557,.276)*curtain,.58+.29*window);
        if(level<3.2&&i.kind.y>2.&&p.z>62.&&abs(p.x-1.552)<6.68)
           c+=float3(.171,.159,.111);
     }
     if(k==144)c+=float3(.069,.083,.101)*smoothstep(-.2,.7,R.y);
     if(dist<148.&&k<300)c=finishSurface(i,float4(c,1.)).rgb;
     c+=shine*sun*pow(gloss,ground?15.:33.);
     if(k==144)c*=.958+.075*n(uv*float2(11.2,1.15))+.04*tooth;
     [branch] if(ground&&_BelowStreet<.5&&_Survey<.5){
        float2 screen=i.projected.xy/max(.001,i.projected.w);
        c=wetAsphalt(c,p,E,screen,wet,dist,tooth,grain,rough,k);
        c+=sun*float3(.457,.253,.09)*pow(gloss,71.)*(.27+.73*wet);
     }
     if(level<.19&&abs(p.x)<9.9&&p.z<64.9&&(k==0||k==1||k==140||k==214)){
        float2 contactUV=(p.xz+float2(10.,15.))/float2(20.,80.);
        float occlusion=tex2D(_HFContact,contactUV).r;
        float opacity=1.-smoothstep(.029,.153,level-.109*smoothstep(61.6,61.9,p.z));
        c*=1.-occlusion*float3(.749,.761,.723)*opacity;
     }
     float haze=max(0.,dist-4.);
     float toward=pow(saturate(dot(-E,normalize(float3(.137,.348,1.)))),3.5);
     float3 fog=lerp(float3(.434,.56,.627),float3(.938,.72,.501),toward*.843);
     float humid=_AirDay+.007*smoothstep(41.,121.,dist);
     c=lerp(c,fog,1.-exp(-haze*humid));
     c+=float3(.218,.108,.037)*pow(saturate(dot(-E,normalize(float3(.137,.348,1.)))),41.)*saturate(haze/58.);
     c=min(c,.878)+.122*(1.-exp(-8.2*max(0.,c-.878)));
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
   struct v2f {V2F_SHADOW_CASTER; float3 reveal:TEXCOORD1;};
   v2f vert(MeshData v){breeze(v);v2f o;o.reveal=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);if(v.kind.x==222.)o.pos=float4(2,2,2,1);return o;}
   float4 frag(v2f i):SV_Target {SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
