Shader "Lane/Shambhala"{
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  #include "RidgeWind.cginc"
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
   v2f vert(RidgeVertex v){
     mountainWind(v);v2f o;o.pos=UnityObjectToClipPos(v.vertex);
     o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.normal=UnityObjectToWorldNormal(v.normal);
     o.col=v.color;o.tag=v.kind;TRANSFER_SHADOW(o);return o;
   }
   Texture2D _FellBark,_FellBarkN,_FellCrag,_FellCragN,_HFTimber,_FellHeather,_FellSlabsN,_FellMasonry,_FellSlabsARM;
   SamplerState sampler_FellBark;
   #define MAP(tex,uv) tex.Sample(sampler_FellBark,uv).rgb
   float _BelowStreet;
   float3 _RidgeSun;
   #include "RidgePigment.cginc"
   float3 painting(float3 p,float3 N,float3 V,int k){
     float2 q=abs(V.z)>.62?p.xy:p.zy;
     q.x+=p.y*clamp(-.98*N.x,-.435,.435);
     float3 lines=MAP(_FellCrag,q*float2(.019,.012));
     float detail=dot(lines,float3(.4,.43,.17));
     float fleck=MAP(_FellCrag,p.xz*.054+p.y*.008).r;
     float NdotL=dot(_RidgeSun,N);
     float3 painted=0.;
     if(k==613){
       float level=saturate((p.y-14.)/139.);
       float carve=(detail-.4)*.774+(fleck-.4)*.417;
       float bright=smoothstep(.532,.811,NdotL+carve*.435);
       float snow=smoothstep(.512,.754,N.y*.732+.553*level+carve+.054*bright);
       float3 rock=lerp(float3(.183,.189,.296),float3(.588,.473,.392),bright);
       float3 ice=lerp(float3(.444,.492,.649),float3(1.,.853,.658),bright);
       float3 c=lerp(rock,ice,snow)+.159*carve+.046*N.y;
       float mist=.783*(1.-smoothstep(5.,118.,p.y));
       float wash=1.-.32*smoothstep(.14,.86,dyeNoise(p.xz*.009)-p.y*.003+.379);
       painted=lerp(c*wash,float3(.552,.501,.614),mist);
     }else{
     float3 deep=k==614?float3(.193,.239,.324):float3(.063,.159,.179);
     float3 sun=k==614?float3(.479,.413,.544):float3(.191,.376,.307);
     float3 c=lerp(deep,sun,smoothstep(.23,.962,NdotL))+(detail-.451)*.241;
       painted=lerp(c,float3(.549,.575,.636),.61*(1.-smoothstep(-45.,49.,p.y)));
     }
     return painted;
   }
   float4 frag(v2f i):SV_Target{
     float3 p=i.world,V=_WorldSpaceCameraPos-p;
     float dist=length(V);V/=max(.001,dist);
     float h=p.y+.072*p.z;
     if(_BelowStreet>10.5)clip(h-.015);
     int k=(int)floor(i.tag.x+.12);
     if(k==636)return float4(lerp(i.col.rgb,float3(.383,.365,.397),saturate((dist-12.)*.006)),1.);
     float3 N=normalize(i.normal);
     float3 face=normalize(cross(ddy(p),ddx(p)));
     if(k>=612&&k<=614)N=normalize(.733*N+.267*face*sign(dot(N,face)));
     if(k==615||k==608||k==626)N=face;
     if(dot(N,V)<0.)N=-N;
     if(k==612||k==613||k==614)return float4(painting(p,N,V,k),1.);
     float3 base=i.col.rgb*ridgeCut(i.tag);
     float2 uv=ridgeUV(i.tag);
     float2 st=abs(N.y)>.61?p.xz:(abs(N.x)>abs(N.z)?p.zy:p.xy);
     float3 grain=MAP(_FellCrag,st*.69);
     float patina=dot(grain,float3(.33,.48,.19))-.43;
     float highlight=0.;
     float3 gleam=float3(1.,.861,.51);
     float3 fill=float3(.408,.434,.512);
     float nl=saturate(dot(N,_RidgeSun));
     float shadow=SHADOW_ATTENUATION(i);
     float3 table=(p-float3(5.29,-.234,23.6))*float3(.813,1.26,.661);
     float lamp=exp(-.517*dot(table,table))*(.924+.064*sin(p.z*4.086+_Time.y*6.468));
     float shrine=smoothstep(3.14,5.4,p.x)*(1.-smoothstep(9.,11.3,p.x))*
                  (1.-smoothstep(2.33,3.73,abs(p.z-23.6)))*(1.-smoothstep(4.21,4.81,h));
     if(k>=629&&k<=634&&k!=631){
         float3 gilt=chasedGold(p,N,V,base,k);
         return float4(gilt-.68*max(gilt-.836,0.),1.);
     }
     if(k==600){
        float3 farLime=base*float3(.954,.9,.811)*(.914+.391*patina);
        if(dist<62.)base=lerp(limewash(base,st,h,patina,p,N),farLime,smoothstep(44.,62.,dist));
        else base=farLime;
     }else if(k==603||k==604||k==617){
        float3 stone=MAP(_FellMasonry,st*.92);
        if(k==604||k==617){
          float2 q=st*.381+float2(i.tag.y,i.tag.y*3.361);
          float2 n=MAP(_FellCragN,q).xy-.5;
          float2 fine=MAP(_FellCragN,q*3.43).xy-.5;
          float chip=MAP(_FellCrag,q*3.43).r;
          base*=.935+.586*(MAP(_FellCrag,q).r-.412)+.373*(chip-.393);
          n=.729*n+fine*.432;
          N=normalize(N+float3(n.x,0,n.y));
          nl=saturate(dot(N,_RidgeSun));
          float patch=dyeNoise(st*1.163)+.449*dyeNoise(st*4.53);
          float margin=smoothstep(1.07,3.06,abs(p.x)+patch*.741-.37);
          float soil=smoothstep(.648,1.117,patch+.51*patina+.162*margin);
          base*=float3(.912,.865,.787)*(1.-.314*margin);
          base=lerp(base,base*float3(.482,.4,.312),.816*soil);
        }else base*=.77+.768*(stone.r-.43)+.532*patina;
     }else if(k==601||k==602||k==607||k==618||k==625){
        base=wornLacquer(base,st,k,patina,h);
     }else if(k==615){
        float3 crag=MAP(_FellCrag,st*.083);
        float moss=MAP(_FellHeather,p.xz*.116).r;
        base=lerp(float3(.386,.314,.305)*(.377+1.32*crag),base*(.414+moss),smoothstep(.13,.786,N.y+patina*.72));
        base*=.856;
     }else if(k>=620&&k<=624||k==616){
        nl=.42+.58*abs(dot(N,_RidgeSun));
        base*=float3(1.,.877,.745);
        if(k==622)fill+=float3(.169,.084,.096);
        if(k==616){base*=.538+.614*uv.y;nl=.716;}
        if(k==620||k==624)base*=.723+.375*uv.y+.173*patina;
     }else if(k==608||k==626||k==635){
        float stencil=k==608?ridgeBlock(12,float2(uv.x,1.-uv.y)).a:0.;
        base=lerp(base,float3(.638,.548,.396),.243+.184*patina);
        base*=1.-.493*stencil;
        base*=.987+.041*cos(uv.x*14.+uv.y*3.42);
        nl=.43+.57*abs(dot(N,_RidgeSun));
        fill+=float3(.143,.103,.039);
     }else if(k>=640&&k<651){
        base*=ridgeBlock(k-640,uv).rgb;
        base*=.913+.63*patina;
        fill+=float3(.096,.048,.014);
     }else if(k==16){
        float3 r=reflect(-V,N);
        base=lerp(base*.437,float3(.516,.597,.62),.421*smoothstep(-.14,.67,r.y));
        base+=.041*smoothstep(.39,.58,grain.r);
     }
     if(k==605||k==606||k==627||k==628||k==631||k==637||k==638||k==651){
        if(k==651)base*=float3(1.,.789,.273);
        float3 r=reflect(-V,N);
        float light=saturate(r.y*.5+.5);
        float shine=pow(saturate(dot(reflect(-_RidgeSun,N),V)),32.);
        float band=pow(saturate(dot(r,normalize(float3(-.863,.631,-.351)))),9.);
        float wear=MAP(_FellCrag,st*1.47).g;
        float brass=k==606||k==637?.68:1.;
        if(k!=627)base=temperMetal(base,st,patina,k);
        fill=float3(.269,.186,.121)+float3(.31,.328,.281)*light;
        base*=.73+.429*light+.169*cos(r.y*12.)+.261*(wear-.4);
        highlight=brass*(.849*shine*shadow+.048*light+.493*band+.119*pow(1.-saturate(dot(N,V)),4.));
        if(k==627)fill+=.537;
     }
     float sky=.837+.163*N.y;
     float ground=.675+.325*smoothstep(-.024,.467,h);
     if(k==604||k==617||dist>53.||k==615||k==616)ground=1.;
     float moving=cloudShade(p);
     float sun=shadow*nl*(.32+.68*moving);
     float3 c=base*(sky*fill*ground+sun*float3(.989,.763,.482));
     c+=gleam*highlight;
     c*=1.-.611*shrine;
     c+=lamp*float3(.548,.257,.064)*base*lerp(.31,1.,Fixture(p));
     c+=float3(.014,.009,.018);
     if(k==611)c=(lerp(float3(1.421,1.159,.617),float3(1.55,.426,.047),i.tag.y)+.131*sin(_Time.y*8.31+p.z*57.))*lerp(.31,1.,Fixture(p));
     c-=max(c-.861,0.)*.539;
     float fog=1.-exp(-max(dist-5.,0.)*.00373);
     float3 haze=lerp(float3(.301,.429,.467),float3(.678,.606,.674),smoothstep(65.,243.,dist));
     float low=saturate(-p.y*.021);
     fog+=low*.294;
     return float4(lerp(c,haze,min(fog,.941)),1.);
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
   struct v2f{V2F_SHADOW_CASTER;float3 world:TEXCOORD1;float2 tag:TEXCOORD2;};
   v2f vert(RidgeVertex v){
     mountainWind(v);v2f o;o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.tag=v.kind;
     TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;
   }
   float4 frag(v2f i):SV_Target{ridgeCut(i.tag);SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
