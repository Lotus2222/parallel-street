Shader "Lane/Letterpress"{
 Properties{_MainTex ("Image",2D)="white"{}}
 SubShader{
  Pass{
   Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float _Glyph;
   struct outputData{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
   outputData vert(appdata_full v){
    outputData o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.color=v.color;
    return o;
   }
   fixed4 frag(outputData i):SV_Target{
    fixed4 tex=tex2D(_MainTex,i.uv);
    if(_Glyph>.5)tex.rgb=1;
    return i.color*tex;
   }
   ENDCG
  }
  // Rounded panels, photograph mattes and frosted glass, in physical pixels.
  Pass{
   Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   #include "SightInk.cginc"
   float4 _Form, _UvBox, _Optics;
   struct vertexOut{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 tint:COLOR;};
   vertexOut vert(appdata_full v){
    vertexOut o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.tint=v.color;return o;
   }
   float4 frag(vertexOut i):SV_Target{
    float2 p=i.uv, size=_Form.xy;
    float2 d=abs(p-.5)*size-size*.5+_Form.z;
    float dist=length(max(d,0.))+min(0.,max(d.x,d.y))-_Form.z;
    float alpha=saturate(.5-dist);
    float edge=saturate(dist+_Form.w+.5);
    float2 uv=_UvBox.xy+p*_UvBox.zw;
    float4 c=i.tint;
    if(_Optics.x>4.5){
      float2 offset=(i.uv-.5)*size/max(.89,_Optics.w*_Optics.z);
      return guideInk(offset,_Optics.y,0,c,_Optics.x>5.5?1:0);
    }
    if(_Optics.x>3.5){
      // Wide feather, recessed below the plate.
      return float4(c.rgb,c.a*smoothstep(0.,1.,saturate(-dist/_Form.w)));
    }
    if(_Optics.x>2.5){
      float3 scene=tex2D(_MainTex,uv).rgb;
      float grain=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5;
      float sweep=saturate(.62*p.y+.38*(1.-p.x));
      float3 base=lerp(float3(.046,.073,.105),float3(.173,.211,.246),sweep*sweep);
      c.rgb=base+scene*float3(.407,.414,.428)+grain*.024;
      c.rgb+=float3(.031,.039,.052)*pow(saturate(p.y*.74+(1.-p.x)*.26),6.);
      c.rgb=lerp(c.rgb,float3(.862,.922,.961),edge*(.158+.295*sweep));
    }else if(_Optics.x>1.5){
      float3 col=tex2D(_MainTex,uv).rgb;
      float h=p.y*size.y;
      // Frost the caption band with neighbouring pixels from this view only.
      float2 t=4.3*_Optics.w*_UvBox.zw/size;
      float3 glass=tex2D(_MainTex,uv+float2(t.x,t.y)).rgb+tex2D(_MainTex,uv+float2(t.x,-t.y)).rgb
                 +tex2D(_MainTex,uv+float2(-t.x,t.y)).rgb+tex2D(_MainTex,uv-t).rgb;
      float strip=1.-smoothstep(-.6,.6,h-32.*_Optics.w);
      float3 plate=float3(.036,.052,.073)+(.026+.008*_Optics.y)*col+.064*glass;
      if(_Optics.y>.5)plate+=float3(.114,.073,.019);
      float light=1.-smoothstep(0.,.16,abs(h/_Optics.w-32.)*.16);
      c.rgb=lerp(col*(.939+.061*_Optics.y+.089*_Optics.z),plate,strip)+light*.125;
      c.rgb=lerp(c.rgb,1.,edge*.164);
    }else if(_Optics.x>.5){
      c.a*=edge;
    }else if(_Optics.x<-.5){
      c.rgb*=tex2D(_MainTex,uv).rgb;
    }
    return float4(c.rgb,c.a*alpha);
   }
   ENDCG
  }
  Pass {
   Cull Off ZWrite Off ZTest Always
   CGPROGRAM
   #pragma vertex vert_img
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float4 _FrostAxis;
   float4 frag(v2f_img i):SV_Target{
    float2 a=_FrostAxis.xy;
    float3 v=tex2D(_MainTex,i.uv).rgb*.227027;
    v+=(tex2D(_MainTex,i.uv+a*1.384615).rgb+tex2D(_MainTex,i.uv-a*1.384615).rgb)*.316216;
    v+=(tex2D(_MainTex,i.uv+a*3.230769).rgb+tex2D(_MainTex,i.uv-a*3.230769).rgb)*.070270;
    return float4(v,1);
   }
   ENDCG
  }
 }
}
