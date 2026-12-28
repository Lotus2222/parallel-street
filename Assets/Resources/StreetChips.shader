Shader "Street/Impact chips" {
 SubShader {
 Tags { "Queue"="Transparent+2" "RenderType"="Transparent" "DisableBatching"="True" }
 Pass {
  Cull Off ZWrite Off
  Blend SrcAlpha OneMinusSrcAlpha
  CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"
  float _Age,_Kind,_Seed,_Film;
  float3 _StreetSky;
  struct Input {
    float4 vertex:POSITION;
    float2 uv:TEXCOORD0;
    float3 velocity:TEXCOORD1;
    float4 chip:TEXCOORD2;
  };
  struct Out {
    float4 pos:SV_POSITION;
    float2 uv:TEXCOORD0;
    float4 chip:TEXCOORD1;
  };
  Out vert(Input v){
    Out o;
    float life=v.chip.x,width=v.chip.y,kind=v.chip.z,key=v.chip.w;
    bool dust=kind<.5,spark=abs(kind-2.)<.5;
    float t=saturate(_Age/life);
    float travel=dust?_Age*(1.-.54*t):_Age;
    float3 velocity=mul((float3x3)unity_ObjectToWorld,v.velocity);
    float3 pos=mul(unity_ObjectToWorld,v.vertex).xyz+velocity*travel;
    pos.y+=(dust?.68:-4.91)*_Age*_Age;
    float3 right=UNITY_MATRIX_V[0].xyz;
    float3 up=UNITY_MATRIX_V[1].xyz;
    float3 across=right,along=up;
    float stretch=1.;
    if(spark){
        float2 speed=float2(dot(velocity,right),dot(velocity,up));
        float2 dir=normalize(speed+float2(.00001,.00002));
        along=dir.x*right+dir.y*up;
        across=dir.y*right-dir.x*up;
        stretch=clamp(length(speed)*.006/width,1.1,13.);
    }else if(!dust){
        float a=key*6.28+_Age*(key>.5?22.:-19.);
        across=cos(a)*right+sin(a)*up;
        along=cos(a)*up-sin(a)*right;
        stretch=kind>4.5?3.2:.74+key*.97;
    }
    width*=dust?.38+1.34*sqrt(t):1.-t*t;
    pos+=width*(v.uv.x*across+v.uv.y*along*stretch);
    o.pos=UnityWorldToClipPos(pos);
    o.uv=v.uv;
    o.chip=float4(t,kind,key,cos(33.*_Age+key*16.));
    return o;
  }
  float grain(float2 p){
    float3 q=frac(p.xyx*float3(.1031,.1030,.0973)+_Seed);
    q+=dot(q,q.zxy+31.17);
    return frac((q.x+q.y)*q.z);
  }
  float4 frag(Out i):SV_Target{
    float2 p=i.uv;float t=i.chip.x,kind=i.chip.y,key=i.chip.z;
    float3 dust=_Kind>3.5?float3(.42,.34,.22):_Kind>2.5?float3(.71,.49,.28):float3(.72,.70,.65);
    float3 color;
    float alpha;
    if(kind<.5){
        float r=length(p);
        float cloud=.68+.13*sin(6.*p.x+18.*key)*cos(7.*p.y)+grain(floor(p*25.))*.19;
        alpha=cloud*(1.-smoothstep(.04,1.,r))*.31*(1.-t)*(1.-t);
        color=dust*(.42+.65*_StreetSky);
    }else if(abs(kind-2.)<.5){
        float tail=saturate(.57+.6*p.y);
        alpha=(1.-abs(p.x))*tail*(1.-t*t);
        color=float3(1.34,.51,.10)+float3(.38,.68,.69)*tail*tail;
    }else{
        float facet=abs(i.chip.w);
        float shape=max(abs(p.x*(.81+.45*key)+p.y*.36)+p.y*.24,abs(p.y)+.38*abs(p.x));
        alpha=(1.-smoothstep(.65,.96,shape))*(1.-t*t);
        color=dust*(.42+.65*_StreetSky)*(.31+.69*facet);
        if(kind>2.5&&kind<4.5){
            float shine=pow(facet,12.);
            color=lerp(_StreetSky,float3(.76,.90,1.),.49)+shine*.59;
            float shard=abs(p.x+.13*p.y)+.54*p.y;
            alpha*=(.54+.46*shine)*(1.-smoothstep(.54,.67,shard));
        }
    }
    color=lerp(color,dot(color,float3(.28,.6,.12)).xxx,_Film);
    return float4(color,alpha);
  }
  ENDCG
 }
 }
}
