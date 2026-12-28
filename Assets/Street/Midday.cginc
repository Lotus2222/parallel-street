// A summer sky in angular space. A cloud bank has a flat shelf, separate turrets
// and a sunlit upper edge. Its light never enters the nocturnal light calculation.
float _BelowStreet;
float4 fairCloud(float2 xy,float2 centre,float span,float rise,float rough,float fleck,float seed){
 float dx=abs(xy.x-centre.x);
 dx=min(dx,6.283185-dx)*sign(sin(xy.x-centre.x));
 float2 q=float2(dx/span,(xy.y-centre.y)/rise);
 float turbulence=(rough-.503)*.282+(fleck-.49)*.145;
 q.x*=sin(3.56*seed)>0.?1.:-1.;
 q.x+=.079*sin(q.y*3.4+seed)+turbulence*.48+.153*q.y*cos(seed*8.6);
 q.y+=turbulence*(.944+.144*sin(seed*4.))+.067*sin(6.84*q.x+seed*6.6);
 float shelf=length((q-float2(.0,.044))*float2(.998,4.41))-.966;
 float body=length((q-float2(-.37,.208+.087*cos(seed*9.3)))*float2(1.82,1.76))-.857;
 body=min(body,length((q-float2(.065,.334+.064*sin(seed*8.6)))*float2(2.323,1.496))-.984);
 body=min(body,length((q-float2(.472,.212+.081*sin(seed*7.3)))*float2(2.61,2.38))-.846);
 body=min(body,length((q-float2(.736,.102))*float2(3.69,3.37))-.773);
 float cover=min(body,shelf)+turbulence*.33;
 float base=max(cover,-(q.y+.067+turbulence*.442)*2.9);
 float mask=1.-smoothstep(-.062,.066,base);
 float light=saturate(.267+q.y*.95+.324*rough+.11*fleck+.133*cos(q.x*8.2+seed)+.106*body);
 float3 col=lerp(float3(.699,.787,.842),float3(1.,.997,.956),light);
 col+=.046*smoothstep(-.312,-.044,body)*smoothstep(.023,.38,q.y);
 return float4(col,mask);
}
float3 midday(float3 v,float2 pixel){
 float up=max(0.,v.y);
 if(_BelowStreet>5.5)return lerp(float3(.079,.132,.17),float3(.269,.381,.445),up);
 float2 hor=float2(atan2(v.x,v.z),asin(clamp(v.y,-1.,1.)));
 float drift=.009*sin(_Time.y*.038);
 hor.x+=drift;
 float3 col=lerp(float3(.675,.808,.874),float3(.278,.566,.805),1.-exp(-3.43*up));
 col=lerp(col,float3(.173,.429,.716),smoothstep(.35,1.,up)*.69);
 float2 world=v.xz/(up+.496);
 float r=cloud(world*14.7+float2(5.+drift*11.,-.118));
 float f=cloud(world*48.+float2(17.+drift*46.,.417));
 float distant=cloud(world*7.66+6.53);
 float low=smoothstep(.44,.633,distant*.72+r*.28)*smoothstep(.016,.068,up)*(1.-smoothstep(.08,.257,up));
 col=lerp(col,float3(.956,.958,.933),low*.81);
 float wisp=smoothstep(.493,.631,distant*.83+.17*r)*smoothstep(.408,.984,up);
 col=lerp(col,lerp(float3(.802,.862,.921),float3(.99,.99,.971),.64*f+.35*r),wisp);
 float4 cloudlet;
 #define BANK(cx,cy,sx,sy,seed) cloudlet=fairCloud(hor,float2(cx,cy),sx,sy,r,f,seed);col=lerp(col,cloudlet.rgb,cloudlet.a);
 BANK(.006,.185,.192,.104,1.62)
 BANK(.445,.315,.241,.161,2.02)
 BANK(.714,.351,.058,.037,1.59)
 BANK(-.472,.451,.275,.17,1.54)
 BANK(.048,.554,.139,.112,.34)
 BANK(-.904,.192,.197,.091,.83)
 BANK(1.32,.427,.29,.183,2.21)
 BANK(1.936,.215,.32,.203,.447)
 BANK(2.687,.506,.328,.239,.883)
 BANK(3.134,.249,.284,.156,1.27)
 BANK(-2.696,.359,.242,.179,.35)
 BANK(-1.86,.606,.354,.233,.17)
 BANK(-1.53,.316,.252,.16,2.49)
 #undef BANK
 return col+.008*(h(pixel)-.5);
}
