Shader "Lane/Backwater" {
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  struct FieldVertex { float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR; float2 kind:TEXCOORD0; };
  void breeze(inout FieldVertex v) {
    if(v.kind.y>0. && (v.kind.x==219.||v.kind.x==5.)){
       float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;
       float t=_Time.y;
       float u=sin(p.z*.492+p.x*.831+t*.891)*.033+sin(p.z*1.155+t*1.47+p.y*.42)*.015;
       v.vertex.xz+=float2(u,u*.437)*v.kind.y;
    }
  }
  ENDCG
  Pass {
   Tags { "LightMode"="ForwardBase" }
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #pragma multi_compile_fwdbase nolightmap nodynlightmap nodirlightmap novertexlight
   #include "AutoLight.cginc"
   #include "StreetFootWater.cginc"
   struct v2f {float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 N:TEXCOORD1; float2 kind:TEXCOORD2; float3 col:COLOR; SHADOW_COORDS(3) float4 projected:TEXCOORD4;};
   v2f vert(FieldVertex v){
      breeze(v);
      v2f o; o.pos=UnityObjectToClipPos(v.vertex);
      o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
      o.N=UnityObjectToWorldNormal(v.normal);
      o.col=v.color.rgb; o.kind=v.kind;
      o.projected=ComputeScreenPos(o.pos);
      TRANSFER_SHADOW(o);
      return o;
   }
   sampler2D _WetImage,_WaterImage;
   float _BelowStreet,_CourtLevel;
   float4 _Sumps[9],_MarshLeft,_MarshRight;
   // Secondary lighting. Density at several physical scales provides contact
// with surfaces outside the screen, even when the player looks straight down.
sampler3D _NearMass, _FarMass;
sampler2D _Opposite, _Aggregate;
float3 _StreetSky;
float _Survey,_HasBakes;
float obstruction(float3 p,float3 N){
 float lane=(1.-smoothstep(48.,54.,p.z))*(1.-smoothstep(6.,8.,abs(p.x)));
 float shade=0;
 [branch] if(lane>0. && p.z> -16.){
    float3 pos=p+float3(0.,.072*p.z,0.);
    float3 tc=(pos+float3(8.,1.,16.))/float3(16.,14.4,70.4);
    float3 nrm=(N+float3(0,.072*N.z,0))/float3(16.,14.4,70.4);
    float a=tex3Dlod(_NearMass,float4(tc+nrm*.22, .55)).r;
    float b=tex3Dlod(_NearMass,float4(tc+nrm*.56+float3(0,.009,0),1.81)).r;
    float c=tex3Dlod(_NearMass,float4(tc+nrm*1.31+float3(0,.058,0),3.42)).r;
    shade=lane*(1.-smoothstep(.79,.999,tc.y))*(a*.27+b*.44+c*.49);
 }
 [branch] if(p.z>48. && p.z<176. && abs(p.x)<64.){
    float3 tc=(p+float3(64.,24.,-48.))/float3(128.,64.,128.);
    float3 ns=N/float3(128.,64.,128.);
    float a=tex3Dlod(_FarMass,float4(tc+ns*.97,.42)).r;
    float b=tex3Dlod(_FarMass,float4(tc+ns*2.37+float3(0,.014,0),1.92)).r;
    float c=tex3Dlod(_FarMass,float4(tc+ns*4.36+float3(0,.058,0),3.43)).r;
    shade+=smoothstep(48.,54.,p.z)*(1.-smoothstep(142.,176.,p.z))*(1.-smoothstep(51.,64.,abs(p.x)))*(a*.31+b*.41+c*.44);
 }
 return min(.56,shade);
}
   float hash21(float2 v){
       float3 q=frac(v.xyx*float3(.1031,.103,.0973));
       q+=dot(q,q.yzx+33.33);
       return frac((q.x+q.y)*q.z);
   }
   float noise2(float2 p){
       float2 i=floor(p),u=frac(p);
       u=u*u*(3.-2.*u);
       return lerp(lerp(hash21(i),hash21(i+float2(1,0)),u.x),lerp(hash21(i+float2(0,1)),hash21(i+1.),u.x),u.y);
   }
   float grainField(float2 uv){
       return noise2(uv)*.53+noise2(float2(uv.x+uv.y,uv.y-uv.x)*1.83)*.28+noise2(uv*6.98)*.133+noise2(uv*17.66)*.057;
   }
   float groove(float t,float width){
       float f=max(.0001,fwidth(t));
       return (1.-smoothstep(width,width+f,abs(frac(t+.5)-.5)))*saturate(1.-f*1.5);
   }
   float2 footWave(float2 p,float4 stamp){
       float age=_Time.y-stamp.z;
       float2 q=p-stamp.xy;
       float r=length(q);
       float w=r-.087-.947*age;
       float envelope=smoothstep(-.322,-.061,w)*(1.-smoothstep(-.024,.024,w));
       float amplitude=stamp.w*envelope*(1.-smoothstep(.15,1.26,age));
       return amplitude*q/max(.006,r)*(1.11*sin(59.*w)+.39*sin(107.*w));
   }
   float2 ripples(float2 uv,float rate){
       float2 grid=floor(uv);
       float seed=hash21(grid+.2);
       float2 q=frac(uv)-.5+.166*float2(seed-.5,hash21(grid+42.)-.5);
       float age=frac(.071*rate*_Time.y+seed);
       float l=length(q);
       float a=l-.97*age;
       return q/(l+.016)*sin(169.*a)*smoothstep(-.139,-.018,a)*(1.-smoothstep(.0,.016,a))
                     *(1.-smoothstep(.094,.352,l))*smoothstep(.0,.04,age);
   }
   float3 pond(float2 p,float2 uv,float3 E){
       float2 q=p*float2(1.63,4.38);
       float t=_Time.y;
       float a=noise2(q+float2(.13*t,.21*t))-.5;
       float b=noise2(q*.63-float2(.06*t,.119*t))-.5;
       float c=noise2(2.11*q+t*.176)-.5;
       float2 ripple=ripples(p*.242,.518);
       float2 wobble=float2(.009*a+.004*c,.029*b+.016*a+.009*c)+.013*ripple;
       float3 sky=tex2Dlod(_WaterImage,float4(saturate(uv+wobble),0,.34+.818*abs(a))).rgb;
       float fresnel=pow(1.-saturate(abs(E.y)),2.);
       float spores=noise2(p*2.+a*.24);
       float weed=grainField(p*.346+spores*.202);
       float3 bed=float3(.071,.105,.083)+.059*weed+.036*a;
       float3 water=lerp(bed,sky*float3(.908,.933,.858),.472+.476*fresnel);
       float silt=smoothstep(.576,.783,weed+spores*.094)*smoothstep(2.2,6.,abs(p.x))*(1.-smoothstep(58.,75.,p.y));
       water=lerp(water,float3(.244,.299,.133)*(.45+spores),silt*.82);
       float foam=length((p-float2(-8.052,84.763))*float2(.77,1.56));
       water+=float3(.365,.394,.359)*(1.-smoothstep(.41,1.796,foam+a*.517))*(.617+c);
       return water+.083*ripple.x+.016*c;
   }
   float4 frag(v2f i):SV_Target{
      float3 p=i.p,N=normalize(i.N),delta=_WorldSpaceCameraPos-p;
      float d=length(delta);
      float3 E=delta/max(d,.001);
      int k=(int)(i.kind.x+.2);
      float level=p.y+.072*p.z;
      float2 uv=i.projected.xy/max(.001,i.projected.w);
      if(_BelowStreet>5.5)clip(p.y-_CourtLevel-.024);
      else if(_BelowStreet>.5)clip(level-.027);
      [branch] if(k==150){
         if(_BelowStreet>.5||_Survey>.5)discard;
         return float4(pond(p.xz,uv,E),1.);
      }
      bool plant=k==5||k==219||k==227;
      if(dot(N,E)<0.&&!plant)N=-N;
      float2 st=abs(N.y)>.66?p.xz:float2(abs(N.x)>.723?p.z:p.x,p.y);
      float micro=1.-smoothstep(13.,74.,d);
      float fine=tex2D(_Aggregate,st*.68).r-.5;
      float grit=tex2D(_Aggregate,st*3.325).g-.5;
      float mass=grainField(st*.712+.28*fine);
      float grain=noise2(st*26.46)-.5;
      float3 base=i.col;
      float3 L=normalize(_WorldSpaceLightPos0.xyz);
      float facing=saturate(dot(N,L));
      float sh=SHADOW_ATTENUATION(i);
      float ao=1.;
      if(_HasBakes>.5&&_Survey<.5&&d<149.)ao=1.-obstruction(p,N)*.863;
      float3 amb=lerp(float3(.311,.324,.304),float3(.72,.781,.78),saturate(.56+.58*N.y));
      float3 sun=float3(.423,.366,.242)*facing*(.17+.83*sh);
      float graze=pow(saturate(1.-dot(E,N)),3.);
      float3 R=reflect(-E,N);
      float gloss=saturate(dot(R,L));
      float moss=0.,damp=0.,spec=0.;
      float3 col=0.;
      [branch] if(plant){
         float shine=k==219?.18:.09;
         float3 upLight=float3(.53,.601,.571)+.321*N.y;
         float passing=abs(dot(L,N))*.291+shine;
         col=base*(upLight+sh*float3(1.13,.995,.647)*passing)*ao;
         col*=.855+.374*mass;
         if(k==219)col*=.721+.357*saturate(i.kind.y*2.2);
      }else if(k==223){
         float v=noise2(float2(p.x*17.,p.y*3.07+_Time.y*2.26));
         col=lerp(float3(.213,.284,.26),float3(.713,.735,.68),v);
      }else if(k==215){
         float fleck=noise2(float2(22.*st.x,1.44*st.y));
         float light=smoothstep(-.331,.44,R.y+mass*.347);
         col=(base*.54+float3(.128,.166,.169)*light+float3(.22,.245,.209)*graze)*ao;
         col*=.68+.46*mass+.24*fleck+.166*fine;
      }else{
         float streak=grainField(st*float2(3.87,.332)+.166*mass);
         float floorH=abs(p.x)<11.&&p.z<52.3?level:p.y+8.12;
         float wetFoot=1.-smoothstep(.044,1.61,floorH+mass*.551-.38);
         float textureGain=1.+.41*(mass-.5)+micro*(.45*fine+.23*grit+.18*grain);
         [branch] if(k==211||k==225||k==2){
            float2 unit=st/float2(.282,.096);
            unit.x+=.5*floor(unit.y);
            float seam=max(groove(unit.x,.019),groove(unit.y,.047));
            float brickShade=hash21(floor(unit))-.5;
            float3 terracotta=(k==225?float3(.47,.268,.174):base)*(1.+.413*brickShade);
            terracotta=lerp(terracotta,float3(.493,.454,.371),seam*.726);
            float patches=smoothstep(.359,.439,mass+.171*(streak-.54)+.146*fine);
            base=k==225?lerp(terracotta,base,patches):terracotta;
            base*=.774+.42*streak;
            damp=.063+.227*wetFoot+.29*smoothstep(.64,.824,streak);
            moss=smoothstep(.573,.748,mass+.236*wetFoot+.125*(streak-.4)+.096*grain);
         }else if(k==210||k==0||k==218){
            float top=smoothstep(.117,.977,N.y);
            float mould=mass+.236*streak+.123*top+micro*(.186*fine+.131*grit);
            moss=smoothstep(.65,.811,mould+.187*wetFoot);
            base*=.74+.445*streak;
            damp=.112+.323*wetFoot+.18*smoothstep(.57,.818,streak);
            if(k==218)moss=.49+.5*mass;
            if(k==0&&N.y>.65)base*=.89-.229*groove(st.y/1.251,.01);
         }else if(k==212||k==213||k==216||k==221||k==4){
            float rust=smoothstep(.42,.617,mass+.084*streak+.176*fine+.071*grain+(k==212?.112:-.074));
            if(k==221)rust*=.43;
            float3 oxide=lerp(float3(.176,.109,.058),float3(.526,.264,.117),streak+.4*grain);
            base=lerp(base,oxide,rust*.92);
            spec=(.267+.691*(1.-rust))*(.736+.534*mass);
            if(k==216)base*=.79+.49*streak;
            damp=.147;
         }else if(k==214||k==222){
            float2 wood=abs(N.y)>.61?st.yx:st;
            float bark=grainField(wood*float2(26.8,1.468)+mass*.5);
            base*=.581+.784*bark;
            if(k==222){
               float scars=noise2(float2(11.*st.x,34.*st.y)+.711*bark);
               base*=1.-.69*smoothstep(.56,.726,scars+.216*(mass-.51));
            }
            damp=wetFoot*.212;
            moss=smoothstep(.674,.832,mass+.071*grain+.157*wetFoot);
         }else if(k==1){
            base=float3(.358,.331,.271)*(.633+.649*mass+micro*(.712*grain+.492*grit));
            damp=.141;
            moss=smoothstep(.407,.738,mass+.157*grain+.287*(abs(p.x)-1.52));
         }else if(k>=190&&k<=194){
            spec=k==191?1.236:k==192?.028:.484;
            textureGain=1.+fine*.224;
         }else if(k==224)spec=.528;
         float3 mossy=lerp(float3(.134,.177,.073),float3(.358,.399,.158),mass+grain*.463+fine*.496);
         base=lerp(base,mossy,moss*.913)*textureGain;
         col=base*(amb+sun)*ao*(1.-damp*.846);
         col+=float3(.736,.773,.712)*spec*(.192*graze+.314*pow(gloss,25.)*sh);
         [branch] if(k==1&&_BelowStreet<.5&&_Survey<.5){
            float nearPool=22.;
            [unroll]for(int j=0;j<9;j++){
                float2 q=(p.xz-_Sumps[j].xy)/_Sumps[j].zw;
                nearPool=min(nearPool,dot(q,q));
            }
            float edge=nearPool+.54*(mass-.5)+.187*fine+.098*grain;
            float puddle=1.-smoothstep(.859,.993,edge);
            float rim=1.-smoothstep(.927,1.67,edge);
            float2 ring=ripples(p.xz*.687+1.91,1.217);
            // The standalone audio proof can run without the soldier rig.
            [branch] if(_TreadWorld!=21.&&puddle>.001)ring+=footWave(p.xz,_MarshLeft)+footWave(p.xz,_MarshRight);
            float4 tread=treadWater(p,puddle,21.);
            float2 wave=ring*.0073+.0028*float2(mass-.5,fine)+tread.xy;
            float3 sky=tex2Dlod(_WetImage,float4(saturate(uv+wave),0,.386+abs(fine))).rgb;
            col*=1.-rim*.482;
            float grazing=pow(1.-saturate(dot(N,E)),1.91);
            col=lerp(col,sky*float3(.849,.876,.801),puddle*(.327+.637*grazing));
            col=treadSheen(col+puddle*.046*ring.x,tread);
         }
      }
      float dist=max(0.,d-8.);
      float low=1.-smoothstep(-6.3,9.1,p.y);
      float fog=1.-exp(-dist*(.0051+.0048*low)-max(0.,dist-54.)*.0093);
      fog*=.95+.05*noise2(p.xz*.079+_Time.y*.015);
      float3 air=lerp(float3(.748,.784,.747),float3(.68,.727,.666),low);
      return float4(lerp(col,air,fog),1.);
   }
   ENDCG
  }
  Pass {
   Tags {"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   struct v2f { V2F_SHADOW_CASTER;float3 reveal:TEXCOORD1;};
   v2f vert(FieldVertex v){breeze(v);v2f o;o.reveal=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(v2f i):SV_Target {SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
