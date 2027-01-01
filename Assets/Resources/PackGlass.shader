Shader "Hidden/Street/PackGlass" {
 Properties { _MainTex ("Frost",2D)="white"{} }
 SubShader {
  Pass {
   Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma target 3.5
   #pragma vertex vert_img
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float4 _Form,_Crop,_Tint;
   float _Pane;
   float4 frag(v2f_img i):SV_Target{
      if(_Pane>1.5){
          float2 uv=i.uv*2.-1.;
          return float4(0.,0.,0.,_Tint.a*pow(saturate(1.-dot(uv,uv)),2.));
      }
      float2 q=(i.uv-.5)*_Form.xy;
      float radius=_Form.z;
      float2 box=abs(q)-_Form.xy*.5+radius;
      float edge=length(max(box,0.))+min(max(box.x,box.y),0.)-radius;
      float coverage=saturate(.5-edge);
      float2 normal=normalize(max(.0001,box))*sign(q);
      float2 dir=normal*saturate(1.+edge/(_Form.w*9.));
      float light=saturate(.55+.44*dot(normal,float2(-.55,.8)));
      float2 uv=_Crop.xy+(i.uv-.5)*_Crop.zw;
      float3 scene=tex2D(_MainTex,uv-dir*.008).rgb;
      float lum=dot(scene,float3(.23,.63,.14));
      scene=lerp(lum.xxx,scene,1.17);
      float y=i.uv.y;
      float3 slate=lerp(float3(.054,.082,.12),float3(.142,.172,.209),y);
      float3 tint=slate+scene*float3(.36,.38,.40);
      float grain=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5;
      tint+=grain*.015;
      float ridge=1.-smoothstep(.2,1.75*_Form.w,-edge);
      if(_Pane>.5){
         tint=lerp(tint,slate*.68,.31)+float3(.095,.11,.13)*(.33+y*.67);
         tint=lerp(tint,_Tint.rgb,_Tint.a);
         tint+=.09*pow(y,6.);
      }
      tint+=ridge*(.078+.32*light)+(.012+.029*light)*exp(min(edge,0.)/(_Form.w*6.));
      return float4(tint,coverage*(_Pane>.5?.82:.958));
   }
   ENDCG
  }
 }
}
