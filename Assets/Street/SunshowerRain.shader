Shader "Lane/SunshowerRain"{
 SubShader{
  Tags{"Queue"="Transparent+18" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass{
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   #define SS_SHADOW_MAP
   #include "ShowerCommon.cginc"
   struct Input{float4 vertex:POSITION;float2 data:TEXCOORD0;};
   struct Out{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 col:COLOR;};
   Out vert(Input v){
     Out o;
     int id=(int)v.data.x,kind=id>>2,j=id&3;
     float2 uv=float2(j==0||j==3?-1:1,j<2?0:1);
     float3 p=v.vertex.xyz;
     float t=_Time.y,r=v.data.y;
     float width=.004,len=.164,alpha=.65;
     float3 vel=float3(.07,-1.,.032);
     if(kind==0){
        float span=r<.42?18.:51.;
        float2 org=_WorldSpaceCameraPos.xz;
        p.xz=org+(frac(p.xz-org/span)-.5)*span;
        float age=frac(p.y+t*(.44+.216*r));
        p.y=16.-age*16.-p.z*.072;
        p.xz+=vel.xz*(16.*age-8.);
        float height=p.y+p.z*.072;
        float d=distance(p,_WorldSpaceCameraPos);
        float size=frac(r*539.17);
        len=(.154+.24*size)*(.943+smoothstep(0.,12.,d)*.54);
        width=clamp((.00072+.00069*size)*d,.0019,.023);
        alpha=(.317+r*.247)*smoothstep(.463,1.12,d)*(1.-smoothstep(span*.374,span*.5,d));
        alpha*=smoothstep(.0,.15,height)*(1.-smoothstep(13.,16.,height));
     }else if(kind<=2){
        float h=max(.1,p.y+p.z*.072);
        float age=frac(t*(kind==1?1.62+r*.46:.462+r*.63)+r*113.);
        p.y-=h*age*age;
        p.x+=.084*age*age;
        width=kind==1?.0058:.0069;
        len=kind==1?.34+h*age*.24:.061+.239*age;
        vel.x=.012;vel.z=.008;
        alpha=kind==1?.79:.93;
     }else{
        float age=frac(t*(2.6+r*1.37)+r*231.);
        p.y+=age*(1.-age)*.226;
        p.xz+=float2(sin(r*154.),cos(r*154.))*age*.099;
        vel=float3(.48*sin(r*154.),1.-2.*age,.48*cos(r*154.));
        width=.0054;len=.036;alpha=(1.-age)*.73;
     }
     float3 toEye=_WorldSpaceCameraPos-p;
     float exposed=ssOpen(p);
     float pulse=pow(saturate(cos(t*27.+r*183.+p.y*2.31)),44.)*exposed;
     float3 color=lerp(float3(.76,.891,1.),float3(1.,.969,.753),exposed)+pulse*float3(.86,.533,.218);
     p+=normalize(cross(toEye,vel)+.00001)*uv.x*width*(1.+pulse*.51)+vel*len*uv.y;
     o.pos=mul(UNITY_MATRIX_VP,float4(p,1));
     o.uv=uv;
     o.col=float4(color,saturate(alpha*(.7+.5*exposed+1.97*pulse)));
     return o;
   }
   float4 frag(Out i):SV_Target{
      float a=(1.-abs(i.uv.x))*(1.-abs(i.uv.y-.5)*1.6);
      return float4(i.col.rgb,i.col.a*a);
   }
   ENDCG
  }
 }
}
