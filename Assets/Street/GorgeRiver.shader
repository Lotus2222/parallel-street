Shader "Lane/GorgeRiver"{
 Properties {
  [HideInInspector] _GorgeView("Reservoir mirror",2D)="black"{}
  [HideInInspector] _GorgeReady("Mirror active",Float)=0
 }
 SubShader{
  Tags{"Queue"="Transparent-80" "RenderType"="Transparent"}
  Blend SrcAlpha OneMinusSrcAlpha
  ZWrite Off Cull Off
  Pass{
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct Reservoir {float4 pos:SV_POSITION;float4 screen:TEXCOORD0;float3 p:TEXCOORD1;};
   Reservoir vert(float4 vertex:POSITION){
    Reservoir o;o.pos=UnityObjectToClipPos(vertex);
    o.p=mul(unity_ObjectToWorld,vertex).xyz;o.screen=ComputeScreenPos(o.pos);return o;
   }
   UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
   sampler2D _GorgeView,_FellCragN;
   float _GorgeReady;
   float hashWater(float2 p){
       float3 q=frac(p.xyx*float3(.1131,.1019,.1063)); q+=dot(q,q.yzx+19.19);
       return frac((q.x+q.y)*q.z);
   }
   float wavelet(float2 p){
       float2 g=floor(p),f=frac(p);
       f=f*f*(3.-2.*f);
       float k=lerp(lerp(hashWater(g),hashWater(g+float2(1,0)),f.x),
           lerp(hashWater(g+float2(0,1)),hashWater(g+1.),f.x),f.y)-.5;
       return k*(1.-smoothstep(.24,1.07,length(fwidth(p))));
   }
   float4 frag(Reservoir i):SV_Target{
    float3 p=i.p,v=_WorldSpaceCameraPos-p;
    float d=length(v);v/=d;
    float t=_Time.y;
    float2 uv=i.screen.xy/i.screen.w;
    float scene=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));
    float path=max(0.,scene-i.screen.w)*d/max(.01,i.screen.w);
    float2 q=p.xz+float2(t*.093,t*.013);
    float2 flow=float2(wavelet(q*.346),wavelet(q*.171+5.7));
    float slick=wavelet(q*float2(.063,.235)+flow*.21);
    float longWave=wavelet(q*float2(.207,.81)+flow*.61-float2(.006,.079)*t);
    float2 waveCoord=q+flow*.193+longWave*.143;
    float s1=wavelet(float2(.908*waveCoord.x+waveCoord.y*.48,waveCoord.y*3.62-.699*waveCoord.x)+t*float2(.121,.412));
    float s2=wavelet(float2(-1.83*waveCoord.x+.31*waveCoord.y,6.31*waveCoord.y+.881*waveCoord.x)-t*float2(.078,.696));
    float fine=wavelet(waveCoord*float2(3.67,14.9)+t*.73);
    float broad=wavelet(q*float2(.054,.191)+float2(slick*.29,t*.023));
    float2 ripple=tex2D(_FellCragN,q*float2(.338,.59)+.12*flow-.029*t).rg-.5;
    float chop=(s1+.72*s2+fine*.44+ripple.y*1.28)*(.734-.94*slick);
    float2 gravel=tex2D(_FellCragN,q*float2(.067,.217)-float2(.019,.007)*t).rg-.5;
    float2 swell=tex2D(_FellCragN,q.yx*float2(.264,.128)+.021*t).rg-.5;
    float2 tiny=tex2D(_FellCragN,q*float2(.636,1.373)+flow*.29+.113*t).rg-.5;
    float2 grain=gravel*.976+swell*.715+tiny*.498;
    float2 move=float2(.014*ripple.x+.0077*s1+.0024*longWave,.053*chop+.014*longWave+.004*broad);
    move*=.362+.55*smoothstep(0.,16.,d);
    move+=grain*float2(.094,.135);
    float fogLine=smoothstep(28.,210.,d);
    float3 refl=tex2Dlod(_GorgeView,float4(clamp(uv+move,.001,.999),0,lerp(1.04,.295,fogLine))).rgb;
    float3 body=lerp(float3(.386,.421,.351),float3(.605,.631,.557),saturate(.542+broad*.345+slick*.253));
    float grazing=pow(1.-saturate(v.y),3.);
    float mirror=.171+.284*grazing-.044*slick;
    float3 fallback=lerp(float3(.721,.773,.739),float3(.434,.519,.465),grazing);
    float3 col=lerp(body,lerp(fallback,refl*float3(.93,.974,.926),_GorgeReady),mirror);
    float reflection=smoothstep(.014,.494,chop+.34*longWave+.16*broad);
    col+=chop*.036+longWave*.041+reflection*float3(.038,.044,.039);
    col+=grain.y*.154+grain.x*.097+.028*smoothstep(.121,.307,grain.y);
    col+=float3(.031,.033,.032)*saturate(.28+slick+grazing*.21);
    col*=.826+.174*smoothstep(.0,1.14,path);
    col+=float3(.136,.127,.107)*(1.-smoothstep(.004,.062,path))*(.58+.54*s1);
    col=lerp(col,float3(.714,.755,.679),smoothstep(34.,248.,d)*.328);
    float opacity=1.-.766*exp2(-path*1.88);
    return float4(col,lerp(opacity,1.,smoothstep(6.,17.,d)));
   }
   ENDCG
  }
 }
}
