Shader "Lane/Anchor/Bellows" {
 Properties {
    _Dye("Street light",Color)=(1,1,1,1)
    _MainTex("Shell",2D)="white"{}
    [Normal] _BumpMap("Surface detail",2D)="bump"{}
    _MetallicGlossMap("Metal and smoothness",2D)="black"{}
 }
 SubShader{
 Tags { "RenderType"="Opaque" "Queue"="Geometry+4" "DisableBatching"="True" }
 Cull Off ZWrite On ZTest LEqual
 CGINCLUDE
 #include "UnityCG.cginc"
 #include "../../Street/AnchorWindow.cginc"
 float _Indoors;
 float4 _Threshold;
 // Only the old street sets this. The head, hands and ribs cross the
 // same feathered front, even when seen through an upper-storey pane.
 float4 _ReleaseSphere,_ReleaseBand;
 float _Scattered;
 float grain(float3 p){
    p=frac(p*float3(.1031,.1030,.0973));p+=dot(p,p.yxz+33.33);
    return frac((p.x+p.y)*p.z);
 }
 float rough(float3 p){
    float3 x=floor(p),u=frac(p);u=u*u*(3.-2.*u);
    return lerp(lerp(lerp(grain(x),grain(x+float3(1,0,0)),u.x),lerp(grain(x+float3(0,1,0)),grain(x+float3(1,1,0)),u.x),u.y),
      lerp(lerp(grain(x+float3(0,0,1)),grain(x+float3(1,0,1)),u.x),lerp(grain(x+float3(0,1,1)),grain(x+1.),u.x),u.y),u.z);
 }
 // The coordinates on TEXCOORD1 are the same undeformed skin in both
 // passes. Moving a hand or following the body with the camera cannot
 // make the advancing edge crawl over unrelated parts of the street.
 float InkFront(float3 bind){
    if(_Scattered<=0.)return 1.;
    float3 q=bind-float3(0.,1.36,.055);
    float seam=rough(bind*float3(8.,3.,8.))*.24+rough(bind*22.)*.09;
    float edge=.48*length(q*float3(.77,1.,.89))+.078*q.x+seam;
    return min(.985,edge)-1.29*_Scattered+.085;
 }
 // A stain can travel across the skin without cutting holes through
 // the rib cage. Keep a single silhouette until it recedes as a whole.
 float Remnant(float tide){
    float soaked=1.-smoothstep(-.42,.24,tide);
    return 1.-smoothstep(.44,.99,_Scattered+.113*soaked);
 }
 float ReleaseWeight(float3 world){
    if(_ReleaseSphere.w<=0.)return 1.;
    float gap=distance(world,_ReleaseSphere.xyz)-_ReleaseSphere.w;
    return smoothstep(-.56,.44,(_ReleaseBand.x+_ReleaseBand.y*gap)*_ReleaseBand.z);
 }
 ENDCG
 Pass {
 Tags{"LightMode"="ForwardBase"}
 Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
 CGPROGRAM
 #pragma target 3.5
 #pragma multi_compile_fwdbase
 #pragma multi_compile_local _ PANE_VIEW
 #pragma vertex vert
 #pragma fragment frag
 #include "Lighting.cginc"
 #include "AutoLight.cginc"
 float4 _Dye; float3 _StreetSky;
 sampler2D _MainTex,_BumpMap,_MetallicGlossMap;
 struct Input {float4 vertex:POSITION;float3 normal:NORMAL;float4 tangent:TANGENT;float4 color:COLOR;float2 uv:TEXCOORD0;float3 bind:TEXCOORD1;};
 struct Out {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float3 bind:TEXCOORD2;float4 tint:TEXCOORD3; SHADOW_COORDS(4)
    float2 uv:TEXCOORD5;float4 tangent:TEXCOORD6;};
 Out vert(Input v){
    Out o;o.pos=UnityObjectToClipPos(v.vertex);
    o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.n=UnityObjectToWorldNormal(v.normal);
    o.tint=v.color;o.bind=v.bind;o.uv=v.uv;
    o.tangent=float4(mul((float3x3)unity_ObjectToWorld,v.tangent.xyz),v.tangent.w*unity_WorldTransformParams.w);
    TRANSFER_SHADOW(o)
    return o;
 }
 float4 frag(Out i,float face:VFACE
 #ifdef PANE_VIEW
    ,out float depth:SV_Depth
 #endif
 ):SV_Target{
    clip(dot(float4(i.world,1),_Threshold));
    float tide=InkFront(i.bind);
    float keep=ReleaseWeight(i.world)*Remnant(tide);
    clip(keep-.008);
    float edge=_ReleaseSphere.w>0.?4.*keep*(1.-keep):0.;
    #ifdef PANE_VIEW
        depth=PaneDepth(i.world);
    #endif
    float3 n=normalize(i.n);
    float metal=0.,shine=i.tint.a;
    float3 base=i.tint.rgb;
    float pits=.5;
    if(i.tint.a<.01){
        // Keep the same pane, illumination and ink front as the cuffs.
        // The packaged body provides UVs, tangents and a 2-channel mask.
        float3 t=i.tangent.xyz-n*dot(i.tangent.xyz,n);
        t*=rsqrt(max(dot(t,t),1e-7));
        float3 b=cross(n,t)*i.tangent.w;
        float3 detail=UnpackNormal(tex2D(_BumpMap,i.uv));
        n=normalize(n*max(.2,detail.z)+.78*(t*detail.x+b*detail.y));
        base=tex2D(_MainTex,i.uv).rgb;
        float4 mask=tex2D(_MetallicGlossMap,i.uv);
        metal=mask.r;shine=saturate(.085+.58*mask.a+.34*metal);
    }else{
        float3 p=i.bind;
        float stains=rough(p*22.2)*.62+rough(p*86.9)*.26+rough(p*355.4)*.12;
        pits=rough(195.*p);
        base*=lerp(float3(.42,.32,.25),float3(1.13,1.11,1.09),smoothstep(.10,.65,stains));
        base*=1.-.28*smoothstep(.72,.86,pits);
    }
    n*=face>0?1:-1;
    float3 v=normalize(_WorldSpaceCameraPos-i.world);
    float3 light=normalize(_WorldSpaceLightPos0.xyz);
    float3 field=_StreetSky;
    float day=saturate(dot(field,float3(.24,.49,.16)));
    float shade=SHADOW_ATTENUATION(i);
    float diff=saturate((dot(n,light)+.21)*.83);
    float rim=pow(1.-saturate(dot(n,v)),3.);
    float3 fill=(.197+field*.29)*(.9+.32*n.y);
    float3 key=_LightColor0.rgb*(.32+.29*day);
    float gloss=pow(saturate(dot(normalize(v+light),n)),lerp(13.,51.,shine)+31.*metal);
    float fres=.017*rim+.029*rim*day;
    float3 c=base*(fill+key*diff*(.14+.86*shade));
    c+=.31*gloss*shine*(.14+.86*shade)*(pits+.5)*lerp(float3(1,1,1),1.35*base,metal)+fres;
    c+=base*(.063+.078*saturate(dot(n,v)))+float3(.024,.011,.009)*shine;
    c*=_Dye.rgb;
    c+=.014*field;
    if(_Scattered>0.){
        float wick=(1.-smoothstep(.042,.365,tide))*smoothstep(0.,.112,_Scattered);
        float3 ink=float3(.009,.008,.013)+.022*field+.41*gloss*shade+.049*rim;
        c=lerp(c,ink,wick);
    }
    #ifdef PANE_VIEW
        // A slight veil of skylight over the face at grazing angles.
        c=lerp(c,field,.034+.065*(1.-abs(dot(v.xz,_RevealPlane.xy))));
    #endif
    float fog=.18*smoothstep(12.,56.,distance(_WorldSpaceCameraPos,i.world));
    return float4(lerp(lerp(c,field,fog),float3(.89,.94,.96),edge*.18),keep);
 }
 ENDCG
 }
 Pass{
 Tags{"LightMode"="ShadowCaster"}
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #pragma multi_compile_shadowcaster
 struct ShadowInput{float4 vertex:POSITION;float3 normal:NORMAL;float3 bind:TEXCOORD1;};
 struct Out{V2F_SHADOW_CASTER;float burial:TEXCOORD2;float3 world:TEXCOORD3;float3 bind:TEXCOORD4;};
 Out vert(ShadowInput v){
    Out o;
    float4 world=mul(unity_ObjectToWorld,v.vertex);
    o.burial=dot(world,_Threshold);o.bind=v.bind;
    o.world=world.xyz;
    TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
    return o;
 }
 float4 frag(Out i):SV_Target{
    clip(i.burial);
    if(_Scattered>0.)clip(Remnant(InkFront(i.bind))-max(.01,grain(floor(i.world*249.))));
    clip(ReleaseWeight(i.world)-.5);
    if(_Indoors>.5)discard;
    SHADOW_CASTER_FRAGMENT(i)
 }
 ENDCG
 }
 }
}
