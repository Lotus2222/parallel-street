Shader "Lane/HarbourWater"{
 SubShader{
  Tags{"RenderType"="Opaque" "Queue"="Geometry"}
  Cull Off
  Pass{
   CGPROGRAM
   #pragma target 4.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   #include "Dawn.cginc"
   sampler2D _WaterImage;
   float _CourtLevel;
   struct flow {float4 pos:SV_POSITION;float4 screen:TEXCOORD0;float3 p:TEXCOORD1;};
   flow vert(float4 vertex:POSITION){
    flow o;o.pos=UnityObjectToClipPos(vertex);o.screen=ComputeScreenPos(o.pos);
    o.p=mul(unity_ObjectToWorld,vertex).xyz;return o;
   }
   // Four fixed, intersecting fields. View direction only weights the
   // layers. A pan around the same eye never translates the paint.
   void currents(float2 x,float2 u,float2 v,float2 eye,float t,
      inout float4 a,inout float4 b,inout float4 rib,inout float weight,inout float wave){
     float2 p=float2(dot(x,u),dot(x,v));
     float blend=pow(abs(dot(eye,v)),13.);
     float w=sin(p.y*1.72+p.x*.51+t*.64)+.57*sin(p.y*3.08-.38*p.x-t*.47);
     float2 pond=p+float2(w*.148+.16*sin(.31*t+.91*p.y),.051*w);
     a+=blend*daub(pond*float2(.058,.124)+float2(.0018,-.0028)*t);
     b+=blend*daub(pond*float2(.131,.227)+float2(-.0051,.0047)*t);
     rib+=blend*daub(pond*float2(.238,.483)+float2(.0101,.0062)*t);
     weight+=blend;wave+=blend*w;
   }
   float4 frag(flow i):SV_Target{
    float3 ray=i.p-_WorldSpaceCameraPos;float d=max(.01,length(ray));ray/=d;
    float t=_Time.y;
    float4 a=0,b=0,rib=0;
    float weight=.00001,w=0;
    float2 dir=normalize(ray.xz+float2(.00001,0));
    float2 diag1=(harbourAxis+crossQuay)*.707107,diag2=(harbourAxis-crossQuay)*.707107;
    currents(i.p.xz,crossQuay,harbourAxis,dir,t,a,b,rib,weight,w);
    currents(i.p.xz,diag1,diag2,dir,t,a,b,rib,weight,w);
    currents(i.p.xz,harbourAxis,-crossQuay,dir,t,a,b,rib,weight,w);
    currents(i.p.xz,diag2,-diag1,dir,t,a,b,rib,weight,w);
    a/=weight;b/=weight;rib/=weight;w/=weight;
    float near=1.-smoothstep(14.,62.,d);
    float2 offset=float2(.025*b.r+.012*a.b,.069*a.r+.052*b.g+.045*b.r+.009*w);
    float2 screen=i.screen.xy/i.screen.w;
    float2 mirror=saturate(screen+offset*(.32+.24*near));
    float3 reflection=_CourtLevel<0.?tex2Dlod(_WaterImage,float4(mirror,0,1.32+1.28*(1.-near))).rgb:float3(.64,.69,.71);
    float3 blue=lerp(float3(.274,.432,.485),float3(.545,.649,.68),smoothstep(3.,59.,d));
    float3 c=lerp(blue,reflection,.43+.14*smoothstep(7.,50.,d));
    float shade=1.-smoothstep(.206,.584,reflection.g);
    c=lerp(c,reflection*float3(.66,.79,.88),.66*shade);
    c+=float3(.129,.111,.094)*a.r+float3(.114,.017,-.079)*a.b+.119*b.r+.079*b.g;
    c+=near*(float3(.162,.109,.081)*rib.r+float3(.093,.086,.069)*rib.g+.084*rib.a);
    float dark=smoothstep(.165,.362,-b.g-.23*b.r+.11*w);
    c=lerp(c,float3(.168,.296,.361),dark*(.13+.31*near));
    float fleck=smoothstep(.256,.384,rib.r+.37*b.b+.136*a.g);
    c=lerp(c,float3(.814,.812,.749),fleck*(.23+.43*near));
    // The broken path of the sun lies in its vertical plane through the
    // observer, while the individual dabs remain on the waves.
    // Denser touches of cobalt, green and pale pink across the middle
    // distance break the long reflections into short lengths.
    float4 touches=daub(float2(dot(i.p.xz,crossQuay)*.096,dot(i.p.xz,harbourAxis)*.149)
                     +float2(.0037*t,w*.0037));
    float across=saturate(dot(dir,harbourAxis));
    float loose=smoothstep(.18,.35,touches.r+b.b*.41+.28*touches.g);
    float depthFade=1.-smoothstep(21.,64.,d);
    c=lerp(c,float3(.173,.363,.452)+float3(.038,.057,.06)*a.r,depthFade*loose*across*.48);
    c=lerp(c,float3(.813,.687,.608),across*depthFade*.34*smoothstep(.23,.43,touches.b+a.g*.37));
    float side=dot(ray.xz,crossQuay);
    float axial=dot(ray.xz,harbourAxis);
    float width=.022+.051*near+.014*a.r;
    float path=abs(side+.018*a.r+.031*b.b+.008*w);
    float lit=smoothstep(.52,.91,axial)*smoothstep(.029,.10,-ray.y);
    float stripes=.43*a.g+.42*b.r+.47*b.g+.17*rib.r+.102*w;
    float mark=1.-smoothstep(width*.61,width*1.29,path);
    float nicks=smoothstep(.036,.118,stripes-.081+.106*mark+.17*touches.b);
    float sunset=lit*mark*nicks*(1.-smoothstep(.36,.69,-ray.y));
    c=lerp(c,float3(.84,.542,.369),lit*exp(-path*18.)*.184);
    float3 orange=lerp(float3(.823,.391,.234),float3(.988,.682,.404),saturate(.4+a.b+b.g*.58));
    c=lerp(c,orange,.974*sunset*(1.-.79*smoothstep(.23,.396,touches.g+.41*b.b)));
    c=lerp(c,seaMist(ray),.9*smoothstep(43.,122.,d));
    return float4(c,1);
   }
   ENDCG
  }
  UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
}
