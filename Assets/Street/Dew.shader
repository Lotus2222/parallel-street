Shader "Lane/Dew"{
 SubShader{
  Tags{"Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True"}
  GrabPass{"_LakeThrough"}
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass{
   CGPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _LakeThrough;
   // A property block on the single glass panel carries strength and time.
   // Noise is indexed by the phosphor grid, independent of camera movement.
   float4 _ChannelLoss;
   float grain(float2 pixel,float tick){
    float3 q=frac(float3(pixel,tick)*float3(.1031,.11369,.13787));
    q+=dot(q,q.yzx+33.33);
    return frac((q.x+q.y)*q.z);
   }
   float4 detuned(float3 pos,float3 sky,float fres,float shine,float4 pane){
    float2 uv=(pos.xy-float2(0.,.879))/float2(1.407,.96)+.5;
    float t=_ChannelLoss.y,loss=_ChannelLoss.x;
    float2 px=uv*float2(226.,148.);
    float tick=floor(t*23.);
    float scanRow=floor(px.y);
    float row=grain(float2(scanRow,23.),floor(t*13.));
    float sync=frac(uv.y+t*.231+sin(t*.86)*.099);
    float band=1.-smoothstep(.012,.19,abs(sync-.51));
    float2 cell=floor(px+float2(10.*band*row,0));
    float speck=grain(cell,tick);
    float strength=saturate(loss*(.79+.45*band)+smoothstep(.79,.99,row)*loss*.47);
    float scour=smoothstep(.05,.65,strength);
    float cover=saturate(.48*scour+strength*.68);
    float seam=.92+.08*cos(px.y*6.28318);
    float light=(.074+.69*speck*speck+.085*row+.089*band)*seam;
    float3 phosphor=light*float3(.84,.966,1.04)+float3(.016,.029,.047);
    float3 image=phosphor+sky*(.038+.26*fres)+.67*shine;
    return float4(lerp(pane.rgb,image,scour),lerp(pane.a,1.,cover));
   }
   struct mesh{float4 vertex:POSITION;float3 normal:NORMAL;float4 c:COLOR;float2 kind:TEXCOORD0;};
   struct screen{float4 pos:SV_POSITION;float3 wp:TEXCOORD0;float3 n:TEXCOORD1;float2 kind:TEXCOORD2;float4 uv:TEXCOORD3;float4 c:COLOR;};
   screen vert(mesh i){
    screen o;
    o.wp=mul(unity_ObjectToWorld,i.vertex).xyz;
    o.pos=UnityObjectToClipPos(i.vertex);
    o.uv=ComputeGrabScreenPos(o.pos);o.c=i.c;o.kind=i.kind;
    o.n=UnityObjectToWorldNormal(i.normal);
    if(i.kind.x>112.5){
     o.n=i.normal;
     o.wp+=mul(float3(i.normal.xy,0),(float3x3)UNITY_MATRIX_V)*i.kind.y;
     o.pos=mul(UNITY_MATRIX_VP,float4(o.wp,1));
    }
    return o;
   }
   float4 frag(screen i):SV_Target{
    float3 N=normalize(i.n),V=normalize(_WorldSpaceCameraPos-i.wp);
    if(i.kind.x>112.5){
     float flash=pow(saturate(.5+.5*cos(_Time.y*2.4+i.c.r*44.)),6.);
     float2 q=i.n.xy;
     float shape=length(q)*1.52+max(0.,abs(q.x*q.y)*37.);
     float opacity=.96*exp(-shape*shape)+.179*exp(-6.2*dot(q,q));
     return float4(.933,1.,1.,(.119+.872*flash)*opacity);
    }
    float3 R=reflect(-V,N);
    float fres=pow(1.-abs(dot(N,V)),2.4);
    float3 pane=i.c.rgb;
    float3 sky=lerp(float3(.815,.994,1.),float3(.019,.478,1.),smoothstep(.059,.672,R.y));
    float3 env=lerp(float3(.412,.866,.136),sky,smoothstep(-.027,.047,R.y));
    float shine=pow(saturate(dot(R,normalize(float3(-.641,1.,-.43)))),89.);
    if(i.kind.x<110.5){
     float4 glass=float4(pane*(.81+.192*N.y)+sky*(.14+.352*fres)+shine,.127+.22*fres+.266*shine);
     if(_ChannelLoss.x>.001){
      float3 local=mul(unity_WorldToObject,float4(i.wp,1.)).xyz;
      return detuned(local,sky,fres,shine,glass);
     }
     return glass;
    }
    clip(dot(N,V));
    float3 eyeN=mul((float3x3)UNITY_MATRIX_V,N);
    float2 rel=eyeN.xy;
    float2 uv=i.uv.xy/i.uv.w;
    #if UNITY_UV_STARTS_AT_TOP
      rel.y=-rel.y;
    #endif
    float3 transmitted=tex2D(_LakeThrough,clamp(uv-rel*(.002+.011*fres),.002,.998)).rgb;
    float rim=pow(1.-saturate(dot(N,V)),1.19);
    float3 pearl=.5+.5*cos(13.6*rim-4.*N.y+float3(.4,2.3,4.5));
    float2 xy=eyeN.xy;
    float top=length((xy-float2(-.241,.579))*float2(1.64,3.92));
    float catchLight=pow(saturate(1.-top),.9)*.925;
    catchLight+=.811*pow(saturate(dot(eyeN,normalize(float3(-.53,.73,.483)))),176.);
    catchLight+=.72*pow(saturate(dot(eyeN,normalize(float3(.42,-.812,.396)))),67.);
    float rimLine=smoothstep(.82,.948,1.-abs(dot(N,V)));
    float3 color=lerp(transmitted,env,.118+rim*.665);
    color=lerp(color,pane,.052+rim*.147);
    color+=float3(.081,.235,.254)*smoothstep(.116,.913,-eyeN.y);
    color+=.268*rim*pearl+.346*rimLine+catchLight+.672*shine;
    return float4(color,1.);
   }
   ENDCG
  }
 }
}
