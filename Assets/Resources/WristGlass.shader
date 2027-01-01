Shader "Hidden/Street/WristGlass" {
 SubShader {
  Pass {
   Cull Off ZWrite On ZTest LEqual
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   // Rig is in cm, relative to the view. Keep the two-handed action independent of world FOV.
   float4x4 _Joint[64];
   sampler2D _Cloth, _Glyphs, _StreetLight, _Occluders, _Shelter;
   float4x4 _HandWorld,_SunMap,_RainMap;
   float4 _SkyTint,_KeyTint,_Weather,_Emulsion,_StreetFeed;
   float3 _KeyDirection,_Tip,_GlassOrigin;
   float3 _RainSource;
   #include "Assets/Street/WristWater.cginc"
   #include "Assets/Street/SidearmSurface.cginc"
   sampler2D _FieldGlove, _FieldSleeve;
   float _Report;
   float3 _JetStart;
   float4 _Display; // dial position, number of entries, selected, broken
   float4 _Action; // seconds, time since short circuit, click light, sensitivity
   float4 _View; // aspect, vertical framing, light, blackout
   struct inputData {
    float4 p:POSITION;float3 n:NORMAL;float4 tint:COLOR;
    float2 uv:TEXCOORD0;float4 bone:TEXCOORD1;
   };
   struct interp {
    float4 pos:SV_POSITION;float3 norm:TEXCOORD0;float3 view:TEXCOORD1;
    float4 tint:COLOR;float2 uv:TEXCOORD2;nointerpolation uint kind:TEXCOORD3;float3 local:TEXCOORD4;
   };
   float4 _Enclose, _BoundsFit[8];
   // Compress the final layer of padding at a contact. The nearest
   // plane is fully constrained, the neighbours taper around corners.
   void Fit(inout float3 posFit,int i){
    float4x4 into=_Joint[i+54];
    float3 a=mul(into,float4(posFit,1)).xyz;
    float3 d=_BoundsFit[i].xyz-abs(a);
    // The lower magazine end is internal to the baseplate. A glove
    // contacting both can only slide around it, not through the seam.
    if(i==6 && a.y<-4.5 && d.y>0)d.y=6;
    // The slide closes the top face of the frame. Move the finger
    // to the side at their shared edge instead of into the slide.
    if(i==3 && a.y>.33 && d.y>0)d.y=6;
    float closest=min(d.x,min(d.y,d.z));
    if(closest>0){
     float3 shift=sign(a)*closest*saturate(1+(closest-d)*3.25);
     // The back strap below the tang slopes at twelve degrees.
     if(i==3 && a.y<0 && a.z>5.46)shift.z-=.213*shift.y;
     posFit+=mul(shift,(float3x3)into);
    }
   }
   void ShapeGlove(inout float3 p){
    if(_Enclose.y>0){
     Fit(p,6); Fit(p,7); Fit(p,6);
    }
    if(_Enclose.x>0){
     Fit(p,0); Fit(p,1); Fit(p,2); Fit(p,3); Fit(p,4); Fit(p,5);
    }
   }
   interp vert(inputData v){
    interp o;
    uint2 index=(uint2)round(v.bone.xy*255);
    float4x4 m=lerp(_Joint[index.x],_Joint[index.y],v.bone.z);
    float3 p=mul(m,v.p).xyz;
    o.kind=(uint)round(v.bone.w*255);
    // Only glove leather, stitching and trims can compress. Never alter
    // the palm display, moving metal parts or the normal travel gestures.
    if((_Enclose.x+_Enclose.y)>0 && o.kind<2 && (index.x>=30 && index.x<46 || index.x>=3 && index.x<=18))ShapeGlove(p);
    if(o.kind==3){
     float t=_Action.y;
     p.y-=55*t*t*v.uv.x;
     if(t<0||t>.265)p.z=110;
    }
    o.view=float3(0,0,94)-p;
    float d=94-p.z;
    float2 pos=p.xy*float2(1/_View.x,_ProjectionParams.x)*_View.y;
    // A shallow private range in the camera depth buffer keeps the fingertips
    // occluding the glass without intersecting nearby street furniture.
    float z=(d-45)*.052;
    #if defined(UNITY_REVERSED_Z)
      z=d-z;
    #endif
    o.pos=float4(pos,z,d);
    o.norm=mul((float3x3)m,v.n);
    o.tint=v.tint;o.uv=v.uv;o.local=v.p.xyz;
    // Decouple matching glove patterns without disturbing the metal finish.
    if(o.kind<2 && index.x>=27)o.local+=float3(7.38,24.71,3.54);
    return o;
   }
   float hash(float2 s){return frac(52.982*frac(dot(s,float2(.06711,.005837))));}
   float3 receiver(float2 uv){
    float2 q=float2(uv.x-.5,.5-uv.y);
    float tick=floor(_Action.x*lerp(4,18,_Action.w));
    float stripe=hash(float2(floor(uv.y*21),tick));
    float snow=hash(float2(floor(uv.y*152),tick+31));
    float grain=hash(floor(uv*float2(243,186))+tick*17);
    float bad=_Display.w;
    float2 st=q;
    if(bad>.5){
     st.x+=.15*(snow-.5)+.79*(stripe-.45)*step(.5,stripe);
     st.y+=.17*(hash(float2(tick,1))-.5)+step(.67,stripe)*.13;
    }
    float2 address=float2(st.x*1.14+.473,(st.y*3.48+.5+_Display.x+bad*floor(stripe*19)*step(.78,stripe))/_Display.y);
    float ink=tex2D(_Glyphs,address).r*(1-step(.5,abs(address.x-.5)));
    ink*=1-smoothstep(.39,.437,abs(q.y));
    float bar=(1-smoothstep(.111,.125,abs(q.y)))*(1-smoothstep(.448,.46,abs(q.x)));
    float caret=step(abs(q.y)*.52, .036-abs(q.x+.41))*step(-.428,q.x);
    float3 base=float3(.105,.221,.156)*saturate(1.15-dot(q,q)*1.76);
    float3 green=float3(.65,1,.693);
    float3 lit=lerp(base,green,ink);
    float3 marked=lerp(green*(.84+.14*_Display.z),base,ink);
    lit=lerp(lit,marked,bar);
    lit=lerp(lit,green,caret);
    if(bad>.5){
     lit=lerp(lit,green*grain,.19+.62*step(.69,stripe));
     lit+=float3(.03,.27,.11)*step(.91,snow);
     lit=lerp(lit,lit.brg,step(.89,stripe)*.8);
    }
    float bars=cos(q.y*603)*.045+.966;
    return lit*bars+.015*grain+_Action.z*float3(.064,.13,.081);
   }
   float4 gradeHand(float3 col,float2 px){
    float y=dot(col,float3(.272,.63,.098));
    if(_Emulsion.y>.001){
     float plate=lerp(y,smoothstep(.03,.85,y),.48);
     float3 woodcut=lerp(float3(.056,.045,.092),float3(.942,.902,.724),plate);
     col=lerp(col,woodcut,_Emulsion.y*.92);
    }
    if(_Emulsion.x>.001){
     // The same stock and 24 Hz grain as the street, including the phosphor.
     float d=saturate((y-.39)*1.145+.395);
     d=lerp(d,d*d*(3-2*d),.31);
     float3 emulsion=frac(float3(px,floor(_Time.y*24.))*.1031);
     emulsion+=dot(emulsion,emulsion.yzx+33.33);
     float grain=frac((emulsion.x+emulsion.y)*emulsion.z)-.5;
     float2 uv=px/_ScreenParams.xy-.5;
     float print=(.026+.962*d+grain*(.013+.128*d*(1-d)))*(1-.165*dot(uv,uv));
     col=lerp(col,print.xxx,_Emulsion.x);
    }
    return float4(col*(1-_View.w),1);
   }
   float visibility(sampler2D cover,float4x4 proj,float3 wp){
    float3 p=mul(proj,float4(wp,1)).xyz;
    float2 uv=p.xy+.5;
    const float h=.0029;
    float threshold=p.z-.0021;
    float4 taps=float4(tex2D(cover,uv+float2(-h,h)).r,tex2D(cover,uv+h).r,
                       tex2D(cover,uv-h).r,tex2D(cover,uv+float2(h,-h)).r);
    return dot(smoothstep(threshold-.001,threshold+.001,taps),.25);
   }
   float4 frag(interp v):SV_Target{
    if(v.kind==3){
      float seed=v.uv.y;
      float a=(_Action.y-seed*.053)/(.081+.093*frac(seed*37));
      clip(min(a,1-a));
      clip(.115+.25*seed-abs(v.uv.x-a));
      float3 heat=lerp(float3(1,.46,.09),float3(.71,.91,1),step(.46,seed));
      return float4(lerp(heat,float3(1,1,1),saturate(1-a)),1);
    }
    float3 n=normalize(v.norm),view=normalize(v.view);
    float3 color=v.tint.rgb;
    float metal=v.tint.a;
    if(v.kind==4){
     color=fieldFinish(color,v.uv,v.local,metal);
    }
    if(v.kind==1){
     // Both meshes retain their own 2K unwrap. The separate watch belt
     // keeps the original material and the receiver's articulated controls.
     if(abs(metal*255.-12.5)<.75 && v.uv.x>9.9){
      bool sleeve=v.uv.x>11.5;
      float2 chart=v.uv-float2(sleeve?12:10,0);
      float3 ink=sleeve?tex2D(_FieldSleeve,chart).rgb:tex2D(_FieldGlove,chart).rgb;
      float trim=smoothstep(.08,.35,ink.r-ink.b);
      float woven=smoothstep(.026,.098,ink.b-ink.r);
      float3 grain=tex2D(_Cloth,chart*(sleeve?6.:4.)).rgb;
      // Screen-space surface gradient keeps the relief in the local
      // folds while the two skinned arms turn through the light.
      float3 dx=ddx(-v.view),dy=ddy(-v.view);
      float3 sx=cross(dy,n),sy=cross(n,dx);
      float det=dot(dx,sx);
      float h=dot(ink,float3(.28,.58,.14));
      float3 slope=(sx*ddx(h)+sy*ddy(h))*sign(det)/max(abs(det),.00001);
      slope*=rsqrt(1.+.025*dot(slope,slope));
      n=normalize(n-.064*slope+lerp(.19,.34,woven)*float3(grain.gb-.5,0));
      color=ink*lerp(1.33,1.0,trim)*(.92+.16*grain.r);
      metal=lerp(lerp(.245,.063,woven),.265,trim);
     }else{
      float3 yarn=tex2D(_Cloth,v.uv).rgb;
      n=normalize(n+.38*float3(yarn.gb-.5,0));
      color*=yarn.r*1.04;
     }
    }
    float3 cm=float3(0,0,94)-v.view;
    float3 wp=mul(_HandWorld,float4(cm,1)).xyz;
    float3 N=normalize(mul((float3x3)_HandWorld,n));
    float3 V=normalize(mul((float3x3)_HandWorld,view));
    float3 L=normalize(_KeyDirection);
    float direct=lerp(.52,visibility(_Occluders,_SunMap,wp),_Emulsion.w);
    float exposed=saturate(dot(N,_RainSource));
    float rain=_Weather.z;
    if(rain>0)rain*=visibility(_Shelter,_RainMap,wp);
    float wet=_Weather.x,water=_Weather.y;
    float cloth=v.kind==1?1:0;
    Water bead=(Water)0;
    if(water>.001||_Emulsion.z>.5){
     float amount=water*(.36+.64*exposed)*(1-.18*cloth);
     bead=surfaceWater(cm,n,v.local,amount,cloth,rain);
    }
    float pulse=_Weather.w;
    float3 env=tex2Dlod(_StreetLight,float4(.5+.39*n.x,.58+.31*n.y,0,3)).rgb;
    float3 reflectDir=reflect(-view,n);
    float3 surround=tex2Dlod(_StreetLight,float4(.5+.38*reflectDir.xy,0,1.86)).rgb;
    float along=abs(_StreetFeed.x-wp.z);
    float outage=(1-smoothstep(.48,1,along/max(1,_StreetFeed.y)))*lerp(_StreetFeed.z,_StreetFeed.w,smoothstep(-1.,1.,wp.x));
    float3 skyLight=.104+_SkyTint.rgb*(.588+.19*N.y)+(.304-.224*outage)*env;
    float3 key=_KeyTint.rgb*(.14+.86*direct);
    float shine=saturate(dot(N,normalize(V+L)));
    float facing=saturate(dot(N,L));
    float fres=pow(saturate(1-abs(dot(n,view))),3);
    float3 dropLight=waterLight(bead,n,view,L,skyLight,key,pulse)*(1-.25*cloth);
    float touch=saturate(1.0-length(cm-_Tip)*.32);
    float3 fromFace=cm-_GlassOrigin;
    if(v.kind==2){
     float3 shift=mul(bead.slope,(float3x3)_Joint[22]);
     float3 screen=receiver(v.uv+.015*shift.xy);
     screen*=1-.22*bead.coverage;
     screen+=.046*surround+(.11*pow(shine,75)+.26*fres)*key;
     screen+=dropLight*.78;
     return gradeHand(screen*(1-.48*touch*touch),v.pos.xy);
    }
    float damp=saturate(wet*(.51+.49*exposed)+bead.film*.48);
    float3 diffuse=skyLight+key*facing*.64+pulse*float3(.46,.6,.82)*exposed;
    color*=1-damp*(.11+.18*cloth);
    color*=1+.096*(1-metal);
    float gloss=pow(shine,lerp(15.,73.,metal)+damp*29);
    float edge=smoothstep(.77,.996,abs(dot(reflect(-V,N),normalize(float3(.91,.38,.13)))));
    float3 col=color*diffuse+(.042+.31*metal+.23*damp)*gloss*key;
    col+=surround*(.012+.186*metal+.058*damp)*(1-.69*outage);
    if(v.kind==4)col=burnish(col,color,v.local,N,reflect(-V,N),skyLight,key,surround,metal,damp);
    float facingGlass=saturate(dot(n,normalize(-fromFace+.0001))+.27);
    float green=facingGlass*saturate(1-length(fromFace)*.13);
    col+=float3(.045,.191,.097)*green*(.81+.34*_Action.z);
    col+=float3(.94,.98,1)*damp*pow(saturate(reflect(-V,N).y),3)*.086;
    col+=skyLight*((.105+.21*metal+.148*damp)*fres+metal*(edge*.148+.061*saturate(N.y)));
    col+=_Action.z*float3(.02,.048,.036)*saturate(-n.x);
    col=col*(1-.27*bead.coverage-.14*cloth*bead.film)+dropLight;
    col+=bead.film*(1-cloth)*(.11*surround+.06*skyLight);
    float3 toFire=_JetStart-cm;
    float bounce=saturate(.31+dot(n,normalize(toFire+.0001)))*rcp(1+dot(toFire,toFire)*.0057);
    col+=_Report*float3(.99,.57,.23)*(.27+.44*metal+.12*cloth)*bounce;
    return gradeHand(col,v.pos.xy);
   }
   ENDCG
  }
  // Place each afterimage behind the opaque mesh. Constant depth and strict
  // testing shade its silhouette only once, even where folded fingers overlap.
  Pass {
   ZTest Less ZWrite On Cull Off Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vertEcho
   #pragma fragment fragEcho
   #include "UnityCG.cginc"
   float4x4 _Joint[64];
   float4 _Split,_View;
   float _Branch;
   struct Ghost {float4 clip:SV_POSITION;float4 shade:TEXCOORD0;};
   Ghost vertEcho(float4 v:POSITION,float3 n:NORMAL,float4 bone:TEXCOORD1,float4 tint:COLOR){
    Ghost g;
    uint2 indices=(uint2)round(bone.xy*255);
    float4x4 m=lerp(_Joint[indices.x],_Joint[indices.y],bone.z);
    float3 p=mul(m,v).xyz;
    float s=_Split.x*_Branch;
    float2 offset=p.xy-float2(-10,-9);
    float2 drift=_Split.yz+float2(-offset.y,offset.x)*(.042+.011*_Split.w);
    p.xy+=drift*s;
    float2 xy=p.xy*float2(1/_View.x,_ProjectionParams.x)*_View.y/max(1,94-p.z);
    float z=_Branch>0?.00020:.00034;
    #if !defined(UNITY_REVERSED_Z)
      z=1-z;
    #endif
    g.clip=float4(xy,z,1);
    if(round(bone.w*255)==3)g.clip.x=5;
    float3 normal=normalize(mul((float3x3)m,n));
    float edge=1-abs(normal.z);
    float3 shade=lerp(tint.rgb,float3(.75,.77,.76),_Branch>0?.45:.25);
    g.shade=float4(shade+.19*edge,_Split.x*(.315+.21*edge));
    return g;
   }
   float4 fragEcho(Ghost i):SV_Target{return i.shade;}
   ENDCG
  }
  Pass {
   Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex pinVertex
   #pragma fragment pinFragment
   #include "UnityCG.cginc"
   #include "Assets/Street/SightInk.cginc"
   float4 _Pin;
   struct Guide { float4 pos:SV_POSITION;float2 local:TEXCOORD0; };
   Guide pinVertex(uint id:SV_VertexID){
    Guide g;
    float2 corner=float2((id<<1)&2,id&2)*2-1;
    g.local=corner*19;
    g.pos=float4(g.local*float2(1,_ProjectionParams.x)*max(.94,_ScreenParams.y/1080.0)*2/_ScreenParams.xy,0,1);
    return g;
   }
   float4 pinFragment(Guide g):SV_Target{
    return guideInk(g.local,_Pin.z,_Pin.y,float4(.951,.995,1,_Pin.x),1);
   }
   ENDCG
  }
  // Camera-facing bounds for a short view-space volume. Depth-tested
  // against the weapon. The source is captured separately from the slide.
  Pass {
   Cull Off ZWrite Off ZTest LEqual Blend One OneMinusSrcAlpha
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex discharge
   #pragma fragment plume
   #include "UnityCG.cginc"
   float3 _JetStart,_JetAxis;
   float4 _Burn,_View,_Emulsion,_SkyTint,_Weather;
   struct Gas {float4 screen:SV_POSITION;float3 ray:TEXCOORD0;};
   Gas discharge(uint i:SV_VertexID){
    Gas o;
    float2 uv=float2(i==1||i==2||i==4,i==2||i==4||i==5)*2-1;
    float3 p=_JetStart+float3(uv*16,0);
    float d=94-p.z;
    float z=(d-45)*.052;
    #if defined(UNITY_REVERSED_Z)
     z=d-z;
    #endif
    o.ray=float3(p.xy,-d);
    o.screen=float4(p.xy*float2(1/_View.x,_ProjectionParams.x)*_View.y,z,d);
    return o;
   }
   float n3(float3 x){
    x=frac(x*.1031);x+=dot(x,x.yzx+33.33);
    return frac((x.x+x.y)*x.z);
   }
   float mist(float3 p){
    float3 i=floor(p),a=frac(p);a=a*a*(3-2*a);
    float3 dx=float3(1,0,0),dy=dx.zxy,dz=dx.yzx;
    float2 f=lerp(float2(n3(i),n3(i+dz)),float2(n3(i+dx),n3(i+dx+dz)),a.x);
    float2 g=lerp(float2(n3(i+dy),n3(i+dy+dz)),float2(n3(i+dx+dy),n3(i+dx+dy+dz)),a.x);
    float2 h=lerp(f,g,a.y);
    return lerp(h.x,h.y,a.z);
   }
   float4 plume(Gas g):SV_Target{
    float age=_Burn.x,seed=_Burn.y;
    float3 dir=normalize(g.ray),axis=normalize(_JetAxis);
    float3 entry=g.ray+float3(0,0,94)-_JetStart;
    float fade=1-smoothstep(.104,.415,age);
    float ignite=(1-smoothstep(.003,.043,age))*_Burn.z;
    float prop=1.-exp(-14*age);
    float3 drift=float3(-2.11+sin(seed),14+sin(seed*3.1)*2,-1.3)*age;
    float span=5.4+1.66*sin(seed)+3.3*smoothstep(.0,.013,age);
    float fire=0,veil=0;
    float cut=length(entry.xy);
    clip(15.3-cut);
    [unroll]for(int i=0;i<7;i++){
     float3 a=entry+dir*(1.74*i+.05);
     float u=dot(a,axis),z=saturate(u/span);
     float3 swirl=a-axis*u;
     float3 gas=a-drift-axis*(prop*4.1+1.2);
     float3 c=gas-axis*dot(gas,axis)*.47;
     float3 p=gas*.41+float3(seed,age*1.45,age*3.2);
     float h=mist(p)*.76+mist(p*2.32+4.67)*.24;
     float reach=1.05+.81*z+(h-.43)*(2.8+4.46*z);
     float radius=length(swirl);
     fire+=saturate(1-radius/max(.02,reach))*saturate(1.03-z)*smoothstep(-1.,.16,u);
     float scale=1.21+3.4*prop+1.92*h;
     veil+=smoothstep(.31,.81,h)*exp2(-dot(c,c)/(scale*scale))*fade;
    }
    float strength=ignite*fire;
    float haze=saturate(veil*.077)*smoothstep(.002,.045,age)*(1-smoothstep(10.,14.8,cut));
    float glow=ignite*exp2(-.138*cut*cut);
    float3 rgb=float3(.71,.78,.84)*(.43+.43*_SkyTint.rgb)*haze;
    rgb+=float3(1,.456,.103)*(.63*glow+strength*.82);
    rgb+=float3(1,.95,.78)*smoothstep(.34,1.37,strength)*1.13;
    rgb=lerp(rgb,dot(rgb,float3(.28,.62,.10)).xxx,_Emulsion.x);
    return float4(rgb*(1-_View.w),saturate(haze+strength*.35));
   }
   ENDCG
  }
  // Rain in flight uses the same private depth range as the hands.
  // Airborne drops stop at the impact and spray follows a ballistic arc.
  Pass {
   Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex flight
   #pragma fragment spray
   #include "UnityCG.cginc"
   Texture2D<float4> _RainMarks;
   int _SprayCount;
   float4 _View,_SkyTint,_KeyTint,_Emulsion,_Weather;
   struct Air {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float opacity:TEXCOORD1;};
   Air flight(uint id:SV_VertexID){
    Air o=(Air)0;
    int drop=id/6;
    if(drop>=_SprayCount){o.pos=float4(-2,0,0,1);return o;}
    int start=7168+2*drop;
    float4 centre=_RainMarks.Load(int3(start&127,start>>7,0));
    float4 travel=_RainMarks.Load(int3((start+1)&127,start>>7,0));
    int k=id%6;
    float2 uv=float2(k==1||k==2||k==4,k==2||k==4||k==5)*2-1;
    float3 p=centre.xyz;
    float radius=max(centre.w,1.4*(94.-p.z)/(_View.y*_ScreenParams.y));
    float2 along=normalize(travel.xy+float2(.00001,0));
    p.xy+=radius*(float2(-along.y,along.x)*uv.x+along*uv.y);
    p-=travel.xyz*(.5-.5*uv.y);
    float d=94-p.z,z=(d-45)*.052;
    #if defined(UNITY_REVERSED_Z)
     z=d-z;
    #endif
    o.pos=float4(p.xy*float2(1/_View.x,_ProjectionParams.x)*_View.y,z,d);
    o.uv=uv;
    o.opacity=travel.w*saturate(centre.w/radius)*(1-_View.w);
    return o;
   }
   float4 spray(Air i):SV_Target{
    float a=1-smoothstep(.13,1,dot(i.uv,i.uv));
    float3 rgb=.18+.56*_SkyTint.rgb+.21*_KeyTint.rgb+_Weather.w*.33;
    return float4(lerp(rgb,dot(rgb,float3(.28,.62,.1)).xxx,_Emulsion.x),a*i.opacity);
   }
   ENDCG
  }
 }
}
