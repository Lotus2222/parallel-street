Shader "Lane/Plain" {
 Properties { _PNDepth("Lamp depth",2D)="white"{}  _PlainType("Sign letters",2D)="black"{} }
 SubShader {
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  struct PNv {float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR;float2 kind:TEXCOORD0;};
  void fieldWind(inout PNv v){
   int k=round(v.kind.x);
   if(k==985||k==986||k==997){
    float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
    float w=sin(dot(p.xz,float2(.76,.41))-_Time.y*1.24)+.38*sin(2.8*p.x+.9*p.y-_Time.y*2.3);
    v.vertex.xz+=float2(.84,.31)*w*(k!=986?.046:.059*saturate(v.kind.y));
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
   sampler2D _PlainType;
   struct OutPN { float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 tag:TEXCOORD2;float4 c:COLOR;SHADOW_COORDS(3) };
   OutPN vert(PNv v){
    fieldWind(v); OutPN o;o.pos=UnityObjectToClipPos(v.vertex);
    o.p=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);
    o.c=v.color;o.tag=v.kind;TRANSFER_SHADOW(o);return o;
   }
   float randPN(float2 p){
    float3 a=frac(p.xyx*float3(.11331,.13739,.12733));a+=dot(a,a.yzx+19.19);
    return frac((a.x+a.y)*a.z);
   }
   float valuePN(float2 p){
    float2 t=frac(p),q=floor(p);t=t*t*(3.-2.*t);
    return lerp(lerp(randPN(q),randPN(q+float2(1,0)),t.x),lerp(randPN(q+float2(0,1)),randPN(q+1.),t.x),t.y);
   }
   float wallPN(float2 st,float offset){
    float2 g=st;g.x+=offset*frac(floor(g.y)*.5);
    float2 s=abs(frac(g)-.5);
    float2 seam=smoothstep(.438-fwidth(g)*.36,.47+fwidth(g)*.37,s);
    return .925+.14*randPN(floor(g))-.245*max(seam.x,seam.y);
   }
   sampler2D _PNDepth;
   float pcf(float2 uv,float z){
    return step(z,tex2Dlod(_PNDepth,float4(uv,0.,0.)).r);
   }
   float contactPN(float3 l,int slot){
    float2 st=.5-l.xz*(.15/max(l.y,.05));
    if(l.y<.1||any(abs(st-.5)>.496))return 1.;
    float2 delta=float2(1./2048.,1./1024.);
    float2 base=(st*512.-.5),f=frac(base);
    float2 uv=(floor(base)+.5+float2(slot%4,slot/4)*512.)*delta;
    float z=l.y-.045-.009*l.y;
    return .17+.83*lerp(lerp(pcf(uv,z),pcf(uv+float2(delta.x,0),z),f.x),
                   lerp(pcf(uv+float2(0,delta.y),z),pcf(uv+delta,z),f.x),f.y);
   }
   float pool(float3 p,float3 normal,float3 lamp,float spread,int slot){
    float3 l=lamp-p;
    float r2=dot(l,l);
    if(r2>174.)return 0.;
    float diffuse=.17+.83*saturate(dot(normal,l*rsqrt(r2+.01)));
    return contactPN(l,slot)*diffuse*exp2(-r2*spread)*(.28+.72*smoothstep(-1.,.44,l.y));
   }
   float4 frag(OutPN i):SV_Target{
    float3 p=i.p,v=_WorldSpaceCameraPos-p,n=normalize(i.n);
    float d=length(v);v/=max(.01,d);
    if(dot(n,v)<0.)n=-n;
    int k=(int)round(i.tag.x);
    float level=p.y+.072*p.z;
    // Keep the shared street, drainage slots, bike and the three manholes.
    // The bank of the ditch is exposed on both sides of the short bridge.
    if(k==0&&abs(p.x)>3.36&&p.z>29.&&level<.005)discard;
    float3 a=i.c.rgb;
    float2 st=abs(n.y)>.69?p.xz:float2(abs(n.x)>.65?p.z:p.x,p.y);
    float2 signUV=float2(frac(i.tag.x)*2.5,i.tag.y);
    float glyph=tex2Dbias(_PlainType,float4(signUV,0,-.48)).r;
    if(k>=1000)clip(glyph-.29);
    if(k==997){
     float2 q=signUV*2.-1.;
     clip(.99-dot(q,q)-.54*valuePN(signUV*7.)+.59*(valuePN(signUV*21.)-.5));
     a*=.84+.29*valuePN(signUV*18.);
    }
    float aa=1.-smoothstep(.01,.085,max(fwidth(st.x),fwidth(st.y)));
    float grit=(randPN(floor(st*217.))-.5)*aa;
    float mottling=valuePN(st*1.51)-.5;
    float micro=(valuePN(st*38.)-.5)*aa;
    if(k>=970&&k<=972){
     // Long mineral tracks under the coping and small areas of spalled
     // render have different scales. All sampling stays on the wall.
     float rain=valuePN(st*float2(6.3,.41))*.63+valuePN(st*float2(27.,1.11))*.37;
     float stone=.51*valuePN(st*2.4)+.23*valuePN(st*5.4)+.17*valuePN(st*18.)+.09*(micro+.5);
     float soak=saturate(1.-level+.62*(rain-.5));
     a*=.98+.23*mottling+.2*micro+.21*grit-.58*smoothstep(.50,.96,rain)-.27*soak;
     if(k==970){
      float2 grid=st*float2(13.89,5.32);
      float loose=randPN(floor(grid));
      float tile=wallPN(grid,0.);
      a*=lerp(.89,tile*tile,aa);
      a=lerp(a,float3(.14,.121,.088),aa*smoothstep(.965,1.,loose)*smoothstep(.52,.70,stone));
     }
     if(k==971){
      float bare=smoothstep(.58,.66,stone+.13*grit+.36*soak);
      float brick=wallPN(st*float2(3.84,12.25),1.);
      float3 baseCoat=float3(.33,.286,.21)*(.87+.4*micro+.32*mottling);
      a=lerp(a,baseCoat,bare);
      a=lerp(a,float3(.34,.19,.135)*brick,smoothstep(.74,.79,stone+.33*soak+.17*micro)*aa);
     }
     if(k==972)a*=float3(1.,.936,.912)*(.93+.34*(stone-.51));
    }else if(k==1||k==987){
     float track=exp2(-18.*pow(abs(abs(p.x)-1.09),2.));
     a=float3(.244,.258,.266)*(.9+track*.15+.21*mottling+.28*micro+.34*grit);
     float patch=abs(valuePN(st*.68)+.18*valuePN(st*3.1)-.55);
     a*=.72+.28*smoothstep(.001,.019,patch);
     a+=.073*smoothstep(1.7,2.02,abs(p.x))*(.9+micro);
    }else if(k==981||k==994){
     float2 repeat=st*(k==981?float2(3.8,12.1):float2(4.8,8.));
     a*=lerp(.95,wallPN(repeat,k==981?1.:0.),aa);
     a*=1.+.09*grit+.11*mottling;
    }else if(k==980||k==0||k==982||k==983){
     a*=1.+.11*grit+.17*mottling+.16*micro;
     if(k==980&&n.y<.3)a*=.87+.13*valuePN(st*float2(7.,.32));
    }else if(k==986){
     float row=.5+.5*sin(p.x*9.+p.z*1.3);
     a*=.91+.49*mottling+.14*row*aa+.11*grit;
    }else if(k==996){
     float wave=valuePN(st*float2(4.4,2.6)+.07*_Time.y);
     a=float3(.119,.177,.198)*(.55+.66*wave);
     a*=.60+.4*smoothstep(.0,.82,min(p.z-41.49,46.51-p.z));
    }
    // Dust collects along the skirting, mineral streaks below the coping
    // follow the wall in local metres. Edge rust breaks up the roller shutters.
    if(d<59.&&(k==975||k==980||k==981||k==982||k==994||k==1000)){
     float decay=valuePN(st*float2(4.1,.57))*.55+valuePN(st*float2(21.,1.4))*.3+.15*(grit+.5);
     float edge=1.-smoothstep(.02,.88,level-.46*decay);
     float streak=smoothstep(.51,.83,decay);
     float cool=step(.1,abs(n.y));
     a*=1.-(.19*edge+.21*streak)*(1.-.56*cool);
     float flake=smoothstep(.56,.69,decay+.24*micro+.17*mottling);
     if(k==982||k==975) {
      if(p.x< -4.64&&p.z>6.02&&p.z<15.04){
       float drips=valuePN(float2(st.x*16.,st.y*.68));
       float bottom=1.-smoothstep(.25,.68,level-.48*drips);
       float seam=min(min(abs(p.z-6.52),abs(p.z-10.77)),min(abs(p.z-11.3),abs(p.z-14.61)));
       float joints=1.-smoothstep(.013,.31,seam);
       a=lerp(a,float3(.31,.191,.101),saturate(.32*bottom+.63*drips*(bottom+joints)));
       if(level>2.91&&a.r>a.g*1.6){
        float paintLoss=smoothstep(.58,.817,decay+.21*micro+.131*grit+.124*mottling);
        a=lerp(a,float3(.56,.41,.38),paintLoss*.81);
       }
      }
      float rust=flake*(.19+.69*edge);
      a=lerp(a,float3(.334,.203,.124),rust);
      a=lerp(a,dot(a,float3(.27,.58,.15)),.13+streak*.32);
     }else{
      a=lerp(a,float3(.469,.447,.383),flake*(.07+.23*edge));
      if(k==1000)a*=.75+.24*decay;
     }
    }
    if(k==975){
     float scratch=valuePN(st*float2(3.1,106.));
     float stain=valuePN(st*float2(11.,.79));
     a*=.865+.16*micro+.106*grit+.29*(scratch-.34)+.29*(stain-.5);
    }
    if(k==1003){
     float age=.53*valuePN(st*4.7)+.24*valuePN(st*16.)+.23*valuePN(st*39.)+.112*grit;
     if(p.z>15.) clip(.65-age);
     a*=1.+.21*grit+.18*micro+.24*mottling;
    }
    float moon=saturate(dot(n,normalize(float3(.64,.78,-.4))));
    float occlusion=SHADOW_ATTENUATION(i);
    float3 baseLight=float3(.092,.126,.167)+float3(.113,.149,.183)*moon*(.23+.77*occlusion);
    float3 c=a*baseLight;
    if(d<120.){
     float gold=pool(p,n,float3(-1.77,5.99,-4.21),.045,0)+pool(p,n,float3(1.76,5.01,9.4),.049,1)
          +pool(p,n,float3(-1.87,4.50,16.5),.037,2)+pool(p,n,float3(-3.31,3.27,33.64),.049,4);
     float bank=pool(p,n,float3(-6.777,3.116,3.04),.211,5);
     bank*=smoothstep(.47,.95,p.z)*(1.-smoothstep(5.12,5.35,p.z));
     bank*=1.-smoothstep(-5.21,-3.82,p.x)*.82;
     float3 local=gold*float3(.898,.525,.218)+bank*float3(.61,.735,.721);
     // Only the self-service vestibule and the bank sign are live.
     float glassCanopy=0.,redSpill=0.;
     if(p.x<-.4&&p.z>-11.5&&p.z<7.2){
      float along=abs(p.z+2.);
      float2 dz=float2(p.x+4.59,p.y-6.36);
      float gate=1.-smoothstep(7.83,8.64,along);
      redSpill=gate*(.28*exp2(-dot(dz,dz)*.62)+.39*exp2(-5.*abs(dz.y)-2.*abs(dz.x)));
      float lampZ=frac((p.z+9.2)/1.6+.5)-.5;
      float3 cone=float3(p.x+4.57,p.y-3.53,lampZ*1.6);
      glassCanopy=gate*smoothstep(-.12,.53,-cone.y)*exp2(-dot(cone,cone)*.42)*exp2(-cone.z*cone.z*2.);
      local+=redSpill*float3(.92,.038,.017)+glassCanopy*float3(.24,.285,.30);
     }
     float contact=lerp(.63,1.,smoothstep(.04,.6,level));
     if(k==1||level<.115)contact=1.-.23*smoothstep(1.84,2.04,abs(p.x))*(1.-smoothstep(2.04,2.48,abs(p.x)));
     c=(c+a*local)*contact;
     if(k==1){
      float worn=valuePN(p.xz*6.+valuePN(p.xz*2.));
      c+=float3(.015,.015,.014)*smoothstep(.53,.79,worn+.19*grit);
      c*=1.-.37*smoothstep(.55,.85,valuePN(p.xz*float2(.93,.56))+.126*mottling);
     }
     if(p.x< -5.14&&p.z> -9.3&&p.z< -4.7&&p.y<3.2)c*=.63;
     if(k==974&&n.y>.93&&p.x< -5.2&&p.z>.8&&p.z<5.3){
      float3 ray=reflect(-v,n);
      float3 q=p+ray*((3.126-p.y)/max(.1,ray.y));
      c+=float3(.094,.124,.141)*exp2(-abs(q.x+6.78)*1.6-abs(q.z-3.04)*.76);
     }
     if(k==974){
      float metal=pow(1.-saturate(dot(n,v)),2.);
      if(p.x>-5.07&&p.x< -4.96&&p.z>2.86&&p.z<3.22)c+=float3(.13,.14,.15)*(.62+.38*n.y);
      float column=pow(saturate(dot(reflect(-v,n),normalize(float3(.73,.39,.59)))),16.);
      float polish=valuePN(st*float2(1.,144.));
      c+=float3(.053,.068,.085)*(metal+.34*column+.22*polish)+local*(.13+.26*metal);
     }
     if(k==975)c+=(.095+.083*pow(1.-saturate(dot(n,v)),2.))*local;
     if(k==982||k==4)c+=local*.08*pow(1.-saturate(dot(n,v)),2.);
     if(k==1000)c=a*(float3(.21,.239,.267)+.91*local);
     if(k==3||k==984){
      float reflectSky=smoothstep(-.32,.51,reflect(-v,n).y);
      c=a*float3(.234,.26,.303)+float3(.022,.039,.066)*reflectSky+.047*local;
      if(p.x< -3.8&&p.z<6.)c+=float3(.29,.026,.022)*redSpill;
     }
     if(k==1004)c=a*(float3(.22,.244,.271)+1.03*local)*(.97+.09*grit+.1*mottling);
     if(k==1003&&p.z<15.)c=a*(float3(.205,.225,.254)+local);
     if(k==973||k==1002||k==1005)c=lerp(float3(.88,.075,.054),a,.38)*(k==973?.73:.88);
     if(k==985||k==997||k==5)c*=.74+.43*mottling;
     if(k==996){
      float along=.54*valuePN(st*float2(4.8,2.56)+.06*_Time.y)+.46*valuePN(st*float2(16.,6.1)-.093*_Time.y);
      float span=1.-smoothstep(1.28,2.48,abs(p.z-44.)+.38*(along-.5));
      c+=float3(.059,.077,.103)*pow(saturate(1.-dot(n,v)),3.)*along*span;
     }
    }
    if(k==991){
     float key=.5+.5*dot(n,normalize(float3(-.5,-.6,-.82)));
     float uplight=.14+.86*key*key;
     float surface=valuePN(st*float2(1.12,.26))-.5;
     float mortar=wallPN(st*3.13,0.);
     float3 plaster=lerp(a,dot(a,float3(.27,.56,.17)),.22+.064*surface);
     float3 flood=float3(.283,.215,.168)*uplight;
     float rim=pow(1.-saturate(dot(n,v)),3.)*saturate(.36+.57*n.y);
     float visibility=i.tag.y>0.?i.tag.y:1.;
     c=(plaster*(float3(.097,.128,.164)+flood)+float3(.087,.11,.15)*rim)
        *(.67+.33*saturate(dot(n,v))+.117*surface+.048*mottling)*visibility*lerp(1.,mortar,.28);
    }
    if(k==992){
     // Lit roof planes and sparse work lights leave the mass in silhouette.
     c=a*(float3(.115,.141,.174)+float3(.158,.179,.198)*moon+.042*mottling);
     c+=float3(.042,.021,.008)*saturate(1.-abs(p.y-27.)/30.)*valuePN(st*.052);
    }
    float low=1.-smoothstep(-6.,48.,p.y);
    float haze=saturate(1.-exp2(-max(d-22.,0.)*(.00081+.00059*low)));
    float3 air=float3(.115,.153,.201)+float3(.088,.041,.013)*saturate(.43+p.x*.002)*low;
    c=lerp(c,air,haze);
    if(k==988||k==989||k==1001||k==19){
     float3 source=k==19?float3(.968,.657,.328):k==989||k==1001?float3(.808,.969,.954):float3(1.,.699,.319);
     c=lerp(a,source,.63)*lerp(1.06,.71,smoothstep(38.,433.,d));
     if(k==19)c*=.175;
     else if(k==1001)c*=.59;
     else if(k==989&&p.z<12.&&p.x<0.)c*=.72;
     else if(k==988&&abs(p.x)<3.4&&p.z<41.&&level>5.52&&level<5.9)c*=.81;
     else c*=d<50.?.18:.45;
    }
    if(k==990)c=float3(.98,.152,.064)*(.24+.35*smoothstep(.35,.78,sin(_Time.y*1.73+floor(p.x*.027)*.41)));
    return float4(c,1);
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
   struct shadowPN{V2F_SHADOW_CASTER;float2 tag:TEXCOORD2;};
   shadowPN vert(PNv v){fieldWind(v);shadowPN o;o.tag=v.kind;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(shadowPN i):SV_Target{clip(999.5-i.tag.x);SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}