Shader "Street/Impact scar" {
 SubShader {
 Tags { "Queue"="Transparent-70" "RenderType"="Transparent" "DisableBatching"="True" }
 Pass {
  Tags { "LightMode"="ForwardBase" }
  Offset -0.5,-1
  ZWrite Off Cull Off
  Blend SrcAlpha OneMinusSrcAlpha
  CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  #include "Lighting.cginc"
  float _Age,_Film,_Kind,_Seed;
  float3 _StreetSky;
  struct Out { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 p:TEXCOORD1; };
  Out vert(float4 vertex:POSITION,float2 uv:TEXCOORD0){
    Out o;o.pos=UnityObjectToClipPos(vertex);o.uv=uv;
    o.p=mul(unity_ObjectToWorld,vertex).xyz;
    return o;
  }
  float hash(float2 p){
    float3 q=frac(p.xyx*float3(.1031,.1030,.0973)+_Seed);
    q+=dot(q,q.zxy+31.17);
    return frac((q.x+q.y)*q.z);
  }
  float noise(float2 p){
    float2 i=floor(p),t=frac(p);t=t*t*(3.-2.*t);
    return lerp(lerp(hash(i),hash(i+float2(1,0)),t.x),
                lerp(hash(i+float2(0,1)),hash(i+1.),t.x),t.y);
  }
  float fall(float d,float r,float aa){
    return 1.-smoothstep(r-aa,r+aa,d);
  }
  // Crack paths change heading abruptly at fracture points. The offsets
  // are lengths, not angles, so the tips do not flare into waves.
  float kink(float id,float t){
    float k=floor(t);
    return lerp(hash(float2(id,k)),hash(float2(id,k+1.)),frac(t))-.5;
  }
  float2 fissures(float2 uv,float r,float aa){
    float phase=(atan2(uv.y,uv.x+.00001)*.15915494+.5)*11.;
    float id=floor(phase);
    float rnd=hash(float2(id,33)),side=hash(float2(id,26))-.5;
    float bend=(.175*kink(id,r*1.67)+.043*kink(id,r*5.1))*saturate(r);
    float x=(frac(phase)-.5-.45*side)*.5712*r-bend;
    float fork=r-.73-2.09*hash(float2(id,23));
    float branch=abs(x+sign(side)*fork*(.26+.16*rnd)+.15*kink(id+17.,r*2.4)*saturate(fork*3.));
    branch+=step(fork,0.)+step(1.18+rnd,fork)+step(.74,rnd);
    float band=r-1.34-1.06*kink(19.,phase)-.18*kink(18.,phase*3.);
    float seam=min(abs(x),min(branch,abs(band)+step(.72,rnd)));
    float spread=fall(r,1.84+4.78*rnd,.47)*smoothstep(.29,.76,r);
    float core=fall(seam,.016+.052*exp(-r),aa);
    float edge=fall(seam,.048+.024*exp(-r),aa)-core;
    return float2(core,edge)*spread*min(1.,.083/aa);
  }
  float4 frag(Out i):SV_Target{
    float2 p=i.uv;
    float r=length(p),aa=max(.003,.55*max(fwidth(p.x),fwidth(p.y)));
    float3 n=UnityObjectToWorldNormal(float3(0,0,1));
    float3 eye=normalize(_WorldSpaceCameraPos-i.p);
    clip(dot(eye,n)-.001);
    float3 light=normalize(_WorldSpaceLightPos0.xyz+float3(.0002,.001,.0003));
    float3 sky=.28+.41*_StreetSky+.27*_LightColor0.rgb*saturate(.36+.64*dot(light,n));
    if(_Kind>4.5){
        float d=_Age/.46;
        float t=r-.98*sqrt(d)+.024*noise(p*14.);
        float ripple=fall(abs(t),.016,aa)+.58*fall(abs(t+.13),.022,aa);
        float fade=(1.-d)*smoothstep(.01,.09,d);
        return float4(lerp(float3(.71,.87,1.),_StreetSky,.3),ripple*fade);
    }
    bool glass=abs(_Kind-2.)<.25,metal=abs(_Kind-1.)<.25;
    bool wood=abs(_Kind-3.)<.25,soil=_Kind>3.5;
    float2 q=wood?p*float2(1.,.68):p;
    float jag=noise(q*float2(wood?22.:5.,wood?2.:5.));
    float grit=noise(q*21.);
    float grain=hash(floor(q*58.));
    float fracture=(jag-.5)*.54+(grit-.5)*.23+(noise(q*2.)-.5)*.47;
    float d=length(q)+fracture*(metal?.34:wood?1.:.39+.61*smoothstep(.32,.91,r));
    float inside=fall(d,metal?.47:soil?.39:glass?.42:.325,aa+.04);
    float cut=fall(d,.80,aa+.036);
    float dust=fall(d,1.16,.31+aa);
    // Inward-facing facets on the near wall of the cavity. The exposed
    // rim and the deep side reverse as the sun changes relative to the hit.
    float2 axis=q/max(.002,length(q));
    float3 tangent=mul((float3x3)unity_ObjectToWorld,float3(axis,0));
    float3 chipped=normalize(n*.54-tangent+.38*float3(grit-.5,jag-.5,grain-.5));
    float facet=saturate(.46+.44*dot(chipped,light)+.29*chipped.y);
    float sparkle=pow(saturate(dot(normalize(light+eye),chipped)),metal?19.:9.);
    float3 pigment=wood?float3(.77,.49,.25):soil?float3(.37,.25,.167):
                   glass?float3(.70,.88,1.):metal?float3(.72,.75,.80):float3(.78,.74,.68);
    float3 shell=pigment*(sky+.09)*(.39+.85*facet)*(.79+.32*grit+.16*grain);
    float3 dark=float3(.022,.017,.016)+_StreetSky*.014;
    float3 color=lerp(dark*.9,shell,cut);
    float alpha=dust*(metal?.24:.36)+cut*.64+inside*.4;
    if(glass){
        float2 lines=fissures(p,r,aa);
        float3 reflection=lerp(float3(.72,.86,.97),1.,grain*.55);
        float3 split=lerp(float3(.037,.052,.079),reflection,lines.x/max(.01,lines.x+lines.y));
        color=lerp(split,reflection*(.44+.38*grit+.14*facet),cut);
        alpha=max(lines.x*.87+lines.y*.64,cut*.89+inside*.15);
    }else if(metal){
        float lip=fall(d,.95,aa+.07)-fall(d,.62,aa+.06);
        color*=.81;
        color+=lip*(.065+.32*facet+.23*sparkle)*float3(.82,.87,.94);
        alpha=max(alpha,lip*.94);
    }else if(!soil){
        float edge=fall(d,.98,aa+.015)-cut;
        float fleck=edge*smoothstep(.45,.69,grit+.15*grain);
        color=lerp(color,shell*1.15,fleck);
        alpha+=fleck*.8;
    }
    color=lerp(color,dark*(.7+grit*.59),inside);
    alpha=max(alpha,inside);
    color=lerp(color,dot(color,float3(.28,.60,.12)).xxx,_Film);
    return float4(color,saturate(alpha));
  }
  ENDCG
 }
 }
}
