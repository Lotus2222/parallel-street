Shader "Lane/Expressionism" {
 Properties { _Cuts("Painted shadows",2D)="white"{} }
 SubShader{
  Tags{"Queue"="Geometry" "RenderType"="Opaque" "DisableBatching"="True"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  ENDCG
  Pass{
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.0
   struct In{float4 vertex:POSITION;float3 normal:NORMAL;float4 paint:COLOR;float2 kind:TEXCOORD0;};
   struct Out{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 c:COLOR;float kind:TEXCOORD2;};
   Out vert(In i){
     Out o;o.pos=UnityObjectToClipPos(i.vertex);o.p=mul(unity_ObjectToWorld,i.vertex).xyz;
     o.n=UnityObjectToWorldNormal(i.normal);o.kind=i.kind.x;o.c=i.paint;return o;
   }
   sampler2D _Cuts;
   float speck(float2 p){
     float3 a=frac(p.xyx*float3(.1354,.1046,.1237));a+=dot(a,a.yzx+19.31);
     return frac((a.x+a.y)*a.z);
   }
   float crayon(float2 p){
     float2 a=floor(p),f=frac(p);f=f*f*(3.-2.*f);
     return lerp(lerp(speck(a),speck(a+float2(1,0)),f.x),
         lerp(speck(a+float2(0,1)),speck(a+1.),f.x),f.y)-.5;
   }
   float4 frag(Out i):SV_Target{
     float3 p=i.p;
     int k=int(i.kind+.01);
     float3 N=normalize(i.n);
     float3 ray=p-_WorldSpaceCameraPos;
     if(dot(N,ray)>0.)N=-N;
     float d=length(ray);
     bool road=(k==0||k==1)&&abs(p.y+.072*p.z)<.135;
     float2 uv=(road||abs(N.y)>.71)?p.xz:float2(abs(N.x)>.68?p.z:p.x,p.y);
     float2 q=float2(uv.x+.363*uv.y,uv.y-.37*uv.x);
     float rnd=crayon(q*.85), blot=crayon(uv*4.44);
     float2 grit=abs(fwidth(uv));
     float grain=1.-smoothstep(.005,.04,max(grit.x,grit.y));
     float chalk=crayon(q*float2(21.,1.84)+.16*blot);
     float scuff=crayon(float2(uv.x-.413*uv.y,uv.y+.53*uv.x)*float2(2.6,32.));
     float bristle=crayon(q*float2(160.,4.3)+.7*rnd);
     float scratch=smoothstep(.26,.45,bristle+.158*chalk);
     float paper=crayon(uv*231.);
     float f=.109*rnd+.073*blot+.078*chalk+.049*scuff;
     f+=grain*(.068*bristle+.089*scratch+.115*paper);
     float3 c=i.c.rgb;
     float lum=dot(c,float3(.259,.637,.104));
     float3 black=float3(.049,.048,.087);
     float3 lit=float3(.986,.845,.573);
     if(road||k==706){
       float2 g=p.xz+.019*blot+.004*bristle*grain;
       float mask=tex2D(_Cuts,(g+float2(6,16))/float2(12.,70.)).r;
       if(k==706)mask=lum;
       float2 slab=float2(1.61*g.x+.419*g.y,2.08*g.y+.414*abs(g.x)+.16*sin(g.y*2.47+g.x));
       slab.x+=floor(slab.y)*.54;
       float2 margin=abs(frac(slab)-.5);
       float joint=smoothstep(.436,.497,max(margin.x,margin.y));
       float v=mask+.126*(speck(floor(slab))-.5)-.152*joint*(1.-smoothstep(7.,19.,d));
       c=lerp(black,float3(.794,.753,.647),saturate(v));
       c+=float3(.095,.044,-.031)*saturate((v-.46)*2.);
       f+=.054*scuff;
     }else if(k==3||k==705){
       c+=float3(.11,.075,.023)*(rnd+chalk*.36);
       f*=.46;
     }else if(k==703){
       float2 l=float2(4.2*q.x,4.7*q.y);
       l.x+=.5*floor(l.y);
       f+=(speck(floor(l))-.5)*.074;
       f+=.06*smoothstep(.65,.92,frac(l.y))*(1.-smoothstep(10.,27.,d));
     }else if(k==702||k==707){
       f*=.66;
       c*=.82+.26*abs(dot(N,normalize(float3(-.52,.88,.42))));
     }else if(k==701){
       c*=.84+.17*abs(N.x)+.11*max(0.,-N.z);
       f+=.043*chalk;
     }else if(k<700){
       // The original anchors keep their pigments and relief.
       c*=.86+.28*dot(N,normalize(float3(-.54,.75,-.33)));
       f*=.39;
     }
     float value=dot(c,float3(.259,.637,.104));
     c+=f*float3(1.,.939,.873)*(.39+.61*smoothstep(.03,.36,value));
     if(k==709)c=lerp(c,i.c.rgb,.8);
     float distant=smoothstep(21.,138.,d);
     c=lerp(c,float3(.375,.351,.428),distant*.64);
     if(k==705)c*=Fixture(p);
     return float4(saturate(c),1.);
   }
   ENDCG
  }
  Pass{
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   struct Out{V2F_SHADOW_CASTER;float3 p:TEXCOORD1;};
   Out vert(appdata_base v){Out o;o.p=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(Out i):SV_Target{SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
