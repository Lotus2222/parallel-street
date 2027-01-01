Shader "Lane/Spore" {
 Properties{
  _SporeLeaves("Herbarium",2D)="white"{}
  _SporeType("Shop signs",2D)="black"{}
  _SporeLayer("Apparition",Float)=0
 }
 SubShader {
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
   #include "UnityCG.cginc"
   sampler2D _SporeLeaves,_SporeType;
   float _BloomVeil,_SporesTime,_SporesMotion,_SporeLayer;
   float3 _SporeSun;
   float hash(float2 q){float3 v=frac(q.xyx*.1031);v+=dot(v,v.yzx+33.33);return frac((v.x+v.y)*v.z);}
   float noise2(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
    return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
   }
   float3 unfold(float4 fold){
     return fold.xyz*smoothstep(fold.w,fold.w+.54,_BloomVeil);
   }
   float3 bend(float3 p,int k){
     float t=_SporesTime,d=_BloomVeil*_SporesMotion;
     if(k==1135){
       p.x+=.48*sin(t*.64+p.y*.91+p.z);p.y+=.78*sin(t*.51+p.x*.73+p.z*.58);p.z+=.82*cos(p.x*.24+t*.29);
     }else if(k==1106||k==1103||k==1130){
       p.x+=.026*sin(p.z*2+p.y+t*1.25)+.041*d*sin(t*.64+p.z+p.y);
     }else if(k>=1150&&k<=1153&&p.z>55)p.y+=d*.17*sin(p.x*.54+t*1.38);
     if(p.z<46&&abs(p.x)>1.55){
       float drift=smoothstep(1.8,7.4,p.y+.072*p.z)*d;
       p.x+=drift*(.52*sin(1.21*p.y+t*.78+p.z*.233)+.18*cos(p.y*2+t*.61));
       p.z+=drift*.29*sin(.92*p.y+p.x*.36-.51*t);
     }
     return p;
   }
   void splitVeil(float3 p){
     if(_SporeLayer!=0){
       float r=_SporeLayer>0?_BloomVeil:1-_BloomVeil;
       if(r<=.0001)discard;
       if(r<.9999){
        float2 uv=p.xy+p.z*float2(.172,.35);
        float threshold=.52*noise2(.38*uv)+.28*noise2(uv*1.61)+.16*noise2(uv*4.53)+.04*noise2(uv*17);
        clip(r*1.16-.08-threshold);
       }
     }
   }
  ENDCG
  Pass {
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "AutoLight.cginc"
   struct Geo{float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 k:TEXCOORD0;float4 fold:TEXCOORD1;};
   struct View{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 tag:TEXCOORD2;float4 c:COLOR;SHADOW_COORDS(3)};
   View vert(Geo v){
     View o;v.vertex.xyz+=unfold(v.fold);o.p=bend(mul(unity_ObjectToWorld,v.vertex).xyz,(int)(v.k.x+.003));
     o.pos=UnityWorldToClipPos(o.p);o.n=UnityObjectToWorldNormal(v.normal);o.tag=v.k;o.c=v.color;
     TRANSFER_SHADOW(o);return o;
   }
   Texture2D _FellBark,_FellCrag,_FellCragN,_FellSlabs,_FellHeather;
   SamplerState sampler_FellCrag;
   #define GRAIN(map,uv) map.Sample(sampler_FellCrag,uv).rgb
   float3 spectrum(float phase){return .54+.46*cos(phase+float3(0,4.1888,2.0944));}
   float3 chartreuse(float f){
    return lerp(float3(.14,.056,.32),lerp(float3(.03,.71,.62),float3(.92,.96,.41),smoothstep(.37,.96,f)),smoothstep(.06,.42,f));
   }
   float4 frag(View i):SV_Target{
     int k=(int)(i.tag.x+.003);
     float3 p=i.p,al=i.c.rgb;
     float t=_SporesTime,trip=_BloomVeil;
     splitVeil(p);
     if(k==1106||k==1103){
        float4 f=tex2D(_SporeLeaves,float2(frac(i.tag.x)*4,i.tag.y));clip(f.a-.33);al*=f.rgb*1.44;
     }
     if(k==1180){
       float coverage=tex2Dbias(_SporeType,float4((i.tag.x-1180.)*4.,i.tag.y,0,-.7)).r;
       clip(coverage-.45);return float4(al*(.89+.118*coverage),1);
     }
     if(k==1135)return float4(lerp(al*1.25,spectrum(p.z+p.y+t*.65)*1.44,trip),1);
     float3 n=normalize(i.n),view=_WorldSpaceCameraPos-p;
     float dist=length(view);view/=max(.001,dist);
     if(dot(n,view)<0)n=-n;
     float2 uv=abs(n.y)>.66?p.xz:(abs(n.x)>abs(n.z)?p.zy:p.xy);
     float3 grit=GRAIN(_FellCrag,uv*.61);
     float grain=grit.r;
     float lichen=GRAIN(_FellCrag,uv*.13+.22).g;
     float3 normalTex=GRAIN(_FellCragN,uv*.41)-.5;
     float light=SHADOW_ATTENUATION(i);
     float glow=0,wet=.06,bump=.1;
     float mistpos=noise2((p.xz-p.y*_SporeSun.xz)*.26);
     float field=noise2(p.xz*.29+p.y*.11);
     float m=0;
     if(k==1100||k==1104){
       float3 bark=GRAIN(_FellBark,float2(p.x+p.z*.62,p.y)*float2(.54,.22));
       al*=.36+1.55*bark;
       al=lerp(al,al*float3(.74,1.46,.82),smoothstep(.5,.68,lichen+.17*n.y));
       bump=.64;wet=.09;
       float phase=uv.y*2.5+2.3*sin(uv.x*2)+sin(uv.y*1.7+uv.x*4)+field*3+t*.36;
       m=.38+.62*smoothstep(.85,1,cos(phase*4.0));
       al=lerp(al,lerp(al*.64,spectrum(phase*.57+.2)*float3(.82,.78,.84),m),.65*trip);
     }else if(k==1110||k==1101){
       float3 peat=GRAIN(_FellHeather,uv*.39);
       al*=.52+1.62*peat+.39*grain;
       al*=lerp(float3(.58,.56,.42),float3(1.16,1.23,.94),smoothstep(.22,.76,lichen+field*.21));
       bump=.75;
     }else if(k==1111||k==1113){
       float stone=GRAIN(_FellSlabs,uv*.38).g;
       al*=.56+.53*grain+.45*stone+.22*lichen;
       if(k==1111){
         float moss=smoothstep(.46,.73,grain*.42+lichen*.41+.19*field+.17*abs(p.x));
         al=lerp(al,al*float3(.47,.79,.48),moss);
         wet=.15; bump=.65;
         float2 st=p.xz;st.x-=.105*sin(st.y*.53);
         float2 f=float2(st.x*2.02,sin(st.y*1.54));
         float a=atan2(f.y,f.x),r=length(f);
         float b=sin(r*12-a*3+2*cos(4*a)+sin(t*.5));
         float petal=smoothstep(.54,.85,b)*smoothstep(2.67,.99,r);
         float cord=smoothstep(.9,.999,cos(22*r+3*sin(a*5)))*smoothstep(3,.5,r);
         al=lerp(al,lerp(float3(.35,.04,.31),spectrum(r*2+.4+t*.21),.74),trip*(.55*petal+.44*cord));
       }else{bump=.25;wet=.19;}
     }else if(k==1132||k==1133){
       float a=(i.tag.x-k)*25.13274,rad=i.tag.y;
       float2 w=float2(cos(a),sin(a))*rad;
       float ridge=cos(a*42+sin(rad*7+a*4));
       if(k==1132){
          float2 u=w*5;
          float dotSeed=hash(floor(u));
          float spots=length(frac(u)-.5+.125*cos(floor(u)*42));
          float fleck=(1-smoothstep(.72,1.07,spots/(.08+.28*dotSeed)))*smoothstep(.29,.4,dotSeed);
          float wave=rad*43+1.57*sin(a*7+rad*4)+.32*ridge+t*.6+grain*1.2;
          float text=noise2(w*38)+.37*noise2(w*91);
          float cells=.5+.5*cos(a*84+sin(rad*23+a*7)+text*1.74);
          float lower=smoothstep(.68,.999,rad);
          al*=(.82+.19*grain+.058*ridge*rad+.11*text+.12*cells*lower);
          al=lerp(al,al*float3(.66,.36,.74),.44*smoothstep(.47,.98,1-rad));
          al*=.84+.23*noise2(w*5.4)+.12*cells;
          al=lerp(al,float3(1,.917,.669),fleck*.94);
          float band=smoothstep(.48,.94,sin(wave));
          al=lerp(al,lerp(al*float3(.86,.51,.72)+spectrum(5.8*rad+sin(a*4)+p.z+t*.34)*.46,float3(.99,.78,.34)*(.79+.28*cells),band),trip*.84);
          al=lerp(al,float3(.97,.94,.84),trip*fleck*.76);
          al=lerp(al,float3(1,.85,.59),smoothstep(.983,.999,rad)*.74);
          glow=.11+.17*trip;wet=.24;
       }else{
          al*=.72+.21*ridge+.086*cos(85*a+rad*1.83);
          al=lerp(al,spectrum(rad*3+sin(a*4)+p.z)*(.9+.2*ridge),.77*trip);
          glow=.56;
       }
     }else if(k==1131){
       al*=.69+.24*grain+.18*sin(uv.x*59+4*cos(uv.y*3.2))*grain+.1*noise2(uv*float2(75,5));glow=.09;
     }else if(k==1160){
       float2 st=(uv+(.004*normalTex.xy))*float2(4.3,12.5);
       st.x+=.5*fmod(floor(st.y),2);
       float2 cell=frac(st);
       float2 edgeDist=min(cell,1-cell)*float2(2.65,1);
       float joint=min(edgeDist.x,edgeDist.y);
       float blur=min(.145,.52*length(fwidth(st)));
       float brick=smoothstep(.044-blur,.077+blur,joint);
       float old=noise2(uv*float2(.67,.41));
       float3 pigment=al*(.73+.33*hash(floor(st))+.27*grain+.17*old);
       al=lerp(float3(.65,.545,.425)*(.68+.4*grain),pigment,brick);
       al*=.8+.18*old+.22*noise2(uv*8.21);
       bump=.48;glow=.095;
     }else if(k==1161||k==1162||k==1163||k==1165){
       float fleck=noise2(uv*16.42)*.12;
       al*=.75+.23*grain+.155*field+fleck;
       if(k==1162)wet=.34;
       if(k==1163)al*=.9+.28*noise2(uv*float2(8,84));
       if(k==1165)glow=.18;
     }else if(k==144||k==1164){
       float3 ray=reflect(-view,n);
       float2 q=ray.zy*float2(2.7,1.52)/(.45+abs(ray.x));
       float leaf=noise2(q*6.24+.29*grain);
       float shadow=noise2(q*float2(3.54,.75))+.44*leaf;
       float sky=smoothstep(.34,1.1,ray.y+.64*shadow);
       float3 reflectance=lerp(float3(.043,.121,.141),float3(.63,.78,.72),sky);
       float gleam=pow(1-saturate(dot(n,view)),2);
       al=lerp(al,reflectance,.52+.37*gleam)+.034*grain;
       if(k==1164)al+=float3(.54,.22,.03)*(.26+.55*field);
       wet=.48;glow=.32;
     }else if(k==1170||k==1171){
       al=lerp(al,spectrum(1.6*p.y+sin(4*p.z)+.49*t),k==1171?.52:.095);
       wet=.53;glow=.29;al*=.88+.29*grain;
     }else if(k==1130||k>=1150){
       glow=k==1153?.80:k>=1150?.275:.18;wet=k==1151?.44:.04;
       if(k==1150||k==1152){
           float pattern=sin(uv.x*22+4*sin(uv.y*7))+sin(uv.y*23+3*sin(uv.x*7));
           al*=.75+.17*grain+.14*smoothstep(.2,1.5,pattern);
       }
       if(k==1130)al*=.88+.18*grain;
     }else if(k==1134){
       float2 st=p.xy-float2(0,3.16);
       float a=atan2(st.y,st.x),r=length(st);
       float q=sin(5.7*r+.58*sin(a*24+.3*t));
       float3 c=lerp(float3(.82,.138,.16),float3(1,.794,.28),.55+.43*q);
       c=lerp(c,float3(1,.97,.65),smoothstep(.86,1,cos(a*48+r*.19))*.57);
       return float4(c,1);
     }else if(k>=1120&&k<=1124){
       float seams=grain*.48+lichen*.35+.17*noise2(uv*3.5);
       if(k==1120){
          float oxide=smoothstep(.525,.63,seams+.079*max(0,-n.y)+.048*sin(uv.x*7.73+sin(uv.y*5.5)));
          float runoff=noise2(float2(p.x*8.3,p.y*.84))+.28*noise2(p.xy*17.72);
          float flakes=noise2(p.xy*11.4)+.35*noise2(p.xy*21.5);
          oxide=max(oxide,smoothstep(.86,1.04,runoff*.49+flakes*.51)*.88);
          al*=.76+.22*grain+.16*lichen+.094*flakes;
          al=lerp(al,float3(.52,.196,.072)*(.51+grain),oxide*.9);
          al=lerp(al,float3(.218,.286,.142),.84*smoothstep(5.94,7.03,-p.y+grain*.38));
          wet=.23;glow=.192;bump=.29;
       }else if(k==1122){wet=.71;al+=float3(.09,.32,.31)*saturate(n.y+.18+.35*noise2(p.xy*12.61));}
       else {wet=k==1123?.38:.16;al*=.65+.62*grain+.24*lichen;glow=.126;}
     }else if(k==1114){glow=1.1;}

     else if(k==1102||k==1103||k==1106){glow=.085;wet=.085;}
     n=normalize(n+normalTex.xyz*bump);
     float nd=dot(n,_SporeSun);
     float key=saturate(.23+.77*nd);
     float3 diffuse=float3(.411,.571,.596)*(.84+.23*n.y)+
        float3(.844,.713,.432)*key*(.14+.86*light)*(.52+.74*mistpos);
     if(k==1103||k==1106||k==1102)diffuse+=float3(.53,.41,.14)*saturate(-nd)*light;
     if(k>=1120&&k<=1123)diffuse+=float3(.18,.124,.064)*saturate(n.y+.5);
     float3 c=al*lerp(diffuse,float3(1.26,1.13,1.035),glow);
     float fres=pow(1-saturate(dot(n,view)),3.2);
     c+=(fres*.33+pow(saturate(dot(normalize(_SporeSun+view),n)),32)*light)*wet*float3(1,.96,.78);
     float angle=3.2*sin(.28*p.x+.56*p.y+.27*p.z+.32*t)+1.94*cos(p.z*.48-p.y*.3-t*.23);
     if(k>=1100&&k<1120||k>=1160&&k<=1165||k==144){
        float lum=dot(c,float3(.29,.57,.14));
        float3 colour=chartreuse(lum*1.48);
        float3 other=spectrum(angle+.23*t+lum*2.6);
        float3 carnival=lerp(colour,(.067+lum*1.37)*other,.56);
        carnival+=float3(.092,.011,.125)+.41*c;
        c=lerp(c,carnival,trip*.73);
     }
     float shaft=pow(saturate(dot(-view,_SporeSun)),2);
     float3 air=lerp(float3(.526,.765,.693),float3(.993,.889,.654),.22*shaft+.24*mistpos);
     air=lerp(air,.36+.68*spectrum(angle*.52+1.6),trip*.74);
     float haze=1-exp2(-max(0.,dist-5.4)*(.023+.012*mistpos));
     if(_SporeLayer!=0||k==1130)haze*=.44;
     c=lerp(c,air,haze);
     // Dappled sunlight along the cut in the canopy.
     float fogRay=0;
     [unroll]for(int f=0;f<5;f++){
         float3 sampleRay=p+view*dist*(.09+.173*f);
         float2 sunRay=sampleRay.xz-sampleRay.y*_SporeSun.xz/_SporeSun.y;
         float streak=noise2(sunRay*float2(.48,.17))+.26*noise2(sunRay*float2(1.65,.45));
         fogRay+=smoothstep(.68,1.08,streak)*.2;
     }
     float edge=smoothstep(2.6,16.,dist)*fogRay;
     float tilt=.5+.5*sin(2.2*(p.x-.63*p.y)+.28*p.z);
     c+=float3(.219,.205,.114)*edge*(1-.5*trip);
     if(k==1110||k==1111)c*=.82+.23*field+.25*light;
     if(k==1130||k==1102)c*=.78+.29*field+.14*mistpos;
     if(k==1120)c*=.90+.126*mistpos+.06*tilt;
     c*=1.-.085*trip;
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
   struct Cast{V2F_SHADOW_CASTER;float2 tag:TEXCOORD2;float3 p:TEXCOORD3;};
   struct ShadeIn {float4 vertex:POSITION;float3 normal:NORMAL;float4 texcoord:TEXCOORD0;float4 fold:TEXCOORD1;};
   Cast vert(ShadeIn v){Cast o;v.vertex.xyz+=unfold(v.fold);o.tag=v.texcoord.xy;o.p=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(Cast i):SV_Target{
     splitVeil(i.p);int k=(int)(i.tag.x+.003);
     if(k==1180)discard;
     if(k==1106||k==1103)clip(tex2D(_SporeLeaves,float2(frac(i.tag.x)*4,i.tag.y)).a-.33);
     SHADOW_CASTER_FRAGMENT(i)
   }
   ENDCG
  }
 }
}
