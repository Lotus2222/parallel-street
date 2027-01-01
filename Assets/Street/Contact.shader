Shader "Lane/Contact"{
 Properties { _MainTex ("Color", 2D) = "white" {} }
 SubShader{
  Cull Off ZWrite Off ZTest Always
  Pass{
   CGPROGRAM
   #include "UnityCG.cginc"
   #pragma vertex vert_img
   #pragma fragment frag
   #pragma target 3.5
   float _Season;
   sampler2D _MainTex;float4 _MainTex_TexelSize;
   float _LaneDusk,_Undertow,_FallMask,_StreetBlink;
   float _Rainport, _Jacaranda, _Clockhaven, _Orbit, _Aero, _Rime, _Trio;
   sampler2D _Veil,_Halo;
   UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
   float depth(float2 uv){return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture,uv));}
   float3 viewP(float2 uv,float d,float2 viewScale){
    return float3((uv-.5)*viewScale,1)*d;
   }
   float3 deltaNear(float2 uv,float2 off,float3 p,float2 vs){
    float3 a=viewP(uv+off,depth(uv+off),vs)-p;
    float3 b=p-viewP(uv-off,depth(uv-off),vs);
    return dot(a,a)<dot(b,b)?a:b;
   }
   float4 frag(v2f_img i):SV_Target{
    float2 uv=i.uv;
    float3 col=tex2D(_MainTex,uv).rgb;
    #if UNITY_UV_STARTS_AT_TOP
      if(_MainTex_TexelSize.y<0)uv.y=1.-uv.y;
    #endif
    float d=depth(uv);
    if(abs(_Season-16.)<.25){
        // A depth discontinuity produces one line, on its near side only.
        // The two-sided finite difference rejects the gradient of the sand itself.
        float2 px=abs(_MainTex_TexelSize.xy)*clamp(_ScreenParams.y/960.,.84,1.75);
        float a=depth(uv+float2(px.x,0)),b=depth(uv-float2(px.x,0));
        float c=depth(uv+float2(0,px.y)),e=depth(uv-float2(0,px.y));
        float gap=max(max(a,b),max(c,e))-d;
        float jump=max(abs(a+b-2*d),abs(c+e-2*d));
        float w=max(.004,.0024*d);
        float ink=smoothstep(w,w*4.,min(gap,jump))*(1.-smoothstep(135.,350.,d));
        float grain=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5;
        col=lerp(col,min(col,float3(.14,.164,.253)),ink*lerp(.72,.42,smoothstep(45.,160.,d)));
        return float4(col+.013*grain,1.);
    }
    float court=max(max(saturate(_Trio),max(_LaneDusk,_Jacaranda)),max(_Clockhaven,max(_Rime,max(_Orbit,_Aero))))*smoothstep(34.,51.,_WorldSpaceCameraPos.z);
    if(_Season>13.5) court=smoothstep(32.,48.,_WorldSpaceCameraPos.z);
    if(d<44.+court*47.){
     float2 vs=2./float2(unity_CameraProjection._m00,abs(unity_CameraProjection._m11));
     float2 px=abs(_MainTex_TexelSize.xy);
     float3 p=viewP(uv,d,vs);
     float3 N=normalize(cross(deltaNear(uv,float2(0,px.y),p,vs),deltaNear(uv,float2(px.x,0),p,vs)));
     float reach=.42+.53*court*smoothstep(29.,67.,d);
     float2 stepSize=reach/(d*vs);
     float2 v=float2(1,0);
     float sum=0;
     [unroll] for(int j=0;j<16;j++){
      float2 q=saturate(uv+v*(stepSize*(.045+.91*pow(j/16.,1.63))+px*1.35));
      float3 vv=viewP(q,depth(q),vs)-p;
      float l=max(.0001,length(vv));
      sum+=saturate((dot(vv,N)-.0035)/l-.062)*saturate(1.-l*(.748/reach));
      v=mul(float2x2(-.73737,-.67549,.67549,-.73737),v);
     }
     float weight=1.-smoothstep(25.,44.,d);
     weight=max(weight,court*.88*(1.-smoothstep(55.,91.,d)));
     if(abs(_Season-19.)<.25)weight*=1.-smoothstep(17.,39.,d);
     col*=1.-(abs(_Season-17.)<.25?.125:abs(_Season-2.)<.25?.562:.73)*saturate(sum*.16)*weight;
    }
    float2 x=uv-.5;
    if(_Trio>.5){
     float3 sheen=tex2D(_Veil,i.uv).rgb*.14+tex2D(_Halo,i.uv).rgb*.18;
     if(abs(_Trio-2.)<.3){
      col+=sheen*float3(1.42,1.18,.86)*(1.-col);
      col=col*(1.09-.221*dot(x,x))-.017;
     }else if(_Trio<1.5){
      col+=.54*max(0.,sheen-.061)*(1.-col)*float3(1.,.92,.75);
      col=col*1.039-.017;
     }else col+=.213*max(0.,sheen-.056)*(1.-col);
     col+=.009*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }
    if(_Rime>.5){
     float3 haze=tex2D(_Veil,i.uv).rgb*.114+tex2D(_Halo,i.uv).rgb*.143;
     col+=haze*(1.-col)*float3(1.,.94,.89);
     col=(col-.34)*1.049+.34;
     col+=.013*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }
    if(_Aero>.5){
     float3 bloom=tex2D(_Veil,i.uv).rgb*.059+tex2D(_Halo,i.uv).rgb*.093;
     col+=max(bloom-.046,0.)*(1.-col);
     col=col*1.018-.009;
    }
    if(_Orbit>.5){
     col=(col-.38)*float3(1.083,1.055,1.031)+float3(.412,.397,.382);
     col+=float3(.017,.015,.021)*(1.-smoothstep(.03,.29,dot(col,float3(.33,.55,.12))));
     col+=.011*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }
    if(_Clockhaven>.5){
     float3 glow=tex2D(_Veil,i.uv).rgb*.183+tex2D(_Halo,i.uv).rgb*.244;
     col+=glow*(1.-.984*col);
     col=col*(1.07-.286*dot(x,x))-.019;
     col+=.013*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }
    if(_Rainport>.5){
     col+=tex2D(_Veil,i.uv).rgb*.56+tex2D(_Halo,i.uv).rgb*.51;
     float density=dot(col,float3(.28,.6,.12));
     col+=float3(.001,.009,.012)*(1.-saturate(density*3.));
     col=lerp(col,col*float3(1.056,1.026,.932),smoothstep(.28,.9,density));
     float dust=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))));
     col+=(dust-.5)*.013;
     col*=1.024-.461*dot(x,x);
    }
    if(_Undertow>.5){
     // A displaced chroma edge and a faint, coarse grain, leaving the menus clean.
     float2 spread=(.0016+.002*dot(x,x))*(i.uv-.5);
     float3 refCol=tex2D(_MainTex,i.uv).rgb;
     col.r+=(tex2D(_MainTex,i.uv+spread).r-refCol.r)*.75;
     col.b+=(tex2D(_MainTex,i.uv-spread).b-refCol.b)*.75;
     float2 pixel=floor(i.uv*float2(800,450));
     float grit=frac(52.982*frac(dot(pixel+floor(_Time.y*10.),float2(.06711,.005837))));
     float blocks=frac(52.982*frac(dot(floor(pixel/8.),float2(.06711,.005837))));
     col=(col-.34)*1.085+.346;
     col=col*(1.051-.503*dot(x,x))+.035*(grit-.5)+.012*(blocks-.5);
     if(_StreetBlink>.0001){
      float opening=lerp(.71,-.112,_StreetBlink);
      float curve=x.x*x.x;
      float lid=abs(x.y+.037*curve)+curve*.281;
      float shut=smoothstep(opening-.087,opening+.026,lid);
      float3 dark=float3(.013,.01,.023)+grit*.009;
      col=lerp(col,dark,shut);
     }
    }
    if(_FallMask>.001){
     float2 tear=float2(.018*sin(i.uv.y*67.)+.045*sin(i.uv.y*14.),.048)*_FallMask;
     float3 slip=tex2D(_MainTex,i.uv+tear).rgb;
     col=lerp(col,slip,.48*_FallMask);
     col=lerp(col,float3(.018,.015,.054),saturate(_FallMask*1.12));
    }
    // Portico keeps contact shading and travel transitions, with no image-space texture.
    if(abs(_Season-1.)<.25){
     float3 s=tex2D(_Veil,i.uv).rgb*.28+tex2D(_Halo,i.uv).rgb*.17;
     return float4(col+s*(1.-col),1.);
    }
    if(abs(_Season-21.)<.25){
        float grain=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5;
        float3 grade=(col-.337)*1.086+.346;
        grade*=float3(.995,1.016,1.021)*(1.049-.302*dot(x,x));
        return float4(grade+grain*.016,1.);
    }
    if(abs(_Season-22.)<.25)return float4(col,1.);
    if(abs(_Season-23.)<.25){
     // Keep the blue skyline clear. Only warm apertures and lanterns
     // scatter through the two filtered scales of the street's light pass.
     float3 glow=tex2D(_Veil,i.uv).rgb*.34+tex2D(_Halo,i.uv).rgb*.287;
     float warmth=saturate((glow.r-glow.b)*16.);
     col+=glow*float3(1.,.85,.61)*warmth*(1.-col)*lerp(.63,1.,smoothstep(6.,29.,d));
     col*=1.012-.177*dot(x,x);
     float grain=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5;
     return float4(col+.008*grain,1.);
    }
    if(abs(_Season-20.)<.25)return float4(col,1.);
    if(abs(_Season-13.)<.25||abs(_Season-17.)<.25)return float4(col,1.);
    col*=1.016-.158*dot(x,x);
    if(abs(_Season-8.)<.25){
     // Only distant surfaces shimmer. Near silhouettes stay on their own
     // side of the depth discontinuity at the edge of the thermal layer.
     float heat=smoothstep(45.,124.,d)*(1.-smoothstep(.04,.31,abs(uv.y-.426)));
     float2 q=uv+heat*float2(.00053*sin(uv.y*347.+_Time.y*3.34+uv.x*42.),.00091*cos(uv.x*219.+_Time.y*3.94+uv.y*96.));
     float keep=smoothstep(36.,74.,depth(q));
     col=lerp(col,tex2D(_MainTex,q).rgb,heat*keep*.631);
     col*=1.033-.154*dot(x,x);
     col+=.017*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
     return float4(col,1.);
    }
    if(abs(_Season-2.)<.25){
     // A slight optical shoulder and dye spread, with the darkest
     // silhouettes kept intact. Do not change the view or camera timing.
     float2 px=abs(_MainTex_TexelSize.xy)*clamp(_ScreenParams.y/810.,.77,1.82);
     float2 st=i.uv;
     float3 soft=.25*(tex2D(_MainTex,st+px*float2(-.78,.53)).rgb+tex2D(_MainTex,st+px*float2(.63,.86)).rgb
                        +tex2D(_MainTex,st+px*float2(.83,-.61)).rgb+tex2D(_MainTex,st+px*float2(-.52,-.89)).rgb);
     col=lerp(col,soft,.372*(1.-saturate(_FallMask))*smoothstep(.011,.211,d));
     float l=dot(col,float3(.269,.628,.103));
     float red=smoothstep(.072,.29,col.r-max(col.g,col.b));
     float3 grain=frac(float3(i.pos.xy,floor(_Time.y*18.))*.1031);
     grain+=dot(grain,grain.yzx+31.71);
     float n=frac((grain.x+grain.y)*grain.z)-.5;
     float3 stock=lerp(float3(.016,.026,.036),float3(.002,.005,-.028),smoothstep(.035,.555,l));
     stock+=float3(.053,.041,.002)*smoothstep(.57,.937,l);
     float3 c=lerp(l.xxx,col,.65+.266*red)+stock;
     c+=float3(-.001,.006,-.003)*sin(saturate(l)*3.14159);
     c+=.007-.099*max(l-.48,0.)+.032*smoothstep(.075,.36,l);
     c+=n*(.019+.042*saturate(4.*l*(1.-l)));
     col=c;
    }else if(abs(_Season-19.)<.25){
     float lum=dot(col,float3(.265,.638,.097));
     col=lerp(lum.xxx,col,1.036);
     col=lerp(col,col*col*(3.-2.*col),.307);
     col*=1.017-.46*dot(x,x);
     col+=float3(.022,.022,.036)*(1.-smoothstep(.04,.387,lum));
     col+=float3(.031,.012,-.029)*smoothstep(.391,.94,lum);
     float tooth=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5;
     col+=.026*tooth;
    }else if(abs(_Season-18.)<.25){
     // Sunshower. Shape density on luma, so the contrast curve cannot
     // amplify red lacquer, green moss and their reflections a second time.
     float lum=dot(col,float3(.265,.638,.097));
     float range=max(col.r,max(col.g,col.b))-min(col.r,min(col.g,col.b));
     float chroma=.913-.118*smoothstep(.14,.51,range);
     float print=lerp(lum,lum*lum*(3.-2.*lum),.145);
     col=print+(col-lum)*chroma;
     col+=float3(.010,.014,.018)*(1.-smoothstep(.02,.406,lum));
     col+=float3(.012,.008,-.003)*smoothstep(.48,.918,lum);
     col+=.012*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }else if(_Season>15.5){
     float density=dot(col,float3(.26,.65,.09));
     col=(col-.38)*1.049+.38;
     col+=float3(.018,.029,.044)*(1.-smoothstep(.03,.58,density));
     col+=.018*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }else if(_Season>14.5){
     float3 veil=tex2D(_Veil,i.uv).rgb*.165+tex2D(_Halo,i.uv).rgb*.136;
     col+=veil*(1.-col);
     float luminance=dot(col,float3(.282,.58,.138));
     float tooth=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5;
     col=lerp(luminance.xxx,col,.927);
     col=(col-.314)*1.045+.316+float3(.009,.013,.022)*(1.-smoothstep(.0,.41,luminance));
     col+=.016*tooth;
     col*=1.023-.293*dot(x,x);
    }else if(_Season>13.5){
     float lum=dot(col,float3(.271,.62,.109));
     float grain=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5;
     float3 humid=tex2D(_Veil,i.uv).rgb*.115+tex2D(_Halo,i.uv).rgb*.062;
     col+=humid*(1.-col);
     col=lerp(lum.xxx,col,.971);
     col=(col-.34)*1.061+.336;
     col+=float3(.008,.022,.033)*(1.-smoothstep(.051,.472,lum));
     col+=float3(.031,.009,-.018)*smoothstep(.51,.961,lum)+.009*grain;
    }else if(_Season>11.5){
     // Muted warm highlights, cool black point. Retain colour in the undergrowth.
     float lum=dot(col,float3(.268,.622,.11));
     col=lerp(lum.xxx,col,.885);
     col=col*float3(1.033,1.025,.978)-.013+float3(.0,.01,.017)*(1.-smoothstep(.07,.55,lum));
     col*=1.014-.118*dot(x,x);
     col+=.017*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }else if(_Season>10.5){
     // Expose the sky as daylight, leave the lamp halos on the nocturnal side.
     float3 pool=tex2D(_Veil,i.uv).rgb*.377+tex2D(_Halo,i.uv).rgb*.292;
     float warm=saturate((pool.r-pool.b)*6.);
     col+=pool*warm*(1.-col);
     col+=.006*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }else if(_Season>9.5){
     float3 lamp=tex2D(_Veil,i.uv).rgb*.235+tex2D(_Halo,i.uv).rgb*.267;
     col+=lamp*float3(.837,.873,.839)*(1.-col);
     col=col*(1.126-.457*dot(x,x))-.012;
     col+=.018*(frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711,.005837))))-.5);
    }else if(_Season>8.5){
     // A short toe and soft shoulder. Change the grain, never the camera cadence.
     float Y=dot(col,float3(.272,.63,.098));
     float density=saturate((Y-.39)*1.145+.395);
     density=lerp(density,density*density*(3.-2.*density),.31);
     float3 emulsion=frac(float3(i.pos.xy,floor(_Time.y*24.))*.1031);
     emulsion+=dot(emulsion,emulsion.yzx+33.33);
     float grain=frac((emulsion.x+emulsion.y)*emulsion.z)-.5;
     float print=.026+.962*density+grain*(.013+.128*density*(1.-density));
     col=print*(1.0-.165*dot(x,x));
    }
    return float4(col,1);
   }
   ENDCG
  }
 }
}
