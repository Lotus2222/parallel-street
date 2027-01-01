Shader "Street/Inventory preview" {
 SubShader {
  Pass {
   Cull Off ZTest LEqual ZWrite On Blend Off
   CGPROGRAM
   #pragma target 3.5
   #pragma vertex portrait
   #pragma fragment finish
   #include "UnityCG.cginc"
   #include "Assets/Street/SidearmSurface.cginc"

   // All transforms, eye and studio lights are independent of the street
   // camera. Local position is in cm, including on the moving slide.
   float4x4 _Portrait;
   float _EyeDistance, _MaskFinish;
   struct InputVertex {float4 p:POSITION;float3 n:NORMAL;float4 tint:COLOR;float2 uv:TEXCOORD0;};
   struct Pixel {
      float4 pos:SV_POSITION;
      float3 normal:TEXCOORD0;
      float3 toEye:TEXCOORD1;
      float3 local:TEXCOORD2;
      float2 uv:TEXCOORD3;
      float4 tint:COLOR;
   };
   Pixel portrait(InputVertex v){
      Pixel o;
      float4 p=mul(unity_ObjectToWorld,v.p);
      o.pos=mul(_Portrait,p);
      o.normal=mul((float3x3)unity_ObjectToWorld,v.n);
      o.toEye=float3(0,0,_EyeDistance)-p.xyz;
      o.local=v.p.xyz;o.tint=v.tint;o.uv=v.uv;
      return o;
   }
   float fleck(float3 p){
      p=frac(p*.1231);
      p+=dot(p,p.zxy+31.7);
      return frac((p.x+p.z)*p.y);
   }
   float pitting(float3 p){
      float3 a=floor(p),f=frac(p);
      f=f*f*(3.-2.*f);
      float2 u=float2(1,0);
      return lerp(lerp(lerp(fleck(a),fleck(a+u.xyy),f.x),
                       lerp(fleck(a+u.yxy),fleck(a+u.xxy),f.x),f.y),
                  lerp(lerp(fleck(a+u.yyx),fleck(a+u.yyx+u.xyy),f.x),
                       lerp(fleck(a+u.yxx),fleck(a+1.),f.x),f.y),f.z);
   }
   // The respirator stores fabric, metal, enamel and glass in the vertex
   // alpha channel. Use the same wear coordinates as its in-hand material.
   float3 respirator(float4 ink,float3 p,float3 r,float edge,float3 light,float spec){
      float grain=fleck(floor(p*27.))-.5;
      float stain=pitting(p*.71),dirt=pitting(p*4.47),pit=pitting(p*13.6);
      float wear=stain*.47+dirt*.31+pit*.22+grain*.069;
      if(ink.a>.91){
         float haze=smoothstep(-.33,.52,r.y+.18*r.x+.048*dirt);
         float3 glass=lerp(float3(.039,.049,.051),float3(.251,.289,.285),haze);
         glass+=.081*smoothstep(.23,.86,r.y)*float3(1.,.86,.67);
         glass+=.128*pow(saturate(dot(r,normalize(float3(-.53,.51,.83)))),16.);
         float scuff=pitting(float3(1.7*p.x,53.*(p.y-.38*p.x),p.z));
         float score=smoothstep(.76,.95,scuff)*smoothstep(.36,.79,stain);
         glass=lerp(glass,float3(.31,.259,.181),.41*smoothstep(.42,.79,wear));
         // A narrow strip of reflected light catches both curved eyepieces.
         float strip=(1.-smoothstep(.034,.105,abs(r.y+.39*r.x-.325)))*smoothstep(.3,.82,r.z);
         return glass+.14*score+.035*grain+.132*edge+.034*(pit-.5)+strip*float3(.13,.17,.19);
      }
      float metal=step(.48,ink.a),enamel=step(.69,ink.a);
      float canvas=step(.24,ink.a)*(1.-metal);
      float threads=sin(67.*(p.x+.52*p.y))*sin(73.*(p.z-.86*p.y));
      float3 tint=ink.rgb*(1.+grain*.18+.19*(dirt-.5)+canvas*threads*.114);
      float oxidation=smoothstep(.596,.743,wear);
      float chips=smoothstep(.558,.605,wear)*(1.-oxidation);
      tint=lerp(tint,float3(.494,.447,.367),chips*enamel*.83);
      tint=lerp(tint,lerp(float3(.216,.105,.061),float3(.52,.251,.109),pit),metal*oxidation*.87);
      float rough=smoothstep(.44,.762,wear);
      float3 c=tint*light+spec*lerp(.052,.24,metal)*(1.-.87*rough)*float3(1.,.93,.77);
      c+=.078*metal*smoothstep(.21,.84,r.y)*(1.-rough);
      c+=float3(.138,.104,.064)*smoothstep(.55,.762,wear)*(1.-metal);
      return c;
   }
   half4 finish(Pixel i):SV_Target{
      float3 n=normalize(i.normal),v=normalize(i.toEye);
      if(dot(n,v)<0)n=-n;
      float3 r=reflect(-v,n),key=normalize(float3(-.55,.73,.65));
      float3 back=normalize(float3(.67,.44,-.49));
      float edge=pow(1.-saturate(dot(n,v)),3.);
      float3 warm=float3(1.,.907,.785),cool=float3(.62,.82,1.);
      float3 sky=float3(.45,.49,.56)+.24*saturate(n.y);
      float3 light=sky+.71*warm*saturate(dot(key,n))+.32*cool*saturate(dot(back,n));
      float shine=saturate(dot(n,normalize(key+v)));
      float3 c;
      if(_MaskFinish>.5)c=respirator(i.tint,i.local,r,edge,light,pow(shine,23.));
      else{
         float m=i.tint.a;
         float3 base=fieldFinish(i.tint.rgb,i.uv,i.local,m);
         c=base*light+m*(.34*pow(shine,52.)+.095*max(0.,n.y));
         c=burnish(c,base,i.local,n,r,sky,warm,sky,m,0.);
      }
      c+=cool*(.11*edge+.23*pow(saturate(dot(r,back)),21.));
      return half4(c,1.);
   }
   ENDCG
  }
 }
}
