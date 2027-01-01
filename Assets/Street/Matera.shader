Shader "Lane/Matera" {
 SubShader {
  Tags { "RenderType"="Opaque" }
  Cull Off
  Pass {
   Tags { "LightMode"="ForwardBase" }
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "UnityCG.cginc"
   #include "AutoLight.cginc"
   #include "GridLight.cginc"
   #define LANE_LIGHTING_ONLY
   #include "Finish.cginc"
   struct InMT {float4 vertex:POSITION; float3 normal:NORMAL;float4 color:COLOR;float2 uv:TEXCOORD0;};
   struct MT {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float k:TEXCOORD2;SHADOW_COORDS(3)};
   MT vert(InMT v){
      MT o;o.pos=UnityObjectToClipPos(v.vertex);
      o.p=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);
      o.c=v.color;o.k=v.uv.x;TRANSFER_SHADOW(o);return o;
   }
   Texture2D _FellCrag,_FellCragN,_FellMasonry,_FellSlabs,_FellSlabsN,_HFTimber;
   SamplerState sampler_FellCrag;
   #define STONE(t,q) t.Sample(sampler_FellCrag,q)
   float4 _MateraLight[32];
   sampler3D _SassiCity;
   sampler2D _SassiDepth;
   float4 _SassiTexel;
   int _MateraCount;
   float mtRandom(float2 s){
      float3 a=frac(s.xyx*float3(.1137,.1943,.1379));a+=dot(a,a.zxy+32.83);
      return frac((a.x+a.z)*a.y);
   }
   #include "MateraStone.cginc"
   // Compare before filtering. Never bleed across the boundary to another
   // fixture, even at grazing angles on the edges of a cube face.
   float directLight(float3 ray,int lamp,float ndl){
      float3 a=abs(ray);
      float z=max(a.x,max(a.y,a.z));
      if(z<.26||_SassiTexel.z<1.)return 1.;
      float2 st;
      float f;
      if(z==a.x){st=ray.zy;f=ray.x<0.?1.:0.;}
      else if(z==a.y){st=ray.xz;f=ray.y<0.?3.:2.;}
      else{st=ray.xy;f=ray.z<0.?5.:4.;}
      float size=_SassiTexel.z;
      float2 uv=clamp((st/z*.5+.5)*size-.5,0.,size-1.001);
      float2 pixel=(floor(uv)+.5+float2(f,lamp)*size)*_SassiTexel.xy;
      float2 step=_SassiTexel.xy;
      float4 depths=8.*float4(tex2Dlod(_SassiDepth,float4(pixel,0,0)).r,
          tex2Dlod(_SassiDepth,float4(pixel+float2(step.x,0),0,0)).r,
          tex2Dlod(_SassiDepth,float4(pixel+float2(0,step.y),0,0)).r,
          tex2Dlod(_SassiDepth,float4(pixel+step,0,0)).r);
      float bias=.009+z*(.004+.022*(1.-saturate(ndl)));
      float4 hit=smoothstep(z-bias*2.4,z-bias,depths);
      float2 w=frac(uv);
      float2 rows=lerp(hit.xz,hit.yw,w.x);
      return lerp(rows.x,rows.y,w.y);
   }
   float3 lamplight(float3 p,float3 n,float3 view,float gloss){
      float3 lum=0.;
      [loop] for(int j=0;j<_MateraCount;j++){
         float4 src=_MateraLight[j];
         float3 l=src.xyz-p;
         float d2=dot(l,l);
         [branch] if(d2<53.){
             float3 dir=l*rsqrt(.018+d2);
             float beam=lerp(1.,.35,smoothstep(.13,1.85,-l.y));
             float strength=src.w*LinePower(src.x,src.z)*beam;
             float ndl=dot(dir,n);
             float vis=directLight(-l,j,ndl);
             float wrap=saturate(.15+.85*ndl);
             float Spec=pow(saturate(dot(n,normalize(view+dir))),24.)*gloss;
             float pool=strength*(1.-smoothstep(17.,53.,d2))*(.16+(.78*wrap+Spec)*lerp(.26,1.,vis))/(1.+.213*d2);
             // Let the pools overlap on paving while shielding the ironwork
             // immediately around the wick. Falloff is gentler on the stones.
             pool*=lerp(.313,.926,smoothstep(.02,1.4,sqrt(d2)));
             lum+=pool*lerp(float3(1.54,.815,.30),float3(1.43,.961,.436),saturate(.64-.121*d2));
         }
      }
      return lum;
   }
   float4 frag(MT i):SV_Target {
      float3 p=i.p, n=normalize(i.n), V=_WorldSpaceCameraPos-p;
      float dist=max(.01,length(V));V/=dist;if(dot(n,V)<0)n=-n;
      int k=(int)(i.k+.1);float3 hue=i.c.rgb;
      float height=p.y+p.z*.072;
      float2 q=abs(n.y)>.68?p.xz:(abs(n.x)>abs(n.z)?p.zy:p.xy);
      bool road=(k==0||k==1)&&abs(height)<.099;
      float3 color;
      if(k==915){
          // Each of the six lantern panes has a separate normal. The colour
          // interpolated from the bottom rim to the cap encodes glass height.
          float t=saturate((hue.g*255.-173.)/65.);
          float facing=saturate(dot(n,V));
          float wick=exp(-13.*(t-.53)*(t-.53));
          float glass=STONE(_FellCrag,q*float2(3.12,1.37)).r-.38;
          float3 c=lerp(float3(.77,.417,.164),float3(.973,.774,.392),wick*.63+facing*.37);
          c*=.852+.147*facing+.129*glass;
          return float4(c*Fixture(p),1.);
      }
      if(k==910||k==909||k==145){
          float3 c=hue;
          if(k==910)c=lerp(float3(.935,.656,.317),hue*float3(.961,.949,.917),.62);
          else if(p.z>53.)c*=.584+.312*mtRandom(floor(p.xz*.591));
          else{
              float pane=STONE(_FellCrag,q*float2(1.52,.43)).r-.38;
              float tilt=saturate(dot(n,V));
              // Folds behind the glass move a little in relation to the sash.
              float across=q.x-(abs(n.x)>.5?V.z:V.x)*.112;
              float fold=across*48.+sin(across*9.+p.y*.71)+.33*pane;
              float linen=.044*sin(fold)+.019*cos(2.*fold)+.029*sin(across*21.+p.y);
              c*=.818+.085*tilt+.31*pane+linen*(1.-smoothstep(6.,21.,dist));
              c+=float3(-.041,.006,.104)*pow(1.-tilt,2.);
          }
          return float4(c*Fixture(p),1.);
      }
      float rough=STONE(_FellCrag,q*.534).r-.424;
      float fine=STONE(_FellCrag,q*2.93).r-.418;
      float age=STONE(_FellMasonry,q*.302).r-.45;
      float grain=.72*rough+.49*fine+.29*age;
      bool distant=p.z>=52.32||abs(p.x)>14.;
      float3 bounce=0;
      if(distant){
          float3 uv=(p+float3(96,30,-12))/float3(192.,51.2,153.6);
          float3 outwards=n/float3(192.,51.2,153.6);
          float3 local=tex3Dlod(_SassiCity,float4(uv,0)).rgb;
          float3 exposed=tex3Dlod(_SassiCity,float4(uv+outwards*.61,0)).rgb;
          bounce=exposed*.59+max(0.,exposed-local*.72)*.76;
          bounce*=float3(.974,.884,.798)/(1.+.166*max(bounce.r-.36,0.));
      }
      if(k==913||k==914){
          float2 dull=0;
          SassiSurface(p,q,914,false,dist,0,hue,dull);
          color=hue*(k==913?.787:.547);
          color+=bounce*(.23+saturate(hue)*.21);
      }
      else{
          float spec=.041;
          bool mineral=k==900||k==901||k==902||k==903;
          float2 bump=0;
          if(road||mineral){
              float2 eye=abs(n.y)>.68?V.xz:(abs(n.x)>abs(n.z)?V.zy:V.xy);
              SassiSurface(p,q,k,road,dist,eye/max(.36,dot(V,n)),hue,bump);
              spec=(road||k==903?.306:.069)*saturate(1.+1.06*grain);
          }else if(k==904||k==906){
              float wood=STONE(_HFTimber,q*float2(1.27,.31)).r-.35;
              hue*=1.+(k==904?1.08:.21)*wood+.44*grain;
              if(k==904&&dist<22.){
                  float2 st=q*float2(3.19,.443)+wood*.08;
                  float fibres=STONE(_HFTimber,st).r-.35;
                  float worn=smoothstep(.061,.152,-fibres-.48*fine-.31*rough);
                  float near=1.-smoothstep(6.,22.,dist);
                  hue=lerp(hue,hue*(1.+fibres*.83)+worn*float3(.105,.062,.026),near);
                  spec=.113;
              }
              if(k==906){
                  float2 rows=q*float2(6.13,3.76);
                  hue*=1.+.69*age+.38*grain+.132*cos(rows.x*6.28)*saturate(1.-fwidth(rows.x));
              }
          }else if(k==905||k==911||k==4){
              float patina=STONE(_FellCrag,q*2.61).r-.38;
              spec=1.58+1.63*patina;
              hue*=1.+.63*grain+.43*patina;
              if(k==911)hue=lerp(hue,float3(.34,.357,.243),.56*smoothstep(.074,.17,-patina-.38*grain));
          }
          else if(k==908){hue*=1.+.23*grain;}
          else if(k==912){
              hue=lerp(hue,float3(.38,.53,.61),.47+.24*sin(q.y*120.-_Time.y*10.));spec=2.1;
          }else if(k==3||k==144){
              hue=lerp(hue,streetReflection(p,reflect(-V,n),1.4),.227);
              spec=.18;
          }
          if(mineral||road){
              float3 delta=abs(n.y)>.68?float3(bump.x,0,bump.y):(abs(n.x)>abs(n.z)?float3(0,bump.y,bump.x):float3(bump,0));
              n=normalize(n+delta*(road?.47:.577));
          }
          float facing=dot(n,_WorldSpaceLightPos0.xyz);
          float sky=.81+.19*n.y;
          float shadow=SHADOW_ATTENUATION(i);
          float3 ambient=float3(.161,.222,.439)*sky+float3(.245,.265,.326)*saturate(facing)*shadow;
          if(distant){
             float variation=STONE(_FellCrag,p.xz*.049+p.y*.032).r;
             ambient*=float3(.74,.83,.98)*(.534+.877*variation)*(.65+.35*smoothstep(-16.,3.,p.y));
          }
          float occlusion=1.-_HasBakes*obstruction(p,n)*.81;
          if(k==908)ambient+=.112;
          if(k==907)ambient*=1.15;
          float3 light=0;
          if(p.z<57.&&p.z> -21.&&abs(p.x)<14.)light=lamplight(p,n,V,spec);
          color=(hue*(ambient+light+bounce*1.13)+float3(.008,.009,.026))*occlusion;
          if(k==905||k==4||k==911||k==912)color+=.108*light+.057*pow(1.-saturate(dot(n,V)),3.);
          // Preserve detail in honey-coloured limestone near a hot spot.
          float peak=max(color.r,max(color.g,color.b));
          float hot=max(peak-.616,0.);
          color*=1.-hot*(1.-rcp(1.+2.9*hot))/max(.001,peak);
          if(road){
              float2 b=p.xz-float2(2.453,4.57);
              float2 tyre=float2(b.x,abs(b.y)-.565);
              color*=1.-.54*exp(-dot(tyre*float2(24,7),tyre*float2(24,7)))-.27*exp(-dot(b*float2(2.86,1.29),b*float2(2.86,1.29)));
          }
      }
      color-=.63*max(color-.91,0.);
      float mist=1.-exp(-.00132*max(0.,dist-11.));
      float3 fog=lerp(float3(.106,.164,.392),float3(.187,.292,.586),smoothstep(70.,195.,dist));
      return float4(lerp(color,fog,mist),1.);
   }
   ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
