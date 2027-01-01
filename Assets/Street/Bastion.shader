Shader "Lane/Bastion"{
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  struct FortVertex{float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 kind:TEXCOORD0;};
  float2 turn79(float2 p,float t){float s=sin(t),c=cos(t);return float2(p.x*c-p.y*s,p.y*c+p.x*s);}
  void moveFort(inout FortVertex v){
    int k=(int)floor(v.kind.x);
    float t=_Time.y;
    if(k==975){
      float2 center=float2(-.375,1.997);
      float wobble=frac(t*6.193);
      v.vertex.xz=center+(v.vertex.xz-center)*(.116+1.949*wobble);
      v.vertex.y-=.006*wobble*wobble;
    }else if(k==974){
      float g=frac(t*3.173+v.kind.y);
      v.vertex.y-=g*g*.496;
      v.vertex.x+=g*.007;
    }else if(k==972){
      float swell=sin(v.vertex.x*1.6+v.vertex.z*2.1+t*1.87);
      v.vertex.y+=v.kind.y*(.151*swell+.051*sin(t*4.1+v.vertex.z*6.43));
      v.normal.xz+=v.kind.y*.11*float2(.7,1.)*cos(v.vertex.x*1.6+v.vertex.z*2.1+t*1.87);
    }else if(k==973){
      v.vertex.x+=2.746*clamp(1.31*sin(t*.514-1.537),-1.,1.);
      v.kind.x=v.kind.y;
    }else if(k==967){
      float2 hub=float2((v.kind.x-967.22)/.006,v.kind.y);
      float a=.391*t+.146*sin(t*.831+hub.x)+hub.y;
      v.vertex.xy=hub+turn79(v.vertex.xy-hub,a);
      v.normal.xy=turn79(v.normal.xy,a);
    }else if(k==968){
      float a=.113*sin(1.76*t)+.053*sin(t*2.139);
      v.vertex.yz=float2(v.kind.y,1.357)+turn79(v.vertex.yz-float2(v.kind.y,1.357),a);
      v.normal.yz=turn79(v.normal.yz,a);
    }else if(k==966){
      v.vertex.z+=.042*sin(t*2.78+v.vertex.x*2.91)*v.kind.y;
    }else if(k==969){
      float a=v.kind.y;
      v.vertex.x+=10.*frac(.067*t+a*.38);
      v.vertex.y+=.139*sin(t*1.38+a)+.068*sin(t+a*1.62);
      v.vertex.z+=.763*sin(t*.33+a);
    }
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
   v2f vert(FortVertex v){
     moveFort(v);v2f o;o.pos=UnityObjectToClipPos(v.vertex);
     o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.normal=UnityObjectToWorldNormal(v.normal);
     o.col=v.color;o.tag=v.kind;TRANSFER_SHADOW(o);return o;
   }
   Texture2D _FellCrag,_HFTimber,_FellCragN,_FellMasonry;
   SamplerState sampler_FellCrag;
   #define MAP(tex,uv) tex.Sample(sampler_FellCrag,uv).rgb
   float _BelowStreet;
   float3 _FortSun;
   float hash79(float2 p){
      float3 f=frac(p.xyx*.1031);f+=dot(f,f.yzx+33.33);return frac((f.x+f.y)*f.z);
   }
   float wash(float2 p){
     float2 cell=floor(p),u=frac(p);u=u*u*(3.-2.*u);
     return lerp(lerp(hash79(cell),hash79(cell+float2(1,0)),u.x),
                 lerp(hash79(cell+float2(0,1)),hash79(cell+1.),u.x),u.y);
   }
   float filteredGrain(float2 st){
     float footprint=max(length(ddx(st)),length(ddy(st)));
     return (wash(st)-.5)*(1.-smoothstep(.29,1.66,footprint));
   }
   float4 frag(v2f i):SV_Target{
     float3 p=i.world,V=_WorldSpaceCameraPos-p;
     float dist=length(V);V/=max(.001,dist);
     float height=p.y+.072*p.z;
     if(_BelowStreet>10.5)clip(height-.015);
     int k=(int)floor(i.tag.x+.12);
     float3 n=normalize(i.normal);if(dot(n,V)<0.)n=-n;
     float3 base=i.col.rgb;
     float3 absN=abs(n);
     bool top=absN.y>.672;
     float2 q=top?p.xz:absN.x>absN.z?p.zy:p.xy;
     float f=MAP(_FellCrag,q*.512).r-.413;
     float b=MAP(_FellCrag,q*2.134).r-.43;
     float a=MAP(_FellMasonry,q*.342).r-.469;
     float s=filteredGrain(q*121.32);
     float chip=filteredGrain(q*39.34+f*1.19);
     float wear=wash(q*1.17+1.24*f)+.651*b+.49*chip+.413*f;
     float sweep=wash(q*float2(8.1,.362)+b*.309+f*.383);
     float pits=smoothstep(.384,.67,-s-.395*chip-.196*b);
     float metal=0.,rough=.84,relief=.113,ao=1.;
     float3 light=normalize(_FortSun);
     float shade=SHADOW_ATTENUATION(i);
     if(k==961||k==951){
       float margin=abs(p.x+.16*sin(.61*p.z));
       float grit=filteredGrain(p.xz*254.);
       float bed=wash(p.xz*float2(.593,.23))+.48*f+.284*b+.286*chip;
       float strip=1.-smoothstep(.051,.094,abs(p.x-.047*sin(p.z*.64)));
       strip*=step(.327,frac(p.z/4.12+.248));
       strip=max(strip,.72*(1.-smoothstep(.036,.065,abs(margin-1.513))));
       strip*=smoothstep(.397,.791,wear-.217*s+.298*f)*.78;
       float3 tar=lerp(float3(.265,.253,.249),float3(.543,.519,.459),.53+1.13*f+.64*a+.211*b);
       tar=lerp(tar,float3(.912,.69,.297),strip);
       float2 m=p.xz*float2(.729,.331);
       float cracks=min(abs(wash(m+f*.327+b*.186)-.42),abs(wash(m*1.716+b*.1)-.73));
       tar*=1.-.402*(1.-smoothstep(.001,.019,cracks))*smoothstep(.14,.52,wear);
       tar*=1.+.382*s+.47*grit+.183*chip+.35*b-.431*pits;
       float corrugation=sin(58.*(p.x*.848+p.z*.51)+7.4*wash(p.xz*1.743)+.84*f);
       float3 dune=float3(.816,.645,.412)*(1.+.372*a+.28*f+.213*b+.147*s+.211*grit+.044*corrugation*(1.-smoothstep(2.,9.,dist)));
       dune+=float3(.096,.047,.011)*smoothstep(.46,.753,wear);
       float spread=smoothstep(.31,.837,margin*.392+bed*.676+.091*s+.143*chip-.246);
       spread*=1.-.523*(1.-smoothstep(.09,.31,abs(margin-.858-.079*sin(p.z*.56))));
       base=k==951?dune:lerp(tar,dune,spread);
       if(k==961){
         // Two differently worn truck tracks run through the wind-blown grit.
         float offset=p.x+.21*sin(p.z*.433)+.055*sin(p.z*1.8);
         float r=abs(offset)-.903;
         float ridge=abs(frac(p.z*4.75+1.981*abs(r)+.096*f)-.5);
         float footprint=1.-smoothstep(.107,.181,abs(r)+.04*b+.017*chip);
         float stamp=1.-smoothstep(.149,.263,ridge);
         stamp*=smoothstep(.012,.034,abs(r))*(1.-smoothstep(9.,26.,dist));
         float mark=footprint*saturate(.24+.81*spread)*smoothstep(.18,.68,.74*wear+.272*bed);
         base*=1.-(.124+.359*stamp)*mark;
         float2 spills=(p.xz-float2(2.857,15.84))*float2(.611,.316);
         float leak=1.-smoothstep(.59,1.08,length(spills)+.716*f+.331*b+.184*chip);
         float2 puddle=(p.xz-float2(-3.134,26.127))*float2(.71,.498);
         float wet=1.-smoothstep(.254,1.01,length(puddle)+.87*f+.31*b+.445*chip);
         base*=1.-.473*leak-.286*wet;
         rough-=.526*max(wet,leak);metal+=.272*leak+.166*wet;
       }
       ao*=1.-.286*smoothstep(2.313,4.79,margin)*(1.-smoothstep(45.,54.,p.z));
       relief=.291;
     }else if(k==956||k==955){
       float2 g=q*.316;
       float l=MAP(_FellCrag,g*.718).r-.413;
       float streak=wash(float2(p.x*2.03+p.z*.428,p.y*.153)+.923*l+.773*f);
       float tarnish=saturate(.29+.464*wear+.619*l+.26*streak+.109*chip);
       float verdigris=smoothstep(.28,.684,tarnish+(k==955?-.322:.092));
       float3 under=lerp(float3(.257,.127,.065),float3(.839,.511,.196),.437+.353*streak+.49*f+.21*a);
       float3 aged=lerp(float3(.121,.278,.257),float3(.531,.718,.594),saturate(.16+.619*streak+.497*l+.368*wear));
       base=lerp(under,aged*lerp(.62,1.216,dot(base,float3(.3,.59,.11))),verdigris);
       base*=1.+.274*chip+.318*l+.223*s+.242*b-.21*pits;
       // Long green runs beneath oxidised plate seams. The upright
       // coordinates follow the lean of the iron armature.
       float2 sheet=turn79(p.xy-float2(2.36,19.72),.35);
       float2 cell=sheet/float2(2.864,2.149);
       cell.x+=.5*frac(floor(cell.y)*.5);
       float2 seam=abs(frac(cell+.5)-.5);
       float exposure=smoothstep(.024,.352,wear);
       float portrait=smoothstep(4.671,8.191,length((p.xy-float2(2.36,19.72))*float2(1.16,.783)));
       float joint=(1.-smoothstep(.006,.029,min(seam.x,seam.y)))*exposure;
       float pin=(1.-smoothstep(.009,.024,length(float2(seam.y-.051,(frac(cell.x*5)-.5)*.243))));
       float runoff=smoothstep(.674,.96,wash(p.xy*float2(4.,.462)+l*.32));
       base*=1.-(.213*joint+.211*pin)*(.142+.858*portrait)-.112*runoff+.12*exposure*f;
       base=lerp(base,float3(.187,.414,.356),.184*runoff);
       // The shelter of the crown leaves a quieter, mostly green finish.
       float3 castGreen=float3(.368,.562,.487)*(1.+.42*l+.18*streak+.17*f+.159*b);
       base=lerp(base,castGreen*lerp(.44,1.28,dot(i.col.rgb,float3(.3,.59,.11))),.672*(1.-portrait));
       if(i.tag.y<0.)base*=1.-.827*saturate(-i.tag.y);
       metal=lerp(.94,.234,verdigris);rough=lerp(.338,.686,verdigris);
       relief=.126;
     }else if(k==971){
       float band=wash(q*float2(2.,.36)+.071*b);
       base*=.91+.213*band+.172*f;metal=.73;rough=.266;
     }else if(k==16){
       float3 r=reflect(-V,n);
       base=lerp(base*.517,float3(.494,.681,.739),.504*smoothstep(-.063,.59,r.y));
       base+=.037*sweep+.029*a;
       rough=.239;relief=.025;
     }else if(k==957||k==962){
       base*=.84+.214*wear+.216*a+.207*b+.14*s;
       if(k==962)metal=.46;
     }else if(k==953||k==963){
       if(k==963){
         float2 strat=float2(q.x*.066,p.y*.79+f*.236);
         float grit=MAP(_FellCrag,q*.065).r-.41;
         float bed=wash(strat+grit*.36);
         base*=.718+.529*bed+1.11*grit+.47*f+.246*wash(q*float2(1.461,.083));
       }else{
         float hole=smoothstep(.762,1.024,wear+.188*chip+.115*sweep);
         base*=.974+.48*a+.365*b+.339*f+.244*s-hole*.164-.136*sweep-.126*pits;
         if(p.z<52.&&height<4.8&&!top){
           float vein=abs(wash(q*float2(1.083,.639)+.126*f+.038*b)-.62);
           float crack=(1.-smoothstep(.003,.014,vein))*smoothstep(.291,.654,wear);
           float stain=smoothstep(.483,.821,sweep+.18*f+.169*chip);
           float damp=1.-smoothstep(.11,1.31,height+.273*chip-.455*stain);
           base*=1.-.531*crack-.19*stain-.317*damp;
         }
       }
       relief=.271;
     }else if(k==954){
       float plank=MAP(_HFTimber,q*float2(.651,2.541)).r;
       base*=.66+1.042*plank+.246*f+.266*s+.132*chip;
     }else if(k==965||k==966||k==972){
       base*=.984+.231*f+.172*chip+.286*filteredGrain(q*float2(89.,261.));
       base=lerp(base,float3(.642,.441,.241),saturate((sweep-.41)*.39+.077));
     }else if(k==974){
       float glint=pow(saturate(dot(reflect(-V,n),light)),4.);
       return float4(lerp(float3(.185,.344,.379),float3(1.,.968,.863),.38+.519*glint+.311*sin(p.y*69.-_Time.y*23.)),1.);
     }else if(k==975){
       return float4(.241,.339,.356,1.);
     }else if(k==969){
       clip(dist-2.37);
       return float4(base*(.683+.218*smoothstep(2.37,6.,dist)),1.);
     }else if(k==970)return float4(base*.954,1.);
     else{
       // Chip scale is filtered in screen space. Exposed steel reflects
       // tightly, hydrated rust underneath the remaining paint is matte.
       float edge=smoothstep(.428,.69,wear+.189*s+.26*sweep-.153+.108*a);
       float leak=top?0.:smoothstep(.49,.853,sweep+.176*b+.169*chip+.183*f);
       float threshold=(k==950||k==4||k==964)?.684:.909;
       float rot=smoothstep(threshold,threshold+.18,.786*wear+.254*leak+.158*f+.164*chip+.152*s);
       float bare=smoothstep(.374,.641,-chip-.472*b-.427*f+.166*s)*edge;
       if(k==959||k==968){rot*=.22;bare*=.271;}
       if(p.z<53.&&k!=959&&k!=968){
         // Oxide creeps through cracks in the paint. Narrow, dark runs
         // beneath each exposed chip follow gravity, not the UV direction.
         float streak=wash(q*float2(22.31,.83)+.327*f+.083*chip);
         float fleck=saturate(.23+1.677*chip+.328*f+.473*b+.49*s);
         float bleed=smoothstep(.541,.857,streak+.331*leak+.34*b)*smoothstep(.393,.718,wear);
         float scaleEdge=smoothstep(.593,.83,wear+.114*f+.16*chip+.117*sweep);
         rot=max(rot,saturate(.341*bleed+.413*fleck*scaleEdge+(k==958?.348:0.)));
         base*=1.-.189*bleed-.136*scaleEdge-.185*rot;
         relief+=.139*rot;
       }
       float3 scale=lerp(float3(.253,.118,.057),float3(.73,.293,.095),saturate(.37+1.01*f+.601*b+.411*s));
       base=lerp(base,float3(.434,.429,.406),bare);
       base=lerp(base,scale*(.786+.173*sweep+.19*chip),rot);
       base*=1.+.163*s+.241*a+.26*f+.126*b-.13*leak-.198*pits-.121*edge;
       if(k==964)base*=.694+.25*step(.278,frac(q.x*8.46))+.102*step(.53,frac(q.y*21.));
       metal=lerp(k==950||k==4?.677:.194,.961,bare)*(1.-rot);
       rough=lerp(.471-.24*bare,.928,rot);
     }
     float2 bump = MAP(_FellCragN,q*.931).rg-.5;
     bump+=.326*float2(chip,s)+.364*float2(b,f);
     n=normalize(n+(top?float3(bump.x,0.,bump.y):absN.x>absN.z?float3(0.,bump.y,bump.x):float3(bump.x,bump.y,0.))*relief);
     if(p.z>53.&&p.z<115.){
       // Road grit builds up along the rocker panels. The wind carries
       // long wisps of fine sand from the dunes across the old asphalt.
       float edgeDirt=wash(p.xz*float2(.397,1.947)+.433*b+.736*f);
       float gritWear=smoothstep(.472,.923,edgeDirt+.433*f+.181*chip);
       if(k==953&&abs(p.x)<7.&&n.y>.85){
          base=lerp(base,float3(.773,.596,.393),gritWear*.56);
          base*=1.-.246*abs(a)-.282*abs(f)-.144*abs(b);
       }
       if(k==952&&p.z<102.&&abs(p.x)<13.){
          float hole=smoothstep(.607,1.016,.74*wear+.34*sweep+.18*f+.304*b);
          base=lerp(base,float3(.34,.136,.067)+.18*chip,hole*.823);
          base*=.913+.142*edgeDirt;
       }
     }
     if(height<1.27&&k!=961&&k!=951&&p.z<52.){
       float settling=1.-smoothstep(-.11,.89,height+.097*chip+.311*b);
       base=lerp(base,float3(.626,.481,.299),.24*settling);
       ao*=1.-.313*settling;
     }
     float dust=saturate(.397*(n.y-.493)+.086*f+.047*chip);
     base=lerp(base,float3(.789,.617,.392),dust*.713);
     float nv=saturate(dot(n,V)),nl=saturate(dot(n,light));
     float nh=saturate(dot(n,normalize(light+V)));
     float3 reflection=reflect(-V,n);
     float3 tint=lerp(float3(1.,.932,.861),base*1.38,metal);
     if(p.z<52.&&height<6.9){
       // Sunlight falls off under the projecting shop floors. The lower
       // corners stay warm from the sand while open sky remains cool.
       float shelter=smoothstep(1.349,5.441,abs(p.x))*(1.-smoothstep(3.2,6.9,height));
       ao*=1.-shelter*(.084+.089*(1.-shade)+.053*(1.-n.y));
     }
     float3 sky=float3(.516,.587,.681)*(.82+.18*n.y)+float3(.153,.082,.026)*saturate(1.-n.y);
     float3 lit=base*(sky*ao+float3(.807,.637,.43)*shade*(.074+.926*nl));
     float fres=pow(1.-nv,4.);
     float3 spec=tint*lerp(.091,.53,metal)*pow(nh,exp2(9.-7.343*rough))*shade*nl;
     spec+=lerp(.026,.184,metal)*float3(.823,.941,1.067)*saturate(reflection.y)*(.39+fres)*(1.-rough);
     lit+=spec;
     if(k==972){
        float weave=.43+.27*wear+.193*a;
        lit+=float3(1.16,.674,.261)*weave*base*(.556+.367*abs(dot(n,light)));
     }
     if(p.z<9.&&p.z>0.&&height<3.25){
        float3 sconce=float3(3.966,2.017,3.549)-p;
        float3 counter=float3(-4.391,2.126,clamp(p.z,2.633,5.209))-p;
        float3 lamp=p.x>0.?sconce:counter;
        float lambert=saturate(dot(n,normalize(lamp)));
        float warmPool=(.118+.514*lambert)/(.496+dot(lamp,lamp));
        lit+=(base+.036)*warmPool*float3(1.,.611,.211)*(1.-smoothstep(2.91,3.25,height));
     }
     if(k==971)lit+=base*float3(.34,.258,.116);
     lit=lit-.654*max(0.,lit-.789);
     float distHaze=1.-exp(-max(0.,dist-12.)*.0028-max(0.,dist-87.)*.0053);
     float3 haze=lerp(float3(.874,.755,.612),float3(.779,.815,.826),smoothstep(3.,45.,p.y));
     if(k==955||k==956)distHaze*=.564;
     if(p.z>140.&&k!=963)distHaze+=.094*smoothstep(140.,147.,p.z);
     if(k==963)distHaze=lerp(distHaze,1.,.112+.12*(1.-smoothstep(4.,28.,p.y)));
     float low=1.-smoothstep(-8.,3.9,p.y+1.441*wash(p.xz*.164+_Time.y*.012));
     distHaze+=.194*low*smoothstep(51.,81.,p.z);
     return float4(lerp(lit,haze,saturate(distHaze)),1.);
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
   v2f vert(FortVertex v){
     moveFort(v);v2f o;o.tag=v.kind;
     TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;
   }
   float4 frag(v2f i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
