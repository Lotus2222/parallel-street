Shader "Lane/SporeLens"{
 Properties{_MainTex("Scene",2D)="white"{}}
 SubShader{
 Cull Off ZWrite Off ZTest Always
 Pass{
  CGPROGRAM
  #include "UnityCG.cginc"
  #pragma target 4.0
  #pragma vertex vert_img
  #pragma fragment frag
  sampler2D _MainTex;float4 _MainTex_TexelSize;
  float _BloomVeil,_SporesTime,_SporesMotion;
  float3 _Look;
  float3 scene(float2 uv){return tex2D(_MainTex,saturate(uv)).rgb;}
  float4 frag(v2f_img i):SV_Target{
    float2 uv=i.uv,q=uv-.5;
    float t=_SporesTime,k=_BloomVeil,m=k*_SporesMotion;
    float r=length(q),v=smoothstep(.19,.74,r);
    float2 angle=uv*float2(7,4)+_Look.xy*3;
    float a=sin(angle.x+t*.7)+.55*sin(angle.y*2.6-t*.65)+.4*sin(angle.x*2.3+angle.y+t*.61);
    float rip=sin(19*r+2*a-t*.79);
    uv+=m*(.0024+.014*v)*float2(sin(angle.y*3.7+t*.39+a),cos(angle.x*2.26+t*.89+a));
    uv+=m*q*rip*.012;
    float2 shift=m*q*(.002+.010*v)*(1+.39*sin(t*1.4));
    float3 c=scene(uv);
    c=float3(scene(uv+shift).r,c.g,scene(uv-shift).b);
    float2 texel=abs(_MainTex_TexelSize.xy);
    float3 neighbours=scene(uv+float2(texel.x,0))+scene(uv-float2(texel.x,0))+scene(uv+float2(0,texel.y))+scene(uv-float2(0,texel.y));
    neighbours*=.25;
    float contrastEdge=length(neighbours-c);
    float3 bloom=0;
    [unroll]for(int j=0;j<12;j++){
      float2 stepUV=texel*float2(cos(j*2.4),sin(j*2.4))*(j*1.75+1);
      float3 b=scene(uv+stepUV);
      bloom+=b*smoothstep(.65,1,dot(b,float3(.288,.585,.127)));
    }
    c+=bloom*(.010+.008*k);
    float gray=dot(c,float3(.28,.58,.14));
    c=lerp(gray,c,1.026+k*.065);
    c+=.094*(c-neighbours)*(1-k);
    c=lerp(c,c*(1.17-.17*c)+float3(.064,.005,.105)*saturate(1-1.3*gray),k);
    c*=1-.18*k*smoothstep(.08,.22,contrastEdge);
    c=(c-.447)*(1.107+k*.017)+.447;
    c+=float3(.015,.032,.042)*(1-k);
    c*=1-.25*smoothstep(.33,.805,r);
    return float4(c,1);
  }
  ENDCG
 }
 }
}
