Shader "Lane/Arles" {
 SubShader {
  Tags {"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
    #include "UnityCG.cginc"
    #include "GridLight.cginc"
    #include "ArlesLight.cginc"
    struct Pigment {float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 kind:TEXCOORD0;};
    // Pool radii are smaller than half the distance between neighbours.
    // Resolve the same fixed source for each lantern head and the paving below.
    float2 lantern(float2 p){
        if(p.y < -23.)return float2(sign(p.x)*3.461,-29.807);
        if(p.y < -11.)return float2(sign(p.x)*3.642,-16.333);
        if(p.y < 7.)return float2(3.53,-6.1);
        if(p.y < 25.6)return float2(-3.47,20.53);
        if(p.y < 39.5)return float2(3.43,30.65);
        return float2(3.65,48.4);
    }
    float swing(inout Pigment v){
        if(v.kind.y<=0. || v.kind.x<900.)return 0.;
        float3 wind=lanternDrift(lantern(mul(unity_ObjectToWorld,v.vertex).xz));
        v.vertex.xz+=wind.xy*float2(.035,.022)*v.kind.y;
        return wind.z;
    }
  ENDCG
  Pass {
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.0
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "AutoLight.cginc"
   struct PV {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float k:TEXCOORD2;SHADOW_COORDS(3) float flame:TEXCOORD4;};
   PV vert(Pigment v){
      PV o;o.flame=swing(v);o.p=mul(unity_ObjectToWorld,v.vertex).xyz;o.pos=UnityObjectToClipPos(v.vertex);
      o.c=v.color;o.k=v.kind.x;o.n=UnityObjectToWorldNormal(v.normal);TRANSFER_SHADOW(o);return o;
   }
   sampler2D _ArlesGround, _ArlesStone;
   float fall(float3 p,float3 light,float r){
      float3 d=p-light;
      float f=saturate(1.-dot(d,d)/(r*r));
      return f*f*LinePower(light.x,light.z);
   }
   float lamp(float3 p,float x,float z){
      return fall(p,float3(x,3.54-.072*z,z),5.64);
   }
   // Brush the light over the street. The masonry, seams and underpainting
   // are evaluated before this pass, never sampled through a warped UV.
   float3 lamplight(float3 under,float3 stone,float2 p,float grain,float ridge,float hue){
      float2 source=lantern(p);
      float2 d=p-source;
      float3 sway=lanternDrift(source);
      d.x+=.102*sign(source.x);
      d-=sway.xy*float2(.073,.053);
      float r=length(d);
      if(r>=3.32)return under;
      float seed=dot(source,float2(.87,1.1));
      float2 orbit=d*float2(.311,.329);
      float3 ink=lightOrbit(orbit,seed,.219+.034*sin(seed));
      float band=ink.x;
      float radius=3.17+.057*sway.z;
      float edge=1.-smoothstep(1.07,radius,r+.089*grain+.084*hue);
      float weight=saturate(.42+.65*band+.14*ridge+.047*sway.z)*edge;
      float3 carmine=lerp(float3(.415,.117,.325),float3(.86,.245,.39),ink.y);
      float3 pink=lerp(carmine,float3(1.02,.575,.686),band);
      float3 warm=lerp(float3(.99,.367,.21),float3(1.,.882,.534),band);
      float3 oil=lerp(pink,warm,(1.-smoothstep(.16,1.39,r))*.89);
      oil=oil*(.65+.39*stone+.25*grain+.33*ink.z)+stone*float3(.29,.25,.33);
      return lerp(under,oil,.87*weight*LinePower(source.x,source.y));
   }
   // Long ochre strokes travel across the terrace and break up into eddies
   // beneath its three pendants. Use the same 4.8 m spacing as the woodwork.
   float3 terraceLight(float3 c,float3 p,float h,float heat,int k,float3 n){
      float z=p.z-3.7;
      float t=_Time.y;
      float2 uv=float2(z,abs(n.y)>.54||k==908?p.x:h);
      float2 travel=float2(.071*t,.13*sin(z*1.26+.62*t));
      float2 canvas=(uv+travel)*float2(.178,.38);
      float4 dash=tex2Dgrad(_ArlesGround,canvas,ddx(canvas),ddy(canvas));
      float2 local=float2(p.x+5.169,z-4.8*clamp(round(z/4.8),-1.,1.));
      float3 halo=lightOrbit(local/2.39,z-local.y,.173);
      float focus=1.-smoothstep(.55,2.34,length(local));
      float paint=lerp(.71*dash.x+.38*dash.y+.46*(dash.z-.49),halo.x,
                       focus*(abs(n.y)>.52||k==908?.96:.22));
      float3 gold=lerp(float3(.939,.335,.118),float3(1.,.956,.395),saturate(paint));
      float effect=k==908?.57:k==900?.32:k==905&&n.y>.8?.43:.22;
      return lerp(c,gold*(.45+.68*c),saturate(heat)*effect);
   }
   float tableShade(float2 p,float x,float z){
      float2 q=p-float2(x,z);
      return saturate(1.-dot(q,q)*1.6);
   }
   // Distance from the eye-to-lantern line. The far bank is curved.
   float trail(float2 p,float x,float width,float drift){
      float z=111.62-min(27.,.0047*(x-5.)*(x-5.));
      float2 v=float2(x,z)-_WorldSpaceCameraPos.xz;
      float2 s=p-_WorldSpaceCameraPos.xz;
      float t=dot(s,v)/max(1.,dot(v,v));
      float d=abs(s.x*v.y-s.y*v.x)*rsqrt(dot(v,v));
      float edge=width*(.18+.52*saturate(t)+.41*drift);
      return (1.-smoothstep(.1*edge,edge,d))*smoothstep(.04,.39,t)*(1.-smoothstep(.91,1.,t));
   }
   float wake(float2 p,float2 origin,float angle,float halfLength){
      float2 d=p-origin;
      d=float2(dot(d,float2(cos(angle),sin(angle))),dot(d,float2(-sin(angle),cos(angle))));
      return 1.-smoothstep(.36,1.25,length(d/float2(halfLength+.5,1.37)));
   }
   float3 rhone(float3 p,float3 view){
      float2 q=p.xz;
      float t=_Time.y;
      float u=.13*sin(q.x*1.36+q.y*1.25+.68*t)+.084*sin(.89*q.x+4.61*q.y-.63*t);
      float2 s=float2(q.x+.058*sin(q.x+q.y+.45*t),q.y+u);
      // Compress brush spacing in the foreground to keep strokes visible at grazing angles.

      float2 uv=float2(s.x*.118,log(s.y-49.)*.74);
      float4 stroke=tex2D(_ArlesGround,uv);
      float4 slash=tex2D(_ArlesGround,uv*float2(.49,1.68)+float2(.43,.07));
      float2 f=s+float2((stroke.r-.5)*.84+u*.63,.13*slash.r);
      // Gold skips along each wake as streaks of warm paint separate and join.
      float2 tideUV=uv*float2(.62,.84)+float2(.021*t,-.052*t);
      float4 tide=tex2D(_ArlesGround,tideUV);
      float w=slash.g+u+.42*(tide.g-.5);
      float flame=max(max(trail(f,-74,1.5,w),trail(f,-53,1.1,w)),max(trail(f,-39,1.7,w),trail(f,-32,1.1,w)));
      flame=max(flame,max(max(trail(f,-23,1.47,w),trail(f,-13,1.4,w)),max(trail(f,-9,.81,w),trail(f,-3,1.29,w))));
      flame=max(flame,max(max(trail(f,8,1.54,w),trail(f,13,1.13,w)),max(trail(f,19,1.5,w),trail(f,33,1.3,w))));
      flame=max(flame,max(max(trail(f,39,1.66,w),trail(f,45,1.28,w)),max(trail(f,66,.91,w),trail(f,82,1.27,w))));
      float depth=smoothstep(.04,.64,abs(view.y));
      float3 blue=lerp(float3(.039,.065,.099),float3(.078,.16,.398),
           saturate(.26+.36*sin(q.x*.527+.18*q.y)+.27*sin(q.x*.27-.13*q.y)+stroke.r*.5));
      float3 c=lerp(blue,float3(.07,.166,.18),depth*.53);
      float ridge=stroke.b-.49+.6*(slash.b-.49);
      float pigment=.7*stroke.r+.35*slash.g+.09*sin(q.y*7.1+t*.66)+.38*ridge;
      c*=.53+.55*stroke.r+.47*slash.r;
      float glint=smoothstep(.39,.74,pigment+.51*(tide.r-.5)+.37*(tide.b-.49));
      float3 gold=lerp(float3(.67,.274,.158),float3(1.,.965,.55),saturate(.08+.55*slash.r+.65*tide.g+ridge));
      c=lerp(c,gold,saturate((.108+1.29*glint)*flame));
      float shade=max(wake(s,float2(-3.1,61.5),-.21,3.),wake(s,float2(3.5,62.6),.43,3.2));
      shade=max(shade,wake(s,float2(8.52,57.2),.153,2.31));
      c=lerp(c,float3(.03,.05,.06),shade*.88);
      return saturate(c*(1.+ridge*.87)+max(0.,ridge-.133)*(.37+.57*flame));
   }
   float4 frag(PV i):SV_Target{
      float3 p=i.p;
      int k=(int)(i.k+.1);
      float3 v=_WorldSpaceCameraPos-p;float range=length(v);v/=max(.0001,range);
      if(k==915)return float4(rhone(p,v),1);
      float3 N=normalize(i.n);
      if(dot(N,v)<0)N=-N;
      float h=p.y+.072*p.z;
      bool road=(k==0||k==1)&&abs(h)<.155;
      bool paving=road||k==903;
      bool plants=k==910||k==911;
      bool lit=k==907||k==916||(k==3&&i.c.r>.54);
      float2 q=abs(N.y)>.63?p.xz:abs(N.z)>abs(N.x)?p.xy:p.zy;
      if(road)q=p.xz;
      // The plaster brush runs along the architecture. Load the long strokes
      // across the canopy, and turn them vertically on shutters and pilasters.
      float2 b=q;
      if(k==900||k==905||k==914||plants||k==919)b=q.yx;
      if(k==908)b=abs(N.y)<.54?float2(p.z,p.y+.055*p.z):float2(p.x+.15*p.z,p.z-.25*p.x);
      b.y+=.086*sin(b.x*1.45+.5*b.y)+.035*sin(b.y*4.-b.x*3.17)+.012*sin(b.x*6.+4.*b.y);
      if(plants)b.y+=.42*b.x;
      float scale=plants?.64:k==912||k==905||k==906?.44:k==919?.057:.216;
      float4 stroke=tex2D(_ArlesGround,b*float2(.81,1.)*scale+float2(.47,.61));
      float4 dry=tex2D(_ArlesGround,(b*float2(1.92,2.06)+float2(.27*b.y,.25*b.x))*scale);
      float4 wash=tex2D(_ArlesGround,b.yx*.071+float2(.16,.84));
      float thick=(stroke.b-.49)+.53*(dry.b-.49);
      float load=(stroke.r-.45)+.47*(dry.r-.45)+.7*(wash.r-.45);
      float colour=(stroke.g-.45)+.67*(wash.g-.45);
      float3 pigment=i.c.rgb;
      float az=saturate(dot(N,normalize(float3(.46,.79,-.48))));
      float direct=SHADOW_ATTENUATION(i);
      float3 cold=pigment*float3(.27,.429,.57)+float3(.008,.037,.069);
      if(k==900||k==901){
          float side=.45+.32*sin(p.z*.23)+.17*N.z+.19*wash.g;
          cold=lerp(float3(.046,.102,.146),float3(.104,.263,.375),side)+pigment*float3(.037,.045,.057);
          if(k==901)cold*=.67;
      }
      cold*=.67+.4*az*direct+.1*N.y;
      if(k==910)cold*=float3(.36,.79,.61);
      if(k==911)cold=pigment*float3(.87,.76,.61);
      if(k==3)cold=pigment*float3(.38,.54,.58);
      float3 d=float3(p.x+5.76,(h-1.84)*1.43,max(abs(p.z-3.7)-5.8,0.)*1.44);
      float pool=exp2(-.057*d.x*d.x-.081*d.y*d.y-.174*d.z*d.z)*LinePower(-5.76,clamp(p.z,-1.1,8.5));
      float pools=lamp(p,3.53,-6.1)+lamp(p,-3.47,20.53)+lamp(p,3.43,30.65)+lamp(p,3.65,48.4);
      pools+=fall(p,float3(3.52,2.58,4.57),3.8)*.921;
      pools+=lamp(p,3.65,-16.3)+lamp(p,-3.65,-16.3);
      float heat=saturate(1.91*pool+.821*pools);
      heat*=.925+.067*cos((p.z-3.7)*1.309)*pool+.047*az;
      if(k==908)heat=max(heat,.99*Fixture(p));
      if(p.z< -14.)heat+=.072;
      float warmth=saturate(heat+.08*load*heat);
      float3 hot=pigment*float3(1.03,.994,.69)+float3(.064,.044,.017);
      if(k==904||k==905||k==914||k==906||plants||k==912||k==909||k<5&&!paving)hot=pigment*float3(1.09,.986,.76);
      if(k==912)hot=pigment*float3(1.,1.07,.933);
      if(k==908)hot=lerp(float3(.956,.56,.126),float3(1.,.924,.392),saturate(.62+.21*cos(p.z*.88)+.27*colour+.17*sin(p.x*3.21)));
      if(k==905||k==912||k==906)hot*=.688+.16*N.y+.29*az;
      float3 c=lerp(cold,hot,warmth);
      if(paving){
          float2 floorUV=q+float2(.14*sin(q.y*1.23)+.044*sin(q.x*3.),.105*sin(q.x*2.25+.18*q.y)+.09*sin(q.y*1.26+q.x));
          float4 stone=tex2D(_ArlesStone,floorUV*float2(.217,.23));
          float3 slate=stone.rgb*float3(.71,.81,.927)+float3(.017,.036,.082);
          float3 rose=stone.rgb*float3(1.28,1.14,.759)+float3(.163,.049,.013);
          float3 violet=stone.rgb*float3(1.13,.831,1.07)+float3(.089,.022,.046);
          float glow=saturate(.89*warmth+pool*.48+pools*.32);
          c=lerp(lerp(slate,violet,smoothstep(.02,.47,glow)),rose,smoothstep(.37,.92,glow));
          c=lerp(c,lerp(float3(.118,.252,.31),float3(.73,.44,.188),wash.g),.16+.176*abs(colour));
          c*=.78+.24*direct+.146*load;
          if(N.y>.6)c=lamplight(c,stone.rgb,p.xz,load,thick,colour);
          if(!road)c=lerp(c,c*pigment*1.29,.33);
          if(p.z< -14.){
              float dusk=smoothstep(18.,91.,-p.z);
              float3 verge=lerp(float3(.36,.398,.54),float3(.06,.081,.132),dusk);
              c=lerp(c,verge*(.72+.39*stone+.29*thick),.78*dusk);
          }
      }
      if(k==905&&N.y>.9&&p.x< -2.91&&p.x> -7.94&&abs(p.z-3.7)<7.2&&h<.55){
          float2 shadow=p.xz+float2(.012*colour,.021*load);
          float shade=tableShade(shadow,-4.39,9.72)+tableShade(shadow,-3.94,7.26)+tableShade(shadow,-6.4,7.94)
              +tableShade(shadow,-4.69,5.06)+tableShade(shadow,-4.088,2.509)+tableShade(shadow,-4.54,-.15)
              +tableShade(shadow,-4.14,-2.34)+tableShade(shadow,-6.59,-1.45);
          c=lerp(c,c*float3(.59,.5,.72),saturate(shade)*.82);
      }
      if(p.x< -1.25&&p.x> -8.28&&abs(p.z-3.7)<7.6&&h<5.44
          &&(paving||k==900||k==905||k==908||k==902||k==912)){
          float influence=smoothstep(.015,.42,pool);
          if(paving)influence*=smoothstep(1.25,3.35,-p.x);
          c=terraceLight(c,p,h,influence,k,N);
      }
      if(k==919)c=pigment*float3(.86,.92,1.03);
      if(k==917)c=pigment*.88;
      if(k>=190&&k<=194)c=pigment*float3(.84,1.02,.94)+float3(.019,.033,.057);
      if(k==913)c=pigment*.77;
      if(k==913&&N.y>.9&&abs(p.z-3.7)<7.2&&p.x< -2.91&&p.x> -7.94&&h<.61)
          c=lerp(float3(.325,.123,.096),float3(.678,.308,.112),stroke.g*.73);
      if(k==918)c=pigment;
      if(lit){
          // Long vertical strokes flow up the glass. The sash, sign lettering
          // and unlit blue panes retain their silhouettes.
          float2 glass=abs(N.z)>abs(N.x)?p.xy:p.zy;
          float2 uv=glass.yx*float2(.45,.76);
          float t=_Time.y;
          uv+=float2(-.094*t+.057*sin(7.*glass.y+2.*glass.x+t*.49),
                    .081*cos(glass.x*4.+glass.y*1.56-t*.62));
          float4 sparks=tex2Dgrad(_ArlesGround,uv,ddx(uv),ddy(uv));
          float dye=saturate(.86*sparks.r+.36*sparks.g+.46*(sparks.b-.5));
          float3 gold=lerp(float3(1.,.41,.115),float3(1.,.985,.659),dye);
          float amount=smoothstep(.42,.9,pigment.r);
          float3 tinted=lerp(pigment,gold,k==907?.59:.69);
          float3 glassLight=lerp(pigment,tinted*(.86+.29*dye),amount);
          c=.17*pigment+.78*glassLight*Fixture(p);
      }
      if(k==907)c+=(float3(.075,.061,.025)+float3(.03,.073,.095)*i.flame)*Fixture(p);
      if(k!=919&&!lit&&k!=918&&!paving){
          c*=.67+.33*smoothstep(-.072,.46,h);
          if(k!=900)c*=.57+.43*smoothstep(.024,.36,dot(v,N));
      }
      // Raised ridges catch a pale glint. Leave a little of the complementary
      // underpainting exposed even where the warmest gaslight reaches the wall.
      float strength=paving?.51:k==919?.61:k==913||k==918||k<900?.15:lit?.47:1.;
      float3 fleck=lerp(float3(.022,.069,.128),float3(.116,.082,-.063),warmth);
      float3 s=c*(.28*load+.85*thick)+fleck*colour;
      s+=float3(.53,.54,.46)*max(0.,thick-.125)*(.59+stroke.a);
      c+=strength*s;
      float haze=1.-exp(-.00161*max(0.,range-20.));
      if(p.z< -20.)haze*=.37;
      c=lerp(c,float3(.091,.158,.328),haze*(lit?.33:k==919?.29:1.));
      return float4(saturate(c),1);
   }
   ENDCG
  }
  Pass {
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.0
   #pragma multi_compile_shadowcaster
   struct Cast{V2F_SHADOW_CASTER;};
   Cast vert(Pigment v){Cast o;swing(v);TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(Cast i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
