Shader "Lane/Acqua" {
 SubShader {
  Tags { "Queue"="Transparent-10" "RenderType"="Transparent" "DisableBatching"="True" "IgnoreProjector"="True" }
  Pass {
   Cull Off ZWrite Off ZTest LEqual
   Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #include "UnityCG.cginc"
   float _BelowStreet,_CourtLevel;
   struct a2v {
    float4 vertex:POSITION;
    float4 corner:TEXCOORD0;
    float4 motion:TEXCOORD1;
    float2 param:TEXCOORD2;
   };
   struct v2f {
    float4 pos:SV_POSITION;
    float4 drop:TEXCOORD0;
    float4 wave:TEXCOORD1;
    float height:TEXCOORD2;
   };
   v2f vert(a2v v){
    v2f o;
    float style=v.corner.w,seed=v.param.x;
    float duration=v.motion.w;
    float unit=style<1.5?v.corner.y:frac(_Time.y/duration+seed);
    float t=unit*duration;
    float3 local=v.vertex.xyz+v.motion.xyz*t;
    local.y-=4.905*t*t;
    // A slow pressure variation travels with the emitted parcel. Fit it to
    // the endpoints so the stream still arrives inside the same foam ring.
    float issued=_Time.y-t;
    float pulse=.63*sin(3.29*issued)+.37*sin(6.46*issued+seed*3.72);
    float arch=4.*unit*(1.-unit);
    float crown=step(3.56,v.motion.y)*(1.-smoothstep(1.02,1.72,length(v.motion.xz)));
    float crest=arch*crown;
    local.y+=arch*pulse*min(.039,.0019*v.motion.y*v.motion.y);
    local.y+=crest*(.147*pulse+.114*sin(seed*19.57+issued*7.33));
    local.x+=crest*(.109*pulse+.074*sin(2.41*issued+12.3*seed));
    local.z+=crest*.083*cos(4.67*issued+13.4*seed);
    float3 pos=mul(unity_ObjectToWorld,float4(local,1.)).xyz;
    float3 dir=mul((float3x3)unity_ObjectToWorld,v.motion.xyz-float3(0.,9.81*t,0.));
    float3 axis=normalize(_WorldSpaceCameraPos-pos);
    float3 right=UNITY_MATRIX_V[0].xyz;
    float3 top=UNITY_MATRIX_V[1].xyz;
    float width=v.corner.z;
    float opacity=v.param.y;
    float travelling=t-_Time.y;
    float phase=seed*17.+travelling*(1.+.062*seed);
    if(style<1.5){
     // Vary the cross-section with flow speed. Perturbations travel from
     // nozzle to pool, with fine strands separating on the downward leg.
     float3 ortho=normalize(cross(axis,dir)+right*.0001);
     float noise=.63*sin(phase*39.)+.23*sin(phase*93.)+.14*cos(phase*134.);
     float flow=clamp(sqrt((.5+length(v.motion.xyz))/(.5+length(dir))),.53,1.52);
     float spread=smoothstep(.08,.96,unit);
     float x=noise*spread*(style<.5?.72:1.67);
     width*=flow*(1.+noise*.23+spread*.206);
     pos+=ortho*width*(v.corner.x+x);
     opacity*=lerp(1.,.57,spread);
     // The tip of the central plume breaks up before falling back.
     opacity*=1.-crown*smoothstep(.219,.49,unit)*(.796+.164*noise);
    }else{
     float2 delta=float2(dot(dir,right),dot(dir,top));
     float2 up=delta*rsqrt(.0001+dot(delta,delta));
     float3 lengthAxis=up.x*right+up.y*top;
     float3 across=up.y*right-up.x*top;
     float stretch=1.12+min(2.63,length(delta)*.326);
     if(style>3.5){across=right;lengthAxis=top;stretch=.61;}
     pos+=width*(across*v.corner.x+lengthAxis*v.corner.y*stretch);
     opacity*=smoothstep(0.,.057,unit)*(1.-smoothstep(.857,1.,unit));
     if(style<2.5)opacity*=smoothstep(.09,.625,unit)*(1.+.32*crest);
    }
    o.height=pos.y;
    o.pos=UnityWorldToClipPos(pos);
    o.drop=float4(v.corner.xy,style,unit);
    o.wave=float4(phase,seed,opacity,saturate(.5+.5*dot(axis,normalize(float3(-.682,.62,.44)))));
    return o;
   }
   float4 frag(v2f i):SV_Target {
    if(_BelowStreet>5.5)clip(i.height-_CourtLevel);
    float kind=i.drop.z,t=i.drop.w;
    float x=i.drop.x,phase=i.wave.x;
    float3 sun=float3(1.,.974,.874);
    float3 sky=float3(.794,.896,.931);
    float a=i.wave.z;
    if(kind>1.5){
     float q=saturate(1.-dot(i.drop.xy,i.drop.xy));
     float glint=saturate(.534+.49*sin(t*19.+i.wave.y*713.));
     return float4(lerp(sky,sun,.18+glint*.82),a*q*q*(kind>3.5?1.:1.4));
    }
    float flecks=.494+.21*cos(phase*89.+x*3.)+.158*sin(phase*137.-x*6.)+.135*cos(phase*57.+x*8.);
    float edge=pow(abs(x),2.);
    float air=smoothstep(.23,.98,t);
    float strip=smoothstep(.29,.87,flecks+edge*.22+air*.14);
    float glint=pow(saturate(1.-abs(x-.39-.247*sin(phase*61.))),6.);
    float3 clear=lerp(float3(.201,.341,.349),sky,.26+.65*edge);
    float3 reflected=lerp(sky,sun,i.wave.w*.64);
    float3 water=lerp(clear,reflected,saturate(.201+strip*.653+air*.46))+.32*glint*sun;
    a*=(.391+.502*strip+.229*glint)*(1.-smoothstep(.57,1.02,abs(x)));
    if(kind>.5)a*=smoothstep(.044,.501,flecks+.194-.23*air);
    return float4(water,a);
   }
   ENDCG
  }
 }
}
