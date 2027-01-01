Shader "Lane/Sunrise" {
 SubShader{
  Tags{"Queue"="Geometry" "RenderType"="Opaque" "DisableBatching"="True"}
  Cull Off
  CGINCLUDE
  #include "UnityCG.cginc"
  #include "GridLight.cginc"
  struct paintVertex {float4 vertex:POSITION;float3 normal:NORMAL;float4 color:COLOR;float2 kind:TEXCOORD0;};
  void portCut(float3 p,float kind){
    // This is the unused side apron of the shared road mesh.
    if(kind<.5&&p.x< -2.912&&abs(p.y+.072*p.z)<.13)discard;
  }
  ENDCG
  Pass{
   Tags{"LightMode"="ForwardBase"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 4.0
   #include "Dawn.cginc"
   #include "StreetFootWater.cginc"
   float _BelowStreet;
   sampler3D _NearMass;
   float _HasBakes;
   float obstruction(float3 p,float3 N){
       float3 q=p+float3(0.,.072*p.z,0.);
       float3 uv=(q+float3(8.,1.,16.))/float3(16.,14.4,70.4);
       float3 n=N/float3(16.,14.4,70.4);
       float amount=tex3Dlod(_NearMass,float4(uv+n*.24,.71)).r*.43+tex3Dlod(_NearMass,float4(uv+n*.64,1.89)).r*.58;
       return min(amount,.51)*(1.-smoothstep(6.,8.,abs(p.x)))*(1.-smoothstep(49.,54.,p.z));
   }
   struct v2f{float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 norm:TEXCOORD1;float4 c:COLOR;float2 kind:TEXCOORD2;float3 local:TEXCOORD3;};
   v2f vert(paintVertex v){
    v2f o;o.pos=UnityObjectToClipPos(v.vertex);
    o.p=mul(unity_ObjectToWorld,v.vertex).xyz;o.norm=UnityObjectToWorldNormal(v.normal);
    o.c=v.color;o.kind=v.kind;o.local=v.vertex.xyz;return o;
   }
   float stoneId(float2 i){
    float3 q=frac(i.xyx*float3(.1337,.1879,.1371));q+=dot(q,q.zyx+28.531);
    return frac((q.x+q.z)*q.y);
   }
   float4 frag(v2f i):SV_Target{
    float3 p=i.p,N=normalize(i.norm),eye=p-_WorldSpaceCameraPos;
    float d=max(.001,length(eye));eye/=d;
    if(dot(eye,N)>0)N=-N;
    portCut(p,i.kind.x);
    if(_BelowStreet>11.5)clip(p.y+5.452);
    int k=(int)(i.kind.x+.1);
    float3 raw=i.c.rgb;
    float2 wall=float2(abs(N.x)>.695?p.z:p.x,p.y);
    float2 st=abs(N.y)>.67?p.xz:wall;
    float4 under=daub(st*.148);
    float4 horizontal=daub(st*float2(.38,.62)+.33);
    float4 vertical=daub(st.yx*float2(.262,.47)+.64);
    float4 hairs=daub(st*1.48);
    float3 base=raw;

    float3 shadow=float3(.199,.293,.36);

    float hue=under.b+.61*vertical.b+.38*horizontal.b;
    float tone=.103*under.r+.081*vertical.r+.062*horizontal.r+.072*horizontal.g+.087*hairs.a;
    float3 flecks=float3(.073,.018,-.044)*horizontal.b+float3(.046,.026,-.033)*hairs.b;
    float3 radiance=0.;
    bool pave=k==1||(k==0&&abs(p.y+.072*p.z)<.10);
    if(pave){
        float2 q=p.xz*float2(1.83,2.69);
        if(k==0)q=p.xz*float2(1.72,1.27);
        q.x+=floor(q.y)*.5;
        q+=.068*horizontal.rg;
        float2 edge=abs(frac(q)-.5);
        float fade=1.-smoothstep(8.,27.,d);
        float block=(stoneId(floor(q))-.5)*fade;
        float width=.466;
        float2 joints=smoothstep(width-.048,width+.018,edge);
        float groove=max(joints.x,joints.y)*fade;
        float4 track=daub(p.zx*float2(.354,.923));
        float4 slick=daub(p.xz*float2(.129,.39)+float2(.093,.72));
        float pool=smoothstep(-.04,.179,.59*under.r+.72*slick.r+vertical.g*.19+.14*track.r);
        base=lerp(float3(.398,.448,.478),float3(.567,.627,.637),pool);
        if(k==0)base+=.081;
        tone=.064*under.g+.081*track.r+.094*track.g+.043*hairs.r+.101*block-.11*groove;
        hue=vertical.r+.4*horizontal.b;
        float warm=pow(saturate(dot(normalize(eye.xz),harbourAxis)),19.);
        base+=float3(.23,.074,.027)*pool*warm*(.43+.83*track.b);
        base+=float3(.093,.089,.093)*pool*max(.0,horizontal.r*2.);
        float sky=saturate(pow(1.-saturate(-eye.y),2.1)*1.3);
        radiance+=float3(.092,.096,.106)*sky*pool+float3(.113,.059,.017)*warm*pool;
        float4 tread=treadWater(p,pool,26.);
        base=treadSheen(base-.041,tread);
        flecks*=.58;
    }else if(k==601||k==603){
        float2 q=st*(k==601?float2(1.53,2.81):float2(3.4,4.85));
        q.x+=floor(q.y)*.5;q+=.041*horizontal.rg;
        float2 join=abs(frac(q)-.5);
        float mortar=smoothstep(.428,.493,max(join.x,join.y));
        tone+=(1.-smoothstep(6.,23.,d))*(.091*(stoneId(floor(q))-.5)-.059*mortar);
    }else if(k==602){
        tone+=vertical.r*.083+vertical.g*.093;
    }else if(k==3){
        float3 sky=float3(.524,.644,.697);
        base=lerp(raw,sky,saturate(.22+eye.y*.56+under.g*.27+vertical.r*.21));
        tone+=vertical.r*.097;
    }else if(k==615){
        tone+=.14*horizontal.r+.10*under.g;
        hue=under.b+.41*vertical.r;
    }else if(k==607){
        hue=.3*horizontal.b;
        tone=.043*under.r+.022*vertical.g;
    }
    if(k==5)base=float3(.434,.489,.364);
    if(k==608){
        float4 planks=daub(i.local.zy*float2(.226,.91));
        tone=.135*planks.g+.057*planks.r+.083*planks.a;
        flecks=planks.b*float3(.128,.063,-.016);
    }
    float lamp=dot(N,dawnLight);
    float sunlight=.5+.5*lamp;
    float3 warmTint=float3(.109,.021,-.079);
    float aloof=saturate(.84+.17*N.y);
    float3 colour=base*lerp(float3(.764,.854,.938),float3(1.15,1.018,.903),sunlight)*aloof;
    colour=lerp(colour,shadow,.16);
    colour+=warmTint*(hue*.86+(sunlight-.44)*.64);
    colour+=tone*float3(1.,.929,.874)+flecks+radiance;
    float catchLight=smoothstep(.32,.819,lamp+.19*horizontal.g);
    if(k==4||k==602||k==601||k==608){
        colour+=float3(.147,.074,.021)*catchLight*(.59+.65*vertical.b);
    }
    float occlusion=_HasBakes>.5?obstruction(p,N):0.;
    colour-=float3(.204,.167,.127)*occlusion;
    if(k==604)colour=lerp(colour,float3(.943,.725,.463),(.81+.15*under.r)*Fixture(p));
    if(k==607)colour=lerp(colour,raw,.73);
    if(k==608)colour*=.87;
    if(k==612)colour=lerp(colour,float3(.688,.723,.689),.17);
    if(pave)colour+=.013;
    if(k==602)colour+=.022;
    float3 threads=float3(sin(st.x*964.),sin(st.y*967.),0.);
    float weave=1.-smoothstep(.0018,.0071,max(fwidth(st.x),fwidth(st.y)));
    colour+=.009*weave*(threads.x+threads.y);
    return float4(throughMist(colour,p,eye,d),1.);
   }
   ENDCG
  }
  Pass{
   Tags{"LightMode"="ShadowCaster"}
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   struct v2f{V2F_SHADOW_CASTER;float3 p:TEXCOORD1;float k:TEXCOORD2;};
   v2f vert(paintVertex v){v2f o;o.k=v.kind.x;o.p=mul(unity_ObjectToWorld,v.vertex).xyz;TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);return o;}
   float4 frag(v2f i):SV_Target{portCut(i.p,i.k);SHADOW_CASTER_FRAGMENT(i)}
   ENDCG
  }
 }
}
