Shader "Lane/FellVeil"{
 SubShader{
  Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass{
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   float4 _FellWeather;
   struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 data:TEXCOORD1;float3 world:TEXCOORD2;};
   float h(float2 s){float3 p=frac(s.xyx*.1031);p+=dot(p,p.yzx+33.33);return frac((p.x+p.y)*p.z);}
   float n(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3.-2.*f);
    return lerp(lerp(h(i),h(i+float2(1,0)),f.x),lerp(h(i+float2(0,1)),h(i+1),f.x),f.y);
   }
   v2f vert(float4 p:POSITION,float3 normal:NORMAL,float2 k:TEXCOORD0){
    v2f o;
    float3 eye=_WorldSpaceCameraPos;
    float t=_FellWeather.x,storm=_FellWeather.y,s=k.y;
    float3 right=UNITY_MATRIX_V[0].xyz, up=UNITY_MATRIX_V[1].xyz;
    float2 uv=normal.xy;
    float gust=.78+.24*sin(t*1.76)+.14*sin(t*3.59);
    float opacity=1.;
    if(k.x<1.5){
        // A periodic volume anchored in world space. The cuts wrap outside
        // the active portion so the streaks never follow the camera.
        float3 spacing=float3(28.,17.,28.);
        float3 vel=float3(-9.8,-12.9,2.8)*(.76+.51*frac(s));
        float3 drift=vel*t+float3(.958*sin(t*1.76),0,.65*cos(t*.82));
        float3 rel=(frac((p.xyz-eye+drift)/spacing+.5)-.5)*spacing;
        float dist=length(rel);
        opacity=storm*smoothstep(.45,1.78,dist)*(1.-smoothstep(9.,14.,dist))*(.053+.175*frac(71.3*s));
        float3 axis=normalize(vel+float3(1.6*cos(t*1.76),0,-.52*sin(t*.82)));
        float3 crosswise=normalize(cross(rel,axis));
        p.xyz=eye+rel+axis*uv.y*(.061+.162*frac(s*3.2))+crosswise*uv.x*max(.0027,.00066*dist);
    }else if(k.x<2.5){
        float age=frac(t*(.147+.26*frac(s))+s);
        p.x+=storm*(3.58-7.16*age);
        p.y+=storm*pow(saturate(sin(age*3.14159)),1.35)*(.182+1.93*frac(13*s))*(.81+.29*sin(t*7.+s));
        p.z+=storm*sin(age*6.283+s)*.91;
        float a=age*19.+s;
        p.xyz+=.068*((uv.y*cos(a)-uv.x*sin(a)*.42)*up+(uv.y*sin(a)+uv.x*cos(a)*.42)*right)*(.85+.28*cos(a*1.92));
        opacity=storm*(1.-smoothstep(.34,.51,abs(age-.5)))*.97;
    }else{
        float stream=step(4.5,k.x);
        bool rain=k.x>3.5&&k.x<4.5;
        float3 view=eye-p.xyz;
        float dist=length(view);
        float3 stride=normalize(float3(-view.z,0,view.x));
        float wide=rain?65.:stream?16.:43.+frac(s)*38.;
        float high=rain?61.:stream?1.79:4.+frac(s*4.)*7.;
        p.xyz+=stride*uv.x*wide+float3(0,high*uv.y,0);
        opacity=(rain?.162*storm:stream?.19:.154)*smoothstep(2.,wide*.886,dist);
    }
    o.pos=UnityObjectToClipPos(p);o.uv=uv;o.world=p.xyz;o.data=float4(k,opacity,gust);
    return o;
   }
   float4 frag(v2f i):SV_Target{
    float2 u=i.uv;
    float t=_FellWeather.x,flash=_FellWeather.z;
    float a=i.data.z;
    if(i.data.x<1.5){
        a*=saturate((1.-abs(u.x))*1.4)*(1.-u.y*u.y);
        return float4(float3(.682,.75,.814)+flash*.35,a);
    }
    if(i.data.x<2.5){
        clip((1.-abs(u.y))*.92-abs(u.x)*.656);
        return float4(lerp(float3(.164,.133,.068),float3(.383,.27,.11),frac(i.data.y*5.56)),a);
    }
    float2 q=i.world.xz+i.data.y;
    q.x+=t*(.37+_FellWeather.y*1.31);
    q.y+=i.world.y*1.79;
    float f=n(q*.058)*.52+.28*n(q*.131)+.146*n(q*.322)+.073*n(q*.61);
    float limit=pow(saturate(1.-dot(u,u)),1.74);
    if(i.data.x>3.5&&i.data.x<4.5){
        q.x-=i.world.y*.67;
        float stripe=n(q*float2(.57,.032))*.29+.47*n(q*float2(.14,.021))+.24*f;
        return float4(.52,.601,.689,a*limit*stripe);
    }
    return float4(float3(.697,.749,.776)+flash*.271,a*limit*smoothstep(.21,.776,f));
   }
   ENDCG
  }
 }
}
